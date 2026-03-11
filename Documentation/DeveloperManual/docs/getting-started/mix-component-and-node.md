# Mix Components and Nodes

Components and nodes are not living in two worlds completely separated. It could be really useful to define a complex component
and exhibit its API via nodes.

This is an example of a component *SuperComponent* which has three related nodes : one to get its `Position` field,
one to set its `Speed` field and another one which listens to its `OnMove` event.

![A component and its three nodes](img/mix-component-and-nodes.png)

**SuperComponent.cs**
``` csharp
using DigitalTwinMaker;
using DigitalTwinMaker.Scene;
using Intraverse.Back.Component;
using System;
using UnityEngine;

[ComponentLabel("Super Component")]
[AssetPath("Components/")]
public class SuperComponent : AbstractGenericComponent
{
    public Vector3 Position { get; set; }

    public float Speed { get; set; }

    public event Action OnMoved;

    public SuperComponent(IIntraverseLogger logger) : base(logger)
    {
    }
}
```

**GetSuperComponentPositionNode.cs**
``` csharp
using DigitalTwinMaker.Scene;
using Intraverse.Common.GenericUIElement;
using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Common.Model;
using Intraverse.GraphEditor.Controller;
using Intraverse.GraphEditor.Controller.Node;
using UnityEngine;

[NodeLabel("Addons/Demo/Super Component/Get Position")]
public class GetSuperComponentPositionNode : AbstractNodeController
{
    private GraphAnchor positionOutAnchor;

    public GetSuperComponentPositionNode(IGraphController controller) : base(controller)
    {
    }

    protected override void DefineInputsAndOutputs()
    {
        this.InternalInputs = new()
        {
            CreateValueInAnchor("Component", typeof(AbstractComponent))
                .Filter(InputFieldFactory.GetFilterForType(typeof(SuperComponent)))
                .OnTrigger(OnComponentSet)
                .ValueInteractable()
                .Build()
        };

        this.InternalOutputs = new()
        {
            CreateValueOutAnchor("Position", typeof(Vector3))
                .Build(out this.positionOutAnchor)
        };
    }

    private void OnComponentSet(GraphAnchor anchor, object newValue)
    {
        SuperComponent component = GraphObjectConverter.TryConvert<SuperComponent>(newValue);

        this.positionOutAnchor.Value = component?.Position ?? Vector3.zero;

        anchor.Value = newValue;
    }
}
```

**SetSuperComponentSpeedNode.cs**
``` csharp
using DigitalTwinMaker.Scene;
using Intraverse.Common.GenericUIElement;
using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Common.Model;
using Intraverse.GraphEditor.Controller;
using Intraverse.GraphEditor.Controller.Node;
using UnityEngine;

[NodeLabel("Addons/Demo/Super Component/Set Speed")]
public class SetSuperComponentSpeedNode : AbstractNodeController
{
    private GraphAnchor speedAnchorIn, componentAnchorIn;
    private GraphAnchor triggerAnchorOut;

    public SetSuperComponentSpeedNode(IGraphController controller) : base(controller)
    {
    }

    protected override void DefineInputsAndOutputs()
    {
        this.InternalInputs = new()
        {
            CreateTriggerInAnchor(string.Empty)
                .OnTrigger(SetSpeed)
                .Build(),
            CreateValueInAnchor("Component", typeof(AbstractComponent))
                .Filter(InputFieldFactory.GetFilterForType(typeof(SuperComponent)))
                .ValueInteractable()
                .Build(out this.componentAnchorIn),
            CreateValueInAnchor("Speed", typeof(float))
                .DefaultValue(0f)
                .ValueInteractable()
                .Build(out this.speedAnchorIn)
        };

        this.InternalOutputs = new()
        {
            CreateTriggerOutAnchor(string.Empty)
                .Build(out this.triggerAnchorOut)
        };
    }

    private void SetSpeed(GraphAnchor anchor, object _)
    {
        float speed = this.speedAnchorIn.TryConvertValue<float>();
        SuperComponent component = this.componentAnchorIn.TryConvertValue<SuperComponent>();

        if (component != null)
            component.Speed = speed;

        this.triggerAnchorOut.TriggerObservers();
    }
}

```

**OnSuperComponentMoveNode.cs**
``` csharp
using DigitalTwinMaker.Scene;
using Intraverse.Common.GenericUIElement;
using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Common.Model;
using Intraverse.GraphEditor.Controller;
using Intraverse.GraphEditor.Controller.Node;
using UnityEngine;

[NodeLabel("Addons/Demo/Super Component/On Move")]
public class OnSuperComponentMoveNode : AbstractNodeController
{
    private SuperComponent component;

    private GraphAnchor onMoveAnchorOut;

    public OnSuperComponentMoveNode(IGraphController controller) : base(controller)
    {
    }

    protected override void DefineInputsAndOutputs()
    {
        this.InternalInputs = new()
        {
            CreateValueInAnchor("Component", typeof(AbstractComponent))
                .Filter(InputFieldFactory.GetFilterForType(typeof(SuperComponent)))
                .ValueInteractable()
                .OnTrigger(SetComponent)
                .Build(),
        };

        this.InternalOutputs = new()
        {
            CreateTriggerOutAnchor("On Move")
                .Build(out this.onMoveAnchorOut)
        };
    }

    private void SetComponent(GraphAnchor anchor, object newValue)
    {
        OnDelete();

        anchor.Value = this.component = GraphObjectConverter.TryConvert<SuperComponent>(newValue);

        if (this.component != null)
            this.component.OnMoved += OnMove;
    }

    public override void OnDelete()
    {
        if (this.component != null)
            this.component.OnMoved -= OnMove;
    }

    private void OnMove() => this.onMoveAnchorOut?.TriggerObservers();
}

```