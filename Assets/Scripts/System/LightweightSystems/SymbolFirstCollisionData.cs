using System;
using TTT.Common;
using TTT.GameObjects;
using UnityEngine;
using UnityEngine.UIElements;
using static TTT.Node.FlowNode;

namespace TTT.System.LightweightSystems
{

    [Serializable]
    public class SymbolFirstCollisionData : LightweightData
    {
        public bool FirstIn;

        public Rigidbody TargetRigidBody { get; private set; }
        public Symbol _symbol { get; private set; }

        public SymbolFirstCollisionData()
        {
            FirstIn = false;
        }

        public SymbolFirstCollisionData(SymbolFirstCollisionData rhs)
        {
            FirstIn = rhs.FirstIn;
        }

        public override void OnBind()
        {
            TargetRigidBody = Component.GetComponent<Rigidbody>();
            _symbol = Component.GetComponent<Symbol>();
        }

        public override LightweightData Clone()
        {
            return new SymbolFirstCollisionData(this);
        }

        public class SymbolFirstCollision : LightweightSystem<SymbolFirstCollisionData>, IOnCollision<SymbolFirstCollisionData>
        {
            [SerializeField] SymbolFirstCollisionData Default;

            // CollisionParam
            public float FirstRotationImpulseCoefficient;

            public override LightweightData GetDefaultData()
            {
                return new SymbolFirstCollisionData(Default);
            }

            public void OnCollisionEnter(SymbolFirstCollisionData item, Collision collision)
            {
                if (!item.FirstIn && collision.impulse.magnitude > 0)
                {
                    item.FirstIn = true;
                    //UltimateDebugManager.Instance.DebugString.Add($"First Collision: {collision.impulse}/{collision.impulse.magnitude}/{TargetRigidBody.velocity}/{TargetRigidBody.angularVelocity}");
                    //Debug.Log($"{collision.contacts[0].impulse}/{collision.contacts[1].impulse}/{collision.contacts[2].impulse}/{collision.contacts[3].impulse}");

                    Debug.Log($"Impuse : {collision.impulse.magnitude}");
                    
                    float theta = TTTRandom.StepBasedRandom(item._symbol.EntityID).NextFloat() * Mathf.PI * 2;
                    float x = collision.impulse.magnitude * FirstRotationImpulseCoefficient * Mathf.Cos(theta);
                    float z = collision.impulse.magnitude * FirstRotationImpulseCoefficient * Mathf.Sin(theta);

                    item.TargetRigidBody.angularVelocity = new Vector3(x, 0, z);
                }
            }

            public void OnCollisionExit(SymbolFirstCollisionData item, Collision collision)
            {
            }

            public void OnCollisionStay(SymbolFirstCollisionData item, Collision collision)
            {
            }
        }
    }
}