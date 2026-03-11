# How to create and use variables

Variables are mutable entities that store data of a specific type.
There are several [types of variables](../../reference/graph-editor/graph-variables.md) with different scopes.

## Create variables

Variables can be created in the left-hand Graph Editor Inspector. Each variable has a name, a type, and a default value.

For instance, create a new graph and add a local variable named "count" of type int:

![Create variable](img/create-and-use-variables_create.jpg)

## Read and write variable values

To read a variable value, use the **Get Variable** node. To write a variable value, use the **Set Variable** node.

![Get and set variable](img/create-and-use-variables_get-set.jpg)
**Warning: These nodes only work when the graph is instantiated on a scene object. That’s why you need to attach this graph to an object and start the server to observe this behavior.**

Note : [How to debug variables](log-and-inspect-graph-values.md#inspect-variable-values).
