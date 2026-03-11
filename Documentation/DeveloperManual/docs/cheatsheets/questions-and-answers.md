# Questions and Answers

## Common mistakes

**When I set an anchor value for my custom node, the value is not saved. For instance, if I move my node afterward or close and reopen the graph, the value is reset. Why?**

A very common mistake—due to poor design, for which we apologize—is to override the `OnTrigger` callback of a `GraphAnchor` without assigning the `GraphAnchor.Value`.
More information [here](node-cheatsheet.md#graph-anchor-builder).
``` csharp
protected override void DefineInputsAndOutputs()
{
    this.InternalInputs = new List<GraphAnchor>()
    {
        CreateValueInAnchor("Password", typeof(string))
            .Tooltip("Define expected password")
            .OnTrigger(OnTrigger)
            .ValueInteractable()
            .Build(out this.passwordAnchorIn),
    };
}

private void OnTrigger(GraphAnchor anchor, object newValue)
{
    string str = GraphObjectConverter.TryConvert<string>(newValue).Trim().ToLowerCase();

    anchor.Value = newValue; // Don't forget this line !
}
``` 

**I defined a gizmo for my custom component, but the gizmo is not displayed. Why?**

Did you check that your component gizmo class follows the naming convention: [Name of your component class] + "ViewportGizmoDrawer"? For instance, the gizmo class for a component named *ComponentMoveObject* must be *ComponentMoveObjectViewportGizmoDrawer*. To improve the workflow, it's being considered to register the gizmo class with a class attribute in the future.
