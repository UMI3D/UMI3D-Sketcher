using DigitalTwinMaker.Inspector;
using DigitalTwinMaker.Scene;
using DigitalTwinMaker.UI;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace DigitalTwinMaker.ComponentInspector
{
    public class ComponentManipulationHelicalInspector : ComponentAbstractManipulationInspector
    {
        #region Fields

        private CustomVector3Field translationCenter;
        private CustomVector3Field translationAxis;
        private CustomVector2Field distanceRange;
        private InspectorFloatField translationSpeed;
        private CustomFloatField currentPosition;
        private CustomFloatField screwPitch;
        private CustomDropdownMenu<HelicalInteractionMode> interactionMode;
        private CustomDropdownMenu<string> rotationMode;

        #endregion

        #region Methods

        public ComponentManipulationHelicalInspector(string label, string type, List<AbstractComponent> components) : base(label, type, components)
        {

        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        public override void BindUI()
        {
            base.BindUI();

            //Translation center
            translationCenter = new CustomVector3Field("Center", this.inspectorUi.Q<VisualElement>("translationCenter"));
            translationCenter.SetDOF(Vector3.one);
            translationCenter.OnXChanged += (x, b) =>
            {
                var message = new SetManipulationCenterXMessage { centerX = x };
                SketchAPI.SendMessageToComponents(message, Components, b);
            };
            translationCenter.OnYChanged += (y, b) =>
            {
                var message = new SetManipulationCenterYMessage { centerY = y };
                SketchAPI.SendMessageToComponents(message, Components, b);
            };
            translationCenter.OnZChanged += (z, b) =>
            {
                var message = new SetManipulationCenterZMessage { centerZ = z };
                SketchAPI.SendMessageToComponents(message, Components, b);
            };

            //Translation axis
            translationAxis = new CustomVector3Field("Axis", this.inspectorUi.Q<VisualElement>("translationAxis"));
            translationAxis.SetDOF(Vector3.one);
            translationAxis.OnXChanged += (x, b) =>
            {
                var message = new SetManipulationTranslationAxis1XMessage { axisX = x };
                SketchAPI.SendMessageToComponents(message, Components, b);
            };
            translationAxis.OnYChanged += (y, b) =>
            {
                var message = new SetManipulationTranslationAxis1YMessage { axisY = y };
                SketchAPI.SendMessageToComponents(message, Components, b);
            };
            translationAxis.OnZChanged += (z, b) =>
            {
                var message = new SetManipulationTranslationAxis1ZMessage { axisZ = z };
                SketchAPI.SendMessageToComponents(message, Components, b);
            };

            // Translation speed
            translationSpeed = this.inspectorUi.Q<InspectorFloatField>("translationSpeed");
            translationSpeed.OnValueChanged += (x, b) =>
            {
                var message = new SetTranslationSpeedManipulationMessage { speed = x };
                SketchAPI.SendMessageToComponents(message, Components, b);
            };

            //Distance range
            distanceRange = new CustomVector2Field("Range", this.inspectorUi.Q<VisualElement>("distanceRange"), "Min", "Max", "m", "m");
            distanceRange.SetDOF(Vector2.one);
            distanceRange.OnXChanged += (x, b) =>
            {
                var message = new SetManipulationDistanceRangeAxis1MinMessage { min = x };
                SketchAPI.SendMessageToComponents(message, Components, b);
            };
            distanceRange.OnYChanged += (y, b) =>
            {
                var message = new SetManipulationDistanceRangeAxis1MaxMessage { max = y };
                SketchAPI.SendMessageToComponents(message, Components, b);
            };

            //Current position
            currentPosition = new CustomFloatField(this.inspectorUi.Q<TextField>("currentPosition"));
            currentPosition.OnValueChanged += (a, b) =>
            {
                var message = new SetManipulationInitialPositionAxis1Message { initialPosition = a };
                SketchAPI.SendMessageToComponents(message, Components, b);
            };

            //Screw Pitch
            screwPitch = new CustomFloatField(this.inspectorUi.Q<TextField>("screwPitch"));
            screwPitch.OnValueChanged += (a, b) =>
            {
                var message = new SetHelicalScrewPitchMessage { screwPitch = a / 1000 };
                SketchAPI.SendMessageToComponents(message, Components, b);
            };

            interactionMode = new CustomDropdownMenu<HelicalInteractionMode>("Move mode", this.inspectorUi.Q<VisualElement>("interactionMode"));
            interactionMode.OnValueChanged += (mode) =>
            {
                var message = new SetHelicalInteractionModeMessage { interactionMode = mode };

                SketchAPI.SendMessageToComponents(message, Components, true);
            };

            rotationMode = new CustomDropdownMenu<string>("Mode", this.inspectorUi.Q<VisualElement>("rotationMode"));
            rotationMode.AddChoices(RotationModeHandMove, RotationModeWristTwist);
            rotationMode.OnValueChanged += (m) =>
            {
                AbstractComponentMessage message = null;

                if (m == RotationModeHandMove)
                    message = new SetHelicalRotationModeMessage { rotationMode = RotationMode.WithHand };
                else if (m == RotationModeWristTwist)
                    message = new SetHelicalRotationModeMessage { rotationMode = RotationMode.WithWrist };

                if (message != null)
                    SketchAPI.SendMessageToComponents(message, Components, true);
            };
        }

        private readonly List<Vector3> worldTranslationCenterValues = new List<Vector3>();
        private readonly List<Vector3> worldTranslationAxisValues = new List<Vector3>();
        private readonly List<Vector2> distanceRangeValues = new List<Vector2>();
        private readonly List<float> initialPositionValues = new List<float>();
        private readonly List<float> screwPitchValues = new List<float>();
        private readonly List<float> translationSpeedValues = new List<float>();

        public override void UpdateUI()
        {
            base.UpdateUI();

            var translationCenterValues = new List<Vector3>();
            var translationAxisValues = new List<Vector3>();


            var interactionModeValues = new List<HelicalInteractionMode>();
            var rotationModeValues = new List<string>();

            worldTranslationCenterValues.Clear();
            worldTranslationAxisValues.Clear();
            distanceRangeValues.Clear();
            initialPositionValues.Clear();
            screwPitchValues.Clear();
            translationSpeedValues.Clear();

            foreach (AbstractComponent component in Components)
            {
                var message = component.GetInformation() as InformationManipulationHelicalMessage;
                translationCenterValues.Add(message.translationCenter);
                translationAxisValues.Add(message.translationAxis);
                distanceRangeValues.Add(message.distanceRange);
                initialPositionValues.Add(message.initialPosition);
                screwPitchValues.Add(message.screwPitch * 1000);
                interactionModeValues.Add(message.interactionMode);
                worldTranslationCenterValues.Add(message.worldTranslationCenter);
                worldTranslationAxisValues.Add(message.worldTranslationAxis);
                translationSpeedValues.Add(message.translationSpeed);

                if (message.rotationMode == RotationMode.WithHand)
                    rotationModeValues.Add(RotationModeHandMove);
                else
                    rotationModeValues.Add(RotationModeWristTwist);
            }

            // Update inputs
            translationCenter.SetValue(translationCenterValues);
            translationAxis.SetValue(translationAxisValues);
            distanceRange.SetValue(distanceRangeValues);
            currentPosition.SetValue(initialPositionValues);
            screwPitch.SetValue(screwPitchValues);
            interactionMode.SetValues(interactionModeValues);
            rotationMode.SetValues(rotationModeValues);
            translationSpeed.SetValue(translationSpeedValues);

            if (interactionMode.Value == HelicalInteractionMode.Rotation)
                this.inspectorUi.Q<VisualElement>("rotationMode").style.display = DisplayStyle.Flex;
            else
                this.inspectorUi.Q<VisualElement>("rotationMode").style.display = DisplayStyle.None;

        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        public override void AddOperation()
        {
            var message = new InformationOperationHelicalMessage();
            SketchAPI.SendMessageToComponents(message, Components, true);
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        /// <param name="operationUI"></param>
        /// <param name="message"></param>
        protected override void BindSpecificOperationUI(VisualElement operationUI, InformationManipulationOperationMessage message)
        {
            if (message is InformationOperationHelicalMessage helical)
            {
                var initialPosiitionMin = new CustomFloatField(operationUI.Q<TextField>("initialPositionMin"));
                initialPosiitionMin.SetValue(new List<float> { helical.initialPosition.X });
                initialPosiitionMin.OnValueChanged += (x, b) =>
                {
                    helical.initialPosition.X = x;
                };

                var initialPositionMax = new CustomFloatField(operationUI.Q<TextField>("initialPositionMax"));
                initialPositionMax.SetValue(new List<float> { helical.initialPosition.Y });
                initialPositionMax.OnValueChanged += (y, b) =>
                {
                    helical.initialPosition.Y = y;
                };

                var destinationPositionMin = new CustomFloatField(operationUI.Q<TextField>("destinationPositionMin"));
                destinationPositionMin.SetValue(new List<float> { helical.destinationPosition.X });
                destinationPositionMin.OnValueChanged += (x, b) =>
                {
                    helical.destinationPosition.X = x;
                };

                var destinationAngleMax = new CustomFloatField(operationUI.Q<TextField>("destinationPositionMax"));
                destinationAngleMax.SetValue(new List<float> { helical.destinationPosition.Y });
                destinationAngleMax.OnValueChanged += (y, b) =>
                {
                    helical.destinationPosition.Y = y;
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
            int j = 0;
            foreach (AssetGraphPanel panel in SketchAPI.CurrentItemsSelected)
            {
                Vector3 direction = worldTranslationAxisValues[j].normalized;
                Vector3 axeCenter = worldTranslationCenterValues[j];

                Vector3 startPoint = axeCenter + direction * (distanceRangeValues[j].x);
                Vector3 endPoint = axeCenter + direction * (distanceRangeValues[j].y);

                CrossGizmo.Draw2D(startPoint, direction, distanceRangeValues[j].magnitude / 10, GizmoDrawer.DefaultMaterial);
                CrossGizmo.Draw2D(endPoint, direction, distanceRangeValues[j].magnitude / 10, GizmoDrawer.DefaultMaterial);
                SimpleArrowGizmo.Draw(endPoint, direction.normalized, distanceRangeValues[j].magnitude / 10, 40, true, GizmoDrawer.DefaultMaterial);

                DotLineGizmo.DisplayLine(startPoint, endPoint, 0.005f, 0.005f);

                int nbOfPitch = (int)(distanceRangeValues[j].magnitude / (screwPitchValues[j] / 1000));

                Vector3 perpendicular = LineGizmo.FindPerpendicularVector(direction);

                float size = distanceRangeValues[j].magnitude / 20;
                for (int i = 0; i < nbOfPitch; i++)
                {
                    Vector3 pitchCenter = startPoint + i * screwPitchValues[j] * direction / 1000;
                    LineGizmo.Draw(pitchCenter - perpendicular * size, pitchCenter + perpendicular * size, GizmoDrawer.DefaultMaterial);
                }

                j++;
            }
        }

        #endregion
    }
}