/*
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

using DigitalTwinMaker.Scene;
using DigitalTwinMaker.UI;
using DigitalTwinMaker.Inspector;
using Gfi.Utils.Json;
using System.Linq;

namespace DigitalTwinMaker.ComponentInspector
{
    public class ComponentProtectiveGlovesInspector : AbstractModifierInspector
    {
        CustomTextField nameInput;

        public ComponentProtectiveGlovesInspector(string label, string type, List<AbstractComponent> components) : base(label, type, components)
        {
        }

        public override void BindUI()
        {
            //Name input
            nameInput = new CustomTextField(this.inspectorUi.Q<TextField>("nameInput"));
            nameInput.OnValueChanged += (value, b) =>
            {
                var message = new SetNameProtectiveGlovesMessage { name = value };
                SketchAPI.SendMessageToComponents(message, Components, b);
            };

            inspectorUi.Q<Button>("remove").clickable.clicked += () =>
            {
                UIManager.instance.OpenDeleteComponentPopUp(Components[0], label);
            };
        }

        public override void UpdateUI()
        {
            bool multiSelection = Components.Count > 1;

            List<string> nameInputValues = new List<string>();

            foreach (AbstractComponent component in Components)
            {
                var message = component.GetInformation() as InformationProtectiveGlovesMessage;

                nameInputValues.Add(message.name);
            }
            
            nameInput.SetValue(nameInputValues);

            if (multiSelection)
                nameInput.SetDisabledForMultiSelection();
        }
    }
}
*/