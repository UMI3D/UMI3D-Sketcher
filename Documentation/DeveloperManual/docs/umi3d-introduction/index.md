# UMI3D Introduction

UMI3D is a web protocol that facilitates the creation of 3D media, allowing users of any AR/VR device or desktop to collaborate in real time.
The 3D media is created once and can be hosted on a server or a local computer.
Any XR device can remotely display and interact with it through a dedicated UMI3D browser.

UMI3D is the open-source SDK that forms the basis for Intraverse Sketcher. While UMI3D is designed for developers,
Intraverse is an overlay intended for use by those without technical knowledge.
As such, the Intraverse addon SDK incorporates UMI3D.

The UMI3D protocol handles everything related to users, environment, networking, and more.
Therefore, it must be used to add interactions, move objects, hide them, and so on.

This section provides a brief introduction to the SDK and demonstrates an example of its use within an addon.
For more comprehensive information, here are a few useful links:


- [UMI3D Documentation](https://umi3d.github.io/UMI3D-SDK-Documentation/)
- [UMI3D SDK repository](https://github.com/UMI3D/UMI3D-SDK)
- [UMI3D server sample repository](https://github.com/UMI3D/UMI3D-Samples)
- [UMI3D browsers repository](https://github.com/UMI3D/UMI3D-BROWSER)

## Concept

Making multi user 3d applications can be really hard. You have a implement networking which requires very specific skills.
Moreover, you may want to be able to host users using different devices (XR device, desktop, mobile, etc) at the same time to target
more people. All this takes you away from what you wanted to do in the first place.

On the other hand, creating a website is considerably simpler. Websites are typically written in HTML/CSS and hosted on a web server.
This makes them accessible to almost anyone, as most devices come equipped with several web browsers. HTML establishes a
standard for website design, and various individuals or companies have developed browsers to interpret this standard.

Why not apply the same concept to 3D environments?

- just as websites use HTML tags and CSS classes to describe a layout, UMI3D offers UMI3D components to describe 3D models, interactions, or resources.
- similar to how websites can be read by web browsers, UMI3D environments can be read by UMI3D browsers.

As a result, developing 3D applications becomes much easier: you create an UMI3D environment, and it can be interpreted by any XR device, desktop, or mobile. Moreover, unlike HTML, UMI3D provides collaboration features such as multi-user support, audio chat, avatars, and more.

![UMI3D Concept](https://umi3d.github.io/UMI3D-SDK-Documentation/img/UMI3D-remote.png)
*Picture from [https://umi3d.github.io/UMI3D-SDK-Documentation/](https://umi3d.github.io/UMI3D-SDK-Documentation/)*

## Environment description

UMI3D uses `MonoBehavior` components attached to scene objects to generate its environment description. Here are the most usefull components :

- `umi3d.edk.UMI3DModel` : describes a 3D object, it has a 3D file resource (glb, gltf, obj or Unity Asset Bundle), it can have a collider, etc.
- `umi3d.edk.UMI3DNode` : describes an empty object (so without 3D geometry), it's just a node in the scene
- both `umi3d.edk.UMI3DModel` and `umi3d.edk.UMI3DNode` inherit from `umi3d.edk.UMI3DAbstractNode`, this component describe sthe transform of teh node,
its parent, etc. A reference to the `umi3d.edk.UMI3DAbstractNode` linked to an Intraverse object can be found here : `DigitalTwinMaker.Scene.AbstractAsset.object3D`
- `umi3d.edk.interaction.UMI3DInteractable` : must be linked to an `umi3d.edk.UMI3DModel` or `umi3d.edk.UMI3DNode` an defines that the node can store interactions.
- `umi3d.edk.interaction.UMI3DEvent` describes a simple interaction that can be added to the interactions list of an `umi3d.edk.interaction.UMI3DInteractable`
which can be activated by users by a simple click or a sustained click.

All these components have properties that describe the component and can be modified at runtime. 

## Environment modification

### Properties

These properties are `umi3d.edk.UMI3DAsyncProperty` object and most of the time, their names starts with *object*. For instance, `UMI3DAbstractNode`
has a property named *objectActive* to define if the node is activated or not.

To set a property value, we just have to use `SetValue()` method. For example to hide an object :

```csharp
// can be retrieved from a component for instance
AbstractAsset asset = null;

UMI3DAbstractNode node = asset.object3D;
node.objectActive.SetValue(false);
```

Moreover, you can set a value only for some users. `user` will have an overridden value for this property.

```csharp
AbstractAsset asset = null;
// can be retrieved from an interaction for instance
UMI3DUser user = null;

UMI3DAbstractNode node = asset.object3D;
node.objectActive.SetValue(user, false);
```

You can retrieve a property value like this :

```csharp
AbstractAsset asset = null;
// can be retrieve from an interaction for instance
UMI3DUser user = null;

UMI3DAbstractNode node = asset.object3D;
// return the default value for all users
bool active = node.objectActive.GetValue();
// return the current value for a specific user
active = node.objectActive.GetValue(user);
```

However, as is, the environment description is added but users are not notified, we need to send them a message tp update their local environment.

### Transaction

To send network messages to users connected to an environment, we use `umi3d.edK.Transaction`.
A transaction is a network message that can be either reliable or not. If it's reliable,
we ensure that the message reaches its destination; if not, the message may be lost.
Reliable transactions have a higher network cost.

Transactions contain a list of operations. There are three common types of operations:

- operations to load a new UMI3D entity (all UMI3D components define entities, for instance, `umi3d.edk.UMI3DNode` is an entity)
- operations to destroy a UMI3D entity
- operations to set an `umi3d.edk.UMI3DAsyncProperty` value.



We can now hide our object like this :

```csharp
AbstractAsset asset = null;
        
// we want to be sure the message reaches everyone so the transaction is reliable
Transaction transaction = new Transaction() { reliable = true };

UMI3DAbstractNode node = asset.object3D;

// operation can be null if the new value is equals to the current value
transaction.AddIfNotNull(node.objectActive.SetValue(false));

// sends the message to all connected users
transaction.Dispatch();
```

This type of code can be utilized in various places: in components, nodes, MonoBehaviors, or even regular C# objects!
In the next section, we will use UMI3D sdk to make our component created [previously](../getting-started/create-component.md) 
work !