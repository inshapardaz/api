using System.Text;
using Google.Cloud.Vision.V1;
using Inshapardaz.Domain.Adapters;
using OcrDomainException = Inshapardaz.Domain.Exception.OcrException;

namespace Inshapardaz.Adapter.Ocr.Google;

public class GoogleOcr : IProvideOcr
{
    public async Task<string> PerformOcr(byte[] imageData, string apiKey, CancellationToken cancellationToken)
    {
        try
        {
            var image = Image.FromBytes(imageData);
            var client = CreateClient(apiKey);
            var response = await client.DetectDocumentTextAsync(image);
            if (response == null || response.Text == null)
            {
                return null;
            }

            return BuildText(response);
        }
        catch (OcrDomainException)
        {
            throw;
        }
        catch (System.Exception ex)
        {
            // Covers both client-build failures (e.g. malformed credential JSON) and
            // call failures (e.g. the credentials are well-formed but rejected by Google) --
            // both are OCR provider failures, always a 500, never something the caller's
            // request body can fix.
            throw new OcrDomainException("OCR request failed.", ex);
        }
    }

    // Reconstructs text from Vision's structured annotation instead of the
    // flattened response.Text, using Google's own detected breaks so
    // paragraph/line boundaries from the source image are preserved.
    public static string BuildText(TextAnnotation annotation)
    {
        var builder = new StringBuilder();

        foreach (var page in annotation.Pages)
        {
            foreach (var block in page.Blocks)
            {
                foreach (var paragraph in block.Paragraphs)
                {
                    foreach (var word in paragraph.Words)
                    {
                        foreach (var symbol in word.Symbols)
                        {
                            builder.Append(symbol.Text);

                            var detectedBreak = symbol.Property?.DetectedBreak;
                            if (detectedBreak != null)
                            {
                                switch (detectedBreak.Type)
                                {
                                    case TextAnnotation.Types.DetectedBreak.Types.BreakType.Space:
                                    case TextAnnotation.Types.DetectedBreak.Types.BreakType.SureSpace:
                                    case TextAnnotation.Types.DetectedBreak.Types.BreakType.EolSureSpace:
                                        builder.Append(' ');
                                        break;
                                    case TextAnnotation.Types.DetectedBreak.Types.BreakType.Hyphen:
                                        // Word is split across a line wrap; drop the hyphen so
                                        // the word reads as a single, unbroken word in the output.
                                        break;
                                    case TextAnnotation.Types.DetectedBreak.Types.BreakType.LineBreak:
                                        builder.Append('\n');
                                        break;
                                }
                            }
                        }
                    }

                    builder.Append("\n\n");
                }
            }
        }

        return builder.ToString().Trim();
    }

    private ImageAnnotatorClient CreateClient(string apiKey)
    {
        if (string.IsNullOrWhiteSpace(apiKey))
        {
            return ImageAnnotatorClient.Create();
        }

        var builder = new ImageAnnotatorClientBuilder();
        builder.JsonCredentials = apiKey;
        return builder.Build();
    }
}
