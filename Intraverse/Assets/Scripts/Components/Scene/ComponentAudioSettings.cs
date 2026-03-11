using DigitalTwinMaker;
using DigitalTwinMaker.Scene;
using Intraverse.Back.Component;
using System;
using umi3d.edk.collaboration;
using UnityEngine;

[ComponentLabel("Audio Settings")]
[HiddenComponent(true, false)]
[ComponentGizmo(nameof(ComponentAudioSettingsGizmo))]
[NonDeletable]
public class ComponentAudioSettings : AbstractGenericComponent
{
    public const bool DEFAULT_SPATIALIZED = false;

    public const float DEFAULT_START_FADING = 7f;

    public const float DEFAULT_END_FADING = 15f;

    #region Fields

    public bool Spatialized
    {
        get => this.spatialized;

        set
        {
            if (this.spatialized == value)
                return;

            if (!value)
            {
                this.Debug = false;
                this.DebugPlayMode = false;
            }

            this.spatialized = value;
            UpdateAudioSettings();
        }
    }

    [DisplayOnCondition(nameof(Spatialized)), PropertyLabel("Start (m)"), PropertySection("Fading Distances")]
    public float StartFadingDistance
    {
        get => this.startFadingDistance;

        set
        {
            value = Mathf.Clamp(value, 0, this.EndFadingDistance);

            if (this.startFadingDistance == value)
                return;

            this.startFadingDistance = value;
            UpdateAudioSettings();
        }
    }

    [DisplayOnCondition(nameof(Spatialized)), PropertyLabel("End (m)"), PropertySection("Fading Distances")]
    public float EndFadingDistance
    {
        get => this.endFadingDistance;

        set
        {
            value = Mathf.Clamp(value, this.StartFadingDistance, float.MaxValue);

            if (this.endFadingDistance == value)
                return;

            this.endFadingDistance = value;
            UpdateAudioSettings();
        }
    }

    private bool spatialized = DEFAULT_SPATIALIZED;

    private float startFadingDistance = DEFAULT_START_FADING, endFadingDistance = DEFAULT_END_FADING;

    [DisplayOnCondition(nameof(Spatialized))]
    public bool Debug { get; set; } = false;

    [DisplayOnCondition(nameof(Debug)), PropertyLabel("Object"), PropertyHeader("Set an object to display fading distances from this object. This object simulates a user position.")]
    public AbstractAsset DebugObject { get; set; } = null;

    [DisplayOnCondition(nameof(Debug)), PropertyLabel("Play Mode"), PropertyHeader("Display fading distances for every user.")]
    public bool DebugPlayMode { get; set; } = false;

    #endregion

    #region Methods

    public ComponentAudioSettings(IIntraverseLogger logger) : base(logger)
    {
        this.isFrontFoldoutOpen = false;
    }

    protected override void OnSetup(AbstractAsset asset) => UpdateAudioSettings();

    private void UpdateAudioSettings()
    {
        if (!UMI3DAudioBridger.Exists)
            return;

        UMI3DAudioBridger.Instance.Spacialized = this.Spatialized;
        UMI3DAudioBridger.Instance.AttenuationMaxDistance = this.EndFadingDistance;
        UMI3DAudioBridger.Instance.AttenuationMode = AudioRolloffMode.Custom;
        UMI3DAudioBridger.Instance.AttenuationCurve = new AnimationCurve(
            new Keyframe(0, 1),
            new Keyframe(this.StartFadingDistance, 1, 0, 0, 5, .5f),
            new Keyframe(this.EndFadingDistance, 0));
    }

    public override void ReceiveMessage(AbstractComponentMessage message)
    {
        base.ReceiveMessage(message);

        switch (message)
        {
            case InformationAudioSettingsMessage msg:
                this.Spatialized = msg.spacialized;

                PlayAPI.OnComponentModified(this);

                break;
        }
    }

    #endregion
}

[Obsolete("Deprecated feature : will be removed in 2.11. Old event, kept for save compatibility")]
public class InformationAudioSettingsMessage : AbstractComponentMessage
{
    public bool spacialized = false;
}