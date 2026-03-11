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
        return new ComponentSpotLight(UMI3DLight, light);
    }

    public override void _Clone(AbstractComponent cloned)
    {

    }

    public override void ReceiveMessage(AbstractComponentMessage message)
    {
        Transaction transaction = TransactionHelper.Create(true);

        if (message is InformationSpotLightMessage)
        {
            light.color = ((InformationSpotLightMessage)message).color;
            transaction.AddIfNotNull(UMI3DLight.objectLightColor.SetValue(light.color));
            light.range = ((InformationSpotLightMessage)message).range;
            transaction.AddIfNotNull(UMI3DLight.objectLightRange.SetValue(light.range));
            spotAngle = ((InformationSpotLightMessage)message).spotAngle;
            light.spotAngle = spotAngle;
            transaction.AddIfNotNull(UMI3DLight.objectLightSpot.SetValue(new KHR_lights_punctual.KHR_spot() { outerConeAngle = spotAngle }));
            light.intensity = ((InformationSpotLightMessage)message).intensity;
            transaction.AddIfNotNull(UMI3DLight.objectLightIntensity.SetValue(light.intensity));
            //light.lightShadowType.SetValue(((InformationSpotLightMessage)message).shadowType);

            PlayAPI.OnComponentModified(this);
        }
        else if (message is SetColorRedSpotLightMessage)
        {
            Color color = light.color;
            color.r = ((SetColorRedSpotLightMessage)message).red;
            light.color = color;
            transaction.AddIfNotNull(UMI3DLight.objectLightColor.SetValue(color));

            PlayAPI.OnComponentModified(this);
        }
        else if (message is SetColorGreenSpotLightMessage)
        {
            Color color = light.color;
            color.g = ((SetColorGreenSpotLightMessage)message).green;
            light.color = color;
            transaction.AddIfNotNull(UMI3DLight.objectLightColor.SetValue(color));

            PlayAPI.OnComponentModified(this);
        }
        else if (message is SetColorBlueSpotLightMessage)
        {
            Color color = light.color;
            color.b = ((SetColorBlueSpotLightMessage)message).blue;
            light.color = color;
            transaction.AddIfNotNull(UMI3DLight.objectLightColor.SetValue(color));

            PlayAPI.OnComponentModified(this);
        }
        else if (message is SetColorAlphaSpotLightMessage)
        {
            Color color = light.color;
            color.a = ((SetColorAlphaSpotLightMessage)message).alpha;
            light.color = color;
            transaction.AddIfNotNull(UMI3DLight.objectLightColor.SetValue(color));

            PlayAPI.OnComponentModified(this);
        }
        else if (message is SetColorSpotLightMessage)
        {
            light.color = ((SetColorSpotLightMessage)message).color;
            transaction.AddIfNotNull(UMI3DLight.objectLightColor.SetValue(light.color));

            PlayAPI.OnComponentModified(this);
        }
        else if (message is SetRangeSpotLightMessage)
        {
            light.range = ((SetRangeSpotLightMessage)message).range;
            transaction.AddIfNotNull(UMI3DLight.objectLightRange.SetValue(light.range));

            PlayAPI.OnComponentModified(this);
        }
        else if (message is SetSpotAngleSpotLightMessage)
        {
            spotAngle = ((SetSpotAngleSpotLightMessage)message).spotAngle;
            light.spotAngle = spotAngle;
            transaction.AddIfNotNull(UMI3DLight.objectLightSpot.SetValue(new KHR_lights_punctual.KHR_spot() { outerConeAngle = spotAngle }));

            PlayAPI.OnComponentModified(this);
        }
        else if (message is SetIntensitySpotLightMessage)
        {
            light.intensity = ((SetIntensitySpotLightMessage)message).intensity;
            transaction.AddIfNotNull(UMI3DLight.objectLightIntensity.SetValue(light.intensity));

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
        return new InformationSpotLightMessage { color = light.color, range = light.range, spotAngle = spotAngle, intensity = light.intensity/*, shadowType = light.lightShadowType.GetValue()*/ };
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