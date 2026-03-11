using DigitalTwinMaker.Scene;
using DigitalTwinMaker.UI;
using System.Collections.Generic;
using UnityEngine.UIElements;

namespace DigitalTwinMaker.ComponentInspector
{
    public class ComponentDefaultInspector : AbstractModifierInspector
    {
        public ComponentDefaultInspector(string label, string type, List<AbstractComponent> components) : base(label, type, components)
        {
            this.inspectorUiPrefab = ComponentInspectorManager.Instance.FindComponentsUI("DefaultComponent").inspectorUI;
        }

        public override void BindUI()
        {
            inspectorUi.Q<Button>("remove").clickable.clicked += () =>
            {
                UIManager.Instance.OpenDeleteComponentPopUp(Components[0], label);
            };
        }

        public override void UpdateUI()
        {

        }
    }
}

