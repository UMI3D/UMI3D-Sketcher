using Intraverse.GraphEditor.Common.Model;
using Intraverse.GraphEditor.View.Manipulator;
using System;
using System.Collections.Generic;
using UnityEngine.UIElements;

namespace Intraverse.GraphEditor.View.CustomElement
{
    /// <summary>
    /// Represents a <see cref="GraphFunction"/>
    /// </summary>
    public class GraphFunctionElement : Foldout
    {
        private readonly ulong graphId;
        #region Fields

        private readonly IGraphWindow window;

        private GraphFunction graphFunction;

        private TextField nameField;

        VisualElement subListContainerInput;

        Button addListInputButton;

        VisualElement subListContainerOutput;

        Button addListOutputButton;

        Button deleteButton = null;

        public ulong Id => this.graphFunction?.Id ?? (ulong)0;

        private Dictionary<int, bool> parametersFoldoutOpen = new();

        #endregion

        #region Methods

        public GraphFunctionElement(ulong graphId, GraphFunction graphFunction, IGraphWindow window)
        {
            this.graphId = graphId;
            this.window = window;

            SetValueWithoutNotify(false);
            AddToClassList("graph-variable");

            // 1. Create name field
            this.nameField = new TextField() { label = "Name", name = "graph-variable__name-field" };
            this.nameField.AddToClassList(this.nameField.name);
            this.nameField.RegisterCallback<FocusOutEvent>(e =>
            {
                this.graphFunction.Name = this.nameField.value;
                Common.GraphEditor.controller.SetGraphFunction(this.graphId, this.graphFunction);
            });
            Add(this.nameField);

            // -. Generate variables list
            Add(new Label("Inputs") { name = "graph-variable__list-label" });
            InitList(ref this.subListContainerInput, ref this.addListInputButton,
                () =>
                    {
                        this.graphFunction.awaitedInputValues.Add((typeof(string), "myInput"));
                        Common.GraphEditor.controller.SetGraphFunction(this.graphId, this.graphFunction);
                    });

            Add(new Label("Outputs") { name = "graph-variable__list-label" });
            InitList(ref this.subListContainerOutput, ref this.addListOutputButton,
                () =>
                    {
                        this.graphFunction.awaitedOutputValues.Add((typeof(string), "myOutput"));
                        Common.GraphEditor.controller.SetGraphFunction(this.graphId, this.graphFunction);
                    });

            // 5. Generate buttons
            VisualElement actionButtons = new() { name = "graph-variable__action-button" };
            actionButtons.AddToClassList(actionButtons.name);

            Label addStart = new() { text = "Start", name = "graph-variable__action-button__add-get" };
            addStart.AddToClassList("unity-button");
            addStart.AddToClassList("graph-variable__action-button__btn");
            actionButtons.Add(addStart);

            //if (intraverseEvent.GraphVariableType != GraphVariableType.Output)
            //{
            addStart.AddManipulator(new TooltipManipulator(window.WindowElement)
            { Tooltip = "Drag and drop to create a Start node for this function" });

            addStart.AddManipulator(new GraphFunctionManipulator(graphFunction, true, window));
            //}
            //else
            //{
            //    addGetter.style.visibility = Visibility.Hidden;
            //}

            Label addEnd = new() { text = "End", name = "graph-variable__action-button__add-set" };
            addEnd.AddToClassList("unity-button");
            addEnd.AddToClassList("graph-variable__action-button__btn");
            actionButtons.Add(addEnd);

            //if (intraverseEvent.GraphVariableType != GraphVariableType.Input)
            //{
            addEnd.AddManipulator(new TooltipManipulator(window.WindowElement)
            { Tooltip = "Drag and drop to create a end node for this function" });

            addEnd.AddManipulator(new GraphFunctionManipulator(graphFunction, false, window));
            //}
            //else
            //{
            //    addSetter.style.visibility = Visibility.Hidden;
            //}
            // 6. Create delete button

            this.deleteButton = new() { text = "Delete", name = "graph-variable__action-button__delete-btn" };
            this.deleteButton.AddToClassList("graph-variable__action-button__btn");
            this.deleteButton.clickable.clicked += () => Common.GraphEditor.controller.DeleteGraphFunction(this.graphId, this.Id);
            actionButtons.Add(this.deleteButton);

            Add(actionButtons);

            SetData(graphFunction);
        }

        void InitList(ref VisualElement subListContainer, ref Button addListButton, Action AddAction)
        {
            VisualElement ListContainerOutput = new() { name = "graph-variable__list-container" };
            ListContainerOutput.AddToClassList(ListContainerOutput.name);

            subListContainer = new() { name = "graph-variable__list-container-sub" };
            ListContainerOutput.Add(subListContainer);
            //graph-variable__list-container_add

            addListButton = new() { text = "+", name = "graph-variable__list-container_add" };
            addListButton.AddToClassList("graph-variable__list-container_add");
            addListButton.clickable.clicked += AddAction;
            ListContainerOutput.Add(addListButton);

            Add(ListContainerOutput);
        }

        public void Delete() => RemoveFromHierarchy();

        public void SetData(GraphFunction entity)
        {
            this.graphFunction = new(entity); // Create a copy to avoid editing the original one for change comparison

            this.nameField.SetValueWithoutNotify(entity.Name);
            this.text = entity.Name;

            SetIOList(ref this.subListContainerInput, ref entity.awaitedInputValues, true);
            SetIOList(ref this.subListContainerOutput, ref entity.awaitedOutputValues, false);
        }

        private void SetIOList(ref VisualElement subListContainer, ref List<(Type valueType, string name)> values, bool isInput)
        {
            subListContainer.Clear();
            if (values.Count > 0)
            {
                subListContainer.parent.style.display = DisplayStyle.Flex;
                int i = 0;
                foreach ((Type valueType, string name) in values)
                {
                    subListContainer.Add(SetDataParameter(valueType, name, i, isInput));
                    i++;
                }
            }
        }

        VisualElement SetDataParameter(Type type, string name, int i, bool isInput)
        {
            var element = new GraphFunctionParameterElement(this.window, type, name, this.graphFunction);
            element.RegisterValueChangedCallback(e =>
            {
                this.parametersFoldoutOpen[i] = e.newValue;
            });

            if (this.parametersFoldoutOpen.TryGetValue(i, out bool open))
            {
                element.SetValueWithoutNotify(open);
            }

            void Update(Type newType, string newName)
            {
                (isInput ? this.graphFunction.awaitedInputValues : this.graphFunction.awaitedOutputValues)[i] = (newType, newName);
                Common.GraphEditor.controller.SetGraphFunction(this.graphId, this.graphFunction);
            }

            void Delete()
            {
                (isInput ? this.graphFunction.awaitedInputValues : this.graphFunction.awaitedOutputValues).RemoveAt(i);
                element.Delete();
                Common.GraphEditor.controller.SetGraphFunction(this.graphId, this.graphFunction);
            }

            element.OnUpdate += Update;
            element.OnDelete += Delete;

            return element;
        }

        #endregion
    }
}
