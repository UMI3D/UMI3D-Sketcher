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
            offsetInput = new CustomFloatField(this.inspectorUi.Q<TextField>("offsetInput"));

            offsetInput.OnValueChanged += (value, b) =>
            {
                var message = new SetOffsetRotateSingleMessage { offset = value };
                SketchAPI.SendMessageToComponents(message, Components, b);
            };

            // Axe
            axeField = new CustomVector3Field(" Axe", this.inspectorUi.Q<VisualElement>("axeInput"));
            axeField.SetDOF(Vector3.one);

            axeField.OnXChanged += (x, b) =>
            {
                var message = new SetAxeXRotateSingleMessage { axeX = x };
                SketchAPI.SendMessageToComponents(message, Components, b);
            };
            axeField.OnYChanged += (y, b) =>
            {
                var message = new SetAxeYRotateSingleMessage { axeY = y };
                SketchAPI.SendMessageToComponents(message, Components, b);
            };
            axeField.OnZChanged += (z, b) =>
            {
                var message = new SetAxeZRotateSingleMessage { axeZ = z };
                SketchAPI.SendMessageToComponents(message, Components, b);
            };

            // Rotation Center
            rotationCenterInput = new CustomVector2Field(" Rotation Center", this.inspectorUi.Q<VisualElement>("rotationCenterInput"));
            rotationCenterInput.SetDOF(Vector2.one);

            rotationCenterInput.OnXChanged += (x, b) =>
            {
                var message = new SetRotationCenterXRotateSingleMessage { rotationCenterX = x };
                SketchAPI.SendMessageToComponents(message, Components, b);
            };
            rotationCenterInput.OnYChanged += (y, b) =>
            {
                var message = new SetRotationCenterYRotateSingleMessage { rotationCenterY = y };
                SketchAPI.SendMessageToComponents(message, Components, b);
            };

            // DataSource
            dataSourceInput = new CustomDropdownMenu<int>("DataSource", inspectorUi.Q<VisualElement>("dataSource"), true);

            dataSourceInput.OnValueChanged += thingId =>
            {
                var message = new SetDataSourceAngleRotateSingleMessage { dataSourceId = thingId };
                SketchAPI.SendMessageToComponents(message, Components, true);
            };

            // DataEntry
            dataEntryInput = new CustomDropdownMenu<string>("DataEntry", inspectorUi.Q<VisualElement>("dataEntry"), true);

            dataEntryInput.OnValueChanged += dataEntryName =>
            {
                var message = new SetDataEntryAngleRotateSingleMessage { dataEntryName = dataEntryName };
                SketchAPI.SendMessageToComponents(message, Components, true);
            };

            // Remove
            inspectorUi.Q<Button>("remove").clickable.clicked += () =>
            {
                UIManager.Instance.OpenDeleteComponentPopUp(Components[0], label);
            };
        }

        private readonly List<Vector3> axeInputValues = new List<Vector3>();
        private readonly List<Vector3> axeWorldPositionValues = new List<Vector3>();
        public override void UpdateUI()
        {
            // 1. Get values
            axeInputValues.Clear();
            axeWorldPositionValues.Clear();
            var rotationCenterValues = new List<Vector2>();
            var offsetFieldValues = new List<float>();
            var dataSourceFieldValues = new List<int>();
            var dataEntryFieldValues = new List<string>();

            foreach (AbstractComponent component in Components)
            {
                var rotateSingleMessage = component.GetInformation() as InformationRotateSingleMessage;
                offsetFieldValues.Add(rotateSingleMessage.offset);
                axeInputValues.Add(rotateSingleMessage.axe);
                rotationCenterValues.Add(rotateSingleMessage.rotationCenter);
                dataSourceFieldValues.Add(rotateSingleMessage.dataSourceId);
                dataEntryFieldValues.Add(rotateSingleMessage.dataEntryName);
                axeWorldPositionValues.Add(rotateSingleMessage.axeWorldPosition);
            }

            axeField.SetValue(axeInputValues);
            rotationCenterInput.SetValue(rotationCenterValues);
            offsetInput.SetValue(offsetFieldValues);


            //Updates dropdown
            dataSourceInput.ClearChoices();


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
                dataSourceInput.AddChoice(source.name, source.id);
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
                dataSourceInput.SetValue(dataSourceFieldValues[0]);

                dataEntryInput.ClearChoices();

                if (possibleSourceSelected is GenericThing thing)
                {
                    SketchAPI.GetThingProperties(thing, () =>
                    {
                        foreach (DataEntry entry in thing.GetEntries(typeof(TSingleFloat)).OrderBy(ntry => ntry.Name))
                        {
                            dataEntryInput.AddChoices(entry.Name);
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
                                dataEntryInput.AddChoices(entry.Value.Name);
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
                    dataEntryInput.SetValue(prevVal);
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
                Vector3 direction = (panel.transform.right * axeInputValues[j].x + panel.transform.up * axeInputValues[j].y + panel.transform.forward * axeInputValues[j].z).normalized;
                Vector3 axePosition = axeWorldPositionValues[j];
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