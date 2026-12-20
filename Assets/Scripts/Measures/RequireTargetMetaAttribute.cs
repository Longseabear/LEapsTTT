using System;
using UnityEngine;
using Attribute = System.Attribute;

namespace TTT.Measures
{
    [AttributeUsage(AttributeTargets.Class, AllowMultiple = true)]
    public class RequireTargetMetaAttribute : Attribute
    {
        public Type RequiredType { get; }

        public RequireTargetMetaAttribute(Type requiredType)
        {
            if (!typeof(Component).IsAssignableFrom(requiredType))
            {
                throw new ArgumentException("RequiredType must inherit from Component.");
            }

            RequiredType = requiredType;
        }
    }
}
