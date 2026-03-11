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
        this.ui = UIManager.Instance.layerSelectionItem.CloneTree();
        this.layerSelectionButton = this.ui.Q<Button>("layerSelectionButton");
        this.layerSelectionButton.clickable.clicked += () => UIManager.Instance.inspectorPanel.DisplayLayerContent(this);

        this.layerSettingButton = this.ui.Q<Button>("layerSettingButton");

        this.layerDeleteButton = this.ui.Q<Button>("layerDeleteButton");
        this.layerDeleteButton.clickable.clicked += () => SketchAPI.RemoveLayer(this.layer);
    }

    public List<AbstractAsset> GetAssets()
    {
        return this.layer.assets;
    }

    public void SetLayer(Layer layer)
    {
        this.layerSelectionButton.text = layer.name + " [" + layer.assets.Count + "]";

        this.layer = layer;
    }

    public string GetName() { return this.layer.name; }
}
