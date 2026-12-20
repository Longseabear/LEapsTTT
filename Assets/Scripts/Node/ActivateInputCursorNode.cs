using System;
using TTT.Actions;
using TTT.Animations;
using TTT.Core.Events;
using TTT.GameObjects;
using TTT.Map;
using TTT.System;
using TTT.System.SubSystems;
using UnityEngine;

namespace TTT.Node
{
    public class ActivateInputCursorNode : Segment
    {
        public enum ActiveModeType
        {
            OnMouse, OnPoisiton
        }

        [Serializable]
        public class ActivateInputCursorNodeMeta : SegmentMeta
        {
            public ActiveModeType Type = ActiveModeType.OnMouse;
            public CircleIndicatorAnim.AnimationVariant VariantMode = CircleIndicatorAnim.AnimationVariant.PlayerRingAnim;
            public int InputPort;

            public ActivateInputCursorNodeMeta() : base() { }
            public ActivateInputCursorNodeMeta(ActivateInputCursorNodeMeta rhs) : base(rhs)
            {
                Type = rhs.Type;
                VariantMode = rhs.VariantMode;
                InputPort = rhs.InputPort;
            }
            public override FlowNode Build()
            {
                return new ActivateInputCursorNode(this);
            }

            public override FlowNodeMeta DeepCopy()
            {
                return new ActivateInputCursorNodeMeta(this);
            }
        }

        public ActivateInputCursorNodeMeta Config => (MetaData as ActivateInputCursorNodeMeta);
        public CompositeAnimation _RingCursorAnim = null;        
        public UICellMeta TargetCellMeta { get; private set; }

        public int Port => Config?.InputPort ?? 0;
        
        protected override void InitializeInternal()
        {
            TargetCellMeta = ParentMeasure.ConnectPort(Port).GetMetaDataComponent<UICellMeta>();
        }

        protected override void OnEnterPlay()
        {
            _RingCursorAnim = InstanceAnimationFactory.GetRingWithCursor(Config.VariantMode, (float)CurrentTime);
            _RingCursorAnim.Play(Director.GenerateSubMeasureTimer((float)StartTime));
 
            if (Config.Type == ActiveModeType.OnMouse)
            {
                var system = UltimateSubsystemManager.Instance.AllocateSubsystem<InputPlaneSubSystem>(ParentMeasure.IdentifierID);
                system.OnMousePosition += MousePositionEventRecive;
            }
            else if (Config.Type == ActiveModeType.OnPoisiton && TargetCellMeta.TargetCell != null)
            {
                //Debug.Log($"{Tag}/{Port}: " + TargetCell);
                _RingCursorAnim.transform.position = TargetCellMeta.TargetCell.transform.position + Vector3.up * 0.5f;
            }

            UltimateAnimationManager.Instance.RegisterAnimationReference(GetTaggedHash(), _RingCursorAnim);
        }
        protected override void OnEndPlay()
        {
            if(Config.Type == ActiveModeType.OnMouse)
            {
                UltimateSubsystemManager.Instance.ReleaseSubsystem<InputPlaneSubSystem>(ParentMeasure.IdentifierID);
            }
            _RingCursorAnim.ReleaseStart();
            _RingCursorAnim = null;
            UltimateAnimationManager.Instance.UnregisterAnimationReference(GetTaggedHash());
        }
        void MousePositionEventRecive(bool hit, Vector3 position)
        {
            if (_RingCursorAnim == null) return;
            
            if (hit)
            {
                _RingCursorAnim.Show();
                _RingCursorAnim.transform.position = position;
            }
            else
            {
                _RingCursorAnim.Hide();
            }
        }

        public override void OnPlay()
        {
        }

        public ActivateInputCursorNode(ActivateInputCursorNodeMeta meta) : base(meta)
        {
        }

        public override FlowNode DeepCopy()
        {
            return new ActivateInputCursorNode(MetaData as ActivateInputCursorNodeMeta);
        }
    }
}