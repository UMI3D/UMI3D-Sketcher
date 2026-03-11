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
            layerEntry = ComponentInspectorManager.Instance.FindComponentsUI(type + "Entry").inspectorUI;
            Debug.Assert(layerEntry != null);
        }

        public override void BindUI()
        {
            layersContainer = this.inspectorUi.Q<VisualElement>("layersContainer");
            Debug.Assert(layersContainer != null);

            addLayersContainer = this.inspectorUi.Q<VisualElement>("addLayersContainer");
            addLayersContainer.style.display = DisplayStyle.None;

            addLayersScrollview = this.inspectorUi.Q<ScrollView>("addLayersScrollview");

            addLayerButton = this.inspectorUi.Q<Button>("addLayerButton");
            addLayerButton.clickable.clicked += () =>
            {
                CloseMenuAndAddLayer(GetUniqueNewLayerName("New Layer"), true);
            };

            openLayerMenu = this.inspectorUi.Q<Button>("openLayerMenu");
            openLayerMenu.clickable.clicked += () =>
            {
                if (addLayersContainer.style.display == DisplayStyle.None)
                {
                    addLayersContainer.style.display = DisplayStyle.Flex;

                    addLayersScrollview.Clear();

                    foreach (Layer layer in SketchAPI.GetLayers())
                    {
                        if (!layers.Contains(layer.name))
                        {
                            var layerButton = new Button { text = layer.name + " [" + layer.assets.Count + "]" };
                            layerButton.clickable.clicked += () =>
                            {
                                CloseMenuAndAddLayer(layer.name, false);
                            };
                            addLayersScrollview.Add(layerButton);
                        }
                    }
                }
                else
                    addLayersContainer.style.display = DisplayStyle.None;
            };

            inspectorUi.Q<Button>("remove").clickable.clicked += () =>
            {
                UIManager.Instance.OpenDeleteComponentPopUp(Components[0], label);
            };

            inspectorUi.Q<VisualElement>("unity-content").RegisterCallback<MouseDownEvent>(e =>
            {
                if (e.clickCount == 1)
                {
                    addLayersContainer.style.display = DisplayStyle.None;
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

            SketchAPI.SendMessageToComponents(message, Components, true);

            addLayersContainer.style.display = DisplayStyle.None;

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
            layers = new List<string>();
            layersContainer.Clear();


            for (int i = 0; i < Components.Count; i++)
            {
                var componentInfo = Components[i].GetInformation() as InformationCustomLayersMessage;
                if (i == 0)
                    layers.AddRange(componentInfo.layers);
                else
                {
                    layers = layers.Intersect(componentInfo.layers).ToList();
                    if (layers.Count == 0)
                        break;
                }
            }

            if (layers.Count > 0)
            {
                IEnumerable<Layer> currentLayers = SketchAPI.GetLayers();

                foreach (string layerName in layers)
                {
                    Layer associatedlayer = currentLayers.ToList().Find(l => l.name == layerName);
                    if (associatedlayer == null)
                        continue;

                    VisualElement entry = NewLayerEntry(associatedlayer);
                    layersContainer.Add(entry);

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
            VisualElement entry = layerEntry.CloneTree();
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
                SketchAPI.SendMessageToComponents(message, Components, true);
            };

            return entry;
        }
    }
}