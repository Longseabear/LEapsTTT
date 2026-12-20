using System;
using System.Diagnostics;
using TTT.Actions;
using TTT.Common;
using TTT.Core.Events;
using TTT.GameObjects;
using TTT.Simulation;
using TTT.Skills;

namespace TTT.Node
{
    [Serializable]
    public class SkillInstanceCreateAction : Segment
    {
        [Serializable]
        public class SkillInstanceCreateActionMeta : SegmentMeta
        {
            public int InputPort;
            public SkillInstanceCreateActionMeta() : base(){}
            public SkillInstanceCreateActionMeta(SkillInstanceCreateActionMeta rhs) : base(rhs)
            {
                InputPort = rhs.InputPort;
            }

            public override FlowNode Build()
            {
                return new SkillInstanceCreateAction(this);
            }

            public override FlowNodeMeta DeepCopy()
            {
                return new SkillInstanceCreateActionMeta(this);
            }
        }

        public int Port { get; private set; }
        public float _pivotPosition { get; private set; }
        public long _TargetStep { get; private set; }

        public StepEventTask _taskTokken { get; private set; }
        public SkillMeta SkillMeta { get; private set; }

        protected override void InitializeInternal()
        {
            base.InitializeInternal();
            _pivotPosition = Pivot * (float)Length;
            _TargetStep = (Director.TimeToMeasureTime((float)StartTime) + _pivotPosition).TimeToStep();
            SkillMeta = ParentMeasure.ConnectPort(Port).GetMetaDataComponent<SkillMeta>();
        }
        public SkillInstanceCreateAction(SkillInstanceCreateActionMeta meta) : base(meta)
        {
            Port = meta.InputPort;
        }

        public override FlowNode DeepCopy()
        {
            return new SkillInstanceCreateAction(MetaData as SkillInstanceCreateActionMeta);
        }

        protected override void OnNewGeneration()
        {
            if(_taskTokken != null) _taskTokken.Expired = true;
            _taskTokken = null;
        }
        protected override void OnEnterPlay()
        {
            
        }
        public override void OnEnterPlayPrevious()
        {
            if (SkillMeta.Parameter == null) return;
            _taskTokken = ParentMeasure.RegisterStepEventTask(_TargetStep, new SkillInstrantiationActionEvent(SkillMeta.Identifier, SkillMeta.Parameter));
        }

        public override void OnPlay()
        {
        }
    }
}
