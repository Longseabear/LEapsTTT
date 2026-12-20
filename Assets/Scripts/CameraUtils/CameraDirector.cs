using Cinemachine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace TTT.CameraUtils
{
    public enum CameraTypes
    {
        MAIN, TOP_VIEW
    }
    public enum Priority
    {
        Normal = 1<<1, 
        Middle = 1<<8, 
        Top  = 1<<15
    }
    public class CameraDirector : MonoBehaviour
    {
        public List<CinemachineVirtualCamera> Cameras;
        public const int DEFAULT_CAMERA_PRIORITY = 1;
        public const int SIMPLE_ACTIVATE = 1 << 1;
        public const int MIDDLE_SIDE_ACTIVATE = 1 << 8;
        public const int TOP_PRIORITY = 1 << 15;

        public void Request(CameraTypes type, Priority priority)
        {
            Cameras[(int)type].Priority += (int)priority;
        }
        public void Release(CameraTypes type, Priority priority)
        {
            Cameras[(int)type].Priority -= (int)priority;
        }

        public void Awake()
        {
            foreach(var cam in Cameras)
            {
                cam.Priority = 0;
            }
            Cameras[0].Priority = DEFAULT_CAMERA_PRIORITY;
        }
    }
}