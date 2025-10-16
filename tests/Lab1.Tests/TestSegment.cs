using Itmo.ObjectOrientedProgramming.Lab1.Models.Routes;
using Itmo.ObjectOrientedProgramming.Lab1.Models.ValueObjects;
using Itmo.ObjectOrientedProgramming.Lab1.Results;
using Xunit;

namespace Itmo.ObjectOrientedProgramming.Lab1.Tests;

public class TestSegment
{
    [Fact]
    public void RegularPath_ResetAcceleration()
    {
        var train = TestDataFactory.CreateStandardTrain();
        train.ApplyForce(new Force(1000));
        var path = new RegularPath(new Distance(100));
        
        var result = path.Pass(train);
        
        Assert.IsType<Result<Time>.Success>(result);
        Assert.Equal(Acceleration.Zero, train.CurrentAcceleration);
    }
    
    [Fact]
    public void PowerPath_ValidForce()
    {
        var train = TestDataFactory.CreateStandardTrain();
        var path = new PowerPath(new Distance(100), new Force(2000));
        
        var result = path.Pass(train);
        
        Assert.IsType<Result<Time>.Success>(result);
        Assert.NotEqual(Acceleration.Zero, train.CurrentAcceleration);
    }
    
    [Fact]
    public void PowerPath_ExcessiveForce()
    {
        var train = TestDataFactory.CreateStandardTrain();
        var path = new PowerPath(new Distance(100), new Force(6000));
        
        var result = path.Pass(train);
        
        Assert.IsType<Result<Time>.Failure>(result);
        var failure = (Result<Time>.Failure)result;
        Assert.Contains("Превышена максимальная допустимая сила", failure.Error);
    }
    
    [Fact]
    public void Station_WithinLimit()
    {
        var train = TestDataFactory.CreateStandardTrain();
        train.ApplyForce(new Force(500));
        var station = new Station(new Time(60), new Speed(20));
        
        var result = station.Pass(train);
        
        Assert.IsType<Result<Time>.Success>(result);
    }
    
    [Fact]
    public void Station_ExceedsLimit()
    {
        var train = TestDataFactory.CreateStandardTrain();
        train.ApplyForce(new Force(4000));
        train.PassageTime(new Distance(200));
        var station = new Station(new Time(60), new Speed(5));
        
        var result = station.Pass(train);
        
        Assert.IsType<Result<Time>.Failure>(result);
        var failure = (Result<Time>.Failure)result;
        Assert.Contains("Превышена скорость для станции", failure.Error);
    }
    
    [Fact]
    public void Station_ResetAcceleration()
    {
        var train = TestDataFactory.CreateStandardTrain();
        train.ApplyForce(new Force(1000));
        var station = new Station(new Time(60), new Speed(15));
        
        var result = station.Pass(train);
        
        Assert.IsType<Result<Time>.Success>(result);
        Assert.Equal(Acceleration.Zero, train.CurrentAcceleration);
    }
}