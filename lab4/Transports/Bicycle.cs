using System;

namespace Transports
{
    public class Bicycle : ITransport
    {
        public string Model { get; set; }
        public double Speed { get; set; }

        public void Move()
        {
            Console.WriteLine($"Велосипед {Model} едет со скоростью {Speed} км/ч.");
        }

        public void FuelUp()
        {
            Console.WriteLine($"Велосипед {Model} не требует топлива, только ваши силы!");
        }
    }
}