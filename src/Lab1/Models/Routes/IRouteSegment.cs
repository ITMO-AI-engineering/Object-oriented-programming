using Itmo.ObjectOrientedProgramming.Lab1.Models.ValueObjects;
using Itmo.ObjectOrientedProgramming.Lab1.Results;

namespace Itmo.ObjectOrientedProgramming.Lab1.Models.Routes;

public interface IRouteSegment
{
    Result<Time> Pass(Train train);
}