using Itmo.ObjectOrientedProgramming.Lab1.Models;
using Itmo.ObjectOrientedProgramming.Lab1.Models.ValueObjects;
using Itmo.ObjectOrientedProgramming.Lab1.Results;
using Xunit;

namespace Itmo.ObjectOrientedProgramming.Lab1.Tests;

public class TestRoute
{
    [Fact]
    public void Route_EmptySegments()
    {
        Assert.Throws<InvalidOperationException>(() => 
            new RouteBuilder().Build());
    }
    
    [Fact]
    public void Route_NullTrain()
    {
        var route = new RouteBuilder()
            .AddRegularPath(100)
            .WithFinalSpeedLimit(30)
            .Build();
        var result = route.Simulate(null!);
        Assert.IsType<Result<Time>.Failure>(result);
        var failure = (Result<Time>.Failure)result;
        Assert.Contains("не может быть null", failure.Error);
    }
    
    [Fact]
    public void Route_ValidSimulation()
    {
        var train = TestDataFactory.CreateStandardTrain();
        var route = new RouteBuilder()
            .AddPowerPath(100, 2000)
            .AddRegularPath(50)
            .WithFinalSpeedLimit(30)
            .Build();
        var result = route.Simulate(train);

        Assert.IsType<Result<Time>.Success>(result);
        if (result is Result<Time>.Success success)
        {
            Assert.True(success.Value.Seconds > 0);
        }
    }
    
    [Fact]
    public void RouteBuilder_Reset()
    {
        var builder = new RouteBuilder()
            .AddRegularPath(100)
            .AddPowerPath(50, 1000);
        
        builder.Reset();
        var route = builder.Build();
        
        Assert.Throws<InvalidOperationException>(() => builder.Build());
    }
}