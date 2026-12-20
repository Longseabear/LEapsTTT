using System.Collections.Generic;
using UnityEngine;

namespace TTT.System
{
    public enum ObjectEntityState
    {
        Idle, IsPlaying, IsReleasing, IsKilled
    }

    public abstract class ObjectEntity : MonoBehaviour
    {
        private static readonly Dictionary<long, ObjectEntity> Entities = new();
        public long EntityID { get; private set; } = 0; // Zero is null

        public abstract void Kill();
        public static void Clear()
        {
            var live = new List<ObjectEntity>(Entities.Values);
            Entities.Clear();
            foreach (var item in live)
                if (item != null) item.Kill();
        }

        public void SetID(long id)
        {
            // Not tracking
            EntityID = id;
        }

        public static void RegisterObjectEntity(long entityID, ObjectEntity entity)
        {
            entity.EntityID = entityID;
            if (entityID == 0) return;

#if UNITY_EDITOR
            if (Entities.ContainsKey(entityID) && Entities[entityID] != entity) 
            {
                Debug.LogWarning($"Reassigning active entity ID {entityID}.");
            }
#endif
            if (Entities.TryGetValue(entityID, out var previous) && previous != entity) previous.EntityID = 0;
            Entities[entityID] = entity;
        }
        public static void UnregisterObjectEntity(long entityID)
        {
            if (entityID == 0) return;
            if (Entities.TryGetValue(entityID, out var entity)) entity.EntityID = 0;
            Entities.Remove(entityID);
        }

        public static T GetObject<T>(long entityID) where T : ObjectEntity
        {
            // Try to get the entity from the dictionary
            if (Entities.TryGetValue(entityID, out ObjectEntity entity))
            {
                // Check if the entity is of the correct type and not destroyed
                if (entity is T typedEntity && typedEntity != null && entity.gameObject != null)
                {
                    return typedEntity;
                }
            }
            // Return null if the entity doesn't exist, is destroyed, or is not the correct type
            return null;
        }
    }

    public abstract class PrefabPoolable : ObjectEntity
    {
        public virtual void OnCreated()
        {
        }

        public virtual void OnInitialized()
        {
        }
        public virtual void OnReleased()
        {
        }
        public virtual void OnDestroyed()
        {
        }
    }
}
