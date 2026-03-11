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
            nameInput = new CustomTextField(this.inspectorUi.Q<TextField>("nameInput"));

            nameInput.OnValueChanged += (value, b) =>
            {
                var message = new SetNameTeleportationMessage { name = value };
                SketchAPI.SendMessageToComponents(message, Components, b);
            };

            // Offset
            offsetInput = new CustomVector3Field(" Offset", this.inspectorUi.Q<VisualElement>("offsetInput"));
            offsetInput.SetDOF(Vector3.one);

            offsetInput.OnXChanged += (x, b) =>
            {
                var message = new SetOffsetXTeleportationMessage { offsetX = x };
                SketchAPI.SendMessageToComponents(message, Components, b);
            };
            offsetInput.OnYChanged += (y, b) =>
            {
                var message = new SetOffsetYTeleportationMessage { offsetY = y };
                SketchAPI.SendMessageToComponents(message, Components, b);
            };
            offsetInput.OnZChanged += (z, b) =>
            {
                var message = new SetOffsetZTeleportationMessage { offsetZ = z };
                SketchAPI.SendMessageToComponents(message, Components, b);
            };

            // Remove
            /*inspectorUi.Q<Button>("remove").clickable.clicked += () =>
            {
                UIManager.Instance.OpenDeleteComponentPopUp(Components[0], label);
            };*/
        }

        private readonly List<Vector3> offsetValues = new List<Vector3>();
        /// <summary>
        /// Get the real value of this component and set them to the UI.
        /// </summary>
        /// <param name="component"></param>
        public override void UpdateUI()
        {
            bool multiSelection = Components.Count > 1;

            // Variables
            var nameInputValues = new List<string>();
            offsetValues.Clear();

            // Get Values from InformationMessage
            InformationTeleportationMessage msg;
            foreach (AbstractComponent component in Components)
            {
                msg = component.GetInformation() as InformationTeleportationMessage;

                nameInputValues.Add(msg.name);
                offsetValues.Add(msg.offset);
            }

            // Set Input Values
            nameInput.SetValue(nameInputValues);
            offsetInput.SetValue(offsetValues);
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
                Vector3 position = panel.transform.TransformPoint(offsetValues[j]);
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