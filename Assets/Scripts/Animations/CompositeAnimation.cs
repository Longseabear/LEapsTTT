using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using TTT.Rhythms;
using TTT.System;
using UnityEngine;

namespace TTT.Animations
{
    public class CompositeAnimation : InstanceAnimation<CompositeAnimation>
    {
        public List<InstanceAnimation> AnimationList { get; private set; }
        public Dictionary<Type, InstanceAnimation> AnimationDictionary { get; private set; }

        public override int INITIAL_FULL_SIZE => 16;

        public Action<CompositeAnimation> OnPlaying;

        public override void SetDefault()
        {
            AnimationList = new List<InstanceAnimation>();
            AnimationDictionary = new Dictionary<Type, InstanceAnimation>();
            OnPlaying = null;

            gameObject.transform.localPosition = UnityEngine.Vector3.zero;
        }

        public T Get<T>() where T : InstanceAnimation
        {
            return AnimationDictionary[typeof(T)] as T;
        } 
        public void Append<T>(T animation) where T : InstanceAnimation
        {
            AnimationDictionary.Add(typeof(T), animation);
            AnimationList.Add(animation);

            animation.transform.parent = transform;
        }

        public override void Hide()
        {
            AnimationList.ForEach(c=>c.Hide());
        }

        protected override void PlayInternal()
        {
            AnimationList.ForEach(c => c.Play(Timer));
        }
        public override void ReleaseStartInternal(Action onCompletion = null)
        {
            AnimationList.ForEach(c => c.ReleaseStart());
            StartCoroutine(WaitForAllAnimationsToRelease(onCompletion)); 
        }
        private IEnumerator WaitForAllAnimationsToRelease(Action onCompletion)
        {
            while (AnimationList.Any(c => c.State != ObjectEntityState.IsKilled))
            {
                yield return null; 
            }
            onCompletion?.Invoke();
            AnimationList.ForEach(c => c.Kill());
            Pool.Release(this);
        }
        public override void Show()
        {
            AnimationList.ForEach(c => c.Show());
        }

        public void Update()
        {
            OnPlaying?.Invoke(this);
        }

        protected override void InitializeInternal(InstanceAnimationConfigurationBase configure)
        {
        }

    }
}