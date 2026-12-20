using System;
using TTT.System.LightweightSystems;
using UnityEngine;

#if UNITY_EDITOR
#endif

namespace TTT.GameObjects
{

    public class MetadataComponent : MonoBehaviour
    {
        public event Action<MetadataComponent> OnMetaDataReady;
        protected void OnDataReady()
        {
            OnMetaDataReady?.Invoke(this);
        }
        public void Register(LightweightSystemComponent Meta)
        {
            var component = GetComponentInParent<LightweightSystemComponent>();
            if (component == Meta)
            {
                component.AddMetaDataCompnoent(this);
            }
        }
    }
}
