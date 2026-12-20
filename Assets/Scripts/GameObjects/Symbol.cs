using DG.Tweening;
using Sirenix.OdinInspector;
using System;
using TTT.Physics;
using TTT.Rhythms;
using TTT.System;
using UnityEngine;
using System.Collections.Generic;
using System.Linq;
using TTT.System.LightweightSystems;

#if UNITY_EDITOR
using UnityEditor;
#endif

namespace TTT.GameObjects
{
    public struct SymbolState
    {
        public long EntityID;
        public int player;
        public RigidbodyState state;
        public SymbolState(long ID, int player, RigidbodyState state)
        {
            this.EntityID = ID;
            this.player = player;
            this.state = state;
        }
    }

    [RequireComponent(typeof(Rigidbody))]
    public class Symbol : PrefabPoolable, IRhythmHandler, ISaveable
    {
        public ObjectEntityState ObjectState { get; private set; }
        public Rigidbody Rigidbody { get; set; }
        public int PlayerID { get; private set; }
        public LightweightSystemComponent LightweightSystem { get; private set; }

        public LightweightSystemComponentMeta LightweightSystemMeta;

        public void Awake()
        {
            Rigidbody = GetComponent<Rigidbody>();
            LightweightSystem = GetComponent<LightweightSystemComponent>();
            ObjectState = ObjectEntityState.IsKilled;
        }

        public override void OnInitialized()
        {
            Rigidbody.velocity = Vector3.zero;
            Rigidbody.angularVelocity = Vector3.zero;
            Rigidbody.position = Vector3.zero;
            Rigidbody.rotation = Quaternion.identity;
            transform.position = Vector3.zero;
            transform.rotation = Quaternion.identity;
            
            Rigidbody.ResetInertiaTensor();
            ObjectState = ObjectEntityState.Idle;
        }

        public void Initialize(int playerID, RigidbodyState state)
        {
            PlayerID = playerID;
            state.Restore(Rigidbody);
            transform.position = state.position;
            transform.rotation = state.rotation;

            LightweightSystem.Initialize(LightweightSystemMeta);
            ObjectState = ObjectEntityState.IsPlaying;
        }
        public void Initialize(SymbolState state)
        {
            PlayerID = state.player;
            state.state.Restore(Rigidbody);
            transform.position = state.state.position;
            transform.rotation = state.state.rotation;

            LightweightSystem.Initialize(LightweightSystemMeta);

            ObjectState = ObjectEntityState.IsPlaying;
        }

        public void Receive()
        {
        }

        public override void Kill()
        {
            UltimatePrefabManager.Instance.Release(this);
            ObjectState = ObjectEntityState.IsKilled;
        }
        public void Release()
        {
            ObjectState = ObjectEntityState.IsReleasing;

            Renderer renderer = GetComponent<Renderer>();
            // Ensure we have a Renderer to fade out
            if (renderer != null)
            {
                // Get the current color of the material
                Color originalColor = renderer.material.color;

                // Fade the alpha of the material's color to 0 over the duration
                renderer.material.DOFade(0, 1.0f).OnComplete(() => 
                {
                    Kill();
                });
            }
        }

        public void Restore(object parameter)
        {
            if (parameter is SymbolState meta)
            {
                PlayerID = meta.player;
                meta.state.Restore(Rigidbody);
            }
            else
            {
                throw new InvalidCastException($"State restore fail! {this}");
            }
        }
        
        public object Save()
        {
            return new SymbolState(EntityID, PlayerID, new RigidbodyState(Rigidbody));
        }


        // ------------------------
        [Button("Force Test")]
        void AddForceTest(float forceAmount, Vector3 direction)
        {
            Rigidbody.AddForce(direction * forceAmount, ForceMode.Impulse);
        }

        [SerializeField, ShowInInspector]
        private List<Vector3> BoundLocalPoints;

        public List<Vector3> GetBoundGlobalPosition => BoundLocalPoints
                        .Select(localPoint => Rigidbody.position + Rigidbody.rotation * localPoint)
                        .ToList();
        public List<Vector3> GetBoundLocalPosition => BoundLocalPoints
                .Select(localPoint => Rigidbody.rotation * localPoint)
                .ToList();
        public List<Vector3> GetBoundGlobalPositionFromTranspose => BoundLocalPoints
                        .Select(localPoint => Rigidbody.position + Rigidbody.rotation * localPoint)
                        .ToList();

        [Button("Calibrate Points")]
        public void Calibration()
        {
#if UNITY_EDITOR
            Undo.RecordObject(this, "Calibrate Points");
#endif
            Quaternion initialRotation = transform.rotation;
            transform.rotation = Quaternion.identity;

            BoundLocalPoints = new List<Vector3>();

            var renderer = GetComponent<Renderer>();
            var bounds = renderer.bounds; // Renderer.bounds로 스케일 적용된 월드 공간 경계 상자 가져오기

            Debug.Log(bounds.min);
            Debug.Log(bounds.max);
            Debug.Log(bounds.center);
            BoundLocalPoints.Add(new Vector3(transform.position.x + bounds.min.x, 0, transform.position.z + bounds.min.z));
            BoundLocalPoints.Add(new Vector3(transform.position.x + bounds.min.x, 0, transform.position.z + bounds.max.z));
            BoundLocalPoints.Add(new Vector3(transform.position.x + bounds.max.x, 0, transform.position.z + bounds.min.z));
            BoundLocalPoints.Add(new Vector3(transform.position.x + bounds.max.x, 0, transform.position.z + bounds.max.z));

            transform.rotation = initialRotation;

            //Debug
            for (int i = 0; i < 4; i++)
            {
                int j = (i + 1) % 4;
                Debug.DrawLine(GetBoundGlobalPosition[i], GetBoundGlobalPosition[j], Color.white, 1.0f);
            }
        }


    }
}
