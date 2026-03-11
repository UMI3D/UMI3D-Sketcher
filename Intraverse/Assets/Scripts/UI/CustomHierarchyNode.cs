using DigitalTwinMaker.UI;

public class CustomHierarchyNode : HierarchyNode
{
    public CustomHierarchyNode(CustomHierarchy hierarchy, string name) : base(hierarchy, name)
    {

    }

    public override bool IsHidden()
    {
        return this.isHidden;
    }

    public override void ToggleHide()
    {
        if (this.isHidden)
            Show();
        else
            Hide();
    }
}
