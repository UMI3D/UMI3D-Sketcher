#if UNITY_REFERENCES
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Intraverse.Common.GenericUIElement.CustomElement
{
    /// <summary>
    /// Represents an input field which can be filled with several values.
    /// </summary>
    /// <typeparam name="ValueType"></typeparam>
    public interface IMultiValueField<ValueType> : IMultiValueField
    {
        /// <summary>
        /// If <see cref="IsValueDefined"/> returns current value, otherwise an <see cref="UNKNOWN_VALUE_NUMBER_FIELD"/> or <see cref="UNKNOWN_VALUE_TEXT_FIELD"/> value.
        /// For composite field, only one component can be defined, for instance :
        /// Vector3 (14f,<see cref="UNKNOWN_VALUE_NUMBER_FIELD"/>, <see cref="UNKNOWN_VALUE_NUMBER_FIELD"/>). 
        /// </summary>
        public ValueType Value { get; }

        void SetValueWithoutNotify(ValueType values);

        /// <summary>
        /// Tries to set a value from <paramref name="values"/>. If not possible <see cref="IsValueDefined"/> is set to false.
        /// </summary>
        /// <param name="values"></param>
        void SetValueWithoutNotify(IEnumerable<ValueType> values);
    }

    public interface IMultiValueField
    {
        public const string UNKNOWN_VALUE_LABEL = "---";

        public const float UNKNOWN_VALUE_NUMBER_FIELD = float.PositiveInfinity;

        public const string UNKNOWN_VALUE_TEXT_FIELD = "---";

        /// <summary>
        /// Returns true if value if defined or at least for composite fields, one component is defined.
        /// </summary>
        public bool IsValueDefined { get; }

        /// <summary>
        /// For multi component fields (such as <see cref="GenericVector2Field"/>), only some components can be defined.
        /// For instance, if you fill its value with (2, 0) and (4, 9) -> (---, ---) will be displayed. If a user sets the first component with a value of 10,
        /// the new input value will be (10, UNKNOWN_VALUE_NUMBER_FIELD). You can use this method to convert (10, UNKNOWN_VALUE_NUMBER_FIELD) to (10, 0) or (10, 0)
        /// depending on <paramref name="oldValue"/>.
        /// </summary>
        /// <param name="type"></param>
        /// <param name="newValue"></param>
        /// <param name="oldValue"></param>
        /// <returns></returns>
        public static object GetVectorValue(Type type, object newValue, object oldValue)
        {
            try
            {
                switch (type)
                {
                    case Type _ when type == typeof(Vector2):

                        if (newValue is Vector2 newVec2 && oldValue is Vector2 oldVec2)
                        {
                            if (newVec2.x == UNKNOWN_VALUE_NUMBER_FIELD)
                                newVec2.x = oldVec2.x;

                            if (newVec2.y == UNKNOWN_VALUE_NUMBER_FIELD)
                                newVec2.y = oldVec2.y;

                            return newVec2;
                        }

                        break;
                    case Type _ when type == typeof(Vector3):

                        if (newValue is Vector3 newVec3 && oldValue is Vector3 oldVec3)
                        {
                            if (newVec3.x == UNKNOWN_VALUE_NUMBER_FIELD)
                                newVec3.x = oldVec3.x;

                            if (newVec3.y == UNKNOWN_VALUE_NUMBER_FIELD)
                                newVec3.y = oldVec3.y;

                            if (newVec3.z == UNKNOWN_VALUE_NUMBER_FIELD)
                                newVec3.z = oldVec3.z;

                            return newVec3;
                        }

                        break;
                    case Type _ when type == typeof(Vector4):

                        if (newValue is Vector4 newVec4 && oldValue is Vector4 oldVec4)
                        {
                            if (newVec4.x == UNKNOWN_VALUE_NUMBER_FIELD)
                                newVec4.x = oldVec4.x;

                            if (newVec4.y == UNKNOWN_VALUE_NUMBER_FIELD)
                                newVec4.y = oldVec4.y;

                            if (newVec4.z == UNKNOWN_VALUE_NUMBER_FIELD)
                                newVec4.z = oldVec4.z;

                            if (newVec4.w == UNKNOWN_VALUE_NUMBER_FIELD)
                                newVec4.w = oldVec4.w;

                            return newVec4;
                        }

                        break;

                    case Type _ when type == typeof(Quaternion):

                        if (newValue is Vector3 newAngle && oldValue is Quaternion oldAngle)
                        {
                            Vector3 oldEulerAngle = oldAngle.eulerAngles;

                            if (newAngle.x == UNKNOWN_VALUE_NUMBER_FIELD)
                                newAngle.x = oldEulerAngle.x;

                            if (newAngle.y == UNKNOWN_VALUE_NUMBER_FIELD)
                                newAngle.y = oldEulerAngle.y;

                            if (newAngle.z == UNKNOWN_VALUE_NUMBER_FIELD)
                                newAngle.z = oldEulerAngle.z;

                            return Quaternion.Euler(newAngle);
                        }

                        break;
                }
            }
            catch (Exception ex)
            {
                Debug.LogException(ex);
            }

            return newValue;
        }

        public static bool IsVectorValue(string type)
        {
            switch (type)
            {
                case string _ when type == typeof(Vector2).AssemblyQualifiedName:
                case string _ when type == typeof(Vector3).AssemblyQualifiedName:
                case string _ when type == typeof(Vector4).AssemblyQualifiedName:
                case string _ when type == typeof(Quaternion).AssemblyQualifiedName:
                    return true;
                default:
                    return false;
            }
        }
    }

    public class NullValuesException : System.Exception
    {
        public NullValuesException() : base("Values collection cannot be null")
        {

        }
    }
}
#endif