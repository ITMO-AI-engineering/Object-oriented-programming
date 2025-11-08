using Itmo.ObjectOrientedProgramming.Lab1.Models.ValueObjects;
using Itmo.ObjectOrientedProgramming.Lab1.Results;

namespace Itmo.ObjectOrientedProgramming.Lab1.Models;

public class Train
{
    public Speed CurrentSpeed { get; private set; }
    public Acceleration CurrentAcceleration { get; private set; }

    private readonly Mass _mass;
    private readonly Force _maxForce;
    private readonly Time _precision;

    public Train(Mass mass, Speed maxSpeed, Force maxForce, Time precision)
    {
        _mass = mass;
        _maxForce = maxForce;
        _precision = precision;

        CurrentSpeed = Speed.Zero;
        CurrentAcceleration = Acceleration.Zero;
    }

    public ApplyForceResult ApplyForce(Force force)
    {
        if (System.Math.Abs(force.Value) > System.Math.Abs(_maxForce.Value))
            return new ApplyForceResult.Failure();

        CurrentAcceleration = new Acceleration(force.Value / _mass.Value);
        return new ApplyForceResult.Success();
    }

    public TrainPassageTimeResult CalculatePassageTime(Distance length)
    {
        if (CurrentSpeed == Speed.Zero && CurrentAcceleration == Acceleration.Zero)
            return new TrainPassageTimeResult.Failure();

        Distance traveled = Distance.Zero;
        Time totalTime = Time.Zero;
        Speed speed = CurrentSpeed;

        while (traveled < length)
        {
            Speed newSpeed = speed + new Speed(CurrentAcceleration.Value * _precision.Value);

            if (newSpeed.Value < 0)
                return new TrainPassageTimeResult.Failure();

            Speed averageSpeed = new Speed((speed.Value + newSpeed.Value) / 2);
            Distance distanceStep = new Distance(averageSpeed.Value * _precision.Value);

            if (distanceStep <= Distance.Zero)
                return new TrainPassageTimeResult.Failure();

            traveled = traveled + distanceStep;

            totalTime = new Time(totalTime.Value + _precision.Value);
            speed = newSpeed;
        }

        CurrentSpeed = speed;
        return new TrainPassageTimeResult.Success(totalTime);
    }

    public void ResetAcceleration() => CurrentAcceleration = Acceleration.Zero;

    public void Reset()
    {
        CurrentSpeed = Speed.Zero;
        CurrentAcceleration = Acceleration.Zero;
    }
}