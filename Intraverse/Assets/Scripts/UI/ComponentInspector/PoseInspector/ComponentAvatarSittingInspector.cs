using DigitalTwinMaker.Inspector;
using DigitalTwinMaker.Scene;
using DigitalTwinMaker.UI;
using Dreamtime.Pose;
using inetum.unityUtils;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;

namespace DigitalTwinMaker.ComponentInspector
{
    public class ComponentAvatarSittingInspector : AbstractModifierInspector
    {
        private InspectorVector3Field v3_posoffset;
        private InspectorVector3Field v3_rotoffset;

        private VisualElement c_no_interaction_warning;

        public ComponentAvatarSittingInspector(string label, string type, List<AbstractComponent> components) : base(label, type, components)
        {
        }

        public override void BindUI()
        {
            v3_posoffset = inspectorUi.Q<InspectorVector3Field>("v3_posoffset");
            v3_rotoffset = inspectorUi.Q<InspectorVector3Field>("v3_rotoffset");

            c_no_interaction_warning = inspectorUi.Q<VisualElement>("WarningContainer");

            v3_posoffset.SetValueWithoutNotify(Vector3.zero);
            v3_rotoffset.SetValueWithoutNotify(Vector3.zero);

            v3_posoffset.OnValueChanged += OnPosOffsetChanged;
            v3_rotoffset.OnValueChanged += OnRotOffsetChanged;

            inspectorUi.Q<Button>("remove").clickable.clicked += () =>
            {
                UIManager.Instance.OpenDeleteComponentPopUp(Components[0], label);
            };
        }

        private void OnPosOffsetChanged(Vector3 newValue, bool firstModification)
        {
            AvatarSittingComponentMessage.SetSittingPosOffsetMessage message = new() { PosOffset = newValue };
            SketchAPI.SendMessageToComponents(message, Components, false);
        }

        private void OnRotOffsetChanged(Vector3 newValue, bool firstModification)
        {
            AvatarSittingComponentMessage.SetSittingRotOffsetMessage message = new() { RotOffset = newValue };
            SketchAPI.SendMessageToComponents(message, Components, false);
        }

        public override void UpdateUI()
        {
            var components = Components.Select(x => x.GetInformation() as AvatarSittingComponentMessage.InformationMessage);

            v3_posoffset.SetValueWithoutNotify(components.Select(m => (Vector3)m.PosOffset));
            v3_rotoffset.SetValueWithoutNotify(components.Select(m => (Vector3)m.RotOffset));
        }
    }
}