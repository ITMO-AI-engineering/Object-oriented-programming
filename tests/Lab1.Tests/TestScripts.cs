using Itmo.ObjectOrientedProgramming.Lab1.Results;
using Xunit;

namespace Itmo.ObjectOrientedProgramming.Lab1.Tests;

public class Scripts
{
    [Fact]
    public void Script1()
    {
        var scenario = TestDataFactory.CreateScript1();
        var result = scenario.Route.Pass(scenario.Train);

        if (result is ResultWithTime.Failure)
            Assert.Fail("Script1 failed");

        var success = Assert.IsType<ResultWithTime.Success>(result);
        Assert.True(success.Time.Value > 0);

        Assert.True(scenario.Train.CurrentSpeed.Value <= 30);
    }

    [Fact]
    public void Script2()
    {
        var scenario = TestDataFactory.CreateScript2();
        var result = scenario.Route.Pass(scenario.Train);

        Assert.True(result is ResultWithTime.Failure);
    }

    [Fact]
    public void Script3()
    {
        var scenario = TestDataFactory.CreateScript3();
        var result = scenario.Route.Pass(scenario.Train);

        if (result is ResultWithTime.Failure)
            Assert.Fail("Script3 failed");

        var success = Assert.IsType<ResultWithTime.Success>(result);
        Assert.True(success.Time.Value > 0);
    }

    [Fact]
    public void Script4()
    {
        var scenario = TestDataFactory.CreateScript4();
        var result = scenario.Route.Pass(scenario.Train);

        Assert.IsType<ResultWithTime.Failure>(result);
    }

    [Fact]
    public void Script5()
    {
        var scenario = TestDataFactory.CreateScript5();
        var result = scenario.Route.Pass(scenario.Train);

        Assert.IsType<ResultWithTime.Failure>(result);
    }

    [Fact]
    public void Script6()
    {
        var scenario = TestDataFactory.CreateScript6();
        var result = scenario.Route.Pass(scenario.Train);

        if (result is ResultWithTime.Failure) Assert.Fail("Script6 failed");

        var success = Assert.IsType<ResultWithTime.Success>(result);
        Assert.True(success.Time.Value > 0);

        const double finalLimit = 50;
        Assert.True(scenario.Train.CurrentSpeed.Value <= finalLimit);
    }

    [Fact]
    public void Script7()
    {
        var scenario = TestDataFactory.CreateScript7();
        var result = scenario.Route.Pass(scenario.Train);

        Assert.IsType<ResultWithTime.Failure>(result);
    }

    [Fact]
    public void Script8()
    {
        var scenario = TestDataFactory.CreateScript8();
        var result = scenario.Route.Pass(scenario.Train);

        if (result is ResultWithTime.Failure)
            Assert.Fail("Script8 failed");

        Assert.IsType<ResultWithTime.Success>(result);
    }
}
