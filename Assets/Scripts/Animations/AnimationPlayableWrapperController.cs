using Sirenix.OdinInspector;
using Sirenix.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using TTT.Common;
using TTT.Rhythms;
using TTT.System;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Playables;

namespace TTT.Animations
{
    public enum AnimationPlayableEndType
    {
        Release, Kill, Loop, Hold
    }
    public enum TransitionMode
    {
        ZeroTimeStart, CurrentTimeStart
    }

    public class AnimationGroup
    {
        public AnimationGroupedMixerPlayable Playable;
        public string Group;
        public AnimationGroup(string group, AnimationGroupedMixerPlayable playable)
        {
            Group = group;
            Playable = playable;
        }
    }
    public abstract class LayerChangeMethod
    {
        protected Dictionary<string, float> _Weights;
        protected LayerChangeMethod(float transitionTime, string targetLayer)
        {
            TransitionTime = transitionTime;
            TargetLayer = targetLayer;
        }

        public bool IsFinish { get; protected set; }
        public float TransitionTime { get; private set; }
        public float TransitionStartTime { get; private set; }
        public string TargetLayer { get; private set; }

        public void Initialize(Dictionary<string, float> weights, float transitionStartTime)
        {
            _Weights = weights;
            TransitionStartTime = transitionStartTime;
            IsFinish = false;

            InitializeInternal();
        }

        public abstract void InitializeInternal();
        public abstract void LayerWeightUpdate(float t);
    }
    public class LayerBlendingChange : LayerChangeMethod
    {
        public string CurrentLayer { get; private set; }
        public float StartWeight { get; private set; }
        public float TargetWeiht { get; private set; }

        public LayerBlendingChange(string sourceLayer, string targetLayer, float transitionTime = 0.5f, float targetWeight = 1.0f) : base(transitionTime, targetLayer)
        {
            CurrentLayer = sourceLayer;
            TargetWeiht = targetWeight;
        }

        public override void LayerWeightUpdate(float t)
        {
            float ratio;
            ratio = TransitionTime == 0 ? 1.0f : Mathf.Clamp01((t - TransitionStartTime) / TransitionTime);

            _Weights[CurrentLayer] = (1 - ratio) * StartWeight;
            _Weights[TargetLayer] = (ratio) * TargetWeiht;
            if (ratio >= 1)
            {
                IsFinish = true;
            }
        }

        public override void InitializeInternal()
        {
            StartWeight = _Weights[CurrentLayer];
        }
    }

    public enum AnimationPlayableUpdateMode
    {
        Auto, Manuel
    }

    /*
     * MainLogic: 1) 같은 Property끼리 묶는다. 같은 property의 weight는 직접 계산해서 처리해준다. 
     *               Animation clip 마다 property의 set을 가지게 된다.
     *            2) 지정된 Animation Tag를 통해 접근하여 관련된 모든 Playable clip node를 끄고 킬 수 있다.
     *            3) 구조: Animation Clip => Animation Clip Wrapper(mixer) => Mixer (CommonType) -> weight 지정해 줌 => FinalMixer(모든 Mixer들의 합. weight 1)
     *            4) 
     *            5) 만약 겹치는게 없으면? e.g., A B / B C => 만든 사람 잘못. weighted sum 해버림 (Addictive)
     *            6) 전환을 다룰 수 있어야 됨. AnimationClip별로 Layer 할당 가능. Layer 전환시 
     */
    [RequireComponent(typeof(Animator))]
    public class AnimationPlayableWrapperController : MonoBehaviour, IRenderableObject
    {
        private PlayableGraph _PlayableGraph;

        public AnimationPlayableEndType EndType;
        public Renderer[] Renderers { get; private set; }

        [ShowInInspector]
        public List<AnimationGroup> Animations { get; private set; }
        public AnimationPlayableOutput _Output { get; private set; }
        public AnimationMixerPlayable _FinalMixerOutput { get; private set; }
        public bool IsPlayStart { get; private set; } = false;

        public ITimerable Timer;

        public AnimationPlayableUpdateMode UpdateMode = AnimationPlayableUpdateMode.Auto;
        public ObjectEntityState State { get; private set; }


        public event Action OnAnimationInternalReleased; // 내부적으로 released
        public event Action OnAnimationInternalKilled; // 내부적으로 killed

        //==================== Runtime Component =========================//
        public string DefaultLayer { get; private set; } = Constant.ANIMATION_LAYER_DEFAULT_NAME;

        public float StartTime { get; set; } = 0;
        public float ElapsedTime => Timer.ElapsedTime - StartTime;
        public float TimeScale => Timer.TimeScale;

        public HashSet<string> Layers;
        public Dictionary<string, float> LayerWeights; //<LayerName, Weight>
        public Dictionary<string, int> GroupToMixerMap; // <Group, AnimationIndex>
        public Dictionary<string, List<AnimationLayeredMixerPlayable>> AllLayeredPlayables; //<LayerName, >

        public List<LayerChangeMethod> ChangeMethods;

        public AnimationPlayableWrapperController Append(params AnimationClipWrapper[] Clips)
        {
            foreach (var clip in Clips)
            {
                var animationGroup = GetAnimationGroup(clip.GetGroup());
                Layers.Add(clip.GetLayer());
                if (!AllLayeredPlayables.ContainsKey(clip.GetLayer()))
                {
                    AllLayeredPlayables[clip.GetLayer()] = new List<AnimationLayeredMixerPlayable>();
                }
                AllLayeredPlayables[clip.GetLayer()].Add(animationGroup.Playable.Append(clip));
            }
            return this;
        }

        public AnimationGroup GetAnimationGroup(string group)
        {
            int idx = GetGroupedMixerIndex(group);
            return Animations[idx];
        }
        public int GetGroupedMixerIndex(string group)
        {
            if (GroupToMixerMap.TryGetValue(group, out int index))
            {
                return index;
            }
            var GroupMixer = AnimationGroupedMixerPlayable.CreatePlayable(_PlayableGraph);
            Animations.Add(new AnimationGroup(group, GroupMixer));
            int newIndex = Animations.Count - 1;

            _FinalMixerOutput.SetInputCount(newIndex + 1);
            _PlayableGraph.Connect(GroupMixer.Playable, 0, _FinalMixerOutput, newIndex);
            _FinalMixerOutput.SetInputWeight(newIndex, 1);

            GroupToMixerMap[group] = newIndex;
            return newIndex;
        }

        public void SetDefaultLayer(string defaultName)
        {
            DefaultLayer = defaultName;
        }
        public AnimationPlayableWrapperController Setup()
        {
            if (_PlayableGraph.IsValid())
            {
                _PlayableGraph.Destroy();
            }
            Animations = new List<AnimationGroup>();

            LayerWeights = new Dictionary<string, float>();
            GroupToMixerMap = new Dictionary<string, int>();
            Layers = new HashSet<string>();
            AllLayeredPlayables = new Dictionary<string, List<AnimationLayeredMixerPlayable>>();
            ChangeMethods = new List<LayerChangeMethod>();

            _PlayableGraph = PlayableGraph.Create(transform.name);
            _PlayableGraph.SetTimeUpdateMode(DirectorUpdateMode.Manual);

            _Output = AnimationPlayableOutput.Create(_PlayableGraph, $"{transform.name}Output", GetComponent<Animator>());
            _FinalMixerOutput = AnimationMixerPlayable.Create(_PlayableGraph, 0);
            _Output.SetSourcePlayable(_FinalMixerOutput);

            return this;
        }

        public void Awake()
        {
            GetComponent<Animator>().runtimeAnimatorController = null;
            Renderers = GetComponentsInChildren<Renderer>();
        }
        public void Show()
        {
            Renderers.ForEach(c => c.enabled = true);
        }
        public void Hide()
        {
            Renderers.ForEach(c => c.enabled = false);
        }

        void OnDestroy()
        {
            if (_PlayableGraph.IsValid())
            {
                _PlayableGraph.Destroy(); // 그래프 정리
            }
        }

        public void Initialize()
        {
            foreach (var animation in Animations)
            {
                animation.Playable.Initialize(LayerWeights);
            }
            Animations.ForEach(c => c.Playable.Initialize(LayerWeights));
        }

        public void LayerResetAll()
        {
            foreach (var anim in Animations)
            {
                anim.Playable.Reset();
            }

            foreach (var layer in Layers)
            {
                LayerWeights[layer] = 0.0f;
            }

            ChangeMethods.Clear();
            LayerWeights[DefaultLayer] = 1.0f;
        }

        public void SetLayerWeight(string layer, float weight)
        {
            LayerWeights[layer] = weight;
        }

        public void Play(ITimerable timer)
        {
            _PlayableGraph.Stop();
            Timer = timer;
            StartTime = 0;
            State = ObjectEntityState.IsPlaying;

            for (int i = 0; i < Animations.Count; i++)
            {
                _FinalMixerOutput.SetInputWeight(i, 1);
            }

            _PlayableGraph.Play();
#if DEVELOPMENT_BUILD || UNITY_EDITOR
            GraphVisualizerClient.Show(_PlayableGraph);
#endif        
            LayerResetAll();

            IsPlayStart = false;
            if (ElapsedTime < 0) Hide();
            else if (!IsPlayStart)
            {
                IsPlayStart = true;
                Show();
            }
            _Render();
        }

        public void LayerWeightChange(LayerChangeMethod method, TransitionMode mode = TransitionMode.ZeroTimeStart)
        {
            method.Initialize(LayerWeights, ElapsedTime);
            switch (mode)
            {
                case TransitionMode.ZeroTimeStart:
                    foreach (var layerPlayable in AllLayeredPlayables[method.TargetLayer])
                    {
                        layerPlayable.Reset();
                        layerPlayable.DeltaStartTime = ElapsedTime;
                    }
                    break;
                case TransitionMode.CurrentTimeStart:
                    foreach (var layerPlayable in AllLayeredPlayables[method.TargetLayer])
                    {
                        layerPlayable.Reset();
                        layerPlayable.DeltaStartTime = 0;
                    }
                    break;
            }
            ChangeMethods.Add(method);

        }
        public void LayerWeightUpdate()
        {
            for (int i = ChangeMethods.Count - 1; i >= 0; i--)
            {
                ChangeMethods[i].LayerWeightUpdate(ElapsedTime);
                if (ChangeMethods[i].IsFinish) ChangeMethods.RemoveAt(i);
            }
        }

        public void RevertToDefault()
        {
            for (int i = 0; i < Animations.Count; i++) _FinalMixerOutput.SetInputWeight(i, 0);

            Animations.ForEach(c => c.Playable.Reset());
            Animations.ForEach(c => c.Playable.Update(0));

            _PlayableGraph.Evaluate();

            for (int i = 0; i < Animations.Count; i++) _FinalMixerOutput.SetInputWeight(i, 1);
        }

        private void _Render()
        {
            LayerWeightUpdate();
            Animations.ForEach(c => c.Playable.Update(ElapsedTime));
            _PlayableGraph.Evaluate();

            if (Animations.All(c => c.Playable.IsFinishing))
            {
                switch (EndType)
                {
                    case AnimationPlayableEndType.Loop:
                        LayerResetAll();
                        StartTime += ElapsedTime;
                        break;
                    case AnimationPlayableEndType.Hold:
                        break;
                    case AnimationPlayableEndType.Release:
                        ReleaseStart();
                        OnAnimationInternalReleased?.Invoke();
                        break;
                    case AnimationPlayableEndType.Kill:
                        Kill();
                        OnAnimationInternalKilled?.Invoke();
                        break;
                }
            }
        }
        public void Evaluate()
        {
            if (ElapsedTime < 0) Hide();
            else if (!IsPlayStart)
            {
                IsPlayStart = true;
                Show();
            }

            _Render();
        }
        public void Update()
        {
            if (!_PlayableGraph.IsValid() || State == ObjectEntityState.IsKilled ||
                UpdateMode != AnimationPlayableUpdateMode.Auto) return;

            Evaluate();
        }

        public void ReleaseStart(Action onCompletion = null)
        {
            State = ObjectEntityState.IsReleasing;
        }

        public void Kill()
        {
            State = ObjectEntityState.IsKilled;
            Hide();
        }
    }
}