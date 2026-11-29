using System.Collections.Generic;
using System.Linq;
using Inshapardaz.Domain.Adapters;

namespace Inshapardaz.Domain.Helpers.TextCleanup;

public class TextCleanupService(IEnumerable<ILanguageTextCleaner> languageCleaners) : ITextCleanupService
{
    public string Clean(string text, string language)
    {
        var cleaned = GenericTextCleaner.Clean(text);

        var languageCleaner = languageCleaners.FirstOrDefault(cleaner => cleaner.CanClean(language));
        return languageCleaner != null ? languageCleaner.Clean(cleaned) : cleaned;
    }
}
