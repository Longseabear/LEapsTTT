using Sirenix.OdinInspector;
using System;
using System.Collections.Generic;
using System.Threading;
using TTT.Assets.Scripts.Common;
using TTT.Common;
using Unity.VisualScripting;

namespace TTT.System.SubSystems
{
    public abstract class InstanceSubSystem : SubSystem
    {
        public static readonly long SUBSYSTM_GLOBAL = 0;
        public static Dictionary<long, InstanceSubSystem> SubsystemComponents;
        public static InstanceSubSystem MainInstanceSubSystem { get; set; }

        [ShowInInspector]
        public long TargetGuid { get; private set; }

        public void SubsystemInitialize()
        {
            InstanceSubSystem.SubsystemComponents = new Dictionary<long, InstanceSubSystem>();
            TargetGuid = SUBSYSTM_GLOBAL;
        }

        public abstract void CopyComponent(InstanceSubSystem copy);

        public virtual T Allocate<T>(long entityID) where T : InstanceSubSystem
        {
            return Allocate<T>(entityID, out _);
        }
        public virtual T Allocate<T>(long entityID, out bool first) where T : InstanceSubSystem
        {
            first = false;
            if (entityID == SUBSYSTM_GLOBAL) return (T)this;

            if (InstanceSubSystem.SubsystemComponents.ContainsKey(entityID))
            {
                return (T)InstanceSubSystem.SubsystemComponents[entityID];
            }
            first = true;
            var newComponent = gameObject.AddComponent<T>();
            newComponent.CopyComponent(this);

            InstanceSubSystem.SubsystemComponents[entityID] = newComponent;
            newComponent.TargetGuid = entityID;
            return newComponent;
        }

        public abstract void ReleasedSubsystem();

        public virtual void Release(long guid)
        {
            if (guid == SUBSYSTM_GLOBAL) return;

            if (InstanceSubSystem.SubsystemComponents.ContainsKey(guid))
            {
                InstanceSubSystem.SubsystemComponents[guid].ReleasedSubsystem();
            }
            InstanceSubSystem.SubsystemComponents.Remove(guid);
        }
    }
}