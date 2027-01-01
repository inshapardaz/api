namespace Inshapardaz.Domain.Exception;

// Thrown when the configured OCR provider fails to process a page (e.g. bad/malformed
// API credentials). Always maps to a 500 -- the failure is in the OCR provider/credentials,
// not something the caller's request body can be corrected to avoid, so it isn't a 4xx.
public class OcrException
    : System.Exception
{
    public OcrException()
    {
    }

    public OcrException(string message)
        : base(message)
    {
    }

    public OcrException(string message, System.Exception innerException)
        : base(message, innerException)
    {
    }
}
