using DigitalTwinMaker;
using DigitalTwinMaker.Connector;
using DigitalTwinMaker.Scene;
using Gfi.Utils.Json;
using System.Collections;
using System.Collections.Generic;
using umi3d.common;
using umi3d.edk;
using umi3d.edk.binding;
using umi3d.edk.collaboration;
using umi3d.edk.interaction;
using umi3d.edk.userCapture;
using UnityEngine;

public class AnnotationsTool : EditionTool
{
    // Menu
    public string name = "Annotations";
    public string iconId = "";
    private readonly List<Annotation> annotations = new List<Annotation>();

    // Deployed
    protected UMI3DEvent pick = null;

    public List<AnnotationInformation> annotationsInformationAfterLoad = null;

    protected Dictionary<ComponentToolBoxItem, List<UMI3DUser>> deployedOn = new Dictionary<ComponentToolBoxItem, List<UMI3DUser>>();
    public HashSet<UMI3DUser> deployedFor = new HashSet<UMI3DUser>();
    protected Dictionary<(UMI3DUser, uint), UMI3DInteractable.HoverEventContent> hovers = new Dictionary<(UMI3DUser, uint), UMI3DInteractable.HoverEventContent>();

    protected Dictionary<UMI3DCollaborationUser, List<AbstractBinding>> bindings = new Dictionary<UMI3DCollaborationUser, List<AbstractBinding>>();

    public static string AnnotationToolLog { get; protected set; } = "Annotation_Tool";
    public static string[] AnnotationToolLogHeaders = { "Action", "User Id", "Guid", "Text", "Signature", "Timestamp", "Node Id", "Node Name" };
    public static string AnnotationCreatedLog { get; protected set; } = "Annotation Created";
    public static string AnnotationUpdatedLog { get; protected set; } = "Annotation Updated";
    public static string AnnotationDeletedLog { get; protected set; } = "Annotation Updated";

    public AnnotationsTool(ComponentToolBox componentToolbox, string label = null, int id = -1)
        : base(componentToolbox, label, id)
    {

    }

    #region Setup

    public override List<Operation> SetupInteraction(UMI3DEvent interaction)
    {
        interaction.Display.name = name;

        SetupIconOnInteraction(interaction);

        return new List<Operation>();
    }

    private void SetupIconOnInteraction(UMI3DEvent interaction)
    {
        var resources = new UMI3DResource();

        Dictionary<string, string> formatAndPath = null;

        if (LocalLibrary.Instance.resources.TryGetValue(iconId, out ResourceInformation info))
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

                variants.Add(variant);
                LocalLibrary.Instance.TryAddLibraryToVariant(variant);
            }

        resources.variants = variants;

        interaction.Display.icon2D = resources;
    }

    #endregion

    #region Information

    protected override InformationEditionTool CreateInformation()
    {
        var lst = new List<AnnotationInformation>();

        foreach (Annotation annotation in annotations)
            lst.Add(annotation.GetInformation());

        var info = new InformationAnnotationsTool
        {
            name = name,
            iconId = iconId,
            existingAnnotations = lst
        };

        return info;
    }

    public override List<Operation> SetInformation(ComponentToolBox componentToolbox, InformationEditionTool information)
    {
        var info = information as InformationAnnotationsTool;

        if (info == null)
            return base.SetInformation(componentToolbox, information);

        var operations = new List<Operation>();

        SetName(info.name);
        SetIconId(info.iconId);
        operations.AddRange(SetAnnotations(info.existingAnnotations));

        operations.AddRange(base.SetInformation(componentToolbox, information));

        return operations;
    }

    #endregion

    #region Setters

    public void SetName(string name)
    {
        if (this.name != name)
        {
            this.name = name;

            if (isUMI3DInteractionSet)
                deployedInteraction.Display.name = name;
        }
    }

    public void SetIconId(string iconId)
    {
        if (this.iconId != iconId)
        {
            this.iconId = iconId;

            if (isUMI3DInteractionSet)
                SetupIconOnInteraction(deployedInteraction);
        }
    }

    public List<Operation> SetAnnotations(List<AnnotationInformation> annotationsInformation)
    {
        var operations = new List<Operation>();

        if (TwinPlayer.Instance.IsSceneLoading() || TwinPlayer.Instance.IsSceneDiffLoading())
        {
            if (annotationsInformationAfterLoad == null)
                TwinPlayer.StartCoroutine(SetAnnotationsAfterSceneLoaded());

            annotationsInformationAfterLoad = annotationsInformation;

            return operations;
        }

        if (annotations.Count > 0 || annotationsInformation == null)
            return operations;

        foreach (AnnotationInformation information in annotationsInformation)
        {
            var go = (GameObject)UnityEngine.Object.Instantiate(Resources.Load("Annotation_V1"), TwinPlayer.Instance.root);
            Annotation annotation = go.GetComponent<Annotation>();

            annotation.annotationsTool = this;

            if (annotation.SetInformation(information))
            {
                operations.AddRange(annotation.GetLoad());

                annotations.Add(annotation);
            }
            else
            {
                DigitalTwinMaker.Console.Log("An annotation is link to an asset that doesn't exist. It might have been deleted.", LOG_SEVERITY.Comment);

                GameObject.Destroy(go);
            }
        }

        return operations;
    }

    public IEnumerator SetAnnotationsAfterSceneLoaded()
    {
        while (TwinPlayer.Instance.IsSceneLoading() || TwinPlayer.Instance.IsSceneDiffLoading())
            yield return null;

        Transaction transaction = TransactionHelper.Create(true);

        transaction.AddIfNotNull(SetAnnotations(annotationsInformationAfterLoad));

        TransactionHelper.Dispatch(transaction);
    }

    #endregion

    #region Utility

    #region Events

    public void OnPick(AbstractInteraction.InteractionEventContent interaction, ComponentToolBox componentToolbox)
    {
        if (hovers.TryGetValue((interaction.user, interaction.boneType), out UMI3DInteractable.HoverEventContent hover))
        {
            // Checks
            UMI3DInteractable interactable = UMI3DCollaborationEnvironment.GetEntityInstance<UMI3DInteractable>(interaction.toolId);
            if (interactable == null)
            {
                Debug.LogError("Couldn't find interactable of grabbed item, it shouldn't happen.");
                return;
            }

            UMI3DAbstractNode node = UMI3DCollaborationEnvironment.GetEntityInstance<UMI3DAbstractNode>(interaction.hoveredId);

            AbstractAsset manipulatedAsset = node?.GetComponentInParent<AbstractAsset>();

            if (manipulatedAsset == null)
            {
                Debug.LogError("Pick Interaction hoveredId doesn't have an AbstractAsset. Shouldn't happen");

                return;
            }

            var go = (GameObject)UnityEngine.Object.Instantiate(Resources.Load("Annotation_V1"), TwinPlayer.Instance.root);
            Annotation annotation = go.GetComponent<Annotation>();

            go.transform.position = interactable.transform.TransformPoint(hover.position) + interactable.transform.TransformDirection(hover.normal) * 0.5f;

            annotation.annotationsTool = this;
            annotation.followedAsset = manipulatedAsset;
            annotation.localLinkPosFromFollowAsset = manipulatedAsset.transform.InverseTransformPoint(interactable.transform.TransformPoint(hover.position));
            annotation.localPosFromFollowAsset = manipulatedAsset.transform.InverseTransformPoint(go.transform.position);
            annotation.GeneratesGUID();

            Transaction transaction = TransactionHelper.Create(true);

            transaction.AddIfNotNull(annotation.GetLoad());

            TransactionHelper.Dispatch(transaction);

            annotations.Add(annotation);

            if (ActionLog.Logging)
            {
                string time = ActionLog.PrepareDouble(ActionLog.ConvertToUnixTimestamp(System.DateTime.Now));

                ActionLog.Log(AnnotationToolLog, ref AnnotationToolLogHeaders,
                    AnnotationCreatedLog,
                    ActionLog.PrepareString(interaction.user.Id(), false, false),
                    ActionLog.PrepareString(annotation.Guid, false, false),
                    ActionLog.EmptyString,
                    ActionLog.EmptyString,
                    time,
                    ActionLog.PrepareString(node.Id(), false, false),
                    ActionLog.PrepareString(node.name, true, true));
            }
        }
        else
        {
            DigitalTwinMaker.Console.Log("Picked an object but the hover didn't exist.", LOG_SEVERITY.Medium);
        }
    }

    public void OnHovered(UMI3DInteractable.HoverEventContent content)
    {
        hovers[(content.user, content.boneType)] = content;
    }

    #endregion

    #region OnUserCreate

    private void OnUserLeave(UMI3DUser u)
    {
        var user = u as UMI3DCollaborationUser;

        if (user == null)
        {
            Debug.LogError("Error, not collaborative user");
        }
        else
        {
            foreach (Annotation annotation in annotations)
            {
                if (annotation != null)
                {
                    if (annotation.IsMovedBy(user))
                    {
                        Transaction transaction = TransactionHelper.Create(true);

                        transaction.AddIfNotNull(annotation.CancelModeMove());

                        TransactionHelper.Dispatch(transaction);
                    }
                }
            }
        }
    }

    #endregion

    #endregion

    #region Deployment

    public override List<Operation> Deploy(ComponentToolBox componentToolbox, ComponentToolBoxItem componentToolboxItem, UMI3DUser user)
    {
        var operations = new List<Operation>();

        if (deployedOn.ContainsKey(componentToolboxItem) && deployedOn[componentToolboxItem].Contains(user))
            return operations;

        if (deployedOn.Count == 0)
        {
            pick = componentToolbox.AddUMI3DInteraction<UMI3DEvent>();
            pick.Display.name = "Create Annotation";
            pick.onTrigger.AddListener((AbstractInteraction.InteractionEventContent interaction) => OnPick(interaction, componentToolbox));
            operations.Add(pick.GetLoadEntity());

            UMI3DCollaborationServer.Instance.OnUserLeave.AddListener(OnUserLeave);

            var notif = new UMI3DNotification(NotificationPriority.Low, "Annotation mode enabled", "", 5.0f, null, null);
            operations.Add(notif.GetLoadEntity(new HashSet<UMI3DUser>() { user }));
        }

        if (!deployedOn.ContainsKey(componentToolboxItem))
            componentToolboxItem.GetInteractable().onHovered.AddListener(OnHovered);

        operations.Add(componentToolboxItem.GetInteractable().objectInteractions.Add(user, pick));

        if (!deployedOn.ContainsKey(componentToolboxItem))
            deployedOn.Add(componentToolboxItem, new List<UMI3DUser>());

        deployedOn[componentToolboxItem].Add(user);

        return operations;
    }

    public override List<Operation> Undeploy(ComponentToolBox componentToolbox, ComponentToolBoxItem componentToolboxItem, UMI3DUser user)
    {
        var operations = new List<Operation>();

        if (!deployedOn.ContainsKey(componentToolboxItem) || !deployedOn[componentToolboxItem].Contains(user))
            return operations;

        if (deployedOn[componentToolboxItem].Count == 1)
            componentToolboxItem.GetInteractable().onHovered.RemoveListener(OnHovered);

        operations.Add(componentToolboxItem.GetInteractable().objectInteractions.Remove(user, pick));

        deployedOn[componentToolboxItem].Remove(user);
        if (deployedOn[componentToolboxItem].Count == 0)
            deployedOn.Remove(componentToolboxItem);

        bool b = true;
        foreach (List<UMI3DUser> lst in deployedOn.Values)
        {
            if (lst.Contains(user))
            {
                b = false;
                break;
            }
        }

        if (b)
        {
            deployedFor.Remove(user);
        }

        if (deployedOn.Count == 0)
        {
            componentToolbox.RemoveUMI3DInteraction(pick);

            UMI3DCollaborationServer.Instance.OnUserLeave.RemoveListener(OnUserLeave);
        }

        return operations;
    }

    #endregion
}

public class InformationAnnotationsTool : InformationEditionTool
{
    // Menu
    public string name = "Annotations";
    public string iconId = "";

    public List<AnnotationInformation> existingAnnotations = null;
}

public class AnnotationInformation : JsonEntity
{
    public string guid = "";
    public string text = "";
    public string signature = "";

    public int assetId = -1;
    public string partName = "";

    public Gfi.Utils.Json.SerializableVector3 localPosFromFollowAsset;
    public Gfi.Utils.Json.SerializableVector3 localLinkPosFromFollowAsset;
}