using Itmo.ObjectOrientedProgramming.Lab1.Models.ValueObjects;
using Itmo.ObjectOrientedProgramming.Lab1.Results;

namespace Itmo.ObjectOrientedProgramming.Lab1.Models;

public class Train
{
    public Mass Mass { get; }
    public Speed MaxSpeed { get; }
    public Force MaxForce { get; }
    public Time Precision { get; }

    public Speed CurrentSpeed { get; private set; }
    public Acceleration CurrentAcceleration { get; private set; }

    public Train(Mass mass, Speed maxSpeed, Force maxForce, Time precision)
    {
        Mass = mass;
        MaxSpeed = maxSpeed;
        MaxForce = maxForce;
        Precision = precision;
        CurrentSpeed = Speed.Zero;
        CurrentAcceleration = Acceleration.Zero;
    }

    public ResultWithTime CalculatePassageTime(Distance distance)
    {
        if (CurrentSpeed == Speed.Zero && CurrentAcceleration == Acceleration.Zero)
            return new ResultWithTime.Failure();

        Distance remainingDistance = distance;
        Time totalTime = Time.Zero;
        Speed currentSpeed = CurrentSpeed;

        while (remainingDistance > Distance.Zero)
        {
            Speed newSpeed = currentSpeed + new Speed(CurrentAcceleration.Value * Precision.Value);
            if (newSpeed > MaxSpeed) newSpeed = MaxSpeed;
            if (newSpeed.Value < 0) return new ResultWithTime.Failure();

            Speed averageSpeed = new Speed((currentSpeed.Value + newSpeed.Value) / 2);
            Distance distanceCovered = new Distance(averageSpeed.Value * Precision.Value);
            if (distanceCovered <= Distance.Zero) return new ResultWithTime.Failure();

            if (remainingDistance > distanceCovered)
                remainingDistance = new Distance(remainingDistance.Value - distanceCovered.Value);
            else
                remainingDistance = Distance.Zero;

            totalTime = new Time(totalTime.Value + Precision.Value);
            currentSpeed = newSpeed;

            if (totalTime.Value > 1_000_000) return new ResultWithTime.Failure();
        }

        CurrentSpeed = currentSpeed;
        return new ResultWithTime.Success(totalTime);
    }

    public Result ApplyForce(Force force)
    {
        if (Math.Abs(force.Value) > MaxForce.Value)
            return new Result.Failure();

        CurrentAcceleration = new Acceleration(force.Value / Mass.Value);
        return new Result.Success();
    }

    public void ResetAcceleration() => CurrentAcceleration = Acceleration.Zero;
    
    public void Reset()
    {
        CurrentSpeed = Speed.Zero;
        CurrentAcceleration = Acceleration.Zero;
    }
}