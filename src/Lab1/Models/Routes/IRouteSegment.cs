using Itmo.ObjectOrientedProgramming.Lab1.Results;

namespace Itmo.ObjectOrientedProgramming.Lab1.Models.Routes;

public interface IRouteSegment
{
    ResultWithTime Pass(Train train);
}