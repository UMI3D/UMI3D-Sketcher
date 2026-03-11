using Intraverse.Common.GenericUIElement.CustomElement;
using System.Collections.Generic;
using System.Linq;
using UnityEngine.UIElements;

namespace Intraverse.GraphEditor.View.CustomElement
{
    public class CreateGraphPopUp : VisualElement
    {
        public const string BACKGROUND_CLASSNAME = "create-graph-popup__background";

        public const string POPUP_CLASSNAME = "create-graph-popup__popup";

        public const string TITLE_CLASSNAME = "create-graph-popup__popup__title";
        public const string BUTTON_CLASSNAME = "create-graph-popup__popup__button";
        public const string BUTTON_CONTAINER_CLASSNAME = "create-graph-popup__popup__button-container";

        private GenericObjectDropdownField graphTypeDropdown;

        private readonly IGraphWindow graphWindow;

        public struct GraphTypeOption
        {
            public string label;

            public string type;
        }

        public CreateGraphPopUp(IGraphWindow graphWindow)
        {
            this.graphWindow = graphWindow;
            AddToClassList(BACKGROUND_CLASSNAME);

            VisualElement popup = new() { name = POPUP_CLASSNAME };
            popup.AddToClassList(POPUP_CLASSNAME);

            Add(popup);

            Label title = new() { text = "Create New Graph", name = TITLE_CLASSNAME };
            title.AddToClassList(TITLE_CLASSNAME);
            popup.Add(title);

            this.graphTypeDropdown = new() { Label = "Type" };
            this.graphTypeDropdown.style.flexGrow = 0;
            popup.Add(this.graphTypeDropdown);

            VisualElement buttonContainer = new() { name = BUTTON_CONTAINER_CLASSNAME };
            buttonContainer.AddToClassList(BUTTON_CONTAINER_CLASSNAME);
            popup.Add(buttonContainer);

            Button cancelButton = new() { text = "Cancel" };
            cancelButton.AddToClassList(BUTTON_CLASSNAME);
            cancelButton.clickable.clicked += () => RemoveFromHierarchy();
            buttonContainer.Add(cancelButton);

            Button createButton = new() { text = "Create" };
            createButton.AddToClassList(BUTTON_CLASSNAME);
            createButton.clickable.clicked += CreateGraph;
            buttonContainer.Add(createButton);
        }

        public void SetAvailableTypes(IEnumerable<(string label, string type)> availableOptions)
        {
            this.graphTypeDropdown.SetChoices(availableOptions.ToList().ConvertAll(o => (o.label, o.type as object)));
            if (availableOptions.Count() > 0)
                this.graphTypeDropdown.SetValueWithoutNotify(availableOptions.First().type);
        }

        private void CreateGraph()
        {
            string type = this.graphTypeDropdown.Value as string;

            if (string.IsNullOrEmpty(type))
            {
                UnityEngine.Debug.LogError("Impossible to create a graph from an empty type");
            }
            else
            {
                ulong id = Common.GraphEditor.controller.CreateGraph(this.graphTypeDropdown.Value as string).Id;
                this.graphWindow.DisplayGraph(id);
            }

            RemoveFromHierarchy();
        }

        public void Display(VisualElement root)
        {
            root.Add(this);
            this.StretchToParentSize();
        }
    }
}