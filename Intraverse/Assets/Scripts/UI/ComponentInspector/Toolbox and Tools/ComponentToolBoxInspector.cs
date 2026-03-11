using DigitalTwinMaker.Inspector;
using DigitalTwinMaker.Scene;
using DigitalTwinMaker.UI;
using Gfi.Utils.Json;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace DigitalTwinMaker.ComponentInspector
{
    public class ComponentToolBoxInspector : AbstractModifierInspector
    {
        private CustomColorField selfHighlightColorField;
        private CustomColorField othersHighlightColorField;
        private CustomDropdownMenu<string> defaultInteraction;
        private Foldout selfHighlightFoldout;
        private Foldout othersHighlightFoldout;
        private Foldout toolboxesFoldout;
        private readonly string defaultInteractionNone = "None";
        private readonly string defaultInteractionSelection = "Selection";
        private readonly string defaultInteractionCustomTool = "CustomTool";

        public ComponentToolBoxInspector(string label, string type, List<AbstractComponent> components) : base(label, type, components)
        {
        }

        public override void BindUI()
        {
            //Default interaction
            this.defaultInteraction = new CustomDropdownMenu<string>(
                this.inspectorUi.Q<Label>("defaultInteractionDropdown"),
                this.inspectorUi.Q<Button>("defaultInteractionDropdownOpenBtn"));

            this.defaultInteraction.AddChoices(this.defaultInteractionNone, this.defaultInteractionSelection, this.defaultInteractionCustomTool);
            this.defaultInteraction.OnValueChanged += (val) =>
            {
                bool isSelection = (val == this.defaultInteractionSelection);

                //var message = new SetDefaultSelectionToolBoxMessage { isDefaultSelection = isSelection };
                //SketchAPI.SendMessageToComponents(message, Components);
            };

            this.selfHighlightFoldout = this.inspectorUi.Q<Foldout>("selfColorFoldout");
            this.othersHighlightFoldout = this.inspectorUi.Q<Foldout>("othersColorFoldout");
            this.toolboxesFoldout = this.inspectorUi.Q<Foldout>("toolboxesFoldout");

            //Open toolboxes maker button
            var openToolBoxMakerBtn = new Button();
            openToolBoxMakerBtn.style.marginLeft = 15;
            openToolBoxMakerBtn.AddToClassList("gear-icon");
            this.toolboxesFoldout.Q<Toggle>().Q<Label>().parent.Add(openToolBoxMakerBtn);
            openToolBoxMakerBtn.clickable.clicked += OpenToolBoxMaker;

            //self highlight color parameter
            this.selfHighlightColorField = new CustomColorField(this.inspectorUi.Q<VisualElement>("selfColorInput"));

            this.selfHighlightColorField.OnRedChannelChanged += (red, b) =>
            {
                var message = new SetSelfHighlightColorRedToolBoxMessage { red = red };
                SketchAPI.SendMessageToComponents(message, this.Components, b);
            };
            this.selfHighlightColorField.OnGreenChannelChanged += (green, b) =>
            {
                var message = new SetSelfHighlightColorGreenToolBoxMessage { green = green };
                SketchAPI.SendMessageToComponents(message, this.Components, b);
            };
            this.selfHighlightColorField.OnBlueChannelChanged += (blue, b) =>
            {
                var message = new SetSelfHighlightColorBlueToolBoxMessage { blue = blue };
                SketchAPI.SendMessageToComponents(message, this.Components, b);
            };
            this.selfHighlightColorField.OnValueChanged += (newColor, b) =>
            {
                var message = new SetSelfHighlightColorToolBoxMessage { highlightColor = newColor };
                SketchAPI.SendMessageToComponents(message, this.Components, b);
            };

            //others highlight color parameter
            this.othersHighlightColorField = new CustomColorField(this.inspectorUi.Q<VisualElement>("othersColorInput"));

            this.othersHighlightColorField.OnRedChannelChanged += (red, b) =>
            {
                var message = new SetOthersHighlightColorRedToolBoxMessage { red = red };
                SketchAPI.SendMessageToComponents(message, this.Components, b);
            };
            this.othersHighlightColorField.OnGreenChannelChanged += (green, b) =>
            {
                var message = new SetOthersHighlightColorGreenToolBoxMessage { green = green };
                SketchAPI.SendMessageToComponents(message, this.Components, b);
            };
            this.othersHighlightColorField.OnBlueChannelChanged += (blue, b) =>
            {
                var message = new SetOthersHighlightColorBlueToolBoxMessage { blue = blue };
                SketchAPI.SendMessageToComponents(message, this.Components, b);
            };
            this.othersHighlightColorField.OnValueChanged += (newColor, b) =>
            {
                var message = new SetOthersHighlightColorToolBoxMessage { highlightColor = newColor };
                SketchAPI.SendMessageToComponents(message, this.Components, b);
            };

            this.inspectorUi.Q<Button>("remove").clickable.clicked += () =>
            {
                UIManager.Instance.OpenDeleteComponentPopUp(this.Components[0], this.label);
            };
        }

        public override void UpdateUI()
        {
            AbstractComponent component = this.Components[0]; // This component is not multi editable.
            var info = component.GetInformation() as InformationToolBoxMessage;

            if (info.isDefaultSelection)
                this.defaultInteraction.SetValue(this.defaultInteractionSelection);
            else if (info.isDefaultCustomTool)
                this.defaultInteraction.SetValue(this.defaultInteractionCustomTool);
            else
                this.defaultInteraction.SetValue(this.defaultInteractionNone);

            this.selfHighlightFoldout.style.display = info.isDefaultSelection ? DisplayStyle.Flex : DisplayStyle.None;
            this.othersHighlightFoldout.style.display = info.isDefaultSelection ? DisplayStyle.Flex : DisplayStyle.None;

            this.selfHighlightColorField.SetValue(new List<SerializableColor> { info.selfHighlightColor });
            this.othersHighlightColorField.SetValue(new List<SerializableColor> { info.othersHighlightColor });

            this.toolboxesFoldout.Clear();

            foreach (InformationEditionToolbox toolbox in info.toolboxes)
            {
                var toolboxFoldout = new Foldout { text = toolbox.label };
                toolboxFoldout.AddToClassList("white-foldout");
                toolboxFoldout.AddToClassList("grey-label");

                foreach (InformationEditionTool tool in toolbox.tools)
                {
                    var toolLabel = new Label { text = tool.label };
                    toolLabel.style.color = Color.white;
                    toolboxFoldout.Add(toolLabel);

                    if (tool.isDefault)
                        toolLabel.text += " (default)";
                }

                this.toolboxesFoldout.Add(toolboxFoldout);
            }
        }

        private void OpenToolBoxMaker()
        {
            AbstractComponent component = this.Components[0]; // This component is not multi editable.

            UIManager.Instance.toolboxesMakerPopUp.OpenAndSetUpPopUp(component);
        }
    }
}