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
            translationAxis = new CustomVector3Field("Axis", this.inspectorUi.Q<VisualElement>("translationAxis"));
            translationAxis.SetDOF(Vector3.one);
            translationAxis.OnXChanged += (x, b) =>
            {
                var message = new SetAxisXSliderMessage { axeX = x };
                SketchAPI.SendMessageToComponents(message, Components, b);
            };
            translationAxis.OnYChanged += (y, b) =>
            {
                var message = new SetAxisYSliderMessage { axeY = y };
                SketchAPI.SendMessageToComponents(message, Components, b);
            };
            translationAxis.OnZChanged += (z, b) =>
            {
                var message = new SetAxisZSliderMessage { axeZ = z };
                SketchAPI.SendMessageToComponents(message, Components, b);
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

            //Current position
            currentPosition = new CustomFloatField(this.inspectorUi.Q<TextField>("currentPosition"));
            currentPosition.OnValueChanged += (a, b) =>
            {
                var message = new SetInitialPositionSliderMessage { initialPosition = a };
                SketchAPI.SendMessageToComponents(message, Components, b);
            };

            // Translation speed
            translationSpeed = this.inspectorUi.Q<InspectorFloatField>("translationSpeed");
            translationSpeed.OnValueChanged += (speed, addUndo) =>
            {
                var message = new SetTranslationSpeedManipulationMessage { speed = speed };
                SketchAPI.SendMessageToComponents(message, Components, addUndo);
            };
        }

        private readonly List<Vector3> translationAxisValues = new List<Vector3>();
        private readonly List<Vector2> distanceRangeValues = new List<Vector2>();
        private readonly List<Vector3> worldPositionWithoutComponentValues = new List<Vector3>();
        private readonly List<float> translationSpeedValues = new List<float>();

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        public override void UpdateUI()
        {
            base.UpdateUI();

            worldPositionWithoutComponentValues.Clear();
            translationAxisValues.Clear();
            distanceRangeValues.Clear();
            translationSpeedValues.Clear();
            var initialPositionValues = new List<float>();

            foreach (AbstractComponent component in Components)
            {
                var message = component.GetInformation() as InformationManipulationSliderMessage;
                translationAxisValues.Add(message.translationAxis);
                distanceRangeValues.Add(message.distanceRange);
                worldPositionWithoutComponentValues.Add(message.worldPositionWithoutComponent);
                initialPositionValues.Add(message.initialPosition);
                translationSpeedValues.Add(message.translationSpeed);
            }

            // Update inputs
            translationAxis.SetValue(translationAxisValues);
            distanceRange.SetValue(distanceRangeValues);
            currentPosition.SetValue(initialPositionValues);
            translationSpeed.SetValue(translationSpeedValues);
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        public override void AddOperation()
        {
            var message = new InformationOperationSliderMessage();
            SketchAPI.SendMessageToComponents(message, Components, true);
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
                Vector3 direction = panel.transform.TransformDirection(translationAxisValues[j]);
                Vector3 centerWithoutComponent = worldPositionWithoutComponentValues[j];

                Vector3 startPoint = centerWithoutComponent + direction * distanceRangeValues[j].x;
                Vector3 endPoint = centerWithoutComponent + direction * distanceRangeValues[j].y;

                DotLineGizmo.DisplayLine(startPoint, endPoint);
                CrossGizmo.Draw2D(startPoint, direction, distanceRangeValues[j].magnitude / 10, GizmoDrawer.DefaultMaterial);
                CrossGizmo.Draw2D(endPoint, direction, distanceRangeValues[j].magnitude / 10, GizmoDrawer.DefaultMaterial);
                SimpleArrowGizmo.Draw(endPoint, direction.normalized, distanceRangeValues[j].magnitude / 10, 40, true, GizmoDrawer.DefaultMaterial);
            }

            GL.End();
        }

        #endregion
    }
}