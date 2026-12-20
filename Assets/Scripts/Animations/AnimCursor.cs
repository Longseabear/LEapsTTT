using DG.Tweening;
using System;
using UnityEngine;
using UnityEngine.VFX;

namespace TTT.Animations
{
    public class AnimCursor : InstanceAnimation<AnimCursor>
    {
        [Serializable]
        public class Configuration : InstanceAnimationConfiguration<Configuration, AnimCursor>
        {
            
            public Transform Follower = null;
            public Configuration() : base()
            {
                if (MainInstance is AnimCursor mainTemplate)
                {
                    Follower = mainTemplate.follow;
                }
            }

            public Configuration SetFollower(Transform transform)
            {
                Follower = transform;
                return this;
            }
        }
        public override int INITIAL_FULL_SIZE => 2;
        VisualEffect effect;
        Tween Animation;

        public float FadeOutPower = 6.0f;
        public float TargetPower = 2.37f;
        public float Duration = 0.5f;

        public Transform follow { get; private set; }

        public override void SetDefault()
        {
            var mainTemplate = MainInstance as AnimCursor;
            FadeOutPower = mainTemplate.FadeOutPower; // 6.0f;
            TargetPower = mainTemplate.TargetPower;// 2.37f;
            Duration = mainTemplate.Duration; // 0.5;
            Length = mainTemplate.Length; // 2.0f;

            gameObject.transform.localPosition = Vector3.zero;

            Animation?.Kill();
            Animation = null;
        }

        public void Awake()
        {
            effect = GetComponent<VisualEffect>();
            TargetPower = effect.GetFloat("RingPower");
        }


        public void OnEnable()
        {
            Show();
        }

        protected override void PlayInternal()
        {
            if (Animation != null) Animation.Kill();
            var sequence = DOTween.Sequence()
                .Join(DOTween.To(() => 0, x => effect.SetFloat("Alpha", x), 1f, Duration))
                .Join(DOTween.To(() => FadeOutPower, x => effect.SetFloat("RingPower", x), TargetPower, Duration));

            if(Length != 0)
            {
                sequence.AppendInterval(Length - Duration - Duration).AppendCallback(()=>ReleaseStart());
            }

            Animation = sequence;
        }

        public override void Show()
        {
            effect.GetComponent<Renderer>().enabled = true;
        }
        public override void Hide()
        {
            effect.GetComponent<Renderer>().enabled = false;   
        }

        public override void ReleaseStartInternal(Action onCompletion = null)
        {
            if (Animation != null) Animation.Kill();
            Animation = DOTween.Sequence()
                .Join(DOTween.To(() => effect.GetFloat("Alpha"), x => effect.SetFloat("Alpha", x), 0f, Duration))
                .Join(DOTween.To(() => effect.GetFloat("RingPower"), x => effect.SetFloat("RingPower", x), FadeOutPower, Duration))
                .OnComplete(() => { Pool.Release(this); onCompletion?.Invoke(); });
        }

        public void Update()
        {
            if(follow != null)
            {
                transform.localPosition = follow.position;
            }
        }

        protected override void InitializeInternal(InstanceAnimationConfigurationBase configure)
        {
            if(configure is Configuration config)
            {
                follow = config.Follower;
            }
        }
    }
}