using System;

namespace TTT.Core.Events
{
    public interface IPublisher<T> where T : Event
    {
        void Subscribe(ISubscriber<T> subscriber);
        void Unsubscribe(ISubscriber<T> subscriber);
        void Notify(T data);
    }

    public class Publisher<T> : IPublisher<T> where T : Event
    {
        // Subscription changes are rare. An in-flight notification keeps its original array.
        private ISubscriber<T>[] _subscribers = Array.Empty<ISubscriber<T>>();
        public int Count => _subscribers.Length;

        public void Subscribe(ISubscriber<T> subscriber)
        {
            if (subscriber == null) throw new ArgumentNullException(nameof(subscriber));
            if (Array.IndexOf(_subscribers, subscriber) >= 0) return;
            Array.Resize(ref _subscribers, Count + 1);
            _subscribers[Count - 1] = subscriber;
        }

        public void Unsubscribe(ISubscriber<T> subscriber)
        {
            int index = Array.IndexOf(_subscribers, subscriber);
            if (index < 0) return;
            var next = new ISubscriber<T>[Count - 1];
            Array.Copy(_subscribers, next, index);
            Array.Copy(_subscribers, index + 1, next, index, next.Length - index);
            _subscribers = next;
        }

        public void Notify(T data)
        {
            foreach (var subscriber in _subscribers) subscriber.Recieve(data);
        }
    }
}
