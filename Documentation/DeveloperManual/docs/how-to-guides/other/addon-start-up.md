# Addon StartUp

To run code when your addon is loaded or unloaded, or to notify when a node or component type has changed, you can create a class that implements `Intraverse.Addons.AddonStartUp` 
in your addon. You don't have to explicitly instantiate the class; the Intraverse Sketcher will handle it.
An addon can define multiple classes that implement this interface.

An instance of `IAddonStartUp` can be useful to:

- ensure backward compatibility by notifying when some component, node, or variable types have changed.
- add new variables or colors to the graph editor.
- [add new graph types](../nodes/custom-graph-types.md).
- other amazing things.

Example:


``` csharp
public class AddonStartUp : Intraverse.Addons.IAddonStartUp
{
    private class MyCustomType
    {
    }

    public void Start()
    {
        UnityEngine.Debug.Log("Addon Sample Started");
        GraphVariableElement.AddVariableType("My custom type", typeof(MyCustomType), "");
        GraphEditorColor.AddColorForType(typeof(MyCustomType), GraphEditorColor.objectColor);
    }

    public void Clean()
    {
        UnityEngine.Debug.Log("Addon Sample Destroyed");
        GraphVariableElement.RemoveVariableType("My custom type");
    }

    public IReadOnlyDictionary<string, Type> ConvertComponentTypes()
    {
        // Turns all ComponentWithAction into ComponentWithGizmo
        return new Dictionary<string, Type>()
        {
            { typeof(ComponentWithAction).ToString(), typeof(ComponentWithGizmo) }
        };
    }

    public IReadOnlyDictionary<string, Type> ConvertNodeTypes()
    {
        // Turns all LogicAndNode into MoveObjectNode
        return new Dictionary<string, Type>()
        {
            {typeof(LogicAndNode).AssemblyQualifiedName, typeof(MoveObjectNode) }
        };
    }

    public IReadOnlyDictionary<string, Type> ConvertVariableTypes()
    {
        // Turns all MyCustomType variables into object variables
        return new Dictionary<string, Type>()
        {
            {typeof(MyCustomType).AssemblyQualifiedName, typeof(object) }
        };
    }

    /// <summary>
    /// This methods is called after <see cref="ConvertNodeTypes"/>.
    /// </summary>
    /// <returns></returns>
    public IReadOnlyDictionary<Type, Action<IEnumerable<GraphAnchor>, IEnumerable<GraphAnchor>>> ConvertNodeData()
    {
        // Sets all MoveObjectNode position input to (1,2,3).
        return new Dictionary<Type, Action<IEnumerable<GraphAnchor>, IEnumerable<GraphAnchor>>>()
        {
            {
                typeof(MoveObjectNode),
                (inputs, outputs) => {
                    inputs.ElementAt(2).Data = ObjectSerializer.Serialize(new UnityEngine.Vector3(1, 2, 3));
                }
            }
        };
    }
}
```