using Sirenix.OdinInspector;

#if UNITY_EDITOR
#endif

namespace TTT.GameObjects
{
    public class DynamicMetadataComponent : MetadataComponent
    {
        [ShowInInspector]
        public int RequiredCounter { get; private set; } = 0;

        public virtual void Awake()
        {
            RequiredCounter = enabled ? 1 : 0;
        }

        public void Request() 
        {
            if(++RequiredCounter == 1)
            {
                this.enabled = true;
            }
        }

        public void Release()
        {
            if(--RequiredCounter == 0)
            {
                this.enabled = false;
            }
        }
    }
}
