using Itmo.ObjectOrientedProgramming.Lab1.Models.Routes;
using Itmo.ObjectOrientedProgramming.Lab1.Models.ValueObjects;
using Itmo.ObjectOrientedProgramming.Lab1.Results;
using Xunit;

namespace Itmo.ObjectOrientedProgramming.Lab1.Tests;

public class TestSegment
{
    [Fact]
    public void RegularPath_NotResetAcceleration()
    {
        var train = TestDataFactory.CreateStandardTrain();
        train.ApplyForce(new Force(1000));

        var accelerationResult = train.CalculatePassageTime(new Distance(10));
        Assert.True(accelerationResult is ResultWithTime.Success);

        var before = train.CurrentAcceleration;

        var path = new RegularPath(new Distance(100));
        var result = path.Pass(train);

        if (result is ResultWithTime.Failure)
            Assert.Fail("RegularPath_NotResetAcceleration failed");

        Assert.True(result is ResultWithTime.Success);
        Assert.Equal(before, train.CurrentAcceleration); 
    }
    
    [Fact]
    public void PowerPath_ValidForce()
    {
        var train = TestDataFactory.CreateStandardTrain();
        var path = new PowerPath(new Distance(100), new Force(2000));
        
        var result = path.Pass(train);
        
        Assert.True(result is ResultWithTime.Success);
        Assert.NotEqual(Acceleration.Zero, train.CurrentAcceleration);
    }
    
    [Fact]
    public void PowerPath_ExcessiveForce()
    {
        var train = TestDataFactory.CreateStandardTrain();
        var path = new PowerPath(new Distance(100), new Force(6000)); 

        var result = path.Pass(train);

        Assert.IsType<ResultWithTime.Failure>(result);
        Assert.Equal(Acceleration.Zero, train.CurrentAcceleration); 
    }
    
    [Fact]
    public void Station_WithinLimit()
    {
        var train = TestDataFactory.CreateStandardTrain();
        train.ApplyForce(new Force(500));

        var accelerationResult = train.CalculatePassageTime(new Distance(50));
        Assert.True(accelerationResult is ResultWithTime.Success);
        
        var station = new Station(new Time(60), new Speed(20));
        var result = station.Pass(train);
        
        Assert.True(result is ResultWithTime.Success);
    }
    
    [Fact]
    public void Station_ExceedsLimit()
    {
        var train = TestDataFactory.CreateStandardTrain();
        train.ApplyForce(new Force(4000));
        var moved = train.CalculatePassageTime(new Distance(200));
        Assert.True(moved is ResultWithTime.Success);

        var station = new Station(new Time(60), new Speed(5)); 

        var result = station.Pass(train);

        Assert.IsType<ResultWithTime.Failure>(result); 
    }
    
    [Fact]
    public void Station_ResetAcceleration()
    {
        var train = TestDataFactory.CreateStandardTrain();
        train.ApplyForce(new Force(1000));

        var accelerationResult = train.CalculatePassageTime(new Distance(50));
        Assert.True(accelerationResult is ResultWithTime.Success);
        
        var station = new Station(new Time(60), new Speed(15));
        var result = station.Pass(train);
        
        Assert.True(result is ResultWithTime.Success);
        Assert.Equal(Acceleration.Zero, train.CurrentAcceleration);
    }
}