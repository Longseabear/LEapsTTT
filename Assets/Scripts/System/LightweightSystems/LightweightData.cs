using System;

namespace TTT.System.LightweightSystems
{
    [Serializable]
    public abstract class LightweightData
    {
        public bool IsPlaying = true;
        public LightweightSystemComponent Component { get; private set; }

        public void Bind(LightweightSystemComponent component)
        {
            Component = component;
            OnBind();
        }

        public abstract void OnBind();
        public abstract LightweightData Clone();
    }
}