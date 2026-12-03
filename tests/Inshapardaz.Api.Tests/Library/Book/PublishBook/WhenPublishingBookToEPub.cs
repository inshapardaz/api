using System.IO.Compression;
using FluentAssertions;
using Inshapardaz.Api.Tests.Framework.Asserts;
using Inshapardaz.Api.Tests.Framework.DataHelpers;
using Inshapardaz.Api.Tests.Framework.Dto;
using Inshapardaz.Api.Tests.Framework.Fakes;
using Inshapardaz.Api.Tests.Framework.Helpers;
using Inshapardaz.Api.Views.Library;
using Inshapardaz.Domain.Models;
using Microsoft.Extensions.DependencyInjection;
using NUnit.Framework;

namespace Inshapardaz.Api.Tests.Library.Book.PublishBook
{
    [TestFixture]
    public class WhenPublishingBookToEpub() : TestBase(Role.LibraryAdmin)
    {
        private BookDto _book;
        private HttpResponseMessage _response;

        [OneTimeSetUp]
        public async Task Setup()
        {
            _book = BookBuilder.WithLibrary(LibraryId).WithChapters(3).WithPages(13).Build();

            _response = await Client.PostObject($"/libraries/{LibraryId}/books/{_book.Id}/publish", new PublishBookRequestView(MimeTypes.Epub));
        }

        [OneTimeTearDown]
        public void Teardown() => Cleanup();

        [Test]
        public void ShouldReturnOk() => _response.ShouldBeOk();

        [Test]
        public void ShouldHaveUpdatedChapters()
        {
            var bookPageTestRepository = Services.GetService<IBookPageTestRepository>();
            var pages = bookPageTestRepository.GetBookPages(_book.Id);

            var fileRepository = Services.GetService<IFileTestRepository>();
            var fileStorage = Services.GetService<FakeFileStorage>();

            var expectedChapterContents = pages.Select(page =>
                {
                    var file = fileRepository.GetFileById(page.ContentId.Value);
                    var content = fileStorage.GetTextFile(file.FilePath, CancellationToken.None).Result;

                    return new { ChapterId = page.ChapterId, SequenceNumber = page.SequenceNumber, Content = content };
                })
                .GroupBy(p => p.ChapterId)
                .Select(group => new
                {
                    ChapterId = group.Key,
                    Content = string.Join("\n\n::pagebreak\n\n", group.OrderBy(x => x.SequenceNumber).Select(x => x.Content).ToList())
                }).ToList();
            
            var chapterTestRepository = Services.GetService<IChapterTestRepository>();
            var chapters = chapterTestRepository.GetChaptersByBook(_book.Id);

            foreach (var chapter in chapters)
            {
                var chapterContent = chapterTestRepository.GetContentByChapter(chapter.Id);
                var file = fileRepository.GetFileById(chapterContent.Single().FileId);
                var content = fileStorage.GetTextFile(file.FilePath, CancellationToken.None).Result;
                var expectedChapterContent = expectedChapterContents.SingleOrDefault(x => x.ChapterId == chapter.Id);
                expectedChapterContent.Should().NotBeNull();
                expectedChapterContent.Content.Should().Be(content);
            }
        }

        [Test]
        public void ShouldHaveSavedEPubFile()
        {
            var bookRepository = Services.GetService<IBookTestRepository>();
            var fileRepository = Services.GetService<IFileTestRepository>();
            var fileStorage = Services.GetService<FakeFileStorage>();

            var bookContent = bookRepository.GetBookContents(_book.Id)
                .SingleOrDefault(x => x.MimeType == MimeTypes.Epub);

            bookContent.Should().NotBeNull();
            var file = fileRepository.GetFileById(bookContent.FileId);
            file.Should().NotBeNull();
            file.FilePath.Should().NotBeNullOrWhiteSpace();
            file.MimeType.Should().Be(MimeTypes.Epub);

            var content = fileStorage.GetFile(file.FilePath, CancellationToken.None).Result;
            content.Should().NotBeNullOrEmpty();
        }

        [Test]
        public void ShouldRenderPageBreaksAsEpubStandardInvisibleMarkersNotLiteralText()
        {
            var bookRepository = Services.GetService<IBookTestRepository>();
            var fileRepository = Services.GetService<IFileTestRepository>();
            var fileStorage = Services.GetService<FakeFileStorage>();

            var bookContent = bookRepository.GetBookContents(_book.Id)
                .SingleOrDefault(x => x.MimeType == MimeTypes.Epub);
            var file = fileRepository.GetFileById(bookContent.FileId);
            var epubBytes = fileStorage.GetFile(file.FilePath, CancellationToken.None).Result;

            using var zipStream = new MemoryStream(epubBytes);
            using var archive = new ZipArchive(zipStream, ZipArchiveMode.Read);

            var chapterEntries = archive.Entries.Where(e => e.FullName.EndsWith(".xhtml") && e.FullName.Contains("chapter")).ToList();
            chapterEntries.Should().NotBeEmpty();

            var anyPageBreakMarkupFound = false;
            foreach (var entry in chapterEntries)
            {
                using var reader = new StreamReader(entry.Open());
                var xhtml = reader.ReadToEnd();

                // The literal `::pagebreak` marker must never leak into the rendered EPUB.
                xhtml.Should().NotContain("::pagebreak");

                if (xhtml.Contains("epub:type='pagebreak'"))
                {
                    anyPageBreakMarkupFound = true;
                    xhtml.Should().Contain("role='doc-pagebreak'");
                }
            }

            anyPageBreakMarkupFound.Should().BeTrue("the book has multiple pages per chapter, so at least one chapter should contain a pagebreak marker");

            var navEntry = archive.Entries.Single(e => e.FullName.EndsWith("nav.xhtml"));
            using var navReader = new StreamReader(navEntry.Open());
            var navXhtml = navReader.ReadToEnd();
            navXhtml.Should().Contain("epub:type=\"page-list\"");
        }
    }
}
