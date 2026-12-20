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
    [DefaultExecutionOrder(UpdateOrderConstant.SCRIPT_PRE_CALCULATE_STATE_ORDER)]
    public class SymbolToCellObserver : SubSystem, ISubscriber<PrefabManagerEvents.PrefabReleasedEvent>,
        ISubscriber<PrefabManagerEvents.PrefabInitializedEvent>
    {
        // Each contact owns its timestamp. Reuse it while the symbol stays on the same cell.
        private sealed class Contact
        {
            private Cell _cell;
            private Cell.CellAssignedInformation _assignment;

            public void Unclaim()
            {
                if (_cell != null && _assignment != null && _cell.AssignedObject == _assignment.SymbolObject)
                    _cell.CellAssignedInfo = null;
            }

            public void Observe(Symbol symbol, UIBoard board)
            {
                if (symbol.ObjectState != ObjectEntityState.IsPlaying)
                {
                    Reset();
                    return;
                }

                var collision = symbol.LightweightSystem.Query<SymbolCollsiionData>();
                var nearest = board.GetNearnestUICell(symbol.transform.position);
                if (nearest == null || collision == null || !collision.IsPlaying)
                {
                    Reset();
                    return;
                }

                bool staying = _cell != null && (collision.IsStay
                    ? collision.IsCollisionStayToCell
                    : nearest.Cell == _cell);
                if (!staying)
                {
                    if (!collision.IsCollisionEnterToCell)
                    {
                        Reset();
                        return;
                    }
                    _cell = nearest.Cell;
                    _assignment = new Cell.CellAssignedInformation(symbol.PlayerID, Time.time, symbol.gameObject, 0);
                }
                if (!_cell.IsAssigned || _cell.LastAssignedTime > _assignment.LastAssignedTime)
                    _cell.CellAssignedInfo = _assignment;
            }

            private void Reset()
            {
                _cell = null;
                _assignment = null;
            }
        }

        public int FrameInterval = 1;
        private int _frames;
        private UIBoard _board;
        private readonly Dictionary<Symbol, Contact> _contacts = new();
        private UltimatePrefabManager.PrefabEventPunlisher _events;

        private void Start()
        {
            _board = UltimateGamePlay.Instance.UIBoard;
            _events = UltimatePrefabManager.Instance.PrefabEventPublisher[typeof(Symbol)];
            _events.SubscribeAll(this);
        }

        private void OnDestroy() => _events?.UnsubscribeAll(this);

        private void Update()
        {
            if (++_frames < FrameInterval) return;
            _frames = 0;
            // Clear the prior winners first so departing pieces do not block a new arrival.
            foreach (var contact in _contacts.Values) contact.Unclaim();
            foreach (var pair in _contacts) pair.Value.Observe(pair.Key, _board);
        }

        public void Recieve(PrefabManagerEvents.PrefabReleasedEvent data)
        {
            if (data.PrefabObject is Symbol symbol && _contacts.TryGetValue(symbol, out var contact))
            {
                contact.Unclaim();
                _contacts.Remove(symbol);
            }
        }

        public void Recieve(PrefabManagerEvents.PrefabInitializedEvent data)
        {
            if (data.PrefabObject is Symbol symbol) _contacts[symbol] = new Contact();
        }
    }
}
