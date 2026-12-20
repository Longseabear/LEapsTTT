using Sirenix.OdinInspector;
using System;
using System.Collections;
using System.ComponentModel;
using TTT.Assets.Scripts.Common;
using TTT.Core.Events;
using Unity.Mathematics;
using UnityEngine;

namespace TTT.System.SubSystems
{
    // 1) 3차원 Plane의 vector위치 계산해서 뿌려줌 (3차원 공간은 Rendering된 mesh로 관리)
    // 2) Click Event 전달해줌 
    // 3) Section 기반으로 관리됨 (Todo)
    [DefaultExecutionOrder(UpdateOrderConstant.SCRIPT_PRE_CALCULATE_STATE_ORDER)]
    public class InputPlaneSubSystem : InstanceSubSystem
    {
        public enum InputMode
        {
            Mouse, RandomMove
        }


        [ShowInInspector]
        public Bounds Bounds { get; set; }

        public Renderer DefaultRenderer;
        public Renderer Renderer { get; private set; }
        public Camera TargetCamera { get; private set; }

        public event Action OnPreemption;
        public event Action<MouseEvents.OnMouseDown> OnMouseEvent;
        public event Action<bool, Vector3> OnMousePosition; // HitSuccess, Position

        public void Clear()
        {
            OnPreemption?.Invoke();
            Renderer = DefaultRenderer;
            Bounds = Renderer != null && Renderer.gameObject != null ? Renderer.bounds : new Bounds();
            OnPreemption = null; OnMouseEvent = null; OnMousePosition = null;
            TargetCamera = Camera.main;
        }

        public void Awake()
        {
            DefaultRenderer = GetComponent<Renderer>();
            Clear();
        }
        public override void ReleasedSubsystem()
        {
            Clear();
            Destroy(this);
        }

        public void Initialize(Renderer renderer = null, Camera camera = null)
        {
            Renderer = renderer ?? DefaultRenderer;
            TargetCamera = camera ?? Camera.main;
            Bounds = Renderer.bounds;

            gameObject.transform.position = new Vector3(0, 0.5f, 0);
        }

        [ShowInInspector]
        public bool HitSuccess { get; private set; }
        [ShowInInspector]
        public Vector3 GetMouseHitPoint { get; private set; }

        public InputMode Mode;
        Vector3 GenerateRandomMousePosition()
        {
            float x = UnityEngine.Random.Range(0, Screen.width); 
            float y = UnityEngine.Random.Range(0, Screen.height);
            float z = 0f;

            return new Vector3(x, y, z);
        }

        public void Update()
        {
            HitSuccess = false;

            Vector3 TargetPosition = Vector3.zero;

            switch (Mode)
            {
                case InputMode.Mouse:
                    TargetPosition = Input.mousePosition;
                    break;
                case InputMode.RandomMove:
                    TargetPosition = GenerateRandomMousePosition();
                    break;
            }

            if (TargetCamera == null) TargetCamera = Camera.main;
            if (TargetCamera == null) return;
            Ray ray = TargetCamera.ScreenPointToRay(TargetPosition);
            Vector3 targetPosition = Vector3.zero;

            if (Mathf.Abs(ray.direction.y) > Mathf.Epsilon)
            {
                float distance = (Bounds.center.y - ray.origin.y) / ray.direction.y;
                targetPosition = ray.origin + ray.direction * distance;

                HitSuccess = Bounds.Contains(targetPosition);
                if (HitSuccess)
                {
                    GetMouseHitPoint = targetPosition;
                    if (Input.GetMouseButtonDown(0))
                    {
                        OnMouseEvent?.Invoke(new MouseEvents.OnMouseDown(Input.mousePosition, targetPosition, UltimateSimulationManager.Instance.MainTimer.ElapsedTime));
                    }
                }
            }

            OnMousePosition?.Invoke(HitSuccess, targetPosition);
        }

        public override void CopyComponent(InstanceSubSystem rhs)
        {
            if (rhs is InputPlaneSubSystem system)
            {
                Mode = system.Mode;
            }
        }
    }
}
