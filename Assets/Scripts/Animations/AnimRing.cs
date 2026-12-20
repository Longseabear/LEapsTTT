using Sirenix.OdinInspector;
using System;
using System.Collections.Generic;
using TMPro;
using TTT.System;
using UnityEngine;

namespace TTT.Animations
{

    public class AnimRing : InstanceAnimation<AnimRing>
    {
        [Serializable]
        public class Configuration : InstanceAnimationConfiguration<Configuration, AnimRing>
        {
            public float ReadyZoneTime = 1.5f;
            public float FadeInOutTime = 0.1f;
            public float target_t = 1.75f;


            public Configuration() : base()
            {
                Length = 2.0f;
                if(MainInstance is AnimRing mainTemplate)
                {
                    ReadyZoneTime = mainTemplate.Config.ReadyZoneTime;
                    FadeInOutTime = mainTemplate.Config.FadeInOutTime;
                    target_t = mainTemplate.Config.target_t;
                    Length = mainTemplate.Config.Length;
                }
            }

            public Configuration SetRingDetail(float length, float target)
            {
                Length = length;
                target_t = target;
                ReadyZoneTime = target - (length - target);
                return this;
            }
            public Configuration SetReadyZone(float t)
            {
                ReadyZoneTime = t;
                return this;
            }
            public Configuration SetFadeInOutTime(float t)
            {
                FadeInOutTime = t;
                return this;
            }
            public Configuration SetTargetTime(float t)
            {
                target_t = t;
                return this;
            }
        }

        public AnimRingMain Impl { get; private set; }

        [ColorUsage(true, true)]
        public Color ReadyZoneColor;
        [ColorUsage(true, true)]
        public Color ActionZoneColor;

        public override int INITIAL_FULL_SIZE => 16;

        public override void SetDefault()
        {
            Config = new Configuration();
        }

        void Start()
        {
        }

        void OnEnable()
        {
            Show();
        }

        void OnDisable()
        {
            Impl.OnMaterialAnimation?.Release();
            Impl.OnReleaseAnimation?.Release();
            Impl.OnTransformAnimation?.Release();
        }

        [Button("Bake")]
        public void BakeAnimation()
        {
            Impl.OnTransformAnimation = new SimpleAnimDirector();
            Impl.OnMaterialAnimation = new SimpleAnimDirector();
            Impl.OnReleaseAnimation = new SimpleAnimDirector();

            float ratio = Config.target_t / Config.Length;
            Impl._originPosition = (1 / (1 - ratio)) * (Impl.TargetPosition - ratio * Impl._DestPosition);
            Impl._originScale = (1 / (1 - ratio)) * (Impl.TargetScale - ratio * Impl._DestScale);

            //Animation
            Impl.OnTransformAnimation.Section(0, Config.Length)
                .OnPlay((t) => Impl.transform.localPosition = Vector3.Lerp(Impl._originPosition, Impl._DestPosition, t))
                .OnPlay((t) => Impl.transform.localScale = Vector3.Lerp(Impl._originScale, Impl._DestScale, t))
                .OnFinish(() => AnimationFinish());

            // Fade in Out
            Impl.OnMaterialAnimation.Section(0, Config.FadeInOutTime).OnPlay((t) => Impl.propertyBlock.SetFloat("_AlphaScale", t)).OnPlay((t) => Impl._dirty = true);
            Impl.OnMaterialAnimation.Section(Config.Length - Config.FadeInOutTime, Config.Length).OnPlay((t) => Impl.propertyBlock.SetFloat("_AlphaScale", 1f-t)).OnPlay((t) => Impl._dirty = true);

            // Color anim
            Impl.OnMaterialAnimation.Section(0).OnPlayEnter(()=> Impl.propertyBlock.SetColor("_RingColor", ReadyZoneColor)).OnPlayEnter(()=> Impl._dirty = true);
            Impl.OnMaterialAnimation.Section(Config.ReadyZoneTime).OnPlayEnter(() => Impl.propertyBlock.SetColor("_RingColor", ActionZoneColor)).OnPlayEnter(() => Impl._dirty = true);

            // Release animation
            Impl.OnReleaseAnimation.Section(0, Config.FadeInOutTime).OnPlay((t) => Impl.propertyBlock.SetFloat("_AlphaScale", 1-t)).OnPlay((t) => Impl._dirty = true)
                .OnFinish(() => AnimationFinish());
        }

        [SerializeField] public Configuration Config;

        private void Awake()
        {
            Impl = GetComponentInChildren<AnimRingMain>();
            if (Impl == null)
            {
                throw new NotImplementedException();
            }
        }

        [ShowInInspector]
        public string DebugCurTime => $"{Timer?.ToString() ?? ""}";


        [Button]
        public void TestPlayRegister()
        {
            gameObject.SetActive(true);
            Initialize(new Configuration());

            Play(null);

            UltimateDebugManager.Instance.RenderPlayable = this;
        }

        public TextMeshProUGUI DebugText;
        protected override void PlayInternal()
        {
            Impl.OnTransformAnimation.Play();
            Impl.OnMaterialAnimation.Play();
        }

        [Button]
        public override void ReleaseStartInternal(Action onCompletion = null)
        {
            Impl.OnMaterialAnimation.Release();

            if (Timer != null)
            {
                Impl.OnReleaseAnimation.Initialize(Timer.MakeSubTimer(Timer.ElapsedTime));
                Impl.OnReleaseAnimation.Play().OnCompletion(onCompletion);
            }
        }
        private void AnimationFinish()
        {
            AnimRing.Pool.Release(this);
        }
        
        // Update is called once per frame
        void Update()
        {
            if (DebugText != null) DebugText.text = Timer.ToString();
        }

        public override void Hide()
        {
            Impl.GetComponent<Renderer>().enabled = false;
        }

        public override void Show()
        {
            Impl.GetComponent<Renderer>().enabled = true;
        }

        protected override void InitializeInternal(InstanceAnimationConfigurationBase configure)
        {
            Config = configure as Configuration;
            BakeAnimation();
            Impl.OnTransformAnimation.Initialize(this);
            Impl.OnMaterialAnimation.Initialize(this);
        }
    }
}