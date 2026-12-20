using System;
using TTT.GameObjects;
using TTT.Physics;
using TTT.System;
using UnityEngine;

namespace TTT.Actions
{
    public class SymbolBatchWithForceActionEvent : ActionEvent
    {
        public SymbolBatchWithForceActionEvent(long id, int playerID, RigidbodyState position, Vector3 force)
        {
            Identifier = id;
            PlayerID = playerID;
            RBState = position;
            Force = force;
        }

        [SerializeField] public long Identifier;
        [SerializeField] public int PlayerID;
        [SerializeField] public RigidbodyState RBState;
        [SerializeField] public Vector3 Force;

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
            instance.Rigidbody.AddForce(Force, ForceMode.Impulse);
            instance.Rigidbody.AddTorque(Force);
            OnFinished?.Invoke();
        }
    }
}
