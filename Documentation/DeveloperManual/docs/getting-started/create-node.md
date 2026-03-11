# Create a node

A node is a unit that can be utilized in the Intraverse graph editor. Contrary to components, nodes typically embody less logic
to maintain as much generality as possible. The goal is to ensure their versatility, although there are no technical restrictions
preventing the creation of an intricate node. Nodes execute their logic through inputs and outputs known as anchors, which can be
of two distinct types :

- *Trigger* : an anchor of type trigger can be used to trigger a node execution, it does not receive any data. These anchors
These anchors are represented by an arrow-shaped icon.
- *Value* : an anchor of type value can be used to pass an object to a node.
These anchors are represented by a round icon.

A node does not need to have trigger and vale anchors, it can have only trigger anchors for instance.

![Set Position Node example](img/set-position-node.png)

*Set Position is node with six inputs (one trigger and five values) and one output (one trigger).*

## Define a node 

In this example, we will establish a straightforward node, known as a padlock node. This node will have three inputs:

- a *try to unlock* input (trigger)
- an *expected password* input (value:string)
- a *user attempt* input (value:string)

and two outputs :

- a trigger activated when the user attempt and the expected password match
- a trigger activated when the user attempt and the expected password do not match

In your *[Addon name]/Scripts/*, folder create a new C# script named *PadlockNode*.
Make it inherit from `Intraverse.GraphEditor.Controller.Node.AbstractNodeController`.
Add a class attribute `NodeLabel`to define your node name and its category.

``` csharp
using Intraverse.GraphEditor.Common.Model;
using Intraverse.GraphEditor.Controller;
using Intraverse.GraphEditor.Controller.Node;
using System.Collections.Generic;

[NodeLabel("Addons/Demo/Padlock")]
public class PadlockNode : AbstractNodeController
{
    public PadlockNode(IGraphController controller) : base(controller)
    {
    }

    protected override void DefineInputsAndOutputs()
    {
        this.InternalInputs = new List<GraphAnchor>();
        this.InternalOutputs = new List<GraphAnchor>();
    }
}
```

> *Even if you nodes haven't any inputs or outputs, don't forget to initialize `this.InternalInputs` or `this.InternalOutputs` with an empty list.*

While it's not mandatory, it's considered good practice to add a tooltip to the node. Since this node is associated with a string operation,
we can also color it with the color typically associated with strings in the graph editor.

``` csharp
using Intraverse.GraphEditor.Common;
...
protected override void DefineNode()
{
    this.Node.Tooltip = "This node checks if a password is correct";
    this.Node.Color = GraphEditorColor.stringColor;
}
...
```

## Define inputs and outputs

To define anchors, `AbstractNodeController` provide four helpers depending on the type of anchor you want to create :

- `CreateValueInAnchor(string name, Type type)`
- `CreateValueOutAnchor(string name, Type type)`
- `CreateTriggerInAnchor(string name)`
- `CreateTriggerOutAnchor(string name)`

These methods don't actually return a `GraphAnchor` but a `GraphAnchorBuilder` which enables us to configure the anchor before building it.
To get a `GraphAnchor`, we just need to call `GraphAnchorBuilder.Build()`.

Let's define our five anchors :

``` csharp
private GraphAnchor passwordAnchorIn, passwordAttemptAnchorIn,
    onSuccessAnchorOut, onFailAnchorOut;
...
protected override void DefineInputsAndOutputs()
{
    this.InternalInputs = new List<GraphAnchor>()
    {
        CreateTriggerInAnchor(string.Empty)
            .Build(),
        CreateValueInAnchor("Password", typeof(string))
            .Tooltip("Define expected password")
            .ValueInteractable()
            .Build(out this.passwordAnchorIn),
        CreateValueInAnchor("Password attempt", typeof(string))
            .ValueInteractable()
            .Build(out this.passwordAttemptAnchorIn)
    };

    this.InternalOutputs = new List<GraphAnchor>()
    {
        CreateTriggerOutAnchor("On Success")
            .Tooltip("Trigger when password attempt matches password")
            .Build(out this.onSuccessAnchorOut),
        CreateTriggerOutAnchor("On Fail")
            .Tooltip("Trigger when password attempt do not match password")
            .Build(out this.onFailAnchorOut)
        };
    }
}
```

We used `GraphAnchorBuilder.Tooltip()` to define a tooltip when Sketcher users hover over the anchors 
and `GraphAnchorBuilder.ValueInteractable` to specify that users will by able to directly input a value into the node.
More information about possible configurations with `GraphAnchorBuilder` [here](../cheatsheets/node-cheatsheet.md#graph-anchor-builder).
Currently, our node doesn't perform any actions, but we can still build the addon to see the result! After building it,
open Sketcher, import the addon, navigate to the graph editor, create a new graph, open the contextual menu with a right-click,
and select  *Addons > Demo > Padlock* to create our node !

![Padlock node correctly defined !](img/padlock-node.png)

>* To displayed and save, types of value anchors must be serializable.
A list of all types supported by Intraverse SDK can be found [here](../reference/serialization.md).*

## Define the node logic

To assign a task when our trigger input is activated, we can set up an *on trigger* callback when creating the anchor, as shown below:

``` csharp
protected override void DefineInputsAndOutputs()
{
    this.InternalInputs = new List<GraphAnchor>()
    {
        CreateTriggerInAnchor(string.Empty)
            .Build(),
        CreateValueInAnchor("Password", typeof(string))
            .Tooltip("Define expected password")
            .ValueInteractable()
            .Build(out this.passwordAnchorIn),
        CreateValueInAnchor("Password attempt", typeof(string))
            .ValueInteractable()
            .Build(out this.passwordAttemptAnchorIn)
    };
    ...
}

private void OnTrigger(GraphAnchor anchor, object newValue)
{

}
``` 

An *on trigger* callback specifies the action to be taken when a new value is sent to the anchor.
For trigger anchors, the new value is always null, indicating that the anchor has been activated.
The *on trigger* callback includes a `GraphAnchor` parameter, which is the anchor being notified.
This allows you to use the same *on trigger* callback for different anchors.

We can now implement the logic inside this method :

``` csharp
private void OnTrigger(GraphAnchor anchor, object newValue)
{
    string password = this.passwordAnchorIn.TryConvertValue<string>();
    string passwordAttempt = this.passwordAttemptAnchorIn.TryConvertValue<string>();

    if (password == passwordAttempt)
        this.onSuccessAnchorOut.TriggerObservers();
    else
        this.onFailAnchorOut.TriggerObservers();
}
``` 

First, we retrieve the current values of `this.passwordAnchorIn` and `this.passwordAttemptAnchorIn`.
While it's possible to directly compare `this.passwordAnchorIn.Value` and `this.passwordAttemptAnchorIn.Value`,
it's generally better to use `GraphAnchor.TryConvertValue<ExpectedType>`. This method can convert the current
value stored by the anchor to the expected type.
For example, if your anchor receives a list of strings and you expect a single string, the method will
automatically select the first entry from the list. Conversely, if you expect a list of strings and a
single string is passed, the method will automatically create a list from that string.

In essence, `GraphAnchor.TryConvertValue<ExpectedType>` is a helper that allows you to write
`string password = this.passwordAnchorIn.TryConvertValue<string>()`; instead of
`string password = GraphObjectConverter.TryConvert<string>(this.passwordAnchorIn.Value)`.


For more information about auto conversion made by `GraphObjectConverter` check [this](../reference/graph-object-converter.md).
Once we have the current values, we can simply compare them and trigger the correct outputs !

The final node :

``` csharp
using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Common.Model;
using Intraverse.GraphEditor.Controller;
using Intraverse.GraphEditor.Controller.Node;
using System.Collections.Generic;

[NodeLabel("Addons/Demo/Padlock")]
public class PadlockNode : AbstractNodeController
{
    private GraphAnchor passwordAnchorIn, passwordAttemptAnchorIn,
        onSuccessAnchorOut, onFailAnchorOut;

    public PadlockNode(IGraphController controller) : base(controller)
    {
    }

    protected override void DefineNode()
    {
        this.Node.Tooltip = "This node checks if a password is correct";
        this.Node.Color = GraphEditorColor.stringColor;
    }

    protected override void DefineInputsAndOutputs()
    {
        this.InternalInputs = new List<GraphAnchor>()
        {
            CreateTriggerInAnchor(string.Empty)
                .OnTrigger(OnTrigger)
                .Build(),
            CreateValueInAnchor("Password", typeof(string))
                .Tooltip("Define expected password")
                .ValueInteractable()
                .Build(out this.passwordAnchorIn),
            CreateValueInAnchor("Password attempt", typeof(string))
                .ValueInteractable()
                .Build(out this.passwordAttemptAnchorIn)
        };

        this.InternalOutputs = new List<GraphAnchor>()
        {
            CreateTriggerOutAnchor("On Success")
                .Tooltip("Trigger when password attempt matches password")
                .Build(out this.onSuccessAnchorOut),
            CreateTriggerOutAnchor("On Fail")
                .Tooltip("Trigger when password attempt do not match password")
                .Build(out this.onFailAnchorOut)
        };
    }

    private void OnTrigger(GraphAnchor anchor, object newValue)
    {
        string password = this.passwordAnchorIn.TryConvertValue<string>();
        string passwordAttempt = this.passwordAttemptAnchorIn.TryConvertValue<string>();

        if (password == passwordAttempt)
            this.onSuccessAnchorOut.TriggerObservers();
        else
            this.onFailAnchorOut.TriggerObservers();
    }
}
``` 

Let's build the addon again to test it !

![Setup with correct password](img/padlock-test-correct-password.PNG)
In this case we enter the correct password so "Password correct" is displayed in the console !

![Setup with wrong password](img/padlock-test-wrong-password.PNG)
In this case we enter the wrong password so "Wrong password" is displayed in the console !

## Additional information

In this example, we define an on trigger callback for a trigger anchor. This is also possible for value anchors. 
It could be useful if you want to validate the data entered by users each time they set a new value (and not only when a trigger anchor is activated).
 It could also be necessary if your node doesn't have any trigger inputs and the logic needs to be executed each time a value is set.

However you must be aware that using `GraphAnchorBuilder.OnTrigger(Action<GraphAnchor, object> callback)` overrides the default callback
which is `(GraphAnchor anchor, object newValue) => anchor.Value = newValue;`.

It means that you should not forget to assign `GraphAnchor.Value` if you define an on trigger callback for a value anchor.
For instance, we first convert `newValue` to an string and then trim and lower it :

``` csharp
CreateValueInAnchor("Password", typeof(string))
    .Tooltip("Define expected password")
    .OnTrigger((GraphAnchor anchor, object newValue) =>
    {
        string str = GraphObjectConverter.TryConvert<string>(newValue);
        str = str.Trim().ToLower();

        anchor.Value = str; // Don't forget to assign anchor.Value !
    })
    .Build()
```
