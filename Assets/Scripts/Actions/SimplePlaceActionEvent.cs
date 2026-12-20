using System;
using TTT.GameObjects;
using TTT.Physics;
using TTT.System;
using UnityEngine;

namespace TTT.Actions
{


    [Serializable]
    public class SimplePlaceActionEvent : ActionEvent
    {
        public SimplePlaceActionEvent(long id, int playerID, Vector3 position, float power)
        {
            Identifier = id;
            PlayerID = playerID;
            Position = position;
            Power = power;
            _Excuted = false;
        }

        public SimplePlaceActionEvent(SimplePlaceActionEvent actionEvent)
        {
            Identifier = actionEvent.Identifier;
            PlayerID = actionEvent.PlayerID;
            Position = actionEvent.Position;
            Power = actionEvent.Power;
            _Excuted = false;
        }

        public SimplePlaceActionEvent()
        {
            _Excuted = false;
        }

        [SerializeField]
        public long Identifier;
        [SerializeField]
        public int PlayerID;
        [SerializeField]
        public Vector3 Position;
        [SerializeField]
        public float Power;

        private bool _Excuted { get; set; } = false;

        public override void Cancle()
        {
            var instance = ObjectEntity.GetObject<Symbol>(Identifier);
            instance?.Kill();
        }

        public override void Execute()
        {
            var instance = UltimateGamePlay.Instance.GetPlayer(PlayerID).MakeSymbol(Identifier); // 생성된 symbol 사용을 위해 identifier로 저장
            var targetRigidbody = new RigidbodyState();
            targetRigidbody.position = Position;
            targetRigidbody.rotation = Quaternion.identity;
            targetRigidbody.velocity = Vector3.down * Power;

            instance.Initialize(PlayerID, targetRigidbody);

            _Excuted = true;
        }
    }
}
