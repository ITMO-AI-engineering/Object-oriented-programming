namespace Itmo.ObjectOrientedProgramming.Lab1.Models;

public class Train
{
    private readonly Mass _mass;
    private readonly Speed _maxSpeed;   
    public Speed CurrentSpeed { get; private set; }
    public Acceleration CurrentAcceleration { get; private set; }

    private readonly Force _maxForce;
    private readonly Time _precision;

    public Train(Mass mass, Speed maxSpeed, Force maxForce, Time precision)
    {
        _mass = mass;
        _maxSpeed = maxSpeed;
        _maxForce = maxForce;
        _precision = precision;
        CurrentSpeed = Speed.Zero;
        CurrentAcceleration = Acceleration.Zero;
    }

    public ApplyForceResult ApplyForce(Force force)
    {
        if (force.Value > _maxForce.Value)
            return new ApplyForceResult.Failure("Слишком большая сила для поезда");
        CurrentAcceleration = new Acceleration(force.Value / _mass.Value);
        return new ApplyForceResult.Success();
    }

    public TrainPassageTimeResult CalculatePassageTime(Distance length)
    {
        if (CurrentSpeed == Speed.Zero && CurrentAcceleration == Acceleration.Zero)
            return new TrainPassageTimeResult.Failure();

        Distance completed = Distance.Zero;
        Time totalTime = Time.Zero;
        Speed speed = CurrentSpeed;

        while (completed < length)
        {
            Speed newSpeed = speed + new Speed(CurrentAcceleration.Value * _precision.Value);

            if (newSpeed.Value < 0)
                return new TrainPassageTimeResult.Failure();

            averageSpeed = new Speed((speed.Value + newSpeed.Value) / 2);
            distanceStep = new Distance(averageSpeed.Value * _precision.Value);

            if (distanceStep <= Distance.Zero)
                return new TrainPassageTimeResult.Failure();
            completed = new Distance(traveled.Value + distanceStep.Value);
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