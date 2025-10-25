using Itmo.ObjectOrientedProgramming.Lab1.Models.ValueObjects;
using Itmo.ObjectOrientedProgramming.Lab1.Results;
using Xunit;

namespace Itmo.ObjectOrientedProgramming.Lab1.Tests;

public class TestPhysics
{
    [Fact]
    public void ApplyForce_ShouldSetAcceleration_WhenForceIsApplied()
    {
        // arrange
        var train = TestDataFactory.CreateCustomTrain(mass: 1000, maxForce: 5000); 
        var force = new Force(1000);
        const double expectedAcceleration = 1.0;

        // act
        var result = train.ApplyForce(force);

        // assert
        Assert.IsType<ApplyForceResult.Success>(result);
        Assert.Equal(expectedAcceleration, train.CurrentAcceleration.Value, precision: 5);
    }

    [Fact]
    public void ApplyForce_ShouldFail_WhenForceExceedsMax()
    {
        // arrange
        var train = TestDataFactory.CreateCustomTrain(maxForce: 1000);
        var tooBigForce = new Force(50000);

        // act
        var result = train.ApplyForce(tooBigForce);

        // assert
        Assert.IsType<ApplyForceResult.Failure>(result);
    }

    [Fact]
    public void CalculatePassageTime_ShouldFail_WhenNoSpeedAndNoAcceleration()
    {
        // arrange
        var train = TestDataFactory.CreateStandardTrain(); 
        var length = new Distance(100);

        // act
        var result = train.CalculatePassageTime(length);

        // assert
        Assert.IsType<TrainPassageTimeResult.Failure>(result);
    }

    [Fact]
    public void CalculatePassageTime_ShouldSucceed_WithPositiveForce()
    {
        // arrange
        var train = TestDataFactory.CreateStandardTrain();
        var force = new Force(2000);
        var length = new Distance(100);

        var apply = train.ApplyForce(force);
        Assert.IsType<ApplyForceResult.Success>(apply);

        // act
        var res = train.CalculatePassageTime(length);

        // assert
        var ok = Assert.IsType<TrainPassageTimeResult.Success>(res);
        Assert.True(ok.Time.Value > 0);
    }

    [Fact]
    public void CalculatePassageTime_ShouldRespectMaxSpeedCap()
    {
        // arrange
        var train = TestDataFactory.CreateCustomTrain(maxForce: 200000); 
        var force = new Force(100000); 
        var length = new Distance(10000);

        var apply = train.ApplyForce(force);
        Assert.IsType<ApplyForceResult.Success>(apply);

        // act
        var res = train.CalculatePassageTime(length);

        // assert
        var ok = Assert.IsType<TrainPassageTimeResult.Success>(res);
        Assert.True(ok.Time.Value > 0);
        Assert.True(train.CurrentSpeed.Value <= train.MaxSpeed.Value);
    }
}