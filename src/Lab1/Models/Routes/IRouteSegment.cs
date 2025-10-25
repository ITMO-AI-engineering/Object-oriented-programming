using Itmo.ObjectOrientedProgramming.Lab1.Results;

namespace IRoutesegment;

public interface IRouteSegment
{
    SegmentPassResult Pass(Train train);
}