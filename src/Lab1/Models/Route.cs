using Itmo.ObjectOrientedProgramming.Lab1.Models.Routes;
using Itmo.ObjectOrientedProgramming.Lab1.Models.ValueObjects;
using Itmo.ObjectOrientedProgramming.Lab1.Results;

namespace Itmo.ObjectOrientedProgramming.Lab1.Models;

public class Route
{
    public IReadOnlyList<IRouteSegment> Segments { get; }
    public Speed FinalSpeedLimit { get; }
    
    public Route(IEnumerable<IRouteSegment> segments, Speed finalSpeedLimit)
    {
        if (segments == null)
        {
            throw new ArgumentNullException(nameof(segments));
        }
        else
        {
            Segments = segments.ToArray();
        }
        
        FinalSpeedLimit = finalSpeedLimit;
    }
    
    public Result<Time> Simulate(Train train)
    {
        if (train is null)
        {
            return new Result<Time>.Failure("Поезд не может быть null");
        }
            
        Time totalTime = Time.Zero;
        
        foreach (IRouteSegment segment in Segments)
        {
            Result<Time> segmentResult = segment.Pass(train);
            
            if (segmentResult is Result<Time>.Failure failure)
            {
                return failure;
            }
                
            if (segmentResult is Result<Time>.Success success)
            {
                totalTime = new Time(totalTime.Seconds + success.Value.Seconds);
            }
        }
        
        if (train.CurrentSpeed > FinalSpeedLimit)
        {
            return new Result<Time>.Failure(
                $"Превышена конечная скорость маршрута: {train.CurrentSpeed.MetersPerSecond} > {FinalSpeedLimit.MetersPerSecond}");
        }
            
        return new Result<Time>.Success(totalTime);
    }
}