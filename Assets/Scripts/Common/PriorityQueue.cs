using JetBrains.Annotations;
using System;
using System.Collections.Generic;
using TTT.Actions;

namespace TTT.Common
{
    public class EventPriorityQueue
    {
        private SortedSet<(long Priority, int Order, ActionEvent Item)> _queue;

        public int Order { get; private set; }

        public EventPriorityQueue()
        {
            _queue = new SortedSet<(long Priority, int Order, ActionEvent Item)>();
            Order = 0;
        }

        // Add an item with a priority
        public void Enqueue(ActionEvent item, long priority)
        {
            _queue.Add((priority, Order++, item));
        }

        public void Enqueue((ActionEvent Event, long Priority) item)
        {
            _queue.Add((item.Priority, Order++, item.Event));
        }

        // Remove the item with the highest priority
        public (ActionEvent Event, long Priority) Dequeue()
        {
            if (_queue.Count == 0)
                throw new InvalidOperationException("The queue is empty.");

            var first = _queue.Min; // Smallest priority
            _queue.Remove(first);
            return (first.Item, first.Priority);
        }

        // Peek at the item with the highest priority
        public (ActionEvent Event, long Priority) Peek()
        {
            if (_queue.Count == 0)
                throw new InvalidOperationException("The queue is empty.");

            return (_queue.Min.Item, _queue.Min.Priority);
        }

        public long PeekPriority()
        {
            if (_queue.Count == 0)
                throw new InvalidOperationException("The queue is empty.");

            return _queue.Min.Priority;
        }

        // Get the count of items
        public int Count => _queue.Count;
    }
}