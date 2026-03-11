using System.Collections.Generic;
using umi3d.common.userCapture.description;
using umi3d.edk;
using umi3d.edk.userCapture.tracking;
using UnityEngine;

namespace Dreamtime.Tracking
{
    public interface IViewportTrackingManager
    {
        UMI3DScene AvatarScene { get; }
        UMI3DSkeletonHierarchy SkeletonHierarchy { get; }
        GameObject ViewportTrackedSkeleton { get; }

        // server binding
        void BindViewportAvatar(UMI3DTrackedUser user, UMI3DModel avatarModel, Avatar avatar, UMI3DAbstractNode tag);
        void BindNode(UMI3DTrackedUser user, AvatarTrackingManager.BindBoneObject bind);
        void BindNodes(UMI3DTrackedUser user, IEnumerable<AvatarTrackingManager.BindBoneObject> binds);

        void UnbindViewportAvatar(UMI3DTrackedUser user);
        void UnbindNode(UMI3DTrackedUser user, AvatarTrackingManager.BindBoneObject bind);
        void UnbindNodes(UMI3DTrackedUser user, IEnumerable<AvatarTrackingManager.BindBoneObject> binds);


        /// <summary>
        /// Get the viewport skeleton for a user.
        /// </summary>
        /// <param name="user"></param>
        /// <returns></returns>
        ViewportSkeleton GetSkeleton(UMI3DUser user);

        /// <summary>
        /// Reset the whole manager.
        /// </summary>
        void ResetAll();

    }
}