using DigitalTwinMaker;
using DigitalTwinMaker.Scene;
using System.Collections.Generic;
using umi3d.common.userCapture;
using umi3d.edk;
using umi3d.edk.collaboration;
using umi3d.edk.interaction;
using umi3d.edk.userCapture;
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
            guid = Guid,
            text = text,
            signature = signature,
            assetId = ((followedAsset is GenericPart) ? (followedAsset as GenericPart).Product?.id : followedAsset?.id) ?? -1,
            partName = (followedAsset is GenericPart) ? followedAsset.Name : "",
            localPosFromFollowAsset = localPosFromFollowAsset,
            localLinkPosFromFollowAsset = localLinkPosFromFollowAsset
        };

        return information;
    }

    public bool SetInformation(AnnotationInformation information)
    {
        text = information.text;
        uiText.GetComponent<Text>().text = text;

        signature = information.signature;
        uiSignature.GetComponent<Text>().text = signature;

        localPosFromFollowAsset = information.localPosFromFollowAsset;
        localLinkPosFromFollowAsset = information.localLinkPosFromFollowAsset;

        Guid = information.guid;

        AbstractAsset asset = TwinPlayer.Instance.GetAsset(information.assetId);

        if (asset != null)
        {
            if (information.partName == "")
                followedAsset = asset;
            else
                followedAsset = (asset as GenericProduct)?.GetChildPartWithName(information.partName) as AbstractAsset;

            if (followedAsset == null)
                return false;

            transform.position = followedAsset.transform.TransformPoint(localPosFromFollowAsset);
        }
        else
            return false;

        //public int assetId = -1;
        //public string partName = "";

        return true;
    }

    public void GeneratesGUID()
    {
        Guid = System.Guid.NewGuid().ToString();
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

        foreach (UMI3DLoadableEntity node in gameObject.GetComponentsInChildren<UMI3DLoadableEntity>())
            operations.Add(node.GetLoadEntity());

        if (interactable == null)
        {
            interactable = cardNode.gameObject.AddComponent<UMI3DInteractable>();
            interactable.Display.name = "Annotation";

            interactable.objectNodeId.SetValue(node);

            annotationText = cardNode.gameObject.AddComponent<StringParameter>();
            annotationText.Display.name = "Text";
            annotationText.onChange.AddListener(ev => {
                Transaction transaction = TransactionHelper.Create(true);
                transaction.AddIfNotNull(EditText(ev.value));
                TransactionHelper.Dispatch(transaction);
            });
            operations.Add(annotationText.GetLoadEntity());

            annotationSignature = cardNode.gameObject.AddComponent<StringParameter>();
            annotationSignature.Display.name = "Signature";
            annotationSignature.onChange.AddListener(ev =>
            {
                Transaction transaction = TransactionHelper.Create(true);
                transaction.AddIfNotNull(EditSignature(ev.value));
                TransactionHelper.Dispatch(transaction);
            });
            operations.Add(annotationSignature.GetLoadEntity());

            moveEvent = cardNode.gameObject.AddComponent<UMI3DEvent>();
            moveEvent.Display.name = "Move";
            moveEvent.Hold = true;
            moveEvent.onHold.AddListener(OnMoveHold);
            moveEvent.onRelease.AddListener(OnMoveRelease);
            operations.Add(moveEvent.GetLoadEntity());

            interactable.objectInteractions.Add(annotationText);
            interactable.objectInteractions.Add(annotationSignature);
            interactable.objectInteractions.Add(moveEvent);
            operations.Add(interactable.GetLoadEntity());

        }

        return operations;
    }

    /// <summary>
    /// Opens a pop up to ask users to confirm if they want to delete the annotation. 
    /// </summary>
    public void AskForDelete()
    {
        Transaction transaction = TransactionHelper.Create(true);

        transaction.AddIfNotNull(binIcon.objectActive.SetValue(false));
        transaction.AddIfNotNull(confirmDeletePopUp.objectActive.SetValue(true));

        TransactionHelper.Dispatch(transaction);
    }

    /// <summary>
    /// Cancels the delete.
    /// </summary>
    public void CancelDelete()
    {
        Transaction transaction = TransactionHelper.Create(true);

        transaction.AddIfNotNull(binIcon.objectActive.SetValue(true));
        transaction.AddIfNotNull(confirmDeletePopUp.objectActive.SetValue(false));

        TransactionHelper.Dispatch(transaction);
    }

    /// <summary>
    /// Deletes the entity.
    /// </summary>
    public void Delete(InteractionEventContent content)
    {
        Transaction transaction = TransactionHelper.Create(true);

        LogDelete(content.user.Id());

        foreach (UMI3DLoadableEntity node in gameObject.GetComponentsInChildren<UMI3DLoadableEntity>())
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
        textBeingModified = newText;

        uiText.GetComponent<Text>().text = textBeingModified;

        return uiText.Text.SetValue(textBeingModified);
    }

    /// <summary>
    /// Edit signature text.
    /// </summary>
    /// <param name="newSignature"></param>
    /// <returns></returns>
    public Operation EditSignature(string newSignature)
    {
        signatureBeingModified = newSignature;

        uiSignature.GetComponent<Text>().text = signatureBeingModified;

        return uiSignature.Text.SetValue(signatureBeingModified);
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
        if (movedBy != null)
            return operations;

        movedBy = user;

        Transform bone = TwinPlayer.Instance.GetRealBoneTransform(user, boneType);

        positionOffsetWhileBinded = bone.InverseTransformPoint(transform.position);

        binding = new BoneBinding(cardNode.Id(), user.Id(), boneType)
        {
            offsetRotation = new Quaternion(),
            offsetPosition = positionOffsetWhileBinded,
            syncPosition = true,
            syncRotation = true
        };

        operations.AddRange(umi3d.edk.binding.BindingManager.Instance.AddBinding(binding));

        bindedToBone = boneType;

        return operations;
    }

    /// <summary>
    /// Stops a position edition started with <see cref="ModeMove(UMI3DCollaborationUser, uint)"/>.
    /// </summary>
    /// <returns></returns>
    public List<Operation> CancelModeMove()
    {
        var operations = new List<Operation>();
        if (movedBy == null)
            return operations;

        operations.AddRange(umi3d.edk.binding.BindingManager.Instance.RemoveBinding(binding));
        binding = null;

        Transform bone = TwinPlayer.Instance.GetRealBoneTransform(movedBy, bindedToBone);

        transform.position = bone.TransformPoint(positionOffsetWhileBinded);

        operations.Add(node.objectPosition.SetValue(transform.localPosition));
        operations.AddRange(UpdateLinkToAsset(true));

        movedBy = null;

        bindedToBone = 0;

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
        if (followedAsset == null)
        {
            return new List<Operation>() { linkToAsset.objectScale.SetValue(new Vector3(linkToAsset.transform.localScale.x, linkToAsset.transform.localScale.y, 0)) };
        }

        Vector3 posToLinkTo = followedAsset.transform.TransformPoint(localLinkPosFromFollowAsset);

        if (!forceUpdate && lastLinkPos == linkToAsset.transform.position && lastFollowPos == posToLinkTo)
            return new List<Operation>();

        linkToAsset.transform.LookAt(posToLinkTo);

        linkToAsset.transform.localScale = new Vector3(linkToAsset.transform.localScale.x, linkToAsset.transform.localScale.y, Vector3.Distance(linkToAsset.transform.position, posToLinkTo));

        lastLinkPos = linkToAsset.transform.position;
        lastFollowPos = posToLinkTo;

        return new List<Operation>()
        {
            linkToAsset.objectRotation.SetValue(linkToAsset.transform.localRotation),
            linkToAsset.objectScale.SetValue(linkToAsset.transform.localScale)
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
        transaction.AddIfNotNull(deletePopUp.objectActive.SetValue(false));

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
        transaction.AddIfNotNull(deletePopUp.objectActive.SetValue(true));

        TransactionHelper.Dispatch(transaction);
    }

    #endregion

    #region Getters

    public bool IsMovedBy(UMI3DCollaborationUser user)
    {
        return movedBy == user;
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
                ActionLog.PrepareString(Guid, false, false),
                ActionLog.EmptyString,
                ActionLog.EmptyString,
                time,
                ActionLog.PrepareString(node.Id(), false, false),
                ActionLog.PrepareString(node.name, true, true));
        }
    }

    #endregion

    private void Update()
    {
        if (followedAsset == null)
            return;

        Transaction transaction = TransactionHelper.Create(false);

        if (movedBy != null)
        {
            Transform bone = TwinPlayer.Instance.GetRealBoneTransform(movedBy, bindedToBone);

            transform.position = bone.TransformPoint(positionOffsetWhileBinded);

            transaction.AddIfNotNull(node.objectPosition.SetValue(transform.localPosition));

            localPosFromFollowAsset = followedAsset.transform.InverseTransformPoint(transform.position);
        }
        else if (lastPos != followedAsset.transform.position)
        {
            transform.position = followedAsset.transform.TransformPoint(localPosFromFollowAsset);

            transaction.AddIfNotNull(node.objectPosition.SetValue(transform.localPosition));

            lastPos = followedAsset.transform.position;
        }

        transaction.AddIfNotNull(UpdateLinkToAsset());

        TransactionHelper.Dispatch(transaction);
    }

    #endregion
}

public enum AnnotationStyle { Normal, Warning, HighPriority };