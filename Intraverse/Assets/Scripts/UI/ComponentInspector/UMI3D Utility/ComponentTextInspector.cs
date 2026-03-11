using DigitalTwinMaker.Inspector;
using DigitalTwinMaker.Scene;
using DigitalTwinMaker.UI;
using Gfi.Utils.Json;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace DigitalTwinMaker.ComponentInspector
{
    public class ComponentTextInspector : AbstractModifierInspector
    {
        private CustomTextField textInput;
        private CustomIntField fontSizeInput;
        private CustomIntField widthInput;
        private CustomIntField heightInput;
        private CustomColorField fontColorInput;


        public ComponentTextInspector(string label, string type, List<AbstractComponent> components) : base(label, type, components)
        {
        }

        public override void BindUI()
        {
            //Text input
            textInput = new CustomTextField(this.inspectorUi.Q<TextField>("textInput"));
            textInput.OnValueChanged += (value, b) =>
            {
                var message = new SetTextTextMessage { text = value };
                SketchAPI.SendMessageToComponents(message, Components, b);
            };

            //Font Size
            fontSizeInput = new CustomIntField(this.inspectorUi.Q<TextField>("fontSizeInput"));
            fontSizeInput.OnValueChanged += (value, b) =>
            {
                var message = new SetFontSizeTextMessage { fontSize = value };
                SketchAPI.SendMessageToComponents(message, Components, b);
            };

            //Width
            widthInput = new CustomIntField(this.inspectorUi.Q<TextField>("widthInput"));
            widthInput.OnValueChanged += (value, b) =>
            {
                var message = new SetWidthTextMessage { width = value };
                SketchAPI.SendMessageToComponents(message, Components, b);
            };

            //Height
            heightInput = new CustomIntField(this.inspectorUi.Q<TextField>("heightInput"));
            heightInput.OnValueChanged += (value, b) =>
            {
                var message = new SetHeightTextMessage { height = value };
                SketchAPI.SendMessageToComponents(message, Components, b);
            };

            //Font Color
            fontColorInput = new CustomColorField(inspectorUi.Q<VisualElement>("colorInput"));
            fontColorInput.OnRedChannelChanged += (red, b) =>
            {
                var message = new SetFontColorRedTextMessage { red = red };
                SketchAPI.SendMessageToComponents(message, Components, b);
            };
            fontColorInput.OnGreenChannelChanged += (green, b) =>
            {
                var message = new SetFontColorGreenTextMessage { green = green };
                SketchAPI.SendMessageToComponents(message, Components, b);
            };
            fontColorInput.OnBlueChannelChanged += (blue, b) =>
            {
                var message = new SetFontColorBlueTextMessage { blue = blue };
                SketchAPI.SendMessageToComponents(message, Components, b);
            };
            fontColorInput.OnValueChanged += (newColor, b) =>
            {
                var message = new SetFontColorTextMessage { fontColor = newColor };
                SketchAPI.SendMessageToComponents(message, Components, b);
            };

            //Delete Component
            inspectorUi.Q<Button>("remove").clickable.clicked += () =>
            {
                UIManager.Instance.OpenDeleteComponentPopUp(Components[0], label);
            };
        }

        private readonly List<int> widthInputs = new List<int>();
        private readonly List<int> heightInputs = new List<int>();
        public override void UpdateUI()
        {
            InformationTextMessage message = null;

            var textInputValues = new List<string>();
            widthInputs.Clear();
            heightInputs.Clear();
            var fontSizeInputValues = new List<int>();
            var fontColorInputValues = new List<SerializableColor>();

            foreach (AbstractComponent component in Components)
            {
                message = component.GetInformation() as InformationTextMessage;

                textInputValues.Add(message.text);
                widthInputs.Add(message.width);
                heightInputs.Add(message.height);
                fontSizeInputValues.Add(message.fontSize);
                fontColorInputValues.Add(message.fontColor);
            }

            textInput.SetValue(textInputValues);
            fontSizeInput.SetValue(fontSizeInputValues);
            widthInput.SetValue(widthInputs);
            heightInput.SetValue(heightInputs);
            fontColorInput.SetValue(fontColorInputValues);
        }

        public override void Display(VisualElement parent)
        {
            base.Display(parent);
            GizmoDrawer.AddGizmoToDraw(DisplayGizmoHelper);
        }

        public override void Hide()
        {
            base.Hide();
            GizmoDrawer.RemoveGizmoToDraw(DisplayGizmoHelper);
        }

        private void DisplayGizmoHelper()
        {
            GizmoDrawer.DefaultMaterial.SetPass(0);
            GL.Begin(GL.LINES);
            GL.Color(Color.red);

            int j = 0;
            foreach (AssetGraphPanel panel in SketchAPI.CurrentItemsSelected)
            {

                Vector3 pos1 = panel.transform.GetChild(0).TransformPoint(new Vector3(-(float)widthInputs[j] * 5f, -(float)heightInputs[j] * 5f, 0f));
                Vector3 pos2 = panel.transform.GetChild(0).TransformPoint(new Vector3((float)widthInputs[j] * 5f, -(float)heightInputs[j] * 5f, 0f));
                Vector3 pos3 = panel.transform.GetChild(0).TransformPoint(new Vector3((float)widthInputs[j] * 5f, (float)heightInputs[j] * 5f, 0f));
                Vector3 pos4 = panel.transform.GetChild(0).TransformPoint(new Vector3(-(float)widthInputs[j] * 5f, (float)heightInputs[j] * 5f, 0f));
                j++;

                GL.Vertex(pos1);
                GL.Vertex(pos2);

                GL.Vertex(pos2);
                GL.Vertex(pos3);

                GL.Vertex(pos3);
                GL.Vertex(pos4);

                GL.Vertex(pos4);
                GL.Vertex(pos1);
            }

            GL.End();
        }
    }
}