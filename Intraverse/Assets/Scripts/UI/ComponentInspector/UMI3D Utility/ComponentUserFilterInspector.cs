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
            dropdownFilterField = this.inspectorUi.Q<InspectorDropdownObjectField>("filter-case");
            Debug.Assert(dropdownFilterField != null);
            dropdownFilterField.SetEnumType(typeof(UserFilterCase));
            dropdownFilterField.OnValueChanged += (val, addUndo) =>
            {
                SketchAPI.SendMessageToComponents(new UserFilterMessage { filter = (UserFilterCase)val }, Components, true);
            };

            //Delete Component
            inspectorUi.Q<Button>("remove").clickable.clicked += () =>
            {
                UIManager.Instance.OpenDeleteComponentPopUp(Components[0], label);
            };
        }

        List<object> enumValues = new List<object>();

        public override void UpdateUI()
        {
            enumValues.Clear();

            foreach (AbstractComponent c in Components)
            {
                var message = c.GetInformation() as UserFilterMessage;

                enumValues.Add(message.filter);
            }

            dropdownFilterField.SetValueWithoutNotify(enumValues);
        }
    }
}