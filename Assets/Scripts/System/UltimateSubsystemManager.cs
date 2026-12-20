using Sirenix.OdinInspector;
using System.Collections.Generic;
using System;
using TTT.System.SubSystems;
using UnityEngine;

namespace TTT.System
{
    public class UltimateSubsystemManager : MonoBehaviour
    {
        [Header("Instance")]
        [ShowInInspector] public static UltimateSubsystemManager Instance;

        private Dictionary<Type, SubSystem> _subSystems = new Dictionary<Type, SubSystem>();

        public void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        public void Initialize()
        {
            if (_subSystems.Count != 0) return;
            var components = gameObject.GetComponentsInChildren<SubSystem>();
            foreach (var component in components)
            {
                _subSystems.Add(component.GetType(), component);
                if(component is InstanceSubSystem instanceSubSystem)
                {
                    instanceSubSystem.SubsystemInitialize();
                }
            }
        }

        public void EnableSubSystem<T>() where T : SubSystem
        {
            Type type = typeof(T);
            if (_subSystems.TryGetValue(type, out SubSystem subSystem))
            {
                subSystem.Enable();
            }
        }

        public void DisableSubSystem<T>() where T : SubSystem
        {
            Type type = typeof(T);
            if (_subSystems.TryGetValue(type, out SubSystem subSystem))
            {
                subSystem.Disable();
            }
        }
        public T AllocateSubsystem<T>(long id, out bool isFirst) where T : InstanceSubSystem
        {
            Type type = typeof(T);
            isFirst = false;
            if (_subSystems.TryGetValue(type, out SubSystem subSystem))
            {
                if (subSystem is InstanceSubSystem instance) return (T)instance.Allocate<T>(id, out isFirst);
            }
            // Fail case
            return null;
        }
        public T AllocateSubsystem<T>(long id) where T : InstanceSubSystem
        {
            return AllocateSubsystem<T>(id, out _);
        }
        public T AllocateSubsystem<T>() where T : InstanceSubSystem => AllocateSubsystem<T>(InstanceSubSystem.SUBSYSTM_GLOBAL);

        public void ReleaseSubsystem<T>(long id) where T : InstanceSubSystem
        {
            if (id == InstanceSubSystem.SUBSYSTM_GLOBAL) return;

            Type type = typeof(T);
            if (_subSystems.TryGetValue(type, out SubSystem subSystem))
            {
                if (subSystem is InstanceSubSystem instance) instance.Release(id);
            }
        }

        public T GetSubSystem<T>() where T : SubSystem
        {
            return (T)_subSystems.GetValueOrDefault(typeof(T), null);
        }

        public void OnEnable()
        {
            Initialize();
        }
    }
}
