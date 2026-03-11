using DigitalTwinMaker.Inspector;
using DigitalTwinMaker.Scene;
using DigitalTwinMaker.UI;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace DigitalTwinMaker.ComponentInspector
{
    public class ComponentManipulationSwitchButtonInspector : ComponentAbstractManipulationInspector
    {
        #region Fields
        #region UI Toolkit Element

        private CustomTextField nameInput;
        private CustomVector3Field interactionBoxPosition;
        private CustomFloatField interactionBoxRadius;

        private CustomVector3Field translationAxisField;
        private CustomVector3Field offsetField;
        private CustomVector2Field distanceRangeField;

        private CustomTextField nameOperationUpInput;
        private CustomTextField nameOperationDownInput;
        private CustomTextField nameEventUpInput;
        private CustomTextField nameEventDownInput;

        private VisualElement delay;
        private CustomFloatField activationDelay;
        private CustomFloatField translationSpeed;

        private CustomDropdownMenu<SwitchButtonMode> inputMode;
        private CustomDropdownMenu<SwitchButtonState> stateInput;
        #endregion

        #region List for stocking messages informations values

        private readonly List<string> nameValues = new();
        private readonly List<Vector3> interactionBoxPositions = new();
        private readonly List<float> interactionRadius = new();
        private readonly List<Vector3> offsetValues = new();
        private readonly List<Vector3> axisValues = new();
        private readonly List<Vector2> rangeValues = new();
        private readonly List<Vector3> worldPositionWithoutComponentValues = new();
        private readonly List<string> upOperationNameValues = new();
        private readonly List<string> downOperationNameValues = new();
        private readonly List<string> upEventNameValues = new();
        private readonly List<string> downEventNameValues = new();
        private readonly List<float> delayValues = new();
        private readonly List<float> translationSpeedValues = new();
        private readonly List<SwitchButtonMode> modeInputValues = new();
        private readonly List<SwitchButtonState> switchStateValues = new();
        private readonly List<List<InformationManipulationOperationMessage>> operationValues = new();
        #endregion
        #endregion

        #region Methods
        public ComponentManipulationSwitchButtonInspector(string label, string type, List<AbstractComponent> components) : base(label, type, components)
        {
            this.limitOneOperation = true;
        }

        public override void AddOperation()
        {
            // Not usefull here
        }

        private void CreateBothOperation()
        {
            List<InformationManipulationOperationMessage> operations = this.operationValues[0];
            if (operations.Count < 1)
            {
                var operationUpMessage = new InformationOperationSwitchButtonMessage { operationType = TypeOfOperation.Up };
                var operationDownMessage = new InformationOperationSwitchButtonMessage { operationType = TypeOfOperation.Down };
                SketchAPI.SendMessageToComponents(operationUpMessage, this.Components, true);
                SketchAPI.SendMessageToComponents(operationDownMessage, this.Components, true);
            }
        }

        protected override void BindSpecificOperationUI(VisualElement operationUI, InformationManipulationOperationMessage message)
        {
            // Not usefull here
        }

        private void ClearValues()
        {
            this.nameValues.Clear();
            this.interactionBoxPositions.Clear();
            this.interactionRadius.Clear();
            this.offsetValues.Clear();
            this.axisValues.Clear();
            this.rangeValues.Clear();
            this.worldPositionWithoutComponentValues.Clear();
            this.upOperationNameValues.Clear();
            this.downOperationNameValues.Clear();
            this.upEventNameValues.Clear();
            this.downEventNameValues.Clear();
            this.delayValues.Clear();
            this.translationSpeedValues.Clear();
            this.modeInputValues.Clear();
            this.switchStateValues.Clear();
            this.operationValues.Clear();
        }

        private void UpdateValuesForEachElement()
        {
            this.nameInput.SetValue(this.nameValues);
            this.interactionBoxPosition.SetValue(this.interactionBoxPositions);
            this.interactionBoxRadius.SetValue(this.interactionRadius);
            this.translationAxisField.SetValue(this.axisValues);
            this.distanceRangeField.SetValue(this.rangeValues);
            this.nameOperationUpInput.SetValue(this.upOperationNameValues);
            this.nameOperationDownInput.SetValue(this.downOperationNameValues);
            this.nameEventUpInput.SetValue(this.upEventNameValues);
            this.nameEventDownInput.SetValue(this.downEventNameValues);
            this.activationDelay.SetValue(this.delayValues);
            this.stateInput.SetValues(this.switchStateValues);
            this.inputMode.SetValues(this.modeInputValues);
            this.translationSpeed.SetValue(this.translationSpeedValues);
        }

        private void HideOrDisplayActivationDelay()
        {
            switch (this.inputMode.Value)
            {
                case SwitchButtonMode.Press:
                case SwitchButtonMode.Hold:
                    this.delay.Hide();
                    break;
                case SwitchButtonMode.Delay:
                    this.delay.Display();
                    break;
                default:
                    break;
            }
        }

        public override void BindUI()
        {
            // Manipulation Name
            this.nameInput = new CustomTextField(this.inspectorUi.Q<TextField>("nameInput"));
            this.nameInput.OnValueChanged += (value, b) =>
            {
                var message = new SetNameManipulationMessage { name = value };
                SketchAPI.SendMessageToComponents(message, this.Components, b);
            };

            //Interaction zone
            this.interactionBoxPosition = new CustomVector3Field("Position", this.inspectorUi.Q<VisualElement>("interactionBoxPosition"));
            this.interactionBoxPosition.SetDOF(Vector3.one);
            this.interactionBoxPosition.OnXChanged += (x, b) =>
            {
                var message = new SetInteractionSpherePositionXManipulationMessage { positionX = x };
                SketchAPI.SendMessageToComponents(message, this.Components, b);
            };
            this.interactionBoxPosition.OnYChanged += (y, b) =>
            {
                var message = new SetInteractionSpherePositionYManipulationMessage { positionY = y };
                SketchAPI.SendMessageToComponents(message, this.Components, b);
            };
            this.interactionBoxPosition.OnZChanged += (z, b) =>
            {
                var message = new SetInteractionSpherePositionZManipulationMessage { positionZ = z };
                SketchAPI.SendMessageToComponents(message, this.Components, b);
            };

            this.interactionBoxRadius = new CustomFloatField(this.inspectorUi.Q<TextField>("interactionBoxRadius"));
            this.interactionBoxRadius.OnValueChanged += (v, b) =>
            {
                var message = new SetInteractionSphereRadiusManipulationMessage { radius = v };
                SketchAPI.SendMessageToComponents(message, this.Components, b);
            };

            // Translation field
            this.offsetField = new CustomVector3Field("Offset", this.inspectorUi.Q<VisualElement>("offset"));
            this.offsetField.OnXChanged += (x, b) =>
            {
                // TODO
            };
            this.offsetField.OnYChanged += (y, b) =>
            {
                // TODO
            };
            this.offsetField.OnZChanged += (z, b) =>
            {
                // TODO
            };

            this.translationAxisField = new CustomVector3Field("Axis", this.inspectorUi.Q<VisualElement>("axis"));
            this.translationAxisField.OnXChanged += (x, b) =>
            {
                var message = new SetSwitchAxisXSliderMessage { axeX = x };
                SketchAPI.SendMessageToComponents(message, this.Components, b);
            };
            this.translationAxisField.OnYChanged += (y, b) =>
            {
                var message = new SetSwitchAxisYSliderMessage { axeY = y };
                SketchAPI.SendMessageToComponents(message, this.Components, b);
            };
            this.translationAxisField.OnZChanged += (z, b) =>
            {
                var message = new SetSwitchAxisZSliderMessage { axeZ = z };
                SketchAPI.SendMessageToComponents(message, this.Components, b);
            };

            this.distanceRangeField = new CustomVector2Field("Range", this.inspectorUi.Q<VisualElement>("rangeTranslation"), "Min", "Max", "", "m");
            this.distanceRangeField.SetDOF(Vector2.one);
            this.distanceRangeField.OnXChanged += (x, b) =>
            {
                var message = new SetSwitchDistanceRangeMinSliderMessage { min = x };
                SketchAPI.SendMessageToComponents(message, this.Components, b);
            };
            this.distanceRangeField.OnYChanged += (y, b) =>
            {
                var message = new SetSwitchDistanceRangeMaxSliderMessage { max = y };
                SketchAPI.SendMessageToComponents(message, this.Components, b);
            };

            // Operations and Event name
            this.nameOperationUpInput = new CustomTextField(this.inspectorUi.Q<TextField>("upOperation"));
            this.nameOperationUpInput.OnValueChanged += (value, b) =>
            {
                var message = new SetUpOperationNameMessage { upOperationName = value };
                SketchAPI.SendMessageToComponents(message, this.Components, b);
                this.operationValues[0][0].name = value;
                SendOperationData(this.operationValues[0][0]);
            };

            this.nameOperationDownInput = new CustomTextField(this.inspectorUi.Q<TextField>("downOperation"));
            this.nameOperationDownInput.OnValueChanged += (value, b) =>
            {
                var message = new SetDownOperationNameMessage { downOperationName = value };
                SketchAPI.SendMessageToComponents(message, this.Components, b);
                this.operationValues[0][1].name = value;
                SendOperationData(this.operationValues[0][1]);
            };
            this.nameEventUpInput = new CustomTextField(this.inspectorUi.Q<TextField>("upEvent"));
            this.nameEventUpInput.OnValueChanged += (value, b) =>
            {
                var message = new SetUpEventNameMessage { upEventName = value };
                SketchAPI.SendMessageToComponents(message, this.Components, b);
            };
            this.nameEventDownInput = new CustomTextField(this.inspectorUi.Q<TextField>("downEvent"));
            this.nameEventDownInput.OnValueChanged += (value, b) =>
            {
                var message = new SetDownEventNameMessage { downEventName = value };
                SketchAPI.SendMessageToComponents(message, this.Components, b);
            };

            // Activation time delay 
            this.delay = this.inspectorUi.Q<VisualElement>("holdDelay");
            this.activationDelay = new CustomFloatField(this.inspectorUi.Q<TextField>("activationDelay"));
            this.activationDelay.OnValueChanged += (value, b) =>
            {
                var message = new SetActivationDelayMessage { delay = value };
                SketchAPI.SendMessageToComponents(message, this.Components, b);
            };

            // Translation speed 
            this.translationSpeed = new CustomFloatField(this.inspectorUi.Q<TextField>("speed"));
            this.translationSpeed.OnValueChanged += (value, b) =>
            {
                var message = new SetTranslationSpeedMessage { speed = value };
                SketchAPI.SendMessageToComponents(message, this.Components, b);
            };

            // Dropdown input
            this.inputMode = new CustomDropdownMenu<SwitchButtonMode>("Activation mode", this.inspectorUi.Q<VisualElement>("dropdownMode"));
            this.inputMode.OnValueChanged += mode =>
            {
                var message = new SetSwitchButtonMode { mode = mode };
                SketchAPI.SendMessageToComponents(message, this.Components, true);
                HideOrDisplayActivationDelay();
            };

            this.stateInput = new CustomDropdownMenu<SwitchButtonState>("Default state", this.inspectorUi.Q<VisualElement>("dropdownSwitchState"));
            this.stateInput.OnValueChanged += state =>
            {
                var message = new SetSwitchButtonState { state = state };
                SketchAPI.SendMessageToComponents(message, this.Components, true);
            };

            // Remove
            this.inspectorUi.Q<Button>("remove").clickable.clicked += () =>
            {
                UIManager.Instance.OpenDeleteComponentPopUp(this.Components[0], this.label);
            };
        }

        public override void UpdateUI()
        {
            ClearValues();

            // Add messages values to list
            foreach (AbstractComponent component in this.Components)
            {
                var message = component.GetInformation() as InformationManipulationSwitchButtonMessage;
                this.nameValues.Add(message.name);
                this.interactionBoxPositions.Add(message.interactionSpherePosition);
                this.interactionRadius.Add(message.interactionSphereRadius);
                this.axisValues.Add(message.translationAxis);
                this.rangeValues.Add(message.distanceRange);
                this.worldPositionWithoutComponentValues.Add(message.worldPositionWithoutComponent);
                this.upOperationNameValues.Add(message.upOperationName);
                this.downOperationNameValues.Add(message.downOperationName);
                this.upEventNameValues.Add(message.upEventName);
                this.downEventNameValues.Add(message.downEventName);
                this.switchStateValues.Add(message.state);
                this.delayValues.Add(message.delay);
                this.modeInputValues.Add(message.mode);
                this.translationSpeedValues.Add(message.speed);
                this.operationValues.Add(message.operations);
            }

            UpdateValuesForEachElement();

            // Display activation delay if input mode is "Hold"
            HideOrDisplayActivationDelay();

            // Create the both operations if they aren't already created
            CreateBothOperation();
        }

        public override void Display(VisualElement parent)
        {
            base.Display(parent);
            GizmoDrawer.AddGizmoToDraw(DisplayGizmo);
        }

        public override void Hide()
        {
            base.Hide();
            GizmoDrawer.RemoveGizmoToDraw(DisplayGizmo);
        }

        private void DrawInteractionZoneGizmo()
        {
            int j = 0;
            foreach (AssetGraphPanel panel in SketchAPI.CurrentItemsSelected)
            {
                Vector3 center = panel.transform.position + panel.transform.TransformDirection(this.interactionBoxPositions[j]);
                CircleGizmo.Draw(center, this.interactionRadius[j], 30, panel.transform.forward, panel.transform.up, this.gizmoColor);
                CircleGizmo.Draw(center, this.interactionRadius[j], 30, panel.transform.up, panel.transform.forward, this.gizmoColor);
                CircleGizmo.Draw(center, this.interactionRadius[j], 30, panel.transform.up, panel.transform.right, this.gizmoColor);
                CrossGizmo.Draw3D(center, this.interactionRadius[j] / 8, GizmoDrawer.SecondMaterial, panel.transform.right + panel.transform.up, panel.transform.forward + panel.transform.right, this.gizmoColor);
                j++;
            }
        }

        private void DrawGuizmoTranslation()
        {
            GizmoDrawer.DefaultMaterial.SetPass(0);
            GL.Begin(GL.LINES);
            GL.Color(Color.red);

            int j = 0;
            foreach (AssetGraphPanel panel in SketchAPI.CurrentItemsSelected)
            {
                // Draw Guizmo Translation
                Vector3 direction = panel.transform.TransformDirection(this.axisValues[j]);
                Vector3 centerWithoutComponent = this.worldPositionWithoutComponentValues[j];

                Vector3 startPoint = centerWithoutComponent + direction * this.rangeValues[j].x;
                Vector3 endPoint = centerWithoutComponent + direction * this.rangeValues[j].y;

                DotLineGizmo.DisplayLine(startPoint, endPoint);
                CrossGizmo.Draw2D(startPoint, direction, this.rangeValues[j].magnitude / 10, GizmoDrawer.DefaultMaterial);
                CrossGizmo.Draw2D(endPoint, direction, this.rangeValues[j].magnitude / 10, GizmoDrawer.DefaultMaterial);
                SimpleArrowGizmo.Draw(endPoint, direction.normalized, this.rangeValues[j].magnitude / 10, 40, true, GizmoDrawer.DefaultMaterial);
            }

            GL.End();
        }

        public override void DisplayGizmo()
        {
            DrawGuizmoTranslation();
            DrawInteractionZoneGizmo();
        }
    }

    #endregion
}