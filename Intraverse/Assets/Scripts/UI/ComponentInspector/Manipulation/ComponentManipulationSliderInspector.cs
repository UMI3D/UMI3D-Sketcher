using DigitalTwinMaker.Inspector;
using DigitalTwinMaker.Scene;
using DigitalTwinMaker.UI;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace DigitalTwinMaker.ComponentInspector
{
    public class ComponentManipulationSliderInspector : ComponentAbstractManipulationInspector
    {
        #region Fields

        private CustomVector3Field translationAxis;
        private CustomVector2Field distanceRange;
        private CustomFloatField currentPosition;
        private InspectorFloatField translationSpeed;

        #endregion

        #region Methods

        public ComponentManipulationSliderInspector(string label, string type, List<AbstractComponent> components) : base(label, type, components)
        {

        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        public override void BindUI()
        {
            base.BindUI();

            //Transaltion axis
            this.translationAxis = new CustomVector3Field("Axis", this.inspectorUi.Q<VisualElement>("translationAxis"));
            this.translationAxis.SetDOF(Vector3.one);
            this.translationAxis.OnXChanged += (x, b) =>
            {
                var message = new SetAxisXSliderMessage { axeX = x };
                SketchAPI.SendMessageToComponents(message, this.Components, b);
            };
            this.translationAxis.OnYChanged += (y, b) =>
            {
                var message = new SetAxisYSliderMessage { axeY = y };
                SketchAPI.SendMessageToComponents(message, this.Components, b);
            };
            this.translationAxis.OnZChanged += (z, b) =>
            {
                var message = new SetAxisZSliderMessage { axeZ = z };
                SketchAPI.SendMessageToComponents(message, this.Components, b);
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

            //Current position
            this.currentPosition = new CustomFloatField(this.inspectorUi.Q<TextField>("currentPosition"));
            this.currentPosition.OnValueChanged += (a, b) =>
            {
                var message = new SetInitialPositionSliderMessage { initialPosition = a };
                SketchAPI.SendMessageToComponents(message, this.Components, b);
            };

            // Translation speed
            this.translationSpeed = this.inspectorUi.Q<InspectorFloatField>("translationSpeed");
            this.translationSpeed.OnValueChanged += (speed, addUndo) =>
            {
                var message = new SetTranslationSpeedManipulationMessage { speed = speed };
                SketchAPI.SendMessageToComponents(message, this.Components, addUndo);
            };
        }

        private readonly List<Vector3> translationAxisValues = new();
        private readonly List<Vector2> distanceRangeValues = new();
        private readonly List<Vector3> worldPositionWithoutComponentValues = new();
        private readonly List<float> translationSpeedValues = new();

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        public override void UpdateUI()
        {
            base.UpdateUI();

            this.worldPositionWithoutComponentValues.Clear();
            this.translationAxisValues.Clear();
            this.distanceRangeValues.Clear();
            this.translationSpeedValues.Clear();
            var initialPositionValues = new List<float>();

            foreach (AbstractComponent component in this.Components)
            {
                var message = component.GetInformation() as InformationManipulationSliderMessage;
                this.translationAxisValues.Add(message.translationAxis);
                this.distanceRangeValues.Add(message.distanceRange);
                this.worldPositionWithoutComponentValues.Add(message.worldPositionWithoutComponent);
                initialPositionValues.Add(message.initialPosition);
                this.translationSpeedValues.Add(message.translationSpeed);
            }

            // Update inputs
            this.translationAxis.SetValue(this.translationAxisValues);
            this.distanceRange.SetValue(this.distanceRangeValues);
            this.currentPosition.SetValue(initialPositionValues);
            this.translationSpeed.SetValue(this.translationSpeedValues);
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        public override void AddOperation()
        {
            var message = new InformationOperationSliderMessage();
            SketchAPI.SendMessageToComponents(message, this.Components, true);
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        /// <param name="operationUI"></param>
        /// <param name="message"></param>
        protected override void BindSpecificOperationUI(VisualElement operationUI, InformationManipulationOperationMessage message)
        {
            if (message is InformationOperationSliderMessage slider)
            {
                var initialPosiitionMin = new CustomFloatField(operationUI.Q<TextField>("initialPositionMin"));
                initialPosiitionMin.SetValue(new List<float> { slider.initialPosition.X });
                initialPosiitionMin.OnValueChanged += (x, b) =>
                {
                    slider.initialPosition.X = x;
                };

                var initialPositionMax = new CustomFloatField(operationUI.Q<TextField>("initialPositionMax"));
                initialPositionMax.SetValue(new List<float> { slider.initialPosition.Y });
                initialPositionMax.OnValueChanged += (y, b) =>
                {
                    slider.initialPosition.Y = y;
                };

                var destinationPositionMin = new CustomFloatField(operationUI.Q<TextField>("destinationPositionMin"));
                destinationPositionMin.SetValue(new List<float> { slider.destinationPosition.X });
                destinationPositionMin.OnValueChanged += (x, b) =>
                {
                    slider.destinationPosition.X = x;
                };

                var destinationAngleMax = new CustomFloatField(operationUI.Q<TextField>("destinationPositionMax"));
                destinationAngleMax.SetValue(new List<float> { slider.destinationPosition.Y });
                destinationAngleMax.OnValueChanged += (y, b) =>
                {
                    slider.destinationPosition.Y = y;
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
                Vector3 direction = panel.transform.TransformDirection(this.translationAxisValues[j]);
                Vector3 centerWithoutComponent = this.worldPositionWithoutComponentValues[j];

                Vector3 startPoint = centerWithoutComponent + direction * this.distanceRangeValues[j].x;
                Vector3 endPoint = centerWithoutComponent + direction * this.distanceRangeValues[j].y;

                DotLineGizmo.DisplayLine(startPoint, endPoint);
                CrossGizmo.Draw2D(startPoint, direction, this.distanceRangeValues[j].magnitude / 10, GizmoDrawer.DefaultMaterial);
                CrossGizmo.Draw2D(endPoint, direction, this.distanceRangeValues[j].magnitude / 10, GizmoDrawer.DefaultMaterial);
                SimpleArrowGizmo.Draw(endPoint, direction.normalized, this.distanceRangeValues[j].magnitude / 10, 40, true, GizmoDrawer.DefaultMaterial);
            }

            GL.End();
        }

        #endregion
    }
}