using Gfi.Utils.Json;
using System;
using System.Collections.Generic;
using System.Linq;
#if UNITY_EDITOR
using UnityEditor.UIElements;
#endif
using UnityEngine;
using UnityEngine.UIElements;

namespace DigitalTwinMaker
{
    /// <summary>
    /// This class allows developpers to add default components with configuration on <see cref="AbstractAssetPrefab"/>. 
    /// </summary>
    [Serializable]
    public class ComponentPreLoader : MonoBehaviour, IHasAttributes
    {
        [Tooltip("Object which is going to receive the component. (Must become an AbstractAsset once loaded.")]
        [SerializeField]
        public GameObject asset;

        public string componentAssembly;

        [Tooltip("Full class name of the component")]
        public string componentType;

        [Tooltip("Full class name of the message which sets component information.")]
        public string componentInformationType;

        public List<ComponentAttribute> attributes = new List<ComponentAttribute>();

        public void AddAttributes(ComponentAttribute attribute)
        {
            attributes.Add(attribute);
        }

        public List<ComponentAttribute> GetAttributes()
        {
            return attributes;
        }
    }

    #region Component Attributes

    /// <summary>
    /// This class stores the type and the data associated to a component attribute.
    /// </summary>
    [Serializable]
    public class ComponentAttribute : IHasAttributes
    {
        /// <summary>
        /// Name of the variable represented by this attribute in the <see cref="AbstractComponentMessage"/> message.
        /// </summary>
        public string attributeName;

        public ComponentAttributeType attributeType;

        public ComponentAttribute(ComponentAttributeType type)
        {
            attributeType = type;
        }

        /// <summary>
        /// Returns a VisualementElement to display the attribute.
        /// </summary>
        /// <returns></returns>
        public VisualElement GetVisualElement()
        {
            VisualElement elt;
            switch (attributeType)
            {
#if UNITY_EDITOR
                case ComponentAttributeType.Float:
                    elt = new FloatField { label = attributeName, value = f };
                    break;
                case ComponentAttributeType.Int:
                    elt = new IntegerField { label = attributeName, value = i };
                    break;
                case ComponentAttributeType.Enum:
                    elt = new EnumField { label = attributeName};
                    if (enumType != null && enumVal != null)
                    {
                        var type = Type.GetType(enumType + "," + enumAssembly);
                        if (type != null)
                            (elt as EnumField).Init(Enum.Parse(type, enumVal) as Enum);
                    }
                    break;
                case ComponentAttributeType.Vector2:
                    elt = new Vector2Field { label = attributeName, value = v2 };
                    break;
                case ComponentAttributeType.Vector3:
                    elt = new Vector3Field { label = attributeName, value = v3 };
                    break;
                case ComponentAttributeType.Vector4:
                    elt = new Vector4Field { label = attributeName, value = v4 };
                    break;
                case ComponentAttributeType.Color:
                    elt = new ColorField { label = attributeName, value = c };
                    break;
                case ComponentAttributeType.AbstractAsset:
                    elt = new ObjectField { label = attributeName, objectType = typeof(GameObject), value = go };
                    break;
#endif
                case ComponentAttributeType.Boolean:
                    elt = new Toggle { label = attributeName, value = b };
                    break;
                case ComponentAttributeType.String:
                    elt = new TextField { label = attributeName, value = s };
                    break;
                case ComponentAttributeType.SerializedData:
                    elt = new Foldout { text = attributeName };
                    elt.style.paddingLeft = 20;
                    break;
                default:
                    elt = new VisualElement();
                    break;
            }

            return elt;
        }

        /// <summary>
        /// Gets the value stored by the attribute.
        /// </summary>
        /// <param name="prefab">This parameter can be usefull if some keywords (<see cref="ComponentAttributeKeyword"/>) are used in a ComponentAttributeType.String attribute.
        /// <returns></returns>
        public object GetValue(AbstractAssetPrefab prefab)
        {
            return GetValueObject(prefab, this);
        }

        private object GetValueObject(AbstractAssetPrefab prefab, ComponentAttribute cAttr)
        {
            switch (cAttr.attributeType)
            {
                case ComponentAttributeType.Boolean:
                    return b;
                case ComponentAttributeType.Float:
                    return f;
                case ComponentAttributeType.Int:
                    return i;
                case ComponentAttributeType.Enum:
                    return Enum.Parse(Type.GetType(enumType + "," + enumAssembly), enumVal) as Enum;
                case ComponentAttributeType.String:
                    System.Text.RegularExpressions.MatchCollection matches = System.Text.RegularExpressions.Regex.Matches(s, ComponentAttributeKeyword.StartKeyword + ".*?" + ComponentAttributeKeyword.EndKeyword);
                    var keywordGroups = new List<string>();
                    foreach (object match in matches)
                        keywordGroups.Add(match.ToString());
                    foreach (string keywordGroup in keywordGroups)
                    {
                        string keywordGroupModified = keywordGroup;

                        try
                        {
                            keywordGroupModified = keywordGroupModified.Remove(0, ComponentAttributeKeyword.StartKeyword.Length);
                            keywordGroupModified = keywordGroupModified.Remove(keywordGroupModified.Length - ComponentAttributeKeyword.EndKeyword.Length, ComponentAttributeKeyword.EndKeyword.Length);
                            string[] keywords = System.Text.RegularExpressions.Regex.Split(keywordGroupModified, @"\s+").ToList().Where(str => str != string.Empty).ToArray();

                            string res = string.Empty;

                            foreach (string keyword in keywords)
                            {
                                switch (keyword)
                                {
                                    case ComponentAttributeKeyword.Instance:
                                        res += "(" + prefab.GetInstanceCount().ToString() + ")";
                                        break;
                                    default:
                                        Debug.LogError("Keyword " + keyword + " unkown");
                                        break;
                                }
                            }

                            s = s.Replace(keywordGroup, res);
                        }
                        catch (Exception e)
                        {
                            Debug.Log(e);
                        }

                    }
                    return s;
                case ComponentAttributeType.Vector2:
                    return v2;
                case ComponentAttributeType.Vector3:
                    return v3;
                case ComponentAttributeType.Vector4:
                    return v4;
                case ComponentAttributeType.Color:
                    return c;
                case ComponentAttributeType.AbstractAsset:
                    return go;
                case ComponentAttributeType.SerializedData:
                    try
                    {
                        var t = Type.GetType(type);
                        object value = Activator.CreateInstance(t);
                        foreach (ComponentAttribute attribute in subAttributes)
                        {
                            System.Reflection.FieldInfo field = t.GetField(attributeName);
                            field.SetValue(value, attribute.GetValue(prefab));
                        }
                        return value;
                    }
                    catch (Exception exception)
                    {
                        Debug.LogError("Impossible to create " + attributeName + " : " + exception);
                        return null;
                    }
                default:
                    Debug.Log("Attribute type " + cAttr.attributeType + " not supported");
                    return null;
            }
        }

        public override string ToString()
        {
            return attributeName + " is stored by a " + GetType();
        }

        #region Data

        public bool b;

        public float f;

        public int i;

        public string s;

        public SerializableVector2 v2 = new SerializableVector2();

        public SerializableVector3 v3 = new SerializableVector3();

        public SerializableVector4 v4 = new SerializableVector4();

        public SerializableColor c = new SerializableColor();

        public GameObject go;

        public string enumVal;
        public string enumType;
        public string enumAssembly;

        public string type;

        public List<ComponentAttribute> subAttributes = new List<ComponentAttribute>();
        public List<ComponentAttribute> GetAttributes()
        {
            return subAttributes;
        }

        public void AddAttributes(ComponentAttribute attribute)
        {
            subAttributes.Add(attribute);
        }

        #endregion

    }


    public static class ComponentAttributeName
    {
        public static Type Boolean = typeof(bool);
        public static Type Float = typeof(float);
        public static Type Double = typeof(double);
        public static Type Int = typeof(int);
        public static Type String = typeof(string);
        public static Type Vector2 = typeof(SerializableVector2);
        public static Type Vector3 = typeof(SerializableVector3);
        public static Type Vector4 = typeof(SerializableVector4);
        public static Type Quaternion = typeof(Quaternion);
        public static Type Color = typeof(SerializableColor);
        public static Type GameObject = typeof(GameObject);
        public static Type SerializableData = typeof(JsonEntity);
    }

    /// <summary>
    /// Keywords can be used in ComponentAttribute which stored string values to add some parameters.
    /// </summary>
    public static class ComponentAttributeKeyword
    {
        public const string StartKeyword = "{{";
        public const string EndKeyword = "}}";

        /// <summary>
        /// This keyword replace this word by the number of <see cref="AbstractAssetPrefab.GetInstanceCount"/>.
        /// </summary>
        public const string Instance = "instance";
    }

    public enum ComponentAttributeType
    {
        Boolean,
        Float,
        Int,
        Enum,
        String,
        Vector2,
        Vector3,
        Vector4,
        Color,
        AbstractAsset,
        SerializedData
    }

    /// <summary>
    /// This interface indicates that class which implements its store <see cref="ComponentAttribute"/>.
    /// </summary>
    public interface IHasAttributes
    {
        public List<ComponentAttribute> GetAttributes();

        public void AddAttributes(ComponentAttribute attribute);
    }

    #endregion
}