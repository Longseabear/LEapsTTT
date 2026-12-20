using Sirenix.OdinInspector;
using System;
using System.Collections.Generic;
using System.IO;
using TTT.Common;
using TTT.Skills;
using UnityEditor;
using UnityEngine;

namespace TTT.System
{
    public class UltimateSkillManager : MonoBehaviour
    {
        [Header("Instance")]
        [ShowInInspector] public static UltimateSkillManager Instance;

        public string SkillPrefabRootPath = "Skills";

        [Header("Loaded Prefabs")]
        [SerializeField, ReadOnly]
        public SkillMetaData[] skillArray;

        [Button("Load Prefabs All")]
        public void LoadPrefabsAll()
        {
            SkillMetaData[] prefabs = Resources.LoadAll<SkillMetaData>(SkillPrefabRootPath);

            if (prefabs.Length == 0)
            {
                Debug.LogWarning("No prefabs found in Resources folder!");
                return;
            }

            skillArray = new SkillMetaData[(int)SkillPrefab.Count];

            // 프리팹을 배열의 해당 위치에 할당
            foreach (var prefab in prefabs)
            {
                if(Enum.TryParse(prefab.Name, out SkillPrefab skill))
                {
                    skillArray[(int)skill] = prefab;
                }
                else
                {
                    Debug.LogWarning($"Prefab '{prefab.name}' has an invalid.");
                }
            }

            Debug.Log($"Loaded {prefabs.Length} prefabs into skillArray.");
        }
        
        [Button("Generate Enum")]
        private void GenerateEnum()
        {
            string enumName = "SkillPrefab";
            string directoryPath = Path.Combine(Application.dataPath, "Scripts/Skills");
            string filePath = Path.Combine(directoryPath, $"{enumName}.cs");

            if (!Directory.Exists(directoryPath))
            {
                Directory.CreateDirectory(directoryPath);
            }

            SkillMetaData[] prefabs = Resources.LoadAll<SkillMetaData>(SkillPrefabRootPath);

            List<string> enumNames = new List<string>();
            int nullCount = 0;
            for (int i = 0; i < prefabs.Length; i++)
            {
                if (!string.IsNullOrEmpty(prefabs[i]?.Name))
                {
                    enumNames.Add(prefabs[i].Name.Replace(" ", "_"));
                }
                else
                {
                    enumNames.Add($"Null_{nullCount++:D2}");
                }
            }

            string enumContent = EnumExtension.GenerateEnumContent(enumName, enumNames);
            enumContent.ApplyNameSpace("TTT.Skills");

            File.WriteAllText(filePath, enumContent);
            Debug.Log($"Enum file generated at: {filePath}");

            // Unity Editor Refresh
            AssetDatabase.Refresh();
            LoadPrefabsAll();
        }


        public Dictionary<long, SkillBase> SkillStore { get; private set; }

        public void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;

            LoadPrefabsAll();
            Initialize();
        }

        public SkillBase Get(long id)
        {
            if(SkillStore.TryGetValue(id, out var item))
            {
                return item;
            }
            throw new MissingReferenceException("An object that has not been warmed up is in use\n");
        }

        public SkillBase WarmUp(long id, SkillBase item)
        {
            item.transform.parent = transform;
            item.SetID(id);
            item.Setup();
            item.SetDefault();
            if (SkillStore.ContainsKey(id))
            {
                Destory(id);
            }
            SkillStore[id] = item;
            return item;
        }
        public SkillBase WarmUp(long id, SkillPrefab prefab)
        {
            SkillBase item = skillArray[(int)prefab].Instantiate();
            item.transform.parent = transform;
            item.SetID(id);
            item.Setup();
            item.SetDefault();
            if (SkillStore.ContainsKey(id))
            {
                Destory(id);
            }
            SkillStore[id] = item;
            return item;
        }

        public void Destory(long id)
        {
            SkillStore[id].Kill();
            SkillStore.Remove(id);
        }

        public void Clear()
        {
            if(SkillStore != null)
            {
                foreach (var item in SkillStore.Values) item.Kill();
            }
        }

        public void Initialize()
        {
            Clear();
            SkillStore = new Dictionary<long, SkillBase>();
        }
    }
}