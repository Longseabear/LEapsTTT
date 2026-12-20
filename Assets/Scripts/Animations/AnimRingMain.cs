using DG.Tweening;
using Sirenix.OdinInspector;
using System;
using System.Collections;
using TTT.Animations;
using TTT.Rhythms;
using TTT.System;
using Unity.VisualScripting;
using UnityEngine;

namespace TTT.Animations
{
    public class AnimRingMain : MonoBehaviour
    {
        public SimpleAnimDirector OnTransformAnimation;
        public SimpleAnimDirector OnMaterialAnimation;
        public SimpleAnimDirector OnReleaseAnimation;

        public MaterialPropertyBlock propertyBlock;
        public Renderer Renderer { get; set; }

        public Vector3 _originPosition;
        public Vector3 _originScale;

        public Vector3 TargetPosition = Vector3.zero;
        public Vector3 TargetScale = Vector3.one;

        public Vector3 _DestPosition = Vector3.zero;
        public Vector3 _DestScale = Vector3.zero;


        void Start()
        {
            Renderer = GetComponent<Renderer>();
            propertyBlock = new MaterialPropertyBlock();
            Renderer.GetPropertyBlock(propertyBlock);
        }

        void OnEnable()
        {
        }

        void OnDisable()
        {
            OnMaterialAnimation?.Release();
            OnReleaseAnimation?.Release();
            OnTransformAnimation?.Release();
        }

        public bool _dirty;

        // Update is called once per frame
        void Update()
        {
            OnTransformAnimation.Update();
            OnMaterialAnimation.Update();

            //Debug.Log($"Release");
            OnReleaseAnimation.Update();    
            if (_dirty)
            {
                _dirty = false;
                Renderer.SetPropertyBlock(propertyBlock);
            }
        }
    }
}