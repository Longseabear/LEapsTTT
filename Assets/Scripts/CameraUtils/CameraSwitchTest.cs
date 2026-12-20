using Cinemachine;
using System.Collections;
using System.Collections.Generic;
using UnityEditor.Rendering;
using UnityEngine;

namespace TTT.CameraUtils
{
    public class CameraSwitchTest : MonoBehaviour
    {
        public CinemachineVirtualCamera camera1;
        public CinemachineVirtualCamera camera2;

        private bool isCamera1Active = true; // 현재 활성화된 카메라 상태

        // Start is called before the first frame update
        void Start()
        {
            InvokeRepeating("SwitchCamera", 0f, 3f);
        }

        void SwitchCamera()
        {
            if (isCamera1Active)
            {
                camera1.Priority = 10; // 카메라 1을 활성화
                camera2.Priority = 5;  // 카메라 2 비활성화
            }
            else
            {
                camera1.Priority = 5;  // 카메라 1 비활성화
                camera2.Priority = 10; // 카메라 2 활성화
            }

            // 카메라 활성화 상태 토글
            isCamera1Active = !isCamera1Active;

        }
    }
}
