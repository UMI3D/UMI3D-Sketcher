using DigitalTwinMaker.Inspector;
using DigitalTwinMaker.Scene;
using DigitalTwinMaker.UI;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;

namespace DigitalTwinMaker.ComponentInspector
{
    public class ComponentRepairVentouseInspector : AbstractModifierInspector
    {
        private CustomDropdownMenu<int> dataSourceInput;
        private CustomDropdownMenu<string> dataEntryInput;

        private CustomTextField ventouseNameInput;
        private CustomVector3Field axeVentouseInput;
        private CustomTextField visNameInput;
        private CustomVector3Field axeVisInput;

        public ComponentRepairVentouseInspector(string label, string type, List<AbstractComponent> components) : base(label, type, components)
        {

        }

        public override void BindUI()
        {
            // Data Source
            this.dataSourceInput = new CustomDropdownMenu<int>("DataSource", this.inspectorUi.Q<VisualElement>("dataSource"), true);

            this.dataSourceInput.OnValueChanged += thingId =>
            {
                var message = new SetDataSourceAlertRepairVentouseMessage { dataSourceId = thingId };
                SketchAPI.SendMessageToComponents(message, this.Components, true);
            };

            // Data Entry
            this.dataEntryInput = new CustomDropdownMenu<string>("DataEntry", this.inspectorUi.Q<VisualElement>("dataEntry"), true);

            this.dataEntryInput.OnValueChanged += dataEntryName =>
            {
                var message = new SetDataEntryAlertRepairVentouseMessage { dataEntryName = dataEntryName };
                SketchAPI.SendMessageToComponents(message, this.Components, true);
            };

            // Ventouse Name
            this.ventouseNameInput = new CustomTextField(this.inspectorUi.Q<TextField>("ventouseNameInput"));
            this.ventouseNameInput.OnValueChanged += (value, b) =>
            {
                var message = new SetVentouseRepairVentouseMessage { ventouseName = value };
                SketchAPI.SendMessageToComponents(message, this.Components, b);
            };

            // Axe Ventouse
            this.axeVentouseInput = new CustomVector3Field(" Axe", this.inspectorUi.Q<VisualElement>("axeVentouseInput"));
            this.axeVentouseInput.SetDOF(Vector3.one);

            this.axeVentouseInput.OnXChanged += (x, b) =>
            {
                var message = new SetAxeXVentouseRepairVentouseMessage { axeVentouseX = x };
                SketchAPI.SendMessageToComponents(message, this.Components, b);
            };
            this.axeVentouseInput.OnYChanged += (y, b) =>
            {
                var message = new SetAxeYVentouseRepairVentouseMessage { axeVentouseY = y };
                SketchAPI.SendMessageToComponents(message, this.Components, b);
            };
            this.axeVentouseInput.OnZChanged += (z, b) =>
            {
                var message = new SetAxeZVentouseRepairVentouseMessage { axeVentouseZ = z };
                SketchAPI.SendMessageToComponents(message, this.Components, b);
            };

            // Vis Name
            this.visNameInput = new CustomTextField(this.inspectorUi.Q<TextField>("visNameInput"));
            this.visNameInput.OnValueChanged += (value, b) =>
            {
                var message = new SetVisRepairVentouseMessage { visName = value };
                SketchAPI.SendMessageToComponents(message, this.Components, b);
            };

            // Axe Ventouse
            this.axeVisInput = new CustomVector3Field(" Axe", this.inspectorUi.Q<VisualElement>("axeVisInput"));
            this.axeVisInput.SetDOF(Vector3.one);

            this.axeVisInput.OnXChanged += (x, b) =>
            {
                var message = new SetAxeXVisRepairVentouseMessage { axeVisX = x };
                SketchAPI.SendMessageToComponents(message, this.Components, b);
            };
            this.axeVisInput.OnYChanged += (y, b) =>
            {
                var message = new SetAxeYVisRepairVentouseMessage { axeVisY = y };
                SketchAPI.SendMessageToComponents(message, this.Components, b);
            };
            this.axeVisInput.OnZChanged += (z, b) =>
            {
                var message = new SetAxeZVisRepairVentouseMessage { axeVisZ = z };
                SketchAPI.SendMessageToComponents(message, this.Components, b);
            };

            // Remove
            this.inspectorUi.Q<Button>("remove").clickable.clicked += () =>
            {
                UIManager.Instance.OpenDeleteComponentPopUp(this.Components[0], this.label);
            };
        }

        public override void UpdateUI()
        {
            // 1. Get values

            var dataSourceFieldValues = new List<int>();
            var dataEntryFieldValues = new List<string>();
            var ventouseNameValues = new List<string>();
            var axeVentouseValues = new List<Vector3>();
            var visNameValues = new List<string>();
            var axeVisValues = new List<Vector3>();

            foreach (AbstractComponent component in this.Components)
            {
                var repairVentouseMessage = component.GetInformation() as InformationRepairVentouseMessage;
                dataSourceFieldValues.Add(repairVentouseMessage.dataSourceId);
                dataEntryFieldValues.Add(repairVentouseMessage.dataEntryName);
                ventouseNameValues.Add(repairVentouseMessage.ventouseName);
                axeVentouseValues.Add(repairVentouseMessage.axeVentouse);
                visNameValues.Add(repairVentouseMessage.visName);
                axeVisValues.Add(repairVentouseMessage.axeVis);
            }

            //Update normal inputs
            this.ventouseNameInput.SetValue(ventouseNameValues);
            this.axeVentouseInput.SetValue(axeVentouseValues);
            this.visNameInput.SetValue(visNameValues);
            this.axeVisInput.SetValue(axeVisValues);

            //Updates dropdown
            this.dataSourceInput.ClearChoices();

            //2. Check all dataSources common available to all objects selected
            var sources = SketchAPI.CurrentItemsSelected[0].GetData().GetDataSourcesRecursively().ToList();

            foreach (AssetGraphPanel panel in SketchAPI.CurrentItemsSelected)
            {
                sources = sources.Intersect(panel.GetData().GetDataSourcesRecursively()).ToList();
            }

            DataSource possibleSourceSelected = null;

            //3. Add to the dropdown the common dataSources found
            foreach (DataSource source in sources.OrderBy(src => src.name))
            {
                this.dataSourceInput.AddChoice(source.name, source.id);
                if (source.id == dataSourceFieldValues[0])
                    possibleSourceSelected = source;
            }

            //4.Check if all current dataSources are the same
            bool areDataSourceTheSame = true;
            int prevValue = dataSourceFieldValues[0];

            for (int i = 1; i < dataSourceFieldValues.Count; i++)
            {
                int curr = dataSourceFieldValues[i];
                if (prevValue != curr)
                {
                    areDataSourceTheSame = false;
                    break;
                }

                prevValue = curr;
            }

            //5.If dataSource are the same, add the dataEntry options and display the dataEntrySelected if its the same.
            if (areDataSourceTheSame && prevValue != -1)
            {
                ///5.1
                this.dataSourceInput.SetValue(dataSourceFieldValues[0]);

                this.dataEntryInput.ClearChoices();

                if (possibleSourceSelected is GenericThing thing)
                {
                    SketchAPI.GetThingProperties(thing, () =>
                    {
                        foreach (DataEntry entry in thing.GetEntries(typeof(TBoolean)).OrderBy(ntry => ntry.Name))
                        {
                            this.dataEntryInput.AddChoices(entry.Name);
                        }
                    });
                }
                else
                {
                    SketchAPI.GetDataSourceProperties(possibleSourceSelected, () =>
                    {
                        if (possibleSourceSelected.entries != null)
                            foreach (KeyValuePair<string, DataEntry> entry in possibleSourceSelected.entries.OrderBy(ntry => ntry.Value.Name))
                            {
                                this.dataEntryInput.AddChoices(entry.Value.Name);
                            }
                    });
                }

                //5.2 Check if all dataEntryAre the same
                bool areDataEntryTheSame = true;
                string prevVal = dataEntryFieldValues[0];

                for (int i = 1; i < dataEntryFieldValues.Count; i++)
                {
                    string curr = dataEntryFieldValues[i];
                    if (curr != prevVal)
                    {
                        areDataEntryTheSame = false;
                        break;
                    }

                    prevVal = curr;
                }

                if (areDataEntryTheSame && prevVal != "")
                {
                    this.dataEntryInput.SetValue(prevVal);
                }
            }
        }

        public override void Hide()
        {
            base.Hide();
        }
    }
}