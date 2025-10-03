using Transports;

namespace Factories
{
    public class MotorcycleFactory : TransportFactory
    {
        public override ITransport CreateTransport(string model, double speed)
        {
            return new Motorcycle { Model = model, Speed = speed };
        }
    }
}