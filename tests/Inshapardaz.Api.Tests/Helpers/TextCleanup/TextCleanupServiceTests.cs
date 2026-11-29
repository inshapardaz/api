using FluentAssertions;
using Inshapardaz.Domain.Adapters;
using Inshapardaz.Domain.Helpers.TextCleanup;
using NUnit.Framework;

namespace Inshapardaz.Api.Tests.Helpers.TextCleanup;

public class TextCleanupServiceTests
{
    private readonly ITextCleanupService _service = new TextCleanupService([new UrduTextCleaner()]);

    [Test]
    public void ShouldApplyOnlyGenericCleanupForANonMatchingLanguage()
    {
        var result = _service.Clean("Hello   world", "en");

        result.Should().Be("Hello world");
    }

    [Test]
    public void ShouldApplyBothGenericAndLanguageSpecificCleanupForUrdu()
    {
        var result = _service.Clean("ﻛﺘﺎﺏ   ﻻﺯﻡ", "ur");

        result.Should().Be("کتاب لازم");
    }
}
