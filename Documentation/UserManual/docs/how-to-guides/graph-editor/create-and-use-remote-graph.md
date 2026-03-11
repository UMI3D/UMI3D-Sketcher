# How to create a remote graph

Remote graphs are graph that are executed on the cloud. Their logic is ran remotely. Remote graphs can also be seen as [subgraphs](create-and-use-subgraphs.md) not ran locally.

## Create and upload a remote graph

In this example, we are going to create a remote graph, *RemoteAddition*, which adds two floats and returns the result. Using a remote graph for such a simple task is not particularly practical, but it serves the purpose of this example.

1. Create a new graph and select **Remote** type. The graph should have two nodes : and entry and an exit. It is required to start your custom logic after the entry and call the exit after it.
2. Add [input/output variables](../../reference/graph-editor/graph-variables.md) to add input parameters and results. Two float inputs *A* and *B* and a float *Result*.
3. Create a **Operation(Calculus)** node to add the two inputs et set the output variable value.

![Remote Addition graph](img/create-and-use-remote-graph_remote-graph.jpg)

4. Go back the Asset Explorer and right click on your graph > **Upload to portal** to upload it to the Intraverse Portal.

Note : if you upload a graph again,it will update its content (it won't create a new version).

![Upload remote graph](img/create-and-use-remote-graph_remote-upload.jpg)

## Execute a remote graph

1. Create a new project and a new graph (the type of the graph does not matter).
2. Open the contextual menu and wait a few seconds to allow it to pull the available remote graphs. In the "Remote Category," you should find our previously created graph, **RemoteAddition**. Add it to the graph.

![Execute the remote graph](img/create-and-use-remote-graph_remote-execute.jpg)

3. Open [the server settings](../../reference/server-settings.md) and check **Use Portal Proxy**.
4. Add the graph to a scene object and start the server. The number 13 should be displayed in the console!

Note: We need to check **Use Portal Proxy** to enable triggering the graph on the cloud. Additionally, we need to start the server, as the proxy authentication is only retrieved during the server startup.
