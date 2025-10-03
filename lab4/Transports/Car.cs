using System;

namespace Transports
{
    public class Car : ITransport
    {
        public string Model { get; set; }
        public double Speed { get; set; }

        public void Move()
        {
            Console.WriteLine($"Автомобиль {Model} движется со скоростью {Speed} км/ч.");
        }

        public void FuelUp()
        {
            Console.WriteLine($"Заправка автомобиля {Model} бензином.");
        }
    }
}