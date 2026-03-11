using DigitalTwinMaker.Inspector;
using DigitalTwinMaker.Scene;
using DigitalTwinMaker.UI;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace DigitalTwinMaker.ComponentInspector
{
    public class ComponentUMI3DAnchorInspector : AbstractModifierInspector
    {
        private CustomTextField targetNameInput;
        private CustomVector3Field postionInput;
        private CustomVector3Field rotationInput;
        private CustomVector3Field scaleInput;

        public ComponentUMI3DAnchorInspector(string label, string type, List<AbstractComponent> components) : base(label, type, components)
        {
        }

        public override void BindUI()
        {
            //Target name input
            this.targetNameInput = new CustomTextField(this.inspectorUi.Q<TextField>("targetInput"));
            this.targetNameInput.OnValueChanged += (value, b) =>
            {
                var message = new SetTargetIDUMI3DAnchorMessage { targetID = value };
                SketchAPI.SendMessageToComponents(message, this.Components, b);
            };

            //Offset Position
            this.postionInput = new CustomVector3Field("Position", this.inspectorUi.Q<VisualElement>("offsetPositionInput"));
            this.postionInput.SetDOF(Vector3.one);
            this.postionInput.OnXChanged += (x, b) =>
            {
                var message = new SetPositionOffsetXUMI3DAnchorMessage { positionOffsetX = x };
                SketchAPI.SendMessageToComponents(message, this.Components, b);
            };
            this.postionInput.OnYChanged += (y, b) =>
            {
                var message = new SetPositionOffsetYUMI3DAnchorMessage { positionOffsetY = y };
                SketchAPI.SendMessageToComponents(message, this.Components, b);
            };
            this.postionInput.OnZChanged += (z, b) =>
            {
                var message = new SetPositionOffsetZUMI3DAnchorMessage { positionOffsetZ = z };
                SketchAPI.SendMessageToComponents(message, this.Components, b);
            };

            //Offset Rotation
            this.rotationInput = new CustomVector3Field("Rotation", this.inspectorUi.Q<VisualElement>("offsetRotationInput"));
            this.rotationInput.SetDOF(Vector3.one);
            this.rotationInput.OnXChanged += (x, b) =>
            {
                var message = new SetRotationOffsetXUMI3DAnchorMessage { rotationOffsetX = x };
                SketchAPI.SendMessageToComponents(message, this.Components, b);
            };
            this.rotationInput.OnYChanged += (y, b) =>
            {
                var message = new SetRotationOffsetYUMI3DAnchorMessage { rotationOffsetY = y };
                SketchAPI.SendMessageToComponents(message, this.Components, b);
            };
            this.rotationInput.OnZChanged += (z, b) =>
            {
                var message = new SetRotationOffsetZUMI3DAnchorMessage { rotationOffsetZ = z };
                SketchAPI.SendMessageToComponents(message, this.Components, b);
            };

            //Offset Scale
            this.scaleInput = new CustomVector3Field("Scale", this.inspectorUi.Q<VisualElement>("offsetScaleInput"));
            this.scaleInput.SetDOF(Vector3.one);
            this.scaleInput.OnXChanged += (x, b) =>
            {
                var message = new SetScaleOffsetXUMI3DAnchorMessage { scaleOffsetX = x };
                SketchAPI.SendMessageToComponents(message, this.Components, b);
            };
            this.scaleInput.OnYChanged += (y, b) =>
            {
                var message = new SetScaleOffsetYUMI3DAnchorMessage { scaleOffsetY = y };
                SketchAPI.SendMessageToComponents(message, this.Components, b);
            };
            this.scaleInput.OnZChanged += (z, b) =>
            {
                var message = new SetScaleOffsetZUMI3DAnchorMessage { scaleOffsetZ = z };
                SketchAPI.SendMessageToComponents(message, this.Components, b);
            };

            //Delete button
            this.inspectorUi.Q<Button>("remove").clickable.clicked += () =>
            {
                UIManager.Instance.OpenDeleteComponentPopUp(this.Components[0], this.label);
            };
        }

        public override void UpdateUI()
        {
            bool multiSelection = this.Components.Count > 1;

            var targetNames = new List<string>();
            var positions = new List<Vector3>();
            var rotations = new List<Vector3>();
            var scales = new List<Vector3>();

            InformationUMI3DAnchorMessage message;
            foreach (AbstractComponent component in this.Components)
            {
                message = component.GetInformation() as InformationUMI3DAnchorMessage;
                targetNames.Add(message.targetID);
                positions.Add(message.positionOffset);
                rotations.Add(message.rotationOffset);
                scales.Add(message.scaleOffset);
            }

            this.targetNameInput.SetValue(targetNames);
            this.postionInput.SetValue(positions);
            this.rotationInput.SetValue(rotations);
            this.scaleInput.SetValue(scales);

            if (multiSelection)
                this.targetNameInput.SetDisabledForMultiSelection();
        }
    }
}