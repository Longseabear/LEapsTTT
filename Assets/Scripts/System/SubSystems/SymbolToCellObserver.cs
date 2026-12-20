using Sirenix.OdinInspector;
using System;
using System.Collections.Generic;
using TTT.Assets.Scripts.Common;
using TTT.Core;
using TTT.Core.Events;
using TTT.GameObjects;
using TTT.Map;
using TTT.System.LightweightSystems;
using TTT.UIEvents;
using UnityEngine;

namespace TTT.System.SubSystems
{
    // Cell의 상태를 업데이트만 하므로 미리 실행되어야 함,
    [DefaultExecutionOrder(UpdateOrderConstant.SCRIPT_PRE_CALCULATE_STATE_ORDER)]
    public class SymbolToCellObserver : SubSystem, ISubscriber<PrefabManagerEvents.PrefabReleasedEvent>, ISubscriber<PrefabManagerEvents.PrefabInitializedEvent>
    {
        public enum SymbolState
        {
            In, In_stay, Out
        }

        public class SymbolInformation
        {
            public SymbolInformation(UICell targetUICell, float heightDistance, int priority)
            {
                TargetUICell = targetUICell;
                HeightDistance = heightDistance;
                Priority = priority;
            }

            public float HeightDistance;
            public int Priority;
            public UICell TargetUICell;
        }

        [Serializable]
        public class SymbolStateController
        {
            public Symbol Symbol { get; private set; }
            public SymbolState State { get; private set; }

            [ShowInInspector]
            public float LastChangedTime { get; private set; }
            [ShowInInspector]
            public float HeightDistance { get; private set; }
            public int Priority { get; private set; }
            public UICell AssignedUICell { get; private set; } = null;

            public SymbolInformation CalculateState(UIBoard _uiBoard)
            {
                // 먼저 도착한 노드가 우선순위 높음 (InTime)
                int priority = 0;

                var centerUICell = _uiBoard.GetNearnestUICell(Symbol.transform.position);
                if (centerUICell is null) return null;

                float heightDistance = Symbol.transform.position.y - _uiBoard.boardTopHeight;

                return new SymbolInformation(centerUICell, heightDistance, priority);
            }
            
            public void UpdateCellAssignInformation(UIBoard _uiBoard, float HeightThreshold)
            {
                var CollisionInfo = Symbol.LightweightSystem.Query<SymbolCollsiionData>();

                var curStat = CalculateState(_uiBoard);

                if (curStat == null || CollisionInfo == null || !CollisionInfo.IsPlaying)
                {
                    Reset();
                    return;
                }

                HeightDistance = curStat.HeightDistance;

                if(State == SymbolState.In && ((curStat.TargetUICell == AssignedUICell && !CollisionInfo.IsStay) || (CollisionInfo.IsCollisionStayToCell && CollisionInfo.IsStay)))
                {
                    ToIn(LastChangedTime);
                }
                else
                {
                    if (CollisionInfo.IsCollisionEnterToCell)
                    {
                        Debug.Log($"{Symbol} {AssignedUICell} In: {HeightDistance}");
                        AssignedUICell = curStat.TargetUICell;
                        ToIn(Time.time);
                        return;
                    }
                    else
                    {
                        ToOut(Time.time);
                    }
                }
            }
            public void ToIn(float time)
            {
                State = SymbolState.In;
                LastChangedTime = time;

                // Preamtion. first in, priority high
                if (!AssignedUICell.Cell.IsAssigned || AssignedUICell.Cell.LastAssignedTime > LastChangedTime)
                {
                    AssignedUICell.Cell.CellAssignedInfo = new Cell.CellAssignedInformation(Symbol.PlayerID, LastChangedTime, Symbol.gameObject, Priority);
                }
            }
            public void ToOut(float time)
            {
                if (State == SymbolState.Out) return;

                Debug.Log($"{Symbol} Out: {HeightDistance}");

                State = SymbolState.Out;
                LastChangedTime = time;
                AssignedUICell = null;
            }

            public SymbolStateController(Symbol symbol)
            {
                Symbol = symbol;
                State = SymbolState.Out;
                LastChangedTime = -1;
                AssignedUICell = null;
            }

            public void Reset()
            {
                State = SymbolState.Out;
                LastChangedTime = -1;
                AssignedUICell = null;
            }
        }


        private UIBoard _uiBoard;

        public int FrameInterval = 1;

        public float HeightThreshold = 0.1f;
        
        private int _FrameIntervalCount = 0;

        private Dictionary<Symbol, SymbolStateController> _Symbols { get; set; }

        public void Awake()
        {
            _Symbols = new Dictionary<Symbol, SymbolStateController>();
        }
        public void Start()
        {
            _uiBoard = UltimateGamePlay.Instance.UIBoard;
            UltimatePrefabManager.Instance.PrefabEventPublisher[typeof(Symbol)].SubscribeAll(this);
              
        }

        public void AppendSymbol(Symbol symbol)
        {
            _Symbols[symbol] = new SymbolStateController(symbol);
        }
        public void RemoveSymbol(Symbol symbol)
        {
            if (_Symbols[symbol].AssignedUICell != null) _Symbols[symbol].AssignedUICell.Cell.CellAssignedInfo = null;
            _Symbols.Remove(symbol);
        }

        public void Update()
        {
            _FrameIntervalCount++;
            if (_FrameIntervalCount < FrameInterval) return;
            _FrameIntervalCount = 0;

            // 1) Clear All
            foreach (var symbol in _Symbols.Values)
            {
                if (symbol.AssignedUICell != null)
                {
                    symbol.AssignedUICell.Cell.CellAssignedInfo = null;
                }
            }

            // 2) Update Cell
            foreach (SymbolStateController symbolInfo in _Symbols.Values)
            {
                if(symbolInfo.Symbol.ObjectState == ObjectEntityState.IsPlaying) 
                    symbolInfo.UpdateCellAssignInformation(_uiBoard, HeightThreshold);
            }
        }

        public void Recieve(PrefabManagerEvents.PrefabReleasedEvent data)
        {
            if (data.PrefabObject is Symbol symbol)
            {
                RemoveSymbol(symbol);
            }
        }

        public void Recieve(PrefabManagerEvents.PrefabInitializedEvent data)
        {
            if (data.PrefabObject is Symbol symbol)
            {
                AppendSymbol(symbol);
            }
        }
    }



}