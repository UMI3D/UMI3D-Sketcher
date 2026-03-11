#if UNITY_EDITOR

using DigitalTwinMaker;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;

[CustomEditor(typeof(ComponentPreLoader))]
public class ComponentPreLoaderEditor : Editor
{
    public const string COMPONENT_PRELOADER_UI_ASSET_PATH = "Assets/Scripts/Components/ComponentPreLoader/Editor/ComponentPreLoaderEditor.uxml";
    public const string COMPONENT_PRELOADER_UI_ADDON_PATH = "Assets/Dependencies/UI/ComponentPreLoaderEditor.uxml";

    public const string COMPONENT_PRELOADER_STYLE_ASSET_PATH = "Assets/Scripts/Components/ComponentPreLoader/Editor/ComponentPreLoaderStyle.uss";
    public const string COMPONENT_PRELOADER_STYLE_ADDON_PATH = "Assets/Dependencies/UI/ComponentPreLoaderStyle.uss";

    #region Fields

    /// <summary>
    /// <see cref="ComponentPreLoader"/> instance which is edited.
    /// </summary>
    private ComponentPreLoader componentPreLoader;

    /// <summary>
    /// VisualElement root of the inspector
    /// </summary>
    private VisualElement root;

    /// <summary>
    /// Label which can be used to display errors to users.
    /// </summary>
    private Label errorMessage;

    /// <summary>
    /// List of attributes that <see cref="AbstractComponentMessage"/> have but which are not relevant to display to configure a component.
    /// </summary>
    private readonly List<string> paramsToHide = new() { "Id", "Dtype" };

    #endregion

    #region Methods

    public void OnEnable()
    {
        this.componentPreLoader = (ComponentPreLoader)this.target;

        this.root = new VisualElement();

        // Import UXML
        VisualTreeAsset visualTree = AssetDatabase.LoadAssetAtPath<VisualTreeAsset>(COMPONENT_PRELOADER_UI_ASSET_PATH);
        if (!visualTree)
            visualTree = AssetDatabase.LoadAssetAtPath<VisualTreeAsset>(COMPONENT_PRELOADER_UI_ADDON_PATH);

        VisualElement inspector = visualTree.Instantiate();
        this.root.Add(inspector);
        StyleSheet styleSheet = AssetDatabase.LoadAssetAtPath<StyleSheet>(COMPONENT_PRELOADER_STYLE_ASSET_PATH);
        if (!styleSheet)
            styleSheet = AssetDatabase.LoadAssetAtPath<StyleSheet>(COMPONENT_PRELOADER_STYLE_ADDON_PATH);

        this.root.styleSheets.Add(styleSheet);

        this.errorMessage = this.root.Q<Label>("errorMessage");
        Debug.Assert(this.errorMessage != null);
        this.errorMessage.text = string.Empty;
    }

    /// <summary>
    /// Displays custom inspector.
    /// </summary>
    /// <returns></returns>
    public override VisualElement CreateInspectorGUI()
    {
        Button searchBtn = this.root.Q<Button>("searchBtn");
        searchBtn.clickable.clicked += LoadInformationModel;

        ObjectField assetInput = this.root.Q<ObjectField>("assetInput");
        Debug.Assert(assetInput! != null);
        assetInput.value = this.componentPreLoader.asset;
        assetInput.RegisterValueChangedCallback(e =>
        {
            this.componentPreLoader.asset = e.newValue as GameObject;
            EditorUtility.SetDirty(this.componentPreLoader);
        });

        TextField componentAssemblyInput = this.root.Q<TextField>("componentAssemblyInput");
        Debug.Assert(componentAssemblyInput! != null);
        componentAssemblyInput.value = this.componentPreLoader.componentAssembly;
        componentAssemblyInput.RegisterValueChangedCallback(e =>
        {
            this.componentPreLoader.componentAssembly = e.newValue;
            EditorUtility.SetDirty(this.componentPreLoader);
        });

        TextField componentTypeInput = this.root.Q<TextField>("componentTypeInput");
        Debug.Assert(componentTypeInput! != null);
        componentTypeInput.value = this.componentPreLoader.componentType;
        componentTypeInput.RegisterValueChangedCallback(e =>
        {
            try
            {
                Activator.CreateInstance(this.componentPreLoader.componentAssembly, e.newValue).Unwrap().GetType();
                this.componentPreLoader.componentType = e.newValue;
                this.errorMessage.text = string.Empty;
            }
            catch
            {
                this.errorMessage.text = "Component data type not valid, no class exists with the name " + e.newValue;
                return;
            }

            EditorUtility.SetDirty(this.componentPreLoader);
        });

        TextField componentInformationTypeInput = this.root.Q<TextField>("componentInformationTypeInput");
        Debug.Assert(componentInformationTypeInput != null);
        componentInformationTypeInput.value = this.componentPreLoader.componentInformationType;
        componentInformationTypeInput.RegisterValueChangedCallback(e =>
        {
            this.componentPreLoader.componentInformationType = e.newValue;
            EditorUtility.SetDirty(this.componentPreLoader);
        });

        if (this.componentPreLoader.componentType != null && this.componentPreLoader.attributes.Count > 0)
        {
            VisualElement dataContainer = this.root.Q<VisualElement>("dataContainer");
            dataContainer.Clear();
            DisplayAttributes(this.componentPreLoader, dataContainer);
        }

        return this.root;
    }

    /// <summary>
    /// Searches for all fields which composed componentInformation class. Creates an attributes of each of them.
    /// </summary>
    private void LoadInformationModel()
    {
        VisualElement dataContainer = this.root.Q<VisualElement>("dataContainer");
        dataContainer.Clear();
        this.componentPreLoader.attributes.Clear();

        if (string.IsNullOrEmpty(this.componentPreLoader.componentInformationType))
        {
            this.errorMessage.text = "Please, fill component type field";
            return;
        }

        Type dataType;
        try
        {
            dataType = Activator.CreateInstance(this.componentPreLoader.componentAssembly, this.componentPreLoader.componentInformationType).Unwrap().GetType();
        }
        catch (Exception)
        {
            this.errorMessage.text = "Component information type not valid, no class exists with the name " + this.componentPreLoader.componentType;
            return;
        }

        this.errorMessage.text = string.Empty;

        if (dataType != null)
        {
            SetAttributes(this.componentPreLoader, dataType.GetFields());
            DisplayAttributes(this.componentPreLoader, this.root.Q<VisualElement>("dataContainer"));
        }
        else
        {
            this.errorMessage.text = "Component data type not valid, no class exists with the name " + this.componentPreLoader.componentType;
        }
    }

    /// <summary>
    /// Creates a <see cref="ComponentAttribute"/> for each field contained in <paramref name="info"/> which is not in <see cref="paramsToHide"/>.
    /// Adds them to <paramref name="container"/>.
    /// </summary>
    /// <param name="container"></param>
    /// <param name="info"></param>
    private void SetAttributes(IHasAttributes container, FieldInfo[] info)
    {
        foreach (FieldInfo param in info.Where(i => this.paramsToHide.Find(s => s == i.Name) == null))
        {
            ComponentAttribute attribute = null;

            Type t = param.FieldType;

            if (t == ComponentAttributeName.Boolean)
            {
                attribute = new ComponentAttribute(ComponentAttributeType.Boolean);
            }
            else if (t == ComponentAttributeName.Int)
            {
                attribute = new ComponentAttribute(ComponentAttributeType.Int);
            }
            else if (t == ComponentAttributeName.Double || t == ComponentAttributeName.Float)
            {
                attribute = new ComponentAttribute(ComponentAttributeType.Float);
            }
            else if (t == ComponentAttributeName.String)
            {
                attribute = new ComponentAttribute(ComponentAttributeType.String);
            }
            else if (t == ComponentAttributeName.Vector2)
            {
                attribute = new ComponentAttribute(ComponentAttributeType.Vector2);
            }
            else if (t == ComponentAttributeName.Vector3)
            {
                attribute = new ComponentAttribute(ComponentAttributeType.Vector3);
            }
            else if (t == ComponentAttributeName.Vector4 || t == ComponentAttributeName.Quaternion)
            {
                attribute = new ComponentAttribute(ComponentAttributeType.Vector4);
            }
            else if (t == ComponentAttributeName.Color)
            {
                attribute = new ComponentAttribute(ComponentAttributeType.Color);
            }
            else if (t == ComponentAttributeName.GameObject)
            {
                attribute = new ComponentAttribute(ComponentAttributeType.AbstractAsset);
            }
            else if (t.IsEnum)
            {
                attribute = new ComponentAttribute(ComponentAttributeType.Enum);
                foreach (Enum e in Enum.GetValues(t))
                {
                    attribute.enumVal = e.ToString();
                    attribute.enumType = t.ToString();
                    attribute.enumAssembly = Assembly.GetAssembly(t).FullName;
                    break;
                }
            }
            else if (t.IsSubclassOf(ComponentAttributeName.SerializableData))
            {
                attribute = new ComponentAttribute(ComponentAttributeType.SerializedData); ;
                attribute.type = t.ToString();
                SetAttributes(attribute, t.GetFields());
            }
            else
            {
                Debug.Log(t + " is not supported by this custom inspector");
            }

            if (attribute != null)
            {
                attribute.attributeName = param.Name;
                container.AddAttributes(attribute);
            }
        }
    }

    /// <summary>
    /// Displays all attributes stored by <paramref name="container"/> in <paramref name="parent"/>.
    /// </summary>
    /// <param name="container"></param>
    /// <param name="parent"></param>
    private void DisplayAttributes(IHasAttributes container, VisualElement parent)
    {
        var eltContainer = new VisualElement { name = container.GetType().ToString() };

        foreach (ComponentAttribute attribute in container.GetAttributes())
        {
            VisualElement elt = null;

            elt = attribute.GetVisualElement();
            Debug.Assert(elt != null);
            elt.name = attribute.attributeName;

            switch (attribute.attributeType)
            {
                case ComponentAttributeType.Boolean:
                    (elt as Toggle).RegisterValueChangedCallback(e => { attribute.b = e.newValue; EditorUtility.SetDirty(this.componentPreLoader); });
                    break;
                case ComponentAttributeType.Float:
                    (elt as FloatField).RegisterValueChangedCallback(e => { attribute.f = e.newValue; EditorUtility.SetDirty(this.componentPreLoader); });
                    break;
                case ComponentAttributeType.Int:
                    (elt as IntegerField).RegisterValueChangedCallback(e => { attribute.i = e.newValue; EditorUtility.SetDirty(this.componentPreLoader); });
                    break;
                case ComponentAttributeType.String:
                    (elt as TextField).RegisterValueChangedCallback(e => { attribute.s = e.newValue; EditorUtility.SetDirty(this.componentPreLoader); });
                    break;
                case ComponentAttributeType.Vector2:
                    (elt as Vector2Field).RegisterValueChangedCallback(e => { attribute.v2 = e.newValue; EditorUtility.SetDirty(this.componentPreLoader); });
                    break;
                case ComponentAttributeType.Vector3:
                    (elt as Vector3Field).RegisterValueChangedCallback(e => { attribute.v3 = e.newValue; EditorUtility.SetDirty(this.componentPreLoader); });
                    break;
                case ComponentAttributeType.Vector4:
                    (elt as Vector4Field).RegisterValueChangedCallback(e => { attribute.v4 = e.newValue; EditorUtility.SetDirty(this.componentPreLoader); });
                    break;
                case ComponentAttributeType.Color:
                    (elt as ColorField).RegisterValueChangedCallback(e => { attribute.c = e.newValue; EditorUtility.SetDirty(this.componentPreLoader); });
                    break;
                case ComponentAttributeType.AbstractAsset:
                    (elt as ObjectField).RegisterValueChangedCallback(e => { attribute.go = e.newValue as GameObject; EditorUtility.SetDirty(this.componentPreLoader); });
                    break;
                case ComponentAttributeType.Enum:
                    (elt as EnumField).RegisterValueChangedCallback(e => { attribute.enumVal = e.newValue.ToString(); EditorUtility.SetDirty(this.componentPreLoader); });
                    break;
                case ComponentAttributeType.SerializedData:
                    DisplayAttributes(attribute, elt);
                    break;
                default:
                    break;
            }

            eltContainer.Add(elt);
        }

        parent.Add(eltContainer);
    }

    #endregion
}

#endif