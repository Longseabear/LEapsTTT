using System;
using TTT.Common;
using TTT.Core.Events;
using TTT.GameObjects;
using TTT.Measures;
using TTT.Simulation;
using TTT.System;
using TTT.System.SubSystems;
using UnityEngine;

namespace TTT.Node
{

    [Serializable, RequireTargetMeta(typeof(UICellMeta))]
    public class AutoSimplePlaceAction : PlaceAction
    {
        [Serializable]
        public class AutoSimplePlaceActionMeta : PlaceActionMeta
        {
            public int InputPort;
            public AutoSimplePlaceActionMeta() : base()
            {
            }
            public AutoSimplePlaceActionMeta(AutoSimplePlaceActionMeta rhs) : base(rhs)
            {
                InputPort = rhs.InputPort;
            }

            public override FlowNode Build()
            {
                return new AutoSimplePlaceAction(this);
            }

            public override FlowNodeMeta DeepCopy()
            {
                return new AutoSimplePlaceActionMeta(this);
            }
        }

        public AutoSimplePlaceAction(AutoSimplePlaceActionMeta meta) : base(meta)
        {
            Port = meta.InputPort;
        }

        public override FlowNode DeepCopy()
        {
            return new AutoSimplePlaceAction(MetaData as AutoSimplePlaceActionMeta);
        }
        private UICellMeta _target;
        private StepEventTask _task;
        private long _targetStep;
        private int Port { get; }

        protected override void InitializeInternal()
        {
            base.InitializeInternal();
            _targetStep = (Director.TimeToMeasureTime((float)StartTime) + _pivotPosition).TimeToStep();
            _target = ParentMeasure.ConnectPort(Port).GetMetaDataComponent<UICellMeta>();
        }

        protected override void OnEnterPlay()
        {
            _task = ParentMeasure.RegisterStepEventTask(_targetStep, PlaceFunction);
        }

        public override void OnPlay() { }

        private void PlaceFunction()
        {
            if (_target.TargetCell != null) PlaceSymbol(_target.TargetCell.transform.position, this.GetMTGID());
        }

        protected override void OnEndPlay()
        {
            if (_task != null) _task.Expired = true;
            _task = null;
        }
    }
}
