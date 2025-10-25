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
        if (segments.Count == 0)
            throw new ArgumentException("Дорога должна состоять хоть из одного сегмента", nameof(segments));

        if (finalSpeedLimit is null)
            throw new ArgumentNullException(nameof(finalSpeedLimit));

        if (finalSpeedLimit.Value < 0)
            throw new ArgumentOutOfRangeException(nameof(finalSpeedLimit), "Финальная скорость не может быть отрицательной");

        _segments = segments;
        _finalSpeedLimit = finalSpeedLimit;
    }

    public RoutePassResult Pass(Train train)
    {
        if (train is null)
            throw new ArgumentNullException(nameof(train));

        var totalTime = Time.Zero;

        foreach (var segment in _segments)
        {
            var segmentResult = segment.Pass(train);

            if (segmentResult is SegmentPassResult.Failure failureResult)
                return new RoutePassResult.Failure("Прохождение сегмента не удалось: " + failureResult.Reason);

            if (segmentResult is not SegmentPassResult.Success successResult)
                return new RoutePassResult.Failure("Неизвестный результат прохождения сегмента");

            totalTime = new Time(totalTime.Value + successResult.Time.Value);
        }

        if (train.CurrentSpeed > _finalSpeedLimit)
            return new RoutePassResult.Failure("Финальная скорость слишком велика для поезда");

        return new RoutePassResult.Success(totalTime);
    }
}