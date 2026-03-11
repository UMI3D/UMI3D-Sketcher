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
            movementCenter = new CustomVector3Field("Center", this.inspectorUi.Q<VisualElement>("movementCenter"));
            movementCenter.SetDOF(Vector3.one);
            movementCenter.OnXChanged += (x, b) =>
            {
                var message = new SetMovementCenterXPivotSliderMessage { movementCenterX = x };
                SketchAPI.SendMessageToComponents(message, Components, b);
            };
            movementCenter.OnYChanged += (y, b) =>
            {
                var message = new SetMovementCenterYPivotSliderMessage { movementCenterY = y };
                SketchAPI.SendMessageToComponents(message, Components, b);
            };
            movementCenter.OnZChanged += (z, b) =>
            {
                var message = new SetMovementCenterZPivotSliderMessage { movementCenterZ = z };
                SketchAPI.SendMessageToComponents(message, Components, b);
            };

            //Rotation axis
            movementAxis = new CustomVector3Field("Axis", this.inspectorUi.Q<VisualElement>("movementAxis"));
            movementAxis.SetDOF(Vector3.one);
            movementAxis.OnXChanged += (x, b) =>
            {
                var message = new SetMovementAxisXPivotSliderMessage { axeX = x };
                SketchAPI.SendMessageToComponents(message, Components, b);
            };
            movementAxis.OnYChanged += (y, b) =>
            {
                var message = new SetMovementAxisYPivotSliderMessage { axeY = y };
                SketchAPI.SendMessageToComponents(message, Components, b);
            };
            movementAxis.OnZChanged += (z, b) =>
            {
                var message = new SetMovementAxisZPivotSliderMessage { axeZ = z };
                SketchAPI.SendMessageToComponents(message, Components, b);
            };

            //Angular range
            angularRange = new CustomVector2Field("Range", this.inspectorUi.Q<VisualElement>("angularRange"), "Min", "Max", "°", "°");
            angularRange.SetDOF(Vector2.one);
            angularRange.OnXChanged += (x, b) =>
            {
                var message = new SetAngularRangeMinPivotMessage { min = x };
                SketchAPI.SendMessageToComponents(message, Components, b);
            };
            angularRange.OnYChanged += (y, b) =>
            {
                var message = new SetAngularRangeMaxPivotMessage { max = y };
                SketchAPI.SendMessageToComponents(message, Components, b);
            };

            //Current angle
            currentAngle = new CustomFloatField(this.inspectorUi.Q<TextField>("currentAngle"));
            currentAngle.GetElement().RegisterCallback<FocusOutEvent>(e =>
            {
                var message = new SetInitialAngleMessage { initialAngle = currentAngle.GetValue() };
                SketchAPI.SendMessageToComponents(message, Components, true);
            });

            //RotationMode
            rotationModeInput = new CustomDropdownMenu<string>("Mode", this.inspectorUi.Q<VisualElement>("rotationMode"));
            rotationModeInput.AddChoices(RotationModeHandMove, RotationModeWristTwist);
            rotationModeInput.OnValueChanged += (m) =>
            {
                AbstractComponentMessage message = null;

                if (m == RotationModeHandMove)
                    message = new SetRotationModeMessage { rotationMode = RotationMode.WithHand };
                else if (m == RotationModeWristTwist)
                    message = new SetRotationModeMessage { rotationMode = RotationMode.WithWrist };

                if (message != null)
                    SketchAPI.SendMessageToComponents(message, Components, true);
            };

            //Distance range
            distanceRange = new CustomVector2Field("Range", this.inspectorUi.Q<VisualElement>("distanceRange"), "Min", "Max", "m", "m");
            distanceRange.SetDOF(Vector2.one);
            distanceRange.OnXChanged += (x, b) =>
            {
                var message = new SetDistanceRangeMinSliderMessage { min = x };
                SketchAPI.SendMessageToComponents(message, Components, b);
            };
            distanceRange.OnYChanged += (y, b) =>
            {
                var message = new SetDistanceRangeMaxSliderMessage { max = y };
                SketchAPI.SendMessageToComponents(message, Components, b);
            };

            // Translation speed
            translationSpeed = this.inspectorUi.Q<InspectorFloatField>("translationSpeed");
            translationSpeed.OnValueChanged += (speed, addUndo) =>
            {
                var message = new SetTranslationSpeedManipulationMessage { speed = speed };
                SketchAPI.SendMessageToComponents(message, Components, addUndo);
            };

            // Rotation speed
            rotationSpeed = this.inspectorUi.Q<InspectorFloatField>("rotationSpeed");
            rotationSpeed.OnValueChanged += (speed, addUndo) =>
            {
                var message = new SetRotationSpeedManipulationMessage { speed = speed };
                SketchAPI.SendMessageToComponents(message, Components, addUndo);
            };

            //Current position
            currentPosition = new CustomFloatField(this.inspectorUi.Q<TextField>("currentPosition"));
            currentPosition.OnValueChanged += (a, b) =>
            {
                var message = new SetInitialPositionSliderMessage { initialPosition = a };
                SketchAPI.SendMessageToComponents(message, Components, b);
            };
        }

        private readonly List<Vector3> movementAxisValues = new List<Vector3>();
        private readonly List<Vector3> movementCenterValues = new List<Vector3>();
        private readonly List<Vector2> distanceRangeValues = new List<Vector2>();
        private readonly List<float> currentPositionValues = new List<float>();
        private readonly List<Vector2> angularRangeValues = new List<Vector2>();
        private readonly List<Vector3> startRangeDirectionValues = new List<Vector3>();
        private readonly List<float> translationSpeedValues = new List<float>();
        private readonly List<float> rotationSpeedValues = new List<float>();

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        public override void UpdateUI()
        {
            base.UpdateUI();

            movementAxisValues.Clear();
            movementCenterValues.Clear();
            distanceRangeValues.Clear();
            currentPositionValues.Clear();
            angularRangeValues.Clear();
            startRangeDirectionValues.Clear();
            translationSpeedValues.Clear();
            rotationSpeedValues.Clear();

            var currentAngleValues = new List<float>();
            var rotationModeValues = new List<string>();

            foreach (AbstractComponent component in Components)
            {
                var message = component.GetInformation() as InformationManipulationPivotSliderMessage;
                movementCenterValues.Add(message.movementCenter);
                movementAxisValues.Add(message.movementAxis);
                distanceRangeValues.Add(message.distanceRange);
                currentPositionValues.Add(message.initialPosition);
                angularRangeValues.Add(message.angularRange);
                currentAngleValues.Add(message.currentAngle);
                startRangeDirectionValues.Add(message.startRangeDirection);
                translationSpeedValues.Add(message.translationSpeed);
                rotationSpeedValues.Add(message.rotationSpeed);
                if (message.rotationMode == RotationMode.WithHand)
                    rotationModeValues.Add(RotationModeHandMove);
                else
                    rotationModeValues.Add(RotationModeWristTwist);
            }

            // Update inputs
            movementCenter.SetValue(movementCenterValues);
            movementAxis.SetValue(movementAxisValues);
            distanceRange.SetValue(distanceRangeValues);
            currentPosition.SetValue(currentPositionValues);
            angularRange.SetValue(angularRangeValues);
            currentAngle.SetValue(currentAngleValues);
            rotationModeInput.SetValues(rotationModeValues);
            rotationSpeed.SetValue(rotationSpeedValues);
            translationSpeed.SetValue(translationSpeedValues);
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        public override void AddOperation()
        {
            var message = new InformationOperationPivotSliderMessage();
            SketchAPI.SendMessageToComponents(message, Components, true);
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
                Vector3 direction = panel.transform.TransformDirection(movementAxisValues[j]).normalized;
                Vector3 axeCenter = panel.transform.position + panel.transform.TransformDirection(movementCenterValues[j]);

                Vector3 startPoint = axeCenter + direction * (distanceRangeValues[j].x - currentPositionValues[j]);
                Vector3 endPoint = axeCenter + direction * (distanceRangeValues[j].y - currentPositionValues[j]);

                DotLineGizmo.DisplayLine(startPoint, endPoint);

                CrossGizmo.Draw2D(startPoint, direction, distanceRangeValues[j].magnitude / 10, GizmoDrawer.DefaultMaterial);
                CrossGizmo.Draw2D(endPoint, direction, distanceRangeValues[j].magnitude / 10, GizmoDrawer.DefaultMaterial);

                SimpleArrowGizmo.Draw(endPoint, direction.normalized, distanceRangeValues[j].magnitude / 10, 40, true, GizmoDrawer.DefaultMaterial);

                //Draw angular range
                float range = Mathf.Abs(angularRangeValues[j].y - angularRangeValues[j].x);

                CircleGizmo.Draw(axeCenter, .2f, (int)(30 * angularRangeValues[j].magnitude / 360), startRangeDirectionValues[j], direction, GizmoDrawer.DefaultMaterial, range, true, 1);
                j++;
            }

            GL.End();
        }

        #endregion
    }
}