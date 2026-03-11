# How to create an interaction

This section explains how to create an interaction that moves an object when a connected user interacts with it.

- Create a new project
- Add an *Intraverse assets/Objects/Room icosphere* to the scene and a *Intraverse assets/Primitives/cube*.

![Setup the scene](img/create-interaction_01.jpg)

- Open the graph editor and create a new scripting graph *MoveObject*
- Create a input variable named *TargetPosition* of type Vector3

![Setup input](img/create-interaction_02.jpg)

- After the **Start node**, create a **Create Interaction** node and a **Add Interaction To Object** node and link their trigger out/trigger in and their interaction input/output.

![Create the interaction](img/create-interaction_03.jpg)

- Add a **Set Position** node and a **Get Variable** node. Set the variable to get to *TargetPosition* and link the **Get Variable** output to the **Set Position** value input.
- Link the **Create Interaction** trigger output to the **Set Position** trigger in.

![Set interaction action](img/create-interaction_04.jpg)

- Create a **This node** and link it to the 3d object input of the **Add Interaction to Object** and **Set Position** nodes to make them use the object on which they were added to.

![Set 3D object](img/create-interaction_05.jpg)

- Add the graph to the cube (select the cube and drag and drop the graph from the asset explorer to the inspector) we created and set its target position to (0, 1, 0).

![Add graph](img/create-interaction_06.jpg)

- [Run the server](../../reference/server-settings.md) and enter it with an UMI3D browser: you can click on the cube and move it!
