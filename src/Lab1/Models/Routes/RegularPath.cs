using Itmo.ObjectOrientedProgramming.Lab1.Models.ValueObjects;
using Itmo.ObjectOrientedProgramming.Lab1.Results;

namespace Itmo.ObjectOrientedProgramming.Lab1.Models.Routes;

public class RegularPath : IRouteSegment
{
    private Distance Length { get; }

    public RegularPath(Distance length)
    {
        Length = length;
    }

    public SegmentPassResult Pass(Train train)
    {
        var timeResult = train.CalculatePassageTime(Length);
        return timeResult switch
        {
            TrainPassageTimeResult.Success success => new SegmentPassResult.Success(success.Time),
            _ => new SegmentPassResult.Failure(),
        };
    }
}