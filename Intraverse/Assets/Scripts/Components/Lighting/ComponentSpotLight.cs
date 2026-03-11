using DigitalTwinMaker;
using DigitalTwinMaker.Scene;
using umi3d.common;
using umi3d.edk;
using UnityEngine;

[HiddenComponent(true, false)]
[ComponentLabel("Spot Light")]
public class ComponentSpotLight : ComponentLight
{
    private float spotAngle = 55;

    public ComponentSpotLight(UMI3DKHRLight UMI3DLight, Light light)
        : base(UMI3DLight, light)
    {

    }

    protected override AbstractComponent Clone_CreateEmptyComponent()
    {
        Console.Log("Clone() shouldn't be called for the SpotLight Component.", LOG_SEVERITY.High);
        return new ComponentSpotLight(this.UMI3DLight, this.light);
    }

    public override void _Clone(AbstractComponent cloned)
    {

    }

    public override void ReceiveMessage(AbstractComponentMessage message)
    {
        Transaction transaction = TransactionHelper.Create(true);

        if (message is InformationSpotLightMessage)
        {
            this.light.color = ((InformationSpotLightMessage)message).color;
            transaction.AddIfNotNull(this.UMI3DLight.objectLightColor.SetValue(this.light.color));
            this.light.range = ((InformationSpotLightMessage)message).range;
            transaction.AddIfNotNull(this.UMI3DLight.objectLightRange.SetValue(this.light.range));
            this.spotAngle = ((InformationSpotLightMessage)message).spotAngle;
            this.light.spotAngle = this.spotAngle;
            transaction.AddIfNotNull(this.UMI3DLight.objectLightSpot.SetValue(new KHR_lights_punctual.KHR_spot() { outerConeAngle = this.spotAngle }));
            this.light.intensity = ((InformationSpotLightMessage)message).intensity;
            transaction.AddIfNotNull(this.UMI3DLight.objectLightIntensity.SetValue(this.light.intensity));
            //light.lightShadowType.SetValue(((InformationSpotLightMessage)message).shadowType);

            PlayAPI.OnComponentModified(this);
        }
        else if (message is SetColorRedSpotLightMessage)
        {
            Color color = this.light.color;
            color.r = ((SetColorRedSpotLightMessage)message).red;
            this.light.color = color;
            transaction.AddIfNotNull(this.UMI3DLight.objectLightColor.SetValue(color));

            PlayAPI.OnComponentModified(this);
        }
        else if (message is SetColorGreenSpotLightMessage)
        {
            Color color = this.light.color;
            color.g = ((SetColorGreenSpotLightMessage)message).green;
            this.light.color = color;
            transaction.AddIfNotNull(this.UMI3DLight.objectLightColor.SetValue(color));

            PlayAPI.OnComponentModified(this);
        }
        else if (message is SetColorBlueSpotLightMessage)
        {
            Color color = this.light.color;
            color.b = ((SetColorBlueSpotLightMessage)message).blue;
            this.light.color = color;
            transaction.AddIfNotNull(this.UMI3DLight.objectLightColor.SetValue(color));

            PlayAPI.OnComponentModified(this);
        }
        else if (message is SetColorAlphaSpotLightMessage)
        {
            Color color = this.light.color;
            color.a = ((SetColorAlphaSpotLightMessage)message).alpha;
            this.light.color = color;
            transaction.AddIfNotNull(this.UMI3DLight.objectLightColor.SetValue(color));

            PlayAPI.OnComponentModified(this);
        }
        else if (message is SetColorSpotLightMessage)
        {
            this.light.color = ((SetColorSpotLightMessage)message).color;
            transaction.AddIfNotNull(this.UMI3DLight.objectLightColor.SetValue(this.light.color));

            PlayAPI.OnComponentModified(this);
        }
        else if (message is SetRangeSpotLightMessage)
        {
            this.light.range = ((SetRangeSpotLightMessage)message).range;
            transaction.AddIfNotNull(this.UMI3DLight.objectLightRange.SetValue(this.light.range));

            PlayAPI.OnComponentModified(this);
        }
        else if (message is SetSpotAngleSpotLightMessage)
        {
            this.spotAngle = ((SetSpotAngleSpotLightMessage)message).spotAngle;
            this.light.spotAngle = this.spotAngle;
            transaction.AddIfNotNull(this.UMI3DLight.objectLightSpot.SetValue(new KHR_lights_punctual.KHR_spot() { outerConeAngle = this.spotAngle }));

            PlayAPI.OnComponentModified(this);
        }
        else if (message is SetIntensitySpotLightMessage)
        {
            this.light.intensity = ((SetIntensitySpotLightMessage)message).intensity;
            transaction.AddIfNotNull(this.UMI3DLight.objectLightIntensity.SetValue(this.light.intensity));

            PlayAPI.OnComponentModified(this);
        }
        else if (message is SetShadowTypeSpotLightMessage)
        {
            //transaction.AddIfNotNull(light.lightShadowType.SetValue(((SetShadowTypeSpotLightMessage)message).shadowType));

            PlayAPI.OnComponentModified(this);
        }
        else
            Console.Log(new MessageUnknownForComponent(message, this), false);

        TransactionHelper.Dispatch(transaction);
    }

    public override AbstractComponentMessage GetInformation()
    {
        return new InformationSpotLightMessage { color = this.light.color, range = this.light.range, spotAngle = this.spotAngle, intensity = this.light.intensity/*, shadowType = light.lightShadowType.GetValue()*/ };
    }
}

public class SetColorRedSpotLightMessage : AbstractComponentMessage
{
    public float red;
}

public class SetColorGreenSpotLightMessage : AbstractComponentMessage
{
    public float green;
}

public class SetColorBlueSpotLightMessage : AbstractComponentMessage
{
    public float blue;
}

public class SetColorAlphaSpotLightMessage : AbstractComponentMessage
{
    public float alpha;
}

public class SetColorSpotLightMessage : AbstractComponentMessage
{
    public Gfi.Utils.Json.SerializableColor color;
}

public class SetRangeSpotLightMessage : AbstractComponentMessage
{
    public float range;
}

public class SetSpotAngleSpotLightMessage : AbstractComponentMessage
{
    public float spotAngle;
}

public class SetIntensitySpotLightMessage : AbstractComponentMessage
{
    public float intensity;
}

public class SetShadowTypeSpotLightMessage : AbstractComponentMessage
{
    public ShadowType shadowType;
}

public class InformationSpotLightMessage : AbstractComponentMessage
{
    public Gfi.Utils.Json.SerializableColor color;
    public float range;
    public float spotAngle;
    public float intensity;
    public ShadowType shadowType;
}