namespace TTT.Core.Events
{
    public interface IPortedSubscriber<T> : ISubscriber<T> where T : Event
    {
        int Port { get; }
    }
}
