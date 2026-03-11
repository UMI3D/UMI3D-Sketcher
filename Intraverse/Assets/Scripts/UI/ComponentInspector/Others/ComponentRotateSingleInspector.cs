using DigitalTwinMaker.Inspector;
using DigitalTwinMaker.Scene;
using DigitalTwinMaker.UI;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;

namespace DigitalTwinMaker.ComponentInspector
{
    public class ComponentRotateSingleInspector : AbstractModifierInspector
    {
        private CustomVector3Field axeField;
        private CustomVector2Field rotationCenterInput;

        private CustomFloatField offsetInput;

        private CustomDropdownMenu<int> dataSourceInput;
        private CustomDropdownMenu<string> dataEntryInput;

        public ComponentRotateSingleInspector(string label, string type, List<AbstractComponent> components) : base(label, type, components)
        {
        }

        public override void BindUI()
        {
            // Offset
            this.offsetInput = new CustomFloatField(this.inspectorUi.Q<TextField>("offsetInput"));

            this.offsetInput.OnValueChanged += (value, b) =>
            {
                var message = new SetOffsetRotateSingleMessage { offset = value };
                SketchAPI.SendMessageToComponents(message, this.Components, b);
            };

            // Axe
            this.axeField = new CustomVector3Field(" Axe", this.inspectorUi.Q<VisualElement>("axeInput"));
            this.axeField.SetDOF(Vector3.one);

            this.axeField.OnXChanged += (x, b) =>
            {
                var message = new SetAxeXRotateSingleMessage { axeX = x };
                SketchAPI.SendMessageToComponents(message, this.Components, b);
            };
            this.axeField.OnYChanged += (y, b) =>
            {
                var message = new SetAxeYRotateSingleMessage { axeY = y };
                SketchAPI.SendMessageToComponents(message, this.Components, b);
            };
            this.axeField.OnZChanged += (z, b) =>
            {
                var message = new SetAxeZRotateSingleMessage { axeZ = z };
                SketchAPI.SendMessageToComponents(message, this.Components, b);
            };

            // Rotation Center
            this.rotationCenterInput = new CustomVector2Field(" Rotation Center", this.inspectorUi.Q<VisualElement>("rotationCenterInput"));
            this.rotationCenterInput.SetDOF(Vector2.one);

            this.rotationCenterInput.OnXChanged += (x, b) =>
            {
                var message = new SetRotationCenterXRotateSingleMessage { rotationCenterX = x };
                SketchAPI.SendMessageToComponents(message, this.Components, b);
            };
            this.rotationCenterInput.OnYChanged += (y, b) =>
            {
                var message = new SetRotationCenterYRotateSingleMessage { rotationCenterY = y };
                SketchAPI.SendMessageToComponents(message, this.Components, b);
            };

            // DataSource
            this.dataSourceInput = new CustomDropdownMenu<int>("DataSource", this.inspectorUi.Q<VisualElement>("dataSource"), true);

            this.dataSourceInput.OnValueChanged += thingId =>
            {
                var message = new SetDataSourceAngleRotateSingleMessage { dataSourceId = thingId };
                SketchAPI.SendMessageToComponents(message, this.Components, true);
            };

            // DataEntry
            this.dataEntryInput = new CustomDropdownMenu<string>("DataEntry", this.inspectorUi.Q<VisualElement>("dataEntry"), true);

            this.dataEntryInput.OnValueChanged += dataEntryName =>
            {
                var message = new SetDataEntryAngleRotateSingleMessage { dataEntryName = dataEntryName };
                SketchAPI.SendMessageToComponents(message, this.Components, true);
            };

            // Remove
            this.inspectorUi.Q<Button>("remove").clickable.clicked += () =>
            {
                UIManager.Instance.OpenDeleteComponentPopUp(this.Components[0], this.label);
            };
        }

        private readonly List<Vector3> axeInputValues = new();
        private readonly List<Vector3> axeWorldPositionValues = new();
        public override void UpdateUI()
        {
            // 1. Get values
            this.axeInputValues.Clear();
            this.axeWorldPositionValues.Clear();
            var rotationCenterValues = new List<Vector2>();
            var offsetFieldValues = new List<float>();
            var dataSourceFieldValues = new List<int>();
            var dataEntryFieldValues = new List<string>();

            foreach (AbstractComponent component in this.Components)
            {
                var rotateSingleMessage = component.GetInformation() as InformationRotateSingleMessage;
                offsetFieldValues.Add(rotateSingleMessage.offset);
                this.axeInputValues.Add(rotateSingleMessage.axe);
                rotationCenterValues.Add(rotateSingleMessage.rotationCenter);
                dataSourceFieldValues.Add(rotateSingleMessage.dataSourceId);
                dataEntryFieldValues.Add(rotateSingleMessage.dataEntryName);
                this.axeWorldPositionValues.Add(rotateSingleMessage.axeWorldPosition);
            }

            this.axeField.SetValue(this.axeInputValues);
            this.rotationCenterInput.SetValue(rotationCenterValues);
            this.offsetInput.SetValue(offsetFieldValues);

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
                        foreach (DataEntry entry in thing.GetEntries(typeof(TSingleFloat)).OrderBy(ntry => ntry.Name))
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

                //5.2 Check if all dataEntry are the same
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

        public override void Display(VisualElement parent)
        {
            base.Display(parent);
            GizmoDrawer.AddGizmoToDraw(DisplayGizmoAxe);
        }

        public override void Hide()
        {
            base.Hide();

            GizmoDrawer.RemoveGizmoToDraw(DisplayGizmoAxe);
        }

        private void DisplayGizmoAxe()
        {
            GizmoDrawer.DefaultMaterial.SetPass(0);
            GL.Begin(GL.LINES);
            GL.Color(Color.red);

            int j = 0;
            foreach (AssetGraphPanel panel in SketchAPI.CurrentItemsSelected)
            {
                Vector3 direction = (panel.transform.right * this.axeInputValues[j].x + panel.transform.up * this.axeInputValues[j].y + panel.transform.forward * this.axeInputValues[j].z).normalized;
                Vector3 axePosition = this.axeWorldPositionValues[j];
                j++;

                Vector3 startPoint = axePosition - direction * .5f;
                Vector3 endPoint = axePosition + direction * .5f;

                float dotWidth = .05f;
                float spaceWidth = .05f;

                int nbOfDots = (int)((endPoint - startPoint).magnitude / (dotWidth + spaceWidth));

                for (int i = 0; i < nbOfDots; i++)
                {
                    Vector3 start = startPoint + i * (dotWidth + spaceWidth) * direction;
                    GL.Vertex(start);
                    GL.Vertex(start + direction.normalized * dotWidth);
                }
            }

            GL.End();
        }
    }
}