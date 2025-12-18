using AutoServiceFlow.Billing.Application.Common;
using FluentAssertions;

namespace AutoServiceFlow.Billing.Tests.Application.Common;

public class PagedResultTests
{
    [Fact]
    public void TotalPages_ShouldCalculateCorrectly()
    {
        var result = new PagedResult<string>(["a", "b", "c"], 1, 10, 25);

        result.TotalPages.Should().Be(3);
    }

    [Fact]
    public void HasPreviousPage_FirstPage_ShouldBeFalse()
    {
        var result = new PagedResult<string>(["a"], 1, 10, 25);

        result.HasPreviousPage.Should().BeFalse();
    }

    [Fact]
    public void HasPreviousPage_SecondPage_ShouldBeTrue()
    {
        var result = new PagedResult<string>(["a"], 2, 10, 25);

        result.HasPreviousPage.Should().BeTrue();
    }

    [Fact]
    public void HasNextPage_LastPage_ShouldBeFalse()
    {
        var result = new PagedResult<string>(["a"], 3, 10, 25);

        result.HasNextPage.Should().BeFalse();
    }

    [Fact]
    public void HasNextPage_FirstPage_ShouldBeTrue()
    {
        var result = new PagedResult<string>(["a"], 1, 10, 25);

        result.HasNextPage.Should().BeTrue();
    }

    [Fact]
    public void EmptyResult_ShouldHaveZeroTotalPages()
    {
        var result = new PagedResult<string>([], 1, 10, 0);

        result.TotalPages.Should().Be(0);
        result.HasNextPage.Should().BeFalse();
        result.HasPreviousPage.Should().BeFalse();
    }
}

