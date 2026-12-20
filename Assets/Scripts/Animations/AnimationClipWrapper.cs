using Sirenix.OdinInspector;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using TTT.Common;
using Unity.VisualScripting.FullSerializer;
using UnityEditor;
using UnityEngine;

namespace TTT.Animations
{
    public enum AnimationClipState
    {
        Idle, Playing, Finishing
    }
    [Serializable]
    public class AnimationClipWrapper
    {
        public AnimationClip Clip;
        [SerializeField, ShowInInspector] private string Layer;
        [SerializeField] private string Group = null;
        public float StartTime;
        public float Speed = 1.0f;
        public string GetLayer() => string.IsNullOrEmpty(Layer) ? Constant.ANIMATION_LAYER_DEFAULT_NAME : Layer;
        public string GetGroup() => string.IsNullOrEmpty(Group) ? Group = GetClipGroup() : Group;
        public AnimationClipWrapper DeepCopy()
        {
            return new AnimationClipWrapper(this);
        }

        public bool CopyProperty(AnimationClipWrapper rhs)
        {
            Layer = rhs.GetLayer();
            Group = rhs.GetGroup();
            Speed = rhs.Speed;
            StartTime = rhs.StartTime;
            if (Clip != rhs.Clip)
            {
                Clip = rhs.Clip;
                return true;
            }
            return false;
        }

        public AnimationClipWrapper(AnimationClipWrapper rhs)
        {
            Clip = rhs.Clip;
            Layer = rhs.Layer;
            StartTime = rhs.StartTime;
            Speed = rhs.Speed;
            Group = rhs.GetGroup();
        }

        [Button("AnimationPropertyDebug")]
        public void AnimationPropertyDebug()
        {
            var bindings = AnimationUtility.GetCurveBindings(Clip);

            Debug.Log($"Analyzing AnimationClip: {Clip.name}");
            foreach (var binding in bindings)
            {
                Debug.Log($"Path: {binding.path}, Property: {binding.propertyName}, Type: {binding.type}");
            }

            Debug.Log($"Clip Group: {GetClipGroup()}");
        }

        public string GetClipGroup()
        {
            if(Clip != null)
            {
                var bindings = AnimationUtility.GetCurveBindings(Clip); 

                // Collect and format binding data into a list
                List<string> bindingData = new List<string>();
                foreach (var binding in bindings)
                {
                    string formattedBinding = $"{binding.path}|{binding.propertyName}|{binding.type.FullName}";
                    bindingData.Add(formattedBinding);
                }

                // Sort the list to ensure consistent order regardless of input order
                bindingData = bindingData.OrderBy(b => b).ToList();

                // Combine all formatted binding data into a single string
                StringBuilder combinedData = new StringBuilder();
                foreach (var formattedBinding in bindingData)
                {
                    combinedData.Append(formattedBinding).Append(";");
                }

                // Generate a SHA256 hash from the combined string
                using (SHA256 sha256 = SHA256.Create())
                {
                    byte[] hashBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(combinedData.ToString()));
                    Group = BitConverter.ToString(hashBytes).Replace("-", "").ToLower();
                    return Group;
                }
                throw new Exception("AnimClip SHA256 trasnfering fail");
            }
            return "";
        }

        public AnimationClipWrapper(AnimationClip clip, string layer, float startTime=0.0f, float speed=1.0f)
        {
            Clip = clip;
            Layer = layer;
            StartTime = startTime;
            Speed = speed;
        }

        public AnimationClipWrapper(AnimationClip clip, float startTime = 0f)
        {
            Clip = clip;
            StartTime = startTime;
            Speed = 1.0f;
            Group = GetClipGroup();
        }
    }

}