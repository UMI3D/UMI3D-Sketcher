#if UNITY_REFERENCES
using Intraverse.Common.GenericUIElement;
#endif
using Intraverse.GraphEditor.Common.Model;
using Intraverse.GraphEditor.View.Manipulator;
using System;
using System.Collections.Generic;
using UnityEngine.UIElements;
#if UNITY_REFERENCES
using ContextualMenuManipulator = Intraverse.Common.GenericUIElement.ContextualMenuManipulator;
#endif
namespace Intraverse.GraphEditor.View.CustomElement
{
    public class GraphEntryElement : VisualElement
    {
        public const string DEFAULT_CLASS_NAME = "graph-entry";

        public const string LABEL_CONTAINER_CLASS_NAME = "graph-entry__label-container";

        public const string LABEL_CLASS_NAME = "graph-entry__label";
        public const string RENAME_FIELD_CLASS_NAME = "graph-entry__rename-field";

        public const string BUTTON_CLASS_NAME = "graph-entry__add-button";

        /// <summary>
        /// Label to display graph nam.
        /// </summary>
        private Label label;

        /// <summary>
        /// Element to drag and drop graph into another graph.
        /// </summary>
        private VisualElement addButton;

        private TextField renameField;

        /// <summary>
        /// Associated graph
        /// </summary>
        public Graph Graph { get; private set; }

        /// <summary>
        /// Defines what to do when a user click on this element. Parameter is graph id. 
        /// </summary>
        public event Action<ulong> OnSelect;
#if UNITY_REFERENCES
        private IEnumerable<ContextualMenuAction> additionalContextualActions;
#endif
        private TooltipManipulator tooltipManipulator;
        private ContextualMenuManipulator contextualMenu;
        private GraphListElementManipulator graphListManipulator;
        private readonly IGraphWindow window;

        public GraphEntryElement(IGraphWindow window)
        {
#if UNITY_REFERENCES
            this.additionalContextualActions = new List<ContextualMenuAction>();
#endif
            this.window = window;

            GenerateUI();
        }

        private void GenerateUI()
        {
            AddToClassList(DEFAULT_CLASS_NAME);

            this.addButton = new Label() { name = BUTTON_CLASS_NAME, text = "+" };
            this.addButton.AddToClassList(BUTTON_CLASS_NAME);
            this.graphListManipulator = new GraphListElementManipulator(this.window);
            this.addButton.AddManipulator(this.graphListManipulator);
            this.addButton.AddManipulator(new TooltipManipulator(this.window.WindowElement)
            {
                Tooltip = "Drag and drop to add into your current graph."
            });
            Add(this.addButton);

            VisualElement labelContainer = new() { name = "graph-entry__label-container" };
            labelContainer.AddToClassList(LABEL_CONTAINER_CLASS_NAME);
            Add(labelContainer);

            this.label = new Label() { name = LABEL_CLASS_NAME };
            this.label.AddToClassList(LABEL_CLASS_NAME);
            this.label.RegisterCallback<MouseDownEvent>(Select);
            this.tooltipManipulator = new TooltipManipulator(this.window.WindowElement);

            this.label.AddManipulator(this.tooltipManipulator);
#if UNITY_REFERENCES
            this.contextualMenu = new ContextualMenuManipulator(GenerateContextualMenu);
#endif
            this.label.AddManipulator(this.contextualMenu);

            this.renameField = new TextField() { name = RENAME_FIELD_CLASS_NAME };
            this.renameField.AddToClassList(RENAME_FIELD_CLASS_NAME);
            labelContainer.Add(this.renameField);
            this.renameField.style.display = DisplayStyle.None;

            this.renameField.RegisterCallback<FocusOutEvent>(e =>
            {
                if (this.Graph.Name == this.renameField.name)
                    return;

                Common.GraphEditor.controller.SetGraphProperties(new Graph(this.Graph)
                {
                    Name = this.renameField.value
                });

                this.renameField.style.display = DisplayStyle.None;
                this.label.style.display = DisplayStyle.Flex;
            });

            labelContainer.Add(this.label);
        }

        public void SetGraph(Graph graph)
        {
            this.Graph = graph;
            this.name = "graph-entry__" + this.Graph.Name;

            this.label.text = this.Graph.Name;
            this.graphListManipulator.SetGraph(graph.Id, graph.IsInstance);

            if (this.Graph.IsInstance)
            {
                this.tooltipManipulator.Tooltip = "Left click to open. This graph is an graph instance on a scene object.";
                this.addButton.style.display = DisplayStyle.None;
                this.label.RemoveManipulator(this.contextualMenu);
            }
            else
            {
                this.tooltipManipulator.Tooltip = "Left click to open. Right click for more options.";
                this.addButton.style.display = DisplayStyle.Flex;
            }
        }

#if UNITY_REFERENCES
        public void SetContextualActions(IEnumerable<ContextualMenuAction> actions)
        {
            this.additionalContextualActions = actions;
        }
#endif
        private void Select(MouseDownEvent e)
        {
            if (e.button == (int)MouseButton.LeftMouse)
                this.OnSelect?.Invoke(this.Graph.Id);
        }

#if UNITY_REFERENCES
        private void GenerateContextualMenu(ContextualMenuContainer root)
        {
            if (this.Graph.IsInstance)
                return;

            root.AddAction(new ContextualMenuAction { label = "Rename", action = Rename, parent = root });
            root.AddAction(new ContextualMenuAction { label = "Duplicate", action = Duplicate, parent = root });
            root.AddAction(new ContextualMenuAction { label = "Delete", action = Delete, parent = root });

            foreach (ContextualMenuAction action in this.additionalContextualActions)
            {
                root.AddAction(action);
            }
        }
#endif

        private void Rename()
        {
            this.renameField.SetValueWithoutNotify(this.Graph.Name);
            this.renameField.style.display = DisplayStyle.Flex;
            this.renameField.Focus();
            this.label.style.display = DisplayStyle.None;
        }

        private void Duplicate()
        {
            Common.GraphEditor.controller.DuplicateGraph(this.Graph.Id);
        }

        private void Delete()
        {
            Common.GraphEditor.controller.DeleteGraph(this.Graph.Id);
        }
    }
}
