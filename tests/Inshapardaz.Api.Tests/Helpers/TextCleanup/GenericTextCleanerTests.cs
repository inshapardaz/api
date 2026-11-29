using FluentAssertions;
using Inshapardaz.Domain.Helpers.TextCleanup;
using NUnit.Framework;

namespace Inshapardaz.Api.Tests.Helpers.TextCleanup;

public class GenericTextCleanerTests
{
    [Test]
    public void ShouldCollapseRepeatedSpacesAndTabs()
    {
        var result = GenericTextCleaner.Clean("Hello   \t\t world");

        result.Should().Be("Hello world");
    }

    [Test]
    public void ShouldCollapseRunsOfBlankLinesToOne()
    {
        var result = GenericTextCleaner.Clean("Para one\n\n\n\n\nPara two");

        result.Should().Be("Para one\n\nPara two");
    }

    [Test]
    public void ShouldTrimTrailingWhitespaceOnEachLine()
    {
        var result = GenericTextCleaner.Clean("Line one   \nLine two\t\nLine three");

        result.Should().Be("Line one\nLine two\nLine three");
    }

    [Test]
    public void ShouldTrimLeadingAndTrailingWhitespaceOfWholeText()
    {
        var result = GenericTextCleaner.Clean("  \n Hello \n  ");

        result.Should().Be("Hello");
    }
}
