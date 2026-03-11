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
            velocityField = new CustomFloatField(this.inspectorUi.Q<TextField>("velocityInput"));

            velocityField.OnValueChanged += (value, b) =>
            {
                var message = new SetVelocityMoveEightMessage { velocity = value };
                SketchAPI.SendMessageToComponents(message, Components, b);
            };

            inspectorUi.Q<Button>("remove").clickable.clicked += () =>
            {
                UIManager.Instance.OpenDeleteComponentPopUp(Components[0], label);
            };
        }

        public override void UpdateUI()
        {
            var velocityFieldValues = new List<float>();

            InformationMoveEightMessage eightMoveMessage;

            foreach (AbstractComponent component in Components)
            {
                eightMoveMessage = component.GetInformation() as InformationMoveEightMessage;
                velocityFieldValues.Add(eightMoveMessage.velocity);
            }

            velocityField.SetValue(velocityFieldValues);
        }
    }
}