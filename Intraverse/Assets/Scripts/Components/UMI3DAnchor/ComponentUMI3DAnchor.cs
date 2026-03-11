using DigitalTwinMaker;
using DigitalTwinMaker.Scene;
using Gfi.Utils.Json;
using System.Collections.Generic;
using umi3d.edk;
using UnityEngine;

[HiddenComponent(true, true)]
[AssetPath("Components/Misc.")]
[ComponentLabel("UMI3D Anchor")]
public class ComponentUMI3DAnchor : AbstractComponent, IMultiEditable
{
    private string targetID = null;
    private Vector3 positionOffset;
    private Vector3 rotationOffset;
    private Vector3 scaleOffset;
    private UMI3DAnchor UMI3DAnchor;
    private GameObject UMI3DAnchorVisual = null;

    public ComponentUMI3DAnchor()
    {

    }

    protected override AbstractComponent Clone_CreateEmptyComponent()
    {
        return new ComponentUMI3DAnchor();
    }

    public override void _Clone(AbstractComponent cloned)
    {
        if (cloned is ComponentUMI3DAnchor component)
        {
            component.targetID = this.targetID;
            component.positionOffset = this.positionOffset;
            component.rotationOffset = this.rotationOffset;
            component.scaleOffset = this.scaleOffset;
        }
    }

    public override IEnumerable<AbstractComponent> GetDependencies()
    {
        return new List<AbstractComponent>();
    }

    public override void Init()
    {
        base.Init();
    }

    public override bool IsCompatibleWith(AbstractComponent otherComponent)
    {
        return true;
    }

    public override void OnDataEntryChange(DataEntry entry)
    {
        OnValueChange();
    }

    public override void OnDataSourceRemovedFromParents(DataSource dataSource)
    {

    }

    public override void OnDataEntryDeleted(DataEntry entry)
    {

    }

    public override void OnClear(Transaction transaction, bool notifyPlayAPI = true)
    {
        base.OnClear(transaction, notifyPlayAPI);

        Object.Destroy(this.UMI3DAnchor);

        if (this.UMI3DAnchorVisual != null) Object.Destroy(this.UMI3DAnchorVisual);
    }

    public override void Setup(IComponentCollection collection)
    {
        base.Setup(collection);

        this.UMI3DAnchor = ((AbstractAsset)collection).gameObject.AddComponent<UMI3DAnchor>();

        this.UMI3DAnchorVisual = (GameObject)Object.Instantiate(Resources.Load("UMI3DAnchor"), (collection as Listable).transform);
        SetTrackerPosition();
        SetTrackerRotation();
        SetTrackerScale();
    }

    private void SetTrackerPosition()
    {
        this.UMI3DAnchor.PositionOffset = this.positionOffset;
        this.UMI3DAnchorVisual.transform.localPosition = this.positionOffset;
    }

    private void SetTrackerRotation()
    {
        this.UMI3DAnchor.RotationOffset = Quaternion.Euler(this.rotationOffset);
        this.UMI3DAnchorVisual.transform.localRotation = Quaternion.Euler(this.rotationOffset);
    }

    private void SetTrackerScale()
    {
        this.UMI3DAnchor.ScaleOffset = this.scaleOffset;
        this.UMI3DAnchorVisual.transform.localScale = this.scaleOffset;
    }

    public override void ReceiveMessage(AbstractComponentMessage message)
    {
        if (message is InformationUMI3DAnchorMessage)
        {
            var msg = message as InformationUMI3DAnchorMessage;

            this.targetID = msg.targetID;
            this.positionOffset = msg.positionOffset;
            this.rotationOffset = msg.rotationOffset;
            this.scaleOffset = msg.scaleOffset;

            //UMI3DAnchor.TrackerID = targetID;

            SetTrackerPosition();
            SetTrackerRotation();
            SetTrackerScale();

            PlayAPI.OnComponentModified(this);
        }
        else if (message is SetTargetIDUMI3DAnchorMessage)
        {
            string str = ((SetTargetIDUMI3DAnchorMessage)message).targetID;

            this.targetID = str;

            //UMI3DAnchor.TrackerID = targetID;

            PlayAPI.OnComponentModified(this);
        }
        else if (message is SetPositionOffsetUMI3DAnchorMessage)
        {
            Vector3 v = ((SetPositionOffsetUMI3DAnchorMessage)message).positionOffset;

            this.positionOffset = v;

            SetTrackerPosition();

            PlayAPI.OnComponentModified(this);
        }
        else if (message is SetPositionOffsetXUMI3DAnchorMessage)
        {
            float x = ((SetPositionOffsetXUMI3DAnchorMessage)message).positionOffsetX;

            this.positionOffset.x = x;

            SetTrackerPosition();

            PlayAPI.OnComponentModified(this);
        }
        else if (message is SetPositionOffsetYUMI3DAnchorMessage)
        {
            float y = ((SetPositionOffsetYUMI3DAnchorMessage)message).positionOffsetY;

            this.positionOffset.y = y;

            SetTrackerPosition();

            PlayAPI.OnComponentModified(this);
        }
        else if (message is SetPositionOffsetZUMI3DAnchorMessage)
        {
            float z = ((SetPositionOffsetZUMI3DAnchorMessage)message).positionOffsetZ;

            this.positionOffset.z = z;

            SetTrackerPosition();

            PlayAPI.OnComponentModified(this);
        }
        else if (message is SetRotationOffsetUMI3DAnchorMessage)
        {
            Vector3 v = ((SetRotationOffsetUMI3DAnchorMessage)message).rotationOffset;

            this.rotationOffset = v;

            SetTrackerRotation();

            PlayAPI.OnComponentModified(this);
        }
        else if (message is SetRotationOffsetXUMI3DAnchorMessage)
        {
            float x = ((SetRotationOffsetXUMI3DAnchorMessage)message).rotationOffsetX;

            this.rotationOffset.x = x;

            SetTrackerRotation();

            PlayAPI.OnComponentModified(this);
        }
        else if (message is SetRotationOffsetYUMI3DAnchorMessage)
        {
            float y = ((SetRotationOffsetYUMI3DAnchorMessage)message).rotationOffsetY;

            this.rotationOffset.y = y;

            SetTrackerRotation();

            PlayAPI.OnComponentModified(this);
        }
        else if (message is SetRotationOffsetZUMI3DAnchorMessage)
        {
            float z = ((SetRotationOffsetZUMI3DAnchorMessage)message).rotationOffsetZ;

            this.rotationOffset.z = z;

            SetTrackerRotation();

            PlayAPI.OnComponentModified(this);
        }
        else if (message is SetScaleOffsetUMI3DAnchorMessage)
        {
            Vector3 v = ((SetScaleOffsetUMI3DAnchorMessage)message).scaleOffset;

            this.scaleOffset = v;

            SetTrackerScale();

            PlayAPI.OnComponentModified(this);
        }
        else if (message is SetScaleOffsetXUMI3DAnchorMessage)
        {
            float x = ((SetScaleOffsetXUMI3DAnchorMessage)message).scaleOffsetX;

            this.scaleOffset.x = x;

            SetTrackerScale();

            PlayAPI.OnComponentModified(this);
        }
        else if (message is SetScaleOffsetYUMI3DAnchorMessage)
        {
            float y = ((SetScaleOffsetYUMI3DAnchorMessage)message).scaleOffsetY;

            this.scaleOffset.y = y;

            SetTrackerScale();

            PlayAPI.OnComponentModified(this);
        }
        else if (message is SetScaleOffsetZUMI3DAnchorMessage)
        {
            float z = ((SetScaleOffsetZUMI3DAnchorMessage)message).scaleOffsetZ;

            this.scaleOffset.z = z;

            SetTrackerScale();

            PlayAPI.OnComponentModified(this);
        }
        else
            Console.Log(new MessageUnknownForComponent(message, this), false);
    }

    public override AbstractComponentMessage GetInformation()
    {
        return new InformationUMI3DAnchorMessage
        {
            targetID = this.targetID,
            positionOffset = this.positionOffset,
            rotationOffset = this.rotationOffset,
            scaleOffset = this.scaleOffset
        };
    }
}

public class SetTargetIDUMI3DAnchorMessage : AbstractComponentMessage
{
    public string targetID;
}

public class SetPositionOffsetUMI3DAnchorMessage : AbstractComponentMessage
{
    public SerializableVector3 positionOffset;
}

public class SetPositionOffsetXUMI3DAnchorMessage : AbstractComponentMessage
{
    public float positionOffsetX;
}

public class SetPositionOffsetYUMI3DAnchorMessage : AbstractComponentMessage
{
    public float positionOffsetY;
}

public class SetPositionOffsetZUMI3DAnchorMessage : AbstractComponentMessage
{
    public float positionOffsetZ;
}

public class SetRotationOffsetUMI3DAnchorMessage : AbstractComponentMessage
{
    public SerializableVector3 rotationOffset;
}

public class SetRotationOffsetXUMI3DAnchorMessage : AbstractComponentMessage
{
    public float rotationOffsetX;
}

public class SetRotationOffsetYUMI3DAnchorMessage : AbstractComponentMessage
{
    public float rotationOffsetY;
}

public class SetRotationOffsetZUMI3DAnchorMessage : AbstractComponentMessage
{
    public float rotationOffsetZ;
}

public class SetScaleOffsetUMI3DAnchorMessage : AbstractComponentMessage
{
    public SerializableVector3 scaleOffset;
}

public class SetScaleOffsetXUMI3DAnchorMessage : AbstractComponentMessage
{
    public float scaleOffsetX;
}

public class SetScaleOffsetYUMI3DAnchorMessage : AbstractComponentMessage
{
    public float scaleOffsetY;
}

public class SetScaleOffsetZUMI3DAnchorMessage : AbstractComponentMessage
{
    public float scaleOffsetZ;
}

public class InformationUMI3DAnchorMessage : AbstractComponentMessage
{
    public string targetID = null;
    public SerializableVector3 positionOffset;
    public SerializableVector3 rotationOffset;
    public SerializableVector3 scaleOffset;
}