# Create Prefabs

*It is recommended that you read the [introduction to UMI3D](../umi3d-introduction/index.md) before starting this section.*

Prefabs are pre-configured objects. An object can be set up with:

- pre-added components,
- a Sketcher preview that differs from the 3D object resource used for connected users,
- a dded `MonoBehavior` scripts,
- and so on.

However, it can only be a basic object. In this case, turning it into a pre-configured add-on object might be less relevant since you can already share a folder of 3D objects with Sketcher users.

## Object with a MonoBehavior

In this section, we will create a 3d object with a `MonoBehavior`. For the example, we will use the famous
[Blender](https://www.blender.org/) mascot Suzanne !

![Suzanne](img/suzanne-preview.png)

You can download this picture and import it to *[Addon Name]/Bundles* folder a sprite. We will use it as a preview icon.

The 3d resource can be found here [suzanne.glb](resources/suzanne.glb)
(the Intraverse Sketcher supports .glb, .gltf, .obj and [Unity Asset Bundles](https://docs.unity3d.com/Manual/AssetBundlesIntro.html)).

First, we need to copy this 3d model into a folder named **data** located at the root of our Unity addon project (so next to the
default Unity **Assets** folder).

![Create data folder](img/create-prefab-01-data-folder.png)
![Copy paste suzanne model](img/create-prefab-02-data-folder-model.png)

Next, return to Unity and open the Scenes/SampleScene (or any other scene). Create an empty object named Suzanne.
Add a GenericAssetPrefab component to Suzanne if you want your object to be imported as a simple object.
Alternatively, add a GenericHierarchicalAssetPrefab component if you want your object to be imported as a hierarchical object.
In this example, we will use the GenericAssetPrefab.

![Create empty root](img/create-prefab-03-empty-root.png)

Add an empty child to *Suzanne* and name it *SuzanneModel*. Then, attach an *UMI3DModel* component to it.
To specify that this model uses our *suzanne.glb* file, add a variant to the *UMI3DModel*.
Don't forget to select the *Is a Local File* option in the variant settings.

![Create UMI3DModel](img/create-prefab-04-umi3d-model.png)

Next, add this 3D model to the *GenericAssetPrefab.models* list.

Ensure that the *Preview in Prefab* option is unchecked. This means we are not providing any preview, so the Intraverse Sketcher will automatically use the *UMI3DModel* variant to load a preview. However, since the path of the *UMI3DModel* variant is relative to this Unity project, we need to add a *ResourcesUpdater* component to the empty object. This will enable the Sketcher to load the file.

![Reference UMI3DModel](img/create-prefab-05-reference-model.png)

*Note : for GenericHierarchicalAssetPrefab, you must not check the *Preview in Prefab* option and instead import the 3d model to Unity and put it as a child of the UMI3DModel.*
*Note : for GenericHierarchicalAssetPrefab, make sure UMI3DModel.areSubobjectsTracked is checked.*

We can now add some logic to our object by creating a MonoBehavior script.
For example, create a script named *FakeAPIRequest*. Remember to create it within our *[Addon Name]/Scripts* folder.

``` cs
using DigitalTwinMaker;
using System.Threading.Tasks;
using UnityEngine;

public class FakeAPIRequest : MonoBehaviour
{
    private bool isAlive = false;

    IIntraverseLogger logger;

    void Start()
    {
        isAlive = true;
        logger = new ConsoleLogger();

        await RequestAPI();
    }

    private async Task RequestAPI()
    {
        while (isAlive)
        {
            await Task.Delay(System.TimeSpan.FromSeconds(10));

            logger.Log("Fake request to an API", LOG_SEVERITY.Comment);
        }
    }

    void OnDestroy()
    {
        isAlive = false;
    }
}
```

This script doesn't perform any specific function; it simply demonstrates that you can add logic with a MonoBehavior.
You can include whatever you want in it. In this case, we're simulating a call to an API every 10 seconds,
the result of which could potentially modify our environment.

We can add an empty object as a child of *Suzanne*, name it *Controller*, and attach this script to it.
Alternatively, we could have added the script to either *Suzanne* or *SuzanneModel* without any issues.
We've just created an new object to organize our prefab.

![Add controller](img/create-prefab-06-add-controller.png)

The object is now ready. Convert it into a Unity prefab by dragging and dropping the *Suzanne* game object
into the *[Addon name]/3DResources* folder.

To finalize our object, we just need to describe it with a scriptable object. Inside the *[Addon Name]/Mods* folder,
create a *Right click > Create > Modding > Generic Asset Mod* and name it *SuzanneMod*.
Set the following fields:

- *addon*  with the scriptable object which describes our addon,
- *id* with *com.inetum.addondemo.suzanne* (must be unique),
- *name* and *label* with *Suzanne*,
- *icon* with the [file](img/component-icon.png) downloaded earlier,
- *asset path* with *Objects/* to specify the object will be located in a folder named *Objects/*,
- *prefab* field with the prefab we just have created.

![Create mod description](img/create-prefab-07-mod-description.png)

We can now build, import the addon and use our *Suzanne* in the Sketcher !

![Result](img/create-prefab-08-result.png)

## Understand what we created in terms of UMI3D

We have defined a prefab that will be instantiated when a Sketcher user drags and drops our resource into the viewport.
However, this doesn't mean that this prefab will also be created in UMI3D browsers. Only objects that have an UMI3D component
will be created, i.e., game objects that have an *UMI3DNode*, *UMI3DModel*, *GenericAssetPrefab*, or *GenericHierarchicalAssetPrefab*.
For example, in our case, UMI3D browsers won't create the Controller object we made; it's merely a helper to manage logic.

Furthermore, *Suzanne* and *SuzanneModel* won't be created in UMI3D browsers from this prefab, but from the description generated by UMI3D components.
This is also why we can uncheck *Preview in Prefab* and add any 3D model as a child to the *UMI3DModel* to define a Sketcher preview without affecting what browsers will display. Therefore, even if we add an *UMI3D Node* to the Controller, an empty object named *Controller* will be created in browsers, but it won't have the *FakeAPIRequest* MonoBehavior.

## Object with a component

We can define objects that already have components. Instead of adding a *GenericAssetPrefab* component to our Unity prefab, we need to add a new custom script. Create a script named *SuzannePrefab* in the *[Addon Name]/Scripts/* folder. Make it inherit from `AbstractAssetPrefab` (or `AbstractHierarchicalAssetPrefab` if you want a hierarchical object) and implement the `OnGenerateComponents(AbstractAsset asset)` method to add a component, for example, the one we created in the previous section!

``` cs
using DigitalTwinMaker;
using DigitalTwinMaker.Scene;

public class SuzannePrefab : AbstractAssetPrefab
{
    public override void OnGenerateComponents(AbstractAsset asset)
    {
        /* If the Sketcher is loading a save, no need to add the component,
         * the component will be read from the save.
         */
        if (TwinPlayer.Instance.IsSceneLoading() || TwinPlayer.Instance.IsSceneDiffLoading())
        {
            return;
        }

        asset.AddComponent(new ComponentMoveObject(new ConsoleLogger()));
    }
}
```

Replace the *GenericAssetPrefab* component with this script within our prefab :

![Custom script on prefab](img/create-prefab-with-component-01-setup.png)

And voila, if we build the addon, now *Suzanne* has a default component !

![Suzanne with a component](img/create-prefab-with-component-02-result.png)