# How to create and use functions

[Functions](../../reference/graph-editor/graph-functions.md) are reusable parts of graph which can be called from its own or from other graphs.

## Create a function

Open the graph editor, create a scripting graph *FunctionOwnerGraph*, go to the left hand inspector to the *Functions* tab.
Click on *Add Function*, name it and defines its input parameters and results.
In this example, we create a function which adds two floats, so we create two inputs *A* and *B* and a *Result* output.

1. The function starts with a **Start Function** node.
2. A node **Operation-Addition** gets the two input values, add theme and update the *Result* output.
3. A message *Addition !* is logged when the function is called.
4. An **End Function**  indicates that the function ends at this point.

![Addition function](../../reference/graph-editor/img/graph-functions_examples.jpg)

## Execute the function

1. Adds the previous graph to a scene object *FunctionOwner*.
2. Create a new scripting graph named *FunctionCallerGraph*.
3. Create a **Get Graph Instance** node to get a *FunctionOwnerGraph* instance on the *FunctionOwner* object.
4. Create an **Execute External Function** node, link the retrieved *FunctionOwnerGraph* instance to the instance input, and specify that we want to run the *Addition* function (the function input) from a *FunctionOwnerGraph* graph (the graph type input).
5. Link the **Get Graph Instance** output trigger to the **Execute External Function** Start input trigger to call the function !

![How to execute a function](img/create-and-use-functions_execute.jpg)
