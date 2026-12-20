using System;
using System.Collections.Generic;
using System.Linq;
using TTT.Rhythms;

namespace TTT.Animations
{
    public class SimpleAnimDirector
    {
        public List<AnimClip> clips;

        private AnimClip selectedClip;
        private (float, float) Segment;

        public bool IsFinished { get; private set; }

        public SimpleAnimDirector()
        {
            clips = new List<AnimClip>();
            selectedClip = null;
            IsFinished = true;
        }

        public SimpleAnimDirector Section(float s) => Section(s, s);
        public SimpleAnimDirector Section(float s, float e)
        {
            selectedClip = clips.Find(c => c.StartTime == s && c.EndTime == e);
            if (selectedClip == null)
            {
                selectedClip = new AnimClip(s, e);
                clips.Add(selectedClip);
            }
            return this;
        }

        public SimpleAnimDirector OnPlayEnter(Action action)
        {
            selectedClip.OnPlayEnter += action;
            return this;
        }
        public SimpleAnimDirector OnPlay(Action<float> action)
        {
            selectedClip.OnPlaying += action;
            return this;
        }
        public SimpleAnimDirector OnFinish(Action action)
        {
            selectedClip.OnFinishEnter += action;
            return this;
        }

        public SimpleAnimDirector Initialize(ITimerable timer)
        {
            clips.ForEach(c => c.Initialize(timer));
            return this;
        }
        public SimpleAnimDirector Release()
        {
            clips.ForEach(c => c.Release());
            IsFinished = true;
            return this;
        }

        private event Action OnCompletionEvents;
        private event Action OnKilledEvents;
        public SimpleAnimDirector OnCompletion(Action onCompletion)
        {
            OnCompletionEvents += onCompletion;
            return this;
        }
        public SimpleAnimDirector OnKill(Action onKilled)
        {
            OnKilledEvents += onKilled;
            return this;
        }

        public SimpleAnimDirector Play()
        {
            IsFinished = false;
            clips.ForEach(c => c.Play());
            return this;
        }
        public bool Update()
        {
            // Debug.Log($"Director {IsFinished}");
            if (IsFinished) return false;

            clips.ForEach (c => c.Update());
            IsFinished = clips.All(anim => anim.State == AnimClip.AnimClipState.Finish);

            if (IsFinished)
            {
                OnCompletionEvents?.Invoke();
                OnCompletionEvents = null; // 지워도 되나?
            }

            return IsFinished;
        }
    }
}