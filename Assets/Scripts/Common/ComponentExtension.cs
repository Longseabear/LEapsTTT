using System;
using System.Collections.Generic;
using UnityEngine;

namespace TTT.Common
{
    public static class EnumExtension
    {
        public static string ApplyNameSpace(this string target, string namespace_name)
        {
            string out_string = $"namespace {namespace_name}" +
                "{" +
                target +
                "}";
            return out_string;
        }

        public static string GenerateEnumContent(string enumName, List<string> enumValues)
        {
            string enumTemplate = $"public enum {enumName}\n{{\n";
            for (int i = 0; i < enumValues.Count; i++)
            {
                enumTemplate += $"\t{enumValues[i]} = {i},\n";
            }
            enumTemplate += $"\tCount\n";
            enumTemplate += "}\n";
            return enumTemplate;
        }
    }
    public static class ComponentExtension 
    {
        public static T CopyComponent<T>(T original, T dst) where T : Component
        {
            Type type = original.GetType();
            var fields = type.GetFields();
            foreach (var field in fields)
            {
                if (field.IsStatic) continue;
                field.SetValue(dst, field.GetValue(original));
            }
            var props = type.GetProperties();
            foreach (var prop in props)
            {
                if (!prop.CanWrite || !prop.CanWrite || prop.Name == "name") continue;
                prop.SetValue(dst, prop.GetValue(original, null), null);
            }
            return dst as T;
        }
    }
}