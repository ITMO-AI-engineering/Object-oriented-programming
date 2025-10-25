using Itmo.ObjectOrientedProgramming.Lab1.Models.ValueObjects;
using Itmo.ObjectOrientedProgramming.Lab1.Results;

namespace Itmo.ObjectOrientedProgramming.Lab1.Models.Routes;

public class RegularPath : IRouteSegment
{
    public Distance Length { get; }

    public RegularPath(Distance length)
    {
        Length = length;
    }

    public SegmentPassResult Pass(Train train)
    {
        var res = train.CalculatePassageTime(Length);

        if (res is TrainPassageTimeResult.Success success)
            return new SegmentPassResult.Success(success.Time);

        if (res is TrainPassageTimeResult.Failure failure)
            return new SegmentPassResult.Failure(failure.Reason);

        return new SegmentPassResult.Failure("Ошибка");
    }
}