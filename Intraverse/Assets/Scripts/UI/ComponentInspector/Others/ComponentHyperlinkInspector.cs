using DigitalTwinMaker.Inspector;
using DigitalTwinMaker.Scene;
using DigitalTwinMaker.UI;
using System.Collections.Generic;
using UnityEngine.UIElements;

namespace DigitalTwinMaker.ComponentInspector
{
    public class ComponentHyperlinkInspector : AbstractModifierInspector
    {
        private CustomTextField nameInput;
        private CustomTextField urlInput;

        public ComponentHyperlinkInspector(string label, string type, List<AbstractComponent> components) : base(label, type, components)
        {

        }

        public override void BindUI()
        {
            // Ventouse Name
            this.nameInput = new CustomTextField(this.inspectorUi.Q<TextField>("nameInput"));
            this.nameInput.OnValueChanged += (value, b) =>
            {
                var message = new SetNameHyperlinkMessage { name = value };
                SketchAPI.SendMessageToComponents(message, this.Components, b);
            };

            // Vis Name
            this.urlInput = new CustomTextField(this.inspectorUi.Q<TextField>("urlInput"));
            this.urlInput.OnValueChanged += (value, b) =>
            {
                var message = new SetURLHyperlinkMessage { url = value };
                SketchAPI.SendMessageToComponents(message, this.Components, b);
            };

            // Remove
            this.inspectorUi.Q<Button>("remove").clickable.clicked += () =>
            {
                UIManager.Instance.OpenDeleteComponentPopUp(this.Components[0], this.label);
            };
        }

        public override void UpdateUI()
        {
            // Get values

            var nameValues = new List<string>();
            var urlValues = new List<string>();

            foreach (AbstractComponent component in this.Components)
            {
                var repairVentouseMessage = component.GetInformation() as InformationHyperlinkMessage;
                nameValues.Add(repairVentouseMessage.name);
                urlValues.Add(repairVentouseMessage.url);
            }

            // Update inputs
            this.nameInput.SetValue(nameValues);
            this.urlInput.SetValue(urlValues);
        }
    }
}