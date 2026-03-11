# Custom Graph Types

An addon can define new graph types that can be created by code :

```csharp
// Add a new type
Intraverse.GraphEditor.Common.GraphEditor.controller.AddGraphType(new()
{
    Label = "My Custom Type",
    Type = "CustomType",
    NodeFilters = new List<string>() { "Node.CustomFiler", NodeFilters.CORE },
    InitGraph = (g) =>
    {
        GraphVariable inVar = Intraverse.GraphEditor.Common.GraphEditor.controller.CreateVariable(g.Id, new GraphVariable()
        {
            Name = "In",
            GraphVariableType = GraphVariableType.Input,
            Type = typeof(TriggerType).AssemblyQualifiedName,
            Editable = false
        }, string.Empty);
        GraphNode getVariableNode = Intraverse.GraphEditor.Common.GraphEditor.controller.CreateNodes(g.Id, new List<string>() { typeof(GetVariableNode).AssemblyQualifiedName }, new List<Vector2>() { Vector2.zero }).First();
        Intraverse.GraphEditor.Common.GraphEditor.controller.SetNodeInputValue(g.Id, getVariableNode.Id, getVariableNode.Inputs[0].Id, ObjectSerializer.Serialize((g.Id, inVar.Id)));
    }
});

// Remove it
Intraverse.GraphEditor.Common.GraphEditor.controller.RemoveGraphType(CustomType);
```

- `Label` : defines the name of the graph type for the Sketcher users
- `Type` : the model type, i.e. `Graph.Type`
- `NodeFilters` : if not null or empty, defines which nodes are available in this type of graph (to define a filter on a node, check [here](../../cheatsheets/node-cheatsheet.md#node-attributes))
- `InitGraph` : An action to call when the graph is created. The example demonstrates how to automatically create a trigger input and a GetVariable node linked to this input when a graph of type CustomType is created