using System;
using TTT.Assets.Scripts.Common;
using UnityEngine;

namespace TTT.System.SubSystems
{
    public abstract class SubSystem : MonoBehaviour
    {
        public virtual void Enable()
        {
            gameObject.SetActive(true);
        }
        public virtual void Disable()
        {
            gameObject.SetActive(false);
        }
    }
}