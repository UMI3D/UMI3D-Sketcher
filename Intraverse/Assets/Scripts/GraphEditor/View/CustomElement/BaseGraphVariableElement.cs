using Intraverse.Common.Serialization;
using Intraverse.GraphEditor.Common.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine.UIElements;

namespace Intraverse.GraphEditor.View.CustomElement
{

    public abstract class BaseGraphVariableElement : Foldout
    {
        #region Fields

        protected readonly IGraphWindow window;

        protected TextField nameField;

        protected DropdownField typeField;

        protected Button deleteButton;

        protected Toggle isListField;

        protected string oldType, oldFilter;

        protected static readonly Dictionary<string, VariableData> choices = new();

        protected struct VariableData
        {
            public string type;

            public string defaultValue;

            public string filter;

            public GraphVariableType[] variableTypes;

            public bool Compare(string otherType, string otherFilter, GraphVariableType otherVariableType)
            {
                if (otherType != this.type)
                    return false;

                if (!CompareFilters(otherFilter, this.filter))
                    return false;

                if (this.variableTypes != null && !this.variableTypes.Contains(otherVariableType))
                    return false;

                return true;
            }

            public static bool CompareFilters(string filterA, string filterB)
            {
                bool aNullOfEmpty = string.IsNullOrEmpty(filterA);
                bool bNullOfEmpty = string.IsNullOrEmpty(filterB);

                if (aNullOfEmpty && bNullOfEmpty)
                    return true;
                else if ((aNullOfEmpty && !bNullOfEmpty) || (!aNullOfEmpty && bNullOfEmpty))
                    return false;
                else
                    return filterA == filterB;
            }
        }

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
                choices.Add(name, new VariableData()
                {
                    type = type.AssemblyQualifiedName,
                    defaultValue = ObjectSerializer.Serialize(defaultValue),
                    filter = filter,
                    variableTypes = variableTypes
                });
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

        protected virtual void Init(object data) { }

        public BaseGraphVariableElement(IGraphWindow window, object data)
        {
            this.window = window;

            try
            {
                SetValueWithoutNotify(false);

                Init(data);

                AddToClassList("graph-variable");

                // 1. Create name field
                this.nameField = new TextField() { label = "Name", name = "graph-variable__name-field" };
                this.nameField.AddToClassList(this.nameField.name);
                this.nameField.RegisterCallback<FocusOutEvent>(SetName);
                this.text = this.nameField.name;
                Add(this.nameField);

                // 2. Create type field
                this.typeField = new DropdownField() { label = "Type", name = "graph-variable__type-dropdown" };
                this.typeField.AddToClassList(this.typeField.name);
                this.typeField.choices = GetChoices().OrderBy(c => c).ToList();
                this.typeField.RegisterValueChangedCallback(SetType);
                Add(this.typeField);

                // 3. Create a is list toggle
                this.isListField = new Toggle { name = "graph-variable__is-list-field", label = "List" };
                this.isListField.RegisterValueChangedCallback(SetIsList);
                Add(this.isListField);

                GenerateInputContainer();

                // 5. Generate buttons
                VisualElement actionButtons = new() { name = "graph-variable__action-button" };
                actionButtons.AddToClassList(actionButtons.name);

                SetupAdditionalButton(actionButtons);

                // 6. Create delete button
                this.deleteButton = new() { text = "Delete", name = "graph-variable__action-button__delete-btn" };
                this.deleteButton.AddToClassList("graph-variable__action-button__btn");
                this.deleteButton.clickable.clicked += InternalDelete;
                actionButtons.Add(this.deleteButton);

                Add(actionButtons);

                SetData();
            }
            catch (Exception e)
            {
                UnityEngine.Debug.LogException(e);
            }
        }

        protected virtual void AddAction()
        { }

        protected virtual void SetupAdditionalButton(VisualElement actionButtons)
        { }

        protected abstract void SetName(FocusOutEvent e);

        protected abstract void SetType(ChangeEvent<string> e);

        protected abstract void SetIsList(ChangeEvent<bool> e);

        protected virtual void GenerateInputContainer() { }

        protected abstract void InternalDelete();

        public void Delete() => RemoveFromHierarchy();

        protected abstract IEnumerable<string> GetChoices();

        protected abstract void SetData();

        public void SetData(Type type, string name, string filter, GraphVariableType graphVariableType = GraphVariableType.Variable, bool readOnly = false)
        {
            this.nameField.SetValueWithoutNotify(name);
            this.nameField.isReadOnly = readOnly;
            this.nameField.SetEnabled(!readOnly);
            this.text = name;

            bool isList = typeof(System.Collections.IList).IsAssignableFrom(type);
            this.isListField.SetValueWithoutNotify(isList);
            this.isListField.SetEnabled(!readOnly);

            if (isList && type.IsGenericType)
                type = type.GetGenericArguments()[0];

            string typeStr = type.AssemblyQualifiedName;

            foreach ((string label, VariableData variableData) in choices)
            {
                if (variableData.Compare(typeStr, filter, graphVariableType))
                {
                    this.typeField.SetValueWithoutNotify(label);

                    this.text = name + " (" + label + ")";
                    break;
                }
            }

            this.typeField.SetEnabled(!readOnly);
            this.deleteButton.style.display = readOnly ? DisplayStyle.None : DisplayStyle.Flex;
        }

        #endregion
    }
}
