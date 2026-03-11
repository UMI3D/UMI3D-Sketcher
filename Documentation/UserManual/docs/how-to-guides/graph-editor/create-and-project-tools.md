# How to create and project/unproject tools

Tools are a list of interactions available without the need to point at an object. These interactions become accessible when the tool is **projected** onto a user and are removed when the tool is **unprojected** from the user.

## Example

![Tool example](img/create-and-project-tools_example01.jpg)

At the start of the server, this graph will:

1. Create a tool called *Tool*.
2. Add a *Do* interaction to the tool that logs a message.
3. Add a *Remove interaction* to the tool that unprojects it from the user who activates it.

To project the tool onto a user, simply use the **Project tool** node.

![Project Tool example](img/create-and-project-tools_example02.jpg)
*This example creates an interactable object that projects a tool onto a user when the user interacts with the object.*
