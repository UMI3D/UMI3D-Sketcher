using DigitalTwinMaker.Scene;
using DigitalTwinMaker.UI;
using System.Collections.Generic;
using UnityEngine.UIElements;

namespace DigitalTwinMaker.ComponentInspector
{
    public class ComponentManipulationButtonInspector : ComponentAbstractManipulationInspector
    {
        public ComponentManipulationButtonInspector(string label, string type, List<AbstractComponent> components) : base(label, type, components)
        {
            limitOneOperation = true;
        }

        public override void AddOperation()
        {
            var message = new InformationOperationButtonMessage();
            SketchAPI.SendMessageToComponents(message, Components, true);
        }

        protected override void BindSpecificOperationUI(VisualElement operationUI, InformationManipulationOperationMessage message)
        {

        }
    }
}