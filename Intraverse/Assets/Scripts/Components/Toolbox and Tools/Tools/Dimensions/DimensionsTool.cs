using DigitalTwinMaker;
using DigitalTwinMaker.Connector;
using DigitalTwinMaker.Scene;
using Gfi.Utils.Json;
using System.Collections;
using System.Collections.Generic;
using umi3d.common;
using umi3d.edk;
using umi3d.edk.collaboration;
using umi3d.edk.interaction;
using UnityEngine;

public class DimensionsTool : EditionTool
{
    #region Fields

    //Menu 
    public string name = "Dimensions";
    public string iconId = "";

    //UMI3D Interaction
    public UMI3DInteractable createDimensionTool = null;
    private UMI3DEvent createDimensionPick = null;
    public UMI3DEvent exitModePick = null;

    public UMI3DInteractable editDimensionsTool = null;
    public UMI3DEvent editFreePoint = null;
    public UMI3DEvent editSnapPoint = null;
    public UMI3DEvent cancelSetPoint = null;

    public UMI3DEvent editDimensionDisplayer = null;
    public UMI3DEvent deleteDimensionDisplayer = null;

    //Parameter Data

    /// <summary>
    /// Frame of reference used for all <see cref="dimensionsDisplayers"/>.
    /// </summary>
    public AbstractAsset FrameOfReference { get; private set; } = null;

    /// <summary>
    /// Unit used for all  <see cref="dimensionsDisplayers"/>.
    /// </summary>
    public MeasureUnit Unit { get; private set; } = MeasureUnit.Meter;

    private int frameOfReferenceId = -1;
    //If frame of reference is a part
    private int frameOfReferenceProductId = -1;
    private string frameOfReferenceName;

    //Data
    private readonly List<DimensionsDisplayer> dimensionsDisplayers = new();

    private readonly HashSet<UMI3DUser> deployedFor = new();
    private readonly Dictionary<UMI3DUser, DimensionsDisplayer> usersEditing = new();
    public Dictionary<UMI3DUser, (DimensionsDisplayer, DimensionPoint)> usersHovering = new();

    private readonly Dictionary<UMI3DUser, float> timeSinceLastCreationBy = new();

    /// <summary>
    /// To prevent users from creating a lot of measures quickly.
    /// </summary>
    private readonly float creationRate = 2;

    public ComponentToolBox associatedToolBox;

    #endregion

    #region Methods

    public DimensionsTool(ComponentToolBox componentToolbox, string label = null, int id = -1)
    : base(componentToolbox, label, id)
    {
        this.associatedToolBox = componentToolbox;
    }

    #region Setup

    public override List<Operation> SetupInteraction(UMI3DEvent interaction)
    {
        interaction.Display.name = this.name;

        SetupIconOnInteraction(interaction);

        return new List<Operation>();
    }

    private void SetupIconOnInteraction(UMI3DEvent interaction)
    {
        var resources = new UMI3DResource();

        Dictionary<string, string> formatAndPath = null;

        if (LocalLibrary.Instance.resources.TryGetValue(this.iconId, out ResourceInformation info))
            formatAndPath = info.formatPaths;

        var variants = new List<UMI3DResourceFile>();

        if (formatAndPath != null)
            foreach (KeyValuePair<string, string> pair in formatAndPath)
            {
                var variant = new UMI3DResourceFile
                {
                    format = TwinPlayer.GetFormat(pair.Key, System.IO.Path.GetExtension(pair.Value)),
                    isLocalFile = true,

                    path = pair.Value,

                    extension = System.IO.Path.GetExtension(pair.Value),

                    metrics = new AssetMetric() { resolution = 1 }
                };
                LocalLibrary.Instance.TryAddLibraryToVariant(variant);
                variants.Add(variant);
            }

        resources.variants = variants;

        interaction.Display.icon2D = resources;
    }

    #endregion

    #region Information

    protected override InformationEditionTool CreateInformation()
    {
        var lst = new List<DimensionsDisplayersInformation>();

        foreach (DimensionsDisplayer dimension in this.dimensionsDisplayers)
            lst.Add(dimension.GetInformation());

        var info = new InformationDimensionsTool
        {
            name = this.name,
            iconId = this.iconId,
            frameOfReferenceId = this.FrameOfReference != null ? this.FrameOfReference.id : -1,
            frameOfReferenceProductId = -1,
            partName = string.Empty,
            unit = this.Unit,
            existingDimensionsDisplayers = lst
        };

        return info;
    }

    public override List<Operation> SetInformation(ComponentToolBox componentToolbox, InformationEditionTool information)
    {
        var operations = new List<Operation>();

        if (this.editDimensionsTool == null || this.createDimensionTool == null)
            operations.AddRange(DeployEditionTool(componentToolbox));

        if (information is not InformationDimensionsTool info)
        {
            List<Operation> res = SetInformation(componentToolbox, information);
            res.AddRange(operations);
            return res;
        }

        SetName(info.name);
        SetIconId(info.iconId);
        SetFrameOfReference(info);
        operations.AddRange(SetDimensionsDisplayers(info.existingDimensionsDisplayers));
        operations.AddRange(SetUnit(info.unit));

        operations.AddRange(base.SetInformation(componentToolbox, information));

        return operations;
    }

    #endregion

    #region Setter

    public void SetName(string name)
    {
        if (this.name != name)
        {
            this.name = name;

            if (this.isUMI3DInteractionSet)
                this.deployedInteraction.Display.name = name;
        }
    }

    public void SetIconId(string iconId)
    {
        if (this.iconId != iconId)
        {
            this.iconId = iconId;

            if (this.isUMI3DInteractionSet)
                SetupIconOnInteraction(this.deployedInteraction);
        }
    }

    public List<Operation> SetDimensionsDisplayers(List<DimensionsDisplayersInformation> dimensionsInformation)
    {
        var operations = new List<Operation>();

        if (this.dimensionsDisplayers.Count > 0 || dimensionsInformation == null)
            return operations;

        foreach (DimensionsDisplayersInformation dimensionInfo in dimensionsInformation)
        {
            var go = (GameObject)UnityEngine.Object.Instantiate(Resources.Load("DimensionsDisplayer"), TwinPlayer.Instance.root);
            DimensionsDisplayer dimension = go.GetComponent<DimensionsDisplayer>();

            dimension.SetUp(this);

            dimension.SetInformation(dimensionInfo);
            operations.AddRange(dimension.GetLoad());

            this.dimensionsDisplayers.Add(dimension);
        }

        return operations;
    }

    public List<Operation> SetUnit(MeasureUnit unit)
    {
        var operations = new List<Operation>();

        if (this.Unit != unit)
        {
            this.Unit = unit;

            foreach (DimensionsDisplayer dimensions in this.dimensionsDisplayers)
            {
                operations.AddRange(dimensions.UpdateMeasureLabels());
            }
        }

        return operations;
    }

    /// <summary>
    /// Set <see cref="frameOfReference"/> from a <see cref="InformationDimensionsTool"/> message.
    /// </summary>
    /// <param name="info"></param>
    private void SetFrameOfReference(InformationDimensionsTool info)
    {
        this.frameOfReferenceId = info.frameOfReferenceId;
        this.frameOfReferenceProductId = info.frameOfReferenceProductId;
        this.frameOfReferenceName = info.partName;

        if (!string.IsNullOrEmpty(this.frameOfReferenceName)) // It means referentialFrame is a part
        {
            TwinPlayer.StartCoroutine(SetFrameOfReferenceCoroutine(this.frameOfReferenceProductId, this.frameOfReferenceName));
        }
        else if (this.frameOfReferenceId != -1)// It means referentialFrame is a Twin Asset or a product
        {
            TwinPlayer.StartCoroutine(SetFrameOfReferenceCoroutine(this.frameOfReferenceId));
        }
        else
        {
            this.FrameOfReference = null;
            UpdateDimensionsDisplay();
        }
    }

    /// <summary>
    /// Inits <see cref="frameOfReference"/> if it is a simple <see cref="TwinAsset"/>.
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    private IEnumerator SetFrameOfReferenceCoroutine(int id)
    {
        while (TwinPlayer.Instance.IsSceneLoading() || TwinPlayer.Instance.IsSceneDiffLoading())
        {
            yield return null;
        }

        this.FrameOfReference = TwinPlayer.Instance.GetAsset(id);
        UpdateDimensionsDisplay();
    }

    /// <summary>
    /// Inits <see cref="frameOfReference"/> if it is a <see cref="GenericPart"/>.
    /// </summary>
    /// <param name="productId"></param>
    /// <param name="partName"></param>
    /// <returns></returns>
    private IEnumerator SetFrameOfReferenceCoroutine(int productId, string partName)
    {
        while (TwinPlayer.Instance.IsSceneLoading() || TwinPlayer.Instance.IsSceneDiffLoading())
        {
            yield return null;
        }

        var associatedProduct = TwinPlayer.Instance.GetAsset(productId) as GenericProduct;
        this.FrameOfReference = associatedProduct.GetChildPartWithName(partName) as AbstractAsset;
        UpdateDimensionsDisplay();
    }

    /// <summary>
    /// Updates the display of all <see cref="DimensionsDisplayer"/> stores in <see cref="dimensionsDisplayers"/>.
    /// </summary>
    private void UpdateDimensionsDisplay()
    {
        Transaction transaction = TransactionHelper.Create(true);
        foreach (DimensionsDisplayer dimensions in this.dimensionsDisplayers)
        {
            transaction.AddIfNotNull(dimensions.UpdateDisplay());
        }

        TransactionHelper.Dispatch(transaction);
    }

    #endregion

    #region Interaction

    /// <summary>
    /// Notifies this tool that a user starts editing a <see cref="DimensionsDisplayer"/>.
    /// </summary>
    /// <param name="user"></param>
    /// <param name="dimensions"></param>
    public void OnUserStartEditing(UMI3DUser user, DimensionsDisplayer dimensions)
    {
        if (!this.usersEditing.ContainsKey(user))
        {
            this.usersEditing.Add(user, dimensions);
        }
    }

    /// <summary>
    ///  Notifies this tool that a user stops editing a <see cref="DimensionsDisplayer"/>.
    /// </summary>
    /// <param name="user"></param>
    /// <param name="dimensions"></param>
    public void OnUserStopEditing(UMI3DUser user, DimensionsDisplayer dimensions)
    {
        if (this.usersEditing.ContainsKey(user))
        {
            this.usersEditing.Remove(user);

            if (this.usersHovering.ContainsKey(user))
                this.usersHovering.Remove(user);
        }
    }

    public bool IsUserEditing(UMI3DUser user)
    {
        return this.usersEditing.ContainsKey(user);
    }

    public bool IsToolDeployedFor(UMI3DUser user)
    {
        return this.deployedFor.Contains(user);
    }

    /// <summary>
    /// Notifies this tool a user starts hovering a <see cref="DimensionsDisplayer"/> point.
    /// </summary>
    /// <param name="user"></param>
    /// <param name="point"></param>
    public void OnUserStartHovering(UMI3DUser user, DimensionsDisplayer dimensions, DimensionPoint point)
    {
        if (this.usersHovering.ContainsKey(user))
        {
            this.usersHovering[user] = (dimensions, point);
        }
        else
        {
            this.usersHovering.Add(user, (dimensions, point));
        }
    }

    /// <summary>
    /// Notifies this tool a user stops hovering a <see cref="DimensionsDisplayer"/> point.
    /// </summary>
    /// <param name="user"></param>
    /// <param name="point"></param>
    public void OnUserStopsHovering(UMI3DUser user)
    {
        if (this.usersHovering.ContainsKey(user))
        {
            this.usersHovering.Remove(user);
        }
        else
        {
            Debug.LogError("This user was not hovering displayer. Should not happen");
        }
    }

    /// <summary>
    ///  Notifies this tool a <see cref="DimensionsDisplayer"/> was deleted.
    /// </summary>
    /// <param name="dimensions"></param>
    public void NotifyDelete(DimensionsDisplayer dimensions)
    {
        if (this.dimensionsDisplayers.Contains(dimensions))
            this.dimensionsDisplayers.Remove(dimensions);
    }

    /// <summary>
    /// Creates a new <see cref="DimensionsDisplayer"/> and switch to a mode to set its start and end.
    /// </summary>
    /// <param name="interaction"></param>
    private void OnCreateDimensionsDisplayer(AbstractInteraction.InteractionEventContent interaction)
    {
        bool canCreate = true;
        UMI3DUser user = interaction.user;

        if (this.timeSinceLastCreationBy.ContainsKey(user))
        {
            if (Time.time < this.timeSinceLastCreationBy[user] + this.creationRate)
            {
                canCreate = false;
            }
        }
        else
        {
            this.timeSinceLastCreationBy.Add(user, 0);
        }

        if (canCreate)
        {
            this.timeSinceLastCreationBy[user] = Time.time;

            var go = (GameObject)UnityEngine.Object.Instantiate(Resources.Load("DimensionsDisplayer"), TwinPlayer.Instance.root);
            DimensionsDisplayer dimension = go.GetComponent<DimensionsDisplayer>();

            dimension.SetUp(this, true);

            Transaction transaction = TransactionHelper.Create(true);

            transaction.AddIfNotNull(dimension.GetLoad());
            transaction.AddIfNotNull(dimension.OnEdit(interaction, dimension.points[0], true, this.createDimensionTool));

            TransactionHelper.Dispatch(transaction);

            this.dimensionsDisplayers.Add(dimension);
        }
    }

    /// <summary>
    /// Called by users to set the position of the <see cref="DimensionsDisplayer"/> point they are editing.
    /// </summary>
    /// <param name="interaction"></param>
    private void OnSetFreePoint(AbstractInteraction.InteractionEventContent interaction)
    {
        if (this.usersEditing.ContainsKey(interaction.user))
        {
            DimensionsDisplayer dimensions = this.usersEditing[interaction.user];

            Transaction transaction = TransactionHelper.Create(true);

            if (dimensions.IsBeingEditedFirstTime)
            {
                transaction.AddIfNotNull(dimensions.StopEditing(false));
                TwinPlayer.StartCoroutine(StartSecondEdit(dimensions, interaction));
            }
            else
            {
                transaction.AddIfNotNull(dimensions.StopEditing(false));
                if (this.deployedFor.Contains(interaction.user))
                    transaction.AddIfNotNull(this.createDimensionTool.GetSwitchTool(this.editDimensionsTool, false, new HashSet<UMI3DUser> { interaction.user }));
                else
                    transaction.AddIfNotNull(this.editDimensionsTool.GetReleaseTool(new HashSet<UMI3DUser> { interaction.user }));
            }

            TransactionHelper.Dispatch(transaction);
        }
        else
        {
            Debug.LogError("No user found to edit this measure");
        }
    }

    /// <summary>
    /// When a new <see cref="DimensionsDisplayer"/> is created, just after the position set of the first point, swicthes to the edition of the second to completely initialize the displayer.
    /// </summary>
    /// <param name="dimensions"></param>
    /// <param name="interaction"></param>
    /// <returns></returns>
    private IEnumerator StartSecondEdit(DimensionsDisplayer dimensions, AbstractInteraction.InteractionEventContent interaction)
    {
        yield return null;
        yield return null;

        Transaction transaction = TransactionHelper.Create(true);
        transaction.AddIfNotNull(dimensions.OnEdit(interaction, dimensions.points[1], false, this.editDimensionsTool));
        TransactionHelper.Dispatch(transaction);
    }

    /// <summary>
    /// Called by users to set the position of the <see cref="DimensionsDisplayer"/> point they are editing on the surface aimed.
    /// </summary>
    /// <param name="interaction"></param>
    private void OnSetPointWithSnap(AbstractInteraction.InteractionEventContent interaction)
    {
        if (this.usersEditing.ContainsKey(interaction.user))
        {
            DimensionsDisplayer dimensions = this.usersEditing[interaction.user];
            Transaction transaction = TransactionHelper.Create(true);

            if (dimensions.IsBeingEditedFirstTime)
            {
                transaction.AddIfNotNull(dimensions.StopEditing(true));
                TwinPlayer.StartCoroutine(StartSecondEdit(dimensions, interaction));
            }
            else
            {
                transaction.AddIfNotNull(dimensions.StopEditing(true));
                if (this.deployedFor.Contains(interaction.user))
                    transaction.AddIfNotNull(this.createDimensionTool.GetSwitchTool(this.editDimensionsTool, false, new HashSet<UMI3DUser> { interaction.user }));
                else
                    transaction.AddIfNotNull(this.editDimensionsTool.GetReleaseTool(new HashSet<UMI3DUser> { interaction.user }));
            }

            TransactionHelper.Dispatch(transaction);
        }
        else
        {
            Debug.LogError("No user found to edit this measure");
        }
    }

    /// <summary>
    /// Called by users to cancel their <see cref="DimensionsDisplayer"/> point edit.
    /// </summary>
    /// <param name="interaction"></param>
    private void OnCancelSetPoint(AbstractInteraction.InteractionEventContent interaction)
    {
        if (this.usersEditing.ContainsKey(interaction.user))
        {
            Transaction transaction = TransactionHelper.Create(true);
            transaction.AddIfNotNull(this.usersEditing[interaction.user].CancelEdit());
            if (this.deployedFor.Contains(interaction.user))
                transaction.AddIfNotNull(this.createDimensionTool.GetSwitchTool(this.editDimensionsTool, false, new HashSet<UMI3DUser> { interaction.user }));
            else
                transaction.AddIfNotNull(this.editDimensionsTool.GetReleaseTool(new HashSet<UMI3DUser> { interaction.user }));
            TransactionHelper.Dispatch(transaction);
        }
        else
        {
            Debug.LogError("No user found to edit this measure");
        }
    }

    private void OnEditDimensionDisplayers(AbstractInteraction.InteractionEventContent content)
    {
        if (this.usersHovering.ContainsKey(content.user))
        {
            (DimensionsDisplayer, DimensionPoint) entry = this.usersHovering[content.user];

            Transaction transaction = TransactionHelper.Create(true);
            transaction.AddIfNotNull(entry.Item1.OnEdit(content, entry.Item2, false, entry.Item2.interactable));
            TransactionHelper.Dispatch(transaction);
        }
        else
        {
            Debug.LogError("This user is not hovering a DimensionDisplayer. Should not happen");
        }
    }

    private void OnDeleteDimensionsDisplayers(AbstractInteraction.InteractionEventContent interaction)
    {
        UMI3DUser user = interaction.user;
        if (this.usersHovering.ContainsKey(user))
        {
            (DimensionsDisplayer, DimensionPoint) entry = this.usersHovering[user];

            if (entry.Item1.IsBeingEdited)
            {
                entry.Item1.NotifyImpossibleToEdit(user);
            }
            else
            {
                Transaction transaction = TransactionHelper.Create(true);
                transaction.AddIfNotNull(entry.Item1.Delete());

                if (this.deployedFor.Contains(user))
                    transaction.AddIfNotNull(this.createDimensionTool.GetSwitchTool(this.editDimensionsTool, false, new HashSet<UMI3DUser> { user }));
                else
                    transaction.AddIfNotNull(this.editDimensionsTool.GetReleaseTool(new HashSet<UMI3DUser> { user }));

                TransactionHelper.Dispatch(transaction);
            }
        }
        else
        {
            Debug.LogError("This user is not hovering a DimensionDisplayer. Should not happen");
        }
    }

    #endregion

    #region OnUserCreate

    private void OnUserLeave(UMI3DUser u)
    {
        if (u is not UMI3DCollaborationUser user)
        {
            Debug.LogError("Error, not collaborative user");
        }
        else
        {
            if (this.usersEditing.ContainsKey(user))
            {
                DimensionsDisplayer dimensions = this.usersEditing[user];
                Transaction transaction = TransactionHelper.Create(true);
                if (!dimensions.IsCompletelyInitialized)
                {
                    transaction.AddIfNotNull(dimensions.Delete());

                }
                else
                {
                    transaction.AddIfNotNull(dimensions.StopEditing(false));
                }

                TransactionHelper.Dispatch(transaction);
            }
        }
    }

    #endregion

    #region Deployment

    /// <summary>
    /// <inheritdoc/>
    /// </summary>
    /// <param name="componentToolbox"></param>
    /// <param name="componentToolboxItem"></param>
    /// <param name="user"></param>
    /// <returns></returns>
    public override List<Operation> Deploy(ComponentToolBox componentToolbox, ComponentToolBoxItem componentToolboxItem, UMI3DUser user)
    {
        var operations = new List<Operation>();

        if (this.editDimensionsTool == null || this.createDimensionTool == null)
        {
            operations.AddRange(DeployEditionTool(componentToolbox));
        }

        if (this.deployedFor.Count == 0)
            UMI3DCollaborationServer.Instance.OnUserLeave.AddListener(OnUserLeave);

        if (!this.deployedFor.Contains(user))
        {
            this.deployedFor.Add(user);

            AbstractTool toolToReplace = componentToolbox.GetEditionToolBoxOf(this)?.GetUMI3DTool();

            if (toolToReplace == null)
            {
                Debug.LogError("No UMI3D Tool for this EditionTool, should not happen");
                return operations;
            }

            operations.Add(this.createDimensionTool.GetSwitchTool(toolToReplace, false, new HashSet<UMI3DUser> { user }));

            var notif = new UMI3DNotification(NotificationPriority.Low, "Measure mode enabled", "", 5.0f, null, null);
            operations.Add(notif.GetLoadEntity(new HashSet<UMI3DUser>() { user }));
        }

        return operations;
    }

    /// <summary>
    /// <inheritdoc/>
    /// </summary>
    /// <param name="componentToolbox"></param>
    /// <param name="componentToolboxItem"></param>
    /// <param name="user"></param>
    /// <returns></returns>
    public override List<Operation> Undeploy(ComponentToolBox componentToolbox, ComponentToolBoxItem componentToolboxItem, UMI3DUser user)
    {
        var operations = new List<Operation>();

        if (this.deployedFor.Contains(user))
        {
            if (this.usersEditing.ContainsKey(user))
            {
                operations.AddRange(this.usersEditing[user].CancelEdit());
            }

            operations.Add(this.createDimensionTool.GetReleaseTool(new HashSet<UMI3DUser> { user }));
            this.deployedFor.Remove(user);
        }

        if (this.deployedFor.Count == 0)
        {
            UMI3DCollaborationServer.Instance.OnUserLeave.RemoveListener(OnUserLeave);
        }

        return operations;
    }

    /// <summary>
    /// Deploys the tool to edit a <see cref="DimensionsDisplayer"/>.
    /// </summary>
    /// <param name="componentToolbox"></param>
    /// <returns></returns>
    public List<Operation> DeployEditionTool(ComponentToolBox componentToolbox)
    {
        var operations = new List<Operation>();

        if (this.editDimensionsTool != null)
        {
            Debug.LogError("Edit annotation tool already deployed");
            return operations;
        }

        var go = new GameObject("Edit Dimensions Tool");
        go.transform.SetParent(TwinPlayer.Instance.root);
        UMI3DNode node = go.AddComponent<UMI3DNode>();
        this.editDimensionsTool = go.AddComponent<UMI3DInteractable>();
        this.editDimensionsTool.Display.name = "Edit dimensions tool";
        operations.Add(node.GetLoadEntity());
        this.editDimensionsTool.objectNodeId.SetValue(node);

        //Events for edit point mode
        this.editFreePoint = go.AddComponent<UMI3DEvent>();
        this.editFreePoint.Display.name = "Set point";
        this.editFreePoint.onTrigger.AddListener(OnSetFreePoint);
        operations.Add(this.editFreePoint.GetLoadEntity());

        this.editSnapPoint = go.AddComponent<UMI3DEvent>();
        this.editSnapPoint.Display.name = "Set point (snap)";
        this.editSnapPoint.onTrigger.AddListener(OnSetPointWithSnap);
        operations.Add(this.editSnapPoint.GetLoadEntity());

        this.cancelSetPoint = go.AddComponent<UMI3DEvent>();
        this.cancelSetPoint.Display.name = "Cancel";
        this.cancelSetPoint.onTrigger.AddListener(OnCancelSetPoint);
        operations.Add(this.cancelSetPoint.GetLoadEntity());

        this.editDimensionsTool.objectInteractions.Add(this.editFreePoint);
        this.editDimensionsTool.objectInteractions.Add(this.editSnapPoint);
        this.editDimensionsTool.objectInteractions.Add(this.cancelSetPoint);

        operations.Add(this.editDimensionsTool.GetLoadEntity());

        //Event and tool to create a new dimensions
        go = new GameObject("Create Dimensions Tool");
        go.transform.SetParent(TwinPlayer.Instance.root);
        node = go.AddComponent<UMI3DNode>();
        this.createDimensionTool = go.AddComponent<UMI3DInteractable>();
        this.createDimensionTool.Display.name = "Create dimensions tool";
        operations.Add(node.GetLoadEntity());
        this.createDimensionTool.objectNodeId.SetValue(node);

        this.createDimensionPick = go.AddComponent<UMI3DEvent>();
        this.createDimensionPick.Display.name = "Create Measure";
        this.createDimensionPick.onTrigger.AddListener(OnCreateDimensionsDisplayer);
        operations.Add(this.createDimensionPick.GetLoadEntity());

        this.exitModePick = go.AddComponent<UMI3DEvent>();
        this.exitModePick.Display.name = "Exit mode";
        this.exitModePick.onTrigger.AddListener(interaction =>
        {
            Transaction t = TransactionHelper.Create(true);
            t.AddIfNotNull(componentToolbox.UndeployTool(this, interaction.user));
            TransactionHelper.Dispatch(t);
        });
        operations.Add(this.exitModePick.GetLoadEntity());

        this.createDimensionTool.objectInteractions.Add(this.createDimensionPick);
        this.createDimensionTool.objectInteractions.Add(this.exitModePick);

        operations.Add(this.createDimensionTool.GetLoadEntity());

        //Event for gloabl edit mode, usefull for DimensionsDisplayers
        this.editDimensionDisplayer = go.AddComponent<UMI3DEvent>();
        this.editDimensionDisplayer.Display.name = "Edit";
        this.editDimensionDisplayer.onTrigger.AddListener(OnEditDimensionDisplayers);
        operations.Add(this.editDimensionDisplayer.GetLoadEntity());

        this.deleteDimensionDisplayer = go.AddComponent<UMI3DEvent>();
        this.deleteDimensionDisplayer.Display.name = "Delete";
        this.deleteDimensionDisplayer.onTrigger.AddListener(OnDeleteDimensionsDisplayers);
        operations.Add(this.deleteDimensionDisplayer.GetLoadEntity());

        return operations;
    }

    #endregion

    #endregion
}

#region Information messages

public class InformationDimensionsTool : InformationEditionTool
{
    public string name = "Dimensions";
    public string iconId = "";

    public List<DimensionsDisplayersInformation> existingDimensionsDisplayers = null;

    public int frameOfReferenceId = -1;
    public int frameOfReferenceProductId = -1;
    public string partName = "";

    public MeasureUnit unit;
}

public class DimensionsDisplayersInformation : JsonEntity
{
    public string guid = "";

    public Gfi.Utils.Json.SerializableVector3 startPosition;
    public Gfi.Utils.Json.SerializableVector3 endPosition;

}

public enum MeasureUnit
{
    Meter,
    Centimeter,
    Millimeter
}

#endregion