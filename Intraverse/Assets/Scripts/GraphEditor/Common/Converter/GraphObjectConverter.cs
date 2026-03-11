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

            return AreTypesCompatible(from.Type, to.Type, true);
        }

        /// <summary>
        /// State if two type are compatible.
        /// <seealso cref="GraphObjectConverter.AreTypesCompatible(Type, Type)"/>
        /// </summary>
        /// <param name="typeA"></param>
        /// <param name="typeB"></param>
        /// <param name="testList">Should List[A] match with B, A match with List[B], and List[A] match with List[B] when A is compatible with B</param>
        /// <returns></returns>
        public static bool AreTypesCompatible(string typeA, string typeB, bool testList = true)
        {
            Type fromType = Type.GetType(typeA), toType = Type.GetType(typeB);

            return AreTypesCompatible(fromType, toType, testList);
        }

        /// <summary>
        /// State if two type are compatible.
        /// <seealso cref="GraphObjectConverter.AreTypesCompatible(string, string)"/>
        /// </summary>
        /// <param name="fromType"></param>
        /// <param name="toType"></param>
        /// <param name="testList">Should List[A] match with B, A match with List[B], and List[A] match with List[B] when A is compatible with B</param>
        /// <returns></returns>
        public static bool AreTypesCompatible(Type fromType, Type toType, bool testList)
        {
            if (fromType is null || toType is null)
                return false;

            if (TypeCompatible(fromType, toType))
                return true;

            foreach (GraphObjectConverterModule module in modules)
            {
                if (module.CanHandle(fromType, toType))
                    return true;
            }

            if ((fromType.IsEnum && toType == typeof(int)) || (toType.IsEnum && fromType == typeof(int)))
                return true;

            if (!testList)
                return false;

            bool typeAGenericAndEnumerable = fromType.IsGenericType && typeof(IEnumerable).IsAssignableFrom(fromType),
                typeBGenericAndEnumerable = toType.IsGenericType && typeof(IEnumerable).IsAssignableFrom(toType);

            if (typeAGenericAndEnumerable && typeBGenericAndEnumerable)
            {
                return AreTypesCompatible(fromType.GetGenericArguments()[0], toType.GetGenericArguments()[0], false);
            }

            if (typeAGenericAndEnumerable)
            {
                if (AreTypesCompatible(fromType.GetGenericArguments()[0], toType, false))
                    return true;
            }

            if (typeBGenericAndEnumerable)
            {
                if (AreTypesCompatible(fromType, toType.GetGenericArguments()[0], false))
                    return true;
            }

            return false;
        }

        public static object TryConvertFromType(Type type, object value)
        {
            if (type == null)
                return value;

            try
            {

                MethodInfo methodDefinition = typeof(GraphObjectConverter).GetMethod(nameof(TryConvert));
                MethodInfo method = methodDefinition.MakeGenericMethod(type);

                return method.Invoke(value, new object[] { value });
            }
            catch (Exception ex)
            {
#if UNITY_REFERENCES
                UnityEngine.Debug.LogException(ex);
#endif
                return value;
            }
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

#if UNITY_REFERENCES
            if (value is GraphAnchor)
                UnityEngine.Debug.LogWarning($"{nameof(GraphObjectConverter)} : you try to convert a {nameof(GraphAnchor)}, you may want to convert {nameof(GraphAnchor)}.{nameof(GraphAnchor.Value)} instead ?");
#endif

            Type expectedType = typeof(T), valueType = value.GetType();

            //Nota Bene : TypeCompatible(IEnumerable<A>, IEnumerable<B>) return TypeCompatible(A, B)
            if (TypeCompatible(valueType, expectedType))
                return (T)value;

            bool valueTypeGenericAndEnumerable = valueType.IsGenericType && typeof(IEnumerable).IsAssignableFrom(valueType),
                expectedTypeGenericAndEnumerable = expectedType.IsGenericType && typeof(IEnumerable).IsAssignableFrom(expectedType);

            if (valueTypeGenericAndEnumerable && expectedTypeGenericAndEnumerable)
            {
                foreach (GraphObjectConverterModule module in modules)
                {
                    //TypeCompatible is handle before
                    if (module.CanHandle(valueType.GetGenericArguments()[0], expectedType.GetGenericArguments()[0]))
                    {
                        if (value is IEnumerable enumerable)
                        {
                            IList res = CreateListFromType(expectedType.GetGenericArguments()[0]);
                            foreach (object e in enumerable)
                                res.Add(module.TryConvert(e));

                            return (T)res;
                        }
                    }
                }
            }

            if (valueTypeGenericAndEnumerable)
            {
                if (TypeCompatible(valueType.GetGenericArguments()[0], expectedType))
                {
                    if (value is IEnumerable enumerable)
                    {
                        IEnumerator enumerator = enumerable.GetEnumerator();
                        return enumerator.MoveNext() ? enumerator.Current is T t ? t : default : default;
                    }
                }

                foreach (GraphObjectConverterModule module in modules)
                {
                    if (module.CanHandle(valueType.GetGenericArguments()[0], expectedType))
                        if (value is IEnumerable enumerable)
                        {
                            IEnumerator enumerator = enumerable.GetEnumerator();
                            return enumerator.MoveNext() ? module.TryConvert(enumerator.Current) is T t ? t : default : default;
                        }
                }
            }

            if (expectedTypeGenericAndEnumerable)
            {
                if (TypeCompatible(valueType, expectedType.GetGenericArguments()[0]))
                {
                    IList res = CreateListFromType(expectedType.GetGenericArguments()[0]);
                    res.Add(value);

                    return (T)res;
                }

                foreach (GraphObjectConverterModule module in modules)
                {
                    if (module.CanHandle(valueType, expectedType.GetGenericArguments()[0]))
                    {
                        IList res = CreateListFromType(expectedType.GetGenericArguments()[0]);
                        res.Add(module.TryConvert(value));

                        return (T)res;
                    }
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

        public static Type CreateListTypeFromType(Type type)
        {
            Type listGenericType = typeof(List<>);
            return listGenericType.MakeGenericType(type);
        }

        public static Type CreateIEnumerableTypeFromType(Type type)
        {
            Type listGenericType = typeof(IEnumerable<>);
            return listGenericType.MakeGenericType(type);
        }

        public static IList CreateListFromType(Type type)
        {
            Type list = CreateListTypeFromType(type);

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

        private static bool TypeCompatible(Type from, Type to) =>
            from == to
            || from.IsSubclassOf(to)
            || to.IsAssignableFrom(from)
            || (to.IsInterface && from.GetInterfaces().Contains(to));

        #endregion
    }
}