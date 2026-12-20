using System;

namespace TTT.System.LightweightSystems
{
    [Serializable]
    public abstract class LightweightSystem
    {
        public string Name;
        public abstract LightweightData GetDefaultData();
        public abstract void OnInitialize(LightweightData Data);
        public abstract void OnReleased(LightweightData Data);
        public abstract void OnAwake(LightweightData Data);
        public abstract void OnStart(LightweightData Data);
        public abstract void OnDestroy(LightweightData Data);
    }

    public abstract class LightweightSystem<T> : LightweightSystem where T : LightweightData
    {
        public override sealed void OnAwake(LightweightData Data)
        {
            if (Data is T D)
            {
                OnAwakeInternal(D);
            }
        }
        public virtual void OnAwakeInternal(T Data)
        {
        }
        public override sealed void OnStart(LightweightData Data)
        {
            if (Data is T D)
            {
                OnStartInternal(D);
            }
        }
        public virtual void OnStartInternal(T Data)
        {
        }
        public override sealed void OnDestroy(LightweightData Data)
        {
            if (Data is T D)
            {
                OnDestoryInternal(D);
            }
        }

        public virtual void OnDestoryInternal(T Data)
        {
        }

        public override sealed void OnInitialize(LightweightData Data)
        {
            if(Data is T D)
            {
                OnInitializeInternal(D);
            }
        }

        public virtual void OnInitializeInternal(T Data)
        {
        }

        public override void OnReleased(LightweightData Data)
        {
            if(Data is T D) OnReleasedInternal(D);
        }

        public virtual void OnReleasedInternal(T Data)
        {
        }
    }
}