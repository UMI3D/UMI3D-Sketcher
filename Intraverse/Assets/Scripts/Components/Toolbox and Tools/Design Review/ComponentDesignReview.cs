using DigitalTwinMaker.Scene;
using System;

[HiddenComponent(true, true)]
[AssetPath("Components/Design Review")]
[ComponentLabel("Design Review")]
public class ComponentDesignReview : ComponentToolBox
{
    public static ComponentDesignReview Instance = null;

    protected override AbstractComponent Clone_CreateEmptyComponent()
    {
        return new ComponentDesignReview();
    }

    public override void _Clone(AbstractComponent cloned)
    {

    }

    public override string GetMenuName()
    {
        return "Design Review";
    }

    public override ComponentToolBox GetSingleton()
    {
        return Instance;
    }

    public override Type GetToolBoxItemType()
    {
        return typeof(ComponentDesignReviewItem);
    }

    public override void SetSingleton(ComponentToolBox toolBox)
    {
        if ((Instance == null && (toolBox is ComponentDesignReview)) || toolBox == null)
            Instance = toolBox as ComponentDesignReview;
    }

    public override void Setup(IComponentCollection collection)
    {
        base.Setup(collection);

        /*
        SetToolboxToolBoxMessage msg = new SetToolboxToolBoxMessage();
        InformationEditionToolbox toolbox = new InformationEditionToolbox()
        {
            label = "Review Tools"
        };
        InformationGrabTool grab = new InformationGrabTool()
        {
            label = "Grab",
            type = typeof(GrabTool).ToString(),
            isHold = true
        };
        InformationAnnotationsTool annotations = new InformationAnnotationsTool()
        {
            label = "Annotations",
            type = typeof(AnnotationsTool).ToString()
        };

        toolbox.tools.Add(grab);
        toolbox.tools.Add(annotations);

        msg.toolboxes.Add(toolbox);

        ReceiveMessage(msg);
        */

        //isDefaultToolbox = true;
    }
}
