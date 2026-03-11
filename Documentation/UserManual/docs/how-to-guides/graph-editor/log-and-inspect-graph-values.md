# How to debug a graph ?

Unfortunately, it (always :/) happens that your graphs don't work the first time you write them. There are several ways to debug their behaviors.

## Inspect the execution flow

Create a graph, add it to an object, and start the server. You'll see in the **Project Grap**h tab of the Graph Editor that a new folder has appeared: **Runtime (graph instances)**. In this folder, you can find every graph instance created.

![Inspect graph instances](img/log-and-inspect-graph-values_instances.jpg)

In this example, the project has one graph, *MyBehavior*, which has been instantiated twice: on the objects *MyObject* and *Directional Light*.
If you click on one of these instances, you can see the execution flow. Triggered links have an animation:

![Inspect graph flows](img/log-and-inspect-graph-values_flow.jpg)
*There are two circles drawn on top of the two links to show that the Create Interaction Node has updated its interaction output value and is now triggering the Add Interaction To Object Node.*.

## Inspect variable values

When you inspect graph instances, you can hover over the value output of Get Variable nodes to display the current variable value.

![Inspect Get Variable node](img/log-and-inspect-graph-values_get-variable.jpg)
*myVar value is 10*

## Log

Adding messages printed to the console (logs) can be very useful for debugging an execution flow or variable values! Two nodes exist for this purpose: the **Flow Debug Log**  node and the **Debug Log** node. The first one prints messages each time it is triggered, while the second one does so each time its input is updated.

![Log nodes](img/log-and-inspect-graph-values_log-nodes.jpg)
