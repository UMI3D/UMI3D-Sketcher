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
            dd_mode = inspectorUi.Q<InspectorDropdownStringField>("dd_action");
            dd_pose = inspectorUi.Q<InspectorDropdownStringField>("dd_pose");
            ff_distance = inspectorUi.Q<InspectorFloatField>("ff_distance");
            ff_duration = inspectorUi.Q<InspectorFloatField>("ff_duration");
            t_ignore_height = inspectorUi.Q<InspectorToggleField>("t_ignore_height");

            c_no_interaction_warning = inspectorUi.Q<VisualElement>("WarningContainer");

            dd_mode.ClearOptions();
            dd_pose.ClearOptions();

            dd_mode.AddOption(PoseConditionModeName.DEFAULT);
            dd_mode.AddOption(PoseConditionModeName.HOVER);
            dd_mode.AddOption(PoseConditionModeName.TRIGGER);
            dd_mode.AddOption(PoseConditionModeName.HOLD);

            ff_distance.SetValueWithoutNotify(1f);
            ff_duration.SetValueWithoutNotify(0f);

            dd_mode.OnValueChanged += OnModeChanged;

            dd_pose.OnValueChanged += OnPoseChanged;

            ff_distance.OnValueChanged += OnDistanceChanged;
            ff_duration.OnValueChanged += OnDurationChanged;
            t_ignore_height.OnValueChanged += OnIgnoreHeightChanged;

            inspectorUi.Q<Button>("remove").clickable.clicked += () =>
            {
                UIManager.Instance.OpenDeleteComponentPopUp(Components[0], label);
            };
        }

        private void OnPoseChanged(string newValue, bool firstModification)
        {
            SkeletonPoseAnimatorComponentMessage.SetPoseMessage message = new() { PoseName = newValue };
            SketchAPI.SendMessageToComponents(message, Components, false);
        }

        private void OnModeChanged(string newValue, bool firstModification)
        {
            var newMode = PoseConditionModeName.ToMode(newValue);
            SkeletonPoseAnimatorComponentMessage.SetPoseConditionModeMessage message = new() { PoseConditionsMode = newMode };
            SketchAPI.SendMessageToComponents(message, Components, false);
        }

        private void OnDistanceChanged(float newValue, bool firstModification)
        {
            SkeletonPoseAnimatorComponentMessage.SetPoseActivationDistanceMessage message = new() { ActivationDistance = newValue };
            SketchAPI.SendMessageToComponents(message, Components, false);
        }

        private void OnIgnoreHeightChanged(bool newValue, bool firstModification)
        {
            SkeletonPoseAnimatorComponentMessage.SetIgnoreHeightInDistanceMessage message = new() { IgnoreHeightInDistance = newValue };
            SketchAPI.SendMessageToComponents(message, Components, false);
        }

        private void OnDurationChanged(float newValue, bool firstModification)
        {
            SkeletonPoseAnimatorComponentMessage.SetPoseDurationMessage message = new() { PoseDuration = newValue };
            SketchAPI.SendMessageToComponents(message, Components, false);
        }

        public override void UpdateUI()
        {
            var components = Components.Select(x => x.GetInformation() as SkeletonPoseAnimatorComponentMessage.InformationMessage);

            if (components.Any(m => m.PoseConditionsMode != SkeletonPoseAnimatorComponentMode.TRIGGER))
            {
                ff_duration?.Hide();
            }
            else
            {
                ff_duration?.Display();
            }

            if (components.Any(m => m.PoseConditionsMode is SkeletonPoseAnimatorComponentMode.HOLD or SkeletonPoseAnimatorComponentMode.TRIGGER))
            {
                c_no_interaction_warning?.Display();
            }
            else
            {
                c_no_interaction_warning?.Hide();
            }

            dd_mode.SetValueWithoutNotify(components.Select(m => PoseConditionModeName.ToName(m.PoseConditionsMode)));

            dd_pose.ClearOptions();
            IntraversePoseRegister.Instance.PoseAnimations.ToList().ForEach(p =>
            {
                dd_pose.AddOption(p.Name);
            });
            dd_pose.SetValueWithoutNotify(components.Select(m => m.PoseName));

            ff_distance.SetValueWithoutNotify(components.Select(m => m.ActivationDistance));
            ff_duration.SetValueWithoutNotify(components.Select(m => m.PoseDuration));
            t_ignore_height.SetValueWithoutNotify(components.Select(m => m.IgnoreHeightInDistance));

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
                GizmoData gizmoData = selectedComponentsGizmoData[k++];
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