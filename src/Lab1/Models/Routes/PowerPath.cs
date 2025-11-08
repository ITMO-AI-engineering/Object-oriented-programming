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
        var applyResult = train.ApplyForce(_appliedForce);
        if (applyResult is ApplyForceResult.Failure)
            return new SegmentPassResult.Failure();

        var timeResult = train.CalculatePassageTime(_length);
        return timeResult switch
        {
            TrainPassageTimeResult.Success success => new SegmentPassResult.Success(success.Time),
            _ => new SegmentPassResult.Failure(),
        };
    }
}