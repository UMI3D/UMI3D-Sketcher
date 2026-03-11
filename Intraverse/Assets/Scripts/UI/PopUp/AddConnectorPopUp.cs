using DigitalTwinMaker.Connector;
using DigitalTwinMaker.UI;
using System.Linq;
using UnityEngine.UIElements;

namespace DigitalTwinMaker.PopUp
{
    public class AddConnectorPopUp : AbstractPopUp
    {
        private CustomDropdownMenu<ConnectorCreator> typeInput;
        private VisualElement ContextualField;
        private IOrderedEnumerable<(string type, string label, ConnectorCreateFieldInspector creator)> connectors;

        public bool canAddConnector = true;

        public AddConnectorPopUp(VisualElement popUp) : base(popUp)
        {
            BindUI();
        }

        private class ConnectorCreator : System.IComparable
        {
            public string type;
            public Connector.ConnectorCreateFieldInspector connectorCreate;

            public ConnectorCreator(string type, ConnectorCreateFieldInspector connectorCreate)
            {
                this.type = type;
                this.connectorCreate = connectorCreate;
            }

            public int CompareTo(object obj)
            {
                return this.type.CompareTo(obj);
            }
        }

        private void BindUI()
        {
            //Inputs of the popup
            //ContextualField

            this.typeInput = new CustomDropdownMenu<ConnectorCreator>(
                this.popUp.Q<Label>("currentConnectorTypeChoiceLabel"),
                this.popUp.Q<Button>("connectorTypeOpenBtn"));

            this.ContextualField = this.popUp.Q<VisualElement>("ContextualField");

            this.typeInput.OnValueChanged += (value) =>
            {
                this.ContextualField.Clear();
                VisualElement inspector = value?.connectorCreate?.GetInspector();
                if (inspector != null)
                {
                    this.ContextualField.Add(inspector);
                    inspector.StretchToParentWidth_Working();
                }
            };

            SketchAPI.onConnectorTypeModified.AddListener(InitConnectorList);
            InitConnectorList();

            //Button to open the popup

            //Close Button
            Button addAssetsLibraryPopUpClose = this.popUp.Q<Button>("closeAddAssetsLibraryPopUp");
            addAssetsLibraryPopUpClose.clickable.clicked += () =>
            {
                ClosePopUp();
            };

            //Cancel Button
            Button addAssetsLibraryPopUpCancel = this.popUp.Q<Button>("addAssetsLibraryCancel");
            addAssetsLibraryPopUpCancel.clickable.clicked += () =>
            {
                ClosePopUp();
            };

            //Clear Button
            Button addAssetsLibraryPopUpClear = this.popUp.Q<Button>("addAssetsLibraryClear");
            addAssetsLibraryPopUpClear.clickable.clicked += DisplaySpecialField;

            // Add Button
            Button addAssetsLibraryPopUpAdd = this.popUp.Q<Button>("addAssetsLibraryAdd");
            addAssetsLibraryPopUpAdd.clickable.clicked += () =>
            {
                ValidatePopUp();
            };
        }

        private void InitConnectorList()
        {
            this.connectors = SketchAPI.GetConnectors().OrderBy(connector => connector.label);
            this.typeInput.ClearChoices();
            foreach ((string type, string label, ConnectorCreateFieldInspector creator) in this.connectors)
            {
                this.typeInput.AddChoice(label, new ConnectorCreator(type, creator));
            }

            this.ContextualField.Clear();
            VisualElement first = this.connectors.FirstOrDefault().creator?.GetInspector();
            if (first != null)
            {
                this.ContextualField.Add(first);
                first.StretchToParentWidth_Working();
            }
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        public override void ValidatePopUp()
        {
            ConnectorCreator newConnectorType = this.typeInput.Value;
            _ = this.typeInput.ValueLabel;
            (bool, IConnectorCreationInfo)? info = newConnectorType?.connectorCreate?.GetInfo(out _);
            if (info.HasValue)
            {
                if (!info.Value.Item1)
                    return;
                else
                    SketchAPI.CreateConnector(newConnectorType.type, newConnectorType.type, "", info.Value.Item2);
            }
            else
                SketchAPI.CreateConnector(newConnectorType.type, newConnectorType.type);

            ClosePopUp();
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        public override void ClosePopUp()
        {
            base.ClosePopUp();
            this.canAddConnector = true;
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        public override void OpenPopUp()
        {
            if (this.canAddConnector)
            {
                base.OpenPopUp();

                this.canAddConnector = false;

                DisplaySpecialField();
            }
        }

        /// <summary>
        /// Displays the current inspector associated to <see cref="typeInput.value"/>.
        /// </summary>
        private void DisplaySpecialField()
        {
            ConnectorCreateFieldInspector input = this.typeInput.Value?.connectorCreate;
            if (input != null)
            {
                input.Clear();
                this.ContextualField.Clear();
                VisualElement inspector = input.GetInspector();
                if (inspector != null)
                {
                    this.ContextualField.Add(inspector);
                    inspector.StretchToParentWidth_Working();
                }
            }
        }
    }
}

