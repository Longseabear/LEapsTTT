using System.Collections;
using UnityEngine;

namespace TTT.Assets.Scripts.GameObjects
{
    public class FollowTransform : MonoBehaviour
    {
        public Transform target;

        // Update is called once per frame
        void Update()
        {
            transform.position = target.position;
        }
    }
}