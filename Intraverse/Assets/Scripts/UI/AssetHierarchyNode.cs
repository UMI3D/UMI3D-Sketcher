using DigitalTwinMaker.UI;

public class AssetHierarchyNode : HierarchyNode
{

    public AssetGraphPanel assetPanel;

    public AssetHierarchyNode(CustomHierarchy hierarchy, AssetGraphPanel panel) : base(hierarchy, panel.GetName())
    {
        this.assetPanel = panel;
    }

    public override bool IsHidden()
    {
        return this.assetPanel.isHidden;
    }

    public override void ToggleHide()
    {
        this.assetPanel.ToggleHide();
    }

    public override void Hide()
    {
        base.Hide();
        SketchAPI.Hide(this.assetPanel);
    }

    public override void Show()
    {
        base.Show();
        SketchAPI.Show(this.assetPanel);
    }

    public override void Select()
    {
        base.Select();
        if (!this.assetPanel.isSelected)
            this.assetPanel.Select();
    }

    public override void UnSelect()
    {
        base.UnSelect();
        if (this.assetPanel.isSelected)
            this.assetPanel.UnSelect();
    }

    public override bool IsSelected()
    {
        return this.assetPanel.isSelected;
    }
}
