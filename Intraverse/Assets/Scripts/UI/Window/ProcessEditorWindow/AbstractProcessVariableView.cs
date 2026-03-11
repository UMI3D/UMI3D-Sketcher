
using DigitalTwinMaker.UI;
using dtm.process.variable;
using UnityEngine.UIElements;

namespace dtm.process.view
{
    public abstract class AbstractProcessVariableView
    {
        public ulong Id { get; private set; }

        public VisualElement element;
        private TextField variableNameField;

        public AbstractProcessVariableView(ProcessVariableInformation information, VisualTreeAsset assetEntry)
        {
            Id = System.Convert.ToUInt64(information.id);

            element = assetEntry.Instantiate();

            BindElement();

            SetParameterFromInformation(information);
        }

        /// <summary>
        /// Binds all inputs to be able to edit the data.
        /// </summary>
        public virtual void BindElement()
        {
            variableNameField = element.Q<TextField>("variable-name-field");
            variableNameField.RegisterCallback<FocusOutEvent>(e =>
            {
                SketchAPI.EditProcessVariable(Id, new SetProcessVariableName { name = variableNameField.value });
            });

            Button scoreDeleteBtn = element.Q<Button>("variable-delete-btn");
            scoreDeleteBtn.clickable.clicked += () =>
            {
                SketchAPI.DeleteProcessVariable(Id);
            };
        }

        /// <summary>
        /// Updates UI with data received from the PlayAPI.
        /// </summary>
        /// <param name="information"></param>
        public virtual void SetParameterFromInformation(ProcessVariableInformation information)
        {
            variableNameField.SetValueWithoutNotify(information.name);
        }
    }
}
