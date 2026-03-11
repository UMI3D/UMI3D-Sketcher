/*
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

using DigitalTwinMaker.Scene;
using DigitalTwinMaker.UI;
namespace DigitalTwinMaker.ComponentInspector
{
    public class ComponentFirstAidInspector : AbstractModifierInspector
    {
        public ComponentFirstAidInspector(string label, string type, List<AbstractComponent> components) : base(label, type, components)
        {
        }

        public override void BindUI()
        {
            inspectorUi.Q<Button>("remove").clickable.clicked += () =>
            {
                UIManager.instance.OpenDeleteComponentPopUp(Components[0], label);
            };
        }

        public override void UpdateUI()
        {
           
        }
    }
}
*/