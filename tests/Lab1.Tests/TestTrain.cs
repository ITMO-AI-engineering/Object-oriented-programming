using Itmo.ObjectOrientedProgramming.Lab1.Models.ValueObjects;
using Itmo.ObjectOrientedProgramming.Lab1.Results;
using Xunit;

namespace Itmo.ObjectOrientedProgramming.Lab1.Tests;

public class TestTrain
{
    [Fact]
    public void ApplyForce_ShouldFail_WhenExceedsMax()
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
    public void ApplyForce_ShouldSetAcceleration()
    {
        // arrange
        var train = TestDataFactory.CreateCustomTrain(mass: 1000, maxForce: 10000);
        var force = new Force(2000);
        const double expectedAcceleration = 2.0;

        // act
        var result = train.ApplyForce(force);

        // assert
        Assert.IsType<ApplyForceResult.Success>(result);
        Assert.Equal(expectedAcceleration, train.CurrentAcceleration.Value, precision: 5);
    }

    [Fact]
    public void Reset_ShouldZeroSpeedAndAcceleration()
    {
        // arrange
        var train = TestDataFactory.CreateStandardTrain();
        train.ApplyForce(new Force(2000));
        train.CalculatePassageTime(new Distance(50));

        // act
        train.Reset();

        // assert
        Assert.Equal(0, train.CurrentSpeed.Value, 5);
        Assert.Equal(0, train.CurrentAcceleration.Value, 5);
    }
}