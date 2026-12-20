using System;
using TTT.Assets.Scripts.GameObjects;
using TTT.GameObjects;
using TTT.Physics;
using TTT.Skills;
using UnityEngine;

namespace TTT.System.LightweightSystems
{
    [Serializable]
    public class BlockageSymbolData : LightweightData
    {
        public long Identification { get; private set; }
        public Rigidbody TargetRigidBody { get; private set; }
        public ISkillAccuracy SkillAccuracyProvider { get; private set; }
        public SymbolMeta SymbolMeta { get; private set; }
        public BlockageSymbolHandler Handler { get; private set; }
        public InputSystemMeta InputSystemMeta { get; private set; }
        public SymbolEdgeRenderer EdgeRenderer { get; private set; }

        public SkillBase _skillBase { get; private set; }
        
        public BlockageSymbolData() 
        {
            IsPlaying = false;
        }
        public override LightweightData Clone()
        {
            var item = new BlockageSymbolData();
            return item;
        }

        public override void OnBind()
        {
            SkillAccuracyProvider = Component.GetComponent<ISkillAccuracy>();
            SymbolMeta = Component.GetMetaDataComponent<SymbolMeta>();
            InputSystemMeta = Component.GetMetaDataComponent<InputSystemMeta>();
            EdgeRenderer = Component.GetMetaDataComponent<SymbolEdgeRenderer>();
            _skillBase = Component.GetComponentInParent<SkillBase>();
        }

        public class BlockageSymbolHandler : DataSystemHandler<BlockageSymbolData, BlockageSymbolSystem>
        {
            public bool IsActive = false;
            public BlockageSymbolHandler(BlockageSymbolData data, BlockageSymbolSystem system) : base(data, system)
            {

            }
            public void Initialize()
            {
                Data.InputSystemMeta.Initialize(false);
                Data.InputSystemMeta.OnMouseClickPublisher += OnMouseClick;
                Data.InputSystemMeta.OnMouseExitPublisher += OnMouseExit;
                Data.InputSystemMeta.OnMouseEnterPublisher += OnMouseEnter;
            }
            public void Destroy()
            {
                Data.InputSystemMeta.OnMouseClickPublisher -= OnMouseClick;
                Data.InputSystemMeta.OnMouseEnterPublisher -= OnMouseEnter;
                Data.InputSystemMeta.OnMouseExitPublisher -= OnMouseExit;
            }
            public void OnMouseClick(InputSystemMeta Meta)
            {
                if (IsActive) System.OnMouseClick(Data, Meta);
            }
            public void OnMouseEnter(InputSystemMeta Meta)
            {
                if (IsActive) System.OnMouseEnter(Data, Meta);
            }
            public void OnMouseExit(InputSystemMeta Meta)
            {
                if (IsActive) System.OnMouseExit(Data, Meta);
            }

        }

        public class BlockageSymbolSystem : LightweightSystem<BlockageSymbolData>
        {
            [SerializeField] BlockageSymbolData data;

            public float DefaultPower = 10f;

            public override LightweightData GetDefaultData()
            {
                return data.Clone();
            }

            public override void OnAwakeInternal(BlockageSymbolData Data)
            {
                Data.Handler = new BlockageSymbolHandler(Data, this);
                Data.Handler.Initialize();
                Data.Handler.IsActive = false;
            }

            public override void OnDestoryInternal(BlockageSymbolData Data)
            {
                Data.Handler.Destroy();
                Data.Handler = null;
            }

            public override void OnInitializeInternal(BlockageSymbolData Data)
            {
                Data.IsPlaying = true;
                Data.Handler.IsActive = true;
                Data.InputSystemMeta.Request();
            }

            public override void OnReleasedInternal(BlockageSymbolData Data)
            {
                Data.IsPlaying = false;
                Data.Handler.IsActive = false;
                Data.InputSystemMeta.Release();
            }

            public void OnMouseEnter(BlockageSymbolData Data, InputSystemMeta Meta)
            {
                Data.EdgeRenderer.EnableEdge();
            }

            public void OnMouseExit(BlockageSymbolData Data, InputSystemMeta Meta)
            {
                Data.EdgeRenderer.DisableEdge();
            }

            public void OnMouseClick(BlockageSymbolData Data, InputSystemMeta Meta)
            {
                if (!Data.SymbolMeta.IsFinished && Meta.ContactWorldPosition.HasValue)
                {
                    Data.IsPlaying = false;
                    var accuracy = Data.SkillAccuracyProvider.GetAccuracy;
                    Debug.Log($"{accuracy}");

                    RigidbodyState RBstate = new RigidbodyState();
                    RBstate.position = Data.SymbolMeta.transform.position;
                    RBstate.rotation = Data.SymbolMeta.transform.rotation;

                    Vector3 force = Vector3.Normalize(Meta.transform.position - Meta.ContactWorldPosition.Value);
                    switch (accuracy)
                    {
                        case SkillAccuracyType.MISS_PHASE:
                            force *= 0.1f * DefaultPower;
                            break;
                        case SkillAccuracyType.OKEY_PHASE:
                            force *= 0.5f * DefaultPower;
                            break;
                        case SkillAccuracyType.COOL_PHASE:
                            force *= 1.0f * DefaultPower;
                            break;
                        case SkillAccuracyType.PERFECT_PHASE:
                            force *= 1.5f * DefaultPower;
                            break;
                    }

                    Data.SymbolMeta.OccurBatchEventWithForce(RBstate, force);
                    Data._skillBase.Kill();
                }
            }
        }
    }
}
