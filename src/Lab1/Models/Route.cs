using Itmo.ObjectOrientedProgramming.Lab1.Models.Routes;
using Itmo.ObjectOrientedProgramming.Lab1.Models.ValueObjects;
using Itmo.ObjectOrientedProgramming.Lab1.Results;

namespace Route;

public class Route
{
    private readonly IReadOnlyCollection<IRouteSegment> _segments;
    private readonly Speed _finalSpeedLimit;

    public Route(IReadOnlyCollection<IRouteSegment> segments, Speed finalSpeedLimit)
    {
        if (segments.Count == 0)
            throw new ArgumentException("Дорога должна состоять хоть из одного сегмента", nameof(segments));

        _segments = segments;
        _finalSpeedLimit = finalSpeedLimit;
    }

    public RoutePassResult Pass(Train train)
    {
        var totalTime = Time.Zero;

        foreach (var segment in _segments)
        {
            var seg = segment.Pass(train);
            if (seg is SegmentPassResult.Failure f)
                return new RoutePassResult.Failure("Прохождение сегмента не удалось: " + f.Reason);

            var s = (SegmentPassResult.Success)seg;
            totalTime = new Time(totalTime.Value + s.Time.Value);
        }

        if (train.CurrentSpeed > _finalSpeedLimit)
            return new RoutePassResult.Failure("Финаловая скорость слишком велика для поезда");

        return new RoutePassResult.Success(totalTime);
    }
}
