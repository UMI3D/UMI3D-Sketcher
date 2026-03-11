using DigitalTwinMaker;
using System;
using System.Collections.Generic;
using System.Linq;
using umi3d.edk;
using umi3d.edk.interaction;

public class EditionToolbox
{
    #region Fields

    protected string label;

    public int id;

    protected bool isUMI3DCounterpartSet = false;
    protected GlobalTool deployedTool = null;

    private readonly Dictionary<int, EditionTool> editionTools = new Dictionary<int, EditionTool>();
    private readonly List<int> orderTools = new List<int>();

    #endregion

    #region Methods

    public EditionToolbox(ComponentToolBox componentToolbox, string label = null, int id = -1)
    {
        if (id == -1)
            this.id = componentToolbox.GetNewId();
        else
            this.id = id;

        this.label = label;
    }

    public List<Operation> SetInformation(ComponentToolBox componentToolbox, InformationEditionToolbox information)
    {
        var operations = new List<Operation>();

        label = information.label ?? "EMPTY TOOL NAME";

        if (IsUMI3DCounterpartSet())
        {
            deployedTool.Display.name = label;
        }

        // Create new tool or modify tool.
        var ids = editionTools.Keys.ToList();
        foreach (InformationEditionTool infoTool in information.tools)
        {
            if (infoTool.id != -1 && editionTools.ContainsKey(infoTool.id))
            {
                operations.AddRange(editionTools[infoTool.id].SetInformation(componentToolbox, infoTool));
                ids.Remove(infoTool.id);
            }
            else
            {
                bool b = false;
                foreach (System.Type type in TwinPlayer.GetEnumerableOfType<EditionTool>())
                {
                    if (type.ToString().CompareTo(infoTool.type) == 0)
                    {
                        var tool = (EditionTool)Activator.CreateInstance(type, componentToolbox, infoTool.label, infoTool.id);

                        operations.AddRange(tool.SetInformation(componentToolbox, infoTool));

                        if (IsUMI3DCounterpartSet())
                            operations.AddRange(tool.SetUMI3DInteraction(componentToolbox, this));

                        editionTools.Add(tool.id, tool);
                        orderTools.Add(tool.id);
                        infoTool.id = tool.id;

                        b = true;
                        break;
                    }
                }

                if (!b)
                {
                    if (string.IsNullOrEmpty(infoTool.type)) // It means an empty tool
                    {
                        EditionTool tool = new EmptyTool(componentToolbox, infoTool.label, infoTool.id);

                        operations.AddRange(tool.SetInformation(componentToolbox, infoTool));

                        editionTools.Add(tool.id, tool);
                        orderTools.Add(tool.id);
                        infoTool.id = tool.id;
                    }
                    else
                    {
                        DigitalTwinMaker.Console.Log("The tool type <b>" + infoTool.type + "</b> couldn't be found in DTM. Please check that your toolbox is not broken.", LOG_SEVERITY.Medium, true);
                    }
                }
            }
        }

        // If ids left, it means the tool has been deleted.

        if (ids.Count > 0)
        {
            foreach (int id in ids)
            {
                EditionTool tool = editionTools[id];

                if (tool.isDefault && componentToolbox.GetDefaultTool() == tool)
                    operations.AddRange(componentToolbox.SetDefaultTool(-1, false));

                foreach (UMI3DUser user in UMI3DServer.Instance.Users())
                {
                    if (tool.IsDeployed(user))
                        operations.AddRange(tool.Undeploy(componentToolbox, user));
                }

                if (tool.IsUMI3DInteractionSet())
                    operations.AddRange(tool.UnsetUMI3DInteraction(componentToolbox, this));

                editionTools.Remove(id);
                orderTools.Remove(id);
            }
        }

        // Check if order has changed

        bool hasChanged = false;
        for (int i = 0; i < orderTools.Count; i++)
        {
            if (orderTools[i] != information.tools[i].id)
                hasChanged = true;
        }

        if (hasChanged)
        {
            orderTools.Clear();
            foreach (InformationEditionTool infoTool in information.tools)
                orderTools.Add(infoTool.id);

            foreach (EditionTool tool in editionTools.Values)
                operations.AddRange(tool.UnsetUMI3DInteraction(componentToolbox, this));

            foreach (int id in orderTools)
                if (editionTools[id].GetType() != typeof(EmptyTool))
                    operations.AddRange(editionTools[id].SetUMI3DInteraction(componentToolbox, this));
        }

        return operations;
    }

    public InformationEditionToolbox GetInformation()
    {
        var information = new InformationEditionToolbox()
        {
            id = id,
            label = label
        };

        foreach (int id in orderTools)
            information.tools.Add(editionTools[id].GetInformation());

        return information;
    }

    public GlobalTool GetUMI3DTool()
    {
        return deployedTool;
    }

    public List<Operation> SetUMI3DCounterpart(ComponentToolBox componentToolbox)
    {
        var operations = new List<Operation>();

        if (IsUMI3DCounterpartSet())
            return operations;

        isUMI3DCounterpartSet = true;

        if (!componentToolbox.IsFlat())
        {
            deployedTool = componentToolbox.AddUMI3DTool<GlobalTool>();
            deployedTool.Display.name = label;

            operations.Add(componentToolbox.GetToolbox().objectTools.Add(deployedTool));
        }

        foreach (int id in orderTools)
            if (editionTools[id].GetType() != typeof(EmptyTool))
                operations.AddRange(editionTools[id].SetUMI3DInteraction(componentToolbox, this));

        return operations;
    }

    public List<Operation> RemoveUMI3DCounterpart(ComponentToolBox componentToolbox)
    {
        var operations = new List<Operation>();

        if (!IsUMI3DCounterpartSet())
            return operations;

        isUMI3DCounterpartSet = false;

        foreach (EditionTool tool in editionTools.Values)
            operations.AddRange(tool.UnsetUMI3DInteraction(componentToolbox, this));

        if (!componentToolbox.IsFlat())
        {
            operations.Add(componentToolbox.GetToolbox().objectTools.Remove(deployedTool));

            componentToolbox.RemoveUMI3DTool(deployedTool);
        }

        return operations;
    }

    public List<Operation> GetRemovedFromToolbox(ComponentToolBox componentToolbox)
    {
        List<Operation> operations = RemoveUMI3DCounterpart(componentToolbox);

        foreach (EditionTool tool in editionTools.Values)
        {
            if (tool.isDefault && componentToolbox.GetDefaultTool() == tool)
                operations.AddRange(componentToolbox.SetDefaultTool(-1, false));

            foreach (UMI3DUser user in UMI3DServer.Instance.Users())
            {
                if (tool.IsDeployed(user))
                    operations.AddRange(tool.Undeploy(componentToolbox, user));
            }

            if (tool.IsUMI3DInteractionSet())
                operations.AddRange(tool.UnsetUMI3DInteraction(componentToolbox, this));
        }

        return operations;
    }

    public bool IsUMI3DCounterpartSet()
    {
        return isUMI3DCounterpartSet;
    }

    public EditionTool GetEditionTool(int editionToolId)
    {
        return editionTools.ContainsKey(editionToolId) ? editionTools[editionToolId] : null;
    }

    public Operation AddUMI3DInteraction(AbstractInteraction interaction, ComponentToolBox componentToolbox)
    {
        if (componentToolbox.IsFlat())
            return componentToolbox.GetTool().objectInteractions.Add(interaction);
        else
            return deployedTool.objectInteractions.Add(interaction);
    }

    public Operation RemoveUMI3DInteraction(AbstractInteraction interaction, ComponentToolBox componentToolbox)
    {
        if (componentToolbox.IsFlat())
            return componentToolbox.GetTool().objectInteractions.Remove(interaction);
        else
            return deployedTool.objectInteractions.Remove(interaction);
    }

    #endregion
}

public class InformationEditionToolbox : AbstractComponentMessage
{
    public int id = -1;
    public string label = null;

    public List<InformationEditionTool> tools = new List<InformationEditionTool>();
}