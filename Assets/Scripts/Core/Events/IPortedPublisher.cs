using System.Collections.Generic;
using System.Linq;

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
        private SortedDictionary<int, List<IPortedSubscriber<T>>> _subscribers = new SortedDictionary<int, List<IPortedSubscriber<T>>>();
        public List<int> ConnectedPorts => _subscribers.Keys.ToList();
        public void Notify(int port, T data)
        {
            foreach (var subscriber in _subscribers[port])
            {
                subscriber.Recieve(data);
            }
        }

        public void Subscribe(IPortedSubscriber<T> subscriber)
        {
            if (!_subscribers.ContainsKey(subscriber.Port))
            {
                _subscribers[subscriber.Port] = new List<IPortedSubscriber<T>>();
            }
            _subscribers[subscriber.Port].Add(subscriber);
        }

        public void Unsubscribe(IPortedSubscriber<T> subscriber)
        {
            _subscribers[subscriber.Port].Remove(subscriber);
            if (_subscribers[subscriber.Port].Count == 0) _subscribers.Remove(subscriber.Port);
        }
    }
}
