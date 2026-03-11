using Dreamtime.Pose;
using System.Collections.Generic;
using umi3d.common.userCapture;
using umi3d.common.userCapture.description;
using UnityEngine;

namespace Dreamtime.Gizmos
{
    /// <summary>
    /// Utility methods to draw gizmos that represents skeleton related structures.
    /// </summary>
    public static class SkeletonGizmo
    {
        private const float BONE_SIZE = 0.0075f;
        private const int BONE_CIRCLE_SEGMENTS_NB = 10;

        private static readonly Color BONE_COLOR = Color.magenta;
        private static readonly Color BONE_UNDEFINED_COLOR = (Color.magenta + Color.black) / 4f;

        private static readonly Color BONE_SEGMENT_COLOR = Color.yellow;
        private static readonly Color BONE_UNDEFINED_SEGMENT_COLOR = (Color.yellow + Color.black) / 3f;

        /// <summary>
        /// Draw a wire skeleton gizmo.
        /// </summary>
        /// <param name="poseAnimation"></param>
        /// <param name="anchorPosition"></param>
        /// <param name="anchorRotation"></param>
        /// <param name="poseWorldRotationsForGizmo"></param>
        /// <param name="mainCameraReference"></param>
        public static void DrawSkeletonPose(PoseAnimation poseAnimation, Vector3 anchorPosition, Quaternion anchorRotation,
                                            Dictionary<uint, Quaternion> poseWorldRotationsForGizmo = null,
                                            Camera mainCameraReference = null, bool drawImpactedUndefinedBones = false)
        {
            Camera camera = mainCameraReference == null ? Camera.main : mainCameraReference;

            CircleGizmo.Draw(anchorPosition, BONE_SIZE, BONE_CIRCLE_SEGMENTS_NB, camera.transform.forward, camera.transform.forward, BONE_SEGMENT_COLOR);

            // store rotations for quick access in recursive method
            poseWorldRotationsForGizmo ??= new();
            poseWorldRotationsForGizmo.EnsureCapacity(poseAnimation.poseClip.Bones.Count);
            foreach (BoneDto bone in poseAnimation.poseClip.Bones)
                poseWorldRotationsForGizmo[bone.boneType] = anchorRotation * bone.rotation.Quaternion();

            uint anchorBoneType = poseAnimation.poseResource.Anchor.bone;
            UMI3DSkeletonHierarchy hierarchy = IntraversePoseRegister.Instance.StandardSkeletonHierarchy;
            foreach (UMI3DSkeletonHierarchy.UMI3DSkeletonHierarchyNode childBone in hierarchy.Relations[anchorBoneType].children)
                DrawBone(childBone.boneType, anchorPosition, anchorRotation, false);

            poseWorldRotationsForGizmo.Clear();

            void DrawBone(uint boneType, Vector3 positionParent, Quaternion rotationParent, bool isBoneUndefined)
            {
                if (boneType is BoneType.CenterFeet or BoneType.LastBone or BoneType.Viewpoint)
                    return;

                if (isBoneUndefined || !poseWorldRotationsForGizmo.TryGetValue(boneType, out Quaternion worldRotation))
                {
                    isBoneUndefined = true;
                    worldRotation = anchorRotation;
                }

                Vector3 worldPosition = positionParent + rotationParent * hierarchy.Relations[boneType].relativePosition;

                if (isBoneUndefined && drawImpactedUndefinedBones)
                {
                    DotLineGizmo.Draw(positionParent, worldPosition, 0.005f, 0.010f, BONE_UNDEFINED_SEGMENT_COLOR);
                    CircleGizmo.Draw(worldPosition, BONE_SIZE, BONE_CIRCLE_SEGMENTS_NB, camera.transform.forward, camera.transform.forward, BONE_UNDEFINED_COLOR);
                }
                else if (!isBoneUndefined)
                {
                    LineGizmo.Draw(positionParent, worldPosition, BONE_SEGMENT_COLOR);
                    CircleGizmo.Draw(worldPosition, BONE_SIZE, BONE_CIRCLE_SEGMENTS_NB, camera.transform.forward, camera.transform.forward, BONE_COLOR);
                }

                foreach (UMI3DSkeletonHierarchy.UMI3DSkeletonHierarchyNode child in hierarchy.Relations[boneType].children)
                {
                    DrawBone(child.boneType, worldPosition, worldRotation, isBoneUndefined);
                }
            }
        }
    }
}