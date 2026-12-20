using Sirenix.OdinInspector;
using UnityEngine;

namespace TTT.System.LightweightSystems
{
    [RequireComponent(typeof(LightweightSystemComponent))]
    public class LightweightSystemPort : MonoBehaviour
    {
        public int PortNum;

        void SetObjectName()
        {
            gameObject.name = $"Port{PortNum:D2}";
        }
        private void OnValidate()
        {
            SetObjectName();
        }

    }
}