using Event = TTT.Core.Events.Event;

namespace TTT.GameObjects
{
    public abstract class MetadataEvent<T> : Event
    {
        public T Meta;
        public MetadataEvent(T meta)
        {
            Meta = meta;
        }
    }
}
