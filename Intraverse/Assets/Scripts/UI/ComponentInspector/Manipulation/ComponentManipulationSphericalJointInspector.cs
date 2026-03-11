using DigitalTwinMaker.Inspector;
using DigitalTwinMaker.Scene;
using DigitalTwinMaker.UI;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;

namespace DigitalTwinMaker.ComponentInspector
{
    public class ComponentManipulationSphericalJointInspector : ComponentAbstractManipulationInspector
    {
        #region Fields

        private CustomVector3Field rotationCenter;
        private CustomVector3Field rotationAxis;
        private CustomVector2Field tiltAngularRange;
        private CustomFloatField initialTiltAngle;
        private CustomVector2Field spinAngularRange;
        private CustomFloatField initialSpinAngle;
        private CustomFloatField initialTwistAngle;
        private CustomToggleField enableTwistToggle;
        private Foldout twistFoldout;
        private readonly VisualElement twistContainer;
        public InspectorFloatField rotationSpeed;

        #endregion

        #region Methods

        public ComponentManipulationSphericalJointInspector(string label, string type, List<AbstractComponent> components) : base(label, type, components)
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
                var message = new SetManipulationCenterXMessage { centerX = x };
                SketchAPI.SendMessageToComponents(message, this.Components, b);
            };
            this.rotationCenter.OnYChanged += (y, b) =>
            {
                var message = new SetManipulationCenterYMessage { centerY = y };
                SketchAPI.SendMessageToComponents(message, this.Components, b);
            };
            this.rotationCenter.OnZChanged += (z, b) =>
            {
                var message = new SetManipulationCenterZMessage { centerZ = z };
                SketchAPI.SendMessageToComponents(message, this.Components, b);
            };

            //Rotation axis
            this.rotationAxis = new CustomVector3Field("Axis", this.inspectorUi.Q<VisualElement>("rotationAxis"));
            this.rotationAxis.SetDOF(Vector3.one);
            this.rotationAxis.OnXChanged += (x, b) =>
            {
                var message = new SetManipulationRotationAxis1XMessage { axisX = x };
                SketchAPI.SendMessageToComponents(message, this.Components, b);
            };
            this.rotationAxis.OnYChanged += (y, b) =>
            {
                var message = new SetManipulationRotationAxis1YMessage { axisY = y };
                SketchAPI.SendMessageToComponents(message, this.Components, b);
            };
            this.rotationAxis.OnZChanged += (z, b) =>
            {
                var message = new SetManipulationRotationAxis1ZMessage { axisZ = z };
                SketchAPI.SendMessageToComponents(message, this.Components, b);
            };

            //Angular tilt range
            this.tiltAngularRange = new CustomVector2Field("Range", this.inspectorUi.Q<VisualElement>("tiltAngularRange"), "Min", "Max", "°", "°");
            this.tiltAngularRange.SetDOF(Vector2.one);
            this.tiltAngularRange.OnXChanged += (x, b) =>
            {
                var message = new SetManipulationAngularRangeAxis1MinMessage { min = x };
                SketchAPI.SendMessageToComponents(message, this.Components, b);
            };
            this.tiltAngularRange.OnYChanged += (y, b) =>
            {
                var message = new SetManipulationAngularRangeAxis1MaxMessage { max = y };
                SketchAPI.SendMessageToComponents(message, this.Components, b);
            };

            //Angular spin range
            this.spinAngularRange = new CustomVector2Field("Range", this.inspectorUi.Q<VisualElement>("spinAngularRange"), "Min", "Max", "°", "°");
            this.spinAngularRange.SetDOF(Vector2.one);
            this.spinAngularRange.OnXChanged += (x, b) =>
            {
                var message = new SetManipulationAngularRangeAxis2MinMessage { min = x };
                SketchAPI.SendMessageToComponents(message, this.Components, b);
            };
            this.spinAngularRange.OnYChanged += (y, b) =>
            {
                var message = new SetManipulationAngularRangeAxis2MaxMessage { max = y };
                SketchAPI.SendMessageToComponents(message, this.Components, b);
            };

            //Current angle
            this.initialTiltAngle = new CustomFloatField(this.inspectorUi.Q<TextField>("initialTiltAngle"));
            this.initialTiltAngle.OnValueChanged += (a, b) =>
            {
                var message = new SetManipulationInitialAngleAxis1Message { initialAngle = a };
                SketchAPI.SendMessageToComponents(message, this.Components, b);
            };

            this.initialSpinAngle = new CustomFloatField(this.inspectorUi.Q<TextField>("initialSpinAngle"));
            this.initialSpinAngle.OnValueChanged += (a, b) =>
            {
                var message = new SetManipulationInitialAngleAxis2Message { initialAngle = a };
                SketchAPI.SendMessageToComponents(message, this.Components, b);
            };

            this.initialTwistAngle = new CustomFloatField(this.inspectorUi.Q<TextField>("initialTwistAngle"));
            this.initialTwistAngle.OnValueChanged += (a, b) =>
            {
                var message = new SetManipulationInitialAngleAxis3Message { initialAngle = a };
                SketchAPI.SendMessageToComponents(message, this.Components, b);
            };

            // Rotation speed
            this.rotationSpeed = this.inspectorUi.Q<InspectorFloatField>("rotationSpeed");
            this.rotationSpeed.OnValueChanged += (speed, addUndo) =>
            {
                var message = new SetRotationSpeedManipulationMessage { speed = speed };
                SketchAPI.SendMessageToComponents(message, this.Components, addUndo);
            };

            //Enable Twist 
            this.enableTwistToggle = new CustomToggleField(this.inspectorUi.Q<Toggle>("enableTwistToggle"));
            this.enableTwistToggle.OnValueChanged += (b) =>
            {
                var message = new SetEnableTwistSphericalJointMessage { enable = b };
                SketchAPI.SendMessageToComponents(message, this.Components, true);

                if (b)
                    EnableRotation();
                else
                    DisableRotation();
            };
            this.twistFoldout = this.inspectorUi.Q<Foldout>("twistFoldout");
            this.twistFoldout.RegisterValueChangedCallback(e =>
            {
                if (!this.enableTwistToggle.Value && e.newValue == true)
                    this.twistFoldout.SetValueWithoutNotify(false);
            });
            this.twistFoldout.Q<Toggle>().Children().First().Add(this.inspectorUi.Q<Toggle>("enableTwistToggle"));
        }

        private void EnableRotation()
        {
            this.inspectorUi.Q<VisualElement>("propertiesTwist").style.display = DisplayStyle.Flex;
            this.twistFoldout.SetValueWithoutNotify(true);
            if (this.twistContainer != null)
                this.twistContainer.style.display = DisplayStyle.Flex;
        }

        private void DisableRotation()
        {
            this.twistFoldout.Q<VisualElement>("propertiesTwist").style.display = DisplayStyle.None;
            this.twistFoldout.SetValueWithoutNotify(false);
            if (this.twistContainer != null)
                this.twistContainer.style.display = DisplayStyle.None;
        }

        private readonly List<Vector3> rotationCenterValues = new();
        private readonly List<Vector3> rotationAxisValues = new();
        private readonly List<Vector2> tiltRangeValues = new();
        private readonly List<Vector2> spinRangeValues = new();
        private readonly List<float> initialTiltValues = new();
        private readonly List<float> initialSpinValues = new();
        private readonly List<float> initialTwistValues = new();
        private readonly List<Vector3> spinWorldStartRangeDirection = new();
        private readonly List<Vector3> tiltWorldStartRangeDirection = new();
        private readonly List<Vector3> worldSpinGizmoNormalValues = new();
        private readonly List<Vector3> wordldRotationDirectionValues = new();
        private readonly List<bool> enableTwistRotationValues = new();
        private readonly List<float> rotationSpeedValues = new();

        public override void UpdateUI()
        {
            base.UpdateUI();

            this.rotationCenterValues.Clear();
            this.rotationAxisValues.Clear();
            this.tiltRangeValues.Clear();
            this.spinRangeValues.Clear();
            this.initialTiltValues.Clear();
            this.initialSpinValues.Clear();
            this.initialTwistValues.Clear();
            this.spinWorldStartRangeDirection.Clear();
            this.tiltWorldStartRangeDirection.Clear();
            this.worldSpinGizmoNormalValues.Clear();
            this.wordldRotationDirectionValues.Clear();
            this.enableTwistRotationValues.Clear();
            this.rotationSpeedValues.Clear();

            foreach (AbstractComponent component in this.Components)
            {
                var message = component.GetInformation() as InformationManipulationSphericalJointMessage;
                this.rotationCenterValues.Add(message.rotationCenter);
                this.rotationAxisValues.Add(message.rotationAxis);
                this.tiltRangeValues.Add(message.tiltAngularRange);
                this.spinRangeValues.Add(message.spinAngularRange);
                this.initialTiltValues.Add(message.initialTiltAngle);
                this.initialSpinValues.Add(message.initialSpinAngle);
                this.initialTwistValues.Add(message.initialTwistAngle);
                this.spinWorldStartRangeDirection.Add(message.worldSpinStartRangeDirection);
                this.tiltWorldStartRangeDirection.Add(message.worldTiltStartRangeDirection);
                this.worldSpinGizmoNormalValues.Add(message.worldSpinGizmoNormal);
                this.wordldRotationDirectionValues.Add(message.worldRotationAxis);
                this.enableTwistRotationValues.Add(message.enableTwistRotation);
                this.rotationSpeedValues.Add(message.rotationSpeed);
            }

            // Update inputs
            this.rotationCenter.SetValue(this.rotationCenterValues);
            this.rotationAxis.SetValue(this.rotationAxisValues);
            this.tiltAngularRange.SetValue(this.tiltRangeValues);
            this.spinAngularRange.SetValue(this.spinRangeValues);
            this.initialTiltAngle.SetValue(this.initialTiltValues);
            this.initialSpinAngle.SetValue(this.initialSpinValues);
            this.initialTwistAngle.SetValue(this.initialTwistValues);
            this.enableTwistToggle.SetValue(this.enableTwistRotationValues);
            this.rotationSpeed.SetValue(this.rotationSpeedValues);
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        public override void AddOperation()
        {
            var message = new InformationOperationSphericalJointMessage();
            SketchAPI.SendMessageToComponents(message, this.Components, true);
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        /// <param name="operationUI"></param>
        /// <param name="message"></param>
        protected override void BindSpecificOperationUI(VisualElement operationUI, InformationManipulationOperationMessage message)
        {
            if (message is InformationOperationSphericalJointMessage sphericalJoint)
            {
                //Tilt angle
                var initialTiltMin = new CustomFloatField(operationUI.Q<TextField>("initialTiltMin"));
                initialTiltMin.SetValue(new List<float> { sphericalJoint.tiltInitialAngle.X });
                initialTiltMin.OnValueChanged += (x, b) =>
                {
                    sphericalJoint.tiltInitialAngle.X = x;
                };

                var initialTiltMax = new CustomFloatField(operationUI.Q<TextField>("initialTiltMax"));
                initialTiltMax.SetValue(new List<float> { sphericalJoint.tiltInitialAngle.Y });
                initialTiltMax.OnValueChanged += (y, b) =>
                {
                    sphericalJoint.tiltInitialAngle.Y = y;
                };

                var destinationTiltMin = new CustomFloatField(operationUI.Q<TextField>("destinationTiltMin"));
                destinationTiltMin.SetValue(new List<float> { sphericalJoint.tiltDestinationAngle.X });
                destinationTiltMin.OnValueChanged += (x, b) =>
                {
                    sphericalJoint.tiltDestinationAngle.X = x;
                };

                var destinationTiltMax = new CustomFloatField(operationUI.Q<TextField>("destinationTiltMax"));
                destinationTiltMax.SetValue(new List<float> { sphericalJoint.tiltDestinationAngle.Y });
                destinationTiltMax.OnValueChanged += (y, b) =>
                {
                    sphericalJoint.tiltDestinationAngle.Y = y;
                };

                //Spin angle
                var initialSpinMin = new CustomFloatField(operationUI.Q<TextField>("initialSpinMin"));
                initialSpinMin.SetValue(new List<float> { sphericalJoint.spinInitialAngle.X });
                initialSpinMin.OnValueChanged += (x, b) =>
                {
                    sphericalJoint.spinInitialAngle.X = x;
                };

                var initialSpinMax = new CustomFloatField(operationUI.Q<TextField>("initialSpinMax"));
                initialSpinMax.SetValue(new List<float> { sphericalJoint.spinInitialAngle.Y });
                initialSpinMax.OnValueChanged += (y, b) =>
                {
                    sphericalJoint.spinInitialAngle.Y = y;
                };

                var destinationSpinMin = new CustomFloatField(operationUI.Q<TextField>("destinationSpinMin"));
                destinationSpinMin.SetValue(new List<float> { sphericalJoint.spinDestinationAngle.X });
                destinationSpinMin.OnValueChanged += (x, b) =>
                {
                    sphericalJoint.spinDestinationAngle.X = x;
                };

                var destinationSpinMax = new CustomFloatField(operationUI.Q<TextField>("destinationSpinMax"));
                destinationSpinMax.SetValue(new List<float> { sphericalJoint.spinDestinationAngle.Y });
                destinationSpinMax.OnValueChanged += (y, b) =>
                {
                    sphericalJoint.spinDestinationAngle.Y = y;
                };
            }
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        /// <param name="parent"></param>
        public override void Display(VisualElement parent)
        {
            base.Display(parent);
            GizmoDrawer.AddGizmoToDraw(DisplayGizmoHelper);
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        /// <param name="parent"></param>
        public override void Hide()
        {
            base.Hide();
            GizmoDrawer.RemoveGizmoToDraw(DisplayGizmoHelper);
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        /// <param name="parent"></param>
        private void DisplayGizmoHelper()
        {
            GizmoDrawer.DefaultMaterial.SetPass(0);
            GL.Begin(GL.LINES);
            GL.Color(Color.red);

            int j = 0;
            foreach (AssetGraphPanel panel in SketchAPI.CurrentItemsSelected)
            {
                Vector3 rotationCenter = panel.transform.position + panel.transform.TransformDirection(this.rotationCenterValues[j]);

                Vector3 startPoint = rotationCenter - this.wordldRotationDirectionValues[j] * .5f;
                Vector3 endPoint = rotationCenter + this.wordldRotationDirectionValues[j] * .5f;

                DotLineGizmo.DisplayLine(startPoint, endPoint);

                //Spin range
                float spinRange = Mathf.Abs(this.spinRangeValues[j].y - this.spinRangeValues[j].x);

                CircleGizmo.Draw(rotationCenter, .2f, (int)(30 * this.spinRangeValues[j].magnitude / 360), this.spinWorldStartRangeDirection[j], this.wordldRotationDirectionValues[j], GizmoDrawer.DefaultMaterial, spinRange, true, 1);

                //Tilt range
                float tiltRange = Mathf.Abs(this.tiltRangeValues[j].y - this.tiltRangeValues[j].x);
                CircleGizmo.Draw(rotationCenter, .2f, (int)(30 * this.tiltRangeValues[j].magnitude / 360), this.tiltWorldStartRangeDirection[j], -this.worldSpinGizmoNormalValues[j], GizmoDrawer.DefaultMaterial, tiltRange, true, 1);

                Debug.DrawRay(rotationCenter, this.worldSpinGizmoNormalValues[j] * 5, Color.red, 15);

                j++;
            }

            GL.End();
        }

        #endregion
    }
}