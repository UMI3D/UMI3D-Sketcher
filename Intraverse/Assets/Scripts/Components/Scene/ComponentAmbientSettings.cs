using DigitalTwinMaker;
using DigitalTwinMaker.Scene;
using Gfi.Utils.Json;
using System.Collections.Generic;
using umi3d.edk;
using umi3d.edk.collaboration;
using UnityEngine;

[ComponentLabel("Ambient Settings"), ComponentGizmo(typeof(DigitalTwinMaker.ComponentInspector.ComponentAmbientSettingsViewportGizmo))]
[HiddenComponent(true, false)]
public class ComponentAmbientSettings : AbstractComponent
{
    private float intensity = 1;
    private Color skyColor = new(135f / 255f, 135f / 255f, 135f / 255f);
    private Color horizonColor = new(79f / 255f, 79f / 255f, 79f / 255f);
    private Color groundColor = new(3f / 255f, 3f / 255f, 3f / 255f);
    private umi3d.common.AmbientType ambientType = umi3d.common.AmbientType.Gradient;

    public ComponentAmbientSettings()
    {

    }

    protected override AbstractComponent Clone_CreateEmptyComponent()
    {
        return new ComponentAmbientSettings();
    }

    public override void _Clone(AbstractComponent cloned)
    {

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

    }

    public override void Setup(IComponentCollection collection)
    {
        base.Setup(collection);

        Transaction transaction = TransactionHelper.Create(true);

        RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Trilight;
        transaction.AddIfNotNull(UMI3DCollaborationEnvironment.Instance.objectAmbientIntensity.SetValue(this.intensity));
        RenderSettings.ambientIntensity = this.intensity;
        transaction.AddIfNotNull(UMI3DCollaborationEnvironment.Instance.objectSkyColor.SetValue(this.skyColor));
        RenderSettings.ambientSkyColor = this.skyColor;
        transaction.AddIfNotNull(UMI3DCollaborationEnvironment.Instance.objectHorizonColor.SetValue(this.horizonColor));
        RenderSettings.ambientEquatorColor = this.horizonColor;
        transaction.AddIfNotNull(UMI3DCollaborationEnvironment.Instance.objectGroundColor.SetValue(this.groundColor));
        RenderSettings.ambientGroundColor = this.groundColor;
        transaction.AddIfNotNull(UMI3DCollaborationEnvironment.Instance.objectAmbientType.SetValue(umi3d.common.AmbientTypeConverter.Convert(this.ambientType)));
        RenderSettings.ambientGroundColor = this.groundColor;

        TransactionHelper.Dispatch(transaction);
    }

    #region Setters

    private Operation SetIntensity(float f, bool update = true)
    {
        Operation operation = null;

        if (f != this.intensity)
        {
            this.intensity = f;

            operation = UMI3DCollaborationEnvironment.Instance.objectAmbientIntensity.SetValue(this.intensity);
            RenderSettings.ambientIntensity = this.intensity;

            OnValueChange();

            if (update)
                PlayAPI.OnComponentModified(this);
        }

        return operation;
    }

    private Operation SetAmbientType(umi3d.common.AmbientType type, bool update = true)
    {
        Operation operation = null;

        if (type != this.ambientType)
        {
            this.ambientType = type;

            operation = UMI3DCollaborationEnvironment.Instance.objectAmbientType.SetValue(umi3d.common.AmbientTypeConverter.Convert(this.ambientType));
            RenderSettings.ambientMode = umi3d.common.AmbientTypeConverter.Convert(this.ambientType);

            OnValueChange();

            if (update)
                PlayAPI.OnComponentModified(this);
        }

        return operation;
    }

    #region SkyColor

    private Operation SetSkyColor(Color c, bool update = true)
    {
        Operation operation = null;

        if (c != this.skyColor)
        {
            this.skyColor = c;

            operation = UMI3DCollaborationEnvironment.Instance.objectSkyColor.SetValue(this.skyColor);
            RenderSettings.ambientSkyColor = this.skyColor;

            OnValueChange();

            if (update)
                PlayAPI.OnComponentModified(this);
        }

        return operation;
    }

    private Operation SetSkyColorRed(float f, bool update = true)
    {
        Operation operation = null;

        if (f != this.skyColor.r)
        {
            this.skyColor.r = f;

            operation = UMI3DCollaborationEnvironment.Instance.objectSkyColor.SetValue(this.skyColor);
            RenderSettings.ambientSkyColor = this.skyColor;

            OnValueChange();

            if (update)
                PlayAPI.OnComponentModified(this);
        }

        return operation;
    }

    private Operation SetSkyColorGreen(float f, bool update = true)
    {
        Operation operation = null;

        if (f != this.skyColor.g)
        {
            this.skyColor.g = f;

            operation = UMI3DCollaborationEnvironment.Instance.objectSkyColor.SetValue(this.skyColor);
            RenderSettings.ambientSkyColor = this.skyColor;

            OnValueChange();

            if (update)
                PlayAPI.OnComponentModified(this);
        }

        return operation;
    }

    private Operation SetSkyColorBlue(float f, bool update = true)
    {
        Operation operation = null;

        if (f != this.skyColor.b)
        {
            this.skyColor.b = f;

            operation = UMI3DCollaborationEnvironment.Instance.objectSkyColor.SetValue(this.skyColor);
            RenderSettings.ambientSkyColor = this.skyColor;

            OnValueChange();

            if (update)
                PlayAPI.OnComponentModified(this);
        }

        return operation;
    }

    #endregion

    #region HorizonColor

    private Operation SetHorizonColor(Color c, bool update = true)
    {
        Operation operation = null;

        if (c != this.horizonColor)
        {
            this.horizonColor = c;

            operation = UMI3DCollaborationEnvironment.Instance.objectHorizonColor.SetValue(this.horizonColor);
            RenderSettings.ambientEquatorColor = this.horizonColor;

            OnValueChange();

            if (update)
                PlayAPI.OnComponentModified(this);
        }

        return operation;
    }

    private Operation SetHorizonColorRed(float f, bool update = true)
    {
        Operation operation = null;

        if (f != this.horizonColor.r)
        {
            this.horizonColor.r = f;

            operation = UMI3DCollaborationEnvironment.Instance.objectHorizonColor.SetValue(this.horizonColor);
            RenderSettings.ambientEquatorColor = this.horizonColor;

            OnValueChange();

            if (update)
                PlayAPI.OnComponentModified(this);
        }

        return operation;
    }

    private Operation SetHorizonColorGreen(float f, bool update = true)
    {
        Operation operation = null;

        if (f != this.horizonColor.g)
        {
            this.horizonColor.g = f;

            operation = UMI3DCollaborationEnvironment.Instance.objectHorizonColor.SetValue(this.horizonColor);
            RenderSettings.ambientEquatorColor = this.horizonColor;

            OnValueChange();

            if (update)
                PlayAPI.OnComponentModified(this);
        }

        return operation;
    }

    private Operation SetHorizonColorBlue(float f, bool update = true)
    {
        Operation operation = null;

        if (f != this.horizonColor.b)
        {
            this.horizonColor.b = f;

            operation = UMI3DCollaborationEnvironment.Instance.objectHorizonColor.SetValue(this.horizonColor);
            RenderSettings.ambientEquatorColor = this.horizonColor;

            OnValueChange();

            if (update)
                PlayAPI.OnComponentModified(this);
        }

        return operation;
    }

    #endregion

    #region GroundColor

    private Operation SetGroundColor(Color c, bool update = true)
    {
        Operation operation = null;

        if (c != this.groundColor)
        {
            this.groundColor = c;

            operation = UMI3DCollaborationEnvironment.Instance.objectGroundColor.SetValue(this.groundColor);
            RenderSettings.ambientGroundColor = this.groundColor;

            OnValueChange();

            if (update)
                PlayAPI.OnComponentModified(this);
        }

        return operation;
    }

    private Operation SetGroundColorRed(float f, bool update = true)
    {
        Operation operation = null;

        if (f != this.groundColor.r)
        {
            this.groundColor.r = f;

            operation = UMI3DCollaborationEnvironment.Instance.objectGroundColor.SetValue(this.groundColor);
            RenderSettings.ambientGroundColor = this.groundColor;

            OnValueChange();

            if (update)
                PlayAPI.OnComponentModified(this);
        }

        return operation;
    }

    private Operation SetGroundColorGreen(float f, bool update = true)
    {
        Operation operation = null;

        if (f != this.groundColor.g)
        {
            this.groundColor.g = f;

            operation = UMI3DCollaborationEnvironment.Instance.objectGroundColor.SetValue(this.groundColor);
            RenderSettings.ambientGroundColor = this.groundColor;

            OnValueChange();

            if (update)
                PlayAPI.OnComponentModified(this);
        }

        return operation;
    }

    private Operation SetGroundColorBlue(float f, bool update = true)
    {
        Operation operation = null;

        if (f != this.groundColor.b)
        {
            this.groundColor.b = f;

            operation = UMI3DCollaborationEnvironment.Instance.objectGroundColor.SetValue(this.groundColor);
            RenderSettings.ambientGroundColor = this.groundColor;

            OnValueChange();

            if (update)
                PlayAPI.OnComponentModified(this);
        }

        return operation;
    }

    #endregion

    #endregion

    public override void ReceiveMessage(AbstractComponentMessage message)
    {
        Transaction transaction;
        switch (message)
        {
            case InformationAmbientSettingsMessage msg:
                transaction = TransactionHelper.Create(true);

                transaction.AddIfNotNull(SetIntensity(msg.intensity, false));
                transaction.AddIfNotNull(SetSkyColor(msg.skyColor, false));
                transaction.AddIfNotNull(SetHorizonColor(msg.horizonColor, false));
                transaction.AddIfNotNull(SetGroundColor(msg.groundColor, false));
                transaction.AddIfNotNull(SetAmbientType(msg.ambientType, false));

                TransactionHelper.Dispatch(transaction);

                PlayAPI.OnComponentModified(this);

                break;
            case SetIntensityAmbientSettingsMessage msg:
                transaction = TransactionHelper.Create(true);

                transaction.AddIfNotNull(SetIntensity(msg.intensity));

                TransactionHelper.Dispatch(transaction);

                break;
            case SetSkyColorAmbientSettingsMessage msg:
                Color sky = TwinPlayer.VerifyColor(msg.skyColor, this.skyColor);
                transaction = TransactionHelper.Create(true);

                transaction.AddIfNotNull(SetSkyColor(sky));

                TransactionHelper.Dispatch(transaction);

                break;
            case SetSkyColorRedAmbientSettingsMessage msg:
                transaction = TransactionHelper.Create(true);

                transaction.AddIfNotNull(SetSkyColorRed(msg.red));

                TransactionHelper.Dispatch(transaction);

                break;
            case SetSkyColorGreenAmbientSettingsMessage msg:
                transaction = TransactionHelper.Create(true);

                transaction.AddIfNotNull(SetSkyColorGreen(msg.green));

                TransactionHelper.Dispatch(transaction);

                break;
            case SetSkyColorBlueAmbientSettingsMessage msg:
                transaction = TransactionHelper.Create(true);

                transaction.AddIfNotNull(SetSkyColorBlue(msg.blue));

                TransactionHelper.Dispatch(transaction);

                break;
            case SetHorizonColorAmbientSettingsMessage msg:
                Color horizon = TwinPlayer.VerifyColor(msg.horizonColor, this.horizonColor);
                transaction = TransactionHelper.Create(true);

                transaction.AddIfNotNull(SetHorizonColor(horizon));

                TransactionHelper.Dispatch(transaction);

                break;
            case SetHorizonColorRedAmbientSettingsMessage msg:
                transaction = TransactionHelper.Create(true);

                transaction.AddIfNotNull(SetHorizonColorRed(msg.red));

                TransactionHelper.Dispatch(transaction);

                break;
            case SetHorizonColorGreenAmbientSettingsMessage msg:
                transaction = TransactionHelper.Create(true);

                transaction.AddIfNotNull(SetHorizonColorGreen(msg.green));

                TransactionHelper.Dispatch(transaction);

                break;
            case SetHorizonColorBlueAmbientSettingsMessage msg:
                transaction = TransactionHelper.Create(true);

                transaction.AddIfNotNull(SetHorizonColorBlue(msg.blue));

                TransactionHelper.Dispatch(transaction);

                break;
            case SetGroundColorAmbientSettingsMessage msg:
                Color ground = TwinPlayer.VerifyColor(msg.groundColor, this.groundColor);
                transaction = TransactionHelper.Create(true);

                transaction.AddIfNotNull(SetGroundColor(ground));

                TransactionHelper.Dispatch(transaction);

                break;
            case SetGroundColorRedAmbientSettingsMessage msg:
                transaction = TransactionHelper.Create(true);

                transaction.AddIfNotNull(SetGroundColorRed(msg.red));

                TransactionHelper.Dispatch(transaction);

                break;
            case SetGroundColorGreenAmbientSettingsMessage msg:
                transaction = TransactionHelper.Create(true);

                transaction.AddIfNotNull(SetGroundColorGreen(msg.green));

                TransactionHelper.Dispatch(transaction);

                break;
            case SetGroundColorBlueAmbientSettingsMessage msg:
                transaction = TransactionHelper.Create(true);

                transaction.AddIfNotNull(SetGroundColorBlue(msg.blue));

                TransactionHelper.Dispatch(transaction);

                break;
            case SetTypeAmbientSettingsMessage msg:
                transaction = TransactionHelper.Create(true);

                transaction.AddIfNotNull(SetAmbientType(msg.ambientType));

                TransactionHelper.Dispatch(transaction);

                break;
            default:
                Console.Log(new MessageUnknownForComponent(message, this), false);
                break;
        }
    }

    public override AbstractComponentMessage GetInformation()
    {
        return new InformationAmbientSettingsMessage
        {
            intensity = this.intensity,
            skyColor = this.skyColor,
            horizonColor = this.horizonColor,
            groundColor = this.groundColor,
            ambientType = this.ambientType
        };
    }
}

public class SetIntensityAmbientSettingsMessage : AbstractComponentMessage
{
    public float intensity;
}

public class SetTypeAmbientSettingsMessage : AbstractComponentMessage
{
    public umi3d.common.AmbientType ambientType = umi3d.common.AmbientType.Gradient;
}

public class SetSkyColorAmbientSettingsMessage : AbstractComponentMessage
{
    public SerializableColor skyColor;
}

public class SetSkyColorRedAmbientSettingsMessage : AbstractComponentMessage
{
    public float red;
}

public class SetSkyColorGreenAmbientSettingsMessage : AbstractComponentMessage
{
    public float green;
}

public class SetSkyColorBlueAmbientSettingsMessage : AbstractComponentMessage
{
    public float blue;
}

public class SetHorizonColorAmbientSettingsMessage : AbstractComponentMessage
{
    public SerializableColor horizonColor;
}

public class SetHorizonColorRedAmbientSettingsMessage : AbstractComponentMessage
{
    public float red;
}

public class SetHorizonColorGreenAmbientSettingsMessage : AbstractComponentMessage
{
    public float green;
}

public class SetHorizonColorBlueAmbientSettingsMessage : AbstractComponentMessage
{
    public float blue;
}

public class SetGroundColorAmbientSettingsMessage : AbstractComponentMessage
{
    public SerializableColor groundColor;
}

public class SetGroundColorRedAmbientSettingsMessage : AbstractComponentMessage
{
    public float red;
}

public class SetGroundColorGreenAmbientSettingsMessage : AbstractComponentMessage
{
    public float green;
}

public class SetGroundColorBlueAmbientSettingsMessage : AbstractComponentMessage
{
    public float blue;
}

public class InformationAmbientSettingsMessage : AbstractComponentMessage
{
    public float intensity = 1;

    public SerializableColor skyColor = new Color(135f / 255f, 135f / 255f, 135f / 255f);
    public SerializableColor horizonColor = new Color(79f / 255f, 79f / 255f, 79f / 255f);
    public SerializableColor groundColor = new Color(3f / 255f, 3f / 255f, 3f / 255f);

    public umi3d.common.AmbientType ambientType = umi3d.common.AmbientType.Gradient;
}