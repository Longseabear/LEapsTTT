using Sirenix.OdinInspector;
using System;
using TTT.Notes.FlowNode;
using TTT.Rhythms;
using TTT.Simulation;
using TTT.System;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace TTT.Measures
{
    [RequireComponent(typeof(PlayableDirector))]
    public class MeasureDirector : PrefabPoolable, ISimulationable
    {
        public PlayableDirector PlayableDirector { get; private set; }

        [ShowInInspector]
        public Measure ParentMeasure { get; private set; }

        public event Action OnFinish;

        public float TimeOffset { get; private set; } = 0;

        public bool IsPlaying { get; private set; }

        public float GetCurrentTime => ParentMeasure.Timer.ElapsedTime + TimeOffset;

        public float TimeToMeasureTime(float t)
        {
            return t - TimeOffset;
        }
        public MeasureTimer GenerateSubMeasureTimer(float t)
        {
            return ParentMeasure.Timer.MakeSubMeasureTimer(t - TimeOffset);
        }

        public override void Kill()
        {
            UltimatePrefabManager.Instance.Release(this);
        }

        private void Awake()
        {
            PlayableDirector = GetComponent<PlayableDirector>();
            IsPlaying = false;
        }

        public void Setup(Measure measure, TimelineAsset Timeline, Action<FlowNodeTrack> FlowNodeInitFunction = null)
        {
            ParentMeasure = measure;
            TimeOffset = measure.MeasureStartPoint;

            if (PlayableDirector.playableAsset != null)
            {
                PlayableDirector.Stop();
            }
            OnFinish = null;

            PlayableDirector.playableAsset = Timeline;

            PlayableDirector.RebuildGraph();    
            PlayableDirector.playableGraph.SetTimeUpdateMode(DirectorUpdateMode.Manual);

            // Set Audiosource
            foreach (PlayableBinding output in PlayableDirector.playableAsset.outputs)
            {
                if (output.streamName == "Audio Track")
                {
                    PlayableDirector.SetGenericBinding(output.sourceObject, Camera.main.GetComponent<AudioSource>());
                }
                else if (output.streamName.StartsWith("#"))
                {
                    var gameObject = transform.Find(output.streamName).gameObject;

                    if (gameObject)
                    {
                        PlayableDirector.SetGenericBinding(output.sourceObject, gameObject);
                    }
                }
                
                if (output.sourceObject is FlowNodeTrack flowNodeTrack)
                {
                    FlowNodeInitFunction?.Invoke(flowNodeTrack);
                }
            }
        }

        public void Play()
        {
            // In Playtime, Called OnPlayableCreate() and set node director.
            PlayableDirector.time = GetCurrentTime;
            PlayableDirector.Play();
            PlayableDirector.Evaluate();
            IsPlaying = true;
        }

        public void Simulate()
        {
            if (!IsPlaying && PlayableDirector.state == PlayState.Paused) return;
            
            if (PlayableDirector.extrapolationMode == DirectorWrapMode.Loop)
            {
                PlayableDirector.time = (GetCurrentTime % PlayableDirector.duration);
                //PlayableDirector.playableGraph.Evaluate(0.02f);
            }
            else
            {
                //PlayableDirector.playableGraph.Evaluate(0.02f);
                PlayableDirector.time = (GetCurrentTime);
            }

            if (PlayableDirector.state == PlayState.Playing && PlayableDirector.time <= PlayableDirector.playableAsset.duration)
            {
                PlayableDirector.Evaluate();
            }
            else
            {
                PlayableDirector.Pause();
                IsPlaying = false;
                OnFinish?.Invoke();
            }
        }

        public void Stop()
        {
            // PlayableDirector.Stop(); Don't use stop. 
        }
        public override void OnReleased()
        {
            if (PlayableDirector == null || PlayableDirector.gameObject == null) return;
            IsPlaying = false;
            OnFinish = null;
            PlayableDirector.Stop();
            ParentMeasure = null;
        }
    }
}
