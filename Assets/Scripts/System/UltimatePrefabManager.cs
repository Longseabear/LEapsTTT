using Sirenix.OdinInspector;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TTT.Common;
using TTT.Core.Events;
using TTT.Rhythms;
using TTT.UIEvents;
using UnityEditor;
using UnityEngine;
using UnityEngine.Pool;
using static TTT.System.UltimatePrefabManager;

namespace TTT.System
{
    //public class PrefabSnapshot
    //{
    //    private Dictionary<Type, List<object>> _serializedDatas;

    //    public PrefabSnapshot(Dictionary<Type, List<PrefabPoolable>> _activeInstance)
    //    {
    //        _serializedDatas = new Dictionary<Type, List<object>>();

    //        foreach (var type in _activeInstance.Keys)
    //        {
    //            var items = _activeInstance[type];
    //            _serializedDatas[type] = new List<object>();
    //            foreach (var item in items)
    //            {
    //                _serializedDatas[type].Add(item.Save());
    //            }
    //        }
    //    }
    //    public void Restore(bool AllInstanceClear = false)
    //    {
    //        if (AllInstanceClear)
    //        {
    //            UltimatePrefabManager.Instance.ReleaseAll();
    //        }

    //        foreach (var kv in _serializedDatas)
    //        {
    //            foreach(var parameter in kv.Value)
    //            {
    //                var instance = UltimatePrefabManager.Instance.Instantiate(kv.Key);
    //                //instance.Restore(parameter);
    //            }
    //        }
    //    }
    //}

    public partial class UltimatePrefabManager : MonoBehaviour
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
                publishder.OnCreation.Notify(new PrefabManagerEvents.PrefabCreationEvent(prefabInfo.gameObject, Time.time));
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
                Destroy(instance);

                publishder.OnDestroyed.Notify(new PrefabManagerEvents.PrefabDestoryedEvent(instance, Time.time));
            };
        }

        public T Instantiate<T>(long entityID = 0) where T : PrefabPoolable
        {
            if(_pool.TryGetValue(typeof(T), out var pool))
            {
                var item = pool.Get();
                ObjectEntity.RegisterObjectEntity(entityID, item);
                return item as T;
            }
            return null;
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
            _pool.GetValueOrDefault(typeof(T))?.Release(instance);
            ObjectEntity.UnregisterObjectEntity(instance.EntityID);
        }

        public void ReleaseAll()
        {
            foreach(var kv in _activeInstance)
            {
                foreach(var item in kv.Value)
                {
                    _pool[kv.Key].Release(item);
                }
            }
        }

        public List<T> GetActiveInstances<T>() where T : PrefabPoolable
        { 
            return _activeInstance.GetValueOrDefault(typeof(T)).Cast<T>().ToList();
        }
    }

    public partial class UltimatePrefabManager
    {
        public void ClearCustomPrefab()
        {
            ObjectEntity.Clear();
        }

        public T InstantitatePrefab<T>(long entityID, T prefab) where T : ObjectEntity
        {
            var instance = Instantiate(prefab);
            ObjectEntity.RegisterObjectEntity(entityID, instance);

            if(instance is PrefabPoolable prefabPoolable)
            {
                _activeInstance[prefabPoolable.GetType()].Add(prefabPoolable);
            }

            instance.transform.parent = transform;
            return instance;
        }
        public void ReleasePrefab(long entityID)
        {
            var T = ObjectEntity.GetObject<ObjectEntity>(entityID);

            if (T is PrefabPoolable prefabPoolable)
            {
                _activeInstance[prefabPoolable.GetType()].Remove(prefabPoolable);
            }

            ObjectEntity.UnregisterObjectEntity(entityID);
            if (T != null && T.gameObject != null) T.Kill();
        }
    }
}
