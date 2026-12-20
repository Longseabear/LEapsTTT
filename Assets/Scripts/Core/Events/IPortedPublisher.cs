using System.Collections.Generic;

namespace TTT.Core.Events
{
    public interface IPortedPublisher<T> where T : Event
    {
        void Subscribe(IPortedSubscriber<T> subscriber);
        void Unsubscribe(IPortedSubscriber<T> subscriber);
        void Notify(int port, T data);
    }

    public class PortedPublishder<T> : IPortedPublisher<T> where T : Event
    {
        private readonly SortedDictionary<int, Publisher<T>> _ports = new SortedDictionary<int, Publisher<T>>();
        public List<int> ConnectedPorts => new List<int>(_ports.Keys);

        public void Notify(int port, T data)
        {
            if (_ports.TryGetValue(port, out var channel)) channel.Notify(data);
        }

        public void Subscribe(IPortedSubscriber<T> subscriber)
        {
            if (!_ports.TryGetValue(subscriber.Port, out var channel))
                _ports.Add(subscriber.Port, channel = new Publisher<T>());
            channel.Subscribe(subscriber);
        }

        public void Unsubscribe(IPortedSubscriber<T> subscriber)
        {
            if (!_ports.TryGetValue(subscriber.Port, out var channel)) return;
            channel.Unsubscribe(subscriber);
            if (channel.Count == 0) _ports.Remove(subscriber.Port);
        }
    }
}
