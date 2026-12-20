using Sirenix.OdinInspector;
using System;
using System.Collections.Generic;
using System.Linq;
using TTT.Animations;
using UnityEngine;

namespace TTT.System
{
    public class UltimateAnimationManager : MonoBehaviour
    {
        [Header("Instance")]
        [ShowInInspector] public static UltimateAnimationManager Instance;

        public Dictionary<Type, InstanceAnimation> InstanceAnimations { get; private set; }

        private Dictionary<int, InstanceAnimationBase> _AnimationWrapper;

        public Transform InstanceAnimationStore = null;

        public InstanceAnimationBase GetAnimation(int hash)
        {
            if(_AnimationWrapper.TryGetValue(hash, out var instance))
            {
                if(instance.gameObject.activeSelf && instance.State < ObjectEntityState.IsReleasing) 
                {
                    return instance;
                }
                else
                {
                    _AnimationWrapper.Remove(hash);
                }
            }
            return null;
        }
        public void UnregisterAnimationReference(int hash)
        {
            _AnimationWrapper.Remove(hash);
        }
        public void RegisterAnimationReference(int ID, InstanceAnimationBase animation)
        {
            _AnimationWrapper[ID] = animation;
        }

        public void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
        }
        public void Clear()
        {
            if (InstanceAnimations != null && InstanceAnimations.Count > 0)
            {
                foreach (var animations in InstanceAnimation.ActiveAnimations.ToList())
                {
                    animations.Kill();
                }
                foreach (var component in InstanceAnimations.Values)
                {
                    component.InstanceAnimationClear();
                }
            }
            if (InstanceAnimationStore != null) Destroy(InstanceAnimationStore.gameObject);
        }
        public void Initialize()
        {
            Clear();

            InstanceAnimations = new Dictionary<Type, InstanceAnimation>();
            _AnimationWrapper = new Dictionary<int, InstanceAnimationBase>();

            InstanceAnimationStore = new GameObject("AniamtionPools").transform;
            //dbParent.transform.parent = transform;

            var components = gameObject.GetComponentsInChildren<InstanceAnimation>(true);
            foreach (var component in components)
            {
                component.InstanceAnimationInitialize(InstanceAnimationStore);
                InstanceAnimations[component.GetType()] = component;
            }
        }
        public void OnEnable()
        {
            Initialize();
        }
    }
}