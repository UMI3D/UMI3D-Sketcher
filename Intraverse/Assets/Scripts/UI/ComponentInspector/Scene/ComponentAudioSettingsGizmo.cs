
using DigitalTwinMaker.Scene;
using DigitalTwinMaker.UI;
using Intraverse.Common.Commands.Component;
using Intraverse.Front.Component;
using umi3d.edk.collaboration;
using umi3d.edk.userCapture.tracking;
using UnityEngine;

public class ComponentAudioSettingsGizmo : AbstractComponentGizmo
{
    private InformationGenericComponentMessage message;

    public ComponentAudioSettingsGizmo(AssetGraphPanel asset, int componentId) : base(asset, componentId)
    {
    }

    protected internal override void DrawGizmo()
    {
        if (this.message == null)
            return;

        if (Application.isBatchMode)
            return;

        bool debugMode = (bool)this.message.properties[nameof(ComponentAudioSettings.Debug)].Value;
        AbstractAsset asset = (AbstractAsset)this.message.properties[nameof(ComponentAudioSettings.DebugObject)].Value;

        if (!debugMode)
            return;

        float startDistance = (float)this.message.properties[nameof(ComponentAudioSettings.StartFadingDistance)].Value;
        float endDistance = (float)this.message.properties[nameof(ComponentAudioSettings.EndFadingDistance)].Value;

        if (asset != null)
        {
            CircleGizmo.Draw(asset.transform.position, startDistance, 32, Vector3.right, Vector3.up, Color.green);
            CircleGizmo.Draw(asset.transform.position, endDistance, 32, Vector3.right, Vector3.up, Color.red);
        }

        if (UMI3DCollaborationServer.Exists && !UMI3DCollaborationServer.Instance.isRunning)
            return;

        foreach (UMI3DTrackedUser user in UMI3DCollaborationServer.Instance.Users())
        {
            if (user.CurrentTrackingFrame == null)
                continue;

            CircleGizmo.Draw(user.CurrentTrackingFrame.position.Struct(), startDistance, 32, Vector3.right, Vector3.up, Color.green);
            CircleGizmo.Draw(user.CurrentTrackingFrame.position.Struct(), endDistance, 32, Vector3.right, Vector3.up, Color.red);
        }
    }

    protected internal override void OnComponentDataChanged(AbstractComponentMessage componentDescription)
    {
        base.OnComponentDataChanged(componentDescription);
        this.message = componentDescription as InformationGenericComponentMessage;
    }
}
