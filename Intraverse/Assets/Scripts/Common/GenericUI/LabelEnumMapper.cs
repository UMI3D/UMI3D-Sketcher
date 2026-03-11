#if UNITY_REFERENCES
using System;
using System.Collections.Generic;

namespace Intraverse.Common.GenericUIElement
{
    /// <summary>
    /// A static class to set a label for
    /// </summary>
    public static class LabelEnumMapper
    {
        private static Dictionary<Type, Dictionary<object, string>> globalMapping = new();

        /// <summary>
        /// Adds label for an enum.
        /// </summary>
        /// <typeparam name="TypeEnum"></typeparam>
        /// <param name="mapping"></param>
        public static void AddMapping<TypeEnum>(Dictionary<object, string> mapping) where TypeEnum : Enum
        {
            if (mapping is null)
            {
                UnityEngine.Debug.LogError($" {nameof(LabelEnumMapper)}.{nameof(AddMapping)} : mapping null.");
                return;
            }

            Type type = typeof(TypeEnum);

            if (globalMapping.ContainsKey(type))
            {
                return;
            }

            globalMapping[type] = mapping;
        }

        /// <summary>
        /// Removes a mapping added via <see cref="AddMapping{TypeEnum}(Dictionary{object, string})"/>.
        /// </summary>
        /// <typeparam name="TypeEnum"></typeparam>
        public static void RemoveMapping<TypeEnum>() where TypeEnum : Enum
        {
            Type type = typeof(TypeEnum);

            if (globalMapping.ContainsKey(type))
                globalMapping.Remove(type);
        }

        /// <summary>
        /// If exists return a label mapping for an enum.
        /// </summary>
        /// <typeparam name="TypeEnum"></typeparam>
        /// <returns></returns>
        public static Dictionary<object, string>? GetMapping(Type type)
        {
            if (!type.IsEnum)
            {
                UnityEngine.Debug.LogError($" {nameof(LabelEnumMapper)}.{nameof(GetMapping)} : type {type} must be an enum.");
                return null;
            }

            if (globalMapping.TryGetValue(type, out Dictionary<object, string> mapping))
                return mapping;

            return null;
        }

        /// <summary>
        /// Clears all mappings added.
        /// </summary>
        public static void ClearMapping()
        {
            globalMapping.Clear();
        }
    }
}
#endif