using Sirenix.OdinInspector;
using UnityEngine.Animations;
using UnityEngine.Playables;

namespace TTT.Animations
{
    public class AnimationClipPlayableWrapper
    {
        public AnimationClipState State { get; private set; }
        public AnimationClipPlayable Playable { get; private set; }

        public AnimationClipWrapper Info;
        public bool IsFinishing => State == AnimationClipState.Finishing;
        public float Length => Info?.Clip.length ?? 0;
        public float StartTime => Info?.StartTime ?? 0;
        public float Speed => Info?.Speed ?? 0;

        public static AnimationClipPlayableWrapper CreatePlayable(PlayableGraph _PlayableGraph, AnimationClipWrapper item)
        {
            var clipPlayable = new AnimationClipPlayableWrapper();
            clipPlayable.Playable = AnimationClipPlayable.Create(_PlayableGraph, item.Clip);
            clipPlayable.Info = item;
            clipPlayable.Initialize();
            return clipPlayable;
        }

        public void Reset()
        {
            State = AnimationClipState.Idle;

            if (Playable.IsValid())
            {
                Playable.SetTime(0);
                Playable.SetSpeed(0);
            }
        }
        public void Update(float t)
        {
            if (State == AnimationClipState.Finishing || t < StartTime) return;

            if (State == AnimationClipState.Idle)
            {
                State = AnimationClipState.Playing;
                Playable.SetSpeed(Speed);
            }

            if((t - StartTime) * Speed <= Length)
            {
                Playable.SetTime((t - StartTime) * Speed);
            }
            else
            {
                Playable.SetTime(StartTime + Length);
                Playable.SetSpeed(0);
                State = AnimationClipState.Finishing;
            }
        }

        public void Initialize()
        {
            Reset();
        }
    }
}