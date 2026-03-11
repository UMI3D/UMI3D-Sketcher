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

        private readonly List<string> nameValues = new List<string>();
        private readonly List<Vector3> interactionBoxPositions = new List<Vector3>();
        private readonly List<float> interactionRadius = new List<float>();
        private readonly List<Vector3> offsetValues = new List<Vector3>();
        private readonly List<Vector3> axisValues = new List<Vector3>();
        private readonly List<Vector2> rangeValues = new List<Vector2>();
        private readonly List<Vector3> worldPositionWithoutComponentValues = new List<Vector3>();
        private readonly List<string> upOperationNameValues = new List<string>();
        private readonly List<string> downOperationNameValues = new List<string>();
        private readonly List<string> upEventNameValues = new List<string>();
        private readonly List<string> downEventNameValues = new List<string>();
        private readonly List<float> delayValues = new List<float>();
        private readonly List<float> translationSpeedValues = new List<float>();
        private readonly List<SwitchButtonMode> modeInputValues = new List<SwitchButtonMode>();
        private readonly List<SwitchButtonState> switchStateValues = new List<SwitchButtonState>();
        private readonly List<List<InformationManipulationOperationMessage>> operationValues = new List<List<InformationManipulationOperationMessage>>();
        #endregion
        #endregion

        #region Methods
        public ComponentManipulationSwitchButtonInspector(string label, string type, List<AbstractComponent> components) : base(label, type, components)
        {
            limitOneOperation = true;
        }

        public override void AddOperation()
        {
            // Not usefull here
        }

        private void CreateBothOperation()
        {
            List<InformationManipulationOperationMessage> operations = operationValues[0];
            if (operations.Count < 1)
            {
                var operationUpMessage = new InformationOperationSwitchButtonMessage { operationType = TypeOfOperation.Up };
                var operationDownMessage = new InformationOperationSwitchButtonMessage { operationType = TypeOfOperation.Down };
                SketchAPI.SendMessageToComponents(operationUpMessage, Components, true);
                SketchAPI.SendMessageToComponents(operationDownMessage, Components, true);
            }
        }

        protected override void BindSpecificOperationUI(VisualElement operationUI, InformationManipulationOperationMessage message)
        {
            // Not usefull here
        }

        private void ClearValues()
        {
            nameValues.Clear();
            interactionBoxPositions.Clear();
            interactionRadius.Clear();
            offsetValues.Clear();
            axisValues.Clear();
            rangeValues.Clear();
            worldPositionWithoutComponentValues.Clear();
            upOperationNameValues.Clear();
            downOperationNameValues.Clear();
            upEventNameValues.Clear();
            downEventNameValues.Clear();
            delayValues.Clear();
            translationSpeedValues.Clear();
            modeInputValues.Clear();
            switchStateValues.Clear();
            operationValues.Clear();
        }

        private void UpdateValuesForEachElement()
        {
            nameInput.SetValue(nameValues);
            interactionBoxPosition.SetValue(interactionBoxPositions);
            interactionBoxRadius.SetValue(interactionRadius);
            translationAxisField.SetValue(axisValues);
            distanceRangeField.SetValue(rangeValues);
            nameOperationUpInput.SetValue(upOperationNameValues);
            nameOperationDownInput.SetValue(downOperationNameValues);
            nameEventUpInput.SetValue(upEventNameValues);
            nameEventDownInput.SetValue(downEventNameValues);
            activationDelay.SetValue(delayValues);
            stateInput.SetValues(switchStateValues);
            inputMode.SetValues(modeInputValues);
            translationSpeed.SetValue(translationSpeedValues);
        }

        private void HideOrDisplayActivationDelay()
        {
            switch (inputMode.Value)
            {
                case SwitchButtonMode.Press:
                case SwitchButtonMode.Hold:
                    delay.Hide();
                    break;
                case SwitchButtonMode.Delay:
                    delay.Display();
                    break;
                default:
                    break;
            }
        }

        public override void BindUI()
        {
            // Manipulation Name
            nameInput = new CustomTextField(this.inspectorUi.Q<TextField>("nameInput"));
            nameInput.OnValueChanged += (value, b) =>
            {
                var message = new SetNameManipulationMessage { name = value };
                SketchAPI.SendMessageToComponents(message, Components, b);
            };

            //Interaction zone
            interactionBoxPosition = new CustomVector3Field("Position", this.inspectorUi.Q<VisualElement>("interactionBoxPosition"));
            interactionBoxPosition.SetDOF(Vector3.one);
            interactionBoxPosition.OnXChanged += (x, b) =>
            {
                var message = new SetInteractionSpherePositionXManipulationMessage { positionX = x };
                SketchAPI.SendMessageToComponents(message, Components, b);
            };
            interactionBoxPosition.OnYChanged += (y, b) =>
            {
                var message = new SetInteractionSpherePositionYManipulationMessage { positionY = y };
                SketchAPI.SendMessageToComponents(message, Components, b);
            };
            interactionBoxPosition.OnZChanged += (z, b) =>
            {
                var message = new SetInteractionSpherePositionZManipulationMessage { positionZ = z };
                SketchAPI.SendMessageToComponents(message, Components, b);
            };

            interactionBoxRadius = new CustomFloatField(this.inspectorUi.Q<TextField>("interactionBoxRadius"));
            interactionBoxRadius.OnValueChanged += (v, b) =>
            {
                var message = new SetInteractionSphereRadiusManipulationMessage { radius = v };
                SketchAPI.SendMessageToComponents(message, Components, b);
            };

            // Translation field
            offsetField = new CustomVector3Field("Offset", this.inspectorUi.Q<VisualElement>("offset"));
            offsetField.OnXChanged += (x, b) =>
            {
                // TODO
            };
            offsetField.OnYChanged += (y, b) =>
            {
                // TODO
            };
            offsetField.OnZChanged += (z, b) =>
            {
                // TODO
            };

            translationAxisField = new CustomVector3Field("Axis", this.inspectorUi.Q<VisualElement>("axis"));
            translationAxisField.OnXChanged += (x, b) =>
            {
                var message = new SetSwitchAxisXSliderMessage { axeX = x };
                SketchAPI.SendMessageToComponents(message, Components, b);
            };
            translationAxisField.OnYChanged += (y, b) =>
            {
                var message = new SetSwitchAxisYSliderMessage { axeY = y };
                SketchAPI.SendMessageToComponents(message, Components, b);
            };
            translationAxisField.OnZChanged += (z, b) =>
            {
                var message = new SetSwitchAxisZSliderMessage { axeZ = z };
                SketchAPI.SendMessageToComponents(message, Components, b);
            };

            distanceRangeField = new CustomVector2Field("Range", this.inspectorUi.Q<VisualElement>("rangeTranslation"), "Min", "Max", "", "m");
            distanceRangeField.SetDOF(Vector2.one);
            distanceRangeField.OnXChanged += (x, b) =>
            {
                var message = new SetSwitchDistanceRangeMinSliderMessage { min = x };
                SketchAPI.SendMessageToComponents(message, Components, b);
            };
            distanceRangeField.OnYChanged += (y, b) =>
            {
                var message = new SetSwitchDistanceRangeMaxSliderMessage { max = y };
                SketchAPI.SendMessageToComponents(message, Components, b);
            };

            // Operations and Event name
            nameOperationUpInput = new CustomTextField(this.inspectorUi.Q<TextField>("upOperation"));
            nameOperationUpInput.OnValueChanged += (value, b) =>
            {
                var message = new SetUpOperationNameMessage { upOperationName = value };
                SketchAPI.SendMessageToComponents(message, Components, b);
                operationValues[0][0].name = value;
                SendOperationData(operationValues[0][0]);
            };

            nameOperationDownInput = new CustomTextField(this.inspectorUi.Q<TextField>("downOperation"));
            nameOperationDownInput.OnValueChanged += (value, b) =>
            {
                var message = new SetDownOperationNameMessage { downOperationName = value };
                SketchAPI.SendMessageToComponents(message, Components, b);
                operationValues[0][1].name = value;
                SendOperationData(operationValues[0][1]);
            };
            nameEventUpInput = new CustomTextField(this.inspectorUi.Q<TextField>("upEvent"));
            nameEventUpInput.OnValueChanged += (value, b) =>
            {
                var message = new SetUpEventNameMessage { upEventName = value };
                SketchAPI.SendMessageToComponents(message, Components, b);
            };
            nameEventDownInput = new CustomTextField(this.inspectorUi.Q<TextField>("downEvent"));
            nameEventDownInput.OnValueChanged += (value, b) =>
            {
                var message = new SetDownEventNameMessage { downEventName = value };
                SketchAPI.SendMessageToComponents(message, Components, b);
            };

            // Activation time delay 
            delay = this.inspectorUi.Q<VisualElement>("holdDelay");
            activationDelay = new CustomFloatField(this.inspectorUi.Q<TextField>("activationDelay"));
            activationDelay.OnValueChanged += (value, b) =>
            {
                var message = new SetActivationDelayMessage { delay = value };
                SketchAPI.SendMessageToComponents(message, Components, b);
            };

            // Translation speed 
            translationSpeed = new CustomFloatField(this.inspectorUi.Q<TextField>("speed"));
            translationSpeed.OnValueChanged += (value, b) =>
            {
                var message = new SetTranslationSpeedMessage { speed = value };
                SketchAPI.SendMessageToComponents(message, Components, b);
            };

            // Dropdown input
            inputMode = new CustomDropdownMenu<SwitchButtonMode>("Activation mode", this.inspectorUi.Q<VisualElement>("dropdownMode"));
            inputMode.OnValueChanged += mode =>
            {
                var message = new SetSwitchButtonMode { mode = mode };
                SketchAPI.SendMessageToComponents(message, Components, true);
                HideOrDisplayActivationDelay();
            };

            stateInput = new CustomDropdownMenu<SwitchButtonState>("Default state", this.inspectorUi.Q<VisualElement>("dropdownSwitchState"));
            stateInput.OnValueChanged += state =>
            {
                var message = new SetSwitchButtonState { state = state };
                SketchAPI.SendMessageToComponents(message, Components, true);
            };

            // Remove
            inspectorUi.Q<Button>("remove").clickable.clicked += () =>
            {
                UIManager.Instance.OpenDeleteComponentPopUp(Components[0], label);
            };
        }
       
        public override void UpdateUI()
        {
            ClearValues();

            // Add messages values to list
            foreach (AbstractComponent component in Components)
            {
                var message = component.GetInformation() as InformationManipulationSwitchButtonMessage;
                nameValues.Add(message.name);
                interactionBoxPositions.Add(message.interactionSpherePosition);
                interactionRadius.Add(message.interactionSphereRadius);
                axisValues.Add(message.translationAxis);
                rangeValues.Add(message.distanceRange);
                worldPositionWithoutComponentValues.Add(message.worldPositionWithoutComponent);
                upOperationNameValues.Add(message.upOperationName);
                downOperationNameValues.Add(message.downOperationName);
                upEventNameValues.Add(message.upEventName);
                downEventNameValues.Add(message.downEventName);
                switchStateValues.Add(message.state);
                delayValues.Add(message.delay);
                modeInputValues.Add(message.mode);
                translationSpeedValues.Add(message.speed);
                operationValues.Add(message.operations);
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
                Vector3 center = panel.transform.position + panel.transform.TransformDirection(interactionBoxPositions[j]);
                CircleGizmo.Draw(center, interactionRadius[j], 30, panel.transform.forward, panel.transform.up, gizmoColor);
                CircleGizmo.Draw(center, interactionRadius[j], 30, panel.transform.up, panel.transform.forward, gizmoColor);
                CircleGizmo.Draw(center, interactionRadius[j], 30, panel.transform.up, panel.transform.right, gizmoColor);
                CrossGizmo.Draw3D(center, interactionRadius[j] / 8, GizmoDrawer.SecondMaterial, panel.transform.right + panel.transform.up, panel.transform.forward + panel.transform.right, gizmoColor);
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
                Vector3 direction = panel.transform.TransformDirection(axisValues[j]);
                Vector3 centerWithoutComponent = worldPositionWithoutComponentValues[j];

                Vector3 startPoint = centerWithoutComponent + direction * rangeValues[j].x;
                Vector3 endPoint = centerWithoutComponent + direction * rangeValues[j].y;

                DotLineGizmo.DisplayLine(startPoint, endPoint);
                CrossGizmo.Draw2D(startPoint, direction, rangeValues[j].magnitude / 10, GizmoDrawer.DefaultMaterial);
                CrossGizmo.Draw2D(endPoint, direction, rangeValues[j].magnitude / 10, GizmoDrawer.DefaultMaterial);
                SimpleArrowGizmo.Draw(endPoint, direction.normalized, rangeValues[j].magnitude / 10, 40, true, GizmoDrawer.DefaultMaterial);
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