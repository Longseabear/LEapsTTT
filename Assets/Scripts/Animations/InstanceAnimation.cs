using Cysharp.Threading.Tasks.Triggers;
using Sirenix.OdinInspector;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Xml.Linq;
using TTT.Core.Events;
using TTT.Rhythms;
using TTT.System;
using UnityEditorInternal;
using UnityEngine;
using UnityEngine.Pool;

namespace TTT.Animations
{
    public interface IRenderableObject : ITimerable
    {
        public abstract void Hide();
        public abstract void Show();
        public ObjectEntityState State { get; }

        public void ReleaseStart(Action onCompletion = null);
        public void Kill();
    }

    public abstract class InstanceAnimationBase : MonoBehaviour, IRenderableObject
    {
        public abstract void Hide();
        public abstract void Show();

        [ShowInInspector]
        public ObjectEntityState State { get; protected set; } = ObjectEntityState.IsKilled;
        public ITimerable Timer { get; protected set; } 
        public float StartTime { get; set; }
        public float ElapsedTime => Timer.ElapsedTime - StartTime;
        public float TimeScale => Timer.TimeScale;

        public float Length = 0f;

        [Button("Release")]
        public void ReleaseStart(Action onCompletion = null)
        {
            if (State >= ObjectEntityState.IsReleasing) return;
            State = ObjectEntityState.IsReleasing;
            ReleaseStartInternal(onCompletion);
        }
        public void Play(ITimerable timer)
        {
            if(timer == null)
            {
                var mainTimer = UltimateSimulationManager.Instance.MainTimer;
                timer = mainTimer.MakeSubTimer(mainTimer.ElapsedTime);
            }
            Timer = timer;
            State = ObjectEntityState.IsPlaying;
            PlayInternal();
        }
        
        public void Initialize(InstanceAnimationConfigurationBase configure)
        {
            InitializeInternal(configure);
        }
        public void Kill()
        {
            if (State == ObjectEntityState.IsKilled) return;
            State = ObjectEntityState.IsKilled;

            KillInternal();
        }
        protected abstract void KillInternal();
        protected abstract void InitializeInternal(InstanceAnimationConfigurationBase configure);
        protected abstract void PlayInternal();
        public abstract void ReleaseStartInternal(Action onCompletion = null);

        public abstract void SetDefault();
    }
    public abstract class InstanceAnimation : InstanceAnimationBase
    {
        public static HashSet<InstanceAnimation> ActiveAnimations { get; protected set; } // Todo.. 중복가능성
        public abstract void InstanceAnimationInitialize(Transform dbParent);
        public abstract void InstanceAnimationClear();
    }
    public abstract class InstanceAnimation<T> : InstanceAnimation where T : InstanceAnimation<T>
    {
        public static ObjectPool<InstanceAnimation<T>> Pool { get; private set; }
        public static InstanceAnimation<T> MainInstance { get; private set; }
        public static GameObject DBObject { get; private set; }
        
        public abstract int INITIAL_FULL_SIZE { get; }

        protected override void KillInternal()
        {
            if (MainInstance != this)
            {
                Pool.Release(this);
            }
            else
            {
                SetDefault();
                gameObject.SetActive(false);
            }
        }

        public override void InstanceAnimationClear()
        {
            if (MainInstance)
            {
                MainInstance = null;
                Pool?.Clear();
                Pool = null;
            }
        }
        public override void InstanceAnimationInitialize(Transform instanceBuffer)
        {
            MainInstance = this;

            var db = new GameObject(name);
            db.transform.parent = instanceBuffer;

            DBObject = db;

            gameObject.SetActive(false);

            if (ActiveAnimations == null) ActiveAnimations = new HashSet<InstanceAnimation>();

            Pool = new ObjectPool<InstanceAnimation<T>>(CreateAnimation, 
                OnGetInstance, 
                OnReleaseInstance,
                OnDestroyInstance,
                false,
                INITIAL_FULL_SIZE);

            for (int i = 0; i < INITIAL_FULL_SIZE; i++)
            {
                Pool.Release(Pool.Get());
            }
        }
        protected InstanceAnimation<T> CreateAnimation()
        {
            var instance = Instantiate(this.gameObject);
            instance.name = $"{instance.name}_{Pool.CountAll}";
            instance.transform.parent = DBObject.transform;
            var anim = instance.GetComponent<InstanceAnimation<T>>();
            anim.State = ObjectEntityState.IsKilled;
            return anim;
        }
        protected void OnGetInstance(InstanceAnimation<T> instance)
        {
            instance.gameObject.SetActive(true);
            instance.State = ObjectEntityState.Idle;
            instance.SetDefault();
            ActiveAnimations.Add(instance);
        }

        protected void OnReleaseInstance(InstanceAnimation<T> instance)
        {
            instance.State = ObjectEntityState.IsKilled;
            ActiveAnimations.Remove(instance);
            instance.SetDefault();
            instance.transform.parent = DBObject.transform;
            instance.gameObject.SetActive(false);
        }

        // 풀에서 제거할 때 호출
        protected void OnDestroyInstance(InstanceAnimation<T> instance)
        {
            Destroy(instance.gameObject);
        }
      
        public static InstanceAnimation<T> Get()
        {
            return Pool.Get();
        }
    }

    public abstract class InstanceAnimationWithVariant<T> : InstanceAnimation, IMultipleAnimationVariantSupport where T : InstanceAnimationWithVariant<T>
    {
        public static Dictionary<int, ObjectPool<InstanceAnimationWithVariant<T>>> Pool { get; private set; }
        public static Dictionary<int, InstanceAnimationWithVariant<T>> MainInstance { get; private set; }
        public static GameObject DBObject { get; private set; }

        public abstract int INITIAL_FULL_SIZE { get; }
        public abstract int GetInstanceVariantHash { get; }
        public override void InstanceAnimationClear()
        {
            if(MainInstance != null) 
            {
                foreach (var pool in Pool?.Values)
                {
                    pool.Clear();
                }
            }
            Pool = null;
            MainInstance = null;
            DBObject = null;
        }

        protected override void KillInternal()
        {
            if (MainInstance[GetInstanceVariantHash] != this)
            {
                Pool[GetInstanceVariantHash].Release(this);
            }
            else
            {
                SetDefault();
                gameObject.SetActive(false);
            }
        }

        public override void InstanceAnimationInitialize(Transform instanceBuffer)
        {
            if (MainInstance == null) MainInstance = new Dictionary<int, InstanceAnimationWithVariant<T>>();

            var db = new GameObject(name);
            db.transform.parent = instanceBuffer;

            MainInstance[GetInstanceVariantHash] = this;
            DBObject = db;

            gameObject.SetActive(false);

            if(ActiveAnimations == null) ActiveAnimations = new HashSet<InstanceAnimation>();

            if (Pool == null) Pool = new Dictionary<int, ObjectPool<InstanceAnimationWithVariant<T>>>();
            Pool[GetInstanceVariantHash] = new ObjectPool<InstanceAnimationWithVariant<T>>( 
                CreateAnimation,
                OnGetInstance,
                OnReleaseInstance,
                OnDestroyInstance,
                false,
                INITIAL_FULL_SIZE);

            var temp = new List<InstanceAnimationWithVariant<T>>();
            for (int i = 0; i < INITIAL_FULL_SIZE; i++)
            {
                temp.Add(Pool[GetInstanceVariantHash].Get());
            }
            temp.ForEach(c => Pool[GetInstanceVariantHash].Release(c));
        }
        protected InstanceAnimationWithVariant<T> CreateAnimation()
        {
            var instance = Instantiate(this.gameObject);
            instance.name = $"{instance.name}_Type{GetInstanceVariantHash:D2}_{Pool[GetInstanceVariantHash].CountAll}";
            instance.transform.parent = DBObject.transform;
            var anim = instance.GetComponent<InstanceAnimationWithVariant<T>>();
            anim.State = ObjectEntityState.IsKilled;
            return anim;
        }
        protected void OnGetInstance(InstanceAnimationWithVariant<T> instance)
        {
            instance.gameObject.SetActive(true);
            instance.State = ObjectEntityState.Idle;
            instance.SetDefault();
            ActiveAnimations.Add(instance);
        }

        protected void OnReleaseInstance(InstanceAnimationWithVariant<T> instance)
        {
            instance.State = ObjectEntityState.IsKilled;
            ActiveAnimations.Remove(instance);
            instance.SetDefault();
            instance.transform.parent = DBObject.transform;
            instance.gameObject.SetActive(false);
        }

        // 풀에서 제거할 때 호출
        protected void OnDestroyInstance(InstanceAnimationWithVariant<T> instance)
        {
            Destroy(instance.gameObject);
        }

        public static InstanceAnimationWithVariant<T> Get(int hash)
        {
            return Pool[hash].Get();
        }
    }

    public abstract class InstanceAnimationPrefab<T> : InstanceAnimation where T : InstanceAnimationPrefab<T>
    {
        public static InstanceAnimationPrefab<T> MainInstance { get; private set; }
        protected override void KillInternal()
        {
            if (MainInstance != this)
            {
                ActiveAnimations.Remove(this);
                Destroy(this);
            }
            else
            {
                SetDefault();
                gameObject.SetActive(false);
            }
        }

        public override void InstanceAnimationClear()
        {
            MainInstance = null;
        }

        public override void InstanceAnimationInitialize(Transform instanceBuffer)
        {
            MainInstance = this;
            gameObject.SetActive(false);
            if (ActiveAnimations == null) ActiveAnimations = new HashSet<InstanceAnimation>();
        }

        public static InstanceAnimationPrefab<T> Get()
        {
            var item = Instantiate(MainInstance);
            ActiveAnimations.Add(item);
            return item;
        }

        public static InstanceAnimationPrefab<T> Get(Transform transform)
        {
            var item = Instantiate(MainInstance, transform);
            ActiveAnimations.Add(item);
            return item;
        }
    }
}