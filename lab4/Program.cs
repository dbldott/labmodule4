using System;
using Transports;
using Factories;

class Program
{
    static void Main()
    {
        Console.WriteLine("Выберите транспорт: 1 - Автомобиль, 2 - Мотоцикл, 3 - Самолет, 4 - Велосипед");
        string choice = Console.ReadLine();

        Console.Write("Введите модель транспорта: ");
        string model = Console.ReadLine();

        Console.Write("Введите скорость транспорта (км/ч): ");
        double speed = double.Parse(Console.ReadLine()!);

        TransportFactory factory = choice switch
        {
            "1" => new CarFactory(),
            "2" => new MotorcycleFactory(),
            "3" => new PlaneFactory(),
            "4" => new BicycleFactory(),
            _ => throw new ArgumentException("Неверный выбор транспорта")
        };

        ITransport transport = factory.CreateTransport(model, speed);
        transport.Move();
        transport.FuelUp();
    }
}