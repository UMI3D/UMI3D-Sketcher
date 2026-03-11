using DigitalTwinMaker.Inspector;
using DigitalTwinMaker.Scene;
using DigitalTwinMaker.UI;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;

namespace DigitalTwinMaker.ComponentInspector
{
    public abstract class ComponentAbstractManipulationInspector : AbstractModifierInspector
    {
        #region Static fields

        public const string RotationModeWristTwist = "Wrist twist";

        public const string RotationModeHandMove = "Hand move";

        #endregion

        #region Fields

        public const string manipulationConnectorId = "_ManipulationLibraryConnector_";

        private CustomTextField nameInput;

        private CustomVector3Field interactionBoxPosition;

        private CustomFloatField interactionBoxRadius;

        private Button addOperation;

        /// <summary>
        /// Tree asset which will be used to display an operation within the operation maker pop up.
        /// </summary>
        protected VisualTreeAsset operationTreeAsset;

        /// <summary>
        /// Tree asste which will be used to display an operation in the inspector.
        /// </summary>
        protected VisualTreeAsset operationEntry;

        /// <summary>
        /// Where all <see cref="operationTreeAsset"/> will be instanciated.
        /// </summary>
        protected Foldout operationContainer;

        /// <summary>
        /// If true, only one operation can be added.
        /// </summary>
        public bool limitOneOperation = false;



        #endregion

        #region AbstractModifierInspector

        public ComponentAbstractManipulationInspector(string label, string type, List<AbstractComponent> components) : base(label, type, components)
        {
            type = type.Split('.').Last();
            operationTreeAsset = ComponentInspectorManager.Instance.FindComponentsUI(type + "OperationDisplayer").inspectorUI;
            Debug.Assert(operationTreeAsset != null, type + "OperationDisplayer does not exist in the UIResourceManager");
            operationEntry = ComponentInspectorManager.Instance.FindComponentsUI("ComponentAbstractManipulationInspectorOperationEntry").inspectorUI;
            Debug.Assert(operationEntry != null, type + "OperationEntry does not exist in the UIResourceManager");
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        public override void BindUI()
        {
            // Manipulation Name
            nameInput = new CustomTextField(this.inspectorUi.Q<TextField>("nameInput"));
            nameInput.OnValueChanged += (value, b) =>
            {
                var message = new SetNameManipulationMessage { name = value };
                SketchAPI.SendMessageToComponents(message, Components, b);
            };

            //Interaction zone
            interactionBoxPosition = new CustomVector3Field(" Position", this.inspectorUi.Q<VisualElement>("interactionBoxPosition"));
            interactionBoxPosition.SetDOF(Vector3.one);
            interactionBoxPosition.OnXChanged += (x, b) =>
            {
                var message = new SetInteractionSpherePositionXManipulationMessage { positionX = x };
                SketchAPI.SendMessageToComponents(message, Components, b);
            };
            interactionBoxPosition.OnYChanged += (y, b) =>
            {
                var message = new SetInteractionSpherePositionYManipulationMessage { positionY = y };
                SketchAPI.SendMessageToComponents(message, Components, b);
            };
            interactionBoxPosition.OnZChanged += (z, b) =>
            {
                var message = new SetInteractionSpherePositionZManipulationMessage { positionZ = z };
                SketchAPI.SendMessageToComponents(message, Components, b);
            };

            interactionBoxRadius = new CustomFloatField(this.inspectorUi.Q<TextField>("interactionBoxRadius"));
            interactionBoxRadius.OnValueChanged += (v, b) =>
            {
                var message = new SetInteractionSphereRadiusManipulationMessage { radius = v };
                SketchAPI.SendMessageToComponents(message, Components, b);
            };

            addOperation = this.inspectorUi.Q<Button>("addOperation");

            //Operation container
            operationContainer = this.inspectorUi.Q<Foldout>("operationContainer");
            operationContainer.Q<Toggle>().Children().First().Add(addOperation);

            //Add operation         
            addOperation.clickable.clicked += () =>
            {
                AddOperation();
                operationContainer.value = true;
            };

            // Remove
            inspectorUi.Q<Button>("remove").clickable.clicked += () =>
            {
                UIManager.Instance.OpenDeleteComponentPopUp(Components[0], label);
            };
        }

        private readonly List<Vector3> interactionBoxPositions = new List<Vector3>();
        private readonly List<float> interactionRadius = new List<float>();
        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        public override void UpdateUI()
        {
            bool multiSelection = Components.Count > 1;

            var nameValues = new List<string>();
            interactionBoxPositions.Clear();
            interactionRadius.Clear();
            var operationValues = new List<List<InformationManipulationOperationMessage>>();

            operationContainer.Clear();

            foreach (AbstractComponent component in Components)
            {
                var message = component.GetInformation() as InformationManipulationMessage;

                nameValues.Add(message.name);
                interactionBoxPositions.Add(message.interactionSpherePosition);
                interactionRadius.Add(message.interactionSphereRadius);
                operationValues.Add(message.operations);
            }

            // Update inputs
            nameInput.SetValue(nameValues);
            interactionBoxPosition.SetValue(interactionBoxPositions);
            interactionBoxRadius.SetValue(interactionRadius);

            if (multiSelection)
            {
                this.inspectorUi.Q<Foldout>("operationContainer").style.display = DisplayStyle.None;
                this.inspectorUi.Q<VisualElement>("operationNotMultiEditable").style.display = DisplayStyle.Flex;
            }
            else
            {
                this.inspectorUi.Q<Foldout>("operationContainer").style.display = DisplayStyle.Flex;
                this.inspectorUi.Q<VisualElement>("operationNotMultiEditable").style.display = DisplayStyle.None;
                DisplayOperations(operationValues);

                if (limitOneOperation)
                {
                    List<InformationManipulationOperationMessage> operations = operationValues[0];
                    if (operations.Count >= 1)
                        addOperation.style.display = DisplayStyle.None;
                    else
                        addOperation.style.display = DisplayStyle.Flex;
                }
            }
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        public override void Display(VisualElement parent)
        {
            base.Display(parent);
            GizmoDrawer.AddGizmoToDraw(DisplayGizmo);
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        public override void Hide()
        {
            base.Hide();
            GizmoDrawer.RemoveGizmoToDraw(DisplayGizmo);
        }

        protected Color gizmoColor = new Color(0, 85f / 255, 213f / 255);

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        public virtual void DisplayGizmo()
        {
            int j = 0;
            foreach (AssetGraphPanel panel in SketchAPI.CurrentItemsSelected)
            {
                Vector3 center = panel.transform.position + panel.transform.TransformDirection(interactionBoxPositions[j]);
                CircleGizmo.Draw(center, interactionRadius[j], 30, panel.transform.forward, panel.transform.up, gizmoColor);
                CircleGizmo.Draw(center, interactionRadius[j], 30, panel.transform.up, panel.transform.forward, gizmoColor);
                CircleGizmo.Draw(center, interactionRadius[j], 30, panel.transform.up, panel.transform.right, gizmoColor);
                CrossGizmo.Draw3D(center, interactionRadius[j] / 8, GizmoDrawer.SecondMaterial, panel.transform.right + panel.transform.up, panel.transform.forward + panel.transform.right);
                j++;
            }
        }

        #endregion

        #region Methods

        /// <summary>
        /// Asks the PlayAPI to add a new operation.
        /// </summary>
        public abstract void AddOperation();

        /// <summary>
        /// Display operations from a list of messages. Operations do not support multi edition.
        /// </summary>
        /// <param name="msg"></param>
        public virtual void DisplayOperations(List<List<InformationManipulationOperationMessage>> messageValues)
        {
            if (messageValues.Count > 1)
            {
            }
            else
            {
                List<InformationManipulationOperationMessage> operations = messageValues[0];

                foreach (InformationManipulationOperationMessage op in operations)
                {
                    TemplateContainer operationUI = operationTreeAsset.CloneTree();
                    BindOperationUI(operationUI, op);

                    VisualElement entry = operationEntry.CloneTree();
                    Button editOperation = entry.Q<Button>("editOperation");
                    editOperation.userData = op;
                    entry.Q<Label>().text = string.IsNullOrEmpty(op.name) ? "New operation" : op.name;
                    editOperation.clickable.clicked += () =>
                    {
                        UIManager.Instance.operationMakerPopUp.OpenAndSetUpPopUp(this, editOperation.userData as InformationManipulationOperationMessage, operationUI);
                    };
                    entry.Q<Button>("removeOperation").clickable.clicked += () => SketchAPI.SendMessageToComponents(new RemoveManipulationOperationMessage { operationId = op.id }, Components, true);
                    operationContainer.Add(entry);
                }
            }
        }

        /// <summary>
        /// Binds common operation UI.
        /// </summary>
        /// <param name="operationUI"></param>
        /// <param name="message"></param>
        protected void BindOperationUI(VisualElement operationUI, InformationManipulationOperationMessage message)
        {
            var operationName = new CustomTextField(operationUI.Q<TextField>("operationName"));
            operationName.SetValue(message.name);
            operationName.OnValueChanged += (v, b) =>
            {
                message.name = v;
            };

            var displayName = new CustomTextField(operationUI.Q<TextField>("operationLabel"));
            displayName.SetValue(message.displayName);
            displayName.OnValueChanged += (v, b) =>
            {
                message.displayName = v;
            };

            var validationTime = new CustomFloatField(operationUI.Q<TextField>("validationTime"));
            validationTime.SetValue(new List<float> { message.validationTime });
            validationTime.OnValueChanged += (f, b) =>
            {
                message.validationTime = f;
            };

            VisualElement initialConditionTypeElt = operationUI.Q<VisualElement>("initialConditionType");
            if (initialConditionTypeElt != null)
            {
                var initialConditionType = new CustomDropdownMenu<OperationRangeConditionType>("", initialConditionTypeElt);
                initialConditionType.SetValue(message.initialConditionType);
                initialConditionType.OnValueChanged += (v) =>
                {
                    message.initialConditionType = v;
                };
            }

            VisualElement destinationConditionTypeElt = operationUI.Q<VisualElement>("destinationConditionType");
            if (destinationConditionTypeElt != null)
            {
                var destinationConditionType = new CustomDropdownMenu<OperationRangeConditionType>("", destinationConditionTypeElt);
                destinationConditionType.SetValue(message.destinationConditionType);
                destinationConditionType.OnValueChanged += (v) =>
                {
                    message.destinationConditionType = v;
                };
            }


            BindSpecificOperationUI(operationUI, message);
        }

        /// <summary>
        /// Binds specific operation UI to InformationManipulationOperationMessage specific data.
        /// </summary>
        /// <param name="operationUI"></param>
        /// <param name="message"></param>
        protected abstract void BindSpecificOperationUI(VisualElement operationUI, InformationManipulationOperationMessage message);

        /// <summary>
        /// Once an operation was updated in the operation maker toolbox, send these updates to the PlayAPI.
        /// </summary>
        public void SendOperationData(InformationManipulationOperationMessage message)
        {
            SketchAPI.SendMessageToComponents(message, Components, true);
        }

        /// <summary>
        /// If an operation edition is cancel, tells it to the API to send again information before modification 
        /// </summary>
        public void SendCancelEditionOperationData()
        {
            SketchAPI.SendMessageToComponents(new OperationEditionCancel(), Components, true);
        }

        #endregion
    }
}