using DigitalTwinMaker.Scene;
using DigitalTwinMaker.UI;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;

namespace DigitalTwinMaker.ComponentInspector
{
    public class ComponentCustomLayersInspector : AbstractModifierInspector
    {
        private List<string> layers;
        private readonly VisualTreeAsset layerEntry;
        private VisualElement layersContainer;
        private VisualElement addLayersContainer;
        private Button openLayerMenu;
        private Button addLayerButton;
        private ScrollView addLayersScrollview;
        private static string layerToFocus;

        public ComponentCustomLayersInspector(string label, string type, List<AbstractComponent> components) : base(label, type, components)
        {
            this.layerEntry = ComponentInspectorManager.Instance.FindComponentsUI(type + "Entry").inspectorUI;
            Debug.Assert(this.layerEntry != null);
        }

        public override void BindUI()
        {
            this.layersContainer = this.inspectorUi.Q<VisualElement>("layersContainer");
            Debug.Assert(this.layersContainer != null);

            this.addLayersContainer = this.inspectorUi.Q<VisualElement>("addLayersContainer");
            this.addLayersContainer.style.display = DisplayStyle.None;

            this.addLayersScrollview = this.inspectorUi.Q<ScrollView>("addLayersScrollview");

            this.addLayerButton = this.inspectorUi.Q<Button>("addLayerButton");
            this.addLayerButton.clickable.clicked += () =>
            {
                CloseMenuAndAddLayer(GetUniqueNewLayerName("New Layer"), true);
            };

            this.openLayerMenu = this.inspectorUi.Q<Button>("openLayerMenu");
            this.openLayerMenu.clickable.clicked += () =>
            {
                if (this.addLayersContainer.style.display == DisplayStyle.None)
                {
                    this.addLayersContainer.style.display = DisplayStyle.Flex;

                    this.addLayersScrollview.Clear();

                    foreach (Layer layer in SketchAPI.GetLayers())
                    {
                        if (!this.layers.Contains(layer.name))
                        {
                            var layerButton = new Button { text = layer.name + " [" + layer.assets.Count + "]" };
                            layerButton.clickable.clicked += () =>
                            {
                                CloseMenuAndAddLayer(layer.name, false);
                            };
                            this.addLayersScrollview.Add(layerButton);
                        }
                    }
                }
                else
                    this.addLayersContainer.style.display = DisplayStyle.None;
            };

            this.inspectorUi.Q<Button>("remove").clickable.clicked += () =>
            {
                UIManager.Instance.OpenDeleteComponentPopUp(this.Components[0], this.label);
            };

            this.inspectorUi.Q<VisualElement>("unity-content").RegisterCallback<MouseDownEvent>(e =>
            {
                if (e.clickCount == 1)
                {
                    this.addLayersContainer.style.display = DisplayStyle.None;
                }
            });
        }

        private void CloseMenuAndAddLayer(string name, bool isNewLayer)
        {
            AbstractComponentMessage message;
            if (isNewLayer)
            {
                layerToFocus = name;

                SketchAPI.CreateLayer(name);
            }

            message = new AddLayerCustomLayersMessage { layerName = name };

            SketchAPI.SendMessageToComponents(message, this.Components, true);

            this.addLayersContainer.style.display = DisplayStyle.None;

        }

        private string GetUniqueNewLayerName(string newName)
        {
            string res = newName;
            var currentLayers = SketchAPI.GetLayers().ToList();

            if (currentLayers.Count(l => l.name == res) > 0)
            {
                int i = 1;
                string prefix = "(1)";
                while (currentLayers.Count(l => l.name == res + prefix) > 0)
                {
                    i++;
                    prefix = "(" + i.ToString() + ")";
                }

                res += prefix;
            }

            return res;
        }

        public override void UpdateUI()
        {
            this.layers = new List<string>();
            this.layersContainer.Clear();

            for (int i = 0; i < this.Components.Count; i++)
            {
                var componentInfo = this.Components[i].GetInformation() as InformationCustomLayersMessage;
                if (i == 0)
                    this.layers.AddRange(componentInfo.layers);
                else
                {
                    this.layers = this.layers.Intersect(componentInfo.layers).ToList();
                    if (this.layers.Count == 0)
                        break;
                }
            }

            if (this.layers.Count > 0)
            {
                IEnumerable<Layer> currentLayers = SketchAPI.GetLayers();

                foreach (string layerName in this.layers)
                {
                    Layer associatedlayer = currentLayers.ToList().Find(l => l.name == layerName);
                    if (associatedlayer == null)
                        continue;

                    VisualElement entry = NewLayerEntry(associatedlayer);
                    this.layersContainer.Add(entry);

                    if (layerName == layerToFocus)
                    {
                        layerToFocus = "";
                        entry.Q<TextField>("layerNameInput").Focus();
                    }
                }
            }
        }

        private VisualElement NewLayerEntry(Layer layer)
        {
            VisualElement entry = this.layerEntry.CloneTree();
            TextField layerNameInput = entry.Q<TextField>("layerNameInput");
            layerNameInput.value = layer.name;

            layerNameInput.RegisterCallback<FocusOutEvent>(e =>
            {
                if (layerNameInput.value != layer.name) // it previous name
                {
                    string newName = layerNameInput.value;
                    string uniqueName = GetUniqueNewLayerName(newName);
                    if (newName != GetUniqueNewLayerName(newName))
                    {
                        newName = uniqueName;
                    }

                    layerNameInput.value = newName;
                    SketchAPI.RenameLayer(layer, newName);
                }
            });

            Button removeLayerButton = entry.Q<Button>("removeLayerButton");
            removeLayerButton.clickable.clicked += () =>
            {
                var message = new RemoveLayerCustomLayersMessage { layerName = layerNameInput.value };
                SketchAPI.SendMessageToComponents(message, this.Components, true);
            };

            return entry;
        }
    }
}