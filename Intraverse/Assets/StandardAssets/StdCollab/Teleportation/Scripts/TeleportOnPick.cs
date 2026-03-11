using umi3d.edk.collaboration;
using umi3d.edk.interaction;
using UnityEngine;
using static umi3d.edk.interaction.AbstractInteraction;

[RequireComponent(typeof(UMI3DInteractable))]
public class TeleportOnPick : Teleporter
{
    public float distanceMaxToTP = 100000;

    public void TeleportUser(InteractionEventContent interaction)
    {
        var user = interaction.user as UMI3DCollaborationUser;
        Vector3? pos = AvatarTrackingManager.Instance.GetPositionFor(user);
        if (pos.HasValue && (pos.Value - transform.position).magnitude < distanceMaxToTP)
            StartCoroutine(TeleportWithDelay(user, 0.1f));
    }
}
