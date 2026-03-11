# How to create and use subgraphs ?

Subgraphs refer to graphs instantiated within other graphs. This means a new graph instance will be created for each graph instance that contains a subgraph, in contrast to [functions](../../reference/graph-editor/graph-functions.md) , which call existing graph instances.

Note : For graph A to be added to graph B of another [type](../../reference/graph-editor/graph-types.md) as a subgraph, type B must support at least all the nodes supported by type A.

## Create a sub graph template

Any graph can be used as a subgraph. The only difference is that its [inputs/outputs](../../reference/graph-editor/graph-variables.md) are not utilized for any inspector UI but rather to receive parameter inputs and return results.

Let's create a graph named *AdditionGraph* that adds two float values and returns their sum

1. Create a scripting graph.
2. Add [input/output variables](../../reference/graph-editor/graph-variables.md) to add input parameters and results. Two float inputs *A* and *B* and a float *Result*.
3. Create a **Operation(Calculus)** node to add the two inputs et set the output variable value. We use the **On Value Change** node to listen for every update and adjust the output accordingly.

Note: Trigger inputs and outputs can be created to simulate [functions](../../reference/graph-editor/graph-functions.md), although this is not recommended (functions were introduced after subgraphs).

![Example](img/create-and-use-subgraphs-subgraph.jpg)

## Create a sub graph

Create a new graph named Main and drag and drop the "+" button (located next to the AdditionGraph label in the right-hand inspector) into the graph to create a subgraph.

![Use a subgraph](img/create-and-use-subgraphs_use.jpg)

You can see that an instance of *AdditionGraph* has been created for this *Main* graph in the right-hand inspector.
