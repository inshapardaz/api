using System;
using System.Collections.Generic;
using System.Text;
using Inshapardaz.Domain.Adapters;

namespace Inshapardaz.Domain.Helpers.TextCleanup;

// Urdu/Arabic glyph-variant normalisation, ported from Likhari's
// `normalizeUrduCharacters` (packages/react/src/normalization/urduNormalize.ts),
// itself ported from urduhack's `normalization/character.py` (MIT licence).
// Replaces Arabic and presentation-form letters with the standard Urdu
// letter; the table below keeps the same entries and order as the original
// so the output matches it character for character. Diacritics are left
// untouched by default, since they are meaningful in poetry and religious
// text, matching Likhari's default.
public class UrduTextCleaner : ILanguageTextCleaner
{
    private static readonly string[] RtlLanguages = ["ur", "pa-shahmukhi"];

    private static readonly (string Canonical, string[] Variants)[] CorrectUrduCharacters =
    [
        ("آ", ["ﺁ", "ﺂ"]),
        ("أ", ["ﺃ"]),
        ("ا", ["ﺍ", "ﺎ"]),
        ("ب", ["ﺏ", "ﺐ", "ﺑ", "ﺒ"]),
        ("پ", ["ﭖ", "ﭘ", "ﭙ"]),
        ("ت", ["ﺕ", "ﺖ", "ﺗ", "ﺘ"]),
        ("ٹ", ["ﭦ", "ﭧ", "ﭨ", "ﭩ"]),
        ("ث", ["ﺛ", "ﺜ", "ﺚ"]),
        ("ج", ["ﺝ", "ﺞ", "ﺟ", "ﺠ"]),
        ("ح", ["ﺡ", "ﺣ", "ﺤ", "ﺢ"]),
        ("خ", ["ﺧ", "ﺨ", "ﺦ"]),
        ("د", ["ﺩ", "ﺪ"]),
        ("ذ", ["ﺬ", "ﺫ"]),
        ("ر", ["ﺭ", "ﺮ"]),
        ("ز", ["ﺯ", "ﺰ"]),
        ("س", ["ﺱ", "ﺲ", "ﺳ", "ﺴ"]),
        ("ش", ["ﺵ", "ﺶ", "ﺷ", "ﺸ"]),
        ("ص", ["ﺹ", "ﺺ", "ﺻ", "ﺼ"]),
        ("ض", ["ﺽ", "ﺾ", "ﺿ", "ﻀ"]),
        ("ط", ["ﻃ", "ﻄ"]),
        ("ظ", ["ﻅ", "ﻇ", "ﻈ"]),
        ("ع", ["ﻉ", "ﻊ", "ﻋ", "ﻌ"]),
        ("غ", ["ﻍ", "ﻏ", "ﻐ"]),
        ("ف", ["ﻑ", "ﻒ", "ﻓ", "ﻔ"]),
        ("ق", ["ﻕ", "ﻖ", "ﻗ", "ﻘ"]),
        ("ل", ["ﻝ", "ﻞ", "ﻟ", "ﻠ"]),
        ("م", ["ﻡ", "ﻢ", "ﻣ", "ﻤ"]),
        ("ن", ["ﻥ", "ﻦ", "ﻧ", "ﻨ"]),
        ("چ", ["ﭺ", "ﭻ", "ﭼ", "ﭽ"]),
        ("ڈ", ["ﮈ", "ﮉ"]),
        ("ڑ", ["ﮍ", "ﮌ"]),
        ("ژ", ["ﮋ"]),
        ("ک", ["ﮎ", "ﮏ", "ﮐ", "ﮑ", "ﻛ", "ك"]),
        ("گ", ["ﮒ", "ﮓ", "ﮔ", "ﮕ"]),
        ("ں", ["ﮞ", "ﮟ"]),
        ("و", ["ﻮ", "ﻭ"]),
        ("ؤ", ["ﺅ"]),
        ("ھ", ["ﮪ", "ﮬ", "ﮭ", "ﻬ", "ﻫ", "ﮫ"]),
        ("ہ", ["ﻩ", "ﮦ", "ﻪ", "ﮧ", "ﮩ", "ﮨ", "ه"]),
        ("ۃ", ["ة"]),
        ("ء", ["ﺀ"]),
        ("ی", ["ﯼ", "ى", "ﯽ", "ﻰ", "ﻱ", "ﻲ", "ﯾ", "ﯿ", "ي"]),
        ("ئ", ["ﺋ", "ﺌ"]),
        ("ے", ["ﮮ", "ﮯ", "ﻳ", "ﻴ"]),
        ("۰", ["٠"]),
        ("۱", ["١"]),
        ("۲", ["٢"]),
        ("۳", ["٣"]),
        ("۴", ["٤"]),
        ("۵", ["٥"]),
        ("۶", ["٦"]),
        ("۷", ["٧"]),
        ("۸", ["٨"]),
        ("۹", ["٩"]),
        ("لا", ["ﻻ", "ﻼ"]),
        ("", ["ـ"]),
    ];

    private static readonly Dictionary<string, string> Translator = BuildTranslator();

    public bool CanClean(string language) => !string.IsNullOrEmpty(language) && Array.IndexOf(RtlLanguages, language) >= 0;

    public string Clean(string text)
    {
        if (string.IsNullOrEmpty(text))
        {
            return text;
        }

        var builder = new StringBuilder(text.Length);
        foreach (var ch in text)
        {
            builder.Append(Translator.TryGetValue(ch.ToString(), out var canonical) ? canonical : ch.ToString());
        }

        return builder.ToString();
    }

    private static Dictionary<string, string> BuildTranslator()
    {
        var translator = new Dictionary<string, string>();
        foreach (var (canonical, variants) in CorrectUrduCharacters)
        {
            foreach (var variant in variants)
            {
                translator[variant] = canonical;
            }
        }

        return translator;
    }
}
