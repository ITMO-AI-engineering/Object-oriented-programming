using Itmo.ObjectOrientedProgramming.Lab1.Models.ValueObjects;
using Itmo.ObjectOrientedProgramming.Lab1.Results;

namespace Itmo.ObjectOrientedProgramming.Lab1.Models.Routes;

public class Station : IRouteSegment
{
    private readonly Time _boardingTime;
    private readonly Time _additionalTime;
    private readonly Speed _speedLimit;

    public Station(Time boardingTime, Speed speedLimit, Time additionalTime)
    {
        _boardingTime = boardingTime;
        _speedLimit = speedLimit;
        _additionalTime = additionalTime;
    }

    public SegmentPassResult Pass(Train train)
    {
        if (train.CurrentSpeed > _speedLimit)
            return new SegmentPassResult.Failure();

        var total = new Time(_boardingTime.Value + _additionalTime.Value);

        train.ResetAcceleration();

        return new SegmentPassResult.Success(total);
    }
}