using TTT.System;
using TTT.System.SubSystems;
using Unity.VisualScripting;
using UnityEngine;

namespace TTT.Animations
{
    public class FollowMouse : MonoBehaviour
    {
        private InputPlaneSubSystem _InputPlaneSubSystem;
        public void Start()
        {
            _InputPlaneSubSystem = UltimateSubsystemManager.Instance.GetSubSystem<InputPlaneSubSystem>();
        }
        public void Update()
        {
            if(_InputPlaneSubSystem.HitSuccess) transform.position = _InputPlaneSubSystem.GetMouseHitPoint;
        }
    }
}  
