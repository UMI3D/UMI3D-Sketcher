using DigitalTwinMaker.Inspector;
using DigitalTwinMaker.Scene;
using DigitalTwinMaker.UI;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace DigitalTwinMaker.ComponentInspector
{
    public class ComponentTeleportationInspector : AbstractModifierInspector
    {
        private CustomTextField nameInput;
        private CustomVector3Field offsetInput;

        public ComponentTeleportationInspector(string label, string type, List<AbstractComponent> components) : base(label, type, components)
        {

        }

        public override void BindUI()
        {
            // Name
            this.nameInput = new CustomTextField(this.inspectorUi.Q<TextField>("nameInput"));

            this.nameInput.OnValueChanged += (value, b) =>
            {
                var message = new SetNameTeleportationMessage { name = value };
                SketchAPI.SendMessageToComponents(message, this.Components, b);
            };

            // Offset
            this.offsetInput = new CustomVector3Field(" Offset", this.inspectorUi.Q<VisualElement>("offsetInput"));
            this.offsetInput.SetDOF(Vector3.one);

            this.offsetInput.OnXChanged += (x, b) =>
            {
                var message = new SetOffsetXTeleportationMessage { offsetX = x };
                SketchAPI.SendMessageToComponents(message, this.Components, b);
            };
            this.offsetInput.OnYChanged += (y, b) =>
            {
                var message = new SetOffsetYTeleportationMessage { offsetY = y };
                SketchAPI.SendMessageToComponents(message, this.Components, b);
            };
            this.offsetInput.OnZChanged += (z, b) =>
            {
                var message = new SetOffsetZTeleportationMessage { offsetZ = z };
                SketchAPI.SendMessageToComponents(message, this.Components, b);
            };

            // Remove
            /*inspectorUi.Q<Button>("remove").clickable.clicked += () =>
            {
                UIManager.Instance.OpenDeleteComponentPopUp(Components[0], label);
            };*/
        }

        private readonly List<Vector3> offsetValues = new();
        /// <summary>
        /// Get the real value of this component and set them to the UI.
        /// </summary>
        /// <param name="component"></param>
        public override void UpdateUI()
        {
            _ = this.Components.Count > 1;

            // Variables
            var nameInputValues = new List<string>();
            this.offsetValues.Clear();

            // Get Values from InformationMessage
            InformationTeleportationMessage msg;
            foreach (AbstractComponent component in this.Components)
            {
                msg = component.GetInformation() as InformationTeleportationMessage;

                nameInputValues.Add(msg.name);
                this.offsetValues.Add(msg.offset);
            }

            // Set Input Values
            this.nameInput.SetValue(nameInputValues);
            this.offsetInput.SetValue(this.offsetValues);
        }

        public override void Display(VisualElement parent)
        {
            base.Display(parent);
            GizmoDrawer.AddGizmoToDraw(DisplayGizmoOffset);
        }

        public override void Hide()
        {
            base.Hide();
            GizmoDrawer.RemoveGizmoToDraw(DisplayGizmoOffset);
        }

        private void DisplayGizmoOffset()
        {
            GizmoDrawer.DefaultMaterial.SetPass(0);
            GL.Begin(GL.LINES);
            GL.Color(Color.red);

            int j = 0;
            foreach (AssetGraphPanel panel in SketchAPI.CurrentItemsSelected)
            {
                Vector3 position = panel.transform.TransformPoint(this.offsetValues[j]);
                j++;

                GL.Vertex(position - Vector3.left * .25f);
                GL.Vertex(position + Vector3.left * .25f);

                GL.Vertex(position - Vector3.up * .25f);
                GL.Vertex(position + Vector3.up * .25f);

                GL.Vertex(position - Vector3.forward * .25f);
                GL.Vertex(position + Vector3.forward * .25f);
            }

            GL.End();
        }
    }
}