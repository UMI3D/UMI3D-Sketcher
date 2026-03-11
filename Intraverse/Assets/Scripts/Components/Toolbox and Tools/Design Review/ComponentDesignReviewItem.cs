using DigitalTwinMaker.Scene;

[HiddenComponent(true, true)]
[AssetPath("Components/Design Review")]
[ComponentLabel("Design Review Item")]
public class ComponentDesignReviewItem : ComponentToolBoxItem
{

    protected override AbstractComponent Clone_CreateEmptyComponent()
    {
        return new ComponentDesignReviewItem();
    }

    public override void _Clone(AbstractComponent cloned)
    {

    }

    public override ComponentToolBox GetToolBoxSingleton()
    {
        return ComponentDesignReview.Instance;
    }
}
