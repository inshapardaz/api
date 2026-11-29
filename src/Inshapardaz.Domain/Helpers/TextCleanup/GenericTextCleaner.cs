using System.Text;
using System.Text.RegularExpressions;

namespace Inshapardaz.Domain.Helpers.TextCleanup;

// Language-agnostic whitespace/Unicode cleanup, ported from Likhari's
// `$cleanUpText` (packages/react/src/cleanup/textCleanupActions.ts). Always
// applied before any language-specific cleaner.
public static class GenericTextCleaner
{
    private static readonly Regex RepeatedSpaces = new(@"[ \t]{2,}", RegexOptions.Compiled);
    private static readonly Regex RepeatedBlankLines = new(@"(\r?\n){3,}", RegexOptions.Compiled);
    private static readonly Regex TrailingLineWhitespace = new(@"[ \t]+(\r?\n)", RegexOptions.Compiled);

    public static string Clean(string text)
    {
        if (string.IsNullOrEmpty(text))
        {
            return text;
        }

        var normalised = text.Normalize(NormalizationForm.FormC);
        normalised = TrailingLineWhitespace.Replace(normalised, "$1");
        normalised = RepeatedSpaces.Replace(normalised, " ");
        normalised = RepeatedBlankLines.Replace(normalised, "\n\n");

        return normalised.Trim();
    }
}
