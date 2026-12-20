using System;
using UnityEngine;

namespace TTT.Attributes
{
    [AttributeUsage(AttributeTargets.Class, AllowMultiple = true)]
    public class RequireComponentInChildrenAttribute : PropertyAttribute
    {
        public Type RequiredType;

        public RequireComponentInChildrenAttribute(Type type)
        {
            RequiredType = type;
        }
    }
}