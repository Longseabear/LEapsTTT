using Sirenix.OdinInspector;
using System;
using System.Collections.Generic;
using TTT.Common;
using TTT.Rhythms;
using UnityEngine;

namespace TTT.System
{
    public class UltimateRhythmManager : MonoBehaviour
    {
        public List<BeatObjectInfo> InitialBeatObjectInfo;

        [ReadOnly]
        public BeatUnit[] _BeatUnits;

        [Header("Instance")]
        public static UltimateRhythmManager Instance;

        public class BeatUnit
        {
            [ShowInInspector] public List<IRhythmHandler> Handlers = new List<IRhythmHandler>();
            public BeatUnit()
            {
                Initialize();
            }

            public void Initialize()
            {
                Handlers = new List<IRhythmHandler>();
            }
            public void Register(IRhythmHandler handler)
            {
                Handlers.Add(handler);
            }
            public void Unregister(IRhythmHandler handler)
            {
                Handlers.Remove(handler);
            }
            public void Receive()
            {
                foreach (var handler in Handlers)
                {
                    handler.Receive();
                }
            }
        }



        [Serializable]
        public class BeatObjectInfo
        {
            public GameObject GameObject;
            public int MeasureIndex;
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

            _BeatUnits = new BeatUnit[Constant.NUM_BEAT_ON_MEASURE];
            for (int i = 0; i < _BeatUnits.Length; i++)
            {
                _BeatUnits[i] = new BeatUnit(); 
                _BeatUnits[i].Initialize();
            }

            foreach (var item in InitialBeatObjectInfo)
            {
                _BeatUnits[item.MeasureIndex].Register(item.GameObject.GetComponent<IRhythmHandler>());
            }
        }
    }
}
