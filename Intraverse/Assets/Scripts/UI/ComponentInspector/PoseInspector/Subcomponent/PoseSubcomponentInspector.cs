using DigitalTwinMaker.Assets;
using DigitalTwinMaker.ComponentInspector;
using DigitalTwinMaker.Inspector;
using DigitalTwinMaker.UI;
using Dreamtime.ComponentInspector;
using inetum.unityUtils;
using System;
using System.Collections.Generic;
using System.Linq;
using umi3d.common.userCapture;
using umi3d.common.userCapture.description;
using umi3d.common.userCapture.pose;
using UnityEngine;
using UnityEngine.Assertions;
using UnityEngine.UIElements;

namespace Dreamtime.Pose
{
    /// <summary>
    /// Subcomponent inspector for poses.
    /// </summary>
    public class PoseSubcomponentInspector : AbstractSubcomponentInspector
    {
        public InspectorAssetField PoseAssetField;

        private InspectorToggleField IsAnchoredToggle;
        private VisualElement AnchoringParametersContainer;
        private InspectorDropdownStringField AnchoringTypeDropdown;
        private InspectorDropdownStringField AnchoringBoneDropdown;
        private InspectorVector3Field AnchoringPositionOffsetField;
        private InspectorVector3Field AnchoringRotationOffsetField;

        public PoseSubcomponentInspector(AbstractModifierInspector parentInspector, string iD) : base(parentInspector, iD)
        {
        }

        public override void BindUI(VisualElement subComponentContainer)
        {
            PoseAssetField = subComponentContainer.Q<InspectorAssetField>("pose_asset_field");
            PoseAssetField.checkIfAllowedPredicate = IsItemAPose;
            PoseAssetField.OnValueChanged += OnPoseAssetChanged;

            IsAnchoredToggle = subComponentContainer.Q<InspectorToggleField>("tf_anchored");
            IsAnchoredToggle.OnValueChanged += OnIsAnchoredChanged;

            AnchoringParametersContainer = subComponentContainer.Q<VisualElement>("c_anchoring_parameters");
            Assert.IsNotNull(AnchoringParametersContainer);

            AnchoringTypeDropdown = subComponentContainer.Q<InspectorDropdownStringField>("dd_anchortype");
            AnchoringTypeDropdown.ClearOptions();
            AnchoringTypeDropdown.AddOptions(Enum.GetNames(typeof(PoseAnchoringType)).Where(x => x != PoseAnchoringType.Floor.ToString()).ToArray());
            AnchoringTypeDropdown.OnValueChanged += OnAnchoringTypeChanged;

            AnchoringBoneDropdown = subComponentContainer.Q<InspectorDropdownStringField>("af_relativebone");
            AnchoringBoneDropdown.ClearOptions();
            AnchoringBoneDropdown.AddOptions(BoneNameUIHelper.Bones.Where(x => x.boneType is not (BoneType.None or BoneType.LastBone))
                                                  .Select(x => x.readableName)
                                                  .Where(x => x != string.Empty)
                                                  .ToArray());
            AnchoringBoneDropdown.OnValueChanged += OnBoneAnchoringReferenceChanged;

            AnchoringPositionOffsetField = subComponentContainer.Q<InspectorVector3Field>("vf_posoffset");
            AnchoringPositionOffsetField.OnValueChanged += OnAnchoringPositionOffsetChanged;

            AnchoringRotationOffsetField = subComponentContainer.Q<InspectorVector3Field>("vf_rotoffset");
            AnchoringRotationOffsetField.OnValueChanged += OnAnchoringRotationOffsetChanged;
        }

        #region OnValueChanged

        protected bool IsItemAPose(IDragForAssetInput itemInput)
        {
            return itemInput is ResourcePoseItem or AssetPoseItem;
        }

        private void OnPoseAssetChanged(IDragForAssetInput assetInput, bool firstModification)
        {
            if (assetInput is not (ResourcePoseItem or AssetPoseItem))
                return;

            string assetName = ((AbstractAssetItem)assetInput).AssetName;

            PoseSubcomponentMessage.SetPoseAssetMessage message = new() { ID = ID, PoseAssetName = assetName };
            SketchAPI.SendMessageToComponents(message, parentInspector.Components, false);
        }

        private void OnIsAnchoredChanged(bool newValue, bool firstModification)
        {
            PoseSubcomponentMessage.SetIsAnchoredMessage message = new() { ID = ID, IsAnchored = newValue };
            SketchAPI.SendMessageToComponents(message, parentInspector.Components, false);
        }

        private void OnAnchoringTypeChanged(string newValue, bool firstModification)
        {
            if (Enum.TryParse(newValue, out PoseAnchoringType newType))
            {
                PoseSubcomponentMessage.SetAnchoringTypeMessage message = new() { ID = ID, AnchoringType = newType };
                SketchAPI.SendMessageToComponents(message, parentInspector.Components, false);
            }
            else
            {
                Debug.LogWarning("Anchoring Type not found");
            }
        }

        private void OnBoneAnchoringReferenceChanged(string newValue, bool firstModification)
        {
            PoseSubcomponentMessage.SetAnchorBoneReferenceMessage message = new() { ID = ID, AnchoringBoneName = BoneNameUIHelper.GetRealBoneName(newValue) };
            SketchAPI.SendMessageToComponents(message, parentInspector.Components, false);
        }

        private void OnAnchoringPositionOffsetChanged(Vector3 newValue, bool firstModification)
        {
            PoseSubcomponentMessage.SetAnchorPositionOffsetMessage message = new() { ID = ID, AnchoringPositionOffset = newValue };
            SketchAPI.SendMessageToComponents(message, parentInspector.Components, false);
        }

        private void OnAnchoringRotationOffsetChanged(Vector3 newValue, bool firstModification)
        {
            PoseSubcomponentMessage.SetAnchorRotationOffsetMessage message = new() { ID = ID, AnchoringRotationOffset = newValue };
            SketchAPI.SendMessageToComponents(message, parentInspector.Components, false);
        }

        #endregion OnValueChanged

        public override void UpdateUI(IEnumerable<AbstractComponentMessage> _, IEnumerable<AbstractSubcomponentMessage> subcomponents)
        {
            var poseModeSubcomponents = subcomponents.Cast<PoseSubcomponentMessage.InformationMessage>();

            PoseAssetField.SetValueWithoutNotify(poseModeSubcomponents.Select(m => AssetsPanel.Instance.FindAssetItemByName(m.PoseAssetName)));

            // anchoring
            IsAnchoredToggle.SetValueWithoutNotify(poseModeSubcomponents.Select(m => m.IsAnchored));

            if (poseModeSubcomponents.Any(m => !m.IsAnchored))
                AnchoringParametersContainer?.Hide();
            else
                AnchoringParametersContainer?.Display();

            if (poseModeSubcomponents.Any(m => m.AnchoringParameters.AnchoringType is not PoseAnchoringType.Bone))
                AnchoringBoneDropdown?.Hide();
            else
                AnchoringBoneDropdown?.Display();

            AnchoringTypeDropdown.SetValueWithoutNotify(poseModeSubcomponents.Select(m => Enum.GetName(typeof(PoseAnchoringType), m.AnchoringParameters.AnchoringType)));
            AnchoringBoneDropdown.SetValueWithoutNotify(poseModeSubcomponents.Select(m => BoneNameUIHelper.GetReadableBoneName(m.AnchoringParameters.RelativeBoneName)));
            AnchoringPositionOffsetField.SetValueWithoutNotify(poseModeSubcomponents.Select(m => (Vector3)m.AnchoringParameters.PositionOffset));
            AnchoringRotationOffsetField.SetValueWithoutNotify(poseModeSubcomponents.Select(m => (Vector3)m.AnchoringParameters.RotationOffset));

            selectedComponentsGizmoData.Clear();
            poseModeSubcomponents.ForEach((c) =>
            {
                selectedComponentsGizmoData.Add(new()
                {
                    canBeDisplayed = c.IsAnchored && c.AnchoringParameters.AnchoringType is PoseAnchoringType.Node,
                    positionOffset = c.AnchoringParameters.PositionOffset,
                    rotationOffset = c.AnchoringParameters.RotationOffset,
                    poseName = c.PoseAssetName
                });
            });
        }

        #region Gizmo

        private struct GizmoData
        {
            public bool canBeDisplayed;
            public Vector3 positionOffset;
            public Vector3 rotationOffset;
            public string poseName;
        }

        private List<GizmoData> selectedComponentsGizmoData = new();

        public override void Display(VisualElement parent)
        {
            base.Display(parent);
            GizmoDrawer.AddGizmoToDraw(DisplayGizmoOffsetMarker);
        }

        public override void Hide()
        {
            base.Hide();
            GizmoDrawer.RemoveGizmoToDraw(DisplayGizmoOffsetMarker);
        }

        private void DisplayGizmoOffsetMarker()
        {
            int k = 0;
            foreach (AssetGraphPanel panelAsset in SketchAPI.CurrentItemsSelected)
            {
                GizmoData gizmoData = selectedComponentsGizmoData[k++];

                if (!gizmoData.canBeDisplayed)
                    continue;

                Quaternion anchorRotation = panelAsset.transform.rotation * Quaternion.Euler(gizmoData.rotationOffset);
                Vector3 anchorPosition = panelAsset.transform.position + panelAsset.transform.rotation * gizmoData.positionOffset;
                SimpleArrowGizmo.DrawFullArrow(anchorPosition, anchorPosition + anchorRotation * Vector3.right * ARROWS_LENGTH, ARROWS_ANGLE, true, X_ARROW_COLOR);
                SimpleArrowGizmo.DrawFullArrow(anchorPosition, anchorPosition + anchorRotation * Vector3.up * ARROWS_LENGTH, ARROWS_ANGLE, true, Y_ARROW_COLOR);
                SimpleArrowGizmo.DrawFullArrow(anchorPosition, anchorPosition + anchorRotation * Vector3.forward * ARROWS_LENGTH, ARROWS_ANGLE, true, Z_ARROW_COLOR);

                Vector3 direction = (anchorRotation * Vector3.right).normalized; // x-axis is the direction of the right palm of the hand in UMI3D skeletons
                TriangleGizmo.Draw(panelAsset.transform.position + gizmoData.positionOffset + direction * TRIANGLE_HEIGHT, direction, anchorRotation * Vector3.up, TRIANGLE_BASE_LENGTH, TRIANGLE_HEIGHT, true, ANCHOR_TRIANGLE_COLOR);

                if (camera == null)
                    camera = Camera.main;
                DrawAnchor(anchorPosition + 0.01f * (camera.transform.right - camera.transform.up), camera.transform.forward, camera.transform.up, ANCHOR_SIZE);


                // draw the skeleton for pose

                if (gizmoData.poseName == null 
                    || !IntraversePoseRegister.Instance.PoseAnimationByAssetName.TryGetValue(gizmoData.poseName, out PoseAnimation poseAnimation))
                    continue;

                CircleGizmo.Draw(anchorPosition, BONE_SIZE, BONE_CIRCLE_SEGMENTS_NB, camera.transform.forward, camera.transform.forward, BONE_SEGMENT_COLOR);

                // store rotations for quick access in recursive method
                poseLocalRotationsForGizmo.EnsureCapacity(poseAnimation.poseClip.Bones.Count);
                foreach (var bone in poseAnimation.poseClip.Bones)
                    poseLocalRotationsForGizmo[bone.boneType] = anchorRotation * bone.rotation.Quaternion();

                uint anchorBoneType = poseAnimation.poseResource.Anchor.bone;
                UMI3DSkeletonHierarchy hierarchy = IntraversePoseRegister.Instance.StandardSkeletonHierarchy;
                foreach (var childBone in hierarchy.Relations[anchorBoneType].children)
                    DrawBone(childBone.boneType, anchorPosition, anchorRotation, false);

                poseLocalRotationsForGizmo.Clear();

                void DrawBone(uint boneType, Vector3 positionParent, Quaternion rotationParent, bool isBoneUndefined)
                {
                    if (boneType is BoneType.CenterFeet or BoneType.LastBone or BoneType.Viewpoint)
                        return;

                    if (isBoneUndefined || !poseLocalRotationsForGizmo.TryGetValue(boneType, out Quaternion localRotation))
                    {
                        isBoneUndefined = true;
                        localRotation = anchorRotation;
                    }

                    Vector3 position = positionParent + rotationParent * hierarchy.Relations[boneType].relativePosition;

                    if (isBoneUndefined)
                    {
                        DotLineGizmo.Draw(positionParent, position, 0.005f, 0.010f, BONE_UNDEFINED_SEGMENT_COLOR);
                        CircleGizmo.Draw(position, BONE_SIZE, BONE_CIRCLE_SEGMENTS_NB, camera.transform.forward, camera.transform.forward, BONE_UNDEFINED_COLOR);
                    }
                    else
                    {
                        LineGizmo.Draw(positionParent, position, BONE_SEGMENT_COLOR);
                        CircleGizmo.Draw(position, BONE_SIZE, BONE_CIRCLE_SEGMENTS_NB, camera.transform.forward, camera.transform.forward, BONE_COLOR);
                    }

                    foreach (var child in hierarchy.Relations[boneType].children)
                    {
                        DrawBone(child.boneType, position, localRotation, isBoneUndefined);
                    }
                }
            }
        }

        /// <summary>
        /// Cached for optimization
        /// </summary>
        private readonly Dictionary<uint, Quaternion> poseLocalRotationsForGizmo = new();

        private const float ARROWS_LENGTH = 0.05f;
        private const float ARROWS_ANGLE = 15f;
        private const float TRIANGLE_HEIGHT = 0.02f;
        private const float TRIANGLE_BASE_LENGTH = 0.0125f;
        private const float ANCHOR_SIZE = 0.025f;

        private const float BONE_SIZE = 0.0075f;
        private const int BONE_CIRCLE_SEGMENTS_NB = 10;

        private static readonly Color BONE_COLOR = Color.magenta;
        private static readonly Color BONE_UNDEFINED_COLOR = (Color.magenta + Color.black) / 4f;

        private static readonly Color BONE_SEGMENT_COLOR = Color.yellow;
        private static readonly Color BONE_UNDEFINED_SEGMENT_COLOR = (Color.yellow + Color.black) / 3f;

        private static readonly Color X_ARROW_COLOR = (Color.red + 0.5f * Color.yellow) / 1.5f;
        private static readonly Color Y_ARROW_COLOR = (Color.green + 0.5f * Color.yellow) / 1.5f;
        private static readonly Color Z_ARROW_COLOR = (Color.blue + 0.5f * Color.yellow) / 1.5f;

        private static readonly Color ANCHOR_TRIANGLE_COLOR = Color.yellow;

        private Camera camera;

        private static void DrawAnchor(Vector3 center, Vector3 direction, Vector3 normal, float size)
        {
            GizmoDrawer.ModifiableMaterial.SetPass(0);

            GL.PushMatrix();

            var m = Matrix4x4.TRS(center, Quaternion.LookRotation(direction, normal), Vector3.one);
            GL.MultMatrix(m);

            float unit = size / 8f;
            GL.Begin(GL.LINES);
            {
                GL.Color(Color.gray);
                
                GL.Vertex(Vector3.zero);
                GL.Vertex(2 * unit * Vector3.right);

                GL.Vertex(Vector3.zero);
                GL.Vertex(2 * unit * -Vector3.right);

                GL.Vertex(Vector3.zero);
                GL.Vertex(2 * unit * Vector3.up);

                GL.Vertex(2 * unit * Vector3.up);
                GL.Vertex((Vector3.up * 3 - Vector3.right) * unit);

                GL.Vertex((Vector3.up * 3 - Vector3.right) * unit);
                GL.Vertex(4 * unit * Vector3.up);

                GL.Vertex(4 * unit * Vector3.up);
                GL.Vertex((Vector3.up * 3 + Vector3.right) * unit);

                GL.Vertex((Vector3.up * 3 + Vector3.right) * unit);
                GL.Vertex(2 * unit * Vector3.up);

                GL.Vertex(Vector3.zero);
                GL.Vertex(4 * unit * -Vector3.up);

                GL.Vertex(4 * unit * -Vector3.up);
                GL.Vertex((2 * -Vector3.up + 2 * -Vector3.right) * unit);

                GL.Vertex(4 * unit * -Vector3.up);
                GL.Vertex((2 * -Vector3.up + 2 * Vector3.right) * unit);
            }
            GL.End();

            GL.PopMatrix();
        }

        #endregion Gizmo
    }
}