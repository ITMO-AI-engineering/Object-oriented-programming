using Itmo.ObjectOrientedProgramming.Lab1.Models;
using Itmo.ObjectOrientedProgramming.Lab1.Models.ValueObjects;
using Itmo.ObjectOrientedProgramming.Lab1.Results;

namespace Itmo.ObjectOrientedProgramming.Lab1;

public static class Program
{
    public static void Main()
    {
        Train1();
    }

    private static void Train1()
    {
        try
        {
            var train = new Train(
                new Mass(1000),
                new Speed(50),
                new Force(5000),
                new Time(0.1));

            Console.WriteLine($"Масса: {train.Mass.Kilograms} кг");
            Console.WriteLine($"Макс. скорость: {train.MaxSpeed.MetersPerSecond} м/с");
            Console.WriteLine($"Макс. сила: {train.MaxForce.Newtons} Н");

            var route = new RouteBuilder()
                .AddPowerPath(100, 2000)
                .AddRegularPath(50)
                .WithFinalSpeedLimit(30)
                .Build();

            var result = route.Simulate(train);

            if (result is Result<Time>.Success success)
            {
                Console.WriteLine($"Время прохождения: {success.Value.Seconds:F2} секунд");
            }
            else if (result is Result<Time>.Failure failure)
            {
                Console.WriteLine($"Ошибка: {failure.Error}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка: {ex.Message}");
        }
    }
}