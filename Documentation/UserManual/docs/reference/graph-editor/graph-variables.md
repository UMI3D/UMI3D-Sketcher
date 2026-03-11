# Graph variables

Variables are mutable entities that store data of a specific type.
They can be created in the left-hand Graph Editor Inspector.

There are several types of variables:

- **Global variables**: These are created once and shared across all graphs.
- **Local variables**: A separate variable is created for each graph instance. They can only be read or written within the graph that owns them.
- **Inputs/Outputs**: A separate variable is created for each graph instance.
  - **Inputs**: These can only be read within the graph that owns them.
  - **Outputs**: These can only be written within the graph that owns them.
  - Outputs and outputs are useful for [subgraphs](../../how-to-guides/graph-editor/create-and-use-subgraphs.md) and [remote graphs](../../how-to-guides/graph-editor/create-and-use-remote-graph.md).

When a graph with inputs is added to a scene object, these inputs can be edited in the Component Graph Inspector. This allows you to customize the graph's behavior depending on the instance.

![Inputs editable in the inspector](img/graph-variables_inputs.jpg)
