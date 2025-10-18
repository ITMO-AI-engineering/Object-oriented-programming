using Itmo.ObjectOrientedProgramming.Lab1.Models.Routes;
using Itmo.ObjectOrientedProgramming.Lab1.Models.ValueObjects;
using Itmo.ObjectOrientedProgramming.Lab1.Results;

namespace Itmo.ObjectOrientedProgramming.Lab1.Models;

public class Route
{
    private readonly IReadOnlyCollection<IRouteSegment> _segments;
    private readonly Speed _finalSpeedLimit;

    public Route(IReadOnlyCollection<IRouteSegment> segments, Speed finalSpeedLimit)
    {
        _segments = segments ?? throw new ArgumentNullException(nameof(segments));
        if (segments.Count == 0) throw new ArgumentException("Дорога должна состоять хоть из одного сегмента", nameof(segments));
        _finalSpeedLimit = finalSpeedLimit;
    }

    public ResultWithTime Pass(Train train)
    {
        if (train == null)
            throw new ArgumentNullException(nameof(train));
        
        Time totalTime = Time.Zero;

        foreach (IRouteSegment segment in _segments)
        {
            ResultWithTime segmentResult = segment.Pass(train);
            if (segmentResult is ResultWithTime.Failure)
                return new ResultWithTime.Failure();

            var success = (ResultWithTime.Success)segmentResult;
            totalTime = new Time(totalTime.Value + success.Time.Value);
        }

        if (train.CurrentSpeed > _finalSpeedLimit)
            return new ResultWithTime.Failure();

        return new ResultWithTime.Success(totalTime);
    }
}