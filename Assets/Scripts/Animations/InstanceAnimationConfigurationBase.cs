using System;
using TTT.Rhythms;

namespace TTT.Animations
{
    [Serializable]
    public abstract class InstanceAnimationConfigurationBase
    {
        public ITimerable Timer { get; protected set; }
        public AnimationPlayableEndType EndType;
        public float StartDeltaTime = 0f; // 시작시간 보정
        public float Length = 0f;
    }

    [Serializable]
    public abstract class InstanceAnimationConfiguration<T, C> : InstanceAnimationConfigurationBase where T : InstanceAnimationConfiguration<T, C>
        where C : InstanceAnimation<C>
    {
        public void SetTimer(ITimerable timer)
        {
            Timer = timer;
        }
        public T SetTimerDelta(float startDeltaTime = 0f)
        {
            StartDeltaTime = startDeltaTime;
            return this as T;
        }
        public T SetLength(float length)
        {
            Length = length;
            return this as T;
        }

        public InstanceAnimationConfiguration()
        {
            if (InstanceAnimation<C>.MainInstance is C instance)
            {
                Length = instance.Length;
            }
            StartDeltaTime = 0f;
            Timer = null;
        }

        public C Build()
        {
            var instance = InstanceAnimation<C>.Get();
            instance.Initialize(this);
            return instance as C;
        }
    }

    [Serializable]
    public abstract class InstanceAnimationVariantConfiguration<T, C> : InstanceAnimationConfigurationBase where T : InstanceAnimationVariantConfiguration<T, C>
     where C : InstanceAnimationWithVariant<C>
    {
        private int VariantHash { get; set; }
        public T SetTimerDelta(float startDeltaTime = 0f)
        {
            StartDeltaTime = startDeltaTime;
            return this as T;
        }
        public T SetLength(float length)
        {
            Length = length;
            return this as T;
        }

        public InstanceAnimationVariantConfiguration(int hash = 0)
        {
            VariantHash = hash;
            StartDeltaTime = 0;
            if (InstanceAnimationWithVariant<C>.MainInstance[hash] is C instance)
            {
                Length = instance.Length;
            }
            StartDeltaTime = 0;
            Timer = null;
        }

        public C Build()
        {
            var instance = InstanceAnimationWithVariant<C>.Get(VariantHash);
            instance.Initialize(this);
            return instance as C;
        }
    }

    [Serializable]
    public abstract class InstanceAnimationPrefabConfiguration<T, C> : InstanceAnimationConfigurationBase where T : InstanceAnimationPrefabConfiguration<T, C>
 where C : InstanceAnimationPrefab<C>
    {
        public T SetTimerDelta(float startDeltaTime = 0f)
        {
            StartDeltaTime = startDeltaTime;
            return this as T;
        }
        public T SetLength(float length)
        {
            Length = length;
            return this as T;
        }

        public InstanceAnimationPrefabConfiguration()
        {
            StartDeltaTime = 0;
            if (InstanceAnimationPrefab<C>.MainInstance is C instance)
            {
                Length = instance.Length;
            }
            Timer = null;
        }

        public C Build()
        {
            var instance = InstanceAnimationPrefab<C>.Get();
            instance.Initialize(this);
            return instance as C;
        }
    }
}