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
        return new ComponentPointLight(this.UMI3DLight, this.light);
    }

    public override void _Clone(AbstractComponent cloned)
    {
    }

    public override void ReceiveMessage(AbstractComponentMessage message)
    {
        Transaction transaction = TransactionHelper.Create(true);

        if (message is InformationPointLightMessage)
        {
            this.light.color = ((InformationPointLightMessage)message).color;
            transaction.AddIfNotNull(this.UMI3DLight.objectLightColor.SetValue(this.light.color));
            this.light.range = ((InformationPointLightMessage)message).range;
            transaction.AddIfNotNull(this.UMI3DLight.objectLightRange.SetValue(this.light.range));
            this.light.intensity = ((InformationPointLightMessage)message).intensity;
            transaction.AddIfNotNull(this.UMI3DLight.objectLightIntensity.SetValue(this.light.intensity));
            //light.lightShadowType.SetValue(((InformationPointLightMessage)message).shadowType);

            PlayAPI.OnComponentModified(this);
        }
        else if (message is SetColorRedPointLightMessage)
        {
            Color color = this.light.color;
            color.r = ((SetColorRedPointLightMessage)message).red;
            this.light.color = color;
            transaction.AddIfNotNull(this.UMI3DLight.objectLightColor.SetValue(color));

            PlayAPI.OnComponentModified(this);
        }
        else if (message is SetColorGreenPointLightMessage)
        {
            Color color = this.light.color;
            color.g = ((SetColorGreenPointLightMessage)message).green;
            this.light.color = color;
            transaction.AddIfNotNull(this.UMI3DLight.objectLightColor.SetValue(color));

            PlayAPI.OnComponentModified(this);
        }
        else if (message is SetColorBluePointLightMessage)
        {
            Color color = this.light.color;
            color.b = ((SetColorBluePointLightMessage)message).blue;
            this.light.color = color;
            transaction.AddIfNotNull(this.UMI3DLight.objectLightColor.SetValue(color));

            PlayAPI.OnComponentModified(this);
        }
        else if (message is SetColorAlphaPointLightMessage)
        {
            Color color = this.light.color;
            color.a = ((SetColorAlphaPointLightMessage)message).alpha;
            this.light.color = color;
            transaction.AddIfNotNull(this.UMI3DLight.objectLightColor.SetValue(color));

            PlayAPI.OnComponentModified(this);
        }
        else if (message is SetColorPointLightMessage)
        {
            this.light.color = ((SetColorPointLightMessage)message).color;
            transaction.AddIfNotNull(this.UMI3DLight.objectLightColor.SetValue(this.light.color));

            PlayAPI.OnComponentModified(this);
        }
        else if (message is SetRangePointLightMessage)
        {
            this.light.range = ((SetRangePointLightMessage)message).range;
            transaction.AddIfNotNull(this.UMI3DLight.objectLightRange.SetValue(this.light.range));

            PlayAPI.OnComponentModified(this);
        }
        else if (message is SetIntensityPointLightMessage)
        {
            this.light.intensity = ((SetIntensityPointLightMessage)message).intensity;
            transaction.AddIfNotNull(this.UMI3DLight.objectLightIntensity.SetValue(this.light.intensity));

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
        return new InformationPointLightMessage { color = this.light.color, range = this.light.range, intensity = this.light.intensity/*, shadowType = light.lightShadowType.GetValue()*/ };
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