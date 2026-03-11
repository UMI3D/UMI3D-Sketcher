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
            axeInput = new CustomVector3Field(" Axe Input", this.inspectorUi.Q<VisualElement>("axeInput"));
            axeInput.SetDOF(Vector3.one);

            axeInput.OnXChanged += (x, b) =>
            {
                var message = new SetAxeXPivotMessage { axeX = x };
                SketchAPI.SendMessageToComponents(message, Components, b);
            };
            axeInput.OnYChanged += (y, b) =>
            {
                var message = new SetAxeYPivotMessage { axeY = y };
                SketchAPI.SendMessageToComponents(message, Components, b);
            };
            axeInput.OnZChanged += (z, b) =>
            {
                var message = new SetAxeZPivotMessage { axeZ = z };
                SketchAPI.SendMessageToComponents(message, Components, b);
            };

            //rotationCenterInput
            rotationCenterInput = new CustomVector2Field(" Rotation Center", this.inspectorUi.Q<VisualElement>("rotationCenterInput"));
            rotationCenterInput.SetDOF(Vector2.one);

            rotationCenterInput.OnXChanged += (x, b) =>
            {
                var message = new SetRotationCenterXPivotMessage { rotationCenterX = x };
                SketchAPI.SendMessageToComponents(message, Components, b);
            };
            rotationCenterInput.OnYChanged += (y, b) =>
            {
                var message = new SetRotationCenterYPivotMessage { rotationCenterY = y };
                SketchAPI.SendMessageToComponents(message, Components, b);
            };


            //Angle Magnitude
            angleMagnitudeInput = new CustomFloatField(this.inspectorUi.Q<TextField>("angleMagnitudeInput"));
            angleMagnitudeInput.OnValueChanged += (v, b) =>
            {
                var message = new SetAngleMagnitudePivotMessage { angleMagnitude = v };
                SketchAPI.SendMessageToComponents(message, Components, b);
            };

            //Angle Offset
            angleOffsetInput = new CustomFloatField(this.inspectorUi.Q<TextField>("angleOffsetInput"));
            angleOffsetInput.OnValueChanged += (v, b) =>
            {
                var message = new SetAngleOffsetPivotMessage { angleOffset = v };
                SketchAPI.SendMessageToComponents(message, Components, b);
            };

            //ClockWise
            clockwiseInput = new CustomToggleField(this.inspectorUi.Q<Toggle>("clockwiseInput"));
            clockwiseInput.OnValueChanged += (b) =>
            {
                var message = new SetIsClockwisePivotMessage { isClockwise = b };
                SketchAPI.SendMessageToComponents(message, Components, true);
            };

            //InitialPosition
            initialStateInput = new CustomSliderField(this.inspectorUi.Q<VisualElement>("initialPositionInput"));
            initialStateInput.OnValueChanged += (v, b) =>
            {
                var message = new SetInitialStatePivotMessage { initialState = v };
                SketchAPI.SendMessageToComponents(message, Components, b);
            };

            inspectorUi.Q<Button>("remove").clickable.clicked += () =>
            {
                UIManager.Instance.OpenDeleteComponentPopUp(Components[0], label);
            };
        }

        private readonly List<Vector3> axeInputValues = new List<Vector3>();
        private readonly List<Vector2> rotationCenterValues = new List<Vector2>();
        private readonly List<Vector3> axeWorldPositionValues = new List<Vector3>();
        /// <summary>
        /// Get the real value of this component and set them to the UI.
        /// </summary>
        /// <param name="component"></param>
        public override void UpdateUI()
        {
            axeInputValues.Clear();
            rotationCenterValues.Clear();
            axeWorldPositionValues.Clear();
            var angleMagnitudeValues = new List<float>();
            var angleOffsetValues = new List<float>();
            var clockwiseValues = new List<bool>();
            var initialPositions = new List<float>();

            InformationPivotMessage pivotMessage;
            foreach (AbstractComponent component in Components)
            {
                pivotMessage = component.GetInformation() as InformationPivotMessage;
                axeInputValues.Add(pivotMessage.axe);
                rotationCenterValues.Add(pivotMessage.rotationCenter);
                angleMagnitudeValues.Add(pivotMessage.angleMagnitude);
                angleOffsetValues.Add(pivotMessage.angleOffset);
                clockwiseValues.Add(pivotMessage.isClockwise);
                initialPositions.Add(pivotMessage.initialState);
                axeWorldPositionValues.Add(pivotMessage.axeWorldPosition);
            }

            axeInput.SetValue(axeInputValues);
            rotationCenterInput.SetValue(rotationCenterValues);
            angleMagnitudeInput.SetValue(angleMagnitudeValues);
            angleOffsetInput.SetValue(angleOffsetValues);
            clockwiseInput.SetValue(clockwiseValues);
            initialStateInput.SetValue(initialPositions);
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
                Vector3 direction = (panel.transform.right * axeInputValues[j].x + panel.transform.up * axeInputValues[j].y + panel.transform.forward * axeInputValues[j].z).normalized;
                Vector3 axePosition = axeWorldPositionValues[j];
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