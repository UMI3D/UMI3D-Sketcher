using DigitalTwinMaker.UI;

public class CustomHierarchyNode : HierarchyNode
{
    public CustomHierarchyNode(CustomHierarchy hierarchy, string name) : base(hierarchy, name)
    {

    }

    public override bool IsHidden()
    {
        return isHidden;
    }


    public override void ToggleHide()
    {
        if (isHidden)
            Show();
        else
            Hide();
    }

}
