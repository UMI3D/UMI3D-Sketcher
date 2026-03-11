using DigitalTwinMaker.Inspector;
using DigitalTwinMaker.UI;
using dtm.graph;
using dtm.graphview;
using dtm.process.nodes;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using static dtm.graph.AbstractGraphNode;

namespace dtm.process.view.nodes
{
    public class OperationNodeView : AbstractProcessNodeView, IEditableInInspector
    {
        #region Fields

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        public VisualTreeAsset InspectorTreeAsset { get; set; }

        public OperationPortType ConditionType { get; private set; }

        public string operationName = string.Empty;

        /// <summary>
        /// Label to display <see cref="ConditionType"/>.
        /// </summary>
        private Label importPortTypeLabel;
        private Label operationNameLabel;
        private VisualElement errorNotif, validatedNotif;
        private VisualElement choosePortTypeContainer;
        private VisualElement chooseInputScreenContainer;
        private float impactOnProgress = 0.0f;

        #endregion

        #region Methods

        public OperationNodeView(GraphView graph, AbstractGraphNodeInformation information) : base(graph, information)
        {
            if (information is OperationNodeInformation operationInformation)
            {
                SetParametersFromInformation(information);
            }
            else
            {
                throw new WrongInformationReceivedToCreateNodeException(typeof(AchievementNode), information.GetType());
            }
        }

        public void BindInspectorElementToData(VisualElement inspectorElement)
        {
            var impactOnProgressField = new CustomFloatField(inspectorElement.Q<TextField>("impact-on-progress-textfield"));
            impactOnProgressField.SetValue(impactOnProgress);
            impactOnProgressField.OnValueChanged += (v, addUndo) => SketchAPI.SendMessageToProcessNode(this.graph.Id, this.Id, new SetOperationImpactOnProgressMessage { impactOnProgress = v });
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        /// <param name="information"></param>
        public override void SetParametersFromInformation(AbstractGraphNodeInformation information)
        {
            if (information is OperationNodeInformation operationInformation)
            {
                this.operationName = operationInformation.operationName;
                this.operationNameLabel.text = this.operationName;
                this.impactOnProgress = operationInformation.impactOnProgress;

                SetConditionType(operationInformation.conditionType);
            }
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        protected override void InitViewAndParameters(AbstractGraphNodeInformation information)
        {
            inputPorts = new List<NodePortView> { new NodePortView(0, this, element.Q<VisualElement>("port-input"), NodePortType.Input) };

            outputPorts = new List<NodePortView> { new NodePortView(0, this, element.Q<VisualElement>("port-output"), NodePortType.Output) };

            choosePortTypeContainer = element.Q<VisualElement>("choose-port-type-container");

            VisualElement inportPortTypeContainer = element.Q<VisualElement>("import-port-type-container");
            inportPortTypeContainer.RegisterCallback<MouseDownEvent>(e =>
            {
                if (!SketchAPI.isUMI3DServerLaunched)
                {
                    if (chooseInputScreenContainer.resolvedStyle.display == DisplayStyle.Flex)
                        CloseChooseInputConditionMenu();
                    else
                    {
                        DisplayChooseInputConditionMenu(inportPortTypeContainer);
                        element.BringToFront();
                    }
                }
                e.StopPropagation();
            });
            importPortTypeLabel = inportPortTypeContainer.Q<Label>();

            Button chooseOrPortType = element.Q<Button>("choose-or-port-type");
            chooseOrPortType.clickable.clicked += () =>
            {
                CloseChooseInputConditionMenu();
                if (ConditionType != OperationPortType.Or)
                    SketchAPI.SendMessageToProcessNode(this.graph.Id, this.Id, new SetOperationConditionTypeMessage { inputPortType = OperationPortType.Or });
            };

            Button chooseAndPortType = element.Q<Button>("choose-and-port-type");
            chooseAndPortType.clickable.clicked += () =>
            {
                CloseChooseInputConditionMenu();
                if (ConditionType != OperationPortType.And)
                    SketchAPI.SendMessageToProcessNode(this.graph.Id, this.Id, new SetOperationConditionTypeMessage { inputPortType = OperationPortType.And });
            };

            Button chooseNonePortType = element.Q<Button>("choose-none-port-type");
            chooseNonePortType.clickable.clicked += () =>
            {
                CloseChooseInputConditionMenu();
                if (ConditionType != OperationPortType.None)
                    SketchAPI.SendMessageToProcessNode(this.graph.Id, this.Id, new SetOperationConditionTypeMessage { inputPortType = OperationPortType.None });
            };

            Button chooseXorPortType = element.Q<Button>("choose-xor-port-type");
            chooseXorPortType.clickable.clicked += () =>
            {
                CloseChooseInputConditionMenu();
                if (ConditionType != OperationPortType.Or)
                    SketchAPI.SendMessageToProcessNode(this.graph.Id, this.Id, new SetOperationConditionTypeMessage { inputPortType = OperationPortType.Xor });
            };


            operationNameLabel = element.Q<Label>("operation-name-label");
            operationNameLabel.text = operationName;

            this.errorNotif = element.Q<VisualElement>("error-notif");
            this.errorNotif.Hide();
            this.validatedNotif = element.Q<VisualElement>("validated-notif");
            this.validatedNotif.Hide();

            this.chooseInputScreenContainer = element.Q<VisualElement>("choose-input-screen-container");
            this.chooseInputScreenContainer.RegisterCallback<MouseDownEvent>(e => CloseChooseInputConditionMenu());
            CloseChooseInputConditionMenu();
        }

        /// <summary>
        /// Displays the menu wich enables to modify <see cref="ConditionType"/>.
        /// </summary>
        /// <param name="inportPortTypeContainer"></param>
        private void DisplayChooseInputConditionMenu(VisualElement inportPortTypeContainer)
        {
            float zoom = ProcessEditorWindow.Instance.Zoom;
            var offset = new Vector2(0, (int)(inportPortTypeContainer.layout.height / 2 - 125));

            chooseInputScreenContainer.Display();
            Vector2 position = inportPortTypeContainer.ChangeCoordinatesTo(ProcessEditorWindow.Instance.window, offset);
            choosePortTypeContainer.SetPosition(position);
            choosePortTypeContainer.transform.scale = Vector3.one * zoom;

            ProcessEditorWindow.Instance.document.rootVisualElement.Add(chooseInputScreenContainer);

            ProcessEditorWindow.Instance.StartCoroutine(RectifyInputPosition(choosePortTypeContainer.Q<VisualElement>("fake-input")));
        }

        /// <summary>
        /// Rectifies the position of choosePortTypeContainer VisualElement if a zoom different from 1 is applyed to the viewport.
        /// </summary>
        /// <param name="fakeInput"></param>
        /// <returns></returns>
        private System.Collections.IEnumerator RectifyInputPosition(VisualElement fakeInput)
        {
            VisualElement fromNode = element.Q<VisualElement>("import-port-type-container");
            yield return null;
            float offset = fromNode.worldBound.position.y - fakeInput.worldBound.position.y;
            choosePortTypeContainer.style.top = choosePortTypeContainer.resolvedStyle.top + offset;
        }

        /// <summary>
        /// Closes the menu opened by <see cref="DisplayChooseInputConditionMenu"/>.
        /// </summary>
        private void CloseChooseInputConditionMenu()
        {
            chooseInputScreenContainer.Hide();
            element.Add(chooseInputScreenContainer);
        }

        /// <summary>
        /// Sets <see cref="ConditionType"/> (view data and UI).
        /// </summary>
        /// <param name="type"></param>
        private void SetConditionType(OperationPortType type)
        {
            ConditionType = type;
            switch (type)
            {
                case OperationPortType.None:
                    importPortTypeLabel.text = "";
                    break;
                case OperationPortType.And:
                    importPortTypeLabel.text = "AND";
                    break;
                case OperationPortType.Or:
                    importPortTypeLabel.text = "OR";
                    break;
                case OperationPortType.Xor:
                    importPortTypeLabel.text = "XOR";
                    break;
                default:
                    break;
            }
        }

        #region Notif

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        /// <param name="notification"></param>
        public override void ReceiveNotification(ProcessNodeNotification notification)
        {
            switch (notification)
            {
                case HideNotifOperationNodeNotification hideNotif:
                    HideNotif();
                    break;
                case ShowErrorNotifOperationNodeNotification showErrorNotif:
                    HideNotif();
                    ShowErrorNotif();
                    break;
                case ShowValidatedNotifOperationNodeNotification showValidate:
                    HideNotif();
                    ShowValidatedNotif();
                    break;
                default:
                    break;
            }
        }

        /// <summary>
        /// Displays a validation notif.
        /// </summary>
        public void ShowValidatedNotif()
        {
            validatedNotif.Display();
            errorNotif.Hide();
        }

        /// <summary>
        /// Displays an error notif.
        /// </summary>
        public void ShowErrorNotif()
        {
            errorNotif.Display();
            validatedNotif.Hide();
        }

        /// <summary>
        /// Hides all notications possibily currently displayed.
        /// </summary>
        public void HideNotif()
        {
            errorNotif.Hide();
            validatedNotif.Hide();
        }

        /// <summary>
        /// Returns the name of the associated Operation.
        /// </summary>
        /// <returns></returns>
        public string GetOperationName()
        {
            return operationName;
        }

        #endregion

        #endregion
    }
}
