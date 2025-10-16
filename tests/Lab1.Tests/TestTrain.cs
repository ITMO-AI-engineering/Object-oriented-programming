using Itmo.ObjectOrientedProgramming.Lab1.Models.ValueObjects;
using Itmo.ObjectOrientedProgramming.Lab1.Results;
using Xunit;

namespace Itmo.ObjectOrientedProgramming.Lab1.Tests;

public class TestTrain
{
    [Fact]
    public void ApplyForce_WithinLimit()
    {
        var train = TestDataFactory.CreateStandardTrain();
        var result = train.ApplyForce(new Force(3000));
        Assert.IsType<Result<Unit>.Success>(result);
    }
    
    [Fact]
    public void ApplyForce_ExceedsLimit()
    {
        var train = TestDataFactory.CreateStandardTrain();
        var result = train.ApplyForce(new Force(6000));
        Assert.IsType<Result<Unit>.Failure>(result);
        var failure = (Result<Unit>.Failure)result;
        Assert.Contains("Превышена максимальная допустимая сила", failure.Error);
    }
    
    [Fact]
    public void PassageTime_WithAcceleration()
    {
        var train = TestDataFactory.CreateStandardTrain();
        train.ApplyForce(new Force(1000)); 
        var distance = new Distance(50);
        var result = train.CalculatePassageTime(distance);
        Assert.IsType<Result<Time>.Success>(result);
        if (result is Result<Time>.Success success)
        {
            Assert.True(success.Value.Seconds > 0);
            Assert.True(success.Value.Seconds < 100);
        }
    }
    
    [Fact]
    public void PassageTime_NoSpeedNoAcceleration()
    {
        var train = TestDataFactory.CreateStandardTrain();
        var distance = new Distance(100);
        var result = train.CalculatePassageTime(distance);
        Assert.IsType<Result<Time>.Failure>(result);
        var failure = (Result<Time>.Failure)result;
        Assert.Contains("не может начать движение", failure.Error);
    }
    
    [Fact]
    public void PassageTime_NegativeSpeed()
    {
        var train = TestDataFactory.CreateStandardTrain();
        train.ApplyForce(new Force(-1000));
        var distance = new Distance(100);
        var result = train.CalculatePassageTime(distance);
        Assert.IsType<Result<Time>.Failure>(result);
    }
    
    [Fact]
    public void Reset()
    {
        var train = TestDataFactory.CreateStandardTrain();
        train.ApplyForce(new Force(2000));
        train.Reset();
        Assert.Equal(Speed.Zero, train.CurrentSpeed);
        Assert.Equal(Acceleration.Zero, train.CurrentAcceleration);
    }
    
    [Fact]
    public void ResetAcceleration()
    {
        var train = TestDataFactory.CreateStandardTrain();
        train.ApplyForce(new Force(2000));
        train.ResetAcceleration();
        Assert.Equal(Acceleration.Zero, train.CurrentAcceleration);
    }
}