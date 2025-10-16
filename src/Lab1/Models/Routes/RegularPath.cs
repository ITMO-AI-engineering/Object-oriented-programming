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
    
    public Result<Time> Pass(Train train)
    {
        train.ResetAcceleration();
        return train.CalculatePassageTime(Length);
    }
}