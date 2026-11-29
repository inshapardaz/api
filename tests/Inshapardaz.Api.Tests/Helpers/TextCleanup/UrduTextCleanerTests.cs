using FluentAssertions;
using Inshapardaz.Domain.Helpers.TextCleanup;
using NUnit.Framework;

namespace Inshapardaz.Api.Tests.Helpers.TextCleanup;

public class UrduTextCleanerTests
{
    private readonly UrduTextCleaner _cleaner = new();

    [TestCase("ur", true)]
    [TestCase("pa-shahmukhi", true)]
    [TestCase("en", false)]
    [TestCase(null, false)]
    public void ShouldOnlyCleanRtlLanguages(string language, bool expected)
    {
        _cleaner.CanClean(language).Should().Be(expected);
    }

    [TestCase("ﺁﺏ", "آب")] // presentation-form alef-madda + beh -> canonical
    [TestCase("ﻛﺘﺎﺏ", "کتاب")] // Arabic kaf variant -> Urdu keheh
    [TestCase("ﻻﺯﻡ", "لازم")] // ligature لا variant -> canonical two-char form
    public void ShouldNormaliseGlyphVariantsToCanonicalUrduLetters(string input, string expected)
    {
        _cleaner.Clean(input).Should().Be(expected);
    }

    [Test]
    public void ShouldLeaveDiacriticsUntouchedByDefault()
    {
        const string withDiacritics = "مَکتَب";

        _cleaner.Clean(withDiacritics).Should().Be(withDiacritics);
    }

    [Test]
    public void ShouldLeaveAlreadyCanonicalTextUnchanged()
    {
        const string canonical = "یہ ایک کتاب ہے";

        _cleaner.Clean(canonical).Should().Be(canonical);
    }
}
