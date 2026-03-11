using DigitalTwinMaker.Inspector;
using DigitalTwinMaker.Scene;
using DigitalTwinMaker.UI;
using Dreamtime.Pose;
using inetum.unityUtils;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;

namespace DigitalTwinMaker.ComponentInspector
{
    public class ComponentPoseSelectorInspector : AbstractModifierInspector
    {
        private InspectorDropdownStringField dd_mode;
        private InspectorDropdownStringField dd_pose;
        private InspectorFloatField ff_distance;
        private InspectorFloatField ff_duration;
        private InspectorToggleField t_ignore_height;

        private VisualElement c_no_interaction_warning;

        private static class PoseConditionModeName
        {
            public const string TRIGGER = "Trigger";
            public const string HOLD = "Hold";
            public const string HOVER = "Hover";
            public const string DEFAULT = "Distance Only";

            public static string ToName(SkeletonPoseAnimatorComponentMode poseConditionMode)
            {
                return poseConditionMode switch
                {
                    SkeletonPoseAnimatorComponentMode.DEFAULT => DEFAULT,
                    SkeletonPoseAnimatorComponentMode.HOVER => HOVER,
                    SkeletonPoseAnimatorComponentMode.TRIGGER => TRIGGER,
                    SkeletonPoseAnimatorComponentMode.HOLD => HOLD,
                    _ => "None"
                };
            }

            public static SkeletonPoseAnimatorComponentMode ToMode(string poseConditionModeName)
            {
                return poseConditionModeName switch
                {
                    DEFAULT => SkeletonPoseAnimatorComponentMode.DEFAULT,
                    HOVER => SkeletonPoseAnimatorComponentMode.HOVER,
                    TRIGGER => SkeletonPoseAnimatorComponentMode.TRIGGER,
                    HOLD => SkeletonPoseAnimatorComponentMode.HOLD,
                    _ => SkeletonPoseAnimatorComponentMode.DEFAULT
                };
            }
        }

        public ComponentPoseSelectorInspector(string label, string type, List<AbstractComponent> components) : base(label, type, components)
        {
        }

        public override void BindUI()
        {
            this.dd_mode = this.inspectorUi.Q<InspectorDropdownStringField>("dd_action");
            this.dd_pose = this.inspectorUi.Q<InspectorDropdownStringField>("dd_pose");
            this.ff_distance = this.inspectorUi.Q<InspectorFloatField>("ff_distance");
            this.ff_duration = this.inspectorUi.Q<InspectorFloatField>("ff_duration");
            this.t_ignore_height = this.inspectorUi.Q<InspectorToggleField>("t_ignore_height");

            this.c_no_interaction_warning = this.inspectorUi.Q<VisualElement>("WarningContainer");

            this.dd_mode.ClearOptions();
            this.dd_pose.ClearOptions();

            this.dd_mode.AddOption(PoseConditionModeName.DEFAULT);
            this.dd_mode.AddOption(PoseConditionModeName.HOVER);
            this.dd_mode.AddOption(PoseConditionModeName.TRIGGER);
            this.dd_mode.AddOption(PoseConditionModeName.HOLD);

            this.ff_distance.SetValueWithoutNotify(1f);
            this.ff_duration.SetValueWithoutNotify(0f);

            this.dd_mode.OnValueChanged += OnModeChanged;

            this.dd_pose.OnValueChanged += OnPoseChanged;

            this.ff_distance.OnValueChanged += OnDistanceChanged;
            this.ff_duration.OnValueChanged += OnDurationChanged;
            this.t_ignore_height.OnValueChanged += OnIgnoreHeightChanged;

            this.inspectorUi.Q<Button>("remove").clickable.clicked += () =>
            {
                UIManager.Instance.OpenDeleteComponentPopUp(this.Components[0], this.label);
            };
        }

        private void OnPoseChanged(string newValue, bool firstModification)
        {
            SkeletonPoseAnimatorComponentMessage.SetPoseMessage message = new() { PoseName = newValue };
            SketchAPI.SendMessageToComponents(message, this.Components, false);
        }

        private void OnModeChanged(string newValue, bool firstModification)
        {
            SkeletonPoseAnimatorComponentMode newMode = PoseConditionModeName.ToMode(newValue);
            SkeletonPoseAnimatorComponentMessage.SetPoseConditionModeMessage message = new() { PoseConditionsMode = newMode };
            SketchAPI.SendMessageToComponents(message, this.Components, false);
        }

        private void OnDistanceChanged(float newValue, bool firstModification)
        {
            SkeletonPoseAnimatorComponentMessage.SetPoseActivationDistanceMessage message = new() { ActivationDistance = newValue };
            SketchAPI.SendMessageToComponents(message, this.Components, false);
        }

        private void OnIgnoreHeightChanged(bool newValue, bool firstModification)
        {
            SkeletonPoseAnimatorComponentMessage.SetIgnoreHeightInDistanceMessage message = new() { IgnoreHeightInDistance = newValue };
            SketchAPI.SendMessageToComponents(message, this.Components, false);
        }

        private void OnDurationChanged(float newValue, bool firstModification)
        {
            SkeletonPoseAnimatorComponentMessage.SetPoseDurationMessage message = new() { PoseDuration = newValue };
            SketchAPI.SendMessageToComponents(message, this.Components, false);
        }

        public override void UpdateUI()
        {
            IEnumerable<SkeletonPoseAnimatorComponentMessage.InformationMessage> components = this.Components.Select(x => x.GetInformation() as SkeletonPoseAnimatorComponentMessage.InformationMessage);

            if (components.Any(m => m.PoseConditionsMode != SkeletonPoseAnimatorComponentMode.TRIGGER))
            {
                this.ff_duration?.Hide();
            }
            else
            {
                this.ff_duration?.Display();
            }

            if (components.Any(m => m.PoseConditionsMode is SkeletonPoseAnimatorComponentMode.HOLD or SkeletonPoseAnimatorComponentMode.TRIGGER))
            {
                this.c_no_interaction_warning?.Display();
            }
            else
            {
                this.c_no_interaction_warning?.Hide();
            }

            this.dd_mode.SetValueWithoutNotify(components.Select(m => PoseConditionModeName.ToName(m.PoseConditionsMode)));

            this.dd_pose.ClearOptions();
            IntraversePoseRegister.Instance.PoseAnimations.ToList().ForEach(p =>
            {
                this.dd_pose.AddOption(p.Name);
            });
            this.dd_pose.SetValueWithoutNotify(components.Select(m => m.PoseName));

            this.ff_distance.SetValueWithoutNotify(components.Select(m => m.ActivationDistance));
            this.ff_duration.SetValueWithoutNotify(components.Select(m => m.PoseDuration));
            this.t_ignore_height.SetValueWithoutNotify(components.Select(m => m.IgnoreHeightInDistance));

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
            GizmoDrawer.AddGizmoToDraw(DisplayGizmoAxe);
        }

        public override void Hide()
        {
            base.Hide();
            GizmoDrawer.RemoveGizmoToDraw(DisplayGizmoAxe);
        }

        private void DisplayGizmoAxe()
        {
            GizmoDrawer.DefaultMaterial.SetPass(0);
            GL.Begin(GL.LINES);
            GL.Color(Color.magenta);

            int k = 0;
            foreach (AssetGraphPanel panel in SketchAPI.CurrentItemsSelected)
            {
                GizmoData gizmoData = this.selectedComponentsGizmoData[k++];
                CircleGizmo.Draw(panel.transform.position, gizmoData.distance, 100, Vector3.up, Vector3.up, GizmoDrawer.DefaultMaterial);
                if (gizmoData.isCylindric)
                {
                    CircleGizmo.Draw(panel.transform.position + Vector3.up * gizmoData.distance, gizmoData.distance, 100, Vector3.up, Vector3.up, GizmoDrawer.DefaultMaterial);
                    CircleGizmo.Draw(panel.transform.position - Vector3.up * gizmoData.distance, gizmoData.distance, 100, Vector3.up, Vector3.up, GizmoDrawer.DefaultMaterial);

                    for (int i = 0; i < NUMBER_OF_CYLINDER_LINES; i++)
                    {
                        float angle = 2 * Mathf.PI * i / NUMBER_OF_CYLINDER_LINES;
                        Vector3 pos = gizmoData.distance * (Mathf.Cos(angle) * Vector3.forward + Mathf.Sin(angle) * Vector3.left);
                        DotLineGizmo.DisplayLine(panel.transform.position + pos + Vector3.up * gizmoData.distance,
                                                 panel.transform.position + pos - Vector3.up * gizmoData.distance); ;
                    }
                }
                else
                {
                    for (int i = 0; i < NUMBER_OF_DISK_LINES; i++)
                    {
                        float angle = 2 * Mathf.PI * i / NUMBER_OF_DISK_LINES;
                        Vector3 normal = gizmoData.distance * (Mathf.Cos(angle) * Vector3.forward + Mathf.Sin(angle) * Vector3.left);
                        CircleGizmo.Draw(panel.transform.position, gizmoData.distance, 100, Vector3.up, normal, GizmoDrawer.DefaultMaterial);
                    }
                }
            }

            GL.End();
        }

        const int NUMBER_OF_CYLINDER_LINES = 32;
        const int NUMBER_OF_DISK_LINES = 12;

        #endregion Gizmo
    }
}