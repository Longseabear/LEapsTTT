using Sirenix.OdinInspector;
using System;
using System.Collections.Generic;
using System.IO;
using TTT.Actions;
using TTT.Players;
using UnityEngine;

namespace TTT.System
{
    [Serializable]
    public struct SimualtionItem
    {
        [SerializeField] public long step;
        [SerializeReference] public ActionEvent Event;

        public SimualtionItem(long step, ActionEvent @event)
        {
            this.step = step;
            Event = @event;
        }
    }

    [Serializable]
    public class SimulationParam
    {
        private static string SaveRootPath => Application.persistentDataPath;// Path.Combine(, "SimulationParam.json");

        [SerializeField]
        public List<SimualtionItem> Events;

        [SerializeField]
        public PlayerMeta _Player;

        [SerializeField]
        public PlayerMeta _Enemy;

        public SimulationParam(PlayerMeta player, PlayerMeta enemy)
        {
            Events = new List<SimualtionItem>();
            _Player = player;
            _Enemy = enemy;
        }

        [Button]
        public void Save(string filename)
        {
            Save(this, filename);   
        }

        public static void Save(SimulationParam param, string filename)
        {
            string json = JsonUtility.ToJson(param, true);
            File.WriteAllText(Path.Combine(SaveRootPath, filename), json);
            Debug.Log($"SimulationParam saved to {Path.Combine(SaveRootPath, filename)}");
        }

        public static SimulationParam Load(string filename)
        {
            var filepath = Path.Combine(SaveRootPath, filename);
            if (!File.Exists(filepath))
            {
                Debug.LogWarning("Save file not found!");
                return null;
            }

            string json = File.ReadAllText(filepath);
            SimulationParam simulationParam = JsonUtility.FromJson<SimulationParam>(json);
            Debug.Log("SimulationParam loaded successfully.");
            return simulationParam;
        }
    }
}
