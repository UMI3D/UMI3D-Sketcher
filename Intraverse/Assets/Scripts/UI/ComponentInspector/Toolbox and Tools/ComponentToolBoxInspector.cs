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
            defaultInteraction = new CustomDropdownMenu<string>(
                inspectorUi.Q<Label>("defaultInteractionDropdown"),
                inspectorUi.Q<Button>("defaultInteractionDropdownOpenBtn"));

            defaultInteraction.AddChoices(defaultInteractionNone, defaultInteractionSelection, defaultInteractionCustomTool);
            defaultInteraction.OnValueChanged += (val) =>
            {
                bool isSelection = (val == defaultInteractionSelection);

                //var message = new SetDefaultSelectionToolBoxMessage { isDefaultSelection = isSelection };
                //SketchAPI.SendMessageToComponents(message, Components);
            };

            selfHighlightFoldout = inspectorUi.Q<Foldout>("selfColorFoldout");
            othersHighlightFoldout = inspectorUi.Q<Foldout>("othersColorFoldout");
            toolboxesFoldout = inspectorUi.Q<Foldout>("toolboxesFoldout");

            //Open toolboxes maker button
            var openToolBoxMakerBtn = new Button();
            openToolBoxMakerBtn.style.marginLeft = 15;
            openToolBoxMakerBtn.AddToClassList("gear-icon");
            toolboxesFoldout.Q<Toggle>().Q<Label>().parent.Add(openToolBoxMakerBtn);
            openToolBoxMakerBtn.clickable.clicked += OpenToolBoxMaker;


            //self highlight color parameter
            selfHighlightColorField = new CustomColorField(inspectorUi.Q<VisualElement>("selfColorInput"));

            selfHighlightColorField.OnRedChannelChanged += (red, b) =>
            {
                var message = new SetSelfHighlightColorRedToolBoxMessage { red = red };
                SketchAPI.SendMessageToComponents(message, Components, b);
            };
            selfHighlightColorField.OnGreenChannelChanged += (green, b) =>
            {
                var message = new SetSelfHighlightColorGreenToolBoxMessage { green = green };
                SketchAPI.SendMessageToComponents(message, Components, b);
            };
            selfHighlightColorField.OnBlueChannelChanged += (blue, b) =>
            {
                var message = new SetSelfHighlightColorBlueToolBoxMessage { blue = blue };
                SketchAPI.SendMessageToComponents(message, Components, b);
            };
            selfHighlightColorField.OnValueChanged += (newColor, b) =>
            {
                var message = new SetSelfHighlightColorToolBoxMessage { highlightColor = newColor };
                SketchAPI.SendMessageToComponents(message, Components, b);
            };

            //others highlight color parameter
            othersHighlightColorField = new CustomColorField(inspectorUi.Q<VisualElement>("othersColorInput"));

            othersHighlightColorField.OnRedChannelChanged += (red, b) =>
            {
                var message = new SetOthersHighlightColorRedToolBoxMessage { red = red };
                SketchAPI.SendMessageToComponents(message, Components, b);
            };
            othersHighlightColorField.OnGreenChannelChanged += (green, b) =>
            {
                var message = new SetOthersHighlightColorGreenToolBoxMessage { green = green };
                SketchAPI.SendMessageToComponents(message, Components, b);
            };
            othersHighlightColorField.OnBlueChannelChanged += (blue, b) =>
            {
                var message = new SetOthersHighlightColorBlueToolBoxMessage { blue = blue };
                SketchAPI.SendMessageToComponents(message, Components, b);
            };
            othersHighlightColorField.OnValueChanged += (newColor, b) =>
            {
                var message = new SetOthersHighlightColorToolBoxMessage { highlightColor = newColor };
                SketchAPI.SendMessageToComponents(message, Components, b);
            };

            inspectorUi.Q<Button>("remove").clickable.clicked += () =>
            {
                UIManager.Instance.OpenDeleteComponentPopUp(Components[0], label);
            };
        }

        public override void UpdateUI()
        {
            AbstractComponent component = Components[0]; // This component is not multi editable.
            var info = component.GetInformation() as InformationToolBoxMessage;

            if (info.isDefaultSelection)
                defaultInteraction.SetValue(defaultInteractionSelection);
            else if (info.isDefaultCustomTool)
                defaultInteraction.SetValue(defaultInteractionCustomTool);
            else
                defaultInteraction.SetValue(defaultInteractionNone);

            selfHighlightFoldout.style.display = info.isDefaultSelection ? DisplayStyle.Flex : DisplayStyle.None;
            othersHighlightFoldout.style.display = info.isDefaultSelection ? DisplayStyle.Flex : DisplayStyle.None;

            selfHighlightColorField.SetValue(new List<SerializableColor> { info.selfHighlightColor });
            othersHighlightColorField.SetValue(new List<SerializableColor> { info.othersHighlightColor });

            toolboxesFoldout.Clear();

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
                toolboxesFoldout.Add(toolboxFoldout);
            }
        }

        private void OpenToolBoxMaker()
        {
            AbstractComponent component = Components[0]; // This component is not multi editable.

            UIManager.Instance.toolboxesMakerPopUp.OpenAndSetUpPopUp(component);
        }
    }
}