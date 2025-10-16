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

    public Result<Time> CalculatePassageTime(Distance distance)
    {
        if (CurrentSpeed == Speed.Zero && CurrentAcceleration == Acceleration.Zero)
            return new Result<Time>.Failure("Поезд не может начать движение без скорости или ускорения");

        Distance remainingDistance = distance;
        Time totalTime = Time.Zero;
        Speed currentSpeed = CurrentSpeed;

        while (remainingDistance > Distance.Zero)
        {
            Speed newSpeed = currentSpeed + new Speed(CurrentAcceleration.MetersPerSecondSquared * Precision.Seconds);

            if (newSpeed.MetersPerSecond < 0)
                return new Result<Time>.Failure("Скорость поезда стала отрицательной");

            Speed averageSpeed = new Speed((currentSpeed.MetersPerSecond + newSpeed.MetersPerSecond) / 2);
            Distance distanceCovered = new Distance(averageSpeed.MetersPerSecond * Precision.Seconds);

            if (distanceCovered <= Distance.Zero)
                return new Result<Time>.Failure("Поезд остановился до завершения маршрута");

            remainingDistance = new Distance(remainingDistance.Meters - distanceCovered.Meters);
            totalTime = new Time(totalTime.Seconds + Precision.Seconds);
            currentSpeed = newSpeed;

            if (totalTime.Seconds > 1000000)
                return new Result<Time>.Failure("Расчет времени превысил разумные пределы");
        }

        CurrentSpeed = currentSpeed;
        return new Result<Time>.Success(totalTime);
    }
    
    public Result<Unit> ApplyForce(Force force)
    {
        if (Math.Abs(force.Newtons) > MaxForce.Newtons)
            return new Result<Unit>.Failure($"Превышена максимальная допустимая сила: {Math.Abs(force.Newtons)} > {MaxForce.Newtons}");
            
        CurrentAcceleration = new Acceleration(force.Newtons / Mass.Kilograms);
        return new Result<Unit>.Success(Unit.Value);
    }
    
    public void ResetAcceleration()
    {
        CurrentAcceleration = Acceleration.Zero;
    }
    
    public void Reset()
    {
        CurrentSpeed = Speed.Zero;
        CurrentAcceleration = Acceleration.Zero;
    }
}