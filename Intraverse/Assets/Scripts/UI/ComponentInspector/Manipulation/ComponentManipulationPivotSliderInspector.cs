using DigitalTwinMaker.Inspector;
using DigitalTwinMaker.Scene;
using DigitalTwinMaker.UI;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace DigitalTwinMaker.ComponentInspector
{
    public class ComponentManipulationPivotSliderInspector : ComponentAbstractManipulationInspector
    {
        #region Fields

        private CustomVector3Field movementCenter;
        private CustomVector3Field movementAxis;
        private CustomVector2Field angularRange;
        private CustomFloatField currentAngle;
        private CustomDropdownMenu<string> rotationModeInput;
        private CustomVector2Field distanceRange;
        private CustomFloatField currentPosition;
        private InspectorFloatField translationSpeed;
        private InspectorFloatField rotationSpeed;

        #endregion

        #region Methods

        public ComponentManipulationPivotSliderInspector(string label, string type, List<AbstractComponent> components) : base(label, type, components)
        {

        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        public override void BindUI()
        {
            base.BindUI();

            //Rotation center
            this.movementCenter = new CustomVector3Field("Center", this.inspectorUi.Q<VisualElement>("movementCenter"));
            this.movementCenter.SetDOF(Vector3.one);
            this.movementCenter.OnXChanged += (x, b) =>
            {
                var message = new SetMovementCenterXPivotSliderMessage { movementCenterX = x };
                SketchAPI.SendMessageToComponents(message, this.Components, b);
            };
            this.movementCenter.OnYChanged += (y, b) =>
            {
                var message = new SetMovementCenterYPivotSliderMessage { movementCenterY = y };
                SketchAPI.SendMessageToComponents(message, this.Components, b);
            };
            this.movementCenter.OnZChanged += (z, b) =>
            {
                var message = new SetMovementCenterZPivotSliderMessage { movementCenterZ = z };
                SketchAPI.SendMessageToComponents(message, this.Components, b);
            };

            //Rotation axis
            this.movementAxis = new CustomVector3Field("Axis", this.inspectorUi.Q<VisualElement>("movementAxis"));
            this.movementAxis.SetDOF(Vector3.one);
            this.movementAxis.OnXChanged += (x, b) =>
            {
                var message = new SetMovementAxisXPivotSliderMessage { axeX = x };
                SketchAPI.SendMessageToComponents(message, this.Components, b);
            };
            this.movementAxis.OnYChanged += (y, b) =>
            {
                var message = new SetMovementAxisYPivotSliderMessage { axeY = y };
                SketchAPI.SendMessageToComponents(message, this.Components, b);
            };
            this.movementAxis.OnZChanged += (z, b) =>
            {
                var message = new SetMovementAxisZPivotSliderMessage { axeZ = z };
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

            //Distance range
            this.distanceRange = new CustomVector2Field("Range", this.inspectorUi.Q<VisualElement>("distanceRange"), "Min", "Max", "m", "m");
            this.distanceRange.SetDOF(Vector2.one);
            this.distanceRange.OnXChanged += (x, b) =>
            {
                var message = new SetDistanceRangeMinSliderMessage { min = x };
                SketchAPI.SendMessageToComponents(message, this.Components, b);
            };
            this.distanceRange.OnYChanged += (y, b) =>
            {
                var message = new SetDistanceRangeMaxSliderMessage { max = y };
                SketchAPI.SendMessageToComponents(message, this.Components, b);
            };

            // Translation speed
            this.translationSpeed = this.inspectorUi.Q<InspectorFloatField>("translationSpeed");
            this.translationSpeed.OnValueChanged += (speed, addUndo) =>
            {
                var message = new SetTranslationSpeedManipulationMessage { speed = speed };
                SketchAPI.SendMessageToComponents(message, this.Components, addUndo);
            };

            // Rotation speed
            this.rotationSpeed = this.inspectorUi.Q<InspectorFloatField>("rotationSpeed");
            this.rotationSpeed.OnValueChanged += (speed, addUndo) =>
            {
                var message = new SetRotationSpeedManipulationMessage { speed = speed };
                SketchAPI.SendMessageToComponents(message, this.Components, addUndo);
            };

            //Current position
            this.currentPosition = new CustomFloatField(this.inspectorUi.Q<TextField>("currentPosition"));
            this.currentPosition.OnValueChanged += (a, b) =>
            {
                var message = new SetInitialPositionSliderMessage { initialPosition = a };
                SketchAPI.SendMessageToComponents(message, this.Components, b);
            };
        }

        private readonly List<Vector3> movementAxisValues = new();
        private readonly List<Vector3> movementCenterValues = new();
        private readonly List<Vector2> distanceRangeValues = new();
        private readonly List<float> currentPositionValues = new();
        private readonly List<Vector2> angularRangeValues = new();
        private readonly List<Vector3> startRangeDirectionValues = new();
        private readonly List<float> translationSpeedValues = new();
        private readonly List<float> rotationSpeedValues = new();

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        public override void UpdateUI()
        {
            base.UpdateUI();

            this.movementAxisValues.Clear();
            this.movementCenterValues.Clear();
            this.distanceRangeValues.Clear();
            this.currentPositionValues.Clear();
            this.angularRangeValues.Clear();
            this.startRangeDirectionValues.Clear();
            this.translationSpeedValues.Clear();
            this.rotationSpeedValues.Clear();

            var currentAngleValues = new List<float>();
            var rotationModeValues = new List<string>();

            foreach (AbstractComponent component in this.Components)
            {
                var message = component.GetInformation() as InformationManipulationPivotSliderMessage;
                this.movementCenterValues.Add(message.movementCenter);
                this.movementAxisValues.Add(message.movementAxis);
                this.distanceRangeValues.Add(message.distanceRange);
                this.currentPositionValues.Add(message.initialPosition);
                this.angularRangeValues.Add(message.angularRange);
                currentAngleValues.Add(message.currentAngle);
                this.startRangeDirectionValues.Add(message.startRangeDirection);
                this.translationSpeedValues.Add(message.translationSpeed);
                this.rotationSpeedValues.Add(message.rotationSpeed);
                if (message.rotationMode == RotationMode.WithHand)
                    rotationModeValues.Add(RotationModeHandMove);
                else
                    rotationModeValues.Add(RotationModeWristTwist);
            }

            // Update inputs
            this.movementCenter.SetValue(this.movementCenterValues);
            this.movementAxis.SetValue(this.movementAxisValues);
            this.distanceRange.SetValue(this.distanceRangeValues);
            this.currentPosition.SetValue(this.currentPositionValues);
            this.angularRange.SetValue(this.angularRangeValues);
            this.currentAngle.SetValue(currentAngleValues);
            this.rotationModeInput.SetValues(rotationModeValues);
            this.rotationSpeed.SetValue(this.rotationSpeedValues);
            this.translationSpeed.SetValue(this.translationSpeedValues);
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        public override void AddOperation()
        {
            var message = new InformationOperationPivotSliderMessage();
            SketchAPI.SendMessageToComponents(message, this.Components, true);
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        /// <param name="operationUI"></param>
        /// <param name="message"></param>
        protected override void BindSpecificOperationUI(VisualElement operationUI, InformationManipulationOperationMessage message)
        {
            if (message is InformationOperationPivotSliderMessage pivotSlider)
            {
                var initialPositionMin = new CustomFloatField(operationUI.Q<TextField>("initialPositionMin"));
                initialPositionMin.SetValue(new List<float> { pivotSlider.initialPosition.X });
                initialPositionMin.OnValueChanged += (x, b) =>
                {
                    pivotSlider.initialPosition.X = x;
                };

                var initialPositionMax = new CustomFloatField(operationUI.Q<TextField>("initialPositionMax"));
                initialPositionMax.SetValue(new List<float> { pivotSlider.initialPosition.Y });
                initialPositionMax.OnValueChanged += (y, b) =>
                {
                    pivotSlider.initialPosition.Y = y;
                };

                var destinationPositionMin = new CustomFloatField(operationUI.Q<TextField>("destinationPositionMin"));
                destinationPositionMin.SetValue(new List<float> { pivotSlider.destinationPosition.X });
                destinationPositionMin.OnValueChanged += (x, b) =>
                {
                    pivotSlider.destinationPosition.X = x;
                };

                var destinationPositionMax = new CustomFloatField(operationUI.Q<TextField>("destinationPositionMax"));
                destinationPositionMax.SetValue(new List<float> { pivotSlider.destinationPosition.Y });
                destinationPositionMax.OnValueChanged += (y, b) =>
                {
                    pivotSlider.destinationPosition.Y = y;
                };

                var initialAngleMin = new CustomFloatField(operationUI.Q<TextField>("initialAngleMin"));
                initialAngleMin.SetValue(new List<float> { pivotSlider.initialAngle.X });
                initialAngleMin.OnValueChanged += (x, b) =>
                {
                    pivotSlider.initialAngle.X = x;
                };

                var initialAngleMax = new CustomFloatField(operationUI.Q<TextField>("initialAngleMax"));
                initialAngleMax.SetValue(new List<float> { pivotSlider.initialAngle.Y });
                initialAngleMax.OnValueChanged += (y, b) =>
                {
                    pivotSlider.initialAngle.Y = y;
                };

                var destinationAngleMin = new CustomFloatField(operationUI.Q<TextField>("destinationAngleMin"));
                destinationAngleMin.SetValue(new List<float> { pivotSlider.destinationAngle.X });
                destinationAngleMin.OnValueChanged += (x, b) =>
                {
                    pivotSlider.destinationAngle.X = x;
                };

                var destinationAngleMax = new CustomFloatField(operationUI.Q<TextField>("destinationAngleMax"));
                destinationAngleMax.SetValue(new List<float> { pivotSlider.destinationAngle.Y });
                destinationAngleMax.OnValueChanged += (y, b) =>
                {
                    pivotSlider.destinationAngle.Y = y;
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
                Vector3 direction = panel.transform.TransformDirection(this.movementAxisValues[j]).normalized;
                Vector3 axeCenter = panel.transform.position + panel.transform.TransformDirection(this.movementCenterValues[j]);

                Vector3 startPoint = axeCenter + direction * (this.distanceRangeValues[j].x - this.currentPositionValues[j]);
                Vector3 endPoint = axeCenter + direction * (this.distanceRangeValues[j].y - this.currentPositionValues[j]);

                DotLineGizmo.DisplayLine(startPoint, endPoint);

                CrossGizmo.Draw2D(startPoint, direction, this.distanceRangeValues[j].magnitude / 10, GizmoDrawer.DefaultMaterial);
                CrossGizmo.Draw2D(endPoint, direction, this.distanceRangeValues[j].magnitude / 10, GizmoDrawer.DefaultMaterial);

                SimpleArrowGizmo.Draw(endPoint, direction.normalized, this.distanceRangeValues[j].magnitude / 10, 40, true, GizmoDrawer.DefaultMaterial);

                //Draw angular range
                float range = Mathf.Abs(this.angularRangeValues[j].y - this.angularRangeValues[j].x);

                CircleGizmo.Draw(axeCenter, .2f, (int)(30 * this.angularRangeValues[j].magnitude / 360), this.startRangeDirectionValues[j], direction, GizmoDrawer.DefaultMaterial, range, true, 1);
                j++;
            }

            GL.End();
        }

        #endregion
    }
}