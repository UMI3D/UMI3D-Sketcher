# Component Gizmo

It could be useful to guide your component users with some gizmos.

**If you use Intraverse 2.10.05+ :**
Create a C# class that implements `Intraverse.Front.Component.AbstractComponentGizmo` and add a `DigitalTwinMaker.Scene.ComponentGizmoAttribute` to your component class.

*Warning : if you construct the attribute with a string, you must provide the full class name.*

**If you use Intraverse 2.10.04 or before :**
Create a C# script named exactly as your component class with the prefix *ViewportGizmoDrawer*.
The class must implement `Intraverse.Front.Component.AbstractComponentGizmo`.

For instance : 

```cs
using DigitalTwinMaker;
using DigitalTwinMaker.Scene;
using DigitalTwinMaker.UI;
using Intraverse.Back.Component;
using Intraverse.Common.Commands.Component;
using Intraverse.Front.Component;
using UnityEngine;

namespace com.inetum.samples
{
    [AssetPath("Components")]
    [ComponentLabel("Component With Gizmo")]
    public class ComponentWithGizmo : AbstractGenericComponent
    {
        public Vector3 BoxSize { get; set; } = Vector3.one;

        public float Radius { get; set; } = 1f;

        public ComponentWithGizmo(IIntraverseLogger logger) : base(logger)
        {
        }
    }

    public class ComponentWithGizmoViewportGizmoDrawer : AbstractComponentGizmo
    {
        public Vector3 boxSize;

        public float radius;

        public ComponentWithGizmoViewportGizmoDrawer(AssetGraphPanel asset, int componentId)
            : base(asset, componentId)
        {
        }

        protected override void OnComponentDataChanged(AbstractComponentMessage componentDescription)
        {
            if (componentDescription is not InformationGenericComponentMessage info)
                return;

            this.boxSize = (Vector3)info.properties[nameof(ComponentWithGizmo.BoxSize)].Value;
            this.radius = (float) info.properties[nameof(ComponentWithGizmo.Radius)].Value;
        }

        /// <summary>
        /// Always drawn.
        /// </summary>
        protected override void DrawGizmo()
        {
            BoxGizmo.DisplayBox(this.Asset.transform, this.Asset.transform.position, this.boxSize, Color.blue);
        }

        /// <summary>
        /// Only draw when the object is selected
        /// </summary>
        protected override void DrawGizmoSelected()
        {
            CircleGizmo.Draw(this.Asset.transform.position, this.radius, 32, this.Asset.transform.right, this.Asset.transform.up, Color.green);
        }
    }
}
```

This example defines a gizmo which always draw a box and also a circle when the object which has the component is selected. 

To draw gizmo, you can use Intraverse classes such as `BoxGizmo`, `CircleGizmo`, `CylinderGizmo`, `CrossGizmo`,  `DotLineGizmo`, `DoubleArrowGizmo`, `LineGizmo`, `SimpleArrowGizmo` and `TriangleGizmo` or directly [Unity GL functions](https://docs.unity3d.com/ScriptReference/GL.html).

The `AbstractComponentGizmo` life cycle is described here :
![Gizmo lifecycle](img/gizmo-lifecyle.png)