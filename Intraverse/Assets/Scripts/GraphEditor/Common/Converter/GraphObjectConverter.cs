using Intraverse.GraphEditor.Common.Model;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace Intraverse.GraphEditor.Common
{
    public static class GraphObjectConverter
    {
        /// <summary>
        /// Returns if a <see cref="GraphLink"/> can be created between <paramref name="from"/> to <paramref name="to"/>.
        /// </summary>
        /// <param name="from"></param>
        /// <param name="to"></param>
        /// <returns></returns>
        public static bool CanCreateLink(GraphAnchor from, GraphAnchor to)
        {
            if (from is null || to is null)
                return false;

            bool? fromCanLInk = from.CanLink?.Invoke(from, to);
            bool? toCanLInk = to.CanLink?.Invoke(from, to);

            if (fromCanLInk.HasValue && !fromCanLInk.Value)
                return false;

            if (toCanLInk.HasValue && !toCanLInk.Value)
                return false;

            if ((fromCanLInk ?? false) || (toCanLInk ?? false))
                return true;

            bool compatibleType = (from.AnchorType == AnchorType.ValueOut && to.AnchorType == AnchorType.ValueIn) || (from.AnchorType == AnchorType.TriggerOut && to.AnchorType == AnchorType.TriggerIn);

            if (!compatibleType)
                return false;

            return AreTypesCompatible(from.Type, to.Type);
        }

        /// <summary>
        /// State if two type are compatible.
        /// <seealso cref="GraphObjectConverter.AreTypesCompatible(Type, Type)"/>
        /// </summary>
        /// <param name="typeA"></param>
        /// <param name="typeB"></param>
        /// <returns></returns>
        public static bool AreTypesCompatible(string typeA, string typeB)
        {
            Type fromType = Type.GetType(typeA), toType = Type.GetType(typeB);

            return AreTypesCompatible(fromType, toType);
        }

        /// <summary>
        /// State if two type are compatible.
        /// <seealso cref="GraphObjectConverter.AreTypesCompatible(string, string)"/>
        /// </summary>
        /// <param name="typeA"></param>
        /// <param name="typeB"></param>
        /// <returns></returns>
        public static bool AreTypesCompatible(Type typeA, Type typeB)
        {
            if (typeA is null || typeB is null)
                return false;

            if (typeA == typeB
                || typeA.IsSubclassOf(typeB)
                || (typeB.IsInterface && typeA.GetInterfaces().Contains(typeB)))
                return true;

            foreach (GraphObjectConverterModule module in modules)
            {
                if (module.CanHandle(typeA, typeB))
                    return true;
            }

            if ((typeA.IsEnum && typeB == typeof(int)) || (typeB.IsEnum && typeA == typeof(int)))
                return true;

            if (typeA.IsGenericType && typeof(IEnumerable).IsAssignableFrom(typeA))
            {
                if (TypeCompatible(typeA.GetGenericArguments()[0], typeB))
                    return true;
            }

            if (typeB.IsGenericType && typeof(IEnumerable).IsAssignableFrom(typeB))
            {
                if (TypeCompatible(typeA, typeB.GetGenericArguments()[0]))
                    return true;
            }

            return false;
        }

        /// <summary>
        /// Tries to convert <paramref name="value"/> to type T.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="value"></param>
        /// <returns></returns>
        public static T TryConvert<T>(object value)
        {
            if (value is null)
                return default;

            if (value is GraphAnchor)
                UnityEngine.Debug.LogWarning($"{nameof(GraphObjectConverter)} : you try to convert a {nameof(GraphAnchor)}, you may want to convert {nameof(GraphAnchor)}.{nameof(GraphAnchor.Value)} instead ?");

            Type expectedType = typeof(T), valueType = value.GetType();

            if (TypeCompatible(value.GetType(), expectedType))
                return (T)value;

            if (valueType.IsGenericType && typeof(IEnumerable).IsAssignableFrom(valueType))
            {
                if (TypeCompatible(valueType.GetGenericArguments()[0], expectedType))
                {
                    if (value is IEnumerable enumerable)
                    {
                        IEnumerator enumerator = enumerable.GetEnumerator();
                        return enumerator.MoveNext() ? enumerator.Current is T t ? t : default : default;
                    }
                }
            }

            if (expectedType.IsGenericType && typeof(IEnumerable).IsAssignableFrom(expectedType))
            {
                if (TypeCompatible(value.GetType(), expectedType.GetGenericArguments()[0]))
                {
                    IList res = CreateListFromType(expectedType.GetGenericArguments()[0]);
                    res.Add(value);

                    return (T)res;
                }
            }

            foreach (GraphObjectConverterModule module in modules)
            {
                if (module.CanHandle(valueType, expectedType))
                {
                    return (T)module.TryConvert(value);
                }
            }

            return default;

        }

        public static IList CreateListFromType(Type type)
        {
            Type listGenericType = typeof(List<>);
            Type list = listGenericType.MakeGenericType(type);

            ConstructorInfo ci = list.GetConstructor(new Type[] { });

            return (IList)ci.Invoke(new object[] { });
        }

        /// <summary>
        /// Add a module to auto convert some object.
        /// </summary>
        /// <param name="module"></param>
        public static void AddModule(GraphObjectConverterModule module) => modules.Add(module);

        /// <summary>
        /// Remove conversion module.
        /// </summary>
        /// <param name="module"></param>
        public static void RemoveModule(GraphObjectConverterModule module) => modules.Remove(module);

        private static HashSet<GraphObjectConverterModule> modules = new();

        #region Base Conversion Module

        public abstract class GraphObjectConverterModule
        {

            /// <summary>
            /// Returns true if this module can convert <paramref name="from"/> type to <paramref name="to"/> type.
            /// </summary>
            /// <param name="to"></param>
            /// <param name="value"></param>
            /// <returns></returns>
            public abstract bool CanHandle(Type from, Type to);

            public abstract object TryConvert(object value);
        }

        #endregion

        #region Helper

        private static bool TypeCompatible(Type from, Type to) => from == to || from.IsSubclassOf(to) || to.IsAssignableFrom(from);

        #endregion
    }
}