using Cinemachine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.UI.Image;

namespace TTT.CameraUtils
{
    [RequireComponent(typeof(CinemachineVirtualCamera))]
    public class TargetBasedRotation : MonoBehaviour
    {
        public CinemachineVirtualCamera cam;
        public Transform Center;
        public float RotationSpeed = 0.5f;

        public float DefaultRadious = 0.5f;

        public void Awake()
        {
            cam = GetComponent<CinemachineVirtualCamera>();
        }

        public void Start()
        {
            DefaultRadious = Random.Range(0.5f, 10f);
        }

        // Update is called once per frame
        void Update()
        {
            if (cam.LookAt != null && !cam.LookAt.gameObject.activeSelf)
            {
                cam.LookAt = null;
                DefaultRadious = Random.Range(0.5f, 10f);
            }

            if (cam.LookAt == null)
            {
                transform.RotateAround(Center.position, Vector3.up, RotationSpeed * Time.unscaledDeltaTime);
                Vector3 offset = transform.position - Center.position;
                Vector2 xz = new Vector2(offset.x, offset.z).normalized * DefaultRadious;
                transform.position = new Vector3(xz.x, transform.position.y, xz.y);
            }
            else
            {
                transform.RotateAround(cam.LookAt.transform.position, Vector3.up, RotationSpeed * Time.unscaledDeltaTime);
            }
        }
    }
}
