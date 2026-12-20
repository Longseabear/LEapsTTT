using System;
using TTT.GameObjects;
using TTT.Physics;
using TTT.System;
using UnityEngine;

namespace TTT.Actions
{
    public class SymbolBatchActionEvent : ActionEvent
    {
        public SymbolBatchActionEvent(long id, int playerID, RigidbodyState position)
        {
            Identifier = id;
            PlayerID = playerID;
            RBState = position;
        }

        [SerializeField] public long Identifier;
        [SerializeField] public int PlayerID;
        [SerializeField] public RigidbodyState RBState;

        public event Action OnFinished;

        public override void Cancle()
        {
            var instance = ObjectEntity.GetObject<Symbol>(Identifier);
            instance?.Kill();
        }

        public override void Execute()
        {
            var instance = UltimateGamePlay.Instance.GetPlayer(PlayerID).MakeSymbol(Identifier);
            instance.Initialize(PlayerID, RBState);
            OnFinished?.Invoke();
        }
    }
}
