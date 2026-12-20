using System;
using TTT.Common;
using TTT.Core.Events;
using TTT.System;
using TTT.System.SubSystems;

using Debug = UnityEngine.Debug;

namespace TTT.Node
{
    [Serializable]
    public class SimplePlaceAction : PlaceAction, ISubscriber<MouseEvents.OnMouseDown>
    {
        [Serializable]
        public class SimplePlaceActionMeta : PlaceActionMeta
        {
            public SimplePlaceActionMeta() : base()
            {
            }
            public SimplePlaceActionMeta(PlaceActionMeta rhs) : base(rhs)
            {
            }

            public override FlowNode Build()
            {
                return new SimplePlaceAction(this);
            }

            public override FlowNodeMeta DeepCopy()
            {
                return new SimplePlaceActionMeta(this);
            }
        }

        public SimplePlaceAction(PlaceActionMeta meta) : base(meta)
        {
        }

        protected override void OnEnterPlay()
        {
            var inputPlane = UltimateSubsystemManager.Instance.AllocateSubsystem<InputPlaneSubSystem>(ParentMeasure.IdentifierID);
            inputPlane.OnMouseEvent += Recieve;
        }
        protected override void OnEndPlay()
        {
            var inputPlane = UltimateSubsystemManager.Instance.AllocateSubsystem<InputPlaneSubSystem>(ParentMeasure.IdentifierID);
            inputPlane.OnMouseEvent -= Recieve;
            UltimateSubsystemManager.Instance.ReleaseSubsystem<InputPlaneSubSystem>(ParentMeasure.IdentifierID);
        }
        public override void OnPlay()
        {
        }

        public void Recieve(MouseEvents.OnMouseDown data)
        {
            float SelectedTime = (float)CurrentTime;
            float score = GetScore();
            Debug.Log($"Global Selec Time {data.MouseEvent.Time}, Local Select Time: {SelectedTime}, Clip duration: {Length}, Timing Score: {score}");

            PlaceSymbol(data.MouseEvent.MousePositionWorld, IdentifierHelper.GetMTGID(this));
            var relatedAnimation = UltimateAnimationManager.Instance.GetAnimation(GetTaggedHash());
            if (relatedAnimation != null) relatedAnimation.ReleaseStart();

            ChangeState(NodeState.FINISH);
        }

        public override FlowNode DeepCopy()
        {
            return new SimplePlaceAction(MetaData as SimplePlaceActionMeta);
        }
    }
}
