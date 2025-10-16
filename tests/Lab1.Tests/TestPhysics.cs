using Itmo.ObjectOrientedProgramming.Lab1.Models.ValueObjects;
using Itmo.ObjectOrientedProgramming.Lab1.Results;
using Xunit;

namespace Itmo.ObjectOrientedProgramming.Lab1.Tests;

public class TestPhysics
{
    [Fact]
    public void Train_Acceleration_PhysicsLaws()
    {
        var train = TestDataFactory.CreateCustomTrain(mass: 1000, maxForce: 5000);
        var force = new Force(1000);
        var expectedAcceleration = 1.0;
        
        train.ApplyForce(force);
        
        Assert.Equal(expectedAcceleration, train.CurrentAcceleration.MetersPerSecondSquared, 2);
    }
    
    [Fact]
    public void Train_Speed_IncreaseWithTime()
    {
        var train = TestDataFactory.CreateStandardTrain();
        train.ApplyForce(new Force(1000));
        var initialSpeed = train.CurrentSpeed;
        var distance = new Distance(50);
        
        var result = train.CalculatePassageTime(distance);
        
        Assert.True(result is Result<Time>.Success);
        Assert.True(train.CurrentSpeed > initialSpeed);
        
        var expectedSpeed = 10.1;
        Assert.Equal(expectedSpeed, train.CurrentSpeed.MetersPerSecond, 1);
    }
    
    [Fact]
    public void PowerPath_Acceleration()
    {
        var train = TestDataFactory.CreateStandardTrain();
        var accelerationPath = TestDataFactory.CreateAccelerationPath(200, 2000);
        
        var result = accelerationPath.Pass(train);
        
        Assert.True(result is Result<Time>.Success);
        Assert.NotEqual(Acceleration.Zero, train.CurrentAcceleration);
    }
    
    [Fact]
    public void RegularPath_RemoveAcceleration()
    {
        var train = TestDataFactory.CreateStandardTrain();
        train.ApplyForce(new Force(2000));
        
        // Сначала разгоним поезд
        var accelerationResult = train.CalculatePassageTime(new Distance(20));
        Assert.True(accelerationResult is Result<Time>.Success);
        
        var regularPath = TestDataFactory.CreateRegularPath(100);
        var result = regularPath.Pass(train);
        
        if (result is Result<Time>.Failure failure)
        {
            Assert.Fail($"RegularPath_RemoveAcceleration failed: {failure.Error}");
        }
        
        Assert.True(result is Result<Time>.Success);
        Assert.Equal(Acceleration.Zero, train.CurrentAcceleration);
    }
    
    [Fact]
    public void Station_StopAndRestart()
    {
        var train = TestDataFactory.CreateStandardTrain();
        train.ApplyForce(new Force(1500));
        
        train.CalculatePassageTime(new Distance(100));
        var station = TestDataFactory.CreateStation(30, 20);
        
        var result = station.Pass(train);
        
        Assert.True(result is Result<Time>.Success);
        Assert.True(train.CurrentSpeed.MetersPerSecond >= 0);
    }
}
