# Use UMI3D within components and nodes

## Move an object

In this section, we will reuse the [component we developed earlier](../getting-started/create-component.md) but we can only keep the `OnSetup` override :

``` csharp
using DigitalTwinMaker;
using DigitalTwinMaker.Scene;
using Intraverse.Back.Component;
using UnityEngine;

[ComponentLabel("Move Object")]
[AssetPath("Components/")]
[ComponentIcon("component-move-object-icon")]
public class ComponentMoveObject : AbstractGenericComponent
{
    public string InteractionName { get; set; }

    public Vector3 Position { get; set; }

    [PropertyLabel("3D Object")]
    public AbstractAsset Object3D { get; set; }

    public ComponentMoveObject(IIntraverseLogger logger) : base(logger)
    {
    }

    protected override void OnSetup(AbstractAsset asset)
    {
    }
}
```

Our first goal is to make `Object3D` move to `Position`. We can create a method `MoveObject` and retrieve a
reference to `Object3D` UMI3D node : 

``` cs
using umi3d.edk;
...
private void MoveObject(AbstractAsset asset, Vector3 position)
{
    if (asset == null)
        return;

    UMI3DAbstractNode node = asset.object3D;
}
```

Then, let's modify the node position property and send the transaction to every connected users. In this case,
we want to be sure the object will move for everyone so the transaction is reliable.

```cs
private void MoveObject(AbstractAsset asset, Vector3 position)
{
    if (asset == null)
        return;

    UMI3DAbstractNode node = asset.object3D;

    Transaction transaction = new() { reliable = true };
    transaction.AddIfNotNull(node.objectPosition.SetValue(position));
    transaction.Dispatch();
}
```
*Node position, rotation and scale are local values, so relative to the node parent.*

## Create an interaction

We need to invoke MoveObject when a user clicks on an object that has the component. This requires defining an interaction. As we discussed in the last section, we need an `UMI3DInteractable` to indicate that the object is interactive. Additionally, we need an `UMI3DEvent` to establish an interaction for this interactable.

We can create an `UMI3DInteractable` by hand however `AbstractAsset` has an helper. We want our object to be always interactive so 
we create the interaction within the `OnSetup` method : 

``` cs
protected override void OnSetup(AbstractAsset asset)
{
    Transaction transaction = new() { reliable = true };

    UMI3DInteractable interactable = asset.DeclareInteraction(this, true, out Operation loadInteractable);
    transaction.AddIfNotNull(loadInteractable);

    transaction.Dispatch();
}
```

The `DeclareInteraction` helper prevents multiple components or scripts from adding several `UMI3DInteractable` to the same object. If the object does not have this component, the method will create a new one, and an operation to load it will be assigned to `loadInteractable`. Otherwise, the method will return the already created `UMI3DInteractable`, and loadInteractable will be null.

Next, we have to create an `UMI3DEvent` as a classic `MonoBehavior`, we can add it on our `AbstractAsset` and keep a reference of it to be able
to delete it later. There are three things to specify for the `UMI3DEvent` :

- its label `UMI3DEvent.Display.name` filled with `this.InteractionName`,
- `UMI3DEvent.Hold = false;` is set to indicate that the interaction is a simple click,
- register to users' interactions via `UMI3DEvent.onTrigger` (if `UMI3DEvent.Hold` was true, we would have register to `UMI3DEvent.onHold` and 
`UMI3DEvent.onRelease` instead).

``` cs
protected override void OnSetup(AbstractAsset asset)
{
    Transaction transaction = new() { reliable = true };

    UMI3DInteractable interactable = asset.DeclareInteraction(this, true, out Operation loadInteractable);
    transaction.AddIfNotNull(loadInteractable);

    this.ev = asset.gameObject.AddComponent<UMI3DEvent>();
    this.ev.Display.name = this.InteractionName;
    this.ev.Hold = false;
    this.ev.onTrigger.AddListener(OnTrigger);
    transaction.AddIfNotNull(this.ev.GetLoadEntity());

    transaction.Dispatch();
}

private void OnTrigger(InteractionEventContent interactionContent)
{
    // User interaction !
}
```

After that, we can add the event to the `UMI3DInteractable` we could simply do : 
``` cs 
transaction.AddIfNotNull(interactable.objectInteractions.Add(this.ev));
```

However, we don't have (and in this in this case, it's not recommended) to add the modification of an object property in a transaction
if we load this object in the transaction. The loading operation will contain all object data. In this case, the event would be added twice
in the object interactions list. So we could do like this :
``` cs 
if (loadInteractable == null)
    interactable.objectInteractions.Add(this.ev);
else
    transaction.AddIfNotNull(interactable.objectInteractions.Add(this.ev));
```

Finally, we can call `MoveObject(AbstractAsset asset, Vector3 position)` from `OnTrigger(InteractionEventContent interactionContent)`:
``` cs
private void OnTrigger(InteractionEventContent interactionContent)
{
    MoveObject(this.Object3D, this.Position);
}
```

> *`InteractionEventContent interactionContent` is useless in our case but it contains several usefull information such as
the user who interacted with the object, the position/rotation of the controller he used to interact, etc.*

## Setting interaction name

Currently, our event name is only set when `OnSetup` is called, if a Sketcher user modify our parameter `Interaction name`, our label is
not updated : we can fix this :

```cs
private string interactionName = string.Empty;

public string InteractionName
{
    get => interactionName;

    set
    {
        this.interactionName = value;

        if (this.ev)
            this.ev.Display.name = value;
    }
}
```

## Cleaning the component

We defined our object as intractable, we created an interaction : we have to clean these entities when the component is deleted :

``` cs
public override void OnClear(Transaction transaction, bool notifyPlayAPI = true)
{
    base.OnClear(transaction, notifyPlayAPI);

    // Delete interaction entity
    transaction.AddIfNotNull(this.ev.GetDeleteEntity());
    // Delete its associated monobehavior
    GameObject.Destroy(this.ev);

    // Delete interactable if there is no other scripts which require it
    this.Asset.DeclareInteraction(this, false, out Operation deleteInteractable);
    transaction.AddIfNotNull(deleteInteractable);
}
```

The final code : 

``` cs
using DigitalTwinMaker;
using DigitalTwinMaker.Scene;
using Intraverse.Back.Component;
using umi3d.edk;
using umi3d.edk.interaction;
using UnityEngine;
using static umi3d.edk.interaction.AbstractInteraction;

[ComponentLabel("Move Object")]
[AssetPath("Components/")]
[ComponentIcon("component-move-object-icon")]
public class ComponentMoveObject : AbstractGenericComponent
{

    private string interactionName = string.Empty;

    public string InteractionName
    {
        get => interactionName;

        set
        {
            this.interactionName = value;

            if (this.ev)
                this.ev.Display.name = value;
        }
    }

    public Vector3 Position { get; set; }

    [PropertyLabel("3D Object")]
    public AbstractAsset Object3D { get; set; }

    private UMI3DEvent ev;

    public ComponentMoveObject(IIntraverseLogger logger) : base(logger)
    {
    }

    protected override void OnSetup(AbstractAsset asset)
    {
        Transaction transaction = new() { reliable = true };

        UMI3DInteractable interactable = asset.DeclareInteraction(this, true, out Operation loadInteractable);
        transaction.AddIfNotNull(loadInteractable);

        this.ev = asset.gameObject.AddComponent<UMI3DEvent>();
        this.ev.Display.name = this.InteractionName;
        this.ev.Hold = false;
        this.ev.onTrigger.AddListener(OnTrigger);
        transaction.AddIfNotNull(this.ev.GetLoadEntity());

        // the interactable was not already created so there is a loading operation.
        if (loadInteractable == null)
            interactable.objectInteractions.Add(this.ev);
        else
            transaction.AddIfNotNull(interactable.objectInteractions.Add(this.ev));

        transaction.Dispatch();
    }

    private void OnTrigger(InteractionEventContent interactionContent)
    {
        MoveObject(this.Object3D, this.Position);
    }

    private void MoveObject(AbstractAsset asset, Vector3 position)
    {
        if (asset == null)
            return;

        UMI3DAbstractNode node = asset.object3D;

        Transaction transaction = new() { reliable = true };
        transaction.AddIfNotNull(node.objectPosition.SetValue(position));
        transaction.Dispatch();
    }

    public override void OnClear(Transaction transaction, bool notifyPlayAPI = true)
    {
        base.OnClear(transaction, notifyPlayAPI);

        // Delete interaction entity
        transaction.AddIfNotNull(this.ev.GetDeleteEntity());
        // Delete its associated monobehavior
        GameObject.Destroy(this.ev);

        // Delete interactable if there is no other scripts which require it
        this.Asset.DeclareInteraction(this, false, out Operation deleteInteractable);
        transaction.AddIfNotNull(deleteInteractable);
    }
}
```

## Build & Test !

We can build, import the addon and add two primitives in our scene : a cube and a sphere. Add our *Move Object* component to the cube and
set it like this : 

![Move Component setup](img/move-component-setup.png)

If we start the server and enter it with a UMI3D browser, we can click on the cube to move the sphere ! 

![Move Component browser](img/move-component-browser.png)

## Additional information  

All the code related to the UMI3D SDK we wrote could have be written within a component or a classic C# script ! More information about send transactions
from nodes [here](../how-to-guides/nodes/send-transactions-from-nodes.md).