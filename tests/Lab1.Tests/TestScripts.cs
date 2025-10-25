using Itmo.ObjectOrientedProgramming.Lab1.Results;
using Xunit;

namespace Itmo.ObjectOrientedProgramming.Lab1.Tests;

public class TestScripts
{
    [Fact]
    public void Script1_ShouldSucceed()
    {
        // arrange
        var scenario = TestDataFactory.CreateScript1();

        // act
        var result = scenario.Route.Pass(scenario.Train);

        // assert
        if (result is RoutePassResult.Failure failure)
            Assert.Fail("Сценарий не проходит:" + {failure.Reason});

        var success = Assert.IsType<RoutePassResult.Success>(result);
        Assert.True(success.Time.Value > 0);
    }

    [Fact]
    public void Script5_ShouldFail_WhenImpossible()
    {
        // arrange
        var scenario = TestDataFactory.CreateScript5();

        // act
        var result = scenario.Route.Pass(scenario.Train);

        // assert
        Assert.IsType<RoutePassResult.Failure>(result);
    }

    [Fact]
    public void Script8_ShouldSucceed()
    {
        // arrange
        var scenario = TestDataFactory.CreateScript8();

        // act
        var result = scenario.Route.Pass(scenario.Train);

        // assert
        if (result is RoutePassResult.Failure failure)
            Assert.Fail($"Сценарий не проходит:" + failure.Reason);

        Assert.IsType<RoutePassResult.Success>(result);
    }
}