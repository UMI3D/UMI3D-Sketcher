using DigitalTwinMaker.UI;

public class AssetHierarchyNode : HierarchyNode
{

    public AssetGraphPanel assetPanel;

    public AssetHierarchyNode(CustomHierarchy hierarchy, AssetGraphPanel panel) : base(hierarchy, panel.GetName())
    {
        assetPanel = panel;
    }

    public override bool IsHidden()
    {
        return assetPanel.isHidden;
    }

    public override void ToggleHide()
    {
        assetPanel.ToggleHide();
    }

    public override void Hide()
    {
        base.Hide();
        SketchAPI.Hide(assetPanel);
    }

    public override void Show()
    {
        base.Show();
        SketchAPI.Show(assetPanel);
    }

    public override void Select()
    {
        base.Select();
        if (!assetPanel.isSelected)
            assetPanel.Select();
    }

    public override void UnSelect()
    {
        base.UnSelect();
        if (assetPanel.isSelected)
            assetPanel.UnSelect();
    }


    public override bool IsSelected()
    {
        return assetPanel.isSelected;
    }
}
