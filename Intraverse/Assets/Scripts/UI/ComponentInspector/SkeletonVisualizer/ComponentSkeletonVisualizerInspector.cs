using DigitalTwinMaker.Assets;
using DigitalTwinMaker.Inspector;
using DigitalTwinMaker.Scene;
using DigitalTwinMaker.UI;
using Dreamtime.Gizmos;
using Dreamtime.Pose;
using inetum.unityUtils;
using System.Collections.Generic;
using System.Linq;
using umi3d.common.userCapture;
using umi3d.common.userCapture.description;
using UnityEngine;
using UnityEngine.Assertions;
using UnityEngine.UIElements;

namespace DigitalTwinMaker.ComponentInspector
{
    /// <summary>
    /// Inspector for <see cref="ComponentSkeletonVisualizer"/>.
    /// </summary>
    public class ComponentSkeletonVisualizerInspector : AbstractModifierInspector
    {
        #region Fields

        private InspectorAssetField PoseAssetField;

        private VisualElement PoseVisualizationParametersContainer;

        private InspectorToggleField DisplayDefaultAvatarToggle;

        private InspectorToggleField UseNodeAnchoringCalculatorToggle;

        private VisualElement AnchoringParametersContainer;

        private InspectorAssetField AnchoringNodeAssetField;

        private VisualElement AnchoringOffsetsContainer;

        private Label AnchoringPositionOffsetLabel;
        private Label AnchoringRotationOffsetLabel;

        private InspectorToggleField UseNodeBindingCalculatorToggle;

        private VisualElement BindingParametersContainer;

        private InspectorAssetField BindingNodeAssetField;

        private VisualElement BindingOffsetsContainer;

        private InspectorDropdownStringField BindingBoneDropdown;

        private Label BindingPositionOffsetLabel;
        private Label BindingRotationOffsetLabel;

        #endregion Fields

        public ComponentSkeletonVisualizerInspector(string label, string type, List<AbstractComponent> components) : base(label, type, components)
        {
        }

        public override void BindUI()
        {
            // Pose
            PoseAssetField = inspectorUi.Q<InspectorAssetField>("pose_asset_field");
            PoseAssetField.checkIfAllowedPredicate = IsItemAPose;
            PoseAssetField.OnValueChanged += OnPoseAssetChanged;

            PoseVisualizationParametersContainer = inspectorUi.Q<VisualElement>("c_visualization_parameters");
            Assert.IsNotNull(PoseVisualizationParametersContainer);

            DisplayDefaultAvatarToggle = inspectorUi.Q<InspectorToggleField>("tf_displayDefaultAvatar");
            DisplayDefaultAvatarToggle.OnValueChanged += OnDisplayDefaultAvatarChanged;

            UseNodeAnchoringCalculatorToggle = inspectorUi.Q<InspectorToggleField>("tf_anchored");
            UseNodeAnchoringCalculatorToggle.OnValueChanged += OnIsAnchoredChanged;

            // Anchoring
            AnchoringParametersContainer = inspectorUi.Q<VisualElement>("c_anchoring_parameters");
            Assert.IsNotNull(AnchoringParametersContainer);

            AnchoringNodeAssetField = inspectorUi.Q<InspectorAssetField>("af_nodeAnchoring");
            AnchoringNodeAssetField.checkIfAllowedPredicate = IsItemASceneNode;
            AnchoringNodeAssetField.OnValueChanged += OnAnchoringNodeChanged;

            AnchoringOffsetsContainer = inspectorUi.Q<VisualElement>("c_anchoring_offsets");
            Assert.IsNotNull(AnchoringOffsetsContainer);

            AnchoringPositionOffsetLabel = inspectorUi.Q<Label>("l_anchoringPosOffset");
            AnchoringRotationOffsetLabel = inspectorUi.Q<Label>("l_anchoringRotOffset");
            Assert.IsNotNull(AnchoringPositionOffsetLabel);
            Assert.IsNotNull(AnchoringRotationOffsetLabel);

            // Binding calculator
            UseNodeBindingCalculatorToggle = inspectorUi.Q<InspectorToggleField>("tf_useBindingCalculator");
            UseNodeBindingCalculatorToggle.OnValueChanged += OnUseBindingCalculatorChanged;

            BindingParametersContainer = inspectorUi.Q<VisualElement>("c_binding_parameters");
            Assert.IsNotNull(BindingParametersContainer);

            BindingNodeAssetField = inspectorUi.Q<InspectorAssetField>("af_nodeBinding");
            BindingNodeAssetField.checkIfAllowedPredicate = IsItemASceneNode;
            BindingNodeAssetField.OnValueChanged += OnBoundNodeChanged;

            BindingBoneDropdown = inspectorUi.Q<InspectorDropdownStringField>("dd_boneNodeBinding");
            BindingBoneDropdown.ClearOptions();
            BindingBoneDropdown.AddOptions(BoneNameUIHelper.Bones.Where(x => x.boneType is not (BoneType.None or BoneType.LastBone))
                                                  .Select(x => x.readableName)
                                                  .Where(x => x != string.Empty)
                                                  .ToArray());
            BindingBoneDropdown.OnValueChanged += OnBindingBoneChanged;

            BindingOffsetsContainer = inspectorUi.Q<VisualElement>("c_binding_offsets");
            Assert.IsNotNull(BindingOffsetsContainer);

            BindingPositionOffsetLabel = inspectorUi.Q<Label>("l_bindingPosOffset");
            BindingRotationOffsetLabel = inspectorUi.Q<Label>("l_bindingRotOffset");
            Assert.IsNotNull(BindingPositionOffsetLabel);
            Assert.IsNotNull(BindingRotationOffsetLabel);

            // remove button
            inspectorUi.Q<Button>("remove").clickable.clicked += () =>
            {
                UIManager.Instance.OpenDeleteComponentPopUp(Components[0], label);
            };
        }

        #region OnValueChanged

        protected bool IsItemAPose(IDragForAssetInput itemInput)
        {
            return itemInput is ResourcePoseItem or AssetPoseItem;
        }

        protected bool IsItemASceneNode(IDragForAssetInput itemInput)
        {
            return itemInput is AssetGraphPanel;
        }

        private void OnPoseAssetChanged(IDragForAssetInput assetInput, bool firstModification)
        {
            if (!IsItemAPose(assetInput))
                return;

            string assetName = ((AbstractAssetItem)assetInput).AssetName;

            SkeletonVisualizerComponentMessage.SetPoseAssetMessage message = new() { PoseAssetName = assetName };
            SketchAPI.SendMessageToComponents(message, Components, false);
        }

        private void OnIsAnchoredChanged(bool newValue, bool firstModification)
        {
            SkeletonVisualizerComponentMessage.SetPoseIsAnchoredMessage message = new() { IsAnchored = newValue };
            SketchAPI.SendMessageToComponents(message, Components, false);
        }

        private void OnDisplayDefaultAvatarChanged(bool newValue, bool firstModification)
        {
            SkeletonVisualizerComponentMessage.SetDisplayDefaultAvatarMessage message = new() { DisplayDefaultAvatar = newValue };
            SketchAPI.SendMessageToComponents(message, Components, false);
        }

        private void OnAnchoringNodeChanged(IDragForAssetInput assetInput, bool firstModification)
        {
            if (!IsItemASceneNode(assetInput))
                return;

            AssetGraphPanel graphAsset = (AssetGraphPanel)assetInput;
            (int assetId, int productId, string partName) = AssetGraphPanel.GetAssetIdentifiers(graphAsset);

            SkeletonVisualizerComponentMessage.SetPoseAnchoringNodeReferenceMessage message = new()
            {
                anchoringAssetId = assetId,
                anchoringAssetProductId = productId,
                anchoringAsset = partName,
                anchoringAssetFrontId = graphAsset.Id
            };
            SketchAPI.SendMessageToComponents(message, Components, false);
        }

        private void OnUseBindingCalculatorChanged(bool newValue, bool firstModification)
        {
            SkeletonVisualizerComponentMessage.SetUseBindingCalculatorMessage message = new() { UseBindingCalculator = newValue };
            SketchAPI.SendMessageToComponents(message, Components, false);
        }

        private void OnBoundNodeChanged(IDragForAssetInput assetInput, bool firstModification)
        {
            if (!IsItemASceneNode(assetInput))
                return;

            AssetGraphPanel graphAsset = (AssetGraphPanel)assetInput;
            (int assetId, int productId, string partName) = AssetGraphPanel.GetAssetIdentifiers(graphAsset);

            SkeletonVisualizerComponentMessage.SetBoundNodeReferenceMessage message = new()
            {
                bindingAssetId = assetId,
                bindingAssetProductId = productId,
                bindingAssetName = partName,
                bindingAssetFrontId = graphAsset.Id
            };
            SketchAPI.SendMessageToComponents(message, Components, false);
        }

        private void OnBindingBoneChanged(string newValue, bool firstModification)
        {
            SkeletonVisualizerComponentMessage.SetBindingBoneMessage message = new() { bindingBoneName = BoneNameUIHelper.GetRealBoneName(newValue) };
            SketchAPI.SendMessageToComponents(message, Components, false);
        }

        private Dictionary<uint, (Vector3 position, Quaternion rotation)> ComputePoseWorldTransforms(PoseAnimation poseAnimation, (Vector3 position, Quaternion rotation) skeletonRoot)
        {
            if (poseAnimation == null)
                return new();

            // store rotations for quick access in recursive method
            Dictionary<uint, Quaternion> poseWorldRotations = new();
            poseWorldRotations.EnsureCapacity(poseAnimation.poseClip.Bones.Count);
            foreach (var bone in poseAnimation.poseClip.Bones)
                poseWorldRotations[bone.boneType] = skeletonRoot.rotation * bone.rotation.Quaternion();

            uint anchorBoneType = poseAnimation.poseResource.Anchor.bone;
            UMI3DSkeletonHierarchy hierarchy = IntraversePoseRegister.Instance.StandardSkeletonHierarchy;
            Dictionary<uint, (Vector3 position, Quaternion rotation)> poseBoneTransforms = new();

            foreach (var childBone in hierarchy.Relations[anchorBoneType].children)
                ComputeBone(childBone.boneType, skeletonRoot.position, skeletonRoot.rotation, false);

            poseWorldRotations.Clear();

            poseBoneTransforms[anchorBoneType] = skeletonRoot;

            return poseBoneTransforms;

            void ComputeBone(uint boneType, Vector3 positionParent, Quaternion rotationParent, bool isBoneUndefined)
            {
                if (boneType is BoneType.CenterFeet or BoneType.LastBone or BoneType.Viewpoint)
                    return;

                if (isBoneUndefined || !poseWorldRotations.TryGetValue(boneType, out Quaternion worldRotation))
                {
                    isBoneUndefined = true;
                    worldRotation = skeletonRoot.rotation;
                }

                Vector3 worldPosition = positionParent + rotationParent * hierarchy.Relations[boneType].relativePosition;
                poseBoneTransforms[boneType] = (worldPosition, worldRotation);

                foreach (var child in hierarchy.Relations[boneType].children)
                {
                    ComputeBone(child.boneType, worldPosition, worldRotation, isBoneUndefined);
                }
            }
        }

        #endregion OnValueChanged

        public override void UpdateUI()
        {
            IEnumerable<SkeletonVisualizerComponentMessage.InformationMessage> components = Components.Select(x => x.GetInformation()).Cast<SkeletonVisualizerComponentMessage.InformationMessage>();

            // pose
            PoseAssetField.SetValueWithoutNotify(components.Select(m => AssetsPanel.Instance.FindAssetItemByName(m.PoseAssetName)));

            if (components.Any(m => AssetsPanel.Instance.FindAssetItemByName(m.PoseAssetName) != null))
                PoseVisualizationParametersContainer.Display();
            else
                PoseVisualizationParametersContainer.Hide();

            DisplayDefaultAvatarToggle.SetValueWithoutNotify(components.Select(m => m.DisplayDefaultAvatar));

            // anchoring
            UseNodeAnchoringCalculatorToggle.SetValueWithoutNotify(components.Select(m => m.IsAnchored));

            if (components.Any(m => !m.IsAnchored))
                AnchoringParametersContainer?.Hide();
            else
                AnchoringParametersContainer?.Display();

            AnchoringNodeAssetField.SetValueWithoutNotify(components.Select(m => UIManager.Instance.inspectorPanel.FindPanel(m.anchoringAssetId != -1 ? m.anchoringAssetId : m.anchoringAssetFrontId)));

            if (components.Any(m => UIManager.Instance.inspectorPanel.FindPanel(m.anchoringAssetId != -1 ? m.anchoringAssetId : m.anchoringAssetFrontId) != null))
                AnchoringOffsetsContainer.Display();
            else
                AnchoringOffsetsContainer.Hide();

            // binding
            UseNodeBindingCalculatorToggle.SetValueWithoutNotify(components.Select(m => m.UseBindingCalculator));

            if (components.Any(m => !m.UseBindingCalculator))
                BindingParametersContainer?.Hide();
            else
                BindingParametersContainer?.Display();

            BindingNodeAssetField.SetValueWithoutNotify(components.Select(m => UIManager.Instance.inspectorPanel.FindPanel(m.bindingAssetId != -1 ? m.bindingAssetId : m.bindingAssetFrontId)));

            if (components.Any(m => UIManager.Instance.inspectorPanel.FindPanel(m.bindingAssetId != -1 ? m.bindingAssetId : m.bindingAssetFrontId) != null))
                BindingOffsetsContainer.Display();
            else
                BindingOffsetsContainer.Hide();

            BindingBoneDropdown.SetValueWithoutNotify(components.Select(m => BoneNameUIHelper.GetReadableBoneName(m.bindingBoneName)));

            // gizmos
            selectedComponentsGizmoData.Clear();
            components.ForEach(((c) =>
            {
                UpdateOffsetsCalculatorsLabel(c, out (Vector3 position, Quaternion rotation) nodeAnchoringTransform,
                                                 out (Vector3 position, Quaternion rotation) nodeBoundTransform,
                                                 out (Vector3 position, Quaternion rotation) boneBindingTransform);

                // gizmo
                this.selectedComponentsGizmoData.Add(new()
                {
                    canBeDisplayed = c.PoseAssetName != null && c.PoseAssetName != string.Empty,

                    isAnchored = c.IsAnchored && UIManager.Instance.inspectorPanel.FindPanel(c.anchoringAssetId != -1 ? c.anchoringAssetId : c.anchoringAssetFrontId) != null,
                    nodeAnchoringTransform = nodeAnchoringTransform,

                    isBound = c.UseBindingCalculator && UIManager.Instance.inspectorPanel.FindPanel(c.bindingAssetId != -1 ? c.bindingAssetId : c.bindingAssetFrontId) != null,
                    nodeBoundTransform = nodeBoundTransform,
                    boneBindingTransform = boneBindingTransform,

                    poseName = c.PoseAssetName
                });
            }));
        }

        #region Offsets calculators

        private void UpdateOffsetsCalculatorsLabel(SkeletonVisualizerComponentMessage.InformationMessage c, out (Vector3 position, Quaternion rotation) nodeAnchoringTransform,
                                                                                                            out (Vector3 position, Quaternion rotation) nodeBoundTransform,
                                                                                                            out (Vector3 position, Quaternion rotation) boneBindingTransform)
        {
            nodeAnchoringTransform = (Vector3.zero, Quaternion.identity);
            nodeBoundTransform = (Vector3.zero, Quaternion.identity);
            boneBindingTransform = (Vector3.zero, Quaternion.identity);

            if (!IntraversePoseRegister.Instance.PoseAnimationByAssetName.TryGetValue(c.PoseAssetName, out PoseAnimation poseAnimation))
                return;

            // anchoring
            int nodeAnchorId = c.anchoringAssetId != -1 ? c.anchoringAssetId : c.anchoringAssetFrontId;
            AssetGraphPanel nodeAnchorAsset = UIManager.Instance.inspectorPanel.FindPanel(nodeAnchorId);

            // binding
            int nodeBoundId = c.bindingAssetId != -1 ? c.bindingAssetId : c.bindingAssetFrontId;
            AssetGraphPanel nodeBoundAsset = UIManager.Instance.inspectorPanel.FindPanel(nodeBoundId);

            if (nodeAnchorAsset == null && nodeBoundAsset == null)
                return;

            // compute skeleton
            AssetGraphPanel holdingAsset = UIManager.Instance.inspectorPanel.FindPanel(c.AssetId);
            (Vector3, Quaternion) skeletonRoot = (holdingAsset.transform.position, holdingAsset.transform.rotation);
            Dictionary<uint, (Vector3 position, Quaternion rotation)> bonePoseWorldTransforms = ComputePoseWorldTransforms(poseAnimation, skeletonRoot);

            uint anchoredBone = poseAnimation.poseClip.Anchor.bone;
            UpdateAnchoringOffset(nodeAnchorAsset, anchoredBone, bonePoseWorldTransforms);
            nodeAnchoringTransform.position = nodeAnchorAsset?.transform.position ?? Vector3.zero;
            nodeAnchoringTransform.rotation = nodeAnchorAsset?.transform.rotation ?? Quaternion.identity;

            uint bindingNode = BoneTypeHelper.GetBoneNames().FirstOrDefault(x => x.Value == c.bindingBoneName).Key;
            UpdateBindingOffset(nodeBoundAsset, bindingNode, bonePoseWorldTransforms);
            nodeBoundTransform.position = nodeBoundAsset?.transform.position ?? Vector3.zero;
            nodeBoundTransform.rotation = nodeBoundAsset?.transform.rotation ?? Quaternion.identity;

            if (bonePoseWorldTransforms.TryGetValue(bindingNode, out var boneBindingTransformValue))
            {
                boneBindingTransform = boneBindingTransformValue;
            }
        }

        private void UpdateAnchoringOffset(AssetGraphPanel nodeAnchorAsset, uint anchoringBone, Dictionary<uint, (Vector3 position, Quaternion rotation)> bonePoseWorldTransforms)
        {
            if (nodeAnchorAsset == null)
                return;

            if (!bonePoseWorldTransforms.TryGetValue(anchoringBone, out var boneWorldTransform))
                return;

            Vector3 positionOffset = boneWorldTransform.position - nodeAnchorAsset.transform.position;
            Quaternion rotationOffset = Quaternion.Inverse(nodeAnchorAsset.transform.rotation) * boneWorldTransform.rotation;
            Vector3 rotationOffsetEuler = rotationOffset.eulerAngles;

            AnchoringPositionOffsetLabel.text = $"Position offset :  X: {positionOffset.x:0.00}, Y: {positionOffset.y:0.00}, Z: {positionOffset.z:0.00}";
            AnchoringRotationOffsetLabel.text = $"Rotation offset :  X: {rotationOffsetEuler.x:0.00}, Y: {rotationOffsetEuler.y:0.00}, Z: {rotationOffsetEuler.z:0.00}";
        }

        private void UpdateBindingOffset(AssetGraphPanel nodeBoundAsset, uint bindingBone, Dictionary<uint, (Vector3 position, Quaternion rotation)> bonePoseWorldTransforms)
        {
            if (nodeBoundAsset == null)
                return;

            if (!bonePoseWorldTransforms.TryGetValue(bindingBone, out var boneWorldTransform))
            {
                BindingPositionOffsetLabel.text = "This bone is not included in the current skeleton pose.";
                BindingRotationOffsetLabel.text = "Please choose another bone or pose.";
                return;
            }

            Vector3 positionOffset = nodeBoundAsset.transform.position - boneWorldTransform.position;
            Quaternion rotationOffset = Quaternion.Inverse(boneWorldTransform.rotation) * nodeBoundAsset.transform.rotation; // correct, but beware that will not always give the easiest answer
            Vector3 rotationOffsetEuler = rotationOffset.eulerAngles;

            BindingPositionOffsetLabel.text = $"Position offset :  X: {positionOffset.x:0.00}, Y: {positionOffset.y:0.00}, Z: {positionOffset.z:0.00}";
            BindingRotationOffsetLabel.text = $"Rotation offset :  X: {rotationOffsetEuler.x:0.00}, Y: {rotationOffsetEuler.y:0.00}, Z: {rotationOffsetEuler.z:0.00}";
        }

        #endregion Offsets calculators

        #region Gizmo

        private struct GizmoData
        {
            public bool canBeDisplayed;
            public bool isAnchored;
            public (Vector3 position, Quaternion rotation) nodeAnchoringTransform;
            public bool isBound;
            public (Vector3 position, Quaternion rotation) nodeBoundTransform;
            public (Vector3 position, Quaternion rotation) boneBindingTransform;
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
                if (k >= selectedComponentsGizmoData.Count)
                    break;

                GizmoData gizmoData = selectedComponentsGizmoData[k++];

                if (!gizmoData.canBeDisplayed)
                    continue;

                panelAsset.transform.GetPositionAndRotation(out Vector3 rootPosition, out Quaternion rootRotation);

                if (camera == null)
                    camera = Camera.main;

                if (gizmoData.isAnchored)
                {
                    DrawTransform(rootPosition, rootRotation, ARROWS_LENGTH, ARROWS_ANGLE);

                    PicturalGizmo.DrawAnchor(gizmoData.nodeAnchoringTransform.position + 0.01f * (camera.transform.right - camera.transform.up), camera.transform.forward, camera.transform.up, ANCHOR_SIZE, ANCHORING_COLOR);

                    DotLineGizmo.DisplayLine(rootPosition, gizmoData.nodeAnchoringTransform.position, color: ANCHORING_COLOR);
                    DrawTransform(gizmoData.nodeAnchoringTransform.position, gizmoData.nodeAnchoringTransform.rotation, ARROWS_LENGTH, ARROWS_ANGLE);
                }

                if (gizmoData.isBound)
                {
                    DotLineGizmo.DisplayLine(gizmoData.nodeBoundTransform.position, gizmoData.boneBindingTransform.position, color: BINDING_COLOR);

                    PicturalGizmo.DrawChain(gizmoData.nodeBoundTransform.position + 0.01f * (camera.transform.right - camera.transform.up), camera.transform.forward, camera.transform.up, BINDING_SIZE, BINDING_COLOR);
                    DrawTransform(gizmoData.nodeBoundTransform.position, gizmoData.nodeBoundTransform.rotation, ARROWS_LENGTH, ARROWS_ANGLE);

                    DrawTransform(gizmoData.boneBindingTransform.position, gizmoData.boneBindingTransform.rotation, ARROWS_LENGTH, ARROWS_ANGLE);
                }

                // draw the skeleton for pose

                if (gizmoData.poseName == null
                    || !IntraversePoseRegister.Instance.PoseAnimationByAssetName.TryGetValue(gizmoData.poseName, out PoseAnimation poseAnimation))
                    continue;

                SkeletonGizmo.DrawSkeletonPose(poseAnimation, rootPosition, rootRotation, mainCameraReference: camera);
            }
        }

        private const float ARROWS_LENGTH = 0.05f;
        private const float ARROWS_ANGLE = 15f;
        private const float ANCHOR_SIZE = 0.025f;
        private static readonly Color ANCHORING_COLOR = Color.gray;

        private const float BINDING_SIZE = 0.025f;
        private static readonly Color BINDING_COLOR = (Color.cyan + Color.blue * 0.5f) / 1.5f;

        private static readonly Color X_ARROW_COLOR = (Color.red + 0.5f * Color.yellow) / 1.5f;
        private static readonly Color Y_ARROW_COLOR = (Color.green + 0.5f * Color.yellow) / 1.5f;
        private static readonly Color Z_ARROW_COLOR = (Color.blue + 0.5f * Color.yellow) / 1.5f;

        private Camera camera;

        private static void DrawTransform(Vector3 position, Quaternion rotation, float size = 1f, float arrowsAngle = 15f)
        {
            SimpleArrowGizmo.DrawFullArrow(position, position + rotation * Vector3.right * size, arrowsAngle, true, X_ARROW_COLOR);
            SimpleArrowGizmo.DrawFullArrow(position, position + rotation * Vector3.up * size, arrowsAngle, true, Y_ARROW_COLOR);
            SimpleArrowGizmo.DrawFullArrow(position, position + rotation * Vector3.forward * size, arrowsAngle, true, Z_ARROW_COLOR);
        }

        #endregion Gizmo
    }
}