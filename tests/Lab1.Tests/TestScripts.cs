using Itmo.ObjectOrientedProgramming.Lab1.Models.ValueObjects;
using Itmo.ObjectOrientedProgramming.Lab1.Results;
using Xunit;

namespace Itmo.ObjectOrientedProgramming.Lab1.Tests;

public class Scripts
{
    [Fact]
    public void Script1()
    {
        var scenario = TestDataFactory.CreateScript1();
        var result = scenario.Route.Simulate(scenario.Train);
        
        if (result is Result<Time>.Failure failure)
        {
            Assert.Fail($"Script1 failed: {failure.Error}");
        }
        
        Assert.True(result is Result<Time>.Success);
        
        if (result is Result<Time>.Success success)
        {
            Assert.True(success.Value.Seconds > 0);
            Assert.True(scenario.Train.CurrentSpeed.MetersPerSecond <= scenario.Route.FinalSpeedLimit.MetersPerSecond);
        }
    }
    
    [Fact]
    public void Script2()
    {
        var scenario = TestDataFactory.CreateScript2();
        var result = scenario.Route.Simulate(scenario.Train);
        
        Assert.True(result is Result<Time>.Failure);
        var failureResult = result as Result<Time>.Failure;
        Assert.NotNull(failureResult);
        Assert.Contains("Превышена конечная скорость", failureResult.Error);
    }
    
    [Fact]
    public void Script3()
    {
        var scenario = TestDataFactory.CreateScript3();
        var result = scenario.Route.Simulate(scenario.Train);
        
        if (result is Result<Time>.Failure failure)
        {
            Assert.Fail($"Script3 failed: {failure.Error}");
        }
        
        Assert.True(result is Result<Time>.Success);
        
        if (result is Result<Time>.Success success)
        {
            Assert.True(success.Value.Seconds > 0);
            Assert.True(success.Value.Seconds > 60);
        }
    }
    
    [Fact]
    public void Script4()
    {
        var scenario = TestDataFactory.CreateScript4();
        var result = scenario.Route.Simulate(scenario.Train);
        
        Assert.True(result is Result<Time>.Failure);
        var failureResult = result as Result<Time>.Failure;
        Assert.NotNull(failureResult);
        Assert.Contains("Превышена скорость для станции", failureResult.Error);
    }
    
    [Fact]
    public void Script5()
    {
        var scenario = TestDataFactory.CreateScript5();
        var result = scenario.Route.Simulate(scenario.Train);
        
        Assert.True(result is Result<Time>.Failure);
        var failureResult = result as Result<Time>.Failure;
        Assert.NotNull(failureResult);
        Assert.Contains("Превышена скорость для станции", failureResult.Error);
    }
    
    [Fact]
    public void Script6()
    {
        var scenario = TestDataFactory.CreateScript6();
        var result = scenario.Route.Simulate(scenario.Train);
        
        if (result is Result<Time>.Failure failure)
        {
            Assert.Fail($"Script6 failed: {failure.Error}");
        }
        
        Assert.True(result is Result<Time>.Success);
        
        if (result is Result<Time>.Success success)
        {
            Assert.True(success.Value.Seconds > 0);
            Assert.True(scenario.Train.CurrentSpeed.MetersPerSecond <= scenario.Route.FinalSpeedLimit.MetersPerSecond);
        }
    }
    
    [Fact]
    public void Script7()
    {
        var scenario = TestDataFactory.CreateScript7();
        var result = scenario.Route.Simulate(scenario.Train);
        
        Assert.True(result is Result<Time>.Failure);
        var failureResult = result as Result<Time>.Failure;
        Assert.NotNull(failureResult);
        Assert.Contains("не может начать движение", failureResult.Error);
    }
    
    [Fact]
    public void Script8()
    {
        var scenario = TestDataFactory.CreateScript8();
        var result = scenario.Route.Simulate(scenario.Train);
        
        if (result is Result<Time>.Failure failure)
        {
            Assert.Fail($"Script8 failed: {failure.Error}");
        }
        
        Assert.True(result is Result<Time>.Success);
    }
}
