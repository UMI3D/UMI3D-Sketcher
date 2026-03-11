using DigitalTwinMaker.Scene;
using DigitalTwinMaker.UI;
using System.Collections.Generic;
using UnityEngine.UIElements;

public class LayerGraphPanel
{
    public VisualElement ui;
    private Button layerSelectionButton;
    private Button layerSettingButton;
    private Button layerDeleteButton;

    private Layer layer;

    public LayerGraphPanel(Layer layer)
    {
        GenerateUI();
        SetLayer(layer);
    }

    private void GenerateUI()
    {
        ui = UIManager.Instance.layerSelectionItem.CloneTree();
        layerSelectionButton = ui.Q<Button>("layerSelectionButton");
        layerSelectionButton.clickable.clicked += () => UIManager.Instance.inspectorPanel.DisplayLayerContent(this);

        layerSettingButton = ui.Q<Button>("layerSettingButton");

        layerDeleteButton = ui.Q<Button>("layerDeleteButton");
        layerDeleteButton.clickable.clicked += () => SketchAPI.RemoveLayer(layer);
    }

    public List<AbstractAsset> GetAssets()
    {
        return layer.assets;
    }

    public void SetLayer(Layer layer)
    {
        layerSelectionButton.text = layer.name + " [" + layer.assets.Count + "]";

        this.layer = layer;
    }

    public string GetName() { return layer.name; }
}
