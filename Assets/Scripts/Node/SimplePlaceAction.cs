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

        private InputPlaneSubSystem _input;

        protected override void OnEnterPlay()
        {
            _input = UltimateSubsystemManager.Instance.GetSubSystem<InputPlaneSubSystem>();
            _input.OnMouseEvent += Recieve;
        }

        protected override void OnEndPlay()
        {
            if (_input != null) _input.OnMouseEvent -= Recieve;
            _input = null;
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
