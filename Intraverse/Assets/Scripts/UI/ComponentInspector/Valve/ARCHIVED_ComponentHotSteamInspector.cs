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
    public class ComponentHotSteamInspector : AbstractModifierInspector
    {
        private CustomTextField nameInput;

        CustomDropdownMenu<string> glovesInput;
        CustomDropdownMenu<string> stopSteamButtonInput;

        CustomVector3Field steamPositionInput;
        CustomVector3Field steamDirectionInput;

        public ComponentHotSteamInspector(string label, string type, List<AbstractComponent> components) : base(label, type, components)
        {
        }

        public override void BindUI()
        {
            //Name input
            nameInput = new CustomTextField(this.inspectorUi.Q<TextField>("nameInput"));
            nameInput.OnValueChanged += (value, b) =>
            {
                var message = new SetNameHotSteamMessage { name = value };
                SketchAPI.SendMessageToComponents(message, Components, b);
            };

            //Gloves input
            glovesInput = new CustomDropdownMenu<string>("Gloves equipped", inspectorUi.Q<VisualElement>("glovesInput"), true);
            glovesInput.OnValueChanged += (name) =>
            {
                var message = new SetGlovesEquippedHotSteamMessage { glovesEquippedName = name };
                SketchAPI.SendMessageToComponents(message, Components, true);
            };

            //Stop steam button input
            stopSteamButtonInput = new CustomDropdownMenu<string>("Stop Steam Button", inspectorUi.Q<VisualElement>("stopSteamBtnInput"), true);
            stopSteamButtonInput.OnValueChanged += (name) =>
            {
                var message = new SetButtonHotSteamMessage { buttonName = name };
                SketchAPI.SendMessageToComponents(message, Components, true);
            };

            //Steam settings
            steamPositionInput = new CustomVector3Field("Steam Position", this.inspectorUi.Q<VisualElement>("steamPositionInput"));
            steamPositionInput.SetDOF(Vector3.one);

            steamPositionInput.OnXChanged += (x, b) =>
            {
                var message = new SetSteamPositionXHotSteamMessage { steamPositionX = x };
                SketchAPI.SendMessageToComponents(message, Components, b);
            };
            steamPositionInput.OnYChanged += (y, b) =>
            {
                var message = new SetSteamPositionYHotSteamMessage { steamPositionY = y };
                SketchAPI.SendMessageToComponents(message, Components, b);
            };
            steamPositionInput.OnZChanged += (z, b) =>
            {
                var message = new SetSteamPositionZHotSteamMessage { steamPositionZ = z };
                SketchAPI.SendMessageToComponents(message, Components, b);
            };

            steamDirectionInput = new CustomVector3Field("Steam Direction", inspectorUi.Q<VisualElement>("steamDirectionInput"));
            steamDirectionInput.SetDOF(Vector3.one);

            steamDirectionInput.OnXChanged += (x, b) =>
            {
                var message = new SetSteamDirectionXHotSteamMessage { steamDirectionX = x };
                SketchAPI.SendMessageToComponents(message, Components, b);
            };
            steamDirectionInput.OnYChanged += (y, b) =>
            {
                var message = new SetSteamDirectionYHotSteamMessage { steamDirectionY = y };
                SketchAPI.SendMessageToComponents(message, Components, b);
            };
            steamDirectionInput.OnZChanged += (z, b) =>
            {
                var message = new SetSteamDirectionZHotSteamMessage { steamDirectionZ = z };
                SketchAPI.SendMessageToComponents(message, Components, b);
            };

            //Delete button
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

            bool areUsingTheSameScenario = true;
            int scenarioId = -1;

            List<string> nameInputValues = new List<string>();

            List<string> glovesNames = new List<string>();
            List<string> stopButtonsNames = new List<string>();

            steamPositions.Clear();
            steamDirections.Clear();

            foreach (var component in Components)
            {
                var message = component.GetInformation() as InformationHotSteamMessage;

                nameInputValues.Add(message.name);

                glovesNames.Add(message.glovesEquippedName);
                stopButtonsNames.Add(message.buttonName);

                steamPositions.Add(message.steamPosition);
                steamDirections.Add(message.steamDirection);

                scenarioId = message.scenarioId;
            }


            glovesInput.ClearChoices();
            stopSteamButtonInput.ClearChoices();

            if (areUsingTheSameScenario)
            {
                GenericThing scenarioSource = SketchAPI.GetDataSource(scenarioId) as GenericThing;

                SketchAPI.GetThingProperties(scenarioSource, () =>
                {
                    foreach (var entry in scenarioSource.GetEntries(typeof(TBoolean)).OrderBy(ntry => ntry.Name))
                    {
                        glovesInput.AddChoices(entry.Name);
                    }
                    foreach (var entry in scenarioSource.GetEntries(typeof(TSingleFloat)).OrderBy(ntry => ntry.Name))
                    {
                        if (!nameInputValues.Contains(entry.Name)) stopSteamButtonInput.AddChoices(entry.Name);
                    }
                });
            }

            nameInput.SetValue(nameInputValues);

            glovesInput.SetValues(glovesNames);
            stopSteamButtonInput.SetValues(stopButtonsNames);

            steamDirectionInput.SetValue(steamDirections);
            steamPositionInput.SetValue(steamPositions);
            
            // Multiselection disable

            if (multiSelection)
            {
                nameInput.SetDisabledForMultiSelection();
            }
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