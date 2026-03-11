using Intraverse.Common.Serialization;
using System;

namespace Intraverse.GraphEditor.Common.Serializer
{
    [Obsolete("Deprecated feature : will be removed in 2.11. Use Intraverse.Common.Serializer.ObjectSerializer instead.")]
    public static class GraphObjectSerializer
    {
        /// <summary>
        /// Tries to convert <paramref name="serializedData"/> to <paramref name="typeStr"/>.
        /// </summary>
        /// <param name="typeStr"></param>
        /// <param name="serializedData"></param>
        /// <returns></returns>
        public static object TryDeserialize(string typeStr, string serializedData) => string.IsNullOrEmpty(typeStr)
                ? null
                : TryDeserialize(Type.GetType(typeStr), serializedData);

        /// <summary>
        /// Tries to convert <paramref name="serializedData"/> to <paramref name="type"/>.
        /// </summary>
        /// <param name="type"></param>
        /// <param name="serializedData"></param>
        /// <returns></returns>
        public static object TryDeserialize(Type type, string serializedData) => ObjectSerializer.Deserialize(type, serializedData);

        /// <summary>
        /// Tries to convert <paramref name="serializedData"/> to <paramref name="typeStr"/> and casts it to given type.
        /// </summary>
        /// <param name="anchor"></param>
        /// <param name="serializedData"></param>
        /// <returns></returns>
        public static T TryDeserialize<T>(string typeStr, string serializedData)
        {
            if (ObjectSerializer.Deserialize(Type.GetType(typeStr), serializedData) is T t)
                return t;
            else
                return default;
        }

        /// <summary>
        ///  Tries to deserialize <paramref name="serializedData"/> into T type.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="serializedData"></param>
        /// <returns></returns>
        public static T TryDeserialize<T>(string serializedData)
        {
            if (ObjectSerializer.Deserialize(typeof(T), serializedData) is T t)
                return t;
            else
                return default;
        }

        /// <summary>
        /// Tries to convert <paramref name="serializedData"/> to <paramref name="type"/> and casts it to given type.
        /// </summary>
        /// <param name="anchor"></param>
        /// <param name="serializedData"></param>
        /// <returns></returns>
        public static T TryDeserialize<T>(Type type, string serializedData)
        {
            if (ObjectSerializer.Deserialize(type, serializedData) is T t)
                return t;
            else
                return default;
        }

        /// <summary>
        /// Serializes basic node value types.
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public static string TrySerialize(object value)
        {
            return ObjectSerializer.Serialize(value);
        }
    }
}