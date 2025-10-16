using Itmo.ObjectOrientedProgramming.Lab1.Models.Routes;
using Itmo.ObjectOrientedProgramming.Lab1.Models.ValueObjects;

namespace Itmo.ObjectOrientedProgramming.Lab1.Models;

public class RouteBuilder
{
    private readonly List<IRouteSegment> _segments = new();
    private Speed _finalSpeedLimit = new Speed(0);
    
    public RouteBuilder AddRegularPath(double meters)
    {
        _segments.Add(new RegularPath(new Distance(meters)));
        return this;
    }
    
    public RouteBuilder AddPowerPath(double meters, double force)
    {
        _segments.Add(new PowerPath(new Distance(meters), new Force(force)));
        return this;
    }
    
    public RouteBuilder AddStation(double boardingTimeSeconds, double speedLimit, double additionalTime = 10)
    {
        _segments.Add(new Station(new Time(boardingTimeSeconds), new Speed(speedLimit), new Time(additionalTime)));
        return this;
    }
    
    public RouteBuilder WithFinalSpeedLimit(double speedLimit)
    {
        _finalSpeedLimit = new Speed(speedLimit);
        return this;
    }
    
    public Route Build()
    {
        if (_segments.Count == 0)
        {
            throw new InvalidOperationException("Маршрут должен содержать хотя бы один сегмент");
        }
            
        return new Route(_segments, _finalSpeedLimit);
    }
    
    public RouteBuilder Reset()
    {
        _segments.Clear();
        _finalSpeedLimit = new Speed(0);
        return this;
    }
}