using DigitalTwinMaker.Inspector;
using DigitalTwinMaker.Scene;
using DigitalTwinMaker.UI;
using Dreamtime.Pose;
using inetum.unityUtils;
using System.Collections.Generic;
using System.Linq;
using umi3d.common.userCapture;
using UnityEngine;
using UnityEngine.UIElements;

namespace DigitalTwinMaker.ComponentInspector
{
    public class ComponentSkeletonPoseOnInteractionInspector : AbstractModifierInspector
    {
        public InspectorToggleField IsSymmetryHandledToggle;
        public InspectorDropdownStringField OriginBoneNameDropdown;
        public InspectorDropdownStringField OriginBoneCoupleNameDropdown;
        public InspectorFloatField ActivationDistanceField;
        public InspectorToggleField IgnoreHeightToggle;

        private PoseModeAbstractSubcomponentInspector ProximityModeInspector;
        private PoseModeAbstractSubcomponentInspector SelectionModeInspector;
        private ManipulationPoseModeAbstractSubcomponentInspector ManipulationModeInspector;

        public ComponentSkeletonPoseOnInteractionInspector(string label, string type, List<AbstractComponent> components) : base(label, type, components)
        {
            this.ProximityModeInspector = new PoseModeAbstractSubcomponentInspector(this, "1");
            this.SelectionModeInspector = new PoseModeAbstractSubcomponentInspector(this, "2");
            this.ManipulationModeInspector = new ManipulationPoseModeAbstractSubcomponentInspector(this, "3");
        }

        public override void BindUI()
        {
            this.IsSymmetryHandledToggle = this.inspectorUi.Q<InspectorToggleField>("t_is_symmetrical");
            this.IsSymmetryHandledToggle.OnValueChanged += OnIsSymmetryHandledChanged;

            this.OriginBoneNameDropdown = this.inspectorUi.Q<InspectorDropdownStringField>("dd_bone");
            this.OriginBoneNameDropdown.ClearOptions();
            this.OriginBoneNameDropdown.AddOptions(BoneNameUIHelper.Bones.Where(x => x.boneType is not (BoneType.None or BoneType.LastBone))
                                                  .Select(x => x.readableName)
                                                  .Where(x => x != string.Empty)
                                                  .ToArray());
            //OriginBoneNameDropdown.UseDefaultValue = true;
            this.OriginBoneNameDropdown.OnValueChanged += OnOriginBoneChanged;

            this.OriginBoneCoupleNameDropdown = this.inspectorUi.Q<InspectorDropdownStringField>("dd_bone_couple");
            this.OriginBoneCoupleNameDropdown.ClearOptions();
            this.OriginBoneCoupleNameDropdown.AddOptions(BoneNameUIHelper.Bones.Where(x => x.boneType is not (BoneType.None or BoneType.LastBone))
                                                  .Select(x => x.coupleName)
                                                  .Distinct()
                                                  .ToArray());
            //OriginBoneNameDropdown.UseDefaultValue = true;
            this.OriginBoneCoupleNameDropdown.OnValueChanged += OnOriginBoneCoupleChanged;

            this.ActivationDistanceField = this.inspectorUi.Q<InspectorFloatField>("ff_distance");
            this.ActivationDistanceField.OnValueChanged += OnActivationDistanceChanged;

            this.IgnoreHeightToggle = this.inspectorUi.Q<InspectorToggleField>("t_ignore_height");
            this.IgnoreHeightToggle.OnValueChanged += OnIgnoreHeightChanged;

            this.ProximityModeInspector.BindUI(this.inspectorUi.Q<VisualElement>("c_proximity_mode"));
            this.SelectionModeInspector.BindUI(this.inspectorUi.Q<VisualElement>("c_selection_mode"));
            this.ManipulationModeInspector.BindUI(this.inspectorUi.Q<VisualElement>("c_manipulation_mode"));

            this.inspectorUi.Q<Button>("remove").clickable.clicked += () =>
            {
                UIManager.Instance.OpenDeleteComponentPopUp(this.Components[0], this.label);
            };
        }

        private void OnIsSymmetryHandledChanged(bool newValue, bool firstModification)
        {
            ComponentSkeletonPoseOnInteractionMessage.SetIsSymmetryHandled message = new() { IsSymmetryHandled = newValue };
            SketchAPI.SendMessageToComponents(message, this.Components, false);
        }

        private void OnActivationDistanceChanged(float newValue, bool firstModification)
        {
            ComponentSkeletonPoseOnInteractionMessage.SetActivationDistanceMessage message = new() { ActivationDistance = newValue };
            SketchAPI.SendMessageToComponents(message, this.Components, false);
        }

        private void OnIgnoreHeightChanged(bool newValue, bool firstModification)
        {
            ComponentSkeletonPoseOnInteractionMessage.SetIgnoreHeightInDistanceMessage message = new() { IgnoreHeightInDistance = newValue };
            SketchAPI.SendMessageToComponents(message, this.Components, false);
        }

        private void OnOriginBoneChanged(string newValue, bool firstModification)
        {
            ComponentSkeletonPoseOnInteractionMessage.SetOriginBoneMessage message = new() { OriginBoneName = BoneNameUIHelper.GetRealBoneName(newValue) };
            SketchAPI.SendMessageToComponents(message, this.Components, false);
        }

        private void OnOriginBoneCoupleChanged(string newValue, bool firstModification)
        {
            ComponentSkeletonPoseOnInteractionMessage.SetOriginBoneCoupleMessage message = new() { OriginBoneCoupleName = BoneNameUIHelper.Bones.Find(c => c.coupleName == newValue).name };
            SketchAPI.SendMessageToComponents(message, this.Components, false);
        }

        public override void UpdateUI()
        {
            IEnumerable<ComponentSkeletonPoseOnInteractionMessage.InformationMessage> components = this.Components.Select(x => x.GetInformation() as ComponentSkeletonPoseOnInteractionMessage.InformationMessage);

            if (components.Any(x => !x.IsSymmetryHandled))
            {
                this.OriginBoneCoupleNameDropdown?.Hide();
                this.OriginBoneNameDropdown?.Display();
            }
            else
            {
                this.OriginBoneNameDropdown?.Hide();
                this.OriginBoneCoupleNameDropdown?.Display();
            }

            this.IsSymmetryHandledToggle.SetValueWithoutNotify(components.Select(m => m.IsSymmetryHandled));

            this.OriginBoneNameDropdown.SetValueWithoutNotify(components.Select(m => BoneNameUIHelper.GetReadableBoneName(m.OriginBoneName)));
            this.OriginBoneCoupleNameDropdown.SetValueWithoutNotify(components.Select(m => BoneNameUIHelper.GetCoupleName(m.OriginBoneCoupleName)));
            this.ActivationDistanceField.SetValueWithoutNotify(components.Select(m => m.ActivationDistance));
            this.IgnoreHeightToggle.SetValueWithoutNotify(components.Select(m => m.IgnoreHeightInDistance));

            this.ProximityModeInspector.UpdateUI(components, components.Select(x => x.ProximityPoseMode));
            this.SelectionModeInspector.UpdateUI(components, components.Select(x => x.SelectionPoseMode));
            this.ManipulationModeInspector.UpdateUI(components, components.Select(x => x.ManipulationPoseMode));

            this.selectedComponentsGizmoData.Clear();
            components.ForEach((c) =>
            {
                this.selectedComponentsGizmoData.Add(new()
                {
                    distance = c.ActivationDistance,
                    isCylindric = c.IgnoreHeightInDistance
                });
            });
        }

        #region Gizmo

        private struct GizmoData
        {
            public float distance;
            public bool isCylindric;
        }

        private List<GizmoData> selectedComponentsGizmoData = new();

        public override void Display(VisualElement parent)
        {
            base.Display(parent);
            this.ProximityModeInspector.Display(parent);
            this.SelectionModeInspector.Display(parent);
            this.ManipulationModeInspector.Display(parent);
            GizmoDrawer.AddGizmoToDraw(DisplayGizmoAxe);
        }

        public override void Hide()
        {
            base.Hide();
            this.ProximityModeInspector.Hide();
            this.SelectionModeInspector.Hide();
            this.ManipulationModeInspector.Hide();
            GizmoDrawer.RemoveGizmoToDraw(DisplayGizmoAxe);
        }

        private void DisplayGizmoAxe()
        {
            int k = 0;
            foreach (AssetGraphPanel panel in SketchAPI.CurrentItemsSelected)
            {
                GizmoData gizmoData = this.selectedComponentsGizmoData[k++];
                CircleGizmo.Draw(panel.transform.position, gizmoData.distance, 100, Vector3.up, Vector3.up, GizmoDrawer.DefaultMaterial);
                if (gizmoData.isCylindric)
                {
                    CircleGizmo.Draw(panel.transform.position + Vector3.up * gizmoData.distance, gizmoData.distance, 100, Vector3.up, Vector3.up, GIZMO_COLOR);
                    CircleGizmo.Draw(panel.transform.position - Vector3.up * gizmoData.distance, gizmoData.distance, 100, Vector3.up, Vector3.up, GIZMO_COLOR);

                    for (int i = 0; i < NUMBER_OF_CYLINDER_LINES; i++)
                    {
                        float angle = 2 * Mathf.PI * i / NUMBER_OF_CYLINDER_LINES;
                        Vector3 pos = gizmoData.distance * (Mathf.Cos(angle) * Vector3.forward + Mathf.Sin(angle) * Vector3.left);
                        DotLineGizmo.DisplayLine(panel.transform.position + pos + Vector3.up * gizmoData.distance,
                                                 panel.transform.position + pos - Vector3.up * gizmoData.distance,
                                                 material: GizmoDrawer.ModifiableMaterial, color: GIZMO_COLOR);
                    }
                }
                else
                {
                    for (int i = 0; i < NUMBER_OF_DISK_LINES; i++)
                    {
                        float angle = 2 * Mathf.PI * i / NUMBER_OF_DISK_LINES;
                        Vector3 normal = gizmoData.distance * (Mathf.Cos(angle) * Vector3.forward + Mathf.Sin(angle) * Vector3.left);
                        CircleGizmo.Draw(panel.transform.position, gizmoData.distance, 100, Vector3.up, normal, GIZMO_COLOR);
                    }
                }
            }
        }

        private const int NUMBER_OF_CYLINDER_LINES = 32;
        private const int NUMBER_OF_DISK_LINES = 12;
        private static readonly Color GIZMO_COLOR = Color.cyan;

        #endregion Gizmo
    }
}