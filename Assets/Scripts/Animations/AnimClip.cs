using System;
using System.Diagnostics;
using TTT.Rhythms;

namespace TTT.Animations
{
    public class AnimClip
    {
        public enum AnimClipState
        {
            Idle, Playing, Finish 
        }
        public ITimerable Timer { get; private set; }
        public float StartTime { get; private set; }
        public float EndTime { get; private set; }
        public float Length => EndTime - StartTime;

        public event Action OnPlayEnter;
        public event Action<float> OnPlaying;
        public event Action OnFinishEnter;

        public AnimClipState State { get; private set; }

        public bool TimerNormalizedMode = true;

        public AnimClip(float startTime, float endTime)
        {
            StartTime = startTime;
            EndTime = endTime;
            State = AnimClipState.Finish;
        }
        public void Initialize(ITimerable timer)
        {
            Timer = timer.MakeSubTimer(StartTime);
        }

        public void Play()
        {
            State = AnimClipState.Idle;
        }
        public void Release()
        {
            State = AnimClipState.Finish;
        }
        public bool Update()
        {
            if (State == AnimClipState.Finish) return false;

            if (State == AnimClipState.Idle && Timer.ElapsedTime > 0)
            {
                OnPlayEnter?.Invoke();
                State = AnimClipState.Playing;
            }
            if (State == AnimClipState.Playing && Timer.ElapsedTime > Length)
            {
                OnPlaying?.Invoke(TimerNormalizedMode ? 1.0f : Length);
                State = AnimClipState.Finish;
                OnFinishEnter?.Invoke();
            }
            if (State == AnimClipState.Playing) OnPlaying?.Invoke(TimerNormalizedMode ? Timer.ElapsedTime / Length : Timer.ElapsedTime);
            return true;
        }
    }
}