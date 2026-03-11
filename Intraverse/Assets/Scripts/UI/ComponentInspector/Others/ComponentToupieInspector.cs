using DigitalTwinMaker.Inspector;
using DigitalTwinMaker.Scene;
using DigitalTwinMaker.UI;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace DigitalTwinMaker.ComponentInspector
{
    public class ComponentToupieInspector : AbstractModifierInspector
    {
        private CustomFloatField velocityInput;

        private CustomVector3Field axeField;

        private Label toupieHelper;

        private string defaultHelperStr = "Click Play to see a preview";
        private string playingHelperStr = "Stop server to edit parameters";

        public ComponentToupieInspector(string label, string type, List<AbstractComponent> components) : base(label, type, components)
        {
        }

        /// <summary>
        /// Bind the UI to be able to read and display the different parameters of the component
        /// </summary>
        public override void BindUI()
        {
            this.toupieHelper = this.inspectorUi.Q<Label>("toupieHelper");
            this.toupieHelper.text = this.defaultHelperStr;

            this.velocityInput = new CustomFloatField(this.inspectorUi.Q<TextField>("speedInput"));
            this.velocityInput.OnValueChanged += (value, b) =>
            {
                var message = new SetVelocityToupieMessage { velocity = value };
                SketchAPI.SendMessageToComponents(message, this.Components, b);
            };

            this.axeField = new CustomVector3Field("Axe", this.inspectorUi.Q<VisualElement>("axeField"));
            this.axeField.SetDOF(Vector3.one);
            this.axeField.OnXChanged += (x, b) =>
            {
                var message = new SetAxeXToupieMessage { axeX = x };
                SketchAPI.SendMessageToComponents(message, this.Components, b);
            };
            this.axeField.OnYChanged += (y, b) =>
            {
                var message = new SetAxeYToupieMessage { axeY = y };
                SketchAPI.SendMessageToComponents(message, this.Components, b);
            };
            this.axeField.OnZChanged += (z, b) =>
            {
                var message = new SetAxeZToupieMessage { axeZ = z };
                SketchAPI.SendMessageToComponents(message, this.Components, b);
            };

            this.inspectorUi.Q<Button>("remove").clickable.clicked += () =>
            {
                UIManager.Instance.OpenDeleteComponentPopUp(this.Components[0], this.label);
            };
        }

        /// <summary>
        /// Get the real value of this component and set them to the UI.
        /// </summary>
        /// <param name="component"></param>
        public override void UpdateUI()
        {
            var axeFieldValues = new List<Vector3>();
            var velocityFieldValues = new List<float>();

            InformationToupieMessage toupieMessage;
            foreach (AbstractComponent component in this.Components)
            {
                toupieMessage = component.GetInformation() as InformationToupieMessage;
                axeFieldValues.Add(toupieMessage.axe);
                velocityFieldValues.Add(toupieMessage.velocity);
            }

            this.axeField.SetValue(axeFieldValues);
            this.velocityInput.SetValue(velocityFieldValues);

            if (SketchAPI.isUMI3DServerLaunched)
                OnServerStart();
            else
                OnServerStop();
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        /// <param name="parent"></param>
        public override void Display(VisualElement parent)
        {
            base.Display(parent);

            SketchAPI.onUMI3DLaunched.AddListener(OnServerStart);
            SketchAPI.onUMI3DStopped.AddListener(OnServerStop);
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        public override void Hide()
        {
            base.Hide();

            SketchAPI.onUMI3DLaunched.RemoveListener(OnServerStart);
            SketchAPI.onUMI3DStopped.RemoveListener(OnServerStop);
        }

        private void OnServerStart()
        {
            this.toupieHelper.text = this.playingHelperStr;

            this.velocityInput.SetDisabledForMultiSelection();
            this.axeField.SetDisabledForMultiSelection();
        }

        private void OnServerStop()
        {
            this.toupieHelper.text = this.defaultHelperStr;

            this.velocityInput.SetEnableForMultiSelection();
            this.axeField.SetEnabledForMultiSelection();
        }
    }
}

