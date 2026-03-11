using DigitalTwinMaker;
using DigitalTwinMaker.Scene;
using System.Collections.Generic;
using umi3d.edk;
using umi3d.edk.collaboration;
using umi3d.edk.interaction;
using umi3d.edk.userCapture.binding;
using UnityEngine;
using UnityEngine.UI;
using static umi3d.edk.interaction.AbstractInteraction;

public class Annotation : MonoBehaviour
{
    #region Fields

    public UMI3DNode node;
    public UMI3DNode cardNode;
    public UMI3DNode linkToAsset;
    public UIText uiText;
    public UIText uiSignature;

    public UMI3DNode deletePopUp;
    public UMI3DNode binIcon;
    public UMI3DNode confirmDeletePopUp;

    private UMI3DInteractable interactable = null;
    private UMI3DEvent moveEvent = null;
    private StringParameter annotationText;
    private StringParameter annotationSignature;

    private string text = "";
    private string textBeingModified = "";
    private string signature = "";
    private string signatureBeingModified = "";

    [Header("Modified by script")]
    public AbstractAsset followedAsset = null;
    public Vector3 localPosFromFollowAsset;
    public Vector3 localLinkPosFromFollowAsset;
    public AnnotationsTool annotationsTool = null;

    private UMI3DCollaborationUser movedBy = null;

    private BoneBinding binding = null;
    private uint bindedToBone = 0;
    private Vector3 positionOffsetWhileBinded = Vector3.zero;

    private Vector3 lastPos = Vector3.zero;
    private Vector3 lastLinkPos = Vector3.zero;
    private Vector3 lastFollowPos = Vector3.zero;

    public string Guid { get; private set; }

    #endregion

    #region Methods

    #region Information

    public AnnotationInformation GetInformation()
    {
        var information = new AnnotationInformation()
        {
            guid = this.Guid,
            text = this.text,
            signature = this.signature,
            assetId = ((this.followedAsset is GenericPart) ? (this.followedAsset as GenericPart).Product?.id : this.followedAsset?.id) ?? -1,
            partName = (this.followedAsset is GenericPart) ? this.followedAsset.Name : "",
            localPosFromFollowAsset = this.localPosFromFollowAsset,
            localLinkPosFromFollowAsset = this.localLinkPosFromFollowAsset
        };

        return information;
    }

    public bool SetInformation(AnnotationInformation information)
    {
        this.text = information.text;
        this.uiText.GetComponent<Text>().text = this.text;

        this.signature = information.signature;
        this.uiSignature.GetComponent<Text>().text = this.signature;

        this.localPosFromFollowAsset = information.localPosFromFollowAsset;
        this.localLinkPosFromFollowAsset = information.localLinkPosFromFollowAsset;

        this.Guid = information.guid;

        AbstractAsset asset = TwinPlayer.Instance.GetAsset(information.assetId);

        if (asset != null)
        {
            if (information.partName == "")
                this.followedAsset = asset;
            else
                this.followedAsset = (asset as GenericProduct)?.GetChildPartWithName(information.partName) as AbstractAsset;

            if (this.followedAsset == null)
                return false;

            this.transform.position = this.followedAsset.transform.TransformPoint(this.localPosFromFollowAsset);
        }
        else
            return false;

        //public int assetId = -1;
        //public string partName = "";

        return true;
    }

    public void GeneratesGUID()
    {
        this.Guid = System.Guid.NewGuid().ToString();
    }

    #endregion

    #region Load & Delete

    /// <summary>
    /// Returns all <see cref="Operation"/> to load an <see cref="Annotation"/>.
    /// </summary>
    /// <returns></returns>
    public List<Operation> GetLoad()
    {
        var operations = new List<Operation>();

        foreach (UMI3DLoadableEntity node in this.gameObject.GetComponentsInChildren<UMI3DLoadableEntity>())
            operations.Add(node.GetLoadEntity());

        if (this.interactable == null)
        {
            this.interactable = this.cardNode.gameObject.AddComponent<UMI3DInteractable>();
            this.interactable.Display.name = "Annotation";

            this.interactable.objectNodeId.SetValue(this.node);

            this.annotationText = this.cardNode.gameObject.AddComponent<StringParameter>();
            this.annotationText.Display.name = "Text";
            this.annotationText.onChange.AddListener(ev =>
            {
                Transaction transaction = TransactionHelper.Create(true);
                transaction.AddIfNotNull(EditText(ev.value));
                TransactionHelper.Dispatch(transaction);
            });
            operations.Add(this.annotationText.GetLoadEntity());

            this.annotationSignature = this.cardNode.gameObject.AddComponent<StringParameter>();
            this.annotationSignature.Display.name = "Signature";
            this.annotationSignature.onChange.AddListener(ev =>
            {
                Transaction transaction = TransactionHelper.Create(true);
                transaction.AddIfNotNull(EditSignature(ev.value));
                TransactionHelper.Dispatch(transaction);
            });
            operations.Add(this.annotationSignature.GetLoadEntity());

            this.moveEvent = this.cardNode.gameObject.AddComponent<UMI3DEvent>();
            this.moveEvent.Display.name = "Move";
            this.moveEvent.Hold = true;
            this.moveEvent.onHold.AddListener(OnMoveHold);
            this.moveEvent.onRelease.AddListener(OnMoveRelease);
            operations.Add(this.moveEvent.GetLoadEntity());

            this.interactable.objectInteractions.Add(this.annotationText);
            this.interactable.objectInteractions.Add(this.annotationSignature);
            this.interactable.objectInteractions.Add(this.moveEvent);
            operations.Add(this.interactable.GetLoadEntity());

        }

        return operations;
    }

    /// <summary>
    /// Opens a pop up to ask users to confirm if they want to delete the annotation. 
    /// </summary>
    public void AskForDelete()
    {
        Transaction transaction = TransactionHelper.Create(true);

        transaction.AddIfNotNull(this.binIcon.objectActive.SetValue(false));
        transaction.AddIfNotNull(this.confirmDeletePopUp.objectActive.SetValue(true));

        TransactionHelper.Dispatch(transaction);
    }

    /// <summary>
    /// Cancels the delete.
    /// </summary>
    public void CancelDelete()
    {
        Transaction transaction = TransactionHelper.Create(true);

        transaction.AddIfNotNull(this.binIcon.objectActive.SetValue(true));
        transaction.AddIfNotNull(this.confirmDeletePopUp.objectActive.SetValue(false));

        TransactionHelper.Dispatch(transaction);
    }

    /// <summary>
    /// Deletes the entity.
    /// </summary>
    public void Delete(InteractionEventContent content)
    {
        Transaction transaction = TransactionHelper.Create(true);

        LogDelete(content.user.Id());

        foreach (UMI3DLoadableEntity node in this.gameObject.GetComponentsInChildren<UMI3DLoadableEntity>())
            transaction.AddIfNotNull(node.GetDeleteEntity());

        TransactionHelper.Dispatch(transaction);
    }

    #endregion

    #region Edit

    /// <summary>
    /// Edits the annotation text.
    /// </summary>
    /// <param name="newText"></param>
    /// <returns></returns>
    public Operation EditText(string newText)
    {
        this.textBeingModified = newText;

        this.uiText.GetComponent<Text>().text = this.textBeingModified;

        return this.uiText.Text.SetValue(this.textBeingModified);
    }

    /// <summary>
    /// Edit signature text.
    /// </summary>
    /// <param name="newSignature"></param>
    /// <returns></returns>
    public Operation EditSignature(string newSignature)
    {
        this.signatureBeingModified = newSignature;

        this.uiSignature.GetComponent<Text>().text = this.signatureBeingModified;

        return this.uiSignature.Text.SetValue(this.signatureBeingModified);
    }

    #endregion

    #region Move

    /// <summary>
    /// Starts of annotation position edition.
    /// </summary>
    /// <param name="user"></param>
    /// <param name="boneType"></param>
    /// <returns></returns>
    public List<Operation> ModeMove(UMI3DCollaborationUser user, uint boneType)
    {
        var operations = new List<Operation>();
        if (this.movedBy != null)
            return operations;

        this.movedBy = user;

        Transform bone = TwinPlayer.Instance.GetRealBoneTransform(user, boneType);

        this.positionOffsetWhileBinded = bone.InverseTransformPoint(this.transform.position);

        this.binding = new BoneBinding(this.cardNode.Id(), user.Id(), boneType)
        {
            offsetRotation = new Quaternion(),
            offsetPosition = this.positionOffsetWhileBinded,
            syncPosition = true,
            syncRotation = true
        };

        operations.AddRange(umi3d.edk.binding.BindingManager.Instance.AddBinding(this.binding));

        this.bindedToBone = boneType;

        return operations;
    }

    /// <summary>
    /// Stops a position edition started with <see cref="ModeMove(UMI3DCollaborationUser, uint)"/>.
    /// </summary>
    /// <returns></returns>
    public List<Operation> CancelModeMove()
    {
        var operations = new List<Operation>();
        if (this.movedBy == null)
            return operations;

        operations.AddRange(umi3d.edk.binding.BindingManager.Instance.RemoveBinding(this.binding));
        this.binding = null;

        Transform bone = TwinPlayer.Instance.GetRealBoneTransform(this.movedBy, this.bindedToBone);

        this.transform.position = bone.TransformPoint(this.positionOffsetWhileBinded);

        operations.Add(this.node.objectPosition.SetValue(this.transform.localPosition));
        operations.AddRange(UpdateLinkToAsset(true));

        this.movedBy = null;

        this.bindedToBone = 0;

        return operations;
    }

    #endregion

    #region Link To Asset

    /// <summary>
    /// Update the transform of the link between the <see cref="followedAsset"/> and this <see cref="Annotation"/>. 
    /// </summary>
    /// <param name="forceUpdate"></param>
    /// <returns></returns>
    public List<Operation> UpdateLinkToAsset(bool forceUpdate = false)
    {
        if (this.followedAsset == null)
        {
            return new List<Operation>() { this.linkToAsset.objectScale.SetValue(new Vector3(this.linkToAsset.transform.localScale.x, this.linkToAsset.transform.localScale.y, 0)) };
        }

        Vector3 posToLinkTo = this.followedAsset.transform.TransformPoint(this.localLinkPosFromFollowAsset);

        if (!forceUpdate && this.lastLinkPos == this.linkToAsset.transform.position && this.lastFollowPos == posToLinkTo)
            return new List<Operation>();

        this.linkToAsset.transform.LookAt(posToLinkTo);

        this.linkToAsset.transform.localScale = new Vector3(this.linkToAsset.transform.localScale.x, this.linkToAsset.transform.localScale.y, Vector3.Distance(this.linkToAsset.transform.position, posToLinkTo));

        this.lastLinkPos = this.linkToAsset.transform.position;
        this.lastFollowPos = posToLinkTo;

        return new List<Operation>()
        {
            this.linkToAsset.objectRotation.SetValue(this.linkToAsset.transform.localRotation),
            this.linkToAsset.objectScale.SetValue(this.linkToAsset.transform.localScale)
        };
    }

    #endregion

    #region Interactable

    /// <summary>
    /// Starts position edition.
    /// </summary>
    /// <param name="interaction"></param>
    public void OnMoveHold(AbstractInteraction.InteractionEventContent interaction)
    {
        Transaction transaction = TransactionHelper.Create(true);

        transaction.AddIfNotNull(ModeMove(interaction.user as UMI3DCollaborationUser, interaction.boneType));
        transaction.AddIfNotNull(this.deletePopUp.objectActive.SetValue(false));

        TransactionHelper.Dispatch(transaction);
    }

    /// <summary>
    /// Stops position editions.
    /// </summary>
    /// <param name="interaction"></param>
    public void OnMoveRelease(AbstractInteraction.InteractionEventContent interaction)
    {
        Transaction transaction = TransactionHelper.Create(true);

        transaction.AddIfNotNull(CancelModeMove());
        transaction.AddIfNotNull(this.deletePopUp.objectActive.SetValue(true));

        TransactionHelper.Dispatch(transaction);
    }

    #endregion

    #region Getters

    public bool IsMovedBy(UMI3DCollaborationUser user)
    {
        return this.movedBy == user;
    }

    #endregion

    #region Logging

    void LogDelete(ulong userId)
    {
        if (ActionLog.Logging)
        {
            string time = ActionLog.PrepareDouble(ActionLog.ConvertToUnixTimestamp(System.DateTime.Now));

            ActionLog.Log(AnnotationsTool.AnnotationToolLog, ref AnnotationsTool.AnnotationToolLogHeaders,
                AnnotationsTool.AnnotationDeletedLog,
                ActionLog.PrepareString(userId, false, false),
                ActionLog.PrepareString(this.Guid, false, false),
                ActionLog.EmptyString,
                ActionLog.EmptyString,
                time,
                ActionLog.PrepareString(this.node.Id(), false, false),
                ActionLog.PrepareString(this.node.name, true, true));
        }
    }

    #endregion

    private void Update()
    {
        if (this.followedAsset == null)
            return;

        Transaction transaction = TransactionHelper.Create(false);

        if (this.movedBy != null)
        {
            Transform bone = TwinPlayer.Instance.GetRealBoneTransform(this.movedBy, this.bindedToBone);

            this.transform.position = bone.TransformPoint(this.positionOffsetWhileBinded);

            transaction.AddIfNotNull(this.node.objectPosition.SetValue(this.transform.localPosition));

            this.localPosFromFollowAsset = this.followedAsset.transform.InverseTransformPoint(this.transform.position);
        }
        else if (this.lastPos != this.followedAsset.transform.position)
        {
            this.transform.position = this.followedAsset.transform.TransformPoint(this.localPosFromFollowAsset);

            transaction.AddIfNotNull(this.node.objectPosition.SetValue(this.transform.localPosition));

            this.lastPos = this.followedAsset.transform.position;
        }

        transaction.AddIfNotNull(UpdateLinkToAsset());

        TransactionHelper.Dispatch(transaction);
    }

    #endregion
}

public enum AnnotationStyle { Normal, Warning, HighPriority };