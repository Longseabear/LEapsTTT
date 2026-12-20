using TTT.Core.Events;
using TTT.GameObjects;

namespace TTT.System.LightweightSystems
{
    public abstract class DataSystemHandler
    {
    }
    public abstract class DataSystemHandler<D, S> : DataSystemHandler where D : LightweightData where S : LightweightSystem
    {
        public D Data { get; private set; }
        public S System { get; private set; }

        public DataSystemHandler(D data, S system)
        {
            Data = data;
            System = system;
        }
    }
}