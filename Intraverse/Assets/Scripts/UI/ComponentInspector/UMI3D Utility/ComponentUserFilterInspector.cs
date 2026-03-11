using DigitalTwinMaker.Inspector;
using DigitalTwinMaker.Scene;
using DigitalTwinMaker.UI;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace DigitalTwinMaker.ComponentInspector
{
    public class ComponentUserFilterInspector : AbstractModifierInspector
    {
        InspectorDropdownObjectField dropdownFilterField;

        public ComponentUserFilterInspector(string label, string type, List<AbstractComponent> components) : base(label, type, components)
        {
        }

        public override void BindUI()
        {
            this.dropdownFilterField = this.inspectorUi.Q<InspectorDropdownObjectField>("filter-case");
            Debug.Assert(this.dropdownFilterField != null);
            this.dropdownFilterField.SetEnumType(typeof(UserFilterCase));
            this.dropdownFilterField.OnValueChanged += (val, addUndo) =>
            {
                SketchAPI.SendMessageToComponents(new UserFilterMessage { filter = (UserFilterCase)val }, this.Components, true);
            };

            //Delete Component
            this.inspectorUi.Q<Button>("remove").clickable.clicked += () =>
            {
                UIManager.Instance.OpenDeleteComponentPopUp(this.Components[0], this.label);
            };
        }

        List<object> enumValues = new();

        public override void UpdateUI()
        {
            this.enumValues.Clear();

            foreach (AbstractComponent c in this.Components)
            {
                var message = c.GetInformation() as UserFilterMessage;

                this.enumValues.Add(message.filter);
            }

            this.dropdownFilterField.SetValueWithoutNotify(this.enumValues);
        }
    }
}