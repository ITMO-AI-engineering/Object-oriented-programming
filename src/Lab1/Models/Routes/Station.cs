using Itmo.ObjectOrientedProgramming.Lab1.Models.ValueObjects;
using Itmo.ObjectOrientedProgramming.Lab1.Results;

namespace Itmo.ObjectOrientedProgramming.Lab1.Models.Routes;

public record Station : IRouteSegment
{
    public Time BoardingTime { get; }
    public Speed SpeedLimit { get; }
    public Time AdditionalTime { get; }

    public Station(Time boardingTime, Speed speedLimit, Time additionalTime)
    {
        BoardingTime = boardingTime;
        SpeedLimit = speedLimit;
        AdditionalTime = additionalTime;
    }

    public Station(Time boardingTime, Speed speedLimit)
        : this(boardingTime, speedLimit, new Time(10))
    {
    }

    public SegmentPassResult Pass(Train train)
    {
        if (train.CurrentSpeed > SpeedLimit)
            return new SegmentPassResult.Failure("Скорость поезда превышает допустимую");

        var totalTime = new Time(BoardingTime.Value + AdditionalTime.Value);

        train.ResetAcceleration();

        return new SegmentPassResult.Success(totalTime);
    }
}