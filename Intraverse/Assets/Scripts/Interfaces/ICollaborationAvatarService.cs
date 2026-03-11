using umi3d.edk;
using UnityEngine;

namespace DigitalTwinMaker
{
    public interface ICollaborationAvatarService
    {
        public Transform GetBoneTransform(ulong userId, uint boneType);

        public Transform GetRealBoneTransform(ulong userId, uint boneType);
        public Transform GetBoneTransform(UMI3DUser user, uint boneType);

        public Transform GetRealBoneTransform(UMI3DUser user, uint boneType);

        /// <summary>
        /// Returns world position and rotation of user's controller if it exists.
        /// </summary>
        /// <param name="user"></param>
        /// <param name="boneType"></param>
        /// <returns></returns>
        public (Vector3, Quaternion) GetControllerTransform(UMI3DUser user, uint boneType);
    }
}
