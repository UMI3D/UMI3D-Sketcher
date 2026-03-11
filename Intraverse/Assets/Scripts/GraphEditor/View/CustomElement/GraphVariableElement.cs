#if UNITY_REFERENCES
using Intraverse.Common.GenericUIElement;
#endif
using Intraverse.Common.Serialization;
using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Common.Interface;
using Intraverse.GraphEditor.Common.Model;
using Intraverse.GraphEditor.View.Manipulator;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine.UIElements;

namespace Intraverse.GraphEditor.View.CustomElement
{
    /// <summary>
    /// Represents a <see cref="GraphVariable"/>
    /// </summary>
    public class GraphVariableElement : BaseGraphVariableElement, IGraphEntityView
    {
        #region Fields

        private GraphVariable variableModel;

        protected VisualElement inputContainer;
        protected VisualElement input;

        public ulong Id => this.variableModel.Id;

        public ulong graphId;

        private Label addGetter, addSetter;

        private Toggle isLaunchParameter;

        #endregion

        #region Methods

        protected override void Init(object data)
        {
            if (data is not (ulong graphId, GraphVariable variableModel))
                return;

            this.graphId = graphId;
            this.variableModel = variableModel;
        }

        public GraphVariableElement(ulong graphId, GraphVariable variableModel, IGraphWindow window)
            : base(window, (graphId, variableModel))
        {
            if (graphId == 0)
            {
                Insert(this.childCount - 2, this.isLaunchParameter);
                this.isLaunchParameter.RegisterValueChangedCallback(SetIsLaunchParameter);
            }
        }

        protected override void SetName(FocusOutEvent e)
        {
            GraphVariable data = new(this.variableModel)
            {
                Name = this.nameField.value
            };

            Common.GraphEditor.controller.SetVariable(this.graphId, data);
        }

        protected override void SetType(ChangeEvent<string> e)
        {
            GraphVariable data = new(this.variableModel);
            if (choices.ContainsKey(e.newValue))
            {

                if (this.isListField.value)
                {
                    System.Collections.IList list = GraphObjectConverter.CreateListFromType(Type.GetType(choices[e.newValue].type));
                    data.Type = list.GetType().AssemblyQualifiedName;
                    data.Data = ObjectSerializer.Serialize(list);
                }
                else
                {
                    data.Type = choices[e.newValue].type;
                    data.Data = choices[e.newValue].defaultValue;
                }

                data.Filter = choices[e.newValue].filter;
            }

            (GraphVariable _, GraphVariable newVar) = Common.GraphEditor.controller.SetVariable(this.graphId, data);
            if (newVar == null)
                SetData(this.variableModel);
        }

        protected override void SetIsList(ChangeEvent<bool> e)
        {
            GraphVariable data = new(this.variableModel);

            if (e.newValue)
            {
                System.Collections.IList list = GraphObjectConverter.CreateListFromType(Type.GetType(this.variableModel.Type));
                data.Type = list.GetType().AssemblyQualifiedName;
                data.Data = ObjectSerializer.Serialize(list);
            }
            else
            {
                Type type = Type.GetType(this.variableModel.Type).GetGenericArguments()[0];
                data.Type = type.AssemblyQualifiedName;
                data.Data = ObjectSerializer.Serialize(type.IsValueType ? Activator.CreateInstance(type) : null);
            }

            Common.GraphEditor.controller.SetVariable(this.graphId, data);
        }

        protected override void SetupAdditionalButton(VisualElement actionButtons)
        {
            this.addGetter = new() { text = "Getter", name = "graph-variable__action-button__add-get" };
            this.addGetter.AddToClassList("unity-button");
            this.addGetter.AddToClassList("graph-variable__action-button__btn");
            actionButtons.Add(this.addGetter);

            if (this.variableModel.GraphVariableType != GraphVariableType.Output)
            {
                this.addGetter.AddManipulator(new TooltipManipulator(this.window.WindowElement)
                { Tooltip = "Drag and drop to create a getter node for this variable" });

                this.addGetter.AddManipulator(new GraphVariableManipulator((this.graphId, this.variableModel.Id), false, this.window));
            }
            else
            {
                this.addGetter.style.visibility = Visibility.Hidden;
            }

            this.addSetter = new() { text = "Setter", name = "graph-variable__action-button__add-set" };
            this.addSetter.AddToClassList("unity-button");
            this.addSetter.AddToClassList("graph-variable__action-button__btn");
            actionButtons.Add(this.addSetter);

            if (this.variableModel.GraphVariableType != GraphVariableType.Input)
            {
                this.addSetter.AddManipulator(new TooltipManipulator(this.window.WindowElement)
                { Tooltip = "Drag and drop to create a setter node for this variable" });

                this.addSetter.AddManipulator(new GraphVariableManipulator((this.graphId, this.variableModel.Id), true, this.window));
            }
            else
            {
                this.addSetter.style.visibility = Visibility.Hidden;
            }
        }

        protected virtual void SetIsLaunchParameter(ChangeEvent<bool> ev)
        {
            GraphVariable data = new(this.variableModel)
            {
                IsLaunchParameter = ev.newValue
            };

            Common.GraphEditor.controller.SetVariable(this.graphId, data);
        }

        protected override void GenerateInputContainer()
        {
            // 4. Generate random input
            this.inputContainer = new VisualElement() { name = "graph-variable__input-container" };
            this.inputContainer.AddToClassList(this.inputContainer.name);
            Add(this.inputContainer);
#if UNITY_REFERENCES
            this.input = InputFieldFactory.GetInputForType(Type.GetType(this.variableModel.Type), null, this.variableModel.Filter, this.graphId, "Value");
#endif
            this.inputContainer.Add(this.input);

            this.isLaunchParameter = new Toggle("Launch Parameter") { name = "graph-variable__action-button" };
            this.isLaunchParameter.AddToClassList(this.isLaunchParameter.name);
        }

        protected override void SetData()
        {
            SetData(this.variableModel);
        }

        public void SetData(GraphEntity entity)
        {
            if (entity is not GraphVariable variableModel)
                return;

            this.variableModel = variableModel;

            void UpdateModel(object newValue)
            {
                GraphVariable data = new(this.variableModel)
                {
                    Data = ObjectSerializer.Serialize(newValue),
                };

                Common.GraphEditor.controller.SetVariable(this.graphId, data);
            }

            if (this.variableModel.Type != this.oldType || this.variableModel.Filter != this.oldFilter)
            {
                this.oldType = this.variableModel.Type;
                this.oldFilter = this.variableModel.Filter;

                this.input?.RemoveFromHierarchy();
#if UNITY_REFERENCES
                this.input = InputFieldFactory.GetInputForType(Type.GetType(this.variableModel.Type),
                    UpdateModel,
                    this.variableModel.Filter,
                    this.graphId,
                    "Value");
#endif
                this.inputContainer.Add(this.input);
            }

            var type = Type.GetType(this.variableModel.Type);
            SetData(type, this.variableModel.Name,
                this.variableModel.Filter,
                this.variableModel.GraphVariableType,
                !variableModel.Editable);

            SetValue(type);

            this.isLaunchParameter.SetValueWithoutNotify(variableModel.IsLaunchParameter);

            if (type == typeof(TriggerType) && this.variableModel.GraphVariableType == GraphVariableType.Output)
                this.addSetter.text = "Trigger";
            else
                this.addSetter.text = "Setter";

            if (type == typeof(TriggerType) && this.variableModel.GraphVariableType == GraphVariableType.Input)
                this.addGetter.text = "Receiver";
            else
                this.addGetter.text = "Getter";

            this.inputContainer.style.display = (this.input is null) ? DisplayStyle.None : DisplayStyle.Flex;
        }

        protected virtual void SetValue(Type type)
        {
            if (this.input is not null)
            {
                this.input.style.flexGrow = this.input.style.flexShrink = 1;
#if UNITY_REFERENCES
                InputFieldFactory.SetDataInput(type, this.input, ObjectSerializer.Deserialize(type, this.variableModel.Data));
#endif
            }
        }

        protected override IEnumerable<string> GetChoices() => choices.Where(c => c.Value.variableTypes is null || c.Value.variableTypes.Contains(this.variableModel.GraphVariableType)).Select(kp => kp.Key);

        protected override void InternalDelete()
        {
            Common.GraphEditor.controller.DeleteVariable(this.graphId, this.Id);
        }

        #endregion
    }
}
