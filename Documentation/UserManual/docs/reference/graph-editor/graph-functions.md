# Graph functions

Functions are components of a graph that can be executed multiple times, either within the same graph or from other graphs. They are invoked on an existing graph instance and help developers create more reusable behaviors while reducing the overall size of the graph.

Functions can accept input parameters (to customize their behavior) and produce multiple computed results. They can be called using the **Execute Function** node (if the function is defined within the same graph, it will execute for the same instance) or the **Execute External Function** node to run functions on a different graph or instance.

## Function definition

Functions begins with a **Start Function** node and finishes with an **End Function** node. **Both nodes are required to limit the scope of the function; without them, it will not work correctly.**

![Function example](img/graph-functions_examples.jpg)
*An example of a function named Addition which has 2 float inputs and a float result. When the function is called, it returns the result of A + B.*

Note: Only one method can be executed at a time on the same instance. Thus, if the addition method is called twice on the same graph, the second call will only be made once the first has finished.
