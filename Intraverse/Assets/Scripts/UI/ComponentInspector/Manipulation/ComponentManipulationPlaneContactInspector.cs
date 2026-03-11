using DigitalTwinMaker.Inspector;
using DigitalTwinMaker.Scene;
using DigitalTwinMaker.UI;
using DigitalTwinMaker.Viewport;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;

namespace DigitalTwinMaker.ComponentInspector
{
    public class ComponentManipulationPlaneContactInspector : ComponentAbstractManipulationInspector
    {
        #region Fields

        private CustomVector3Field translationAxis1;
        private CustomVector3Field translationAxis2;
        private CustomVector2Field distanceRangeAxis1;
        private CustomVector2Field distanceRangeAxis2;
        private CustomVector2Field initialPositions;
        private CustomToggleField enableRotationToggle;
        private CustomVector2Field angularRange;
        private CustomFloatField initialAngle;
        private Foldout rotationFoldout;
        private VisualElement rotationContainerLeft;
        private VisualElement rotationContainerRight;
        private InspectorFloatField translationSpeed;
        private InspectorFloatField rotationSpeed;

        #endregion

        #region Methods

        public ComponentManipulationPlaneContactInspector(string label, string type, List<AbstractComponent> components) : base(label, type, components)
        {

        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        public override void BindUI()
        {
            base.BindUI();

            //First translation axis
            this.translationAxis1 = new CustomVector3Field("Axis 1", this.inspectorUi.Q<VisualElement>("translationAxis1"));
            this.translationAxis1.SetDOF(Vector3.one);
            this.translationAxis1.OnXChanged += (x, b) =>
            {
                var message = new SetManipulationTranslationAxis1XMessage { axisX = x };
                SketchAPI.SendMessageToComponents(message, this.Components, b);
            };
            this.translationAxis1.OnYChanged += (y, b) =>
            {
                var message = new SetManipulationTranslationAxis1YMessage { axisY = y };
                SketchAPI.SendMessageToComponents(message, this.Components, b);
            };
            this.translationAxis1.OnZChanged += (z, b) =>
            {
                var message = new SetManipulationTranslationAxis1ZMessage { axisZ = z };
                SketchAPI.SendMessageToComponents(message, this.Components, b);
            };

            //Second translation axis
            this.translationAxis2 = new CustomVector3Field("Axis 2", this.inspectorUi.Q<VisualElement>("translationAxis2"));
            this.translationAxis2.SetDOF(Vector3.one);
            this.translationAxis2.OnXChanged += (x, b) =>
            {
                var message = new SetManipulationTranslationAxis2XMessage { axisX = x };
                SketchAPI.SendMessageToComponents(message, this.Components, b);
            };
            this.translationAxis2.OnYChanged += (y, b) =>
            {
                var message = new SetManipulationTranslationAxis2YMessage { axisY = y };
                SketchAPI.SendMessageToComponents(message, this.Components, b);
            };
            this.translationAxis2.OnZChanged += (z, b) =>
            {
                var message = new SetManipulationTranslationAxis2ZMessage { axisZ = z };
                SketchAPI.SendMessageToComponents(message, this.Components, b);
            };

            //Distance range axis 1
            this.distanceRangeAxis1 = new CustomVector2Field("Range axis 1", this.inspectorUi.Q<VisualElement>("distanceRangeAxis1"), "Min", "Max", "m", "m");
            this.distanceRangeAxis1.SetDOF(Vector2.one);
            this.distanceRangeAxis1.OnXChanged += (x, b) =>
            {
                var message = new SetManipulationDistanceRangeAxis1MinMessage { min = x };
                SketchAPI.SendMessageToComponents(message, this.Components, b);
            };
            this.distanceRangeAxis1.OnYChanged += (y, b) =>
            {
                var message = new SetManipulationDistanceRangeAxis1MaxMessage { max = y };
                SketchAPI.SendMessageToComponents(message, this.Components, b);
            };

            //Distance range axis 2
            this.distanceRangeAxis2 = new CustomVector2Field("Range axis 2", this.inspectorUi.Q<VisualElement>("distanceRangeAxis2"), "Min", "Max", "m", "m");
            this.distanceRangeAxis2.SetDOF(Vector2.one);
            this.distanceRangeAxis2.OnXChanged += (x, b) =>
            {
                var message = new SetManipulationDistanceRangeAxis2MinMessage { min = x };
                SketchAPI.SendMessageToComponents(message, this.Components, b);
            };
            this.distanceRangeAxis2.OnYChanged += (y, b) =>
            {
                var message = new SetManipulationDistanceRangeAxis2MaxMessage { max = y };
                SketchAPI.SendMessageToComponents(message, this.Components, b);
            };

            //Initial positions
            this.initialPositions = new CustomVector2Field("Initial", this.inspectorUi.Q<VisualElement>("initialPositions"), "Axis 1", "Axis 2", "", "");
            this.initialPositions.SetDOF(Vector2.one);
            this.initialPositions.OnXChanged += (x, b) =>
            {
                var message = new SetManipulationInitialPositionAxis1Message { initialPosition = x };
                SketchAPI.SendMessageToComponents(message, this.Components, b);
            };
            this.initialPositions.OnYChanged += (y, b) =>
            {
                var message = new SetManipulationInitialPositionAxis2Message { initialPosition = y };
                SketchAPI.SendMessageToComponents(message, this.Components, b);
            };

            //Angular range
            this.angularRange = new CustomVector2Field("Range", this.inspectorUi.Q<VisualElement>("angularRange"), "Min", "Max", "°", "°");
            this.angularRange.SetDOF(Vector2.one);
            this.angularRange.OnXChanged += (x, b) =>
            {
                var message = new SetManipulationAngularRangeAxis1MinMessage { min = x };
                SketchAPI.SendMessageToComponents(message, this.Components, b);
            };
            this.angularRange.OnYChanged += (y, b) =>
            {
                var message = new SetManipulationAngularRangeAxis1MaxMessage { max = y };
                SketchAPI.SendMessageToComponents(message, this.Components, b);
            };

            //Current angle
            this.initialAngle = new CustomFloatField(this.inspectorUi.Q<TextField>("initialAngle"));
            this.initialAngle.OnValueChanged += (a, b) =>
            {
                var message = new SetManipulationInitialAngleAxis1Message { initialAngle = a };
                SketchAPI.SendMessageToComponents(message, this.Components, b);
            };

            //Enable rotation
            this.enableRotationToggle = new CustomToggleField(this.inspectorUi.Q<Toggle>("enableRotationToggle"));
            this.enableRotationToggle.OnValueChanged += (b) =>
            {
                var message = new SetEnableRotationPlaneContactMessage { enable = b };
                SketchAPI.SendMessageToComponents(message, this.Components, true);

                if (b)
                    EnableRotation();
                else
                    DisableRotation();
            };
            this.rotationFoldout = this.inspectorUi.Q<Foldout>("rotationFoldout");
            this.rotationFoldout.RegisterValueChangedCallback(e =>
            {
                if (!this.enableRotationToggle.Value && e.newValue == true)
                    this.rotationFoldout.SetValueWithoutNotify(false);
            });
            this.rotationFoldout.Q<Toggle>().Children().First().Add(this.inspectorUi.Q<Toggle>("enableRotationToggle"));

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
        }

        private void EnableRotation()
        {
            this.inspectorUi.Q<VisualElement>("propertiesRotation").style.display = DisplayStyle.Flex;
            this.rotationFoldout.SetValueWithoutNotify(true);
            if (this.rotationContainerLeft != null && this.rotationContainerRight != null)
            {
                this.rotationContainerLeft.style.display = DisplayStyle.Flex;
                this.rotationContainerRight.style.display = DisplayStyle.Flex;
            }
        }

        private void DisableRotation()
        {
            this.inspectorUi.Q<VisualElement>("propertiesRotation").style.display = DisplayStyle.None;
            this.rotationFoldout.SetValueWithoutNotify(false);
            if (this.rotationContainerLeft != null && this.rotationContainerRight != null)
            {
                this.rotationContainerLeft.style.display = DisplayStyle.None;
                this.rotationContainerRight.style.display = DisplayStyle.None;
            }
        }

        private readonly List<Vector3> worldMovementCenterValues = new();
        private readonly List<Vector3> translationAxis1Values = new();
        private readonly List<Vector3> worldTranslationAxis1Values = new();
        private readonly List<Vector3> translationAxis2Values = new();
        private readonly List<Vector3> worldTranslationAxis2Values = new();
        private readonly List<Vector2> distanceRange1Values = new();
        private readonly List<Vector2> distanceRange2Values = new();
        private readonly List<InformationOperationPlaneContactMessage> operationValues = new();
        private readonly Dictionary<string, Viewport3DText> operationLabels = new();
        private readonly List<Vector2> angularRangeValues = new();
        private readonly List<bool> enableRotationValues = new();
        private readonly List<float> translationSpeedValues = new();
        private readonly List<float> rotationSpeedValues = new();

        public override void UpdateUI()
        {
            base.UpdateUI();

            this.worldMovementCenterValues.Clear();
            this.translationAxis1Values.Clear();
            this.translationAxis2Values.Clear();
            this.distanceRange1Values.Clear();
            this.distanceRange2Values.Clear();
            this.operationValues.Clear();
            this.worldTranslationAxis1Values.Clear();
            this.worldTranslationAxis2Values.Clear();
            this.angularRangeValues.Clear();
            this.enableRotationValues.Clear();
            this.translationSpeedValues.Clear();
            this.rotationSpeedValues.Clear();

            var initialPositionsValue = new List<Vector2>();
            var initialAngleValues = new List<float>();

            foreach (AbstractComponent component in this.Components)
            {
                var message = component.GetInformation() as InformationManipulationPlaneContactMessage;
                this.worldMovementCenterValues.Add(message.worldMovementCenter);
                this.translationAxis1Values.Add(message.translationAxis1);
                this.translationAxis2Values.Add(message.translationAxis2);
                this.distanceRange1Values.Add(message.distanceRangeAxis1);
                this.distanceRange2Values.Add(message.distanceRangeAxis2);
                initialPositionsValue.Add(new Vector2 { x = message.initialPositionAxis1, y = message.initialPositionAxis2 });
                initialAngleValues.Add(message.initialAngle);
                this.angularRangeValues.Add(message.angularRange);
                this.enableRotationValues.Add(message.enableRotation);
                this.worldTranslationAxis1Values.Add(message.worldTranslationAxis1);
                this.worldTranslationAxis2Values.Add(message.worldTranslationAxis2);
                this.translationSpeedValues.Add(message.translationSpeed);
                this.rotationSpeedValues.Add(message.rotationSpeed);

                foreach (InformationManipulationOperationMessage op in message.operations)
                    if (op is InformationOperationPlaneContactMessage planeOp)
                        this.operationValues.Add(planeOp);
            }

            this.translationAxis1.SetValue(this.translationAxis1Values);
            this.translationAxis2.SetValue(this.translationAxis2Values);
            this.distanceRangeAxis1.SetValue(this.distanceRange1Values);
            this.distanceRangeAxis2.SetValue(this.distanceRange2Values);
            this.initialPositions.SetValue(initialPositionsValue);
            this.enableRotationToggle.SetValue(this.enableRotationValues);
            this.angularRange.SetValue(this.angularRangeValues);
            this.initialAngle.SetValue(initialAngleValues);
            this.rotationSpeed.SetValue(this.rotationSpeedValues);
            this.translationSpeed.SetValue(this.translationSpeedValues);

            if (this.enableRotationToggle.Value)
                EnableRotation();
            else
                DisableRotation();

            if (this.Components.Count == 1)
                DisplayOperationLabels(this.operationValues);
        }
        private void DisplayOperationLabels(List<InformationOperationPlaneContactMessage> operations)
        {
            Vector3 axeCenter = this.worldMovementCenterValues[0];

            Vector3 firstAxe = this.worldTranslationAxis1Values[0];
            Vector3 secondAxe = this.worldTranslationAxis2Values[0];

            foreach (InformationOperationPlaneContactMessage op in operations)
            {
                Viewport3DText label;

                if (this.operationLabels.ContainsKey(op.id))
                {
                    label = this.operationLabels[op.id];
                }
                else
                {
                    var obj = GameObject.Instantiate(Resources.Load("Viewport3DText") as GameObject);
                    obj.transform.SetParent(UIManager.Instance.transform);
                    label = obj.GetComponent<Viewport3DText>();
                    this.operationLabels.Add(op.id, label);
                }

                Vector3 firstCornerOp = axeCenter + firstAxe * op.destinationPositionAxis1.X + secondAxe * op.destinationPositionAxis2.X;
                Vector3 thirdCornerOp = axeCenter + firstAxe * op.destinationPositionAxis1.Y + secondAxe * op.destinationPositionAxis2.Y;
                Vector3 opCenter = (firstCornerOp + thirdCornerOp) / 2;
                Vector3 direction = Vector3.Cross(firstAxe, secondAxe).normalized;
                float size = Mathf.Max(Mathf.Abs(this.distanceRange1Values[0].x - this.distanceRange1Values[0].y), Mathf.Abs(this.distanceRange2Values[0].x - this.distanceRange1Values[0].y));

                label.SetLabel(op.name);
                label.SetPosition(opCenter + direction * 0.001f);
                label.SetTextDirection(-direction, firstAxe);
                label.SetSize(size / 2);
            }

            foreach (string id in this.operationLabels.Keys.ToList())
            {
                if (operations.Find(o => o.id == id) == null)
                {
                    Object.Destroy(this.operationLabels[id]);
                    this.operationLabels.Remove(id);
                }
            }
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        public override void AddOperation()
        {
            var message = new InformationOperationPlaneContactMessage();
            SketchAPI.SendMessageToComponents(message, this.Components, true);
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        /// <param name="operationUI"></param>
        /// <param name="message"></param>
        protected override void BindSpecificOperationUI(VisualElement operationUI, InformationManipulationOperationMessage message)
        {
            if (message is InformationOperationPlaneContactMessage planeContact)
            {
                //Initial position axe1
                var initialPositionAxis1Min = new CustomFloatField(operationUI.Q<TextField>("initialPositionAxis1Min"));
                initialPositionAxis1Min.SetValue(new List<float> { planeContact.initialPositionAxis1.X });
                initialPositionAxis1Min.OnValueChanged += (x, b) =>
                {
                    planeContact.initialPositionAxis1.X = x;
                };

                var initialPositionAxis1Max = new CustomFloatField(operationUI.Q<TextField>("initialPositionAxis1Max"));
                initialPositionAxis1Max.SetValue(new List<float> { planeContact.initialPositionAxis1.Y });
                initialPositionAxis1Max.OnValueChanged += (y, b) =>
                {
                    planeContact.initialPositionAxis1.Y = y;
                };

                //Destination position axe1
                var destinationPositionAxis1Min = new CustomFloatField(operationUI.Q<TextField>("destinationPositionAxis1Min"));
                destinationPositionAxis1Min.SetValue(new List<float> { planeContact.destinationPositionAxis1.X });
                destinationPositionAxis1Min.OnValueChanged += (x, b) =>
                {
                    planeContact.destinationPositionAxis1.X = x;
                };
                var destinationPositionAxis1Max = new CustomFloatField(operationUI.Q<TextField>("destinationPositionAxis1Max"));
                destinationPositionAxis1Max.SetValue(new List<float> { planeContact.destinationPositionAxis1.Y });
                destinationPositionAxis1Max.OnValueChanged += (y, b) =>
                {
                    planeContact.destinationPositionAxis1.Y = y;
                };

                //Initial position axe2
                var initialPositionAxis2Min = new CustomFloatField(operationUI.Q<TextField>("initialPositionAxis2Min"));
                initialPositionAxis2Min.SetValue(new List<float> { planeContact.initialPositionAxis2.X });
                initialPositionAxis2Min.OnValueChanged += (x, b) =>
                {
                    planeContact.initialPositionAxis2.X = x;
                };

                var initialPositionAxis2Max = new CustomFloatField(operationUI.Q<TextField>("initialPositionAxis2Max"));
                initialPositionAxis2Max.SetValue(new List<float> { planeContact.initialPositionAxis2.Y });
                initialPositionAxis2Max.OnValueChanged += (y, b) =>
                {
                    planeContact.initialPositionAxis2.Y = y;
                };

                //Destination position axe2
                var destinationPositionAxis2Min = new CustomFloatField(operationUI.Q<TextField>("destinationPositionAxis2Min"));
                destinationPositionAxis2Min.SetValue(new List<float> { planeContact.destinationPositionAxis2.X });
                destinationPositionAxis2Min.OnValueChanged += (x, b) =>
                {
                    planeContact.destinationPositionAxis2.X = x;
                };
                var destinationPositionAxis2Max = new CustomFloatField(operationUI.Q<TextField>("destinationPositionAxis2Max"));
                destinationPositionAxis2Max.SetValue(new List<float> { planeContact.destinationPositionAxis2.Y });
                destinationPositionAxis2Max.OnValueChanged += (y, b) =>
                {
                    planeContact.destinationPositionAxis2.Y = y;
                };

                //Initial angle
                var initialAngleMin = new CustomFloatField(operationUI.Q<TextField>("initialAngleMin"));
                initialAngleMin.SetValue(new List<float> { planeContact.initialAngle.X });
                initialAngleMin.OnValueChanged += (x, b) =>
                {
                    planeContact.initialAngle.X = x;
                };

                var initialAngleMax = new CustomFloatField(operationUI.Q<TextField>("initialAngleMax"));
                initialAngleMax.SetValue(new List<float> { planeContact.initialAngle.Y });
                initialAngleMax.OnValueChanged += (y, b) =>
                {
                    planeContact.initialAngle.Y = y;
                };

                //Destination angle
                var destinationAngleMin = new CustomFloatField(operationUI.Q<TextField>("destinationAngleMin"));
                destinationAngleMin.SetValue(new List<float> { planeContact.destinationAngle.X });
                destinationAngleMin.OnValueChanged += (x, b) =>
                {
                    planeContact.destinationAngle.X = x;
                };

                var destinationAngleMax = new CustomFloatField(operationUI.Q<TextField>("destinationAngleMax"));
                destinationAngleMax.SetValue(new List<float> { planeContact.destinationAngle.Y });
                destinationAngleMax.OnValueChanged += (y, b) =>
                {
                    planeContact.destinationAngle.Y = y;
                };

                this.rotationContainerLeft = operationUI.Q<VisualElement>("initialAngle");
                this.rotationContainerRight = operationUI.Q<VisualElement>("destinationAngle");

                if (this.enableRotationToggle.Value)
                {
                    this.rotationContainerLeft.style.display = DisplayStyle.Flex;
                    this.rotationContainerRight.style.display = DisplayStyle.Flex;
                }
                else
                {
                    this.rotationContainerLeft.style.display = DisplayStyle.None;
                    this.rotationContainerRight.style.display = DisplayStyle.None;
                }
            }
        }

        public override void Display(VisualElement parent)
        {
            base.Display(parent);
            GizmoDrawer.AddGizmoToDraw(DisplayGizmoAxe);
        }

        public override void Hide()
        {
            base.Hide();
            GizmoDrawer.RemoveGizmoToDraw(DisplayGizmoAxe);

            foreach (KeyValuePair<string, Viewport3DText> entry in this.operationLabels)
            {
                Object.Destroy(entry.Value.gameObject);
            }

            this.operationLabels.Clear();
        }

        private void DisplayGizmoAxe()
        {
            int j = 0;
            foreach (AssetGraphPanel panel in SketchAPI.CurrentItemsSelected)
            {
                Vector3 axeCenter = this.worldMovementCenterValues[j];
                Vector3 firstAxe = this.worldTranslationAxis1Values[j].normalized;
                Vector3 secondAxe = this.worldTranslationAxis2Values[j].normalized;
                Vector2 firstAxeRange = this.distanceRange1Values[j];
                Vector2 secondAxeRange = this.distanceRange2Values[j];

                Vector3 firstCorner = axeCenter + firstAxe * firstAxeRange.x + secondAxe * secondAxeRange.x;
                Vector3 secondCorner = axeCenter + firstAxe * firstAxeRange.x + secondAxe * secondAxeRange.y;
                Vector3 thirdCorner = axeCenter + firstAxe * firstAxeRange.y + secondAxe * secondAxeRange.y;
                Vector3 fourthCorner = axeCenter + firstAxe * firstAxeRange.y + secondAxe * secondAxeRange.x;

                DotLineGizmo.DisplayLine(firstCorner, secondCorner);
                DotLineGizmo.DisplayLine(secondCorner, thirdCorner);
                DotLineGizmo.DisplayLine(thirdCorner, fourthCorner);
                DotLineGizmo.DisplayLine(fourthCorner, firstCorner);

                foreach (InformationOperationPlaneContactMessage op in this.operationValues)
                {
                    var c = new Color((float)Random.Range(0, 255) / 255, (float)Random.Range(0, 255) / 255, (float)Random.Range(0, 255) / 255);

                    Vector3 firstCornerOp = axeCenter + firstAxe * op.destinationPositionAxis1.X + secondAxe * op.destinationPositionAxis2.X;
                    Vector3 secondCornerOp = axeCenter + firstAxe * op.destinationPositionAxis1.X + secondAxe * op.destinationPositionAxis2.Y;
                    Vector3 thirdCornerOp = axeCenter + firstAxe * op.destinationPositionAxis1.Y + secondAxe * op.destinationPositionAxis2.Y;
                    Vector3 fourthCornerOp = axeCenter + firstAxe * op.destinationPositionAxis1.Y + secondAxe * op.destinationPositionAxis2.X;

                    DotLineGizmo.DisplayLine(firstCornerOp, secondCornerOp);
                    DotLineGizmo.DisplayLine(secondCornerOp, thirdCornerOp);
                    DotLineGizmo.DisplayLine(thirdCornerOp, fourthCornerOp);
                    DotLineGizmo.DisplayLine(fourthCornerOp, firstCornerOp);
                }

                float range = Mathf.Abs(this.angularRangeValues[j].y - this.angularRangeValues[j].x);
                var rotationAxe = Vector3.Cross(firstAxe, secondAxe);
                if (this.enableRotationValues[j])
                    CircleGizmo.Draw(panel.transform.position, .05f, (int)(30 * this.angularRangeValues[j].magnitude / 360), firstAxe, rotationAxe, GizmoDrawer.DefaultMaterial, range, true, 1);

                j++;
            }
        }

        #endregion
    }
}