using UnityEngine;

namespace TTT.System.LightweightSystems
{
    public interface MonobehaviorMimic 
    {
    }
    public interface IOnUpdate : MonobehaviorMimic
    {
        public void OnUpdate(LightweightData D);
    }
    public interface IOnUpdate<T> : IOnUpdate where T : LightweightData
    {
        void IOnUpdate.OnUpdate(LightweightData D)
        {
            if (D is T item) OnUpdate(item);
        }
        public void OnUpdate(T item);
    }

    public interface IOnFixedUpdate : MonobehaviorMimic
    {
        public void OnFixedUpdate(LightweightData D);
    }
    public interface IOnFixedUpdate<T> : IOnFixedUpdate where T : LightweightData
    {
        void IOnFixedUpdate.OnFixedUpdate(LightweightData D)
        {
            if (D is T item) OnFixedUpdate(item);
        }
        public void OnFixedUpdate(T item);
    }
    public interface IOnLateUpdate : MonobehaviorMimic
    {
        public void OnLateUpdate(LightweightData D);
    }
    public interface IOnLateUpdate<T> : IOnLateUpdate where T : LightweightData
    {
        void IOnLateUpdate.OnLateUpdate(LightweightData D)
        {
            if (D is T item) OnLateUpdate(item);
        }
        public void OnLateUpdate(T item);
    }
    public interface IOnCollision : MonobehaviorMimic
    {
        public void OnCollisionEnter(LightweightData D, Collision collsion);
        public void OnCollisionStay(LightweightData D, Collision collsion);
        public void OnCollisionExit(LightweightData D, Collision collsion);
    }
    public interface IOnCollision<T> : IOnCollision where T : LightweightData
    {
        void IOnCollision.OnCollisionEnter(LightweightData D, Collision collsion)
        {
            if (D is T item) OnCollisionEnter(item, collsion);
        }
        public void OnCollisionEnter(T item, Collision collision);
        void IOnCollision.OnCollisionStay(LightweightData D, Collision collsion)
        {
            if (D is T item) OnCollisionStay(item, collsion);
        }
        public void OnCollisionStay(T item, Collision collision);
        void IOnCollision.OnCollisionExit(LightweightData D, Collision collsion)
        {
            if (D is T item) OnCollisionExit(item, collsion);
        }
        public void OnCollisionExit(T item, Collision collision);
    }
}