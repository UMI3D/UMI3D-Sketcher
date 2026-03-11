using DigitalTwinMaker.Scene;
using DigitalTwinMaker.UI;
using System.Collections.Generic;
using UnityEngine.UIElements;

namespace DigitalTwinMaker.ComponentInspector
{
    public class MaterialColorInspector : AbstractModifierInspector
    {
        private readonly string type;
        public MaterialColorInspector(string label, string type, List<AbstractComponent> components) : base(label, type, components)
        {

            this.inspectorUiPrefab = ComponentInspectorManager.Instance.componentMaterialUI;
            this.type = type;
        }

        public override void UpdateUI()
        {

        }

        public override void BindUI()
        {
            inspectorUi.Q<VisualElement>("materialIcon")
                .style.backgroundImage = new StyleBackground(ComponentInspectorManager.Instance.FindComponentsUI(type).componentIcon);
            inspectorUi.Q<Label>("materialName").text = label;

            inspectorUi.Q<Button>("remove").clickable.clicked += () =>
            {
                UIManager.Instance.OpenDeleteComponentPopUp(Components[0], label);
            };
        }
    }
}


