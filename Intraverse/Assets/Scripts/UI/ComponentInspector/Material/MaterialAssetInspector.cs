using DigitalTwinMaker.MaterialAsset;
using System;


[AttributeUsage(AttributeTargets.All, AllowMultiple = true)]
public class MaterialAssetInspectorAttribute : Attribute
{
    public Type type { get; protected set; }

    public MaterialAssetInspectorAttribute(Type type)
    {
        this.type = type;
    }
}

public abstract class MaterialAssetInspector
{
    protected MaterialAssetInspector() { }

    /// <summary>
    /// Should Return A VisualElement that will be add in the MaterialEditor;
    /// </summary>
    public virtual UnityEngine.UIElements.VisualElement GetInspector() { return null; }

    public virtual void SetInspector(AbstractMaterialMessage message) { }

    public abstract AbstractMaterialMessage GetMessage();

    /// <summary>
    /// ClearVisualElement
    /// </summary>
    public virtual void Clear() { }

}
