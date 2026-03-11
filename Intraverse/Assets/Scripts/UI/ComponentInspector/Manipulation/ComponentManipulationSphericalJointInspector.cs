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
            rotationCenter = new CustomVector3Field("Center", this.inspectorUi.Q<VisualElement>("rotationCenter"));
            rotationCenter.SetDOF(Vector3.one);
            rotationCenter.OnXChanged += (x, b) =>
            {
                var message = new SetManipulationCenterXMessage { centerX = x };
                SketchAPI.SendMessageToComponents(message, Components, b);
            };
            rotationCenter.OnYChanged += (y, b) =>
            {
                var message = new SetManipulationCenterYMessage { centerY = y };
                SketchAPI.SendMessageToComponents(message, Components, b);
            };
            rotationCenter.OnZChanged += (z, b) =>
            {
                var message = new SetManipulationCenterZMessage { centerZ = z };
                SketchAPI.SendMessageToComponents(message, Components, b);
            };

            //Rotation axis
            rotationAxis = new CustomVector3Field("Axis", this.inspectorUi.Q<VisualElement>("rotationAxis"));
            rotationAxis.SetDOF(Vector3.one);
            rotationAxis.OnXChanged += (x, b) =>
            {
                var message = new SetManipulationRotationAxis1XMessage { axisX = x };
                SketchAPI.SendMessageToComponents(message, Components, b);
            };
            rotationAxis.OnYChanged += (y, b) =>
            {
                var message = new SetManipulationRotationAxis1YMessage { axisY = y };
                SketchAPI.SendMessageToComponents(message, Components, b);
            };
            rotationAxis.OnZChanged += (z, b) =>
            {
                var message = new SetManipulationRotationAxis1ZMessage { axisZ = z };
                SketchAPI.SendMessageToComponents(message, Components, b);
            };

            //Angular tilt range
            tiltAngularRange = new CustomVector2Field("Range", this.inspectorUi.Q<VisualElement>("tiltAngularRange"), "Min", "Max", "°", "°");
            tiltAngularRange.SetDOF(Vector2.one);
            tiltAngularRange.OnXChanged += (x, b) =>
            {
                var message = new SetManipulationAngularRangeAxis1MinMessage { min = x };
                SketchAPI.SendMessageToComponents(message, Components, b);
            };
            tiltAngularRange.OnYChanged += (y, b) =>
            {
                var message = new SetManipulationAngularRangeAxis1MaxMessage { max = y };
                SketchAPI.SendMessageToComponents(message, Components, b);
            };

            //Angular spin range
            spinAngularRange = new CustomVector2Field("Range", this.inspectorUi.Q<VisualElement>("spinAngularRange"), "Min", "Max", "°", "°");
            spinAngularRange.SetDOF(Vector2.one);
            spinAngularRange.OnXChanged += (x, b) =>
            {
                var message = new SetManipulationAngularRangeAxis2MinMessage { min = x };
                SketchAPI.SendMessageToComponents(message, Components, b);
            };
            spinAngularRange.OnYChanged += (y, b) =>
            {
                var message = new SetManipulationAngularRangeAxis2MaxMessage { max = y };
                SketchAPI.SendMessageToComponents(message, Components, b);
            };


            //Current angle
            initialTiltAngle = new CustomFloatField(this.inspectorUi.Q<TextField>("initialTiltAngle"));
            initialTiltAngle.OnValueChanged += (a, b) =>
            {
                var message = new SetManipulationInitialAngleAxis1Message { initialAngle = a };
                SketchAPI.SendMessageToComponents(message, Components, b);
            };

            initialSpinAngle = new CustomFloatField(this.inspectorUi.Q<TextField>("initialSpinAngle"));
            initialSpinAngle.OnValueChanged += (a, b) =>
            {
                var message = new SetManipulationInitialAngleAxis2Message { initialAngle = a };
                SketchAPI.SendMessageToComponents(message, Components, b);
            };

            initialTwistAngle = new CustomFloatField(this.inspectorUi.Q<TextField>("initialTwistAngle"));
            initialTwistAngle.OnValueChanged += (a, b) =>
            {
                var message = new SetManipulationInitialAngleAxis3Message { initialAngle = a };
                SketchAPI.SendMessageToComponents(message, Components, b);
            };

            // Rotation speed
            rotationSpeed = this.inspectorUi.Q<InspectorFloatField>("rotationSpeed");
            rotationSpeed.OnValueChanged += (speed, addUndo) =>
            {
                var message = new SetRotationSpeedManipulationMessage { speed = speed };
                SketchAPI.SendMessageToComponents(message, Components, addUndo);
            };

            //Enable Twist 
            enableTwistToggle = new CustomToggleField(this.inspectorUi.Q<Toggle>("enableTwistToggle"));
            enableTwistToggle.OnValueChanged += (b) =>
            {
                var message = new SetEnableTwistSphericalJointMessage { enable = b };
                SketchAPI.SendMessageToComponents(message, Components, true);

                if (b)
                    EnableRotation();
                else
                    DisableRotation();
            };
            twistFoldout = this.inspectorUi.Q<Foldout>("twistFoldout");
            twistFoldout.RegisterValueChangedCallback(e =>
            {
                if (!enableTwistToggle.Value && e.newValue == true)
                    twistFoldout.SetValueWithoutNotify(false);
            });
            twistFoldout.Q<Toggle>().Children().First().Add(this.inspectorUi.Q<Toggle>("enableTwistToggle"));
        }

        private void EnableRotation()
        {
            this.inspectorUi.Q<VisualElement>("propertiesTwist").style.display = DisplayStyle.Flex;
            twistFoldout.SetValueWithoutNotify(true);
            if (twistContainer != null)
                twistContainer.style.display = DisplayStyle.Flex;
        }

        private void DisableRotation()
        {
            this.twistFoldout.Q<VisualElement>("propertiesTwist").style.display = DisplayStyle.None;
            twistFoldout.SetValueWithoutNotify(false);
            if (twistContainer != null)
                twistContainer.style.display = DisplayStyle.None;
        }

        private readonly List<Vector3> rotationCenterValues = new List<Vector3>();
        private readonly List<Vector3> rotationAxisValues = new List<Vector3>();
        private readonly List<Vector2> tiltRangeValues = new List<Vector2>();
        private readonly List<Vector2> spinRangeValues = new List<Vector2>();
        private readonly List<float> initialTiltValues = new List<float>();
        private readonly List<float> initialSpinValues = new List<float>();
        private readonly List<float> initialTwistValues = new List<float>();
        private readonly List<Vector3> spinWorldStartRangeDirection = new List<Vector3>();
        private readonly List<Vector3> tiltWorldStartRangeDirection = new List<Vector3>();
        private readonly List<Vector3> worldSpinGizmoNormalValues = new List<Vector3>();
        private readonly List<Vector3> wordldRotationDirectionValues = new List<Vector3>();
        private readonly List<bool> enableTwistRotationValues = new List<bool>();
        private readonly List<float> rotationSpeedValues = new List<float>();

        public override void UpdateUI()
        {
            base.UpdateUI();

            rotationCenterValues.Clear();
            rotationAxisValues.Clear();
            tiltRangeValues.Clear();
            spinRangeValues.Clear();
            initialTiltValues.Clear();
            initialSpinValues.Clear();
            initialTwistValues.Clear();
            spinWorldStartRangeDirection.Clear();
            tiltWorldStartRangeDirection.Clear();
            worldSpinGizmoNormalValues.Clear();
            wordldRotationDirectionValues.Clear();
            enableTwistRotationValues.Clear();
            rotationSpeedValues.Clear();

            foreach (AbstractComponent component in Components)
            {
                var message = component.GetInformation() as InformationManipulationSphericalJointMessage;
                rotationCenterValues.Add(message.rotationCenter);
                rotationAxisValues.Add(message.rotationAxis);
                tiltRangeValues.Add(message.tiltAngularRange);
                spinRangeValues.Add(message.spinAngularRange);
                initialTiltValues.Add(message.initialTiltAngle);
                initialSpinValues.Add(message.initialSpinAngle);
                initialTwistValues.Add(message.initialTwistAngle);
                spinWorldStartRangeDirection.Add(message.worldSpinStartRangeDirection);
                tiltWorldStartRangeDirection.Add(message.worldTiltStartRangeDirection);
                worldSpinGizmoNormalValues.Add(message.worldSpinGizmoNormal);
                wordldRotationDirectionValues.Add(message.worldRotationAxis);
                enableTwistRotationValues.Add(message.enableTwistRotation);
                rotationSpeedValues.Add(message.rotationSpeed);
            }

            // Update inputs
            rotationCenter.SetValue(rotationCenterValues);
            rotationAxis.SetValue(rotationAxisValues);
            tiltAngularRange.SetValue(tiltRangeValues);
            spinAngularRange.SetValue(spinRangeValues);
            initialTiltAngle.SetValue(initialTiltValues);
            initialSpinAngle.SetValue(initialSpinValues);
            initialTwistAngle.SetValue(initialTwistValues);
            enableTwistToggle.SetValue(enableTwistRotationValues);
            rotationSpeed.SetValue(rotationSpeedValues);
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        public override void AddOperation()
        {
            var message = new InformationOperationSphericalJointMessage();
            SketchAPI.SendMessageToComponents(message, Components, true);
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
                Vector3 rotationCenter = panel.transform.position + panel.transform.TransformDirection(rotationCenterValues[j]);

                Vector3 startPoint = rotationCenter - wordldRotationDirectionValues[j] * .5f;
                Vector3 endPoint = rotationCenter + wordldRotationDirectionValues[j] * .5f;

                DotLineGizmo.DisplayLine(startPoint, endPoint);

                //Spin range
                float spinRange = Mathf.Abs(spinRangeValues[j].y - spinRangeValues[j].x);

                CircleGizmo.Draw(rotationCenter, .2f, (int)(30 * spinRangeValues[j].magnitude / 360), spinWorldStartRangeDirection[j], wordldRotationDirectionValues[j], GizmoDrawer.DefaultMaterial, spinRange, true, 1);

                //Tilt range
                float tiltRange = Mathf.Abs(tiltRangeValues[j].y - tiltRangeValues[j].x);
                CircleGizmo.Draw(rotationCenter, .2f, (int)(30 * tiltRangeValues[j].magnitude / 360), tiltWorldStartRangeDirection[j], -worldSpinGizmoNormalValues[j], GizmoDrawer.DefaultMaterial, tiltRange, true, 1);

                Debug.DrawRay(rotationCenter, worldSpinGizmoNormalValues[j] * 5, Color.red, 15);

                j++;
            }

            GL.End();
        }

        #endregion
    }
}