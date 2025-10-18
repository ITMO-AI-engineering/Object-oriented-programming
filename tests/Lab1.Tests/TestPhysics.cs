using Itmo.ObjectOrientedProgramming.Lab1.Models.ValueObjects;
using Itmo.ObjectOrientedProgramming.Lab1.Results;
using Xunit;

namespace Itmo.ObjectOrientedProgramming.Lab1.Tests;

public class TestPhysics
{
    [Fact]
    public void Train_Acceleration()
    {
        var train = TestDataFactory.CreateCustomTrain(mass: 1000, maxForce: 5000);
        var force = new Force(1000);
        var expectedAcceleration = 1.0;

        train.ApplyForce(force);
        Assert.Equal(expectedAcceleration, train.CurrentAcceleration.Value, precision: 5);
    }

    [Fact]
    public void Train_Speed_IncreaseWithTime()
    {
        var train = TestDataFactory.CreateStandardTrain();
        train.ApplyForce(new Force(1000));
        var initialSpeed = train.CurrentSpeed;
        var distance = new Distance(50);
        
        var result = train.CalculatePassageTime(distance);
        
        Assert.True(result is ResultWithTime.Success);
        Assert.True(train.CurrentSpeed > initialSpeed);
        
        var expectedSpeed = 10.1;
        Assert.Equal(expectedSpeed, train.CurrentSpeed.Value, precision: 1);
    }
    
    [Fact]
    public void PowerPath_Acceleration()
    {
        var train = TestDataFactory.CreateStandardTrain();
        var accelerationPath = TestDataFactory.CreateAccelerationPath(200, 2000);
        
        var result = accelerationPath.Pass(train);
        
        Assert.True(result is ResultWithTime.Success);
        Assert.NotEqual(Acceleration.Zero, train.CurrentAcceleration);
    }

    [Fact]
    public void RegularPath_RemoveAcceleration()
    {
        var train = TestDataFactory.CreateStandardTrain();
        train.ApplyForce(new Force(2000));

        ResultWithTime segmentResult = train.CalculatePassageTime(new Distance(20));
        Assert.True(segmentResult is ResultWithTime.Success);

        Acceleration beforeAcceleration = train.CurrentAcceleration;

        var regularPath = TestDataFactory.CreateRegularPath(100);
        ResultWithTime result = regularPath.Pass(train);

        if (result is ResultWithTime.Failure)
            Assert.Fail("RegularPath_RemoveAcceleration failed");

        Assert.True(result is ResultWithTime.Success);
        Assert.Equal(beforeAcceleration, train.CurrentAcceleration);
    }

    [Fact]
    public void Station_StopAndRestart()
    {
        var train = TestDataFactory.CreateStandardTrain();
        train.ApplyForce(new Force(1500));

        train.CalculatePassageTime(new Distance(100));
        var station = TestDataFactory.CreateStation(30, 20);

        var result = station.Pass(train);

        Assert.True(result is ResultWithTime.Success);
        Assert.True(train.CurrentSpeed.Value >= 0);
    }
}