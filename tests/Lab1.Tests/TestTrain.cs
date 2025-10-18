using Itmo.ObjectOrientedProgramming.Lab1.Models.ValueObjects;
using Itmo.ObjectOrientedProgramming.Lab1.Results;
using Xunit;

namespace Itmo.ObjectOrientedProgramming.Lab1.Tests;

public class TestTrain
{
    [Fact]
    public void Train_InitialState()
    {
        var train = TestDataFactory.CreateStandardTrain();

        Assert.Equal(Speed.Zero, train.CurrentSpeed);
        Assert.Equal(Acceleration.Zero, train.CurrentAcceleration);
        Assert.Equal(1000, train.Mass.Value);
        Assert.Equal(50, train.MaxSpeed.Value);
    }

    [Fact]
    public void Train_ApplyValidForce()
    {
        var train = TestDataFactory.CreateStandardTrain();
        var result = train.ApplyForce(new Force(1000));

        Assert.True(result is Result.Success);
        Assert.NotEqual(Acceleration.Zero, train.CurrentAcceleration);
    }

    [Fact]
    public void Train_ApplyExcessiveForce()
    {
        var train = TestDataFactory.CreateStandardTrain();
        var result = train.ApplyForce(new Force(6000));

        Assert.True(result is Result.Failure);
        Assert.Equal(Acceleration.Zero, train.CurrentAcceleration);
    }

    [Fact]
    public void Train_CalculatePassageTime_WithAcceleration()
    {
        var train = TestDataFactory.CreateStandardTrain();
        train.ApplyForce(new Force(1000));

        var result = train.CalculatePassageTime(new Distance(100));

        Assert.True(result is ResultWithTime.Success);
        Assert.True(train.CurrentSpeed.Value > 0);
    }

    [Fact]
    public void Train_CalculatePassageTime_NoAcceleration()
    {
        var train = TestDataFactory.CreateStandardTrain();

        var result = train.CalculatePassageTime(new Distance(100));

        Assert.True(result is ResultWithTime.Failure);
    }

    [Fact]
    public void Train_Reset()
    {
        var train = TestDataFactory.CreateStandardTrain();
        train.ApplyForce(new Force(1000));
        train.CalculatePassageTime(new Distance(50));

        train.Reset();

        Assert.Equal(Speed.Zero, train.CurrentSpeed);
        Assert.Equal(Acceleration.Zero, train.CurrentAcceleration);
    }
}
