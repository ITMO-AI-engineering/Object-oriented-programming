using Itmo.ObjectOrientedProgramming.Lab1.Results;

namespace Itmo.ObjectOrientedProgramming.Lab1.Models.Routes;

public interface IRouteSegment
{
    SegmentPassResult Pass(Train train);
}