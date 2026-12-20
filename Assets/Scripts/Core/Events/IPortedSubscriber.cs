namespace TTT.Core.Events
{
    public interface IPortedSubscriber<T> : ISubscriber<T> where T : Event
    {
        public int Port { get; }
        public void Recieve(T data);
    }
}
