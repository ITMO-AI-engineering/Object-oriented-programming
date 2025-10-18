using Itmo.ObjectOrientedProgramming.Lab1.Models.ValueObjects;
using Itmo.ObjectOrientedProgramming.Lab1.Results;

namespace Itmo.ObjectOrientedProgramming.Lab1.Models.Routes;

public class PowerPath : IRouteSegment
{
    public Distance Length { get; }
    public Force AppliedForce { get; }

    public PowerPath(Distance length, Force appliedForce)
    {
        Length = length;
        AppliedForce = appliedForce;
    }

    public ResultWithTime Pass(Train train)
    {
        Result forceResult = train.ApplyForce(AppliedForce);
        if (forceResult is Result.Failure)
            return new ResultWithTime.Failure();

        return train.CalculatePassageTime(Length);
    }
}