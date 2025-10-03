using Transports;

namespace Factories
{
    public class PlaneFactory : TransportFactory
    {
        public override ITransport CreateTransport(string model, double speed)
        {
            return new Plane { Model = model, Speed = speed };
        }
    }
}