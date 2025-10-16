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
    
    public Result<Time> Pass(Train train)
    {
        Result<Unit> forceResult = train.ApplyForce(AppliedForce);
        if (forceResult is Result<Unit>.Failure failure)
        {
            return new Result<Time>.Failure(failure.Error);
        }
            
        return train.CalculatePassageTime(Length);
    }
}