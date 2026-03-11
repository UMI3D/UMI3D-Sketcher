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
                return type.CompareTo(obj);
            }
        }

        private void BindUI()
        {
            //Inputs of the popup
            //ContextualField

            typeInput = new CustomDropdownMenu<ConnectorCreator>(
                popUp.Q<Label>("currentConnectorTypeChoiceLabel"),
                popUp.Q<Button>("connectorTypeOpenBtn"));

            ContextualField = popUp.Q<VisualElement>("ContextualField");


            typeInput.OnValueChanged += (value) =>
            {
                ContextualField.Clear();
                VisualElement inspector = value?.connectorCreate?.GetInspector();
                if (inspector != null)
                {
                    ContextualField.Add(inspector);
                    inspector.StretchToParentWidth_Working();
                }
            };

            SketchAPI.onConnectorTypeModified.AddListener(InitConnectorList);
            InitConnectorList();

            //Button to open the popup


            //Close Button
            Button addAssetsLibraryPopUpClose = popUp.Q<Button>("closeAddAssetsLibraryPopUp");
            addAssetsLibraryPopUpClose.clickable.clicked += () =>
            {
                ClosePopUp();
            };

            //Cancel Button
            Button addAssetsLibraryPopUpCancel = popUp.Q<Button>("addAssetsLibraryCancel");
            addAssetsLibraryPopUpCancel.clickable.clicked += () =>
            {
                ClosePopUp();
            };

            //Clear Button
            Button addAssetsLibraryPopUpClear = popUp.Q<Button>("addAssetsLibraryClear");
            addAssetsLibraryPopUpClear.clickable.clicked += DisplaySpecialField;

            // Add Button
            Button addAssetsLibraryPopUpAdd = popUp.Q<Button>("addAssetsLibraryAdd");
            addAssetsLibraryPopUpAdd.clickable.clicked += () =>
            {
                ValidatePopUp();
            };
        }

        private void InitConnectorList()
        {
            connectors = SketchAPI.GetConnectors().OrderBy(connector => connector.label);
            typeInput.ClearChoices();
            foreach ((string type, string label, ConnectorCreateFieldInspector creator) entry in connectors)
            {
                typeInput.AddChoice(entry.label, new ConnectorCreator(entry.type, entry.creator));
            }

            ContextualField.Clear();
            VisualElement first = connectors.FirstOrDefault().creator?.GetInspector();
            if (first != null)
            {
                ContextualField.Add(first);
                first.StretchToParentWidth_Working();
            }
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        public override void ValidatePopUp()
        {
            ConnectorCreator newConnectorType = typeInput.Value;
            string newConnectorLabel = typeInput.ValueLabel;

            (bool, IConnectorCreationInfo)? info = newConnectorType?.connectorCreate?.GetInfo(out string error);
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
            canAddConnector = true;
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        public override void OpenPopUp()
        {
            if (canAddConnector)
            {
                base.OpenPopUp();

                canAddConnector = false;

                DisplaySpecialField();
            }
        }

        /// <summary>
        /// Displays the current inspector associated to <see cref="typeInput.value"/>.
        /// </summary>
        private void DisplaySpecialField()
        {
            ConnectorCreateFieldInspector input = typeInput.Value?.connectorCreate;
            if (input != null)
            {
                input.Clear();
                ContextualField.Clear();
                VisualElement inspector = input.GetInspector();
                if (inspector != null)
                {
                    ContextualField.Add(inspector);
                    inspector.StretchToParentWidth_Working();
                }
            }
        }
    }
}

