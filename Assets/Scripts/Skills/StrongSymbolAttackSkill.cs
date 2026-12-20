using Sirenix.OdinInspector;
using System;
using System.Collections.Generic;
using System.Linq;
using TTT.Actions;
using TTT.Animations;
using TTT.Attributes;
using TTT.GameObjects;
using TTT.Physics;
using TTT.System;
using TTT.System.LightweightSystems;
using UnityEngine;

namespace TTT.Skills
{
    [Serializable, RequireComponentInChildren(typeof(SymbolMeta)), RequireComponentInChildren(typeof(LightweightSystemComponent))]
    public class StrongSymbolAttackSkill : SkillBase, IRenderableObject, ISkillAccuracy
    {
        [Serializable]
        public class Parameter : SkillParameter
        {
            public long CreatedSymbolID;
            public int PlayerID;
            public Vector3 Position;
            public Parameter() { }
            public Parameter(long symbolID, int playerID, Vector3 position)
            {
                CreatedSymbolID = symbolID;
                PlayerID = playerID;
                Position = position;
            }
            public Parameter(Parameter param)
            {
                CreatedSymbolID = param.CreatedSymbolID;
                PlayerID = param.PlayerID;
                Position = param.Position;
            }

            public override SkillParameter Clone()
            {
                return new Parameter(this);
            }
        }

        // Initialize Parameter
        public Parameter Param;
        public override SkillParameter GetParameter => Param;

        public float StartTime { get; set; } = 0;
        public float ElapsedTime => Timer.ElapsedTime - StartTime;
        public float TimeScale => Timer.TimeScale;

        public float Length = 1.0f;

        // Animation Runtime variable
        public AnimationPlayableWrapperController Controller { get; private set; }

        public AnimationClipWrapper Clip;
        public PhaseController PhaseController { get; private set; }

        public Transform SymbolAnimationObject;

        public LightweightSystemComponent LWSystemComponent { get; private set; }

        [ShowInInspector, SerializeField] public RigidbodyState _FinalState;
            
        public SymbolMeta SymbolMeta { get; private set; }

        public SkillAccuracyType GetAccuracy => (SkillAccuracyType)PhaseController?.GetPhase();

        public void Bake()
        {
            Controller = GetComponent<AnimationPlayableWrapperController>();
            Controller.Setup().Append(Clip);
            Controller.UpdateMode = AnimationPlayableUpdateMode.Manuel;
            Controller.OnAnimationInternalKilled += Kill;

            PhaseController = new PhaseController(Timer);
            PhaseController.AddPhase(0f, (int)SkillAccuracyType.MISS_PHASE);
            PhaseController.AddPhase(0.15f, (int)SkillAccuracyType.OKEY_PHASE);
            PhaseController.AddPhase(0.3f, (int)SkillAccuracyType.COOL_PHASE);
            PhaseController.AddPhase(0.45f, (int)SkillAccuracyType.PERFECT_PHASE);
            PhaseController.AddPhase(0.55f, (int)SkillAccuracyType.COOL_PHASE);
            PhaseController.AddPhase(0.7f, (int)SkillAccuracyType.OKEY_PHASE);
            PhaseController.AddPhase(0.85f, (int)SkillAccuracyType.MISS_PHASE);
        }

        [Button]
        public void TestPlay()
        {
            UltimateDebugManager.Instance.Play(this);
        }

        public void Awake()
        {
            Bake();
            GetComponent<Animator>().runtimeAnimatorController = null;
            State = ObjectEntityState.IsKilled;
            SymbolMeta = GetComponentInChildren<SymbolMeta>();
            LWSystemComponent = GetComponent<LightweightSystemComponent>();

            LWSystemComponent.InitializeOnEnabled = true;
            LWSystemComponent.enabled = false;
        }

        private bool _ownsCamera;

        public override void CastInternal()
        {
            StartTime = 0;
            Controller.Play(this);

            SymbolMeta.Bind(Param.CreatedSymbolID, Param.PlayerID);
            LWSystemComponent.enabled = true;
            PhaseController.Initialize(Timer);
            transform.position = Param.Position;

            // Camera move
            UltimateGamePlay.Instance.CameraDirector.Request(CameraUtils.CameraTypes.TOP_VIEW, CameraUtils.Priority.Normal);
            _ownsCamera = true;
        }

        public override void InitializeInternal(SkillParameter parameter)
        {
            if(parameter is Parameter param)
            {
                Param = new Parameter(param);
            }
            Controller.Initialize();
        }

        public override void KillInternal()
        {
            Controller.Kill();
            gameObject.SetActive(false);
            if (!_ownsCamera) return;
            _ownsCamera = false;
            UltimateGamePlay.Instance.CameraDirector.Release(CameraUtils.CameraTypes.TOP_VIEW, CameraUtils.Priority.Normal);
        }

        public override void ReleaseInternal()
        {
            Kill();
        }

        public override void SetDefaultInternal()
        {
            Controller.RevertToDefault();
        }

        public override void SetupInternal()
        {
            
        }

        // Rendering Section
        public void Hide()
        {
            Controller.Hide();
        }

        public void Show()
        {
            Controller.Show();
        }

        public void ReleaseStart(Action onCompletion = null)
        {
            Controller.ReleaseStart();
            Kill();
        }
        public void FixedUpdate()
        {
            if (State == ObjectEntityState.IsPlaying && Timer.Step == 50) // Completion Target 50(1s)
            {
                _FinalState.position = new Vector3(transform.position.x, _FinalState.position.y, transform.position.z);
                SymbolMeta.OccurBatchEvent(_FinalState);
            }
        }
        public void Update()
        {
            if (State == ObjectEntityState.IsPlaying) Controller.Evaluate();
        }


        private void OnValidate()
        {
            var attributes = this.GetType()
                .GetCustomAttributes(typeof(RequireComponentInChildrenAttribute), inherit: true)
                .Cast<RequireComponentInChildrenAttribute>();

            foreach (var attribute in attributes)
            {
                var requiredType = attribute.RequiredType;

                var component = GetComponentInChildren(requiredType, includeInactive: true);
                if (component == null)
                {
                    Debug.LogError($"{requiredType.Name} is required as a child of {this.name}, but it is missing.");
                }
                else
                {
                    Debug.Log($"{requiredType.Name} found in {this.name} or its children.");
                }
            }
        }

    }
}
