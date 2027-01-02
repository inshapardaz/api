using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using FluentAssertions;
using Inshapardaz.Domain.Adapters;
using Microsoft.Extensions.Logging.Abstractions;
using NUnit.Framework;

namespace Inshapardaz.Api.Tests.Adapters;

[TestFixture]
public class WordDocumentWriterTests
{
    private readonly WordDocumentWriter _writer = new(NullLogger<WordDocumentWriter>.Instance);

    private static readonly string[] Chapters =
    [
        "# Chapter One\n\nSome body text for chapter one.",
        "# Chapter Two\n\nSome body text for chapter two."
    ];

    [Test]
    public void ShouldWriteChapterContentWithoutATemplate()
    {
        var result = _writer.ConvertMarkdownToWord(Chapters);

        var text = GetBodyText(result);
        text.Should().Contain("Some body text for chapter one");
        text.Should().Contain("Some body text for chapter two");
    }

    [Test]
    public void ShouldReplaceTemplatePlaceholderContentWithChapters()
    {
        var template = BuildTemplate();

        var result = _writer.ConvertMarkdownToWord(Chapters, template);

        var text = GetBodyText(result);
        text.Should().Contain("Some body text for chapter one");
        text.Should().Contain("Some body text for chapter two");
        text.Should().NotContain("PLACEHOLDER");
    }

    [Test]
    public void ShouldKeepTemplateSectionPropertiesAsLastBodyElement()
    {
        var template = BuildTemplate();

        var result = _writer.ConvertMarkdownToWord(Chapters, template);

        using var stream = new MemoryStream(result);
        using var doc = WordprocessingDocument.Open(stream, false);
        doc.MainDocumentPart.Document.Body.ChildElements.Last().Should().BeOfType<SectionProperties>();
    }

    [Test]
    public void ShouldConvertDotxTemplatePackageTypeToDocument()
    {
        var template = BuildTemplate(WordprocessingDocumentType.Template);

        var result = _writer.ConvertMarkdownToWord(Chapters, template);

        using var stream = new MemoryStream(result);
        using var doc = WordprocessingDocument.Open(stream, false);
        doc.DocumentType.Should().Be(WordprocessingDocumentType.Document);
    }

    [Test]
    public void ShouldApplyTemplatesCustomHeadingStyleToChapterHeadings()
    {
        var template = BuildTemplate();

        var result = _writer.ConvertMarkdownToWord(Chapters, template);

        using var stream = new MemoryStream(result);
        using var doc = WordprocessingDocument.Open(stream, false);

        var heading1 = doc.MainDocumentPart.StyleDefinitionsPart.Styles.Elements<Style>()
            .FirstOrDefault(s => s.StyleId == "Heading1");

        heading1.Should().NotBeNull();
        heading1.Descendants<Color>().Should().Contain(c => c.Val == TemplateHeadingColour);

        var headingParagraphs = doc.MainDocumentPart.Document.Body.Elements<Paragraph>()
            .Where(p => p.ParagraphProperties?.ParagraphStyleId?.Val?.Value == "Heading1");
        headingParagraphs.Should().NotBeEmpty();
    }

    private const string TemplateHeadingColour = "FF00FF";

    // Builds a minimal .docx that mimics what Word produces from Normal.dotx: a Heading1
    // style with the exact structure Word uses (basedOn/next/link/qFormat/pPr/rPr), just with
    // a custom colour standing in for whatever an admin tweaked, plus sample placeholder body
    // content and a trailing SectionProperties -- the shape ConvertMarkdownToWord must handle.
    private static byte[] BuildTemplate(WordprocessingDocumentType documentType = WordprocessingDocumentType.Document)
    {
        using var stream = new MemoryStream();
        using (var doc = WordprocessingDocument.Create(stream, documentType))
        {
            var mainPart = doc.AddMainDocumentPart();
            mainPart.Document = new Document();
            var body = mainPart.Document.AppendChild(new Body());

            var stylesPart = mainPart.AddNewPart<StyleDefinitionsPart>();
            stylesPart.Styles = new Styles();

            var normal = new Style { Type = StyleValues.Paragraph, StyleId = "Normal", Default = true };
            normal.Append(new StyleName { Val = "Normal" });
            stylesPart.Styles.Append(normal);

            var heading1 = new Style { Type = StyleValues.Paragraph, StyleId = "Heading1" };
            heading1.Append(new StyleName { Val = "heading 1" });
            heading1.Append(new BasedOn { Val = "Normal" });
            heading1.Append(new NextParagraphStyle { Val = "Normal" });
            heading1.Append(new LinkedStyle { Val = "Heading1Char" });
            heading1.Append(new PrimaryStyle());
            var pPr = new StyleParagraphProperties();
            pPr.Append(new KeepNext());
            pPr.Append(new KeepLines());
            pPr.Append(new SpacingBetweenLines { Before = "480", After = "0" });
            pPr.Append(new OutlineLevel { Val = 0 });
            heading1.Append(pPr);
            var rPr = new StyleRunProperties();
            rPr.Append(new Bold());
            rPr.Append(new BoldComplexScript());
            rPr.Append(new Color { Val = TemplateHeadingColour });
            rPr.Append(new FontSize { Val = "28" });
            rPr.Append(new FontSizeComplexScript { Val = "28" });
            heading1.Append(rPr);
            stylesPart.Styles.Append(heading1);

            body.AppendChild(new Paragraph(new Run(new Text("PLACEHOLDER - SHOULD BE REMOVED"))));

            var sectPr = new SectionProperties();
            sectPr.Append(new PageMargin { Top = 1000, Bottom = 1000, Left = 1200, Right = 1200 });
            body.AppendChild(sectPr);
        }

        return stream.ToArray();
    }

    private static string GetBodyText(byte[] docxBytes)
    {
        using var stream = new MemoryStream(docxBytes);
        using var doc = WordprocessingDocument.Open(stream, false);
        return doc.MainDocumentPart.Document.Body.InnerText;
    }
}
