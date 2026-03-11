using DigitalTwinMaker.Inspector;
using DigitalTwinMaker.Scene;
using DigitalTwinMaker.UI;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace DigitalTwinMaker.ComponentInspector
{
    public class ComponentPivotInspector : AbstractModifierInspector
    {
        private CustomVector3Field axeInput;
        private CustomVector2Field rotationCenterInput;
        private CustomFloatField angleMagnitudeInput;
        private CustomFloatField angleOffsetInput;
        private CustomSliderField initialStateInput;
        private CustomToggleField clockwiseInput;

        public ComponentPivotInspector(string label, string type, List<AbstractComponent> components) : base(label, type, components)
        {
        }

        public override void BindUI()
        {
            //axe input
            this.axeInput = new CustomVector3Field(" Axe Input", this.inspectorUi.Q<VisualElement>("axeInput"));
            this.axeInput.SetDOF(Vector3.one);

            this.axeInput.OnXChanged += (x, b) =>
            {
                var message = new SetAxeXPivotMessage { axeX = x };
                SketchAPI.SendMessageToComponents(message, this.Components, b);
            };
            this.axeInput.OnYChanged += (y, b) =>
            {
                var message = new SetAxeYPivotMessage { axeY = y };
                SketchAPI.SendMessageToComponents(message, this.Components, b);
            };
            this.axeInput.OnZChanged += (z, b) =>
            {
                var message = new SetAxeZPivotMessage { axeZ = z };
                SketchAPI.SendMessageToComponents(message, this.Components, b);
            };

            //rotationCenterInput
            this.rotationCenterInput = new CustomVector2Field(" Rotation Center", this.inspectorUi.Q<VisualElement>("rotationCenterInput"));
            this.rotationCenterInput.SetDOF(Vector2.one);

            this.rotationCenterInput.OnXChanged += (x, b) =>
            {
                var message = new SetRotationCenterXPivotMessage { rotationCenterX = x };
                SketchAPI.SendMessageToComponents(message, this.Components, b);
            };
            this.rotationCenterInput.OnYChanged += (y, b) =>
            {
                var message = new SetRotationCenterYPivotMessage { rotationCenterY = y };
                SketchAPI.SendMessageToComponents(message, this.Components, b);
            };

            //Angle Magnitude
            this.angleMagnitudeInput = new CustomFloatField(this.inspectorUi.Q<TextField>("angleMagnitudeInput"));
            this.angleMagnitudeInput.OnValueChanged += (v, b) =>
            {
                var message = new SetAngleMagnitudePivotMessage { angleMagnitude = v };
                SketchAPI.SendMessageToComponents(message, this.Components, b);
            };

            //Angle Offset
            this.angleOffsetInput = new CustomFloatField(this.inspectorUi.Q<TextField>("angleOffsetInput"));
            this.angleOffsetInput.OnValueChanged += (v, b) =>
            {
                var message = new SetAngleOffsetPivotMessage { angleOffset = v };
                SketchAPI.SendMessageToComponents(message, this.Components, b);
            };

            //ClockWise
            this.clockwiseInput = new CustomToggleField(this.inspectorUi.Q<Toggle>("clockwiseInput"));
            this.clockwiseInput.OnValueChanged += (b) =>
            {
                var message = new SetIsClockwisePivotMessage { isClockwise = b };
                SketchAPI.SendMessageToComponents(message, this.Components, true);
            };

            //InitialPosition
            this.initialStateInput = new CustomSliderField(this.inspectorUi.Q<VisualElement>("initialPositionInput"));
            this.initialStateInput.OnValueChanged += (v, b) =>
            {
                var message = new SetInitialStatePivotMessage { initialState = v };
                SketchAPI.SendMessageToComponents(message, this.Components, b);
            };

            this.inspectorUi.Q<Button>("remove").clickable.clicked += () =>
            {
                UIManager.Instance.OpenDeleteComponentPopUp(this.Components[0], this.label);
            };
        }

        private readonly List<Vector3> axeInputValues = new();
        private readonly List<Vector2> rotationCenterValues = new();
        private readonly List<Vector3> axeWorldPositionValues = new();
        /// <summary>
        /// Get the real value of this component and set them to the UI.
        /// </summary>
        /// <param name="component"></param>
        public override void UpdateUI()
        {
            this.axeInputValues.Clear();
            this.rotationCenterValues.Clear();
            this.axeWorldPositionValues.Clear();
            var angleMagnitudeValues = new List<float>();
            var angleOffsetValues = new List<float>();
            var clockwiseValues = new List<bool>();
            var initialPositions = new List<float>();

            InformationPivotMessage pivotMessage;
            foreach (AbstractComponent component in this.Components)
            {
                pivotMessage = component.GetInformation() as InformationPivotMessage;
                this.axeInputValues.Add(pivotMessage.axe);
                this.rotationCenterValues.Add(pivotMessage.rotationCenter);
                angleMagnitudeValues.Add(pivotMessage.angleMagnitude);
                angleOffsetValues.Add(pivotMessage.angleOffset);
                clockwiseValues.Add(pivotMessage.isClockwise);
                initialPositions.Add(pivotMessage.initialState);
                this.axeWorldPositionValues.Add(pivotMessage.axeWorldPosition);
            }

            this.axeInput.SetValue(this.axeInputValues);
            this.rotationCenterInput.SetValue(this.rotationCenterValues);
            this.angleMagnitudeInput.SetValue(angleMagnitudeValues);
            this.angleOffsetInput.SetValue(angleOffsetValues);
            this.clockwiseInput.SetValue(clockwiseValues);
            this.initialStateInput.SetValue(initialPositions);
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
                Vector3 direction = (panel.transform.right * this.axeInputValues[j].x + panel.transform.up * this.axeInputValues[j].y + panel.transform.forward * this.axeInputValues[j].z).normalized;
                Vector3 axePosition = this.axeWorldPositionValues[j];
                j++;

                Vector3 startPoint = axePosition - direction * .5f;
                Vector3 endPoint = axePosition + direction * .5f;

                float dotWidth = .05f;
                float spaceWidth = .05f;

                int nbOfDots = (int)((endPoint - startPoint).magnitude / (dotWidth + spaceWidth));

                for (int i = 0; i < nbOfDots; i++)
                {
                    Vector3 start = startPoint + i * (dotWidth + spaceWidth) * direction;
                    GL.Vertex(start);
                    GL.Vertex(start + direction.normalized * dotWidth);
                }
            }

            GL.End();
        }
    }
}