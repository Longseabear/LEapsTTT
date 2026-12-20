using Sirenix.OdinInspector;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using TTT.Common;
using TTT.System;
using UnityEngine;

namespace TTT.Animations
{
    [RequireComponent(typeof(AnimationPlayableWrapperController))]
    public class SimpleInstanceAnimation : InstanceAnimationPrefab<SimpleInstanceAnimation>
    {
        [Serializable]
        public class Configuration : InstanceAnimationPrefabConfiguration<Configuration, SimpleInstanceAnimation>
        {
            [SerializeField] public List<AnimationClipWrapper> Animations;
            public float ReleaseTime;
            public Configuration() : base()
            {
                ReleaseTime = 0.5f;
            }
        }
        public const string ReleaseLayerName = "Release";

        private AnimationPlayableWrapperController controller;
        public Configuration Config;
        public List<AnimationClipWrapper> Animations;
        public float ReleaseTime { get; private set; } = 0.5f;

        public enum AnimationVariant
        {
            PlayerRingAnim, EnemyRingAnim
        }

        public Renderer RingRenderer;

        public void Bake()
        {
            controller.Setup();
            foreach (var clip in Animations)
            {
                controller.Append(clip);
            }
        }

        public void Awake()
        {
            controller = GetComponent<AnimationPlayableWrapperController>();
            RingRenderer = GetComponentInChildren<Renderer>();
        }

        [Button]
        public void TestPlayRegister()
        {
            gameObject.SetActive(true);
            Initialize(Config);
            Play(null);
            UltimateDebugManager.Instance.RenderPlayable = this;
        }
        public override void Hide()
        {
            controller.Hide();
        }

        public override void Show()
        {
            controller.Show();
        }

        protected override void InitializeInternal(InstanceAnimationConfigurationBase configure)
        {
            ReleaseTime = 0.5f;
            if (configure is Configuration config)
            {
                Animations = config.Animations;
                ReleaseTime = config.ReleaseTime;
            }
            if(Animations.Count > 0) Bake();

            controller.EndType = Config.EndType;
            controller.Initialize();
        }

        protected override void PlayInternal()
        {
            State = ObjectEntityState.Idle;
            gameObject.SetActive(true);
            controller.Play(this);
        }

        public override void ReleaseStartInternal(Action onCompletion = null)
        {
            controller.LayerWeightChange(new LayerBlendingChange(Constant.ANIMATION_LAYER_DEFAULT_NAME, ReleaseLayerName, ReleaseTime));
            controller.ReleaseStart();
        }

        public override void SetDefault()
        {
            controller.RevertToDefault();
            gameObject.transform.localPosition = Vector3.zero;
            gameObject.transform.rotation = Quaternion.identity;
        }
    }
}