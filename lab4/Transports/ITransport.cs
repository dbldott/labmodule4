namespace Transports
{
    public interface ITransport
    {
        string Model { get; set; }
        double Speed { get; set; }

        void Move();
        void FuelUp();
    }
}