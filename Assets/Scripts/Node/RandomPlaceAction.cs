using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using TTT.Common;
using TTT.Core;
using TTT.Rhythms;
using TTT.Simulation;
using TTT.System;
using UnityEditor;
using UnityEngine;

namespace TTT.Node
{
    [Serializable]
    public class RandomPlaceAction : PlaceAction
    {
        [Serializable]
        public class RandomPlaceActionMeta : PlaceActionMeta
        {
            public RandomPlaceActionMeta() : base() 
            {
            }
            public RandomPlaceActionMeta(RandomPlaceActionMeta rhs) : base(rhs)
            {
            }

            public override FlowNode Build()
            {
                return new RandomPlaceAction(this);
            }

            public override FlowNodeMeta DeepCopy()
            {
                return new RandomPlaceActionMeta(this);
            }
        }

        public RandomPlaceAction(PlaceActionMeta meta) : base(meta)
        {
        }

        public override FlowNode DeepCopy()
        {
            return new RandomPlaceAction(MetaData as RandomPlaceActionMeta);
        }
        private float _timingOffset { get; set; }
        private long _TargetStep { get; set; }
        
        private StepEventTask _taskTokken { get; set; }
        protected override void InitializeInternal()
        {
            base.InitializeInternal();

            _TargetStep = ((float)StartTime + _pivotPosition).TimeToStep();
        }
        protected override void OnEnterPlay()
        {
            float minDelta = Mathf.Min(1.0f - Pivot, Pivot);
            _timingOffset = 0.0f; //;UnityEngine.Random.Range(-(float)Length * minDelta, (float)Length * minDelta); deprecated

            _taskTokken = ParentMeasure.RegisterStepEventTask(_TargetStep, RandomPlace);
        }
        public override void OnPlay()
        {
        }
        public void RandomPlace()
        {
            float score = GetScore();

            Board board = UltimateGamePlay.Instance.UIBoard.Board;
            List<Cell> freeCells = board.GetAllCell().Where(cell => cell.IsEnabled && !cell.IsAssigned).ToList();
            if (freeCells.Count > 0)
            {
                var cell = freeCells[UnityEngine.Random.Range(0, freeCells.Count)];
                var UIcell = UltimateGamePlay.Instance.UIBoard.CellToUICell[cell];

                Vector3 spawnPosition = UIcell.transform.position;
                PlaceSymbol(spawnPosition);
            }
            ChangeState(NodeState.FINISH);
        }

        protected override void OnEndPlay()
        {
            if (_taskTokken != null) _taskTokken.Expired = true;
        }
    }
}
