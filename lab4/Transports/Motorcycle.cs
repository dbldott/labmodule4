using System;

namespace Transports
{
    public class Motorcycle : ITransport
    {
        public string Model { get; set; }
        public double Speed { get; set; }

        public void Move()
        {
            Console.WriteLine($"Мотоцикл {Model} мчится со скоростью {Speed} км/ч.");
        }

        public void FuelUp()
        {
            Console.WriteLine($"Заправка мотоцикла {Model} бензином.");
        }
    }
}