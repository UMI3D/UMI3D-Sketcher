using DigitalTwinMaker;
using DigitalTwinMaker.Connector;
using DigitalTwinMaker.Scene;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using umi3d.common;
using umi3d.common.userCapture;
using umi3d.edk;
using umi3d.edk.collaboration;
using umi3d.edk.interaction;
using UnityEngine;

public class GrabTool : EditionTool
{
    #region Fields

    // Menu
    public string name = "Grab";
    public string iconId = "";

    // Grab
    public bool isHold = true;

    // Ghost
    public bool hasGhost = false;
    //public int materialId = -1;
    public Color ghostColor = Color.white;

    // Release Mode
    public string releaseMode = "Gravity";

    // Constraints
    public bool xConstraintAllowed = true;
    public bool yConstraintAllowed = true;
    public bool zConstraintAllowed = true;
    public string constraintReferential = "Player";

    // Deployed
    protected UMI3DEvent select = null;
    protected UMI3DEvent grab = null;
    protected UMI3DEvent releaseGrab = null;

    // for VR
    protected UMI3DEvent translate3D = null;
    protected UMI3DEvent translateAxis = null;
    protected UMI3DEvent translatePlan = null;

    /// <summary>
    /// Interactable to be able to release any grab when <see cref="isHold"/> is false.
    /// </summary>
    protected UMI3DInteractable releaseGrabTool = null;

    /// <summary>
    /// When a user grab (any mode), it uses a coroutine is lauched and stored in this dictionnary.
    /// </summary>
    protected Dictionary<UMI3DCollaborationUser, Coroutine> grabCoroutinesBy = new();

    /// <summary>
    /// List of <see cref="AbstractAsset"/> currently grabbed (any mode) by a user.
    /// </summary>
    protected Dictionary<UMI3DCollaborationUser, HashSet<AbstractAsset>> manipulatedAssetsBy = new();

    /// <summary>
    /// List of gizmo used for a grab by user to indicate privileged axis.
    /// </summary>
    protected Dictionary<UMI3DCollaborationUser, GrabGizmo> gizmosBy = new();

    /// <summary>
    /// List of gizmo used for a grab by user to move / rotate his selection.
    /// </summary>
    protected Dictionary<UMI3DCollaborationUser, GrabGizmo> movableGizmosBy = new();

    /// <summary>
    /// List of gizmo used for a grab by user.
    /// </summary>
    protected Dictionary<UMI3DCollaborationUser, UMI3DNode> globalFrameBy = new();
    protected Dictionary<UMI3DCollaborationUser, float> timeBy = new();

    protected Dictionary<ComponentToolBoxItem, List<UMI3DUser>> deployedOn = new();

    protected List<AbstractAsset> grabbedAssets = new();

    /// <summary>
    /// Frequency used to send new positions to clients.
    /// </summary>
    private readonly float sendDataFrequency = 1 / 25f;

    #endregion

    #region Methods

    public GrabTool(ComponentToolBox componentToolbox, string label = null, int id = -1)
        : base(componentToolbox, label, id)
    {

    }

    #region Setup

    /// <summary>
    /// <inheritdoc/>
    /// </summary>
    /// <param name="interaction"></param>
    /// <returns></returns>
    public override List<Operation> SetupInteraction(UMI3DEvent interaction)
    {
        interaction.Display.name = this.name;

        SetupIconOnInteraction(interaction);

        return new List<Operation>();
    }

    /// <summary>
    /// Sets interaction icon.
    /// </summary>
    /// <param name="interaction"></param>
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

    /// <summary>
    /// <inheritdoc/>
    /// </summary>
    /// <returns></returns>
    protected override InformationEditionTool CreateInformation()
    {
        var info = new InformationGrabTool
        {
            name = this.name,
            iconId = this.iconId,

            isHold = this.isHold,

            hasGhost = this.hasGhost,
            ghostColor = this.ghostColor,

            releaseMode = this.releaseMode,

            xConstraintAllowed = this.xConstraintAllowed,
            yConstraintAllowed = this.yConstraintAllowed,
            zConstraintAllowed = this.zConstraintAllowed,
            constraintReferential = this.constraintReferential
        };

        return info;
    }

    /// <summary>
    /// <inheritdoc/>
    /// </summary>
    /// <param name="componentToolbox"></param>
    /// <param name="information"></param>
    /// <returns></returns>
    public override List<Operation> SetInformation(ComponentToolBox componentToolbox, InformationEditionTool information)
    {
        if (information is not InformationGrabTool info)
            return base.SetInformation(componentToolbox, information);

        var operations = new List<Operation>();

        SetName(info.name);
        SetIconId(info.iconId);

        operations.AddRange(SetIsHold(info.isHold));

        SetHasGhost(info.hasGhost);
        SetGhostColor(info.ghostColor);

        SetReleaseMode(info.releaseMode);

        SetXConstraintAllowed(info.xConstraintAllowed);
        SetYConstraintAllowed(info.yConstraintAllowed);
        SetZConstraintAllowed(info.zConstraintAllowed);
        SetConstraintReferential(info.constraintReferential);

        operations.AddRange(base.SetInformation(componentToolbox, information));

        return operations;
    }

    #endregion

    #region Setters

    /// <summary>
    /// Setter for <see cref="name"/>.
    /// </summary>
    /// <param name="name"></param>
    public void SetName(string name)
    {
        if (this.name != name)
        {
            this.name = name;

            if (this.isUMI3DInteractionSet)
                this.deployedInteraction.Display.name = name;
        }
    }

    /// <summary>
    /// Setter for interaction icon.
    /// </summary>
    /// <param name="iconId"></param>
    public void SetIconId(string iconId)
    {
        if (this.iconId != iconId)
        {
            this.iconId = iconId;

            if (this.isUMI3DInteractionSet)
                SetupIconOnInteraction(this.deployedInteraction);
        }
    }

    /// <summary>
    /// Setter for <see cref="isHold"/>.
    /// </summary>
    /// <param name="isHold"></param>
    /// <returns></returns>
    public List<Operation> SetIsHold(bool isHold)
    {
        var operations = new List<Operation>();

        if (this.isHold != isHold)
        {
            this.isHold = isHold;
        }

        return operations;
    }

    /// <summary>
    /// Setter for <see cref="hasGhost"/>.
    /// </summary>
    /// <param name="hasGhost"></param>
    public void SetHasGhost(bool hasGhost)
    {
        if (this.hasGhost != hasGhost)
        {
            this.hasGhost = hasGhost;
        }
    }

    /// <summary>
    /// Setter for <see cref="ghostColor"/>.
    /// </summary>
    /// <param name="ghostColor"></param>
    public void SetGhostColor(Color ghostColor)
    {
        if (this.ghostColor != ghostColor)
        {
            this.ghostColor = ghostColor;
        }
    }

    /// <summary>
    /// Setter for <see cref="releaseMode"/>.
    /// </summary>
    /// <param name="releaseMode"></param>
    public void SetReleaseMode(string releaseMode)
    {
        if (this.releaseMode != releaseMode)
        {
            this.releaseMode = releaseMode;
        }
    }

    public void SetXConstraintAllowed(bool xConstraintAllowed)
    {
        if (this.xConstraintAllowed != xConstraintAllowed)
        {
            this.xConstraintAllowed = xConstraintAllowed;
        }
    }

    public void SetYConstraintAllowed(bool yConstraintAllowed)
    {
        if (this.yConstraintAllowed != yConstraintAllowed)
        {
            this.yConstraintAllowed = yConstraintAllowed;
        }
    }

    public void SetZConstraintAllowed(bool zConstraintAllowed)
    {
        if (this.zConstraintAllowed != zConstraintAllowed)
        {
            this.zConstraintAllowed = zConstraintAllowed;
        }
    }

    public void SetConstraintReferential(string constraintReferential)
    {
        if (this.constraintReferential != constraintReferential)
        {
            this.constraintReferential = constraintReferential;
        }
    }

    /// <summary>
    /// Setter for <see cref="globalFrameBy"/>.
    /// </summary>
    /// <param name="user"></param>
    /// <returns></returns>
    private List<Operation> SetGlobalFrame(UMI3DCollaborationUser user)
    {
        if (!this.globalFrameBy.ContainsKey(user))
        {
            var worldreferentialHelper = new GameObject("worldReferentialFrame-" + user.networkPlayer.Name);
            worldreferentialHelper.transform.SetParent(TwinPlayer.Instance.root);
            UMI3DNode worldReferentialFrame = worldreferentialHelper.AddComponent<UMI3DNode>();
            this.globalFrameBy.Add(user, worldReferentialFrame);
            return new List<Operation> { worldReferentialFrame.GetLoadEntity() };
        }

        return null;
    }

    #endregion

    #region Grab mode

    #region Common to all grabs

    /// <summary>
    /// Returns if <paramref name="user"/> can interact with the object.
    /// </summary>
    /// <param name="user"></param>
    /// <param name="interactable"></param>
    /// <returns></returns>
    private bool CheckIfCanStartInteracting(UMI3DCollaborationUser user, UMI3DInteractable interactable)
    {
        if (user == null)
        {
            DigitalTwinMaker.Console.Log("Grabbing is only allowed for an UMI3DCollaborationUser. Please contact an UMI3D expert.", LOG_SEVERITY.High);
            return false;
        }

        if (this.grabCoroutinesBy.ContainsKey(user))
        {
            Debug.LogError("This user is already grabbing, this must not happen");
            return false;
        }

        if (interactable == null)
        {
            Debug.LogError("couldn't find interactable of grabbed item, it shouldn't happen.");
            return false;
        }

        return true;
    }

    private bool CheckIfGrabbingAllowed(AbstractInteraction.InteractionEventContent interaction, ComponentToolBox componentToolbox)
    {
        UMI3DAbstractNode node = UMI3DCollaborationEnvironment.GetEntityInstance<UMI3DAbstractNode>(interaction.hoveredId);

        AbstractAsset manipulatedAsset = node?.GetComponentInParent<AbstractAsset>();

        var user = interaction.user as UMI3DCollaborationUser;

        if (manipulatedAsset == null)
        {
            Debug.LogError("Holding interaction hoveredId doesn't have an AbstractAsset. Shouldn't happen");

            return false;
        }
        else if (user == null)
        {
            DigitalTwinMaker.Console.Log("Error : User is not a Collaboration User. Call an UMI3D Expert.", LOG_SEVERITY.High);
            return false;
        }
        else if (componentToolbox.IsSelectedByAnother(manipulatedAsset, user)) // Someone already grabbing this asset.
        {
            var notif = new UMI3DNotification(NotificationPriority.Low, "Already in use", "The object you are trying to access is currently used by somebody else.", 10.0f, null, null);

            Transaction transaction = TransactionHelper.Create(true);
            transaction.AddIfNotNull(notif.GetLoadEntity(new HashSet<UMI3DUser>() { interaction.user }));
            TransactionHelper.Dispatch(transaction);

            return false;
        }
        else if (componentToolbox.IsSelected(manipulatedAsset, user)) // You are interacting with a selected asset.
        {
            HashSet<AbstractAsset> manipulatedAssets = componentToolbox.GetAllSelected(user);

            this.grabbedAssets.AddRange(manipulatedAssets);

            if (this.manipulatedAssetsBy.ContainsKey(user))
                this.manipulatedAssetsBy[user] = manipulatedAssets;
            else
                this.manipulatedAssetsBy.Add(user, manipulatedAssets);

            return true;
        }
        else
        {
            Transaction transaction = TransactionHelper.Create(true);
            transaction.AddIfNotNull(componentToolbox.UnselectAll(user));
            transaction.AddIfNotNull(componentToolbox.Select(manipulatedAsset, user));
            TransactionHelper.Dispatch(transaction);

            if (this.manipulatedAssetsBy.ContainsKey(user))
                this.manipulatedAssetsBy[user] = new HashSet<AbstractAsset>() { manipulatedAsset };
            else
                this.manipulatedAssetsBy.Add(user, new HashSet<AbstractAsset>() { manipulatedAsset });

            this.grabbedAssets.Add(manipulatedAsset);

            return true;
        }
    }

    /// <summary>
    /// Release a grab
    /// </summary>
    /// <param name="interaction"></param>
    /// <param name="componentToolbox"></param>
    /// <param name="releaseTool"></param>
    public void OnGrabRelease(AbstractInteraction.InteractionEventContent interaction, ComponentToolBox componentToolbox, UMI3DInteractable releaseTool = null)
    {
        var user = interaction.user as UMI3DCollaborationUser;

        if (!this.grabCoroutinesBy.ContainsKey(interaction.user as UMI3DCollaborationUser))
            return;

        UMI3DInteractable interactable = UMI3DCollaborationEnvironment.GetEntityInstance<UMI3DInteractable>(interaction.toolId);
        if (interactable == null)
        {
            Debug.LogError("couldn't find interactable of grabbed item, it shouldn't happen.");
            return;
        }

        //Stops grab couroutine
        interactable.StopCoroutine(this.grabCoroutinesBy[user]);
        this.grabCoroutinesBy.Remove(user);

        Transaction transaction = TransactionHelper.Create(true);

        //Sets asset transforms with a reliable transaction.
        foreach (AbstractAsset asset in this.manipulatedAssetsBy[user])
        {
            transaction.AddIfNotNull(asset.SetPosition(asset.transform.localPosition));
            transaction.AddIfNotNull(asset.SetRotation(asset.transform.localRotation.eulerAngles));

            this.grabbedAssets.Remove(asset);
        }

        this.manipulatedAssetsBy.Remove(user);

        //Release too if isHold was false.
        if (releaseTool != null)
        {
            transaction.AddIfNotNull(releaseTool.GetReleaseTool(new HashSet<UMI3DUser> { user }));
        }

        //Destroy gizmo
        if (this.gizmosBy.ContainsKey(user))
        {
            transaction.AddIfNotNull(this.gizmosBy[user].GetDelete());
            UnityEngine.Object.Destroy(this.gizmosBy[user].gameObject);
            this.gizmosBy.Remove(user);
        }

        TransactionHelper.Dispatch(transaction);

        if (!TwinPlayer.AreUserHandsTracked(user))
            SetUpMoveWithGizmo(user, componentToolbox.GetAllSelected(user));
    }

    private void ProjectTool(UMI3DInteractable tool, UMI3DInteractable toolToReplace, AbstractInteraction.InteractionEventContent interaction)
    {
        Transaction transaction = TransactionHelper.Create(true);
        transaction.AddIfNotNull(tool.GetSwitchTool(toolToReplace, false, new HashSet<UMI3DUser> { interaction.user }));
        TransactionHelper.Dispatch(transaction);
    }

    /// <summary>
    /// Starts a grab (any grab mode) when <see cref="isHold"/> is false.
    /// </summary>
    /// <param name="interaction"></param>
    /// <param name="componentToolbox"></param>
    /// <param name="releaseTool">Tool be be able to release the grab</param>
    /// <param name="grabCoroutine">Coroutine used to perform the grab</param>
    private void OnGrabTrigger(AbstractInteraction.InteractionEventContent interaction, ComponentToolBox componentToolbox,
        UMI3DInteractable releaseTool, Func<AbstractInteraction.InteractionEventContent, ComponentToolBox, IEnumerator> grabCoroutine)
    {
        if (OnGrabHold(interaction, componentToolbox, grabCoroutine))
        {
            UMI3DInteractable interactable = UMI3DCollaborationEnvironment.GetEntityInstance<UMI3DInteractable>(interaction.toolId);

            if (interactable != null)
            {
                ProjectTool(releaseTool, interactable, interaction);
            }
            else
            {
                Debug.LogError("Interactable not found with this id");
            }
        }
    }

    /// <summary>
    /// Starts a grab (any mode) when <see cref="isHold"/> is true.
    /// </summary>
    /// <param name="interaction"></param>
    /// <param name="componentToolbox"></param>
    /// <param name="grabCoroutine">COuroutine which performs the grab</param>
    /// <returns></returns>
    private bool OnGrabHold(AbstractInteraction.InteractionEventContent interaction, ComponentToolBox componentToolbox, Func<AbstractInteraction.InteractionEventContent, ComponentToolBox, IEnumerator> grabCoroutine)
    {
        var user = interaction.user as UMI3DCollaborationUser;
        UMI3DInteractable interactable = UMI3DCollaborationEnvironment.GetEntityInstance<UMI3DInteractable>(interaction.toolId);
        if (CheckIfCanStartInteracting(user, interactable))
        {
            this.grabCoroutinesBy.Add(user, interactable.StartCoroutine(grabCoroutine(interaction, componentToolbox)));
            return true;
        }
        else
        {
            return false;
        }
    }

    #region 6D Grab

    private IEnumerator FreeGrabCoroutine(AbstractInteraction.InteractionEventContent interaction, ComponentToolBox componentToolbox)
    {
        if (CheckIfGrabbingAllowed(interaction, componentToolbox))
        {
            // 1 Init
            var user = (interaction.user as UMI3DCollaborationUser);

            bool isTracked = TwinPlayer.AreUserHandsTracked(user);
            uint boneType = (isTracked) ? interaction.boneType : BoneType.Viewpoint;

            var manipulatedAssets = this.manipulatedAssetsBy[user].ToList();

            // 1.1 Set Bone Transform
            (Vector3 position, Quaternion rotation) bone;
            Matrix4x4 boneTRS;

            bone = TwinPlayer.Instance.GetControllerTransform(user, boneType);
            boneTRS = Matrix4x4.TRS(bone.position, bone.rotation, Vector3.one);

            var localPositionsFromUser = new List<Vector3>(manipulatedAssets.Select((AbstractAsset asset) => boneTRS.MultiplyPoint3x4(asset.transform.position)));
            var rotationOffset = new List<Quaternion>();

            for (int i = 0; i < manipulatedAssets.Count; i++)
            {
                rotationOffset.Add(Quaternion.Inverse(bone.rotation) * manipulatedAssets[i].transform.rotation);
            }

            if (!TwinPlayer.AreUserHandsTracked(user) && this.globalFrameBy.ContainsKey(user))
                UnSetMoveWithGizmo(user, false);

            Transaction transaction;

            //2. Grab
            while (user != null)
            {
                transaction = TransactionHelper.Create(true);

                bone = TwinPlayer.Instance.GetControllerTransform(user, boneType);
                boneTRS = Matrix4x4.TRS(bone.position, bone.rotation, Vector3.one);

                AbstractAsset asset;
                for (int i = 0; i < manipulatedAssets.Count; i++)
                {
                    asset = manipulatedAssets[i];
                    asset.transform.position = boneTRS.inverse.MultiplyPoint3x4(localPositionsFromUser[i]);
                    transaction.AddIfNotNull(asset.SetPosition(asset.transform.localPosition));
                    asset.transform.rotation = bone.rotation * rotationOffset[i];
                    transaction.AddIfNotNull(asset.SetRotation(asset.transform.localRotation.eulerAngles));
                }

                TransactionHelper.Dispatch(transaction);

                yield return new WaitForSeconds(this.sendDataFrequency);
            }
        }
        else
        {
            yield return null;
        }
    }

    #endregion

    #endregion

    #region Hand tracking grab mode

    /// <summary>
    /// Translates user's selection.
    /// </summary>
    /// <param name="interaction"></param>
    /// <param name="componentToolbox"></param>
    /// <returns></returns>
    private IEnumerator Translate3DCoroutine(AbstractInteraction.InteractionEventContent interaction, ComponentToolBox componentToolbox)
    {
        if (CheckIfGrabbingAllowed(interaction, componentToolbox))
        {
            // 1.Init
            var user = (interaction.user as UMI3DCollaborationUser);
            uint boneType = interaction.boneType;
            var manipulatedAssets = this.manipulatedAssetsBy[user].ToList();
            var originalPositions = new List<Vector3>(manipulatedAssets.Select((AbstractAsset asset) => asset.transform.position));
            var originalLocalPositions = new List<Vector3>(manipulatedAssets.Select((AbstractAsset asset) => asset.transform.localPosition));

            // 2. Creates Bone Transform
            (Vector3 position, Quaternion rotation) bone;
            bone = TwinPlayer.Instance.GetControllerTransform(user, boneType);

            //3. Init gizmo
            Transaction transaction = TransactionHelper.Create(true);
            var helperObject = (GameObject)UnityEngine.Object.Instantiate(Resources.Load("grabGizmo"), TwinPlayer.Instance.root);
            GrabGizmo helperGizmo = helperObject.GetComponent<GrabGizmo>();
            this.gizmosBy.Add(user, helperGizmo);

            transaction.AddIfNotNull(helperGizmo.Load());
            transaction.AddIfNotNull(helperGizmo.SetInactive());
            transaction.AddIfNotNull(helperGizmo.SetPosition(bone.position));
            transaction.AddIfNotNull(helperGizmo.ShowAllPlanAndAxis(user));

            TransactionHelper.Dispatch(transaction);

            //4. Move !
            while (user != null)
            {
                Transaction moveTransaction = TransactionHelper.Create(false);

                bone = TwinPlayer.Instance.GetControllerTransform(user, boneType);

                float x, y, z;
                for (int i = 0; i < manipulatedAssets.Count; i++)
                {
                    x = originalPositions[i].x + (bone.position.x - helperGizmo.GetPosition().x);
                    y = originalPositions[i].y + (bone.position.y - helperGizmo.GetPosition().y);
                    z = originalPositions[i].z + (bone.position.z - helperGizmo.GetPosition().z);

                    manipulatedAssets[i].transform.position = new Vector3(x, y, z);
                    moveTransaction.AddIfNotNull(manipulatedAssets[i].SetPosition(manipulatedAssets[i].transform.localPosition));
                }

                TransactionHelper.Dispatch(transaction);

                yield return new WaitForSeconds(this.sendDataFrequency);
            }
        }
        else
        {
            yield return null;
        }
    }

    /// <summary>
    /// Translates user's selection along "privileged" plan.
    /// </summary>
    /// <param name="interaction"></param>
    /// <param name="componentToolbox"></param>
    /// <returns></returns>
    private IEnumerator TranslatePlanCoroutine(AbstractInteraction.InteractionEventContent interaction, ComponentToolBox componentToolbox)
    {
        if (CheckIfGrabbingAllowed(interaction, componentToolbox))
        {
            // 1.Init
            var user = (interaction.user as UMI3DCollaborationUser);
            uint boneType = interaction.boneType;
            var manipulatedAssets = this.manipulatedAssetsBy[user].ToList();
            var originalPositions = new List<Vector3>(manipulatedAssets.Select((AbstractAsset asset) => asset.transform.position));
            var originalLocalPositions = new List<Vector3>(manipulatedAssets.Select((AbstractAsset asset) => asset.transform.localPosition));

            // 2. Creates Bone Transform
            (Vector3 position, Quaternion rotation) bone;
            bone = TwinPlayer.Instance.GetControllerTransform(user, boneType);

            //3. Init gizmo
            Transaction transaction = TransactionHelper.Create(true);
            var helperObject = (GameObject)UnityEngine.Object.Instantiate(Resources.Load("grabGizmo"), TwinPlayer.Instance.root);
            GrabGizmo helperGizmo = helperObject.GetComponent<GrabGizmo>();
            this.gizmosBy.Add(user, helperGizmo);

            transaction.AddIfNotNull(helperGizmo.Load());
            transaction.AddIfNotNull(helperGizmo.SetPosition(bone.position));

            TransactionHelper.Dispatch(transaction);

            //4. Move !
            while (user != null)
            {
                transaction = TransactionHelper.Create(true);

                bone = TwinPlayer.Instance.GetControllerTransform(user, boneType);

                float x = bone.position.x - helperGizmo.GetPosition().x;
                float y = bone.position.y - helperGizmo.GetPosition().y;
                float z = bone.position.z - helperGizmo.GetPosition().z;

                float distanceToXYPlane = (helperGizmo.GetPosition() - new Plane(Vector3.forward, helperGizmo.GetPosition()).ClosestPointOnPlane(bone.position)).magnitude;
                float distanceToXZPlane = (helperGizmo.GetPosition() - new Plane(Vector3.up, helperGizmo.GetPosition()).ClosestPointOnPlane(bone.position)).magnitude;
                float distanceToYZPlane = (helperGizmo.GetPosition() - new Plane(Vector3.right, helperGizmo.GetPosition()).ClosestPointOnPlane(bone.position)).magnitude;

                if (distanceToXYPlane > distanceToXZPlane && distanceToXYPlane > distanceToYZPlane)
                {
                    transaction.AddIfNotNull(helperGizmo.ShowPlanXY(user));

                    for (int i = 0; i < manipulatedAssets.Count; i++)
                    {
                        manipulatedAssets[i].transform.position = originalPositions[i] + new Vector3(x, y, 0);
                        transaction.AddIfNotNull(manipulatedAssets[i].SetPosition(manipulatedAssets[i].transform.localPosition));
                    }
                }
                else if (distanceToXZPlane > distanceToYZPlane)
                {
                    transaction.AddIfNotNull(helperGizmo.ShowPlanXZ(user));

                    for (int i = 0; i < manipulatedAssets.Count; i++)
                    {
                        manipulatedAssets[i].transform.position = originalPositions[i] + new Vector3(x, 0, z);
                        transaction.AddIfNotNull(manipulatedAssets[i].SetPosition(manipulatedAssets[i].transform.localPosition));
                    }
                }
                else if (distanceToYZPlane > distanceToXZPlane)
                {
                    transaction.AddIfNotNull(helperGizmo.ShowPlanYZ(user));

                    for (int i = 0; i < manipulatedAssets.Count; i++)
                    {
                        manipulatedAssets[i].transform.position = originalPositions[i] + new Vector3(0, y, z);
                        transaction.AddIfNotNull(manipulatedAssets[i].SetPosition(manipulatedAssets[i].transform.localPosition));
                    }
                }
                else
                {
                    transaction.AddIfNotNull(helperGizmo.ShowAllPlan(user));

                    for (int i = 0; i < manipulatedAssets.Count; i++)
                        transaction.AddIfNotNull(manipulatedAssets[i].SetPosition(originalLocalPositions[i]));
                }

                TransactionHelper.Dispatch(transaction);

                yield return new WaitForSeconds(this.sendDataFrequency);
            }
        }
        else
        {
            yield return null;
        }
    }

    /// <summary>
    /// Translates user's selection along the more "privilged" axis.
    /// </summary>
    /// <param name="interaction"></param>
    /// <param name="componentToolbox"></param>
    /// <returns></returns>
    private IEnumerator TranslateAxisCoroutine(AbstractInteraction.InteractionEventContent interaction, ComponentToolBox componentToolbox)
    {
        if (CheckIfGrabbingAllowed(interaction, componentToolbox))
        {
            // 1.Init
            var user = (interaction.user as UMI3DCollaborationUser);
            uint boneType = interaction.boneType;
            var manipulatedAssets = this.manipulatedAssetsBy[user].ToList();
            var originalPositions = new List<Vector3>(manipulatedAssets.Select((AbstractAsset asset) => asset.transform.position));
            var originalLocalPositions = new List<Vector3>(manipulatedAssets.Select((AbstractAsset asset) => asset.transform.localPosition));

            // 2. Creates Bone Transform
            (Vector3 position, Quaternion rotation) bone;
            bone = TwinPlayer.Instance.GetControllerTransform(user, boneType);

            //3. Init gizmo
            Transaction transaction = TransactionHelper.Create(true);
            var helperObject = (GameObject)UnityEngine.Object.Instantiate(Resources.Load("grabGizmo"), TwinPlayer.Instance.root);
            GrabGizmo helperGizmo = helperObject.GetComponent<GrabGizmo>();
            this.gizmosBy.Add(user, helperGizmo);

            transaction.AddIfNotNull(helperGizmo.Load());
            transaction.AddIfNotNull(helperGizmo.SetPosition(bone.position));

            TransactionHelper.Dispatch(transaction);

            //4. Move !
            while (user != null)
            {
                transaction = TransactionHelper.Create(true);

                bone = TwinPlayer.Instance.GetControllerTransform(user, boneType);

                float x = bone.position.x - helperGizmo.GetPosition().x;
                float y = bone.position.y - helperGizmo.GetPosition().y;
                float z = bone.position.z - helperGizmo.GetPosition().z;

                if ((Mathf.Abs(x) > Mathf.Abs(z)) && (Mathf.Abs(x) > Mathf.Abs(y)))
                {
                    transaction.AddIfNotNull(helperGizmo.ShowAxisX(user));

                    for (int i = 0; i < manipulatedAssets.Count; i++)
                    {
                        manipulatedAssets[i].transform.position = originalPositions[i] + new Vector3(x, 0, 0);
                        transaction.AddIfNotNull(manipulatedAssets[i].SetPosition(manipulatedAssets[i].transform.localPosition));
                    }
                }
                else if ((Mathf.Abs(y) > Mathf.Abs(x)) && (Mathf.Abs(y) > Mathf.Abs(z)))
                {
                    transaction.AddIfNotNull(helperGizmo.ShowAxisY(user));

                    for (int i = 0; i < manipulatedAssets.Count; i++)
                    {
                        manipulatedAssets[i].transform.position = originalPositions[i] + new Vector3(0, y, 0);
                        transaction.AddIfNotNull(manipulatedAssets[i].SetPosition(manipulatedAssets[i].transform.localPosition));
                    }
                }
                else if ((Mathf.Abs(z) > Mathf.Abs(x)) && (Mathf.Abs(z) > Mathf.Abs(y)))
                {
                    transaction.AddIfNotNull(helperGizmo.ShowAxisZ(user));

                    for (int i = 0; i < manipulatedAssets.Count; i++)
                    {
                        manipulatedAssets[i].transform.position = originalPositions[i] + new Vector3(0, 0, z);
                        transaction.AddIfNotNull(manipulatedAssets[i].SetPosition(manipulatedAssets[i].transform.localPosition));
                    }
                }
                else
                {
                    transaction.AddIfNotNull(helperGizmo.ShowAllAxis(user));

                    for (int i = 0; i < manipulatedAssets.Count; i++)
                        transaction.AddIfNotNull(manipulatedAssets[i].SetPosition(originalLocalPositions[i]));
                }

                TransactionHelper.Dispatch(transaction);

                yield return new WaitForSeconds(this.sendDataFrequency);
            }
        }
        else
        {
            yield return null;
        }
    }

    #endregion

    #region Move with gizmo 

    private GameObject gizmoHelper;
    private readonly Dictionary<UMI3DCollaborationUser, Vector3> lastPositionBy = new();
    private readonly Dictionary<UMI3DCollaborationUser, Quaternion> lastRotationBy = new();

    /// <summary>
    /// When a user switch to grab mode and has at least one object selected, sets up the gizmo
    /// </summary>
    /// <param name="user"></param>
    /// <param name="manipulatedAssets"></param>
    private void SetUpMoveWithGizmo(UMI3DCollaborationUser user, HashSet<AbstractAsset> manipulatedAssets)
    {
        // 1. Init

        if (manipulatedAssets.Count == 0)
            return;

        this.manipulatedAssetsBy.Add(user, manipulatedAssets);

        Transaction transaction = TransactionHelper.Create(true);
        transaction.AddIfNotNull(SetGlobalFrame(user));
        UMI3DNode worldReferentialFrame = this.globalFrameBy[user];

        // 2. Creates gizmo

        //// 2.1 Instantiates it
        var helperGizmo = (GameObject)UnityEngine.Object.Instantiate(Resources.Load("movableGrabGizmo"), TwinPlayer.Instance.root);
        GrabGizmo gizmo = helperGizmo.GetComponent<GrabGizmo>();
        this.movableGizmosBy.Add(user, gizmo);

        gizmo.autoUpdateSize = true;
        gizmo.currentUser = user;

        //// 2.2 Display gizmo
        gizmo.SetFrameOfReference(worldReferentialFrame);
        transaction.AddIfNotNull(gizmo.Load(user));

        this.timeBy.Add(user, 0);
        this.lastPositionBy.Add(user, worldReferentialFrame.transform.position);
        this.lastRotationBy.Add(user, worldReferentialFrame.transform.rotation);

        // 3. Set position
        UpdateMoveGizmo(transaction, user);
        UpdateRotationGizmo(transaction, user);

        TransactionHelper.Dispatch(transaction);

        gizmo.OnMoved.AddListener(OnGizmoMoved);

        gizmo.OnRotated.AddListener(OnGizmoRotated);

        gizmo.OnScaled.AddListener(OnGizmoScaled);

        gizmo.OnStopUsing.AddListener(OnGizmoStopUsing);

        gizmo.OnPivotModeChanged.RemoveAllListeners();
        gizmo.OnSpaceModeChanged.RemoveAllListeners();

        gizmo.OnPivotModeChanged.AddListener(() =>
        {
            Transaction transaction = TransactionHelper.Create(true);
            UpdateMoveGizmo(transaction, user);
            TransactionHelper.Dispatch(transaction);
        });

        gizmo.OnSpaceModeChanged.AddListener(() =>
        {
            Transaction transaction = TransactionHelper.Create(true);
            UpdateRotationGizmo(transaction, user);
            TransactionHelper.Dispatch(transaction);
        });
    }

    /// <summary>
    /// When the user's selection changes, updates the center of mass of the gizmo
    /// </summary>
    /// <param name="transaction"></param>
    /// <param name="manipulatedAssets"></param>
    /// <param name="gizmo"></param>
    /// <param name="worldReferentialFrame"></param>
    private void UpdateMoveGizmo(Transaction transaction, UMI3DCollaborationUser user)
    {
        //Compute center of mass and sets gizmo position

        // bool positionMode = gizmo.isPivot; 
        Vector3 centerOfMass = Vector3.zero;
        UMI3DNode worldReferentialFrame = this.globalFrameBy[user];
        GrabGizmo gizmo = this.movableGizmosBy[user];

        if (gizmo.IsPivot)
        {
            centerOfMass = this.manipulatedAssetsBy[user].First().transform.position;
        }
        else
        {
            foreach (AbstractAsset asset in this.manipulatedAssetsBy[user])
            {
                // Debug.Log($"UpdateMoveGizmo - Asset {asset.Name}" ,asset);
                UMI3DNode assetNode = asset.object3D as UMI3DNode;

                if (assetNode.objectHasCollider.GetValue(user))
                {
                    if (assetNode.objectColliderType.GetValue(user) != ColliderType.Mesh)
                    {
                        centerOfMass += assetNode.objectColliderCenter.GetValue(user);
                    }
                    else
                    {
                        centerOfMass += asset.GetComponentInChildren<Renderer>().bounds.center;
                    }
                }
            }

            centerOfMass = centerOfMass / this.manipulatedAssetsBy[user].Count;
        }

        transaction.AddIfNotNull(gizmo.SetPosition(centerOfMass));

        // SetReferential frame position
        worldReferentialFrame.transform.position = centerOfMass;
        transaction.AddIfNotNull(worldReferentialFrame.objectPosition.SetValue(worldReferentialFrame.transform.localPosition));
    }

    /// <summary>
    /// When a user do Rotation from grab mode or gizmo.
    /// </summary>
    /// <param name="transaction"></param>
    /// <param name="user"></param>
    private void UpdateRotationGizmo(Transaction transaction, UMI3DCollaborationUser user)
    {
        UMI3DNode worldReferentialFrame = this.globalFrameBy[user];
        GrabGizmo gizmo = this.movableGizmosBy[user];

        if (gizmo.IsWorldSpace)
        {
            if (worldReferentialFrame.transform.rotation != Quaternion.identity)
            {
                worldReferentialFrame.transform.rotation = Quaternion.identity;
                transaction.AddIfNotNull(worldReferentialFrame.objectRotation.SetValue(worldReferentialFrame.transform.localRotation));
                transaction.AddIfNotNull(gizmo.SetRotation(worldReferentialFrame.transform.rotation));
            }
        }
        else
        {
            AbstractAsset firstAsset = this.manipulatedAssetsBy[user].First();
            Quaternion newRotation = firstAsset.transform.rotation;
            transaction.AddIfNotNull(worldReferentialFrame.objectRotation.SetValue(newRotation));
            transaction.AddIfNotNull(gizmo.SetRotation(newRotation));
        }

        if (this.lastRotationBy.ContainsKey(user)) this.lastRotationBy[user] = worldReferentialFrame.transform.rotation;

    }

    //Compute cent
    /// <summary>
    /// When a user escapes from grab mode or has nothing selected, removes the gizmo.
    /// </summary>
    /// <param name="user"></param>
    private void UnSetMoveWithGizmo(UMI3DCollaborationUser user, bool removeManipulatedAsset = true)
    {
        Transaction transaction = TransactionHelper.Create(true);

        if (removeManipulatedAsset)
            this.manipulatedAssetsBy.Remove(user);

        GrabGizmo gizmo = this.movableGizmosBy[user];
        gizmo.OnMoved.RemoveAllListeners();
        gizmo.OnRotated.RemoveAllListeners();
        gizmo.OnStopUsing.RemoveAllListeners();
        gizmo.OnPivotModeChanged.RemoveAllListeners();
        gizmo.OnSpaceModeChanged.RemoveAllListeners();

        transaction.AddIfNotNull(gizmo.GetDelete(user));
        GameObject.Destroy(gizmo.gameObject);
        this.movableGizmosBy.Remove(user);

        transaction.AddIfNotNull(this.globalFrameBy[user].GetDeleteEntity(new HashSet<UMI3DUser> { user }));
        GameObject.Destroy(this.globalFrameBy[user].gameObject);
        this.globalFrameBy.Remove(user);

        this.timeBy.Remove(user);
        this.lastRotationBy.Remove(user);
        this.lastPositionBy.Remove(user);
        // lastRotationBy.Remove(user);

        TransactionHelper.Dispatch(transaction);
    }

    /// <summary>
    /// Moves user's selection according to the gizmo movement.
    /// </summary>
    /// <param name="user"></param>
    /// <param name="newPosition"></param>
    /// <param name="startUsing"></param>
    /// <param name="isSnapping"></param>
    private void OnGizmoMoved(UMI3DCollaborationUser user, Vector3 newPosition, bool startUsing, bool isSnapping)
    {
        _ = TransactionHelper.Create(true);

        GrabGizmo gizmo = this.movableGizmosBy[user];

        UMI3DNode worldReferentialFrame = this.globalFrameBy[user];
        _ = Vector3.zero;

        Vector3 newWorldPosition = worldReferentialFrame.transform.TransformPoint(newPosition);

        Vector3 delta = (newWorldPosition - this.lastPositionBy[user]);

        if ((isSnapping || delta.magnitude < .5f) && !startUsing)
        {
            if (Time.time > this.timeBy[user] + this.sendDataFrequency)
            {
                // Debug.Log("OnGizmoMoved - e.newPosition " + newPosition + " startUsing " + startUsing + " newWorldPosition " + newWorldPosition + " lastPositionBy[user] " + lastPositionBy[user] + " delta " + delta + " delta.magnitude " + delta.magnitude + " delta.magnitude < .5f = "  + (delta.magnitude < .5f));
                Transaction transaction = TransactionHelper.Create(true);
                gizmo.transform.position += delta;
                transaction.AddIfNotNull(gizmo.SetPosition(gizmo.transform.position));
                this.timeBy[user] = Time.time;
                TransactionHelper.Dispatch(transaction);

                PlayAPI.Move(this.manipulatedAssetsBy[user].ToList(), delta, false);
            }
        }

        this.lastPositionBy[user] = newWorldPosition;
    }

    /// <summary>
    /// ReScale user's selection according to the gizmo rotation
    /// </summary>
    /// <param name="user"></param>
    /// <param name="newScale"></param>
    /// <param name="startUsing"></param>
    /// <param name="isSnapping"></param>
    private void OnGizmoScaled(UMI3DCollaborationUser user, Vector3 newScale, bool startUsing, bool isSnapping)
    {
        Transaction transaction = TransactionHelper.Create(true);
        _ = this.movableGizmosBy[user];
        UMI3DNode worldReferentialFrame = this.globalFrameBy[user];

        if (worldReferentialFrame.transform.rotation != Quaternion.identity)
        {
            worldReferentialFrame.transform.rotation = Quaternion.identity;
            transaction.AddIfNotNull(worldReferentialFrame.objectRotation.SetValue(worldReferentialFrame.transform.localRotation));
        }

        Vector3 newWorldPosition = worldReferentialFrame.transform.TransformPoint(newScale);
        Vector3 delta = (newWorldPosition - this.lastPositionBy[user]);

        if ((isSnapping || delta.magnitude < .5f) && !startUsing)
        {
            if (Time.time > this.timeBy[user] + this.sendDataFrequency)
            {
                // Debug.Log("OnGizmoMoved - e.newPosition " + newPosition + " startUsing " + startUsing + " newWorldPosition " + newWorldPosition + " lastPositionBy[user] " + lastPositionBy[user] + " delta " + delta + " delta.magnitude " + delta.magnitude + " delta.magnitude < .5f = "  + (delta.magnitude < .5f));
                transaction = TransactionHelper.Create(true);
                // gizmo.transform.position += delta;
                // transaction.AddIfNotNull(gizmo.SetPosition(gizmo.transform.position));
                this.timeBy[user] = Time.time;
                TransactionHelper.Dispatch(transaction);

                foreach (AbstractAsset asset in this.manipulatedAssetsBy[user])
                {
                    // asset.transform.SetParent(gizmoHelper.transform);
                    PlayAPI.Scale(asset, delta, false);
                }

                // if(gizmo.IsPivot){ // TO FIX : Define better this behavior
                //     foreach (AbstractAsset asset in manipulatedAssetsBy[user])
                //     {
                //         // asset.transform.SetParent(gizmoHelper.transform);
                //         PlayAPI.Scale(asset, delta, false);
                //     }
                // } 
                // else //If centered 
                // {
                //     PlayAPI.Scale(manipulatedAssetsBy[user].ToList(), delta, gizmo.transform.position, false);
                // }

            }
        }

        this.lastPositionBy[user] = newWorldPosition;
    }

    /// <summary>
    /// Rotates user's selection according to the gizmo rotation
    /// </summary>
    /// <param name="user"></param>
    /// <param name="newRotation"></param>
    /// <param name="isSnapping"></param>
    /// <param name="startUsing"></param>
    private void OnGizmoRotated(UMI3DCollaborationUser user, Quaternion newRotation, bool startUsing, bool isSnapping)
    {
        Transaction transaction = TransactionHelper.Create(true);
        GrabGizmo gizmo = this.movableGizmosBy[user];
        UMI3DNode worldReferentialFrame = this.globalFrameBy[user];

        if (this.gizmoHelper == null)
            this.gizmoHelper = new GameObject("gizmoHelper");

        this.gizmoHelper.transform.position = gizmo.GetPosition();
        this.gizmoHelper.transform.rotation = worldReferentialFrame.transform.rotation;

        // if(gizmo.IsWorldSpace){
        //     gizmoHelper.transform.rotation = worldReferentialFrame.transform.rotation;
        // } else {
        //     gizmoHelper.transform.rotation = gizmo.GetRotation();
        // }

        Quaternion delta = Quaternion.Inverse(this.lastRotationBy[user]) * newRotation;

        if ((isSnapping || Mathf.Abs(delta.eulerAngles.magnitude) < 15 || Mathf.Abs(delta.eulerAngles.magnitude - 360) < 15) && !startUsing)
        {
            foreach (AbstractAsset asset in this.manipulatedAssetsBy[user])
            {
                // Debug.Log($"OnGizmoRotated - before Asset {asset.gameObject.name} => Local Rotation {asset.transform.localPosition}", asset.gameObject);
                asset.transform.SetParent(this.gizmoHelper.transform);
            }

            this.gizmoHelper.transform.rotation *= delta;

            foreach (AbstractAsset asset in this.manipulatedAssetsBy[user])
            {
                asset.transform.SetParent((asset.GetParent() != null) ? asset.GetParent().transform : TwinPlayer.Instance.root);
                // Debug.Log($"OnGizmoRotated - After Asset {asset.gameObject.name} => Local Rotation {asset.transform.localPosition}", asset.gameObject);

                transaction.AddIfNotNull(asset.SetPosition(asset.transform.localPosition));
                transaction.AddIfNotNull(asset.SetRotation(asset.transform.localRotation.eulerAngles));
            }

            if (Time.time > this.timeBy[user] + this.sendDataFrequency)
            {
                this.timeBy[user] = Time.time;
                gizmo.transform.rotation = this.gizmoHelper.transform.rotation;

                transaction.AddIfNotNull(gizmo.SetRotation(gizmo.transform.rotation));
                transaction.AddIfNotNull(worldReferentialFrame.objectRotation.SetValue(this.gizmoHelper.transform.rotation));
                TransactionHelper.Dispatch(transaction);
            }
        }

        this.lastRotationBy[user] = newRotation;
    }

    /// <summary>
    /// Updates frame of reference when users stop using an axis of the gizmo
    /// </summary>
    /// <param name="user"></param>
    private void OnGizmoStopUsing(UMI3DCollaborationUser user)
    {
        Transaction transaction = TransactionHelper.Create(true);
        UMI3DNode worldReferentialFrame = this.globalFrameBy[user];

        worldReferentialFrame.transform.position = this.movableGizmosBy[user].transform.position;

        UpdateMoveGizmo(transaction, user);
        UpdateRotationGizmo(transaction, user);

        transaction.AddIfNotNull(worldReferentialFrame.objectPosition.SetValue(worldReferentialFrame.transform.localPosition));
        // transaction.AddIfNotNull(worldReferentialFrame.objectRotation.SetValue(gizmoHelper.transform.rotation));

        TransactionHelper.Dispatch(transaction);
    }

    private void OnSelectionChanged(UMI3DCollaborationUser user, HashSet<AbstractAsset> assets)
    {
        if (this.globalFrameBy.TryGetValue(user, out _))
        {

            if (assets.Count == 0)
            {
                this.manipulatedAssetsBy[user].Clear();
                UnSetMoveWithGizmo(user);
            }
            else
            {
                this.manipulatedAssetsBy[user] = assets;
                Transaction transaction = TransactionHelper.Create(true);
                UpdateMoveGizmo(transaction, user);
                TransactionHelper.Dispatch(transaction);
            }
        }
        else if (assets.Count > 0)
        {
            SetUpMoveWithGizmo(user, assets);
        }
    }

    #endregion

    #endregion

    #region Deployment

    public override List<Operation> Deploy(ComponentToolBox componentToolbox, ComponentToolBoxItem componentToolboxItem, UMI3DUser user)
    {
        var operations = new List<Operation>();

        if (this.deployedOn.ContainsKey(componentToolboxItem) && this.deployedOn[componentToolboxItem].Contains(user))
            return operations;

        if (this.deployedOn.Count == 0)
        {
            componentToolbox.OnSelectionChanged.AddListener(OnSelectionChanged);

            this.select = componentToolbox.AddUMI3DInteraction<UMI3DEvent>();
            this.select.Display.name = "Select";
            this.select.onTrigger.AddListener((AbstractInteraction.InteractionEventContent interaction) => OnSelect(interaction, componentToolbox));

            this.grab = componentToolbox.AddUMI3DInteraction<UMI3DEvent>();
            this.grab.Display.name = this.name;

            this.translate3D = componentToolbox.AddUMI3DInteraction<UMI3DEvent>();
            this.translate3D.Display.name = "Translate 3D";

            this.translatePlan = componentToolbox.AddUMI3DInteraction<UMI3DEvent>();
            this.translatePlan.Display.name = "Translate Plan";

            this.translateAxis = componentToolbox.AddUMI3DInteraction<UMI3DEvent>();
            this.translateAxis.Display.name = "Translate Axis";

            if (this.isHold)
            {
                this.grab.Hold = true;
                this.grab.onHold.AddListener((AbstractInteraction.InteractionEventContent interaction) => OnGrabHold(interaction, componentToolbox, FreeGrabCoroutine));
                this.grab.onRelease.AddListener((AbstractInteraction.InteractionEventContent interaction) => OnGrabRelease(interaction, componentToolbox));

                this.translate3D.Hold = true;
                this.translate3D.onHold.AddListener((AbstractInteraction.InteractionEventContent interaction) => OnGrabHold(interaction, componentToolbox, Translate3DCoroutine));
                this.translate3D.onRelease.AddListener((AbstractInteraction.InteractionEventContent interaction) => OnGrabRelease(interaction, componentToolbox));

                this.translatePlan.Hold = true;
                this.translatePlan.onHold.AddListener((AbstractInteraction.InteractionEventContent interaction) => OnGrabHold(interaction, componentToolbox, TranslatePlanCoroutine));
                this.translatePlan.onRelease.AddListener((AbstractInteraction.InteractionEventContent interaction) => OnGrabRelease(interaction, componentToolbox));

                this.translateAxis.Hold = true;
                this.translateAxis.onHold.AddListener((AbstractInteraction.InteractionEventContent interaction) => OnGrabHold(interaction, componentToolbox, TranslateAxisCoroutine));
                this.translateAxis.onRelease.AddListener((AbstractInteraction.InteractionEventContent interaction) => OnGrabRelease(interaction, componentToolbox));

            }
            else
            {
                this.grab.Hold = false;
                this.grab.onTrigger.AddListener((AbstractInteraction.InteractionEventContent interaction) => OnGrabTrigger(interaction, componentToolbox, this.releaseGrabTool, FreeGrabCoroutine));

                this.releaseGrab = componentToolbox.AddUMI3DInteraction<UMI3DEvent>();
                this.releaseGrab.Display.name = "Release";
                this.releaseGrab.onTrigger.AddListener((AbstractInteraction.InteractionEventContent interaction) => OnGrabRelease(interaction, componentToolbox, this.releaseGrabTool));

                this.translate3D.onTrigger.AddListener((AbstractInteraction.InteractionEventContent interaction) => OnGrabTrigger(interaction, componentToolbox, this.releaseGrabTool, Translate3DCoroutine));

                this.translatePlan.onTrigger.AddListener((AbstractInteraction.InteractionEventContent interaction) => OnGrabTrigger(interaction, componentToolbox, this.releaseGrabTool, TranslatePlanCoroutine));

                this.translateAxis.onTrigger.AddListener((AbstractInteraction.InteractionEventContent interaction) => OnGrabTrigger(interaction, componentToolbox, this.releaseGrabTool, TranslateAxisCoroutine));
            }

            var go = new GameObject("Release grab tool");
            go.transform.SetParent(TwinPlayer.Instance.root);
            UMI3DNode node = go.AddComponent<UMI3DNode>();
            this.releaseGrabTool = go.AddComponent<UMI3DInteractable>();
            operations.Add(node.GetLoadEntity());
            this.releaseGrabTool.objectNodeId.SetValue(node);

            if (!this.isHold)
            {
                this.releaseGrabTool.objectInteractions.Add(this.releaseGrab);
                operations.Add(this.releaseGrabTool.GetLoadEntity());
            }

            var notif = new UMI3DNotification(NotificationPriority.Low, "Grab mode enabled", "", 5.0f, null, null);
            operations.Add(notif.GetLoadEntity(new HashSet<UMI3DUser>() { user }));
        }

        var u = user as UMI3DCollaborationUser;

        bool areHandsTracked = TwinPlayer.AreUserHandsTracked(u);

        operations.Add(componentToolboxItem.GetInteractable().objectInteractions.Add(user, this.select));
        operations.Add(componentToolboxItem.GetInteractable().objectInteractions.Add(user, this.grab));

        if (areHandsTracked)
        {
            operations.Add(componentToolboxItem.GetInteractable().objectInteractions.Add(user, this.translateAxis));
            operations.Add(componentToolboxItem.GetInteractable().objectInteractions.Add(user, this.translatePlan));
            operations.Add(componentToolboxItem.GetInteractable().objectInteractions.Add(user, this.translate3D));
        }
        else
        {
            if (!this.globalFrameBy.ContainsKey(u))
            {
                SetUpMoveWithGizmo(u, componentToolbox.GetAllSelected(u));
                componentToolbox.SuscribeToOnSelected(user);
            }
        }

        if (!this.deployedOn.ContainsKey(componentToolboxItem))
            this.deployedOn.Add(componentToolboxItem, new List<UMI3DUser>());

        this.deployedOn[componentToolboxItem].Add(user);

        return operations;
    }

    public override List<Operation> Undeploy(ComponentToolBox componentToolbox, ComponentToolBoxItem componentToolboxItem, UMI3DUser user)
    {
        var operations = new List<Operation>();

        if (!this.deployedOn.ContainsKey(componentToolboxItem) || !this.deployedOn[componentToolboxItem].Contains(user))
            return operations;

        var u = user as UMI3DCollaborationUser;

        bool areHandsTracked = TwinPlayer.AreUserHandsTracked(u);

        operations.Add(componentToolboxItem.GetInteractable().objectInteractions.Remove(user, this.select));
        operations.Add(componentToolboxItem.GetInteractable().objectInteractions.Remove(user, this.grab));

        if (areHandsTracked)
        {
            operations.Add(componentToolboxItem.GetInteractable().objectInteractions.Remove(user, this.translate3D));
            operations.Add(componentToolboxItem.GetInteractable().objectInteractions.Remove(user, this.translatePlan));
            operations.Add(componentToolboxItem.GetInteractable().objectInteractions.Remove(user, this.translateAxis));
        }
        else
        {
            if (this.globalFrameBy.ContainsKey(u))
            {
                componentToolbox.UnSuscribeToOnSelected(user);
                UnSetMoveWithGizmo(u);
            }
        }

        this.deployedOn[componentToolboxItem].Remove(user);

        if (this.deployedOn[componentToolboxItem].Count == 0)
            this.deployedOn.Remove(componentToolboxItem);

        if (this.deployedOn.Count == 0)
        {
            componentToolbox.OnSelectionChanged.RemoveListener(OnSelectionChanged);

            componentToolbox.RemoveUMI3DInteraction(this.select);
            componentToolbox.RemoveUMI3DInteraction(this.grab);
            //componentToolbox.RemoveUMI3DInteraction(snap);
            componentToolbox.RemoveUMI3DInteraction(this.translate3D);
            componentToolbox.RemoveUMI3DInteraction(this.translatePlan);
            componentToolbox.RemoveUMI3DInteraction(this.translateAxis);

            operations.Add(this.releaseGrabTool.GetComponent<UMI3DInteractable>().GetDeleteEntity());
            operations.Add(this.releaseGrabTool.GetComponent<UMI3DNode>().GetDeleteEntity());
            GameObject.Destroy(this.releaseGrabTool.gameObject);
            GameObject.Destroy(this.gizmoHelper);
        }

        return operations;
    }

    #endregion

    #endregion

}

public class InformationGrabTool : InformationEditionTool
{
    // Menu
    public string name = "Grab";
    public string iconId = "";

    // Equippable / Grab
    public bool isHold = true;

    // Ghost
    public bool hasGhost = false;
    //public int materialId = -1;
    public Gfi.Utils.Json.SerializableColor ghostColor = Color.white;

    // Release Mode
    public string releaseMode = "Gravity";

    // Constraints
    public bool xConstraintAllowed = true;
    public bool yConstraintAllowed = true;
    public bool zConstraintAllowed = true;
    public string constraintReferential = "Player";
}