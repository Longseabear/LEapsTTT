using Sirenix.OdinInspector;
using TTT.Actions;
using TTT.Physics;
using TTT.System;
using Unity.Burst.Intrinsics;
using UnityEngine;
using UnityEngine.Experimental.AI;

#if UNITY_EDITOR
#endif

namespace TTT.GameObjects
{

    public class SymbolMeta : MetadataComponent
    {
        [ShowInInspector] public long Identifier { get; private set; }
        public int Player { get; private set; }
        public Symbol Symbol { get; private set; }
        public Rigidbody _body { get; private set; }

        public bool IsFinished = false;

        public void Bind(long identifier, int player)
        {
            Identifier = identifier;
            Player = player;
            Symbol = null;
            IsFinished = false;
        }

        public void OnSymbolGenerated()
        {
            Symbol = ObjectEntity.GetObject<Symbol>(Identifier);
            _body = Symbol.GetComponent<Rigidbody>();
        }
        public void OccurBatchEvent(RigidbodyState state)
        {
            if (IsFinished) return;
            IsFinished = true;
            var @event = new SymbolBatchActionEvent(Identifier, Player, state);
            @event.OnFinished += OnSymbolGenerated;
            UltimateSimulationManager.Instance.RegisterEvent(@event);
        }

        public void OccurBatchEventWithForce(RigidbodyState state, Vector3 force)
        {
            if (IsFinished) return;
            IsFinished = true;
            var @event = new SymbolBatchWithForceActionEvent(Identifier, Player, state, force);
            @event.OnFinished += OnSymbolGenerated;
            UltimateSimulationManager.Instance.RegisterEvent(@event);
        }
    }
}
