using Itmo.ObjectOrientedProgramming.Lab1.Models.ValueObjects;
using Itmo.ObjectOrientedProgramming.Lab1.Results;

namespace Itmo.ObjectOrientedProgramming.Lab1.Models.Routes;

public class PowerPath : IRouteSegment
{
    private readonly Distance _length;
    private readonly Force _appliedForce;

    public PowerPath(Distance length, Force appliedForce)
    {
        _length = length;
        _appliedForce = appliedForce;
    }

    public SegmentPassResult Pass(Train train)
    {
        var forceResult = train.ApplyForce(_appliedForce);
        if (forceResult is ApplyForceResult.Failure f)
            return new SegmentPassResult.Failure($"Сила не применена: {f.Reason}");

        var timeResult = train.CalculatePassageTime(_length);
        if (timeResult is TrainPassageTimeResult.Success success)
            return new SegmentPassResult.Success(success.Time);

        if (timeResult is TrainPassageTimeResult.Failure failure)
            return new SegmentPassResult.Failure(failure.Reason);

        return new SegmentPassResult.Failure("Ошибка");
    }
}