using AutoServiceFlow.Billing.Application.Common;
using FluentAssertions;

namespace AutoServiceFlow.Billing.Tests.Application.Common;

public class ResultTests
{
    [Fact]
    public void Success_ShouldCreateSuccessResult()
    {
        var result = Result.Success();

        result.IsSuccess.Should().BeTrue();
        result.Error.Should().BeNull();
    }

    [Fact]
    public void Failure_ShouldCreateFailureResult()
    {
        var result = Result.Failure("Erro ocorreu");

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Be("Erro ocorreu");
    }

    [Fact]
    public void GenericSuccess_ShouldCreateSuccessResultWithValue()
    {
        var result = Result.Success("valor");

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().Be("valor");
    }

    [Fact]
    public void GenericFailure_ShouldCreateFailureResultWithError()
    {
        var result = Result.Failure<string>("Erro");

        result.IsSuccess.Should().BeFalse();
        result.Value.Should().BeNull();
        result.Error.Should().Be("Erro");
    }
}

