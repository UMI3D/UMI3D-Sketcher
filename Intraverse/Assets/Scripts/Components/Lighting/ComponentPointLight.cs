using DigitalTwinMaker;
using DigitalTwinMaker.Scene;
using umi3d.common;
using umi3d.edk;
using UnityEngine;

[HiddenComponent(true, false)]
[ComponentLabel("Point Light")]
public class ComponentPointLight : ComponentLight
{
    public ComponentPointLight(UMI3DKHRLight UMI3DLight, Light light)
        : base(UMI3DLight, light)
    {

    }
    protected override AbstractComponent Clone_CreateEmptyComponent()
    {
        Console.Log("Clone() shouldn't be called for the PointLight Component.", LOG_SEVERITY.High);
        return new ComponentPointLight(UMI3DLight, light);
    }

    public override void _Clone(AbstractComponent cloned)
    {
    }

    public override void ReceiveMessage(AbstractComponentMessage message)
    {
        Transaction transaction = TransactionHelper.Create(true);

        if (message is InformationPointLightMessage)
        {
            light.color = ((InformationPointLightMessage)message).color;
            transaction.AddIfNotNull(UMI3DLight.objectLightColor.SetValue(light.color));
            light.range = ((InformationPointLightMessage)message).range;
            transaction.AddIfNotNull(UMI3DLight.objectLightRange.SetValue(light.range));
            light.intensity = ((InformationPointLightMessage)message).intensity;
            transaction.AddIfNotNull(UMI3DLight.objectLightIntensity.SetValue(light.intensity));
            //light.lightShadowType.SetValue(((InformationPointLightMessage)message).shadowType);

            PlayAPI.OnComponentModified(this);
        }
        else if (message is SetColorRedPointLightMessage)
        {
            Color color = light.color;
            color.r = ((SetColorRedPointLightMessage)message).red;
            light.color = color;
            transaction.AddIfNotNull(UMI3DLight.objectLightColor.SetValue(color));

            PlayAPI.OnComponentModified(this);
        }
        else if (message is SetColorGreenPointLightMessage)
        {
            Color color = light.color;
            color.g = ((SetColorGreenPointLightMessage)message).green;
            light.color = color;
            transaction.AddIfNotNull(UMI3DLight.objectLightColor.SetValue(color));

            PlayAPI.OnComponentModified(this);
        }
        else if (message is SetColorBluePointLightMessage)
        {
            Color color = light.color;
            color.b = ((SetColorBluePointLightMessage)message).blue;
            light.color = color;
            transaction.AddIfNotNull(UMI3DLight.objectLightColor.SetValue(color));

            PlayAPI.OnComponentModified(this);
        }
        else if (message is SetColorAlphaPointLightMessage)
        {
            Color color = light.color;
            color.a = ((SetColorAlphaPointLightMessage)message).alpha;
            light.color = color;
            transaction.AddIfNotNull(UMI3DLight.objectLightColor.SetValue(color));

            PlayAPI.OnComponentModified(this);
        }
        else if (message is SetColorPointLightMessage)
        {
            light.color = ((SetColorPointLightMessage)message).color;
            transaction.AddIfNotNull(UMI3DLight.objectLightColor.SetValue(light.color));

            PlayAPI.OnComponentModified(this);
        }
        else if (message is SetRangePointLightMessage)
        {
            light.range = ((SetRangePointLightMessage)message).range;
            transaction.AddIfNotNull(UMI3DLight.objectLightRange.SetValue(light.range));

            PlayAPI.OnComponentModified(this);
        }
        else if (message is SetIntensityPointLightMessage)
        {
            light.intensity = ((SetIntensityPointLightMessage)message).intensity;
            transaction.AddIfNotNull(UMI3DLight.objectLightIntensity.SetValue(light.intensity));

            PlayAPI.OnComponentModified(this);
        }
        else if (message is SetShadowTypePointLightMessage)
        {
            //TransactionManager.Add(light.lightShadowType.SetValue(((SetShadowTypePointLightMessage)message).shadowType),false,0);

            PlayAPI.OnComponentModified(this);
        }
        else
            Console.Log(new MessageUnknownForComponent(message, this), false);

        TransactionHelper.Dispatch(transaction);
    }

    public override AbstractComponentMessage GetInformation()
    {
        return new InformationPointLightMessage { color = light.color, range = light.range, intensity = light.intensity/*, shadowType = light.lightShadowType.GetValue()*/ };
    }
}

public class SetColorRedPointLightMessage : AbstractComponentMessage
{
    public float red;
}

public class SetColorGreenPointLightMessage : AbstractComponentMessage
{
    public float green;
}

public class SetColorBluePointLightMessage : AbstractComponentMessage
{
    public float blue;
}

public class SetColorAlphaPointLightMessage : AbstractComponentMessage
{
    public float alpha;
}

public class SetColorPointLightMessage : AbstractComponentMessage
{
    public Gfi.Utils.Json.SerializableColor color;
}

public class SetRangePointLightMessage : AbstractComponentMessage
{
    public float range;
}

public class SetIntensityPointLightMessage : AbstractComponentMessage
{
    public float intensity;
}

public class SetShadowTypePointLightMessage : AbstractComponentMessage
{
    public ShadowType shadowType;
}

public class InformationPointLightMessage : AbstractComponentMessage
{
    public Gfi.Utils.Json.SerializableColor color;
    public float range;
    public float intensity;
    public ShadowType shadowType;
}