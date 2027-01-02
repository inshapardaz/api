namespace Inshapardaz.Domain.Exception;

public class ForbiddenException : System.Exception
{
    public ForbiddenException()
    {
    }

    public ForbiddenException(string message)
        : base(message)
    {
    }
}
