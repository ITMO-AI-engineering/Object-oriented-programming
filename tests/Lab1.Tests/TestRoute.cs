using Itmo.ObjectOrientedProgramming.Lab1.Models;
using Itmo.ObjectOrientedProgramming.Lab1.Models.Routes;
using Itmo.ObjectOrientedProgramming.Lab1.Models.ValueObjects;
using Itmo.ObjectOrientedProgramming.Lab1.Results;
using Xunit;

namespace Itmo.ObjectOrientedProgramming.Lab1.Tests;

public class TestRoute
{
    [Fact]
    public void Route_EmptySegments()
    {
        Assert.Throws<ArgumentException>(() =>
            new Route(new List<IRouteSegment>(), new Speed(30)));
    }

    [Fact]
    public void Route_NullTrain()
    {
        var route = new Route(
            new List<IRouteSegment> { new RegularPath(new Distance(100)) },
            new Speed(30));

        Assert.Throws<ArgumentNullException>(() => route.Pass(null!));
    }

    [Fact]
    public void Route_ValidPass()
    {
        var train = TestDataFactory.CreateStandardTrain();

        var segments = new List<IRouteSegment>
        {
            new PowerPath(new Distance(100), new Force(2000)),
            new RegularPath(new Distance(50)),
        };

        var route = new Route(segments, new Speed(30));
        var result = route.Pass(train);

        var success = Assert.IsType<ResultWithTime.Success>(result);
        Assert.True(success.Time.Value > 0);
    }
}