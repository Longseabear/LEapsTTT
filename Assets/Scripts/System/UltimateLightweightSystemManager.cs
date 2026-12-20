using Sirenix.OdinInspector;
using System.Collections.Generic;
using System.IO;
using TTT.Common;
using TTT.System.LightweightSystems;
using UnityEngine;

namespace TTT.System
{

    public class UltimateLightweightSystemManager : MonoBehaviour
    {
        public static UltimateLightweightSystemManager Instance { get; private set; }
        
        public static UltimateLightweightSystemManager SafeInstance()
        {
            if(Instance == null) Instance = FindObjectOfType<UltimateLightweightSystemManager>();
            return Instance;
        }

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

        public LightweightSystem this[LightweightSystemTokken tokken] => Systems[(int)tokken];

        [TabGroup("SystemOptionWriter")]
        [ShowInInspector]
        public LightweightSystemTokken SelectedSystemTokken { get; set; }

        // 선택된 시스템 표시
        [TabGroup("SystemOptionWriter")]
        [ShowInInspector]
        [InlineProperty] 
        public LightweightSystem SelectedSystem => Systems != null
            ? this[SelectedSystemTokken]
            : null;


        [TabGroup("Components")]
        [ListDrawerSettings(CustomAddFunction = "AddComponent")]
        [SerializeReference] public List<LightweightSystem> Systems = new List<LightweightSystem>();


        // Method to dynamically add components
        private LightweightSystem AddComponent()
        {
            return null;
        }

#if UNITY_EDITOR
        [Button("Generate Enum")]
        private void GenerateEnum()
        {
            string enumName = "LightweightSystemTokken";
            string directoryPath = Path.Combine(Application.dataPath, "Scripts/System/LightweightSystems");
            string filePath = Path.Combine(directoryPath, $"{enumName}.cs");

            if (!Directory.Exists(directoryPath))
            {
                Directory.CreateDirectory(directoryPath);
            }

            List<string> enumNames = new List<string>();
            int nullCount = 0;
            for (int i = 0; i < Systems.Count; i++)
            {
                if (!string.IsNullOrEmpty(Systems[i]?.Name))
                {
                    enumNames.Add(Systems[i].Name.Replace(" ", "_"));
                }
                else
                {
                    enumNames.Add($"Null_{nullCount++:D2}");
                }
            }

            string enumContent = EnumExtension.GenerateEnumContent(enumName, enumNames);

            File.WriteAllText(filePath, enumContent);
            Debug.Log($"Enum file generated at: {filePath}");

            // Unity Editor Refresh
            UnityEditor.AssetDatabase.Refresh();
        }
#endif
    }
}
