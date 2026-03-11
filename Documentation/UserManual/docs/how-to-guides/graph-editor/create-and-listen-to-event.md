# How to create an event ?

An event is a global entity that can be raised and listened to by graphs. An event can have parameters.

## Create an event

Open the Graph Editor and the **Events** tab in the left-hand inspector.
Create a new event and add a string parameter.

![Create event](img/create-and-listen-events_create.jpg)

## Raise and listen to an event

To raise an event, use the **Send Event** node. To listen to it, use the **Received Event** node :

![Raise and listen to events](img/create-and-listen-events_raise.jpg)

**Warning: These nodes only work when the graph is instantiated on a scene object. That’s why you need to attach this graph to an object and start the server to observe this behavior.**

Note: This example is very simple, but in real use cases, the **Send Event** and **Received Event** nodes are usually not in the same graph.
