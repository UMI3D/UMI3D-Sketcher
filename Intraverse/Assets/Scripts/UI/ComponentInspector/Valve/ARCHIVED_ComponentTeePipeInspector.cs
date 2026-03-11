/*
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

using DigitalTwinMaker.Scene;
using DigitalTwinMaker.UI;
using DigitalTwinMaker.Inspector;
using Gfi.Utils.Json;
using System.Linq;

namespace DigitalTwinMaker.ComponentInspector
{
    public class ComponentTeePipeInspector : AbstractModifierInspector
    {
        private CustomTextField nameInput;

        private CustomDropdownMenu<string> source1Input;
        private CustomColorField color1Input;

        private CustomDropdownMenu<string> source2Input;
        private CustomColorField color2Input;

        private CustomVector3Field steamPositionInput;
        private CustomVector3Field steamDirectionInput;

        public ComponentTeePipeInspector(string label, string type, List<AbstractComponent> components) : base(label, type, components)
        {
        }

        public override void BindUI()
        {
            //Name input
            nameInput = new CustomTextField(this.inspectorUi.Q<TextField>("nameInput"));

            nameInput.OnValueChanged += (value, b) =>
            {
                var message = new SetNameTeePipeMessage { name = value };
                SketchAPI.SendMessageToComponents(message, Components, b);
            };

            //Source 1 setting
            source1Input = new CustomDropdownMenu<string>("Source A (Yellow)", inspectorUi.Q<VisualElement>("valveAInput"), true);

            source1Input.OnValueChanged += (name) =>
            {
                var message = new SetValve1TeePipeMessage { valve1Name = name };
                SketchAPI.SendMessageToComponents(message, Components, true);
            };
            color1Input = new CustomColorField(inspectorUi.Q<VisualElement>("colorAInput"));
            color1Input.OnValueChanged += (newColor, b) =>
            {
                var message = new SetValve1ColorTeePipeMessage { valve1Color = newColor };
                SketchAPI.SendMessageToComponents(message, Components, b);
            };

            //Source 2 settings

            source2Input = new CustomDropdownMenu<string>("Source B (Blue)", inspectorUi.Q<VisualElement>("valveBInput"), true);

            source2Input.OnValueChanged += (name) =>
            {
                var message = new SetValve2TeePipeMessage { valve2Name = name };
                SketchAPI.SendMessageToComponents(message, Components, true);
            };

            color2Input = new CustomColorField(inspectorUi.Q<VisualElement>("colorBInput"));
            color2Input.OnValueChanged += (newColor, b) =>
            {
                var message = new SetValve2ColorTeePipeMessage { valve2Color = newColor };
                SketchAPI.SendMessageToComponents(message, Components, b);
            };

            //Steam settings
            steamPositionInput = new CustomVector3Field("Steam Position", this.inspectorUi.Q<VisualElement>("steamPositionInput"));
            steamPositionInput.SetDOF(Vector3.one);

            steamPositionInput.OnXChanged += (x, b) =>
            {
                var message = new SetSteamPositionXTeePipeMessage { steamPositionX = x };
                SketchAPI.SendMessageToComponents(message, Components, b);
            };
            steamPositionInput.OnYChanged += (y, b) =>
            {
                var message = new SetSteamPositionYTeePipeMessage { steamPositionY = y };
                SketchAPI.SendMessageToComponents(message, Components, b);
            };
            steamPositionInput.OnZChanged += (z, b) =>
            {
                var message = new SetSteamPositionZTeePipeMessage { steamPositionZ = z };
                SketchAPI.SendMessageToComponents(message, Components, b);
            };

            steamDirectionInput = new CustomVector3Field("Steam Direction", this.inspectorUi.Q<VisualElement>("steamDirectionInput"));
            steamDirectionInput.SetDOF(Vector3.one);

            steamDirectionInput.OnXChanged += (x, b) =>
            {
                var message = new SetSteamDirectionXTeePipeMessage { steamDirectionX = x };
                SketchAPI.SendMessageToComponents(message, Components, b);
            };
            steamDirectionInput.OnYChanged += (y, b) =>
            {
                var message = new SetSteamDirectionYTeePipeMessage { steamDirectionY = y };
                SketchAPI.SendMessageToComponents(message, Components, b);
            };
            steamDirectionInput.OnZChanged += (z, b) =>
            {
                var message = new SetSteamDirectionZTeePipeMessage { steamDirectionZ = z };
                SketchAPI.SendMessageToComponents(message, Components, b);
            };


            inspectorUi.Q<Button>("remove").clickable.clicked += () =>
            {
                UIManager.instance.OpenDeleteComponentPopUp(Components[0], label);
            };
        }


        List<Vector3> steamPositions = new List<Vector3>();
        List<Vector3> steamDirections = new List<Vector3>();
        public override void UpdateUI()
        {
            bool multiSelection = Components.Count > 1;

            int scenarioId = -1;

            List<string> nameInputValues = new List<string>();

            List<string> source1InputValues = new List<string>();
            List<string> source2InputValues = new List<string>();

            List<SerializableColor> color1InputValues = new List<SerializableColor>();
            List<SerializableColor> color2InputValues = new List<SerializableColor>();

            steamPositions.Clear();
            steamDirections.Clear();

            foreach (AbstractComponent component in Components)
            {
                var message = component.GetInformation() as InformationTeePipeMessage;

                nameInputValues.Add(message.name);

                source1InputValues.Add(message.valve1Name);
                source2InputValues.Add(message.valve2Name);

                color1InputValues.Add(message.valve1Color);
                color2InputValues.Add(message.valve2Color);

                steamPositions.Add(message.steamPosition);
                steamDirections.Add(message.steamDirection);

                scenarioId = message.scenarioId;
            }

            source1Input.ClearChoices();
            source2Input.ClearChoices();

            GenericThing scenarioSource = (GenericThing)SketchAPI.GetDataSource(scenarioId);

            SketchAPI.GetThingProperties(scenarioSource, () =>
            {
                foreach (var entry in scenarioSource.GetEntries(typeof(TSingleFloat)).OrderBy(ntry => ntry.Name))
                {
                    if (!nameInputValues.Contains(entry.Name))
                    {
                        source1Input.AddChoices(entry.Name);
                        source2Input.AddChoices(entry.Name);
                    }
                }
            });

            nameInput.SetValue(nameInputValues);

            source1Input.SetValues(source1InputValues);
            source2Input.SetValues(source2InputValues);

            color1Input.SetValue(color1InputValues);
            color2Input.SetValue(color2InputValues);

            steamDirectionInput.SetValue(steamDirections);
            steamPositionInput.SetValue(steamPositions);

            if (multiSelection)
                nameInput.SetDisabledForMultiSelection();
        }

        public override void Display(VisualElement parent)
        {
            base.Display(parent);

            GizmoDrawer.AddGizmoToDraw(() => DoubleArrowGizmo.DisplayGizmoAxe(steamPositions, steamDirections));
        }

        public override void Hide()
        {
            base.Hide();

            GizmoDrawer.ClearGizmoToDraw();
        }
    }
}
*/