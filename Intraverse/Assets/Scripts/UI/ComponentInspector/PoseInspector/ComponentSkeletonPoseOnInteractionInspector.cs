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
            IsSymmetryHandledToggle = inspectorUi.Q<InspectorToggleField>("t_is_symmetrical");
            IsSymmetryHandledToggle.OnValueChanged += OnIsSymmetryHandledChanged;

            OriginBoneNameDropdown = inspectorUi.Q<InspectorDropdownStringField>("dd_bone");
            OriginBoneNameDropdown.ClearOptions();
            OriginBoneNameDropdown.AddOptions(BoneNameUIHelper.Bones.Where(x => x.boneType is not (BoneType.None or BoneType.LastBone))
                                                  .Select(x => x.readableName)
                                                  .Where(x => x != string.Empty)
                                                  .ToArray());
            //OriginBoneNameDropdown.UseDefaultValue = true;
            OriginBoneNameDropdown.OnValueChanged += OnOriginBoneChanged;

            OriginBoneCoupleNameDropdown = inspectorUi.Q<InspectorDropdownStringField>("dd_bone_couple");
            OriginBoneCoupleNameDropdown.ClearOptions();
            OriginBoneCoupleNameDropdown.AddOptions(BoneNameUIHelper.Bones.Where(x => x.boneType is not (BoneType.None or BoneType.LastBone))
                                                  .Select(x => x.coupleName)
                                                  .Distinct()
                                                  .ToArray());
            //OriginBoneNameDropdown.UseDefaultValue = true;
            OriginBoneCoupleNameDropdown.OnValueChanged += OnOriginBoneCoupleChanged;

            ActivationDistanceField = inspectorUi.Q<InspectorFloatField>("ff_distance");
            ActivationDistanceField.OnValueChanged += OnActivationDistanceChanged;

            IgnoreHeightToggle = inspectorUi.Q<InspectorToggleField>("t_ignore_height");
            IgnoreHeightToggle.OnValueChanged += OnIgnoreHeightChanged;

            ProximityModeInspector.BindUI(inspectorUi.Q<VisualElement>("c_proximity_mode"));
            SelectionModeInspector.BindUI(inspectorUi.Q<VisualElement>("c_selection_mode"));
            ManipulationModeInspector.BindUI(inspectorUi.Q<VisualElement>("c_manipulation_mode"));

            inspectorUi.Q<Button>("remove").clickable.clicked += () =>
            {
                UIManager.Instance.OpenDeleteComponentPopUp(Components[0], label);
            };
        }

        private void OnIsSymmetryHandledChanged(bool newValue, bool firstModification)
        {
            ComponentSkeletonPoseOnInteractionMessage.SetIsSymmetryHandled message = new() { IsSymmetryHandled = newValue };
            SketchAPI.SendMessageToComponents(message, Components, false);
        }

        private void OnActivationDistanceChanged(float newValue, bool firstModification)
        {
            ComponentSkeletonPoseOnInteractionMessage.SetActivationDistanceMessage message = new() { ActivationDistance = newValue };
            SketchAPI.SendMessageToComponents(message, Components, false);
        }

        private void OnIgnoreHeightChanged(bool newValue, bool firstModification)
        {
            ComponentSkeletonPoseOnInteractionMessage.SetIgnoreHeightInDistanceMessage message = new() { IgnoreHeightInDistance = newValue };
            SketchAPI.SendMessageToComponents(message, Components, false);
        }

        private void OnOriginBoneChanged(string newValue, bool firstModification)
        {
            ComponentSkeletonPoseOnInteractionMessage.SetOriginBoneMessage message = new() { OriginBoneName = BoneNameUIHelper.GetRealBoneName(newValue) };
            SketchAPI.SendMessageToComponents(message, Components, false);
        }

        private void OnOriginBoneCoupleChanged(string newValue, bool firstModification)
        {
            ComponentSkeletonPoseOnInteractionMessage.SetOriginBoneCoupleMessage message = new() { OriginBoneCoupleName = BoneNameUIHelper.Bones.Find(c=>c.coupleName == newValue).name };
            SketchAPI.SendMessageToComponents(message, Components, false);
        }

        public override void UpdateUI()
        {
            var components = Components.Select(x => x.GetInformation() as ComponentSkeletonPoseOnInteractionMessage.InformationMessage);

            if (components.Any(x => !x.IsSymmetryHandled))
            {
                OriginBoneCoupleNameDropdown?.Hide();
                OriginBoneNameDropdown?.Display();
            }
            else
            {
                OriginBoneNameDropdown?.Hide();
                OriginBoneCoupleNameDropdown?.Display();
            }

            IsSymmetryHandledToggle.SetValueWithoutNotify(components.Select(m => m.IsSymmetryHandled));

            OriginBoneNameDropdown.SetValueWithoutNotify(components.Select(m => BoneNameUIHelper.GetReadableBoneName(m.OriginBoneName)));
            OriginBoneCoupleNameDropdown.SetValueWithoutNotify(components.Select(m => BoneNameUIHelper.GetCoupleName(m.OriginBoneCoupleName)));
            ActivationDistanceField.SetValueWithoutNotify(components.Select(m => m.ActivationDistance));
            IgnoreHeightToggle.SetValueWithoutNotify(components.Select(m => m.IgnoreHeightInDistance));

            ProximityModeInspector.UpdateUI(components, components.Select(x => x.ProximityPoseMode));
            SelectionModeInspector.UpdateUI(components, components.Select(x => x.SelectionPoseMode));
            ManipulationModeInspector.UpdateUI(components, components.Select(x => x.ManipulationPoseMode));

            selectedComponentsGizmoData.Clear();
            components.ForEach((c) =>
            {
                selectedComponentsGizmoData.Add(new()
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
                GizmoData gizmoData = selectedComponentsGizmoData[k++];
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