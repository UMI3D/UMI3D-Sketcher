using System.Collections.Generic;
using umi3d.edk;
using umi3d.edk.interaction;

public class EmptyTool : EditionTool
{

    public EmptyTool(ComponentToolBox componentToolbox, string label = null, int id = -1)
        : base(componentToolbox, label, id)
    {

    }

    public override List<Operation> SetupInteraction(UMI3DEvent interaction)
    {
        interaction.Display.name = this.label;

        return new List<Operation>();
    }

    public override List<Operation> Deploy(ComponentToolBox componentToolbox, ComponentToolBoxItem componentToolboxItem, UMI3DUser user)
    {
        return new List<Operation>();
    }

    public override List<Operation> Undeploy(ComponentToolBox componentToolbox, ComponentToolBoxItem componentToolboxItem, UMI3DUser user)
    {
        return new List<Operation>();
    }

    protected override InformationEditionTool CreateInformation()
    {
        return new InformationEditionTool();
    }
}