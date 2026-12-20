using NUnit.Framework;
using TTT.Core;
using TTT.Core.Events;
using UnityEngine.TestTools.Constraints;
using Is = UnityEngine.TestTools.Constraints.Is;

public class CoreRuntimeTests
{
    [Test]
    public void EveryCellCanBeLookedUpByItsOwnPosition()
    {
        var board = new Board();
        foreach (var cell in board.GetAllCell()) Assert.AreSame(cell, board[cell.Position]);
    }

    [Test]
    public void ChangingSubscriptionsOnlyAffectsSubsequentNotifications()
    {
        var publisher = new Publisher<Message>();
        var next = new Listener();
        var first = new Listener();
        var second = new Listener();
        first.OnMessage = () =>
        {
            publisher.Unsubscribe(second);
            publisher.Subscribe(next);
        };
        publisher.Subscribe(first);
        publisher.Subscribe(first);
        publisher.Subscribe(second);
        publisher.Notify(new Message());
        Assert.AreEqual(1, second.Calls);
        Assert.AreEqual(0, next.Calls);
        publisher.Notify(new Message());
        Assert.AreEqual(1, next.Calls);
        Assert.AreEqual(2, first.Calls);
    }

    [Test]
    public void StableSubscriptionsDoNotAllocateOnNotify()
    {
        var publisher = new Publisher<Message>();
        publisher.Subscribe(new Listener());
        var message = new Message();
        publisher.Notify(message);
        Assert.That(() => publisher.Notify(message), Is.Not.AllocatingGCMemory());
    }

    [Test]
    public void EmptyPortCanReceiveNotificationsAndRepeatedUnsubscriptions()
    {
        var publisher = new PortedPublishder<Message>();
        var listener = new Listener();
        publisher.Subscribe(listener);
        publisher.Unsubscribe(listener);
        publisher.Unsubscribe(listener);
        publisher.Notify(listener.Port, new Message());
        Assert.IsEmpty(publisher.ConnectedPorts);
    }

    private class Message : Event { }

    private class Listener : IPortedSubscriber<Message>
    {
        public int Port => 1;
        public int Calls;
        public System.Action OnMessage;
        public void Recieve(Message data)
        {
            Calls++;
            OnMessage?.Invoke();
        }
    }
}
