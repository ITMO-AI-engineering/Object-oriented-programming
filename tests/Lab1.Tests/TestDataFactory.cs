using Itmo.ObjectOrientedProgramming.Lab1.Models;
using Itmo.ObjectOrientedProgramming.Lab1.Models.Routes;
using Itmo.ObjectOrientedProgramming.Lab1.Models.ValueObjects;

namespace Itmo.ObjectOrientedProgramming.Lab1.Tests;

public static class TestDataFactory
{
    public static Train CreateStandardTrain()
    {
        return new Train(
            new Mass(1000),
            new Speed(50),
            new Force(5000),
            new Time(0.1));
    }

    public static Train CreateCustomTrain(double mass = 1000, double maxSpeed = 50, double maxForce = 5000, double precision = 0.1)
    {
        return new Train(
            new Mass(mass),
            new Speed(maxSpeed),
            new Force(maxForce),
            new Time(precision));
    }

    public static RegularPath CreateRegularPath(double meters)
    {
        return new RegularPath(new Distance(meters));
    }

    public static PowerPath CreateAccelerationPath(double meters, double force)
    {
        return new PowerPath(new Distance(meters), new Force(force));
    }

    public static PowerPath CreateBrakingPath(double meters, double force)
    {
        return new PowerPath(new Distance(meters), new Force(-force));
    }

    public static Station CreateStation(double boardingTime = 60, double speedLimit = 10, double additionalTime = 10)
    {
        return new Station(new Time(boardingTime), new Speed(speedLimit), new Time(additionalTime));
    }

    public static (Train Train, Route Route) CreateScript1()
    {
        var train = CreateStandardTrain();
        var segments = new List<IRouteSegment>
        {
            new PowerPath(new Distance(120), new Force(1200)),
            new RegularPath(new Distance(300)),
            new PowerPath(new Distance(60), new Force(-600)),
            new RegularPath(new Distance(100)),
        };
        var route = new Route(segments, new Speed(50));
        return (train, route);
    }

    public static (Train Train, Route Route) CreateScript2()
    {
        var train = CreateStandardTrain();
        var segments = new List<IRouteSegment>
        {
            new PowerPath(new Distance(1000), new Force(4000)),
            new RegularPath(new Distance(500)),
        };
        var route = new Route(segments, new Speed(10));
        return (train, route);
    }

    public static (Train Train, Route Route) CreateScript3()
    {
        var train = CreateStandardTrain();
        var segments = new List<IRouteSegment>
        {
            new PowerPath(new Distance(50), new Force(1500)),
            new RegularPath(new Distance(200)),
            new Station(new Time(60), new Speed(50), new Time(10)),
            new RegularPath(new Distance(300)),
        };
        var route = new Route(segments, new Speed(50));
        return (train, route);
    }

    public static (Train Train, Route Route) CreateScript4()
    {
        var train = CreateStandardTrain();
        var segments = new List<IRouteSegment>
        {
            new PowerPath(new Distance(500), new Force(4000)),
            new Station(new Time(60), new Speed(10), new Time(10)),
            new RegularPath(new Distance(300)),
        };
        var route = new Route(segments, new Speed(30));
        return (train, route);
    }

    public static (Train Train, Route Route) CreateScript5()
    {
        var train = CreateStandardTrain();
        var segments = new List<IRouteSegment>
        {
            new PowerPath(new Distance(1000), new Force(4000)),
            new RegularPath(new Distance(200)),
            new Station(new Time(60), new Speed(20), new Time(10)),
            new RegularPath(new Distance(300)),
        };
        var route = new Route(segments, new Speed(15));
        return (train, route);
    }

    public static (Train Train, Route Route) CreateScript6()
    {
        var train = CreateStandardTrain();
        var segments = new List<IRouteSegment>
        {
            new PowerPath(new Distance(50), new Force(1500)),
            new RegularPath(new Distance(200)),
            new PowerPath(new Distance(50), new Force(-1000)),
            new Station(new Time(60), new Speed(50), new Time(10)),
            new RegularPath(new Distance(200)),
            new PowerPath(new Distance(80), new Force(1200)),
            new RegularPath(new Distance(150)),
            new PowerPath(new Distance(80), new Force(-800)),
        };
        var route = new Route(segments, new Speed(50));
        return (train, route);
    }

    public static (Train Train, Route Route) CreateScript7()
    {
        var train = CreateStandardTrain();
        var segments = new List<IRouteSegment>
        {
            new RegularPath(new Distance(1000)),
        };
        var route = new Route(segments, new Speed(30));
        return (train, route);
    }

    public static (Train Train, Route Route) CreateScript8()
    {
        var train = CreateStandardTrain();
        var segments = new List<IRouteSegment>
        {
            new PowerPath(new Distance(800), new Force(2500)),
            new PowerPath(new Distance(150), new Force(-500)),
            new Station(new Time(5), new Speed(400), new Time(0)),
            new RegularPath(new Distance(100)),
        };
        var route = new Route(segments, new Speed(500));
        return (train, route);
    }
}
