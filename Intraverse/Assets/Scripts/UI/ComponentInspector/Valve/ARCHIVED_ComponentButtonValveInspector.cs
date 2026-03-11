/*
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

using DigitalTwinMaker.Scene;
using DigitalTwinMaker.UI;
using DigitalTwinMaker.Inspector;
using System.Linq;

namespace DigitalTwinMaker.ComponentInspector
{
    public class ComponentButtonValveInspector : AbstractModifierInspector
    {
        private CustomTextField nameInput;

        CustomDropdownMenu<string> glovesInput;
        

        public ComponentButtonValveInspector(string label, string type, List<AbstractComponent> components) : base(label, type, components)
        {
        }

        public override void BindUI()
        {
            //Name input
            nameInput = new CustomTextField(this.inspectorUi.Q<TextField>("nameInput"));
            nameInput.OnValueChanged += (value, b) =>
            {
                var message = new SetNameButtonValveMessage { name = value };
                SketchAPI.SendMessageToComponents(message, Components, b);
            };

            //Gloves input
            glovesInput = new CustomDropdownMenu<string>("Gloves equipped", inspectorUi.Q<VisualElement>("glovesInput"), true);
            glovesInput.OnValueChanged += (name) =>
            {
                var message = new SetGlovesEquippedButtonValveMessage { glovesEquippedName = name };
                SketchAPI.SendMessageToComponents(message, Components, true);
            };

            inspectorUi.Q<Button>("remove").clickable.clicked += () =>
            {
                UIManager.instance.OpenDeleteComponentPopUp(Components[0], label);
            };
        }

        public override void UpdateUI()
        {
            bool multiSelection = Components.Count > 1;
            bool areUsingTheSameScenario = true;
            
            InformationButtonValveMessage message = null;

            List<string> nameInputValues = new List<string>();
            List<string> glovesInputValues = new List<string>();

            int scenarioId = -1;

            foreach (AbstractComponent component in Components)
            {
                message = component.GetInformation() as InformationButtonValveMessage;

                nameInputValues.Add(message.name);
                glovesInputValues.Add(message.glovesEquippedName);

                scenarioId = message.scenarioId;
            }

            // Name
            nameInput.SetValue(nameInputValues);

            // Gloves
            glovesInput.ClearChoices();

            if (areUsingTheSameScenario)
            {
                GenericThing scenarioSource = (GenericThing)SketchAPI.GetDataSource(scenarioId);

                SketchAPI.GetThingProperties(scenarioSource, () =>
                {
                    foreach (var entry in scenarioSource.GetEntries(typeof(TBoolean)).OrderBy(ntry => ntry.Name))
                    {
                        if (!nameInputValues.Contains(entry.Name)) glovesInput.AddChoices(entry.Name);
                    }
                });
            }

            glovesInput.SetValues(glovesInputValues);

            // MultiSelect disable
            if (multiSelection)
                nameInput.SetDisabledForMultiSelection();
        }
    }
}
*/