using DigitalTwinMaker;
using DigitalTwinMaker.Scene;
using umi3d.common;
using umi3d.edk;
using UnityEngine;

[HiddenComponent(true, false)]
[ComponentLabel("Directional Light")]
public class ComponentDirectionalLight : ComponentLight
{
    public ComponentDirectionalLight(UMI3DKHRLight UMI3DLight, Light light)
        : base(UMI3DLight, light)
    {

    }

    protected override AbstractComponent Clone_CreateEmptyComponent()
    {
        Console.Log("Clone() shouldn't be called for the DirectionalLight Component.", LOG_SEVERITY.High);
        return new ComponentDirectionalLight(UMI3DLight, light);
    }

    public override void _Clone(AbstractComponent cloned)
    {
    }

    public override void ReceiveMessage(AbstractComponentMessage message)
    {
        Transaction transaction = TransactionHelper.Create(true);

        if (message is InformationDirectionalLightMessage)
        {
            light.color = ((InformationDirectionalLightMessage)message).color;
            transaction.AddIfNotNull(UMI3DLight.objectLightColor.SetValue(light.color));
            light.intensity = ((InformationDirectionalLightMessage)message).intensity;
            transaction.AddIfNotNull(UMI3DLight.objectLightIntensity.SetValue(light.intensity));
            //light.li.SetValue(((InformationDirectionalLightMessage)message).bounceIntensity);
            //light.li.SetValue(((InformationDirectionalLightMessage)message).shadowType);



            PlayAPI.OnComponentModified(this);
        }
        else if (message is SetColorRedDirectionalLightMessage)
        {
            Color color = light.color;
            color.r = ((SetColorRedDirectionalLightMessage)message).red;
            light.color = color;
            transaction.AddIfNotNull(UMI3DLight.objectLightColor.SetValue(color));

            PlayAPI.OnComponentModified(this);
        }
        else if (message is SetColorGreenDirectionalLightMessage)
        {
            Color color = light.color;
            color.g = ((SetColorGreenDirectionalLightMessage)message).green;
            light.color = color;
            transaction.AddIfNotNull(UMI3DLight.objectLightColor.SetValue(color));

            PlayAPI.OnComponentModified(this);
        }
        else if (message is SetColorBlueDirectionalLightMessage)
        {
            Color color = light.color;
            color.b = ((SetColorBlueDirectionalLightMessage)message).blue;
            light.color = color;
            transaction.AddIfNotNull(UMI3DLight.objectLightColor.SetValue(color));

            PlayAPI.OnComponentModified(this);
        }
        else if (message is SetColorAlphaDirectionalLightMessage)
        {
            Color color = light.color;
            color.a = ((SetColorAlphaDirectionalLightMessage)message).alpha;
            light.color = color;
            transaction.AddIfNotNull(UMI3DLight.objectLightColor.SetValue(color));

            PlayAPI.OnComponentModified(this);
        }
        else if (message is SetColorDirectionalLightMessage)
        {
            light.color = ((SetColorDirectionalLightMessage)message).color;
            transaction.AddIfNotNull(UMI3DLight.objectLightColor.SetValue(light.color));

            PlayAPI.OnComponentModified(this);
        }
        else if (message is SetIntensityDirectionalLightMessage)
        {
            light.intensity = ((SetIntensityDirectionalLightMessage)message).intensity;
            transaction.AddIfNotNull(UMI3DLight.objectLightIntensity.SetValue(light.intensity));

            PlayAPI.OnComponentModified(this);
        }
        else if (message is SetBounceIntensityDirectionalLightMessage)
        {
            //TransactionManager.Add(light.lightBounceIntensity.SetValue(((SetBounceIntensityDirectionalLightMessage)message).bounceIntensity),false,0);

            PlayAPI.OnComponentModified(this);
        }
        else if (message is SetShadowTypeDirectionalLightMessage)
        {
            //TransactionManager.Add(light.lightShadowType.SetValue(((SetShadowTypeDirectionalLightMessage)message).shadowType),false,0);

            PlayAPI.OnComponentModified(this);
        }
        else
            Console.Log(new MessageUnknownForComponent(message, this), false);

        TransactionHelper.Dispatch(transaction);
    }

    public override AbstractComponentMessage GetInformation()
    {
        return new InformationDirectionalLightMessage { color = light.color, intensity = light.intensity, /*bounceIntensity = light.lightBounceIntensity.GetValue(), shadowType = light.lightShadowType.GetValue()*/ };
    }
}

public class SetColorRedDirectionalLightMessage : AbstractComponentMessage
{
    public float red;
}

public class SetColorGreenDirectionalLightMessage : AbstractComponentMessage
{
    public float green;
}

public class SetColorBlueDirectionalLightMessage : AbstractComponentMessage
{
    public float blue;
}

public class SetColorAlphaDirectionalLightMessage : AbstractComponentMessage
{
    public float alpha;
}

public class SetColorDirectionalLightMessage : AbstractComponentMessage
{
    public Gfi.Utils.Json.SerializableColor color;
}

public class SetIntensityDirectionalLightMessage : AbstractComponentMessage
{
    public float intensity;
}

public class SetBounceIntensityDirectionalLightMessage : AbstractComponentMessage
{
    public float bounceIntensity;
}

public class SetShadowTypeDirectionalLightMessage : AbstractComponentMessage
{
    public ShadowType shadowType;
}

public class InformationDirectionalLightMessage : AbstractComponentMessage
{
    public Gfi.Utils.Json.SerializableColor color;
    public float intensity;
    public float bounceIntensity;
    public ShadowType shadowType;
}