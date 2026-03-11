# Create a component

A component defines a behavior for a 3D Object. This behavior can be configured with parameters displayed in the Sketcher inspector.

![Component example](img/component-example.png)

*Ex : Directional Light is a component with four parameters : color, shadow type, intensity and bounce intensity to configure its behavior.*

In this section, we will construct a basic component that incorporates three parameters: a position, a 3D object, and some text.
For the time being, our component won't perform any actions. Instead, it will simply demonstrate how to define a component and its parameters.

## Define a component

In your *[Addon name]/Scripts/*, folder create a new C# script named *ComponentMoveObject*.

Make it inherit from `Intraverse.Back.Component.AbstractGenericComponent`. Add two class attributes `ComponentLabelAttribute`to define your
component name for the Sketcher users and `AssetPathAttribute` which specifies the location of your component in the Sketcher asset explorer.

``` csharp
using DigitalTwinMaker;
using DigitalTwinMaker.Scene;
using Intraverse.Back.Component;

[ComponentLabel("Move Object")]
[AssetPath("Components/")]
public class ComponentMoveObject : AbstractGenericComponent
{
    public ComponentMoveObject(IIntraverseLogger logger) : base(logger)
    {
    }
}
```

In this example, our component will be named *Move Object* and it will be located inside a *Components* folder in the asset explorer.

## Define parameters

Component parameters are defined by creating C# public properties in your code. You can modify their names for the Sketcher users,
hide them or add filters via attributes. For more information about attributes that can be added to a component property,
check [this](../cheatsheets/component-cheatsheet.md#property-attributes).
To be modified via the inspector, the type of your property must be serializable.
A list of all types supported by Intraverse SDK can be found [here](../reference/serialization.md).

To add our three parameters, add these three properties inside our class :

``` csharp
using DigitalTwinMaker;
using DigitalTwinMaker.Scene;
using Intraverse.Back.Component;
using UnityEngine;

[ComponentLabel("Move Object")]
[AssetPath("Components/")]
public class ComponentMoveObject : AbstractGenericComponent
{
    public string InteractionName { get; set; }

    public Vector3 Position { get; set; }

    /* By default property name is used for parameter name but
    you can override it with PropertyLabel attribute. */
    [PropertyLabel("3D Object")]
    public AbstractAsset Object3D { get; set; }

    public ComponentMoveObject(IIntraverseLogger logger) : base(logger)
    {
    }
}
```

## Add an icon

First, we have to import an icon. You can use this one :

![Component icon](img/component-icon.png)

Drag and drop in within Unity in *[Addon name]/Bundles* folder and define its as *Sprite(2D and UI)* in the Unity inspector.
Select the scriptable object which describes your addon and register this icon as an addon resource. Set *component-move-object-icon* for its id.

![Import and register the icon](img/import-icon.png)

Go back to your C# script and add a `DigitalTwinMaker.Scene.ComponentIcon` to tell your component to use this icon like this :

``` csharp
...
using DigitalTwinMaker.Scene;
...

[ComponentIcon("component-move-object-icon")]
public class ComponentMoveObject : AbstractGenericComponent
{
    ...
}
```

## Let's build !

Now it's time to construct our addon for testing! Select the addon scriptable object and click on the *Build* button.
After a bit of processing, the Windows file explorer will open. If you navigate to the current folder,
you should see your addon, ready to be imported into Sketcher!

![First addon building](img/first-build-addon.png)

If you import it in the Sketcher, you can find our component in the *[Addon name]/Components* folder and if you add it to an object, we can see its three parameters !

![First addon building](img/first-addon-sketcher.png)

## Component lifecyle

The component does nothing, but we have learnt how to define it (its name, its parameters, etc.).
You can now add any C# or Unity code to add logic to your component : it could be a call to an API, a `GameObject` instantiation, etc.
You can add this code inside the properties' getter/setter, in the constructor or inside some methods called during the component lifecycle.

If we implement all component callbacks, our final component look like this :

``` csharp
using DigitalTwinMaker;
using DigitalTwinMaker.Scene;
using Intraverse.Back.Component;
using umi3d.edk;
using UnityEngine;

[ComponentLabel("Move Object")]
[AssetPath("Components/")]
[ComponentIcon("component-move-object-icon")]
public class ComponentMoveObject : AbstractGenericComponent
{
    public string InteractionName { get; set; }

    public Vector3 Position { get; set; }

    [PropertyLabel("3D Object")] // By default property name is used for parameter name but you can override it with PropertyLabel attribute.
    public AbstractAsset Object3D { get; set; }

    public ComponentMoveObject(IIntraverseLogger logger) : base(logger)
    {
    }

    protected override void OnSetup(AbstractAsset asset)
    {
        this.logger.Log("This method is called just after the constructor, when the component is initialized and linked to its asset", LOG_SEVERITY.Comment);
    }

    protected override void OnEnable()
    {
        this.logger.Log("This method is called when the component is enabled. At least called once after OnSetup", LOG_SEVERITY.Comment);
    }

    protected override void OnParametersSet()
    {
        this.logger.Log("This method is called when the component parameters are all set. Only called when the component is loaded from a save or after an undo/redo", LOG_SEVERITY.Comment);
    }

    protected override void OnDisable()
    {
        this.logger.Log("This method is called when the component is disabled. Called before OnClear", LOG_SEVERITY.Comment);
    }

    public override void OnCollectionShow()
    {
        this.logger.Log("This method is called when the component is displayed in the Sketcher hierarchy", LOG_SEVERITY.Comment);
    }

    public override void OnCollectionHide()
    {
        this.logger.Log("This method is called when the component is hidden in the Sketcher hierarchy", LOG_SEVERITY.Comment);
    }

    public override void OnClear(Transaction transaction, bool notifyPlayAPI = true)
    {
        base.OnClear(transaction, notifyPlayAPI);

        this.logger.Log("This method is called when the component is destroyed : it happens when its removed from an object", LOG_SEVERITY.Comment);
    }
}
```

A diagram summarizes the life cycle of a component [here](../cheatsheets/component-cheatsheet.md).

## What's next ?

By now, you've learned how to define a component. However, you might feel a bit frustrated.
The component is named *ComponentMoveObject*, so we would expect it to move its `Object3D` parameter to the specified `Position`.
So, how do we accomplish this? How do we update its position for all users connected to the environment?
To answer this question, we need to use the UMI3D SDK. That's why an [entire section](../umi3d-introduction/index.md) is dedicated to this ! 