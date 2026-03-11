using Newtonsoft.Json;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Intraverse.GraphEditor.Common.Serializer
{
    public static class GraphObjectSerializer
    {
        private static HashSet<GraphObjectSerializerModule> serializerModules = new();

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
        public static object TryDeserialize(Type type, string serializedData)
        {
            if (type is null)
                return null;

            if (type == typeof(Type))
                return Type.GetType(serializedData);

            try
            {
                if (typeof(IEnumerable).IsAssignableFrom(type) && type.IsGenericType)
                {
                    Type genericType = type.GetGenericArguments()[0];
                    IList list = GraphObjectConverter.CreateListFromType(genericType);

                    List<string> listOfSerializedObject = JsonConvert.DeserializeObject<List<string>>(serializedData);

                    if (listOfSerializedObject is null)
                        listOfSerializedObject = new();

                    foreach (string data in listOfSerializedObject)
                    {
                        list.Add(TryDeserialize(genericType, data));
                    }

                    return list;
                }
            }
            catch (JsonReaderException)
            {
                Debug.LogError($"Impossible to deserialize a list of {type} from {serializedData} ");
            }
            catch (Exception ex)
            {
                Debug.LogException(ex);
            }

            foreach (GraphObjectSerializerModule serializer in serializerModules)
            {
                if (serializer.CanHandle(type))
                {
                    return serializer.Deserialize(type, serializedData);
                }
            }

            return null;
        }

        /// <summary>
        /// Tries to convert <paramref name="serializedData"/> to <paramref name="typeStr"/> and casts it to given type.
        /// </summary>
        /// <param name="anchor"></param>
        /// <param name="serializedData"></param>
        /// <returns></returns>
        public static T TryDeserialize<T>(string typeStr, string serializedData)
        {
            object res = TryDeserialize(typeStr, serializedData);

            return res is T t ? t : default;
        }

        /// <summary>
        ///  Tries to deserialize <paramref name="serializedData"/> into T type.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="serializedData"></param>
        /// <returns></returns>
        public static T TryDeserialize<T>(string serializedData)
        {
            object res = TryDeserialize(typeof(T), serializedData);

            return res is T t ? t : default;
        }

        /// <summary>
        /// Tries to convert <paramref name="serializedData"/> to <paramref name="type"/> and casts it to given type.
        /// </summary>
        /// <param name="anchor"></param>
        /// <param name="serializedData"></param>
        /// <returns></returns>
        public static T TryDeserialize<T>(Type type, string serializedData)
        {
            object res = TryDeserialize(type, serializedData);

            return res is T t ? t : default;
        }

        /// <summary>
        /// Serializes basic node value types.
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public static string TrySerialize(object value)
        {
            if (value is Type type)
                return type.AssemblyQualifiedName;

            if (value is IEnumerable enumerable && value.GetType().IsGenericType)
            {
                List<string> result = new();

                foreach (object item in enumerable)
                {
                    result.Add(TrySerialize(item));
                }

                return JsonConvert.SerializeObject(result);
            }

            foreach (GraphObjectSerializerModule serializer in serializerModules)
            {
                if (serializer.CanHandle(value?.GetType()))
                {
                    return serializer.Serialize(value);
                }
            }

            return string.Empty;
        }

        /// <summary>
        /// Add a new module to serialize data.
        /// </summary>
        /// <param name="module"></param>
        public static void AddModule(GraphObjectSerializerModule module) => serializerModules.Add(module);

        /// <summary>
        /// Remove a serialization module.
        /// </summary>
        /// <param name="module"></param>
        public static void RemoveModule(GraphObjectSerializerModule module) => serializerModules.Remove(module);
    }

    /// <summary>
    /// Module to serialize
    /// </summary>
    public abstract class GraphObjectSerializerModule
    {
        /// <summary>
        /// Returns if the module can handle <paramref name="obj"/>.
        /// </summary>
        /// <param name="obj"></param>
        /// <returns></returns>
        public abstract bool CanHandle(Type type);

        public abstract string Serialize(object obj);

        public abstract object Deserialize(Type type, string serializedData);
    }

    [Serializable]
    public struct SerializableVector2
    {
        public float x;

        public float y;

        public static implicit operator SerializableVector2(Vector2 v)
        {
            return new SerializableVector2 { x = v.x, y = v.y };
        }

        public static implicit operator Vector2(SerializableVector2 v)
        {
            return new Vector2(v.x, v.y);
        }
    }

    [Serializable]
    public struct SerializableColor
    {
        public float r;

        public float g;

        public float b;

        public float a;

        public static implicit operator SerializableColor(Color v)
        {
            return new SerializableColor { r = v.r, g = v.g, b = v.b, a = v.a };
        }

        public static implicit operator Color(SerializableColor v)
        {
            return new Color(v.r, v.g, v.b, v.a);
        }
    }
}
