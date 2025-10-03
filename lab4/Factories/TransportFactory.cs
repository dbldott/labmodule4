using Transports;

namespace Factories
{
    public abstract class TransportFactory
    {
        public abstract ITransport CreateTransport(string model, double speed);
    }
}