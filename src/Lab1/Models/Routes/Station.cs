using Itmo.ObjectOrientedProgramming.Lab1.Models.ValueObjects;
using Itmo.ObjectOrientedProgramming.Lab1.Results;

namespace Itmo.ObjectOrientedProgramming.Lab1.Models.Routes;

public record Station(Time BoardingTime, Speed SpeedLimit, Time AdditionalTime) : IRouteSegment
{
    public Station(Time boardingTime, Speed speedLimit) 
        : this(boardingTime, speedLimit, new Time(10))
    {
    }
    
    public Result<Time> Pass(Train train)
    {
        if (train.CurrentSpeed > SpeedLimit)
            return new Result<Time>.Failure($"Превышена скорость для станции: {train.CurrentSpeed.MetersPerSecond} > {SpeedLimit.MetersPerSecond}");

        var totalTime = new Time(BoardingTime.Seconds + AdditionalTime.Seconds);
        train.ResetAcceleration();
        return new Result<Time>.Success(totalTime);
    }
}