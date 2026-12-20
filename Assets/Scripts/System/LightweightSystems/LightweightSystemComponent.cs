using System;
using System.Collections.Generic;
using System.Linq;
using TTT.GameObjects;
using Unity.VisualScripting;
using UnityEngine;

namespace TTT.System.LightweightSystems
{


    [Serializable]
    public class LightweightSystemComponent : MonoBehaviour, ISaveable
    {
        [Serializable]
        public struct LightweightComponentItem
        {
            [SerializeReference] public LightweightData Data;
            [SerializeField] public LightweightSystemTokken Tokken;

            public LightweightComponentItem Clone()
            {
                var item = new LightweightComponentItem();
                item.Data = Data.Clone();
                item.Tokken = Tokken;
                return item;
            }
        }

        [SerializeField] public List<LightweightComponentItem> LightweightDataList = new List<LightweightComponentItem>();

        public List<(IOnFixedUpdate Fun, LightweightData Data)> _onFixedUpdates { get; private set; }
        public List<(IOnLateUpdate Fun, LightweightData Data)> _onLateUpdates { get; private set; }
        public List<(IOnUpdate Fun, LightweightData Data)> _onUpdates { get; private set; }
        public List<(IOnCollision Fun, LightweightData Data)> _onCollisions { get; private set; }

        public UltimateLightweightSystemManager Manager => UltimateLightweightSystemManager.SafeInstance();
        public Dictionary<Type, LightweightData> Datas { get; private set; }

        public Dictionary<Type, MetadataComponent> MetaDataComponents { get; private set; } = new Dictionary<Type, MetadataComponent>();

        [SerializeField] public bool WarmUpMode = false;
        [SerializeField] public bool InitializeOnEnabled = true;

        public void AddMetaDataCompnoent(MetadataComponent components)
        {
            Debug.Log($"{gameObject.name} Added Metadata component: {components.gameObject.name}:{components.GetType()}");
            MetaDataComponents[components.GetType()] = components;
        }
        public T GetMetaDataComponent<T>() where T : MetadataComponent
        {
            return MetaDataComponents[typeof(T)] as T;
        }

        public T Query<T>() where T : LightweightData
        {
            return Datas[typeof(T)] as T;
        }

        private void AddSystemIfValid<T>(LightweightComponentItem item, List<(T Fun, LightweightData Data)> List)
        {
            if (Manager[item.Tokken] is T fun)
            {
                List.Add((fun, item.Data));
            }
        }

        private void SetupItem(LightweightComponentItem item)
        {
            if(item.Data == null)
            {
                item.Data = Manager[item.Tokken].GetDefaultData();
            }

            AddSystemIfValid(item, _onFixedUpdates);
            AddSystemIfValid(item, _onLateUpdates);
            AddSystemIfValid(item, _onUpdates);
            AddSystemIfValid(item, _onCollisions);
            Datas[item.Data.GetType()] = item.Data;

            item.Data.Bind(this);
            Manager[item.Tokken].OnAwake(item.Data);
        }

        public void Initialize(LightweightSystemComponentMeta Meta)
        {
            if(!WarmUpMode) Clear();

            foreach (var item in Meta.LightweightDataList)
            {
                SetupItem(item.Clone());
            }

            foreach (var item in LightweightDataList) Manager[item.Tokken].OnInitialize(item.Data);
        }

        public void Initialize()
        {
            foreach (var item in LightweightDataList) Manager[item.Tokken].OnInitialize(item.Data);
        }

        public void Append(LightweightComponentItem item)
        {
            LightweightDataList.Add(item);
            SetupItem(item);
        }

        public void Clear()
        {
            LightweightDataList = new List<LightweightComponentItem>();
            _onFixedUpdates.Clear();
            _onLateUpdates.Clear();
            _onUpdates.Clear();
            _onCollisions.Clear();
            Datas.Clear();
        }

        public void Awake()
        {
            Datas = new Dictionary<Type, LightweightData>();
            MetaDataComponents = new Dictionary<Type, MetadataComponent>();

            var Metas = GetComponentsInChildren<MetadataComponent>();
            foreach(var meta in Metas)
            {
                meta.Register(this);
            }

            _onFixedUpdates = new List<(IOnFixedUpdate Fun, LightweightData Data)>();
            _onLateUpdates = new List<(IOnLateUpdate Fun, LightweightData Data)>();
            _onUpdates = new List<(IOnUpdate Fun, LightweightData Data)>();
            _onCollisions = new List<(IOnCollision Fun, LightweightData Data)>();

            if (WarmUpMode)
            {
                foreach (var item in LightweightDataList)
                {
                    SetupItem(item); 
                }
            }
            else
            {
                Clear();
            }
        }

        public void OnEnable()
        {
            if(InitializeOnEnabled) foreach (var item in LightweightDataList) Manager[item.Tokken].OnInitialize(item.Data);
        }

        public void OnDisable()
        {
            foreach (var item in LightweightDataList) Manager[item.Tokken].OnReleased(item.Data);
            if (!WarmUpMode) Clear();
        }

        public object Save()
        {
            if (LightweightDataList == null || LightweightDataList.Count == 0)
            {
                Debug.LogWarning("LightweightDataList is empty or null.");
                return null;
            }

            string json = JsonUtility.ToJson(this);
            return json;
        }
        public void Restore(object parameter)
        {
            if (parameter is string json)
            {
                JsonUtility.FromJsonOverwrite(json, this);
            }
            else
            {
                Debug.LogError("Parameter is not a valid JSON string.");
            }
        }

        public void OnDestroy()
        {
            foreach (var item in LightweightDataList) Manager[item.Tokken].OnDestroy(item.Data);
        }
        public void Start()
        {
            foreach (var item in LightweightDataList) Manager[item.Tokken].OnStart(item.Data);
        }
        public void Update()
        {
            _onUpdates.ForEach(c => { if (c.Data.IsPlaying) c.Fun.OnUpdate(c.Data); });
        }
        public void FixedUpdate()
        {
            _onFixedUpdates.ForEach(c => { if (c.Data.IsPlaying) c.Fun.OnFixedUpdate(c.Data); });

        }
        public void LateUpdate()
        {
            _onLateUpdates.ForEach(c => { if (c.Data.IsPlaying) c.Fun.OnLateUpdate(c.Data); });
        }

        public void OnCollisionEnter(Collision collision)
        {
            _onCollisions.ForEach(c => { if (c.Data.IsPlaying) c.Fun.OnCollisionEnter(c.Data, collision); });
        }
        public void OnCollisionExit(Collision collision)
        {
            _onCollisions.ForEach(c => { if (c.Data.IsPlaying) c.Fun.OnCollisionExit(c.Data, collision); });
        }
        public void OnCollisionStay(Collision collision)
        {
            _onCollisions.ForEach(c=> { if (c.Data.IsPlaying) c.Fun.OnCollisionStay(c.Data, collision); });
        }
    }
}