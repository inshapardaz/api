using FluentAssertions;
using Google.Cloud.Vision.V1;
using Inshapardaz.Adapter.Ocr.Google;
using NUnit.Framework;

namespace Inshapardaz.Api.Tests.Helpers.Ocr;

public class GoogleOcrBuildTextTests
{
    private static Symbol SymbolWithBreak(string text, TextAnnotation.Types.DetectedBreak.Types.BreakType? breakType = null)
    {
        var symbol = new Symbol { Text = text };
        if (breakType.HasValue)
        {
            symbol.Property = new TextAnnotation.Types.TextProperty
            {
                DetectedBreak = new TextAnnotation.Types.DetectedBreak { Type = breakType.Value }
            };
        }

        return symbol;
    }

    private static TextAnnotation AnnotationOf(params Paragraph[] paragraphs)
    {
        var annotation = new TextAnnotation();
        var page = new Page();
        var block = new Block();
        block.Paragraphs.AddRange(paragraphs);
        page.Blocks.Add(block);
        annotation.Pages.Add(page);
        return annotation;
    }

    [Test]
    public void ShouldJoinWordsInsideALineWithASpace()
    {
        var word1 = new Word();
        word1.Symbols.Add(SymbolWithBreak("H"));
        word1.Symbols.Add(SymbolWithBreak("i", TextAnnotation.Types.DetectedBreak.Types.BreakType.Space));
        var word2 = new Word();
        word2.Symbols.Add(SymbolWithBreak("there"));
        var paragraph = new Paragraph();
        paragraph.Words.Add(word1);
        paragraph.Words.Add(word2);

        var result = GoogleOcr.BuildText(AnnotationOf(paragraph));

        result.Should().Be("Hi there");
    }

    [Test]
    public void ShouldTreatEndOfLineWrapAsASpaceNotANewline()
    {
        var word1 = new Word();
        word1.Symbols.Add(SymbolWithBreak("line1", TextAnnotation.Types.DetectedBreak.Types.BreakType.EolSureSpace));
        var word2 = new Word();
        word2.Symbols.Add(SymbolWithBreak("line2"));
        var paragraph = new Paragraph();
        paragraph.Words.Add(word1);
        paragraph.Words.Add(word2);

        var result = GoogleOcr.BuildText(AnnotationOf(paragraph));

        result.Should().Be("line1 line2");
    }

    [Test]
    public void ShouldDropHyphenatedLineWrapsSoWordsStayJoined()
    {
        var word1 = new Word();
        word1.Symbols.Add(SymbolWithBreak("hyphen", TextAnnotation.Types.DetectedBreak.Types.BreakType.Hyphen));
        var word2 = new Word();
        word2.Symbols.Add(SymbolWithBreak("ated"));
        var paragraph = new Paragraph();
        paragraph.Words.Add(word1);
        paragraph.Words.Add(word2);

        var result = GoogleOcr.BuildText(AnnotationOf(paragraph));

        result.Should().Be("hyphenated");
    }

    [Test]
    public void ShouldTurnExplicitLineBreaksIntoNewlines()
    {
        var word1 = new Word();
        word1.Symbols.Add(SymbolWithBreak("row1", TextAnnotation.Types.DetectedBreak.Types.BreakType.LineBreak));
        var word2 = new Word();
        word2.Symbols.Add(SymbolWithBreak("row2"));
        var paragraph = new Paragraph();
        paragraph.Words.Add(word1);
        paragraph.Words.Add(word2);

        var result = GoogleOcr.BuildText(AnnotationOf(paragraph));

        result.Should().Be("row1\nrow2");
    }

    [Test]
    public void ShouldSeparateParagraphsWithABlankLine()
    {
        var word1 = new Word();
        word1.Symbols.Add(SymbolWithBreak("first"));
        var paragraph1 = new Paragraph();
        paragraph1.Words.Add(word1);

        var word2 = new Word();
        word2.Symbols.Add(SymbolWithBreak("second"));
        var paragraph2 = new Paragraph();
        paragraph2.Words.Add(word2);

        var result = GoogleOcr.BuildText(AnnotationOf(paragraph1, paragraph2));

        result.Should().Be("first\n\nsecond");
    }
}
