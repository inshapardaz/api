using Microsoft.Extensions.Logging;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using MarkdownSharp;
using HtmlToOpenXml;

namespace Inshapardaz.Domain.Adapters;

public interface IWriteWordDocument
{
    byte[] ConvertMarkdownToWord(IEnumerable<string> chapters, byte[] templateBytes = null);
}

public class WordDocumentWriter(ILogger<WordDocumentWriter> logger) : IWriteWordDocument
{
    private readonly ILogger<WordDocumentWriter> _logger = logger;

    public byte[] ConvertMarkdownToWord(IEnumerable<string> chapters, byte[] templateBytes = null)
    {
        using (MemoryStream stream = new MemoryStream())
        {
            if (templateBytes != null)
            {
                stream.Write(templateBytes, 0, templateBytes.Length);
                stream.Position = 0;
            }

            using (WordprocessingDocument doc = templateBytes != null
                ? WordprocessingDocument.Open(stream, true)
                : WordprocessingDocument.Create(stream, WordprocessingDocumentType.Document))
            {
                MainDocumentPart mainPart;
                Body body;

                if (templateBytes != null)
                {
                    // A template (.dotx/.dot) opens as WordprocessingDocumentType.Template/
                    // MacroEnabledTemplate, whose [Content_Types].xml still marks the main
                    // part as a template. Saved as-is and served with a .docx extension,
                    // Word sees the mismatch and reports the file as corrupt/invalid, so the
                    // package type must be converted to a plain Document regardless of what
                    // the uploaded template's own type was.
                    if (doc.DocumentType != WordprocessingDocumentType.Document)
                    {
                        doc.ChangeDocumentType(WordprocessingDocumentType.Document);
                    }

                    mainPart = doc.MainDocumentPart;
                    body = mainPart.Document.Body;

                    // The template's own sample content (everything but the trailing
                    // SectionProperties, which carries page size/margins/header-footer
                    // references and must stay the last element in Body) is replaced by
                    // the book's chapters -- only its styles/headers/footers are kept.
                    var sectionProperties = body.Elements<SectionProperties>().LastOrDefault();
                    foreach (var child in body.ChildElements.Where(e => e is not SectionProperties).ToList())
                    {
                        child.Remove();
                    }

                    // HtmlConverter.Parse (below) ensures its own canned Heading1/Normal/etc.
                    // style definitions exist, and will happily overwrite -- not merge with --
                    // any style the template already defines under the same id, silently
                    // discarding whatever the template's author customised. Snapshot the
                    // template's own styles first so they can be put back afterwards.
                    var originalStyles = mainPart.StyleDefinitionsPart?.Styles?
                        .Elements<Style>()
                        .Where(s => s.StyleId != null)
                        .ToDictionary(s => s.StyleId.Value, s => (Style)s.CloneNode(true));

                    AppendChapters(mainPart, body, chapters, beforeElement: sectionProperties);

                    RestoreTemplateStyles(mainPart, originalStyles);
                }
                else
                {
                    mainPart = doc.AddMainDocumentPart();
                    mainPart.Document = new Document();
                    body = mainPart.Document.AppendChild(new Body());

                    AppendChapters(mainPart, body, chapters, beforeElement: null);
                }
            }

            return stream.ToArray();
        }
    }

    private static void RestoreTemplateStyles(MainDocumentPart mainPart, Dictionary<string, Style> originalStyles)
    {
        if (originalStyles == null || originalStyles.Count == 0)
        {
            return;
        }

        var styles = mainPart.StyleDefinitionsPart?.Styles;
        if (styles == null)
        {
            return;
        }

        foreach (var current in styles.Elements<Style>().Where(s => s.StyleId != null).ToList())
        {
            if (originalStyles.TryGetValue(current.StyleId.Value, out var original))
            {
                current.InsertBeforeSelf((Style)original.CloneNode(true));
                current.Remove();
            }
        }
    }

    private static void AppendChapters(MainDocumentPart mainPart, Body body, IEnumerable<string> chapters, OpenXmlElement beforeElement)
    {
        void Insert(OpenXmlElement element)
        {
            if (beforeElement != null)
            {
                beforeElement.InsertBeforeSelf(element);
            }
            else
            {
                body.AppendChild(element);
            }
        }

        foreach (string chapter in chapters)
        {
            Markdown markdown = new Markdown();
            string htmlContent = markdown.Transform(chapter);

            HtmlConverter converter = new HtmlConverter(mainPart);
            IEnumerable<OpenXmlCompositeElement> elements = converter.Parse(htmlContent);

            foreach (var element in elements)
            {
                Insert(element);
            }

            Paragraph paragraph = new Paragraph();
            paragraph.AppendChild(new Break() { Type = BreakValues.Page });
            Insert(paragraph);
        }
    }
}
