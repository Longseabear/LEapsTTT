using System;
using UnityEditor;
using UnityEngine;

namespace TTT.System.SubSystems
{
    public class SubsystemDependencyAttribute : PropertyAttribute
    {
        public Type RequiredType { get; }

        public SubsystemDependencyAttribute(Type requiredType)
        {
            RequiredType = requiredType;
        }

    }
}