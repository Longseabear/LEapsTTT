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
        private float _timingOffset { get; set; }
        public UICellMeta UICellMeta { get; private set; }
        public int Port { get; private set; }

        public bool Placed { get; private set; }

        private Transform DebugObject;
        private StepEventTask _taskTokken;

        private long _TargetStep { get; set; }

        protected override void OnNewGeneration()
        {
            Placed = false;
        }

        protected override void InitializeInternal()
        {
            base.InitializeInternal();
            _TargetStep = (Director.TimeToMeasureTime((float)StartTime) + _pivotPosition).TimeToStep();
            UICellMeta = ParentMeasure.ConnectPort(Port).GetMetaDataComponent<UICellMeta>();
        }

        protected override void OnEnterPlay()
        {
            float minDelta = Mathf.Min(1.0f - Pivot, Pivot);
            _timingOffset = 0.0f; //;UnityEngine.Random.Range(-(float)Length * minDelta, (float)Length * minDelta); deprecated

            bool isFirst = false;
            var inputPlane = UltimateSubsystemManager.Instance.AllocateSubsystem<InputPlaneSubSystem>(this.GetMTGID());
            if (isFirst)
            {
                float targetHeight = (inputPlane.transform.position.y + base.Player.PlaceAttribute.Height) / 2;
                inputPlane.transform.position = new Vector3(0, targetHeight, 0);
            }

            //DebugObject = GameObject.Instantiate(UltimateDebugManager.Instance.DebugSphere);

            inputPlane.OnMouseEvent += Recieve;
            inputPlane.OnMousePosition += MousePositionEventRecive;

            // Register
            _taskTokken = ParentMeasure.RegisterStepEventTask(_TargetStep, PlaceFunction);
        }

        private void MousePositionEventRecive(bool hit, Vector3 position)
        {
            //if(hit) DebugObject.transform.position = position;
        }

        private void Recieve(MouseEvents.OnMouseDown down)
        {
        }

        public override void OnPlay()
        {
        }

        public void PlaceFunction()
        {
            // Attacker
            if (!Placed && UICellMeta is not null)
            {
                Vector3 spawnPosition = UICellMeta.TargetCell.transform.position;
                Debug.Log($"Place! {ParentMeasure.MeasureName}: {Time.time}");

                PlaceSymbol(spawnPosition, this.GetMTGID());
                Placed = true;
                //var symbol = ObjectEntity.GetObject<Symbol>(IdentifierHelper.GetIdentifier(ParentMeasure, Tag, Generation));
            }
        }

        protected override void OnEndPlay()
        {
            var inputPlane = UltimateSubsystemManager.Instance.AllocateSubsystem<InputPlaneSubSystem>();
            inputPlane.OnMouseEvent -= Recieve;
            inputPlane.OnMousePosition -= MousePositionEventRecive;
            UltimateSubsystemManager.Instance.ReleaseSubsystem<InputPlaneSubSystem>(ParentMeasure.IdentifierID);

            _taskTokken.Expired = true;
        }
    }
}
