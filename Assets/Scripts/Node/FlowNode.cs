using Sirenix.OdinInspector;
using System;
using TTT.Common;
using TTT.Measures;
using TTT.Notes;
using TTT.Rhythms;
using UnityEngine;
using UnityEngine.Playables;

namespace TTT.Node
{
    [Serializable]
    public abstract class FlowNode : FlowNodeEntity, INormalizedValue
    {
        [Serializable]
        public abstract class FlowNodeMeta
        {
            [Range(0f, 1.0f)]
            public float Pivot = 0.5f;
            public string Tag = "";

            public FlowNodeMeta() { }
            public FlowNodeMeta(FlowNodeMeta node)
            {
                Pivot = node.Pivot;
                Tag = node.Tag;
            }
            public abstract FlowNodeMeta DeepCopy();
            public abstract FlowNode Build();
        }

        [Flags]
        public enum FlowNodeOption
        {
            NonPlay = 1
        }
        public static FlowNodeOption FLOW_NODE_OPTION { get; set; } = 0;

        public enum NodeState
        {
            IDLE, READY, PLAYING, FINISH
        }

        public FlowNodeMeta MetaData { get; private set; }

        public float Pivot { get; private set;  }

        public int Generation { get; private set; }

        public string Tag { get; private set; }

        public FlowNode(FlowNodeMeta meta)
        {
            MetaData = meta.DeepCopy();
            State = NodeState.IDLE;
            Tag = meta.Tag;
            Pivot = meta.Pivot;
        }
        
        // Runtime Data Group
        [ShowInInspector, Sirenix.OdinInspector.ReadOnly] public NodeState State { get; private set; }

        public FlowNodeClipInfo FlowNodeClipInfo { get; private set; }
        public Playable Playable => FlowNodeClipInfo.Playable;
        public MeasureDirector Director => FlowNodeClipInfo.Director;
        [ShowInInspector] public double StartTime => FlowNodeClipInfo.TimelineClip.start; // global start time (based on Timeline)
        [ShowInInspector] public double EndTime => FlowNodeClipInfo.TimelineClip.end; // global end time (based on Timeline)

        [ShowInInspector] public double CurrentTime => Playable.GetTime(); // 0 start time (based on Playable)
        [ShowInInspector] public double Length => EndTime - StartTime;

        [ShowInInspector] public Measure ParentMeasure => FlowNodeClipInfo.ParentMeasure;

        public bool IsTimeOver => CurrentTime >= Length;
        public bool IsFinish => State == NodeState.FINISH;
        public bool IsPlaying => State == NodeState.PLAYING && ((FLOW_NODE_OPTION & FlowNodeOption.NonPlay) == 0);

        public float NormalizedValue => Mathf.Clamp01((float)CurrentTime / (float)Length);

        public void ChangeState(NodeState state)
        {
            if (State == NodeState.PLAYING)
            {
                if(ParentMeasure != null) OnEndPlay();
            }

            State = state;
            switch (State)
            {
                case NodeState.IDLE:
                    if (ParentMeasure != null) OnEnterIdle();
                break;
                case NodeState.PLAYING:
                    if (ParentMeasure != null) OnEnterPlay();
                break;
                case NodeState.FINISH:
                    if (ParentMeasure != null) OnEnterFinish();
                break;
            }
        }

        protected virtual void OnNewGeneration() { } // Runtime data 초기화
        protected virtual void OnEnterIdle() { } 
        public virtual void OnIdle() { }
        public void OnEnterReady()
        {
            ChangeState(NodeState.READY);
            OnEnterPlayPrevious();
        }
        public virtual void OnEnterPlayPrevious() { }
        protected virtual void OnEnterPlay() { }
        public abstract void OnPlay();
        protected virtual void OnEndPlay() { }
        protected virtual void OnEnterFinish() { }
        public virtual void OnFinish() { }

        // Graph에서 Behaviour가 처음 생성될 때 (한번 실행)
        public void Setup(FlowNodeClipInfo _flowNodeClipInfo)
        {
            FlowNodeClipInfo = _flowNodeClipInfo;

            // Measure 등록 작업
            ParentMeasure?.RegisterFlowNode(this);
        }

        // 제거될 때 한번실행
        public void Destory()
        {
            if (State == NodeState.PLAYING) ChangeState(NodeState.FINISH);
            ParentMeasure?.UnregisterFlowNode(this);
        }

        // 매 초기화 마다
        public void Initialize()
        {
            InitializeInternal();
        }

        protected virtual void InitializeInternal() { }

        public void ResetIfNeed()
        {
            ChangeState(NodeState.IDLE);

            // if(ParentMeasure != null) Debug.Log($"Call ResetIfNeed: {ParentMeasure.MeasureName} ME: {Generation} Parent: {ParentMeasure?.Runtime.Generation}");
            if (Generation != (ParentMeasure?.Runtime.Generation ?? Generation))
            {
                Generation = ParentMeasure.Runtime.Generation;
                OnNewGeneration();
            }
        }

        public sealed override void Register(FlowNode parent)
        {
            base.Register(parent);
        }

        public abstract FlowNode DeepCopy();

        public int GetTaggedHash()
        {
            return ParentMeasure.GetHashCode() * 397 ^ Tag.GetHashCode();
        }
    }
}
