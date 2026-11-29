namespace Inshapardaz.Domain.Adapters;

public interface ILanguageTextCleaner
{
    bool CanClean(string language);

    string Clean(string text);
}
