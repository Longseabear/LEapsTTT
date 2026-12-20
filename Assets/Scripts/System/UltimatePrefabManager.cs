using Sirenix.OdinInspector;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TTT.Common;
using TTT.Core.Events;
using TTT.Rhythms;
using TTT.UIEvents;
using UnityEngine;
using UnityEngine.Pool;

namespace TTT.System
{
    public class UltimatePrefabManager : MonoBehaviour
    {
        [Header("Instance")]
        public static UltimatePrefabManager Instance;

        private Dictionary<Type, ObjectPool<PrefabPoolable>> _pool;
        private Dictionary<Type, List<PrefabPoolable>> _activeInstance { get; set; }

        [Serializable]
        public class PrefabInfo
        {
            public PrefabPoolable gameObject;
            public int PreCreatedSize = 10;
            public int MaximumInstanceSize = 1000;
        }
        public List<PrefabInfo> PrefabInfos;

        public class PrefabEventPunlisher
        {
            public Publisher<PrefabManagerEvents.PrefabCreationEvent> OnCreation { get; private set; }
            public Publisher<PrefabManagerEvents.PrefabInitializedEvent> OnInitialized { get; private set; }
            public Publisher<PrefabManagerEvents.PrefabReleasedEvent> OnReleased { get; private set; }
            public Publisher<PrefabManagerEvents.PrefabDestoryedEvent> OnDestroyed { get; private set; }

            public PrefabEventPunlisher()
            {
                OnCreation = new Publisher<PrefabManagerEvents.PrefabCreationEvent>();
                OnInitialized = new Publisher<PrefabManagerEvents.PrefabInitializedEvent>();
                OnReleased = new Publisher<PrefabManagerEvents.PrefabReleasedEvent>();
                OnDestroyed = new Publisher<PrefabManagerEvents.PrefabDestoryedEvent>();
            }

            public void SubscribeAll(object instance)
            {
                if (instance is ISubscriber<PrefabManagerEvents.PrefabCreationEvent> creationEvent)
                {
                    OnCreation.Subscribe(creationEvent);
                }
                if (instance is ISubscriber<PrefabManagerEvents.PrefabInitializedEvent> initializeEvent)
                {
                    OnInitialized.Subscribe(initializeEvent);
                }
                if (instance is ISubscriber<PrefabManagerEvents.PrefabReleasedEvent> releaseEvent)
                {
                    OnReleased.Subscribe(releaseEvent);
                }
                if (instance is ISubscriber<PrefabManagerEvents.PrefabDestoryedEvent> destoryEvent)
                {
                    OnDestroyed.Subscribe(destoryEvent);
                }
            }
            public void UnsubscribeAll(object instance)
            {
                if (instance is ISubscriber<PrefabManagerEvents.PrefabCreationEvent> creationEvent)
                {
                    OnCreation.Unsubscribe(creationEvent);
                }
                if (instance is ISubscriber<PrefabManagerEvents.PrefabInitializedEvent> initializeEvent)
                {
                    OnInitialized.Unsubscribe(initializeEvent);
                }
                if (instance is ISubscriber<PrefabManagerEvents.PrefabReleasedEvent> releaseEvent)
                {
                    OnReleased.Unsubscribe(releaseEvent);
                }
                if (instance is ISubscriber<PrefabManagerEvents.PrefabDestoryedEvent> destoryEvent)
                {
                    OnDestroyed.Unsubscribe(destoryEvent);
                }
            }
        }
        public Dictionary<Type, PrefabEventPunlisher> PrefabEventPublisher { get; private set; }

        public void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);

            Initialize();
        }   

        [Button("Initialize")]
        public void Initialize()
        {
            if (_pool != null) return;
            _pool = new Dictionary<Type, ObjectPool<PrefabPoolable>>();
            _activeInstance = new Dictionary<Type, List<PrefabPoolable>>();
            PrefabEventPublisher = new Dictionary<Type, PrefabEventPunlisher>();

            ObjectEntity.Clear();

            foreach (var prefab in PrefabInfos)
            {
                var group = new GameObject(prefab.gameObject.name);
                group.name = prefab.gameObject.name; 
                group.transform.parent = transform;

                var publisher = new PrefabEventPunlisher();
                PrefabEventPublisher[prefab.gameObject.GetType()] = publisher;
                
                _pool[prefab.gameObject.GetType()] = new ObjectPool<PrefabPoolable>(
                        OnCreateInstance(prefab, group.transform, publisher),
                        OnInitialized(publisher),
                        OnReleased(publisher),
                        OnDestroyed(publisher), false, prefab.PreCreatedSize, prefab.MaximumInstanceSize
                    );
                _activeInstance[prefab.gameObject.GetType()] = new List<PrefabPoolable>();

                for (int i = 0; i < prefab.PreCreatedSize; i++)
                {
                    _pool[prefab.gameObject.GetType()].Release(OnCreateInstance(prefab, group.transform, publisher)());
                } 
            }
        }

        private Func<PrefabPoolable> OnCreateInstance(PrefabInfo prefabInfo, Transform parent, PrefabEventPunlisher publishder)
        {
            return () => {
                var obj = Instantiate<PrefabPoolable>(prefabInfo.gameObject, parent);
                obj.OnCreated();
                publishder.OnCreation.Notify(new PrefabManagerEvents.PrefabCreationEvent(obj, Time.time));
                return obj;
            };
        }
        private Action<PrefabPoolable> OnInitialized(PrefabEventPunlisher publishder)
        {
            return (PrefabPoolable instance) => {
                instance.gameObject.SetActive(true);
                instance.OnInitialized();
                _activeInstance[instance.GetType()].Add(instance);

                publishder.OnInitialized.Notify(new PrefabManagerEvents.PrefabInitializedEvent(instance, Time.time));
            };
        }
        private Action<PrefabPoolable> OnReleased(PrefabEventPunlisher publishder)
        {
            return (PrefabPoolable instance) =>
            {
                instance.OnReleased();

                if (instance.EntityID != 0) ObjectEntity.UnregisterObjectEntity(instance.EntityID);

                instance.gameObject.SetActive(false);
                _activeInstance[instance.GetType()].Remove(instance);
                publishder.OnReleased.Notify(new PrefabManagerEvents.PrefabReleasedEvent(instance, Time.time));
            };
        }
        private Action<PrefabPoolable> OnDestroyed(PrefabEventPunlisher publishder)
        {
            return (PrefabPoolable instance) =>
            {
                instance.OnDestroyed();
                Destroy(instance.gameObject);

                publishder.OnDestroyed.Notify(new PrefabManagerEvents.PrefabDestoryedEvent(instance, Time.time));
            };
        }

        public T Instantiate<T>(long entityID = 0) where T : PrefabPoolable
        {
            return Instantiate(typeof(T), entityID) as T;
        }
        public PrefabPoolable Instantiate(Type type, long entityID = 0)
        {
            if (_pool.TryGetValue(type, out var pool))
            {
                var item = pool.Get();
                ObjectEntity.RegisterObjectEntity(entityID, item);
                return item;
            }
            return null;
        }
        public T Instantiate<T>(Vector3 position, Quaternion rotation) where T : PrefabPoolable
        {
            var instance = Instantiate<T>();
            instance.transform.position = position;
            instance.transform.rotation = rotation;
            return instance;
        }
        public void Release<T>(T instance) where T : PrefabPoolable
        {
            if (instance == null) return;
            var type = instance.GetType();
            if (_activeInstance.TryGetValue(type, out var list) && list.Contains(instance))
                _pool[type].Release(instance);
        }

        public void ReleaseAll()
        {
            // The pool's release callback removes the returned item from this list.
            foreach (var pair in _activeInstance)
                while (pair.Value.Count != 0)
                    _pool[pair.Key].Release(pair.Value[pair.Value.Count - 1]);
        }

        public List<T> GetActiveInstances<T>() where T : PrefabPoolable
        { 
            return _activeInstance.GetValueOrDefault(typeof(T)).Cast<T>().ToList();
        }
    }

}
