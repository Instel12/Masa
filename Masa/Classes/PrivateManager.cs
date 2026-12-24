using System;
using System.Reflection;
using UnityEngine;

namespace Masa.Classes
{
    class PrivateManager
    {
        public static T GetField<T>(object obj, string fieldName)
        {
            FieldInfo field = obj.GetType().GetField(fieldName, BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
            return field != null ? (T)field.GetValue(obj) : default;
        }

        public static void SetField(object obj, string fieldName, object value)
        {
            FieldInfo field = obj.GetType().GetField(fieldName, BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
            field?.SetValue(obj, value);
        }

        public static void ClearField(object obj, string fieldName)
        {
            var field = obj.GetType().GetField(fieldName, BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
            if (field?.GetValue(obj) is System.Collections.IList list) list.Clear();
        }
        public static Type GetClass(object obj, string className)
        {
            return obj.GetType().GetNestedType(className, BindingFlags.Public | BindingFlags.NonPublic);
        }
        public static Type GetMonoBehaviour(string className)
        {
            foreach (Assembly assembly in AppDomain.CurrentDomain.GetAssemblies())
            {
                Type type = assembly.GetType(className);
                if (type != null && typeof(MonoBehaviour).IsAssignableFrom(type)) return type;
            }

            return null;
        }
        public static MethodInfo GetMethod(object obj, string methodName)
        {
            return obj.GetType().GetMethod(methodName, BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
        }

        public static T GetStaticField<T>(Type type, string fieldName)
        {
            FieldInfo field = type?.GetField(fieldName, BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
            return (T)field.GetValue(null);
        }
    }
}
