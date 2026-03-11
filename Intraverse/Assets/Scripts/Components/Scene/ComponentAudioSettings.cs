using DigitalTwinMaker;
using DigitalTwinMaker.Scene;
using System.Collections.Generic;
using umi3d.edk;
using umi3d.edk.collaboration;
using UnityEngine;

[ComponentLabel("Audio Settings")]
[HiddenComponent(true, false)]
public class ComponentAudioSettings : AbstractComponent
{
    private bool spacialized = false;

    public ComponentAudioSettings()
    {

    }

    protected override AbstractComponent Clone_CreateEmptyComponent()
    {
        return new ComponentAudioSettings();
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

    public override void OnValueChange()
    {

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

        UMI3DAudioBridger.Instance.Spacialized = spacialized;
        UMI3DAudioBridger.Instance.AttenuationMaxDistance = 15;
        UMI3DAudioBridger.Instance.AttenuationMode = AudioRolloffMode.Custom;
        UMI3DAudioBridger.Instance.AttenuationCurve = new AnimationCurve(new Keyframe(0, 1), new Keyframe(7, 1, 0, 0, 5, .5f), new Keyframe(15, 0));
    }

    #region Setters

    private Operation SetSpacialized(bool b, bool update = true)
    {
        Operation operation = null;

        if (b != spacialized)
        {
            spacialized = b;

            UMI3DAudioBridger.Instance.Spacialized = spacialized;

            OnValueChange();

            if (update)
                PlayAPI.OnComponentModified(this);
        }

        return operation;
    }

    #endregion

    public override void ReceiveMessage(AbstractComponentMessage message)
    {
        Transaction transaction = null;
        switch (message)
        {
            case InformationAudioSettingsMessage msg:
                transaction = TransactionHelper.Create(true);

                transaction.AddIfNotNull(SetSpacialized(msg.spacialized, false));

                TransactionHelper.Dispatch(transaction);

                PlayAPI.OnComponentModified(this);

                break;
            case SetSpacializedAudioSettingsMessage msg:
                transaction = TransactionHelper.Create(true);

                transaction.AddIfNotNull(SetSpacialized(msg.spacialized));

                TransactionHelper.Dispatch(transaction);

                break;
            default:
                Console.Log(new MessageUnknownForComponent(message, this), false);
                break;
        }
    }

    public override AbstractComponentMessage GetInformation()
    {
        return new InformationAudioSettingsMessage
        {
            spacialized = spacialized
        };
    }

}

public class SetSpacializedAudioSettingsMessage : AbstractComponentMessage
{
    public bool spacialized;
}

public class InformationAudioSettingsMessage : AbstractComponentMessage
{
    public bool spacialized = false;
}