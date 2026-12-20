using DG.Tweening;
using Sirenix.OdinInspector;
using TTT.Rhythms;
using UnityEngine;
using UnityEngine.Timeline;

namespace TTT.GameObjects
{
    public class BeatDoll : MonoBehaviour, IRhythmHandler
    {
        public enum ScaleMode
        {
            GlobalScale,
            XYZ
        }

        [Title("Scale Settings")]
        [EnumToggleButtons] 
        public ScaleMode Mode;

        [ShowIf("Mode", ScaleMode.GlobalScale)]
        [LabelText("Global Scale Factor")]
        [Range(0.1f, 10f)]
        [OnValueChanged("UpdateGrowScale")]
        public float globalScale = 1f;

        [ShowIf("Mode", ScaleMode.XYZ)]
        [LabelText("XYZ Scale")]
        [OnValueChanged("UpdateGrowScale")] 
        public Vector3 xyzScale = Vector3.one;

        [ShowInInspector]
        private Vector3 _OriginalScale;
        [ShowInInspector]
        private Vector3 _GrowScale;

        [Range(0.84f, 0.99f)]
        public float ShrinkScale = 0.9f;


        public void UpdateGrowScale()
        {
            switch (Mode)
            {
                case ScaleMode.GlobalScale:
                _GrowScale = Vector3.one * globalScale;
                break;
                case ScaleMode.XYZ:
                _GrowScale = xyzScale;
                break;
            }
        }
        public void Start()
        {
        }

        public void OnEnable()
        {
            _OriginalScale = transform.localScale;
            UpdateGrowScale();
        }

        public void Update()
        {
            float x = transform.localScale.x;
            float y = transform.localScale.y;
            float z = transform.localScale.z;

            x = _OriginalScale.x < x ? x * ShrinkScale : _OriginalScale.x;
            y = _OriginalScale.y < y ? y * ShrinkScale : _OriginalScale.y;
            z = _OriginalScale.z < z ? z * ShrinkScale : _OriginalScale.z;

            transform.localScale = new Vector3(x, y, z);
        }

        [Button("Simulation")]
        public void Receive()
        {
            if(gameObject.activeSelf) transform.localScale = Vector3.Scale(Vector3.one, _GrowScale);
        }
    }
}
