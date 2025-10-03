using System;

namespace Transports
{
    public class Plane : ITransport
    {
        public string Model { get; set; }
        public double Speed { get; set; }

        public void Move()
        {
            Console.WriteLine($"Самолет {Model} летит со скоростью {Speed} км/ч.");
        }

        public void FuelUp()
        {
            Console.WriteLine($"Заправка самолета {Model} авиационным топливом.");
        }
    }
}