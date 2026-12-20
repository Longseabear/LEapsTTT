using JetBrains.Annotations;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using UnityEngine.Animations;
using UnityEngine.Playables;

namespace TTT.Animations
{
    // Same ID, Different Layer
    public class AnimationGroupedMixerPlayable
    {
        private PlayableGraph _PlayableGraph { get; set; }
        public AnimationClipState State { get; private set; }
        public AnimationMixerPlayable Playable { get; private set; }
        public float StartTime { get; private set; }
        public bool IsFinishing => State == AnimationClipState.Finishing;

        private List<AnimationLayeredMixerPlayable> Mixers = null;
        public Dictionary<string, int> LayeredMixersIndex = null;
        private Dictionary<string, float> _LayeredWeight;

        public static AnimationGroupedMixerPlayable CreatePlayable(PlayableGraph _PlayableGraph)
        {
            var layerMixerPlayable = new AnimationGroupedMixerPlayable();

            layerMixerPlayable.Playable = AnimationMixerPlayable.Create(_PlayableGraph, 0);
            layerMixerPlayable._PlayableGraph = _PlayableGraph;
            layerMixerPlayable.Mixers = new List<AnimationLayeredMixerPlayable>();
            layerMixerPlayable.LayeredMixersIndex = new Dictionary<string, int>();
            layerMixerPlayable._LayeredWeight = new Dictionary<string, float>();
            return layerMixerPlayable;
        }

        public AnimationLayeredMixerPlayable Append(AnimationClipWrapper clip)
        {
            int idx = GetLayeredMixerIndexOrCreate(clip.GetLayer());
            Mixers[idx].Append(clip);
            return Mixers[idx];
        }

        public int GetLayeredMixerIndexOrCreate(string layer)
        {
            if(LayeredMixersIndex.TryGetValue(layer, out var index))
            {
                return index;
            }
            Playable.SetInputCount(Mixers.Count + 1);
            var playable = AnimationLayeredMixerPlayable.CreatePlayable(_PlayableGraph, layer);
            Mixers.Add(playable);

            int newMixerIndex = Mixers.Count - 1;
            _LayeredWeight[layer] = 0;
            LayeredMixersIndex[layer] = newMixerIndex;
            _PlayableGraph.Connect(playable.Playable, 0, Playable, newMixerIndex);
            Playable.SetInputWeight(newMixerIndex, 0);
            return newMixerIndex;
        }

        public void SetLayeredWeights(Dictionary<string, float> layerWeightes)
        {
            _LayeredWeight = layerWeightes;
        }

        public void Reset()
        {
            State = AnimationClipState.Idle;
            if (Playable.IsValid())
            {
                for (int i = 0; i < Mixers.Count; i++)
                {
                    Mixers[i].Reset();
                    Playable.SetInputWeight(i, 0);
                }
                StartTime = Mixers.Min(c => c.StartTime);
            }
        }
        public void Update(float t)
        {
            foreach (var item in LayeredMixersIndex)
            {
                Playable.SetInputWeight(item.Value, _LayeredWeight.GetValueOrDefault(item.Key, 0));
            }

            if (State == AnimationClipState.Finishing || t < StartTime) return;

            if (State == AnimationClipState.Idle)
            {
                State = AnimationClipState.Playing;
            }

            Mixers.ForEach(c => c.Update(t));

            if (Mixers.All(c => c.IsFinishing)) State = AnimationClipState.Finishing;
        }

        public void Initialize(Dictionary<string, float> layerWeightes, bool needReset = true)
        {
            for (int i = 0; i < Mixers.Count; i++)
            {
                Mixers[i].Initialize(false);
            }
            _LayeredWeight = layerWeightes;
            if (needReset) Reset();
        }
    }

    public class AnimationLayeredMixerPlayable
    {
        private PlayableGraph _PlayableGraph { get; set; }

        public AnimationClipState State { get; private set; }
        public AnimationMixerPlayable Playable { get; private set; }
        public float StartTime { get; private set; }
        public bool IsFinishing => State == AnimationClipState.Finishing;

        public string Layer { get; private set; }

        public float DeltaStartTime { get; set; }

        public List<AnimationClipPlayableWrapper> Clips { get; private set; }

        public static AnimationLayeredMixerPlayable CreatePlayable(PlayableGraph _PlayableGraph, string layer)
        {
            var mixerPlayable = new AnimationLayeredMixerPlayable();
            mixerPlayable._PlayableGraph = _PlayableGraph;
            mixerPlayable.Playable = AnimationMixerPlayable.Create(_PlayableGraph, 0);
            mixerPlayable.Layer = layer;
            mixerPlayable.Clips = new List<AnimationClipPlayableWrapper>();
            return mixerPlayable;
        }

        public void Append(AnimationClipWrapper clip)
        {
            Playable.SetInputCount(Clips.Count + 1);
            var playable = AnimationClipPlayableWrapper.CreatePlayable(_PlayableGraph, clip);
            _PlayableGraph.Connect(playable.Playable, 0, Playable, Clips.Count);
            Clips.Add(playable);
        }

        public void Reset()
        {
            State = AnimationClipState.Idle;
            if (Playable.IsValid())
            {
                for(int i = 0; i < Clips.Count; i++)
                {
                    Clips[i].Reset();
                    Playable.SetInputWeight(i, 0);
                }
                StartTime = Clips.Min(c => c.StartTime);
            }

            DeltaStartTime = 0;
        }
        public void Update(float t)
        {
            t -= DeltaStartTime;
            if (State == AnimationClipState.Finishing || t < StartTime) return;

            if (State == AnimationClipState.Idle)
            {
                State = AnimationClipState.Playing;
            }

            Clips.ForEach(c => c.Update(t));

            for (int i = 0; i < Clips.Count; i++)
            {
                Playable.SetInputWeight(i, 0);
            }

            var PlayingClips = Clips.Select((value, index) => new { Value = value, Index = index })
                                    .Where(c => c.Value.State == AnimationClipState.Playing)
                                    .Select(c => c.Index).ToList();
            if(PlayingClips.Count > 0)
            {
                foreach(var clip_index in PlayingClips)
                {
                    Playable.SetInputWeight(clip_index, 1 / PlayingClips.Count);
                }
            }
            else
            {
                int index = Clips.Select((value, index) => new { Value = value, Index = index })
                    .Where(c => c.Value.State == AnimationClipState.Finishing)
                    .OrderByDescending(c => c.Value.StartTime + c.Value.Length).First().Index;
                Playable.SetInputWeight(index, 1);
            }

            if (Clips.All(c => c.IsFinishing)) State = AnimationClipState.Finishing;
        }

        public void Initialize(bool needReset = true)
        {
            for(int i = 0; i < Clips.Count; i++)
            {
                Clips[i].Initialize();
            }

            if(needReset) Reset();
        }
    }
}