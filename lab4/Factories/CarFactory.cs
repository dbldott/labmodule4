using Transports;

namespace Factories
{
    public class CarFactory : TransportFactory
    {
        public override ITransport CreateTransport(string model, double speed)
        {
            return new Car { Model = model, Speed = speed };
        }
    }
}