using Itmo.ObjectOrientedProgramming.Lab1.Models.Routes;
using Itmo.ObjectOrientedProgramming.Lab1.Models.ValueObjects;
using Itmo.ObjectOrientedProgramming.Lab1.Results;
using Xunit;

namespace Itmo.ObjectOrientedProgramming.Lab1.Tests;

public class TestSegment
{
    [Fact]
    public void RegularPath_ShouldReturnSuccess()
    {
        // arrange
        var train = TestDataFactory.CreateStandardTrain();
        train.ApplyForce(new Force(1000));
        var segment = new RegularPath(new Distance(100));

        // act
        var result = segment.Pass(train);

        // assert
        var success = Assert.IsType<SegmentPassResult.Success>(result);
        Assert.True(success.Time.Value > 0);
    }

    [Fact]
    public void RegularPath_ShouldFail_WhenTrainCannotMove()
    {
        // arrange
        var train = TestDataFactory.CreateStandardTrain();
        var segment = new RegularPath(new Distance(100));

        // act
        var result = segment.Pass(train);

        // assert
        Assert.IsType<SegmentPassResult.Failure>(result);
    }

    [Fact]
    public void Station_ShouldResetAcceleration()
    {
        // arrange
        var train = TestDataFactory.CreateStandardTrain();
        train.ApplyForce(new Force(2000));
        var station = new Station(new Time(5), new Speed(40), new Time(2));

        // act
        var result = station.Pass(train);

        // assert
        var success = Assert.IsType<SegmentPassResult.Success>(result);
        Assert.Equal(0, train.CurrentAcceleration.Value, 5);
        Assert.True(success.Time.Value > 0);
    }

    [Fact]
    public void PowerPath_ShouldFail_WhenForceExceedsLimit()
    {
        // arrange
        var train = TestDataFactory.CreateCustomTrain(maxForce: 1000);
        var segment = new PowerPath(new Distance(100), new Force(5000));

        // act
        var result = segment.Pass(train);

        // assert
        Assert.IsType<SegmentPassResult.Failure>(result);
    }
}