using Sirenix.OdinInspector;
using System;
using System.Threading;
using TTT.Physics;
using TTT.Rhythms;
using UnityEngine;
using static TTT.System.LightweightSystems.SymbolFirstCollisionData;

namespace TTT.System.LightweightSystems
{

    [Serializable]
    public class SymbolCollsiionData : LightweightData
    {
        private Vector3 _LastPosition;

        [ShowInInspector]
        public bool IsStay { get; private set; }
        [ShowInInspector]
        public bool IsCollisionStayToCell { get; private set; }
        [ShowInInspector]
        public bool IsCollisionEnterToCell { get; protected set; }
        public Rigidbody TargetRigidBody { get; private set; }

        public SymbolCollsiionData()
        {
            SetDefault();
        }

        public SymbolCollsiionData(SymbolCollsiionData Data)
        {
            _LastPosition = Data._LastPosition;
        }

        public override void OnBind()
        {
            TargetRigidBody = Component.GetComponent<Rigidbody>();
        }

        public void SetDefault()
        {
            IsStay = false;
            IsCollisionEnterToCell = false;
            IsCollisionStayToCell = false;
            _LastPosition = Vector3.zero;
            TargetRigidBody = null;
        }

        public override LightweightData Clone()
        {
            return new SymbolCollsiionData(this);
        }

        public class SymbolCollsiion : LightweightSystem<SymbolCollsiionData>, 
            IOnCollision<SymbolCollsiionData>, IOnUpdate<SymbolCollsiionData>, IOnLateUpdate<SymbolCollsiionData>
        {
            [SerializeField] public SymbolCollsiionData Default;

            public override LightweightData GetDefaultData()
            {
                return new SymbolCollsiionData(Default);
            }

            public void OnCollisionEnter(SymbolCollsiionData D, Collision collsion)
            {
                if (D.IsCollisionEnterToCell == false && collsion.gameObject.CompareTag(Common.Constant.CELL_TAG_NAME))
                {
                    D.IsCollisionEnterToCell = true;
                }
            }

            public void OnCollisionStay(SymbolCollsiionData D, Collision collision)
            {
                if (D.IsCollisionStayToCell == false && collision.gameObject.CompareTag(Common.Constant.CELL_TAG_NAME))
                {
                    D.IsCollisionStayToCell = true;
                }
            }

            public void OnCollisionExit(SymbolCollsiionData D, Collision collision)
            {
                if (D.IsCollisionStayToCell == true && collision.gameObject.CompareTag(Common.Constant.CELL_TAG_NAME))
                {
                    D.IsCollisionStayToCell = false;
                }
            }

            public void OnUpdate(SymbolCollsiionData D)
            {
                D.IsStay = D._LastPosition == D.TargetRigidBody.transform.position;
                D._LastPosition = D.TargetRigidBody.transform.position;
            }

            public void OnLateUpdate(SymbolCollsiionData item)
            {
                item.IsCollisionEnterToCell = false;
            }
        }
    }
}
