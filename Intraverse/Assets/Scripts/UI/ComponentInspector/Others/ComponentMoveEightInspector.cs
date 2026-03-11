using DigitalTwinMaker.Inspector;
using DigitalTwinMaker.Scene;
using DigitalTwinMaker.UI;
using System.Collections.Generic;
using UnityEngine.UIElements;

namespace DigitalTwinMaker.ComponentInspector
{
    public class ComponentMoveEightInspector : AbstractModifierInspector
    {
        //private TextField velocityField;
        private CustomFloatField velocityField;

        public ComponentMoveEightInspector(string label, string type, List<AbstractComponent> components) : base(label, type, components)
        {
        }

        public override void BindUI()
        {
            this.velocityField = new CustomFloatField(this.inspectorUi.Q<TextField>("velocityInput"));

            this.velocityField.OnValueChanged += (value, b) =>
            {
                var message = new SetVelocityMoveEightMessage { velocity = value };
                SketchAPI.SendMessageToComponents(message, this.Components, b);
            };

            this.inspectorUi.Q<Button>("remove").clickable.clicked += () =>
            {
                UIManager.Instance.OpenDeleteComponentPopUp(this.Components[0], this.label);
            };
        }

        public override void UpdateUI()
        {
            var velocityFieldValues = new List<float>();

            InformationMoveEightMessage eightMoveMessage;

            foreach (AbstractComponent component in this.Components)
            {
                eightMoveMessage = component.GetInformation() as InformationMoveEightMessage;
                velocityFieldValues.Add(eightMoveMessage.velocity);
            }

            this.velocityField.SetValue(velocityFieldValues);
        }
    }
}