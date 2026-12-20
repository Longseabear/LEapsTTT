using System;
using UnityEngine;

namespace TTT.Physics
{
    [Serializable]
    public struct RigidbodyState
    {
        [SerializeField] public Vector3 position;
        [SerializeField] public Quaternion rotation;
        [SerializeField] public Vector3 velocity;
        [SerializeField] public Vector3 angularVelocity;

        public RigidbodyState(Transform transfrom)
        {
            position = transfrom.position;
            rotation = transfrom.rotation;
            velocity = Vector3.zero;
            angularVelocity = Vector3.zero;

            rotation.Normalize();
        }
        public RigidbodyState(Rigidbody rb)
        {
            position = rb.position;
            rotation = rb.rotation;
            velocity = rb.velocity;
            angularVelocity = rb.angularVelocity;

            rotation.Normalize();
        }
        public void RestoreOnlyVelocity(Rigidbody rb)
        {
            rb.velocity = velocity;
            rb.angularVelocity = angularVelocity;
        }
        public void Restore(Rigidbody rb)
        {
            rb.rotation.Normalize();

            rb.position = position;
            rb.rotation = rotation;
            rb.velocity = velocity;
            rb.angularVelocity = angularVelocity;

            rb.MovePosition(position);
            rb.MoveRotation(rotation);
        }
    }
}
