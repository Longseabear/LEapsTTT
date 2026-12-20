using Sirenix.OdinInspector;
using System;
using System.Collections.Generic;
using TTT.Assets.Scripts.Common;
using TTT.Common;
using TTT.Core.Events;
using TTT.UIEvents;
using UnityEngine;

namespace TTT.GameObjects
{
    [DefaultExecutionOrder(UpdateOrderConstant.SCRIPT_PRE_CALCULATE_STATE_ORDER)]
    public class InputSystemMeta : DynamicMetadataComponent
    {
        public event Action<InputSystemMeta> OnMouseEnterPublisher;
        public event Action<InputSystemMeta> OnMouseExitPublisher;
        public event Action<InputSystemMeta> OnMouseOverPublisher;
        public event Action<InputSystemMeta> OnMouseClickPublisher;

        [ShowInInspector]
        public LayerMask _layerMask { get; private set; }   
        public Vector3? ContactWorldPosition { get; private set; }
        public Vector3? ScreenPoint { get; private set; }
        public bool MouseDowned { get; private set; }
        public bool TrackOnMouseOver  = false;

        public void Initialize(bool OnMouseOverMode=false)
        {
            Reset();
            TrackOnMouseOver = OnMouseOverMode;
        }

        public override void Awake()
        {
            base.Awake();
            _layerMask = LayerMask.GetMask(Constant.Layer.SUB_INPUT_SYSTEM_LAYER);
        }

        private void OnMouseEnter()
        {
            OnMouseEnterPublisher?.Invoke(this);
        }
        public void OnMouseExit()
        {
            OnMouseExitPublisher?.Invoke(this);
        }

        private void OnMouseOver()
        {
            MouseDowned = Input.GetMouseButtonDown(0);
            if (TrackOnMouseOver || MouseDowned)
            {
                ContactWorldPosition = null;
                ScreenPoint = Input.mousePosition;
                Ray ray = Camera.main.ScreenPointToRay(ScreenPoint.Value);
                if (UnityEngine.Physics.Raycast(ray, out RaycastHit hitInfo, float.MaxValue, _layerMask))
                {
                    ContactWorldPosition = hitInfo.point;
                }
                OnMouseOverPublisher?.Invoke(this);
                if (MouseDowned) OnMouseClickPublisher?.Invoke(this);
            }
        }
        public void OnMouseDown()
        {
            Debug.Log("MOuseDown");
        }
        public void Reset()
        {
            MouseDowned = false;
            ContactWorldPosition = null;
            ScreenPoint = null;
        }
        public void LateUpdate()
        {
            MouseDowned = false;
            ContactWorldPosition = null;
            ScreenPoint = null;
        }

    }
}
