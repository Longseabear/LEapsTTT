using Sirenix.OdinInspector;
using System;
using TTT.Common;
using TTT.System;
using UnityEngine;

namespace TTT.Animations
{
    [RequireComponent(typeof(AnimationPlayableWrapperController))]
    public class CircleIndicatorAnim : InstanceAnimationWithVariant<CircleIndicatorAnim>
    {
        [Serializable]
        public class Configuration : InstanceAnimationVariantConfiguration<Configuration, CircleIndicatorAnim>
        {
            public AnimationClipWrapper FadeInAnimClip;
            public AnimationClipWrapper FadeOutAnimClip;
            public AnimationClipWrapper ScaleDownAnimClip;

            public Configuration(AnimationVariant variant) : base((int)variant)
            {
                if (MainInstance[(int)variant] is CircleIndicatorAnim mainTemplate)
                {
                    FadeInAnimClip = mainTemplate.Config.FadeInAnimClip.DeepCopy();
                    FadeOutAnimClip = mainTemplate.Config.FadeOutAnimClip.DeepCopy();
                    ScaleDownAnimClip = mainTemplate.Config.ScaleDownAnimClip.DeepCopy();
                }
            }
        }

        public const string ReleaseLayerName = "Release";

        public AnimationVariant Variant;
        [ShowInInspector] public float ReleaseTime = 0.833f;

        private AnimationPlayableWrapperController controller;
        public Configuration Config;
        public override int INITIAL_FULL_SIZE => 5;
        public override int GetInstanceVariantHash => (int)Variant;

        public enum AnimationVariant
        {
            PlayerRingAnim, EnemyRingAnim
        }

        public Renderer RingRenderer;

        public void Bake()
        {
            controller.Setup().Append(Config.FadeInAnimClip, Config.FadeOutAnimClip, Config.ScaleDownAnimClip);
            AnimationClipWrapper Release = new AnimationClipWrapper(Config.FadeOutAnimClip.Clip, ReleaseLayerName);
            controller.Append(Release);

            controller.OnAnimationInternalReleased += () => ReleaseStart();
            controller.OnAnimationInternalKilled += () => Kill();
        }

        public void Awake()
        {
            controller = GetComponent<AnimationPlayableWrapperController>();
            Bake();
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
            bool needBake = true;
            if(configure is Configuration config)
            {
                needBake &= Config.FadeInAnimClip.CopyProperty(config.FadeInAnimClip);
                needBake &= Config.ScaleDownAnimClip.CopyProperty(config.ScaleDownAnimClip);
                needBake &= Config.FadeOutAnimClip.CopyProperty(config.FadeOutAnimClip);
            }
            controller.EndType = Config.EndType;
            if (needBake)
            {
                Bake();
            }
            controller.Initialize();
        }

        protected override void PlayInternal()
        {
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
        }

        protected override void KillInternal()
        {
            controller.Kill();
            base.KillInternal();
        }
    }
}