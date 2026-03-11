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
            this.translationCenter = new CustomVector3Field("Center", this.inspectorUi.Q<VisualElement>("translationCenter"));
            this.translationCenter.SetDOF(Vector3.one);
            this.translationCenter.OnXChanged += (x, b) =>
            {
                var message = new SetManipulationCenterXMessage { centerX = x };
                SketchAPI.SendMessageToComponents(message, this.Components, b);
            };
            this.translationCenter.OnYChanged += (y, b) =>
            {
                var message = new SetManipulationCenterYMessage { centerY = y };
                SketchAPI.SendMessageToComponents(message, this.Components, b);
            };
            this.translationCenter.OnZChanged += (z, b) =>
            {
                var message = new SetManipulationCenterZMessage { centerZ = z };
                SketchAPI.SendMessageToComponents(message, this.Components, b);
            };

            //Translation axis
            this.translationAxis = new CustomVector3Field("Axis", this.inspectorUi.Q<VisualElement>("translationAxis"));
            this.translationAxis.SetDOF(Vector3.one);
            this.translationAxis.OnXChanged += (x, b) =>
            {
                var message = new SetManipulationTranslationAxis1XMessage { axisX = x };
                SketchAPI.SendMessageToComponents(message, this.Components, b);
            };
            this.translationAxis.OnYChanged += (y, b) =>
            {
                var message = new SetManipulationTranslationAxis1YMessage { axisY = y };
                SketchAPI.SendMessageToComponents(message, this.Components, b);
            };
            this.translationAxis.OnZChanged += (z, b) =>
            {
                var message = new SetManipulationTranslationAxis1ZMessage { axisZ = z };
                SketchAPI.SendMessageToComponents(message, this.Components, b);
            };

            // Translation speed
            this.translationSpeed = this.inspectorUi.Q<InspectorFloatField>("translationSpeed");
            this.translationSpeed.OnValueChanged += (x, b) =>
            {
                var message = new SetTranslationSpeedManipulationMessage { speed = x };
                SketchAPI.SendMessageToComponents(message, this.Components, b);
            };

            //Distance range
            this.distanceRange = new CustomVector2Field("Range", this.inspectorUi.Q<VisualElement>("distanceRange"), "Min", "Max", "m", "m");
            this.distanceRange.SetDOF(Vector2.one);
            this.distanceRange.OnXChanged += (x, b) =>
            {
                var message = new SetManipulationDistanceRangeAxis1MinMessage { min = x };
                SketchAPI.SendMessageToComponents(message, this.Components, b);
            };
            this.distanceRange.OnYChanged += (y, b) =>
            {
                var message = new SetManipulationDistanceRangeAxis1MaxMessage { max = y };
                SketchAPI.SendMessageToComponents(message, this.Components, b);
            };

            //Current position
            this.currentPosition = new CustomFloatField(this.inspectorUi.Q<TextField>("currentPosition"));
            this.currentPosition.OnValueChanged += (a, b) =>
            {
                var message = new SetManipulationInitialPositionAxis1Message { initialPosition = a };
                SketchAPI.SendMessageToComponents(message, this.Components, b);
            };

            //Screw Pitch
            this.screwPitch = new CustomFloatField(this.inspectorUi.Q<TextField>("screwPitch"));
            this.screwPitch.OnValueChanged += (a, b) =>
            {
                var message = new SetHelicalScrewPitchMessage { screwPitch = a / 1000 };
                SketchAPI.SendMessageToComponents(message, this.Components, b);
            };

            this.interactionMode = new CustomDropdownMenu<HelicalInteractionMode>("Move mode", this.inspectorUi.Q<VisualElement>("interactionMode"));
            this.interactionMode.OnValueChanged += (mode) =>
            {
                var message = new SetHelicalInteractionModeMessage { interactionMode = mode };

                SketchAPI.SendMessageToComponents(message, this.Components, true);
            };

            this.rotationMode = new CustomDropdownMenu<string>("Mode", this.inspectorUi.Q<VisualElement>("rotationMode"));
            this.rotationMode.AddChoices(RotationModeHandMove, RotationModeWristTwist);
            this.rotationMode.OnValueChanged += (m) =>
            {
                AbstractComponentMessage message = null;

                if (m == RotationModeHandMove)
                    message = new SetHelicalRotationModeMessage { rotationMode = RotationMode.WithHand };
                else if (m == RotationModeWristTwist)
                    message = new SetHelicalRotationModeMessage { rotationMode = RotationMode.WithWrist };

                if (message != null)
                    SketchAPI.SendMessageToComponents(message, this.Components, true);
            };
        }

        private readonly List<Vector3> worldTranslationCenterValues = new();
        private readonly List<Vector3> worldTranslationAxisValues = new();
        private readonly List<Vector2> distanceRangeValues = new();
        private readonly List<float> initialPositionValues = new();
        private readonly List<float> screwPitchValues = new();
        private readonly List<float> translationSpeedValues = new();

        public override void UpdateUI()
        {
            base.UpdateUI();

            var translationCenterValues = new List<Vector3>();
            var translationAxisValues = new List<Vector3>();

            var interactionModeValues = new List<HelicalInteractionMode>();
            var rotationModeValues = new List<string>();

            this.worldTranslationCenterValues.Clear();
            this.worldTranslationAxisValues.Clear();
            this.distanceRangeValues.Clear();
            this.initialPositionValues.Clear();
            this.screwPitchValues.Clear();
            this.translationSpeedValues.Clear();

            foreach (AbstractComponent component in this.Components)
            {
                var message = component.GetInformation() as InformationManipulationHelicalMessage;
                translationCenterValues.Add(message.translationCenter);
                translationAxisValues.Add(message.translationAxis);
                this.distanceRangeValues.Add(message.distanceRange);
                this.initialPositionValues.Add(message.initialPosition);
                this.screwPitchValues.Add(message.screwPitch * 1000);
                interactionModeValues.Add(message.interactionMode);
                this.worldTranslationCenterValues.Add(message.worldTranslationCenter);
                this.worldTranslationAxisValues.Add(message.worldTranslationAxis);
                this.translationSpeedValues.Add(message.translationSpeed);

                if (message.rotationMode == RotationMode.WithHand)
                    rotationModeValues.Add(RotationModeHandMove);
                else
                    rotationModeValues.Add(RotationModeWristTwist);
            }

            // Update inputs
            this.translationCenter.SetValue(translationCenterValues);
            this.translationAxis.SetValue(translationAxisValues);
            this.distanceRange.SetValue(this.distanceRangeValues);
            this.currentPosition.SetValue(this.initialPositionValues);
            this.screwPitch.SetValue(this.screwPitchValues);
            this.interactionMode.SetValues(interactionModeValues);
            this.rotationMode.SetValues(rotationModeValues);
            this.translationSpeed.SetValue(this.translationSpeedValues);

            if (this.interactionMode.Value == HelicalInteractionMode.Rotation)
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
            SketchAPI.SendMessageToComponents(message, this.Components, true);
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
                Vector3 direction = this.worldTranslationAxisValues[j].normalized;
                Vector3 axeCenter = this.worldTranslationCenterValues[j];

                Vector3 startPoint = axeCenter + direction * (this.distanceRangeValues[j].x);
                Vector3 endPoint = axeCenter + direction * (this.distanceRangeValues[j].y);

                CrossGizmo.Draw2D(startPoint, direction, this.distanceRangeValues[j].magnitude / 10, GizmoDrawer.DefaultMaterial);
                CrossGizmo.Draw2D(endPoint, direction, this.distanceRangeValues[j].magnitude / 10, GizmoDrawer.DefaultMaterial);
                SimpleArrowGizmo.Draw(endPoint, direction.normalized, this.distanceRangeValues[j].magnitude / 10, 40, true, GizmoDrawer.DefaultMaterial);

                DotLineGizmo.DisplayLine(startPoint, endPoint, 0.005f, 0.005f);

                int nbOfPitch = (int)(this.distanceRangeValues[j].magnitude / (this.screwPitchValues[j] / 1000));

                Vector3 perpendicular = LineGizmo.FindPerpendicularVector(direction);

                float size = this.distanceRangeValues[j].magnitude / 20;
                for (int i = 0; i < nbOfPitch; i++)
                {
                    Vector3 pitchCenter = startPoint + i * this.screwPitchValues[j] * direction / 1000;
                    LineGizmo.Draw(pitchCenter - perpendicular * size, pitchCenter + perpendicular * size, GizmoDrawer.DefaultMaterial);
                }

                j++;
            }
        }

        #endregion
    }
}