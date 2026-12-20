using Event = TTT.Core.Events.Event;

namespace TTT.Actions
{
    // NotSerializable
    public class RemoteDataSetterEvent<T> : Event
    {
        public readonly T Item;

        public RemoteDataSetterEvent(T item) 
        {
            Item = item;
        }
    }
}
