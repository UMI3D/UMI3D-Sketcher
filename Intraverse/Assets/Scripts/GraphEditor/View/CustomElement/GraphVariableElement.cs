using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Common.Interface;
using Intraverse.GraphEditor.Common.Model;
using Intraverse.GraphEditor.Common.Serializer;
using Intraverse.GraphEditor.View.CustomElement.GenericInput;
using Intraverse.GraphEditor.View.Manipulator;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;

namespace Intraverse.GraphEditor.View.CustomElement
{
    /// <summary>
    /// Represents a <see cref="GraphVariable"/>
    /// </summary>
    public class GraphVariableElement : VisualElement, IGraphEntityView
    {
        #region Fields

        private GraphVariable variableModel;

        private TextField nameField;

        private VisualElement inputContainer, input;

        private DropdownField typeField;

        private Toggle isListField;

        public ulong Id => this.variableModel.Id;

        public ulong graphId;

        private string oldType, oldFilter;

        private static readonly Dictionary<string, (string type, string defaultValue, string filter, GraphVariableType[] variableTypes)> choices = new();

        /// <summary>
        /// Declare a variable type
        /// </summary>
        /// <param name="name"></param>
        /// <param name="type"></param>
        /// <param name="defaultValue"></param>
        /// <param name="filter"></param>
        /// <param name="variableTypes">is this type available for variable, input or output</param>
        public static void AddVariableType(string name, Type type, object defaultValue, string filter = "", GraphVariableType[] variableTypes = null)
        {
            if (!choices.ContainsKey(name) || (choices[name].filter != filter))
            {
                choices.Add(name, (type.AssemblyQualifiedName, GraphObjectSerializer.TrySerialize(defaultValue), filter, variableTypes));
            }
            else
            {
                Debug.LogError("A variable type was already added for name " + name + " " + choices[name]);
            }
        }

        public static void RemoveVariableType(string name)
        {
            if (choices.ContainsKey(name))
            {
                choices.Remove(name);
            }
        }

        #endregion

        #region Methods

        public GraphVariableElement(ulong graphId, GraphVariable variableModel)
        {
            this.graphId = graphId;

            this.AddToClassList("graph-variable");

            // 1. Create name field
            this.nameField = new TextField() { label = "Name", name = "graph-variable__name-field" };
            this.nameField.AddToClassList(this.nameField.name);
            this.nameField.RegisterCallback<FocusOutEvent>(e =>
            {
                GraphVariable data = new(variableModel)
                {
                    Name = this.nameField.value
                };

                Common.GraphEditor.controller.SetVariable(graphId, data);
            });
            this.Add(this.nameField);

            // 2. Create type field
            this.typeField = new DropdownField() { label = "Type", name = "graph-variable__type-dropdown" };
            this.typeField.AddToClassList(this.typeField.name);
            this.typeField.choices = choices.Where(c => c.Value.variableTypes is null || c.Value.variableTypes.Contains(variableModel.GraphVariableType)).Select(kp => kp.Key).OrderBy(c => c).ToList();
            this.typeField.RegisterValueChangedCallback(e =>
            {
                GraphVariable data = new(variableModel);
                if (choices.ContainsKey(e.newValue))
                {
                    data.Type = choices[e.newValue].type;
                    data.Data = choices[e.newValue].defaultValue;
                    data.Filter = choices[e.newValue].filter;
                }

                Common.GraphEditor.controller.SetVariable(graphId, data);
            });
            this.Add(this.typeField);

            // 3. Create a is list toggle
            this.isListField = new Toggle { name = "graph-variable__is-list-field", label = "List" };
            this.isListField.RegisterValueChangedCallback(e =>
            {
                GraphVariable data = new(variableModel);
                if (e.newValue)
                {
                    System.Collections.IList list = GraphObjectConverter.CreateListFromType(Type.GetType(variableModel.Type));
                    data.Type = list.GetType().AssemblyQualifiedName;
                    data.Data = GraphObjectSerializer.TrySerialize(list);
                }
                else
                {
                    data.Type = Type.GetType(variableModel.Type).GetGenericArguments()[0].AssemblyQualifiedName;
                }

                Common.GraphEditor.controller.SetVariable(this.graphId, data);
            });
            this.Add(this.isListField);

            // 4. Generate random input
            this.inputContainer = new VisualElement() { name = "graph-variable__input-container" };
            this.inputContainer.AddToClassList(this.inputContainer.name);
            this.Add(this.inputContainer);
            this.inputContainer.Add(new Label() { text = "Value", style = { minWidth = 35 } });
            this.input = GenericInputFactory.GetInputFieldForType(Type.GetType(variableModel.Type), null, graphId, variableModel.Filter);
            this.inputContainer.Add(this.input);

            // 5. Generate buttons
            VisualElement actionButtons = new() { name = "graph-variable__action-button" };
            actionButtons.AddToClassList(actionButtons.name);

            Label addGetter = new() { text = "Get", name = "graph-variable__action-button__add-get" };
            addGetter.AddToClassList("unity-button");
            addGetter.AddToClassList("graph-variable__action-button__btn");
            actionButtons.Add(addGetter);

            if (variableModel.GraphVariableType != GraphVariableType.Output)
            {
                addGetter.AddManipulator(new TooltipManipulator((Common.GraphEditor.view as GraphWindow).Window)
                { Tooltip = "Drag and drop to create a getter node for this variable" });

                addGetter.AddManipulator(new GraphVariableManipulator((graphId, variableModel.Id), false));
            }
            else
            {
                addGetter.style.visibility = Visibility.Hidden;
            }

            Label addSetter = new() { text = "Set", name = "graph-variable__action-button__add-set" };
            addSetter.AddToClassList("unity-button");
            addSetter.AddToClassList("graph-variable__action-button__btn");
            actionButtons.Add(addSetter);

            if (variableModel.GraphVariableType != GraphVariableType.Input)
            {
                addSetter.AddManipulator(new TooltipManipulator((Common.GraphEditor.view as GraphWindow).Window)
                { Tooltip = "Drag and drop to create a setter node for this variable" });

                addSetter.AddManipulator(new GraphVariableManipulator((graphId, variableModel.Id), true));
            }
            else
            {
                addSetter.style.visibility = Visibility.Hidden;
            }
            // 6. Create delete button
            Button deleteButton = new() { text = "Delete", name = "graph-variable__action-button__delete-btn" };
            deleteButton.AddToClassList("graph-variable__action-button__btn");
            deleteButton.clickable.clicked += () => Common.GraphEditor.controller.DeleteVariable(graphId, this.Id);
            actionButtons.Add(deleteButton);

            this.Add(actionButtons);

            this.SetData(variableModel);
        }

        public void Delete() => this.RemoveFromHierarchy();

        public void SetData(GraphEntity entity)
        {
            if (entity is not GraphVariable variableModel)
                return;

            this.variableModel = variableModel;

            this.nameField.SetValueWithoutNotify(variableModel.Name);

            void updateModel(object newValue)
            {
                GraphVariable data = new(variableModel)
                {
                    Data = GraphObjectSerializer.TrySerialize(newValue),
                };

                Common.GraphEditor.controller.SetVariable(this.graphId, data);
            }

            if (variableModel.Type != this.oldType || variableModel.Filter != this.oldFilter)
            {
                this.oldType = variableModel.Type;
                this.oldFilter = variableModel.Filter;

                this.input?.RemoveFromHierarchy();
                this.input = GenericInputFactory.GetInputFieldForType(Type.GetType(variableModel.Type), updateModel, this.graphId, this.variableModel.Filter);
                this.inputContainer.Add(this.input);
            }

            if (this.input is not null)
            {
                this.input.style.flexGrow = this.input.style.flexShrink = 1;
                GenericInputFactory.SetDataForGenericInput(Type.GetType(variableModel.Type), this.input, variableModel.Data);
            }

            bool isList = typeof(System.Collections.IList).IsAssignableFrom(Type.GetType(variableModel.Type));
            this.isListField.SetValueWithoutNotify(isList);

            this.inputContainer.style.display = (isList || this.input is null) ? DisplayStyle.None : DisplayStyle.Flex;

            Type t = Type.GetType(variableModel.Type);
            if (isList && t.IsGenericType)
                t = t.GetGenericArguments()[0];

            string typeStr = t.AssemblyQualifiedName;

            foreach ((string label, (string type, string defaultValue, string filter, GraphVariableType[] types)) in choices)
            {
                if (typeStr == type && variableModel.Filter == filter && (types is null || types.Contains(variableModel.GraphVariableType)))
                {
                    this.typeField.SetValueWithoutNotify(label);
                    break;
                }
            }
        }

        #endregion
    }
}
