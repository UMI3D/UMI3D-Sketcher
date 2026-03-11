using Newtonsoft.Json;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;

namespace Intraverse.Common.Serialization
{
    public class ObjectSerializer
    {
        private static HashSet<ObjectSerializerModule> serializerModules = new();

        /// <summary>
        /// Serializes a value if possible, otherwise returns empty string.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="serializedValue"></param>
        public static void Serialize(object value, out string serializedValue)
        {
            if (value is Type type)
            {
                serializedValue = type.AssemblyQualifiedName;
                return;
            }

            if (value is IEnumerable enumerable && value.GetType().IsGenericType)
            {
                List<string> result = new();

                foreach (object item in enumerable)
                {
                    result.Add(Serialize(item));
                }

                serializedValue = JsonConvert.SerializeObject(result);

                return;
            }

            foreach (ObjectSerializerModule serializer in serializerModules)
            {
                if (serializer.CanHandle(value?.GetType()))
                {
                    serializer.Serialize(value, out serializedValue);
                    return;
                }
            }

            serializedValue = string.Empty;
            return;
        }

        /// <summary>
        /// Serializes a value if possible, otherwise returns empty string.
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public static string Serialize(object value)
        {
            Serialize(value, out string serializedValue);

            return serializedValue;
        }

        /// <summary>
        /// Tries to deserialize an object to type <paramref name="typeStr"/> from <paramref name="serializedValue"/>/
        /// If impossible, returns null.
        /// </summary>
        /// <param name="typeStr"></param>
        /// <param name="serializedValue"></param>
        /// <returns></returns>
        public static object Deserialize(string typeStr, string serializedValue)
        {
            Type type = Type.GetType(typeStr);

            if (type != null)
                return Deserialize(type, serializedValue);
#if UNITY_REFERENCES
            UnityEngine.Debug.LogError($"Impossible to deserialize, not type found for {type}");
#endif
            return null;
        }

        /// <summary>
        /// Tries to deserialize an object to type <paramref name="type"/> from <paramref name="serializedValue"/>/
        /// If impossible, returns null.
        /// </summary>
        /// <param name="typeStr"></param>
        /// <param name="serializedValue"></param>
        /// <returns></returns>
        public static object Deserialize(Type type, string serializedValue)
        {
            if (type == typeof(Type))
                return Type.GetType(serializedValue);

            try
            {
                if (typeof(IEnumerable).IsAssignableFrom(type) && type.IsGenericType)
                {
                    Type genericType = type.GetGenericArguments()[0];
                    IList list = CreateListFromType(genericType);

                    List<string> listOfSerializedObject = JsonConvert.DeserializeObject<List<string>>(serializedValue);
                    listOfSerializedObject ??= new();

                    foreach (string data in listOfSerializedObject)
                    {
                        list.Add(Deserialize(genericType, data));
                    }

                    return list;
                }
            }
            catch (JsonReaderException)
            {
#if UNITY_REFERENCES
                UnityEngine.Debug.LogError($"Impossible to deserialize a list of {type} from {serializedValue} ");
#endif
            }
            catch (Exception ex)
            {
#if UNITY_REFERENCES
                UnityEngine.Debug.LogException(ex);
#endif
            }

            foreach (ObjectSerializerModule serializer in serializerModules)
            {
                if (serializer.CanHandle(type))
                {
                    return serializer.Deserialize(type, serializedValue);
                }
            }

            return null;
        }

        private static IList CreateListFromType(Type type)
        {
            Type listGenericType = typeof(List<>);
            Type list = listGenericType.MakeGenericType(type);

            ConstructorInfo ci = list.GetConstructor(new Type[] { });

            return (IList)ci.Invoke(new object[] { });
        }

        /// <summary>
        /// Tries to deserialize an object to type T from <paramref name="serializedValue"/>/
        /// If impossible, returns null.
        /// </summary>
        /// <param name="typeStr"></param>
        /// <param name="serializedValue"></param>
        /// <returns></returns>
        public static T Deserialize<T>(string serializedValue)
        {
            object res = Deserialize(typeof(T), serializedValue);

            return res is T t ? t : default;
        }

        /// <summary>
        /// Add a new module to serialize data.
        /// </summary>
        /// <param name="module"></param>
        public static void AddModule(ObjectSerializerModule module)
        {
            foreach (ObjectSerializerModule m in serializerModules)
                if (m.GetType() == module.GetType())
                    return;

            serializerModules.Add(module);
        }

        /// <summary>
        /// Remove a serialization module.
        /// </summary>
        /// <param name="module"></param>
        public static void RemoveModule(ObjectSerializerModule module) => serializerModules.Remove(module);
    }

    /// <summary>
    /// Module to serialize
    /// </summary>
    public abstract class ObjectSerializerModule
    {
        /// <summary>
        /// Returns if the module can handle <paramref name="obj"/>.
        /// </summary>
        /// <param name="obj"></param>
        /// <returns></returns>
        public abstract bool CanHandle(Type type);

        public abstract void Serialize(object obj, out string res);

        public abstract object Deserialize(Type type, string serializedData);
    }
}
