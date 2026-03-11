using DigitalTwinMaker;
using DigitalTwinMaker.Scene;
using System;
using System.Collections.Generic;
using umi3d.edk;
using umi3d.edk.collaboration;
using umi3d.edk.interaction;
using UnityEngine;

public class ToolLabel : Attribute
{
    private string label;

    public ToolLabel(string label)
    {
        this.label = label;
    }

    public virtual string Label
    {
        get => this.label;

        set => this.label = value;
    }
}

public abstract class EditionTool
{
    #region Field

    /// <summary>
    /// Unique tool id.
    /// </summary>
    public int id;

    /// <summary>
    /// Tool name.
    /// </summary>
    protected string label;

    /// <summary>
    /// Stores if the tool is deploeyd for a given <see cref="UMI3DUser"/>.
    /// </summary>
    protected Dictionary<UMI3DUser, bool> isDeployedForUser = new();

    /// <summary>
    /// Is this tool added to the global toolbox.
    /// </summary>
    protected bool isUMI3DInteractionSet = false;

    /// <summary>
    // Interaction to switch to this tool.
    /// </summary>
    protected UMI3DEvent deployedInteraction = null;

    /// <summary>
    /// Is this tool the default deployed tool ?
    /// </summary>
    public bool isDefault = false;

    #endregion

    #region Methods

    /// <summary>
    /// Constructor
    /// </summary>
    /// <param name="componentToolbox"></param>
    /// <param name="label"></param>
    /// <param name="id"></param>
    public EditionTool(ComponentToolBox componentToolbox, string label = null, int id = -1)
    {
        if (id == -1)
            this.id = componentToolbox.GetNewId();
        else
            this.id = id;

        this.label = label;
    }

    public virtual List<Operation> SetInformation(ComponentToolBox componentToolbox, InformationEditionTool information)
    {
        this.label = information.label ?? "NULL TOOLBOX NAME";

        List<Operation> operations = (!this.isDefault && information.isDefault) ? componentToolbox.SetDefaultTool(this.id, false) : new List<Operation>();

        this.isDefault = information.isDefault;

        return operations;
    }

    /// <summary>
    /// Create an information to describe the current state of the tool.
    /// </summary>
    /// <returns></returns>
    protected abstract InformationEditionTool CreateInformation();

    /// <summary>
    /// Returns an inforamtion which decribe the tool.
    /// </summary>
    /// <returns></returns>
    public InformationEditionTool GetInformation()
    {
        InformationEditionTool information = CreateInformation();

        information.id = this.id;
        information.label = this.label;
        information.type = GetType().ToString();
        if (information.type.CompareTo(typeof(EmptyTool).ToString()) == 0)
            information.type = "";

        information.isDefault = this.isDefault;

        return information;
    }

    /// <summary>
    /// Getter for <see cref="isUMI3DInteractionSet"/>.
    /// </summary>
    /// <returns></returns>
    public bool IsUMI3DInteractionSet()
    {
        return this.isUMI3DInteractionSet;
    }

    /// <summary>
    /// Is this tool deployed for <paramref name="user"/> ?
    /// </summary>
    /// <param name="user"></param>
    /// <returns></returns>
    public bool IsDeployed(UMI3DUser user)
    {
        if (this.isDeployedForUser.TryGetValue(user, out bool b))
            return b;

        return false;
    }

    /// <summary>
    /// Sets deployed state for a given <paramref name="user"/>.
    /// </summary>
    /// <param name="b"></param>
    /// <param name="user"></param>
    public void SetDeployed(bool b, UMI3DUser user)
    {
        this.isDeployedForUser[user] = b;
    }

    /// <summary>
    /// Sets up <see cref="deployedInteraction"/>.
    /// </summary>
    /// <param name="interaction"></param>
    /// <returns></returns>
    public abstract List<Operation> SetupInteraction(UMI3DEvent interaction);

    /// <summary>
    /// Sets <see cref="deployedInteraction"/>.
    /// </summary>
    /// <param name="componentToolbox"></param>
    /// <param name="toolbox"></param>
    /// <returns></returns>
    public List<Operation> SetUMI3DInteraction(ComponentToolBox componentToolbox, EditionToolbox toolbox)
    {
        var operations = new List<Operation>();

        if (IsUMI3DInteractionSet())
            return operations;

        this.isUMI3DInteractionSet = true;

        this.deployedInteraction = componentToolbox.AddUMI3DInteraction<UMI3DEvent>();
        operations.Add(this.deployedInteraction.GetLoadEntity());
        this.deployedInteraction.onTrigger.AddListener((AbstractInteraction.InteractionEventContent interaction) => OnPick(interaction, componentToolbox));
        operations.AddRange(SetupInteraction(this.deployedInteraction));

        operations.Add(toolbox.AddUMI3DInteraction(this.deployedInteraction, componentToolbox));

        return operations;
    }

    public List<Operation> UnsetUMI3DInteraction(ComponentToolBox componentToolbox, EditionToolbox toolbox)
    {
        var operations = new List<Operation>();

        if (!IsUMI3DInteractionSet())
            return operations;

        this.isUMI3DInteractionSet = false;

        componentToolbox.RemoveUMI3DInteraction(this.deployedInteraction);

        operations.Add(toolbox.RemoveUMI3DInteraction(this.deployedInteraction, componentToolbox));

        this.deployedInteraction = null;

        return operations;
    }

    private float timeLastPick = 0f;

    /// <summary>
    /// Deployes or undeployes the tool when <see cref="deployedInteraction"/> is triggered.
    /// </summary>
    /// <param name="interaction"></param>
    /// <param name="componentToolbox"></param>
    public void OnPick(AbstractInteraction.InteractionEventContent interaction, ComponentToolBox componentToolbox)
    {
        if (Time.realtimeSinceStartup - this.timeLastPick < 0.5f) // Added for the double trigger bug on UMI3D SDK
            return;

        this.timeLastPick = Time.realtimeSinceStartup;

        Transaction transaction = TransactionHelper.Create(true);

        if (IsDeployed(interaction.user))
        {
            transaction.AddIfNotNull(componentToolbox.UndeployTool(this, interaction.user));
        }
        else
        {
            transaction.AddIfNotNull(componentToolbox.DeployTool(this, interaction.user));
        }

        TransactionHelper.Dispatch(transaction);
    }

    /// <summary>
    /// Deploys the tool for <paramref name="user"/>/
    /// </summary>
    /// <param name="componentToolbox"></param>
    /// <param name="user"></param>
    /// <returns></returns>
    public List<Operation> Deploy(ComponentToolBox componentToolbox, UMI3DUser user)
    {
        var operations = new List<Operation>();

        if (IsDeployed(user))
            return operations;

        SetDeployed(true, user);

        foreach (ComponentToolBoxItem item in componentToolbox.GetAllItems())
            operations.AddRange(Deploy(componentToolbox, item, user));

        return operations;
    }

    /// <summary>
    /// Undeploys the tool for <paramref name="user"/>.
    /// </summary>
    /// <param name="componentToolbox"></param>
    /// <param name="user"></param>
    /// <returns></returns>
    public List<Operation> Undeploy(ComponentToolBox componentToolbox, UMI3DUser user)
    {
        var operations = new List<Operation>();

        if (!IsDeployed(user))
            return operations;

        SetDeployed(false, user);

        foreach (ComponentToolBoxItem item in componentToolbox.GetAllItems())
            operations.AddRange(Undeploy(componentToolbox, item, user));

        return operations;
    }

    /// <summary>
    /// Implements the tool deployement for <paramref name="user"/>.
    /// </summary>
    /// <param name="componentToolbox"></param>
    /// <param name="componentToolboxItem"></param>
    /// <param name="user"></param>
    /// <returns></returns>
    public abstract List<Operation> Deploy(ComponentToolBox componentToolbox, ComponentToolBoxItem componentToolboxItem, UMI3DUser user);

    /// <summary>
    /// Implements the tool undeployement for <paramref name="user"/>.
    /// </summary>
    /// <param name="componentToolbox"></param>
    /// <param name="componentToolboxItem"></param>
    /// <param name="user"></param>
    /// <returns></returns>
    public abstract List<Operation> Undeploy(ComponentToolBox componentToolbox, ComponentToolBoxItem componentToolboxItem, UMI3DUser user);

    #region Utility

    public void OnSelect(AbstractInteraction.InteractionEventContent interaction, ComponentToolBox componentToolBox)
    {
        UMI3DAbstractNode node = UMI3DCollaborationEnvironment.GetEntityInstance<UMI3DAbstractNode>(interaction.hoveredId);

        AbstractAsset item = node?.GetComponentInParent<AbstractAsset>();

        var user = interaction.user as UMI3DCollaborationUser;

        if (item != null && user != null)
        {
            if (componentToolBox.IsSelectedByAnother(item, user))
            {
                DigitalTwinMaker.Console.Log("Object already selected by another User.", LOG_SEVERITY.Low);
                return;
            }

            Transaction transaction = TransactionHelper.Create(true);

            if (componentToolBox.IsSelected(item, user))
                transaction.AddIfNotNull(componentToolBox.Unselect(item, user));
            else
                transaction.AddIfNotNull(componentToolBox.Select(item, user));

            TransactionHelper.Dispatch(transaction);
        }
        else
        {
            if (node == null)
                DigitalTwinMaker.Console.Log("Select Interaction with an object that could not be found with UMI3DEnvironment.GetEntity. Call an UMI3D Expert. ID : <b>" + interaction.hoveredId + "</b>", LOG_SEVERITY.Medium);
            else if (user == null)
                DigitalTwinMaker.Console.Log("Error : User is not a Collaboration User. Call an UMI3D Expert.", LOG_SEVERITY.High);
            else
                DigitalTwinMaker.Console.Log("Select Interaction with a UMI3DObject that doesn't have an AbstractAsset on it. Call a DTM Expert. Object Name : <b>" + node.name + "</b>  | ID : <b>" + interaction.hoveredId + "</b>", LOG_SEVERITY.Medium);
        }
    }

    #endregion

    #endregion
}

public class InformationEditionTool : AbstractComponentMessage
{
    public int id = -1;
    public string label = null;
    public string type = "";
    public bool isDefault = false;
}