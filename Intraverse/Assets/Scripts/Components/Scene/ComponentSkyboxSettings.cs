using DigitalTwinMaker;
using DigitalTwinMaker.Connector;
using DigitalTwinMaker.Scene;
using System.Collections.Generic;
using umi3d.common;
using umi3d.edk;
using UnityEngine;

[ComponentLabel("Skybox")]
[HiddenComponent(true, false)]
public class ComponentSkyboxSettings : AbstractComponent
{
    public static ComponentSkyboxSettings Instance { get; private set; }

    #region Fields

    /// <summary>
    /// Format of <see cref="skybox"/>
    /// </summary>
    private SkyboxType skyboxType = SkyboxType.Equirectangular;

    /// <summary>
    /// Skybox image (jpg or png);
    /// </summary>
    private ResourceInformation skybox = null;

    /// <summary>
    /// Rotation of <see cref="skybox"/>.
    /// </summary>
    private float rotation = 0;

    #endregion

    #region Methods

    public override void Setup(IComponentCollection collection)
    {
        base.Setup(collection);

        Instance = this;
    }

    /// <summary>
    /// <inheritdoc/>
    /// </summary>
    /// <param name="message"></param>
    public override void ReceiveMessage(AbstractComponentMessage message)
    {
        switch (message)
        {
            case InformationComponentSkyboxSettings informationComponentSkyboxSettings:
                SetValueAndNotifyIfChanged(ref this.skyboxType, informationComponentSkyboxSettings.skyboxType);
                SetResource(this.skybox, informationComponentSkyboxSettings.mapResourceId, SetSkyboxInternal);
                SetValueAndNotifyIfChanged(ref this.rotation, informationComponentSkyboxSettings.rotation);
                OnValueChange();
                break;
            case SetTypeComponentSkyboxSettingsMessage setTypeComponentSkyboxSettingsMessage:
                if (SetValueAndNotifyIfChanged(ref this.skyboxType, setTypeComponentSkyboxSettingsMessage.skyboxType))
                    OnValueChange();
                break;
            case SetResourceComponentSkyboxSettingsMessage setResourceComponentSkyboxSettingsMessage:
                SetResource(this.skybox, setResourceComponentSkyboxSettingsMessage.mapResourceId, SetSkyboxInternal);
                break;
            case SetRotationComponentSkyboxSettingsMessage setRotationComponentSkyboxSettingsMessage:
                if (SetValueAndNotifyIfChanged(ref this.rotation, setRotationComponentSkyboxSettingsMessage.rotation))
                {
                    OnValueChange();
                }

                break;
            default:
                break;
        }
    }

    /// <summary>
    /// <inheritdoc/>
    /// </summary>
    /// <returns></returns>
    public override AbstractComponentMessage GetInformation()
    {
        return new InformationComponentSkyboxSettings
        {
            skyboxType = this.skyboxType,
            mapResourceId = this.skybox != null ? this.skybox.id : string.Empty,
            textureUrl = this.skybox != null ? inetum.unityUtils.systemIO.Path.Combine(Application.dataPath, UMI3DServer.dataPath, UMI3DServer.privateDataPath, "/default", this.skybox.filePath) : string.Empty,
            rotation = this.rotation,
        };
    }

    #region Setter

    private void SetSkyboxInternal(ResourceInformation newResource) => SetSkybox(newResource, null);

    /// <summary>
    /// Setter for <see cref="skybox"/>.
    /// </summary>
    /// <param name="mapResourceId"></param>
    public void SetSkybox(ResourceInformation newResource, IEnumerable<UMI3DUser> users)
    {
        UMI3DResource resource;

        if (newResource == null)
        {
            resource = new UMI3DResource();
        }
        else
        {
            resource = new UMI3DResource();

            List<UMI3DResourceFile> variants = new();

            foreach (KeyValuePair<string, string> pair in newResource.formatPaths)
            {
                var variant = new UMI3DResourceFile();
                variant.format = TwinPlayer.GetFormat(pair.Key, System.IO.Path.GetExtension(pair.Value));
                variant.isLocalFile = true;

                variant.path = pair.Value;

                variant.extension = System.IO.Path.GetExtension(pair.Value);

                variants.Add(variant);
                LocalLibrary.Instance.TryAddLibraryToVariant(variant);
            }

            resource.variants = variants;
        }

        Transaction transaction = TransactionHelper.Create(true);

        if (users is null)
        {
            transaction.AddIfNotNull(UMI3DEnvironment.Instance.objectAmbientSkyboxImage.SetValue(resource));
            transaction.AddIfNotNull(UMI3DEnvironment.Instance.objectAmbientSkyboxImage.Sync());
        }
        else
        {
            foreach (UMI3DUser user in users)
            {
                transaction.AddIfNotNull(UMI3DEnvironment.Instance.objectAmbientSkyboxImage.SetValue(user, resource));
            }
        }

        TransactionHelper.Dispatch(transaction);

        this.skybox = newResource;
    }

    /// <summary>
    /// <inheritdoc/>
    /// </summary>
    /// <param name="transaction"></param>
    /// <param name="notifyPlayAPI"></param>
    public override void OnClear(Transaction transaction, bool notifyPlayAPI = true)
    {
        base.OnClear(transaction, notifyPlayAPI);

        if (UMI3DEnvironment.Exists)
        {

            transaction.AddIfNotNull(UMI3DEnvironment.Instance.objectAmbientSkyboxImage.SetValue(new UMI3DResource()));
            UMI3DEnvironment.Instance.skyboxType = SkyboxType.Equirectangular;
            transaction.AddIfNotNull(UMI3DEnvironment.Instance.objectSkyboxRotation.SetValue(0));
        }
    }

    #endregion

    #region Not relevant for this component

    protected override AbstractComponent Clone_CreateEmptyComponent()
    {
        return new ComponentSkyboxSettings();
    }

    public override void _Clone(AbstractComponent cloned)
    {

    }

    public override bool IsCompatibleWith(AbstractComponent otherComponent)
    {
        return true;
    }

    [System.Obsolete]
    public override void OnValueChange()
    {
        if (!UMI3DEnvironment.Exists)
            return;

        Transaction transaction = TransactionHelper.Create(true);
        transaction.AddIfNotNull(UMI3DEnvironment.Instance.objectSkyboxRotation?.SetValue(this.rotation));
        UMI3DEnvironment.Instance.skyboxType = this.skyboxType;
        TransactionHelper.Dispatch(transaction);
    }

    #endregion

    #endregion
}

#region Information

public class InformationComponentSkyboxSettings : AbstractComponentMessage
{
    public SkyboxType skyboxType = SkyboxType.Equirectangular;

    public string mapResourceId = string.Empty;

    public string textureUrl = string.Empty;

    public float rotation = 0;
}

public class SetTypeComponentSkyboxSettingsMessage : AbstractComponentMessage
{
    public SkyboxType skyboxType = SkyboxType.Equirectangular;
}

public class SetResourceComponentSkyboxSettingsMessage : AbstractComponentMessage
{
    public string mapResourceId = string.Empty;
}

public class SetRotationComponentSkyboxSettingsMessage : AbstractComponentMessage
{
    public float rotation = 0;
}

#endregion