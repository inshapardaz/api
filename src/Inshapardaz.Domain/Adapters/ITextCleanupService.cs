namespace Inshapardaz.Domain.Adapters;

public interface ITextCleanupService
{
    string Clean(string text, string language);
}
