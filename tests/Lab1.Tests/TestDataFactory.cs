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
        Train train = CreateStandardTrain();
        Route route = new RouteBuilder()
            .AddPowerPath(140, 2000) // Еще уменьшили расстояние и силу
            .AddRegularPath(500)
            .WithFinalSpeedLimit(30)
            .Build();
        return (train, route);
    }

    public static (Train Train, Route Route) CreateScript2()
    {
        Train train = CreateStandardTrain();
        Route route = new RouteBuilder()
            .AddPowerPath(1000, 4000)
            .AddRegularPath(500)
            .WithFinalSpeedLimit(10)
            .Build();
        return (train, route);
    }

    public static (Train Train, Route Route) CreateScript3()
    {
        Train train = CreateStandardTrain();
        Route route = new RouteBuilder()
            .AddPowerPath(50, 1500) // Уменьшили силу и расстояние
            .AddRegularPath(200)
            .AddStation(60, 15, 10)
            .AddRegularPath(300)
            .WithFinalSpeedLimit(20)
            .Build();
        return (train, route);
    }

    public static (Train Train, Route Route) CreateScript4()
    {
        Train train = CreateStandardTrain();
        Route route = new RouteBuilder()
            .AddPowerPath(500, 4000)
            .AddStation(60, 10, 10)
            .AddRegularPath(300)
            .WithFinalSpeedLimit(30)
            .Build();
        return (train, route);
    }

    public static (Train Train, Route Route) CreateScript5()
    {
        Train train = CreateStandardTrain();
        Route route = new RouteBuilder()
            .AddPowerPath(1000, 4000)
            .AddRegularPath(200)
            .AddStation(60, 20, 10)
            .AddRegularPath(300)
            .WithFinalSpeedLimit(15)
            .Build();
        return (train, route);
    }

    public static (Train Train, Route Route) CreateScript6()
    {
        Train train = CreateStandardTrain();
        Route route = new RouteBuilder()
            .AddPowerPath(50, 1500)
            .AddRegularPath(200)
            .AddPowerPath(50, -1000) // Уменьшили тормозную силу и расстояние
            .AddStation(60, 15, 10)
            .AddRegularPath(200)
            .AddPowerPath(80, 1200) // Уменьшили силу
            .AddRegularPath(150)
            .AddPowerPath(80, -800) // Уменьшили тормозную силу
            .WithFinalSpeedLimit(20)
            .Build();
        return (train, route);
    }

    public static (Train Train, Route Route) CreateScript7()
    {
        Train train = CreateStandardTrain();
        Route route = new RouteBuilder()
            .AddRegularPath(1000)
            .WithFinalSpeedLimit(30)
            .Build();
        return (train, route);
    }

    public static (Train Train, Route Route) CreateScript8()
    {
        Train train = CreateStandardTrain();
        Route route = new RouteBuilder()
            .AddPowerPath(1000, 3000)
            .AddPowerPath(1000, -3000)
            .WithFinalSpeedLimit(30)
            .Build();
        return (train, route);
    }
}
