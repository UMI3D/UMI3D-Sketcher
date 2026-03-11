# Node cheat sheet

## Node Lifecycle

![Node lifecycle](img/node-lifecylce.png)

## Graph Anchor Builder

`GraphAnchorBuilder` is a class to help you build `GraphAnchor`. You can create `GraphAnchorBuilder` by your own
but `AbstractNodeController` provides helper methods to create them : `CreateValueInAnchor`, `CreateValueOutAnchor`,
`CreateTriggerInAnchor` and `CreateTriggerOutAnchor`.

**Methods :**

- `Build()` : Create `GraphAnchor` from `GraphAnchorBuilder` settings.
- `ValueDisplayed()`: `GraphAnchor` created will have its current value displayed if its type is serializable.
- `ValueInteractable()`: `GraphAnchor` created will have its current value editable if its type is serializable.
Only work for input value anchor.
- `DefaultValue(object value)`: sets a default value for created `GraphAnchor`.
- `Tooltip(string tooltip)` : add a tooltip for `GraphAnchor` created.
- `Filter(string filter)` : add a filter for value choices proposed to user by the view. Check [InputFieldFactory](../reference/input-field-factory.md#filters) to get already existing filters.
- `OnTrigger(Action<GraphAnchor, object> callback)` : set a callback to execute when the anchor is activated.
**Warning :** using this method overrides default callback `(GraphAnchor anchor, object newValue) => anchor.Value = value;`.
- `CanLink(Func<GraphAnchor, GraphAnchor, bool?> canLink)` : set a callback to override the [default linking node rules](../reference/node-anchors-linking.md).
The given param *canLink* method will be called to state if a link can be created between this anchor and an other.
The link between two anchors will created according to both anchor *canLink* result and the default behavior. 
The behavior of the check can be summarized as follows:
    - when any or both result is false, the result is false.
    - when any result is true, the result is true.
    - when both results are null or neither called this method, [default rules](../reference/node-anchors-linking.md) are applied.
- `AddTag(string tag)` : add a tag to the anchor.
Tags modifies the display of an anchor. Accepted values are:
    - `Separator`, the separator tag add a line above this anchor. If both anchors on the same level have the separator tag, a full line is drawn.
    - `Hidden`, the hidden tag hide this anchor.
- `Separator()` : add a `Separator` tag to the anchor.
- `Hidden()` : add a `Hidden` tag to the anchor.

## AbstractNodeController fields

A list of class fields that can be interesting for your development : 

- `this.GraphController` : graph controller associated to the node. It has a `Context` field which is null on graph template
(graph created in in the asset explorer) and equals to the `AbstractAsset` which has the graph for graph instance.

## Node attributes

A list of attributes can be added to a node class :

- `NodeLabelAttribute` : defines a node name and its category in the contextual menu
- `NodeDocumentation` : adds information for the node in the node manual
- `DebugNodeAttribute`: defines that the node is only available when the Sketcher is run in debug mode (applicable only for Intraverse developers).
- `NodeFiltersAttribute`: defines filters for the node. By default, all nodes are available in the graph editor window, but on the remote graph window, only nodes with the filters `Intraverse.GraphEditor.Common.NodeFilters.CORE` or `Intraverse.GraphEditor.Implementation.IntraverseNodeFilters.REMOTE_GRAPH` are available.

## Other 
If you need to clean up some objects, you can override `AbstractNodeController.OnDelete()`.