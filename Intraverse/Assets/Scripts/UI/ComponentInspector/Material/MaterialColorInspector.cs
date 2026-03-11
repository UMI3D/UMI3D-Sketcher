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
            this.inspectorUi.Q<VisualElement>("materialIcon")
                .style.backgroundImage = new StyleBackground(ComponentInspectorManager.Instance.FindComponentsUI(this.type).componentIcon);
            this.inspectorUi.Q<Label>("materialName").text = this.label;

            this.inspectorUi.Q<Button>("remove").clickable.clicked += () =>
            {
                UIManager.Instance.OpenDeleteComponentPopUp(this.Components[0], this.label);
            };
        }
    }
}

