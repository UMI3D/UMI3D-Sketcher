using Intraverse.EventModule.Common;
using Intraverse.GraphEditor.View.Manipulator;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine.UIElements;

namespace Intraverse.GraphEditor.View.CustomElement
{
    /// <summary>
    /// Represents a <see cref="IntraverseEvent"/>
    /// </summary>
    public class EventElement : Foldout
    {
        #region Fields

        private readonly IGraphWindow window;

        private IntraverseEvent intraverseEvent;

        private TextField nameField;

        VisualElement subListContainer;

        Button addListButton;

        Button deleteButton = null;

        public ulong Id => this.intraverseEvent.Id ?? 0;

        private Dictionary<int, bool> parametersFoldoutOpen = new();

        private readonly IEventController eventController;

        #endregion

        #region Methods

        public EventElement(IntraverseEvent intraverseEvent, IGraphWindow window, IEventController eventController)
        {
            this.window = window;
            this.eventController = eventController;

            SetValueWithoutNotify(false);
            AddToClassList("graph-variable");

            // 1. Create name field
            this.nameField = new TextField() { label = "Name", name = "graph-variable__name-field" };
            this.nameField.AddToClassList(this.nameField.name);
            this.nameField.RegisterCallback<FocusOutEvent>(e =>
            {
                if (this.intraverseEvent.canBeModifiedByUser)
                {
                    eventController.SetEventName(this.intraverseEvent, this.nameField.value);
                }
            });
            Add(this.nameField);

            // -. Generate variables list

            VisualElement ListContainer = new() { name = "graph-variable__list-container" };
            ListContainer.AddToClassList(ListContainer.name);

            this.subListContainer = new() { name = "graph-variable__list-container-sub" };
            ListContainer.Add(this.subListContainer);
            //graph-variable__list-container_add

            this.addListButton = new() { text = "+", name = "graph-variable__list-container_add" };
            this.addListButton.AddToClassList("graph-variable__list-container_add");
            this.addListButton.clickable.clicked += () =>
            {
                if (this.intraverseEvent.canBeModifiedByUser)
                {
                    var list = this.intraverseEvent.awaitedValues.ToList();
                    list.Add((typeof(string), "myParameter"));
                    eventController.SetEventAwaitedValues(this.intraverseEvent.Id.Value, list);
                }
            };
            ListContainer.Add(this.addListButton);

            Add(ListContainer);

            // 5. Generate buttons
            VisualElement actionButtons = new() { name = "graph-variable__action-button" };
            actionButtons.AddToClassList(actionButtons.name);

            Label addGetter = new() { text = "Receiver", name = "graph-variable__action-button__add-get" };
            addGetter.AddToClassList("unity-button");
            addGetter.AddToClassList("graph-variable__action-button__btn");
            actionButtons.Add(addGetter);

            //if (intraverseEvent.GraphVariableType != GraphVariableType.Output)
            //{
            addGetter.AddManipulator(new TooltipManipulator(window.WindowElement)
            { Tooltip = "Drag and drop to create a getter node for this variable" });

            addGetter.AddManipulator(new EventManipulator(intraverseEvent, false, window));
            //}
            //else
            //{
            //    addGetter.style.visibility = Visibility.Hidden;
            //}

            Label addSetter = new() { text = "Sender", name = "graph-variable__action-button__add-set" };
            addSetter.AddToClassList("unity-button");
            addSetter.AddToClassList("graph-variable__action-button__btn");
            actionButtons.Add(addSetter);

            //if (intraverseEvent.GraphVariableType != GraphVariableType.Input)
            //{
            addSetter.AddManipulator(new TooltipManipulator(window.WindowElement)
            { Tooltip = "Drag and drop to create a setter node for this variable" });

            addSetter.AddManipulator(new EventManipulator(intraverseEvent, true, window));
            //}
            //else
            //{
            //    addSetter.style.visibility = Visibility.Hidden;
            //}
            // 6. Create delete button

            this.deleteButton = new() { text = "Delete", name = "graph-variable__action-button__delete-btn" };
            this.deleteButton.AddToClassList("graph-variable__action-button__btn");
            this.deleteButton.clickable.clicked += () => eventController.DeleteEvent(this.intraverseEvent.Id.Value);
            actionButtons.Add(this.deleteButton);

            Add(actionButtons);

            SetData(intraverseEvent);
        }

        public void Delete() => RemoveFromHierarchy();

        public void SetData(IntraverseEvent entity)
        {
            this.intraverseEvent = entity;

            this.nameField.SetValueWithoutNotify(entity.Name);
            this.nameField.isReadOnly = !entity.canBeModifiedByUser;
            this.text = entity.Name;

            this.deleteButton.style.visibility = (entity.canBeDeletedByUser) ? Visibility.Visible : Visibility.Hidden;
            this.addListButton.style.visibility = (entity.canBeModifiedByUser) ? Visibility.Visible : Visibility.Hidden;

            this.subListContainer.Clear();

            if (entity.awaitedValues.Count > 0)
            {
                this.subListContainer.parent.style.display = DisplayStyle.Flex;
                int i = 0;
                foreach ((Type valueType, string name) in entity.awaitedValues)
                {
                    this.subListContainer.Add(SetDataParameter(valueType, name, i));
                    i++;
                }
            }
            else if (!this.intraverseEvent.canBeModifiedByUser)
                this.subListContainer.parent.style.display = DisplayStyle.None;

        }

        VisualElement SetDataParameter(Type type, string name, int i)
        {
            var element = new EventParameterElement(this.window, type, name, this.intraverseEvent);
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
                var values = this.intraverseEvent.awaitedValues.ToList();
                values[i] = (newType, newName);
                this.eventController.SetEventAwaitedValues(this.intraverseEvent.Id.Value, values);
            }

            void Delete()
            {
                var values = this.intraverseEvent.awaitedValues.ToList();
                values.RemoveAt(i);
                this.eventController.SetEventAwaitedValues(this.intraverseEvent.Id.Value, values);
                element.Delete();
            }

            element.OnUpdate += Update;
            element.OnDelete += Delete;

            return element;
        }

        #endregion
    }
}
