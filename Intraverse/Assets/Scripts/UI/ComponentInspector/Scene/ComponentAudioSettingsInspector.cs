using DigitalTwinMaker.Inspector;
using DigitalTwinMaker.Scene;
using DigitalTwinMaker.UI;
using System.Collections.Generic;
using UnityEngine.UIElements;

namespace DigitalTwinMaker.ComponentInspector
{
    public class ComponentAudioSettingsInspector : AbstractModifierInspector
    {
        private InspectorToggleField spacializedInput;

        public ComponentAudioSettingsInspector(string label, string type, List<AbstractComponent> components) : base(label, type, components)
        {

        }

        public override void BindUI()
        {
            this.inspectorUi.Q<Foldout>().value = false;

            // Spacialized
            spacializedInput = this.inspectorUi.Q<InspectorToggleField>("spacialized-input");
            spacializedInput.OnValueChanged += (b, addUndo) =>
            {
                var message = new SetSpacializedAudioSettingsMessage { spacialized = b };
                SketchAPI.SendMessageToComponents(message, Components, addUndo);
            };

            //Delete Component
            /*inspectorUi.Q<Button>("remove").clickable.clicked += () =>
            {
                UIManager.Instance.OpenDeleteComponentPopUp(Components[0], label);
            };*/
        }

        public override void UpdateUI()
        {
            InformationAudioSettingsMessage message = null;

            var spacializedInputValues = new List<bool>();

            foreach (AbstractComponent component in Components)
            {
                message = component.GetInformation() as InformationAudioSettingsMessage;

                spacializedInputValues.Add(message.spacialized);
            }

            spacializedInput.SetValue(spacializedInputValues);
        }
    }
}