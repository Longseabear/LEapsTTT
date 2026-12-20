using UnityEngine;

namespace TTT.Core.Events
{
    public interface ISubscriber<T>  where T : Event
    {
        void Recieve(T data);
    }
}
