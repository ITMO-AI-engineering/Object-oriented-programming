using Itmo.ObjectOrientedProgramming.Lab1.Models.ValueObjects;
using Itmo.ObjectOrientedProgramming.Lab1.Results;

namespace Train;

public class Train
{
    public Mass Mass { get; }
    public Speed MaxSpeed { get; }
    public Speed CurrentSpeed { get; private set; }
    public Acceleration CurrentAcceleration { get; private set; }

    private readonly Force _maxForce;
    private readonly Time _precision;

    public Train(Mass mass, Speed maxSpeed, Force maxForce, Time precision)
    {
        Mass = mass ?? throw new ArgumentNullException(nameof(mass));
        MaxSpeed = maxSpeed ?? throw new ArgumentNullException(nameof(maxSpeed));
        _maxForce = maxForce ?? throw new ArgumentNullException(nameof(maxForce));
        _precision = precision ?? throw new ArgumentNullException(nameof(precision));

        CurrentSpeed = Speed.Zero;
        CurrentAcceleration = Acceleration.Zero;
    }

    public ApplyForceResult ApplyForce(Force force)
    {
        if (Math.Abs(force.Value) > Math.Abs(_maxForce.Value))
            return new ApplyForceResult.Failure("Слишком большая сила для поезда");

        CurrentAcceleration = new Acceleration(force.Value / Mass.Value);
        return new ApplyForceResult.Success();
    }

    public TrainPassageTimeResult CalculatePassageTime(Distance length)
    {
        if (_precision is null || _precision.Value <= 0)
            return new TrainPassageTimeResult.Failure("Отрицательная точность расчёта времени");

        if (CurrentSpeed == Speed.Zero && CurrentAcceleration == Acceleration.Zero)
            return new TrainPassageTimeResult.Failure("Нулевая скорость и ускорение");

        Distance remainingDistance = length;
        Time totalTime = Time.Zero;
        Speed speed = CurrentSpeed;

        while (remainingDistance > Distance.Zero)
        {
            Speed newSpeed = speed + new Speed(CurrentAcceleration.Value * _precision.Value);

            if (newSpeed > MaxSpeed)
                newSpeed = MaxSpeed;

            if (newSpeed.Value < 0)
                return new TrainPassageTimeResult.Failure("Скорость < 0");

            Speed avgSpeed = new Speed((speed.Value + newSpeed.Value) / 2);
            Distance distanceStep = new Distance(avgSpeed.Value * _precision.Value);

            if (remainingDistance > distanceStep)
                remainingDistance = new Distance(remainingDistance.Value - distanceStep.Value);
            else
                remainingDistance = Distance.Zero;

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
