using Itmo.ObjectOrientedProgramming.Lab1.Models;
using Itmo.ObjectOrientedProgramming.Lab1.Models.Routes;
using Itmo.ObjectOrientedProgramming.Lab1.Models.ValueObjects;
using Itmo.ObjectOrientedProgramming.Lab1.Results;
using Xunit;

namespace Itmo.ObjectOrientedProgramming.Lab1.Tests;

public class TestRoute
{
    [Fact]
    public void Route_WithSegments_ShouldReturnTotalTime()
    {
        // arrange
        var train = TestDataFactory.CreateStandardTrain();
        var segments = new IRouteSegment[]
        {
            new RegularPath(new Distance(50)),
            new PowerPath(new Distance(100), new Force(2000)),
            new Station(new Time(5), new Speed(40), new Time(2)),
        };
        var route = new Route(segments, new Speed(40)); 

        train.ApplyForce(new Force(2000));

        // act
        var result = route.Pass(train);

        // assert
        var success = Assert.IsType<RoutePassResult.Success>(result);
        Assert.True(success.Time.Value > 0); 
    }

    [Fact]
    public void Route_ShouldFail_WhenSegmentFails()
    {
        // arrange
        var train = TestDataFactory.CreateCustomTrain(maxForce: 1000);
        IRouteSegment[] segments = new IRouteSegment[]
        {
            new PowerPath(new Distance(100), new Force(50000)),
        };
        var route = new Route(segments, new Speed(40)); 

        // act
        var result = route.Pass(train);

        // assert
        Assert.IsType<RoutePassResult.Failure>(result);
    }
}