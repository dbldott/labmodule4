using Transports;

namespace Factories
{
    public class BicycleFactory : TransportFactory
    {
        public override ITransport CreateTransport(string model, double speed)
        {
            return new Bicycle { Model = model, Speed = speed };
        }
    }
}