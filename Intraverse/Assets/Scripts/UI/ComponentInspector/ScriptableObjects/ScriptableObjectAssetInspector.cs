using DigitalTwinMaker.ScriptableObjectAsset;
using System;


[AttributeUsage(AttributeTargets.All, AllowMultiple = true)]
public class ScriptableObjectAssetInspectorAttribute: Attribute
{
    public Type type { get; protected set; }

    public ScriptableObjectAssetInspectorAttribute(Type type)
    {
        this.type = type;
    }
}

public abstract class ScriptableObjectAssetInspector
{
    protected ScriptableObjectAssetInspector() { }

    /// <summary>
    /// Should Return A VisualElement that will be add in the ScriptableObjectEditor;
    /// </summary>
    public virtual UnityEngine.UIElements.VisualElement GetInspector() { return null; }

    public virtual void SetInspector(AbstractScriptableObjectMessage message) { }

    public abstract AbstractScriptableObjectMessage GetMessage();

    /// <summary>
    /// ClearVisualElement
    /// </summary>
    public virtual void Clear() { }

}
