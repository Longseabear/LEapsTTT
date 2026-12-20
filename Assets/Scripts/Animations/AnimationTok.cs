using System.Collections;
using UnityEngine;

namespace TTT.Animations
{
    public class AnimationTok : MonoBehaviour
    {
        public float rotationSpeed = 50f; 
        public Vector3 rotationAxis = Vector3.up; // 회전 축

        // Use this for initialization
        void OnEnable()
        {
        }

        private void OnDisable()
        {
            
        }

        // Update is called once per frame
        void Update()
        {
            transform.Rotate(rotationAxis, rotationSpeed * Time.deltaTime, Space.Self);
        }
    }
}