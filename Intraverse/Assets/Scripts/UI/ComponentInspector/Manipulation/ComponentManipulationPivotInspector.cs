using DigitalTwinMaker.Inspector;
using DigitalTwinMaker.Scene;
using DigitalTwinMaker.UI;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace DigitalTwinMaker.ComponentInspector
{
    public class ComponentManipulationPivotInspector : ComponentAbstractManipulationInspector
    {
        #region Fields

        private CustomVector3Field rotationCenter;
        private CustomVector3Field rotationAxis;
        private InspectorFloatField rotationSpeed;
        private CustomVector2Field angularRange;
        private CustomFloatField currentAngle;
        private CustomDropdownMenu<string> rotationModeInput;

        #endregion

        #region Methods

        public ComponentManipulationPivotInspector(string label, string type, List<AbstractComponent> components) : base(label, type, components)
        {

        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        public override void BindUI()
        {
            base.BindUI();

            //Rotation center
            this.rotationCenter = new CustomVector3Field("Center", this.inspectorUi.Q<VisualElement>("rotationCenter"));
            this.rotationCenter.SetDOF(Vector3.one);
            this.rotationCenter.OnXChanged += (x, b) =>
            {
                var message = new SetRotationCenterXPivotMessage { rotationCenterX = x };
                SketchAPI.SendMessageToComponents(message, this.Components, b);
            };
            this.rotationCenter.OnYChanged += (y, b) =>
            {
                var message = new SetRotationCenterYPivotMessage { rotationCenterY = y };
                SketchAPI.SendMessageToComponents(message, this.Components, b);
            };
            this.rotationCenter.OnZChanged += (z, b) =>
            {
                var message = new SetRotationCenterZPivotMessage { rotationCenterZ = z };
                SketchAPI.SendMessageToComponents(message, this.Components, b);
            };

            //Rotation axis
            this.rotationAxis = new CustomVector3Field("Axis", this.inspectorUi.Q<VisualElement>("rotationAxis"));
            this.rotationAxis.SetDOF(Vector3.one);
            this.rotationAxis.OnXChanged += (x, b) =>
            {
                var message = new SetAxisXPivotMessage { axeX = x };
                SketchAPI.SendMessageToComponents(message, this.Components, b);
            };
            this.rotationAxis.OnYChanged += (y, b) =>
            {
                var message = new SetAxisYPivotMessage { axeY = y };
                SketchAPI.SendMessageToComponents(message, this.Components, b);
            };
            this.rotationAxis.OnZChanged += (z, b) =>
            {
                var message = new SetAxisZPivotMessage { axeZ = z };
                SketchAPI.SendMessageToComponents(message, this.Components, b);
            };

            //Rotation speed
            this.rotationSpeed = this.inspectorUi.Q<InspectorFloatField>("rotationSpeed");
            this.rotationSpeed.OnValueChanged += (x, b) =>
            {
                var message = new SetRotationSpeedManipulationMessage { speed = x };
                SketchAPI.SendMessageToComponents(message, this.Components, b);
            };

            //Angular range
            this.angularRange = new CustomVector2Field("Range", this.inspectorUi.Q<VisualElement>("angularRange"), "Min", "Max", "°", "°");
            this.angularRange.SetDOF(Vector2.one);
            this.angularRange.OnXChanged += (x, b) =>
            {
                var message = new SetAngularRangeMinPivotMessage { min = x };
                SketchAPI.SendMessageToComponents(message, this.Components, b);
            };
            this.angularRange.OnYChanged += (y, b) =>
            {
                var message = new SetAngularRangeMaxPivotMessage { max = y };
                SketchAPI.SendMessageToComponents(message, this.Components, b);
            };

            //Current angle
            this.currentAngle = new CustomFloatField(this.inspectorUi.Q<TextField>("currentAngle"));
            this.currentAngle.GetElement().RegisterCallback<FocusOutEvent>(e =>
            {
                var message = new SetInitialAngleMessage { initialAngle = this.currentAngle.GetValue() };
                SketchAPI.SendMessageToComponents(message, this.Components, true);
            });

            //RotationMode
            this.rotationModeInput = new CustomDropdownMenu<string>("Mode", this.inspectorUi.Q<VisualElement>("rotationMode"));
            this.rotationModeInput.AddChoices(RotationModeHandMove, RotationModeWristTwist);
            this.rotationModeInput.OnValueChanged += (m) =>
            {
                AbstractComponentMessage message = null;

                if (m == RotationModeHandMove)
                    message = new SetRotationModeMessage { rotationMode = RotationMode.WithHand };
                else if (m == RotationModeWristTwist)
                    message = new SetRotationModeMessage { rotationMode = RotationMode.WithWrist };

                if (message != null)
                    SketchAPI.SendMessageToComponents(message, this.Components, true);
            };
        }

        private readonly List<Vector3> rotationAxisValues = new();
        private readonly List<Vector3> axeWorldPositionValues = new();
        private readonly List<Vector3> startRangeDirectionValues = new();
        private readonly List<Vector2> angularRangeValues = new();
        private readonly List<float> rotationSpeedValues = new();

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        public override void UpdateUI()
        {
            base.UpdateUI();

            var rotationCenterValues = new List<Vector3>();
            this.rotationAxisValues.Clear();
            this.angularRangeValues.Clear();
            var currentAngleValues = new List<float>();
            this.axeWorldPositionValues.Clear();
            var rotationModeValues = new List<string>();
            this.startRangeDirectionValues.Clear();
            this.rotationSpeedValues.Clear();

            foreach (AbstractComponent component in this.Components)
            {
                var message = component.GetInformation() as InformationManipulationPivotMessage;
                rotationCenterValues.Add(message.rotationCenter);
                this.rotationAxisValues.Add(message.rotationAxis);
                this.angularRangeValues.Add(message.angularRange);
                currentAngleValues.Add(message.currentAngle);
                this.axeWorldPositionValues.Add(message.axeWorldPosition);
                this.rotationSpeedValues.Add(message.rotationSpeed);
                if (message.rotationMode == RotationMode.WithHand)
                    rotationModeValues.Add(RotationModeHandMove);
                else
                    rotationModeValues.Add(RotationModeWristTwist);

                this.startRangeDirectionValues.Add(message.startRangeDirection);
            }

            // Update inputs
            this.rotationCenter.SetValue(rotationCenterValues);
            this.rotationAxis.SetValue(this.rotationAxisValues);
            this.angularRange.SetValue(this.angularRangeValues);
            this.currentAngle.SetValue(currentAngleValues);
            this.rotationModeInput.SetValues(rotationModeValues);
            this.rotationSpeed.SetValue(this.rotationSpeedValues);
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        public override void AddOperation()
        {
            var message = new InformationOperationPivotMessage();
            SketchAPI.SendMessageToComponents(message, this.Components, true);
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        /// <param name="operationUI"></param>
        /// <param name="message"></param>
        protected override void BindSpecificOperationUI(VisualElement operationUI, InformationManipulationOperationMessage message)
        {
            if (message is InformationOperationPivotMessage pivot)
            {
                var initialAngleMin = new CustomFloatField(operationUI.Q<TextField>("initialAngleMin"));
                initialAngleMin.SetValue(new List<float> { pivot.initialAngle.X });
                initialAngleMin.OnValueChanged += (x, b) =>
                {
                    pivot.initialAngle.X = x;
                };

                var initialAngleMax = new CustomFloatField(operationUI.Q<TextField>("initialAngleMax"));
                initialAngleMax.SetValue(new List<float> { pivot.initialAngle.Y });
                initialAngleMax.OnValueChanged += (y, b) =>
                {
                    pivot.initialAngle.Y = y;
                };

                var destinationAngleMin = new CustomFloatField(operationUI.Q<TextField>("destinationAngleMin"));
                destinationAngleMin.SetValue(new List<float> { pivot.destinationAngle.X });
                destinationAngleMin.OnValueChanged += (x, b) =>
                {
                    pivot.destinationAngle.X = x;
                };

                var destinationAngleMax = new CustomFloatField(operationUI.Q<TextField>("destinationAngleMax"));
                destinationAngleMax.SetValue(new List<float> { pivot.destinationAngle.Y });
                destinationAngleMax.OnValueChanged += (y, b) =>
                {
                    pivot.destinationAngle.Y = y;
                };
            }
        }

        public override void Display(VisualElement parent)
        {
            base.Display(parent);
            GizmoDrawer.AddGizmoToDraw(DisplayGizmoHelper);
        }

        public override void Hide()
        {
            base.Hide();
            GizmoDrawer.RemoveGizmoToDraw(DisplayGizmoHelper);
        }

        private void DisplayGizmoHelper()
        {
            GizmoDrawer.DefaultMaterial.SetPass(0);
            GL.Begin(GL.LINES);
            GL.Color(Color.red);

            int j = 0;
            foreach (AssetGraphPanel panel in SketchAPI.CurrentItemsSelected)
            {
                Vector3 direction = (panel.transform.right * this.rotationAxisValues[j].x + panel.transform.up * this.rotationAxisValues[j].y + panel.transform.forward * this.rotationAxisValues[j].z).normalized;
                Vector3 axePosition = this.axeWorldPositionValues[j];

                Vector3 startPoint = axePosition - direction * .5f;
                Vector3 endPoint = axePosition + direction * .5f;

                DotLineGizmo.DisplayLine(startPoint, endPoint);
                float range = Mathf.Abs(this.angularRangeValues[j].y - this.angularRangeValues[j].x);
                CircleGizmo.Draw(axePosition, .2f, (int)(30 * this.angularRangeValues[j].magnitude / 360), this.startRangeDirectionValues[j], direction, GizmoDrawer.DefaultMaterial, range, true, 1);
                j++;
            }

            GL.End();
        }

        #endregion
    }
}