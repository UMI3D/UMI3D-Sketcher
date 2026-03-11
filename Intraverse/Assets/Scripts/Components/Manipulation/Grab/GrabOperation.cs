using DigitalTwinMaker;
using DigitalTwinMaker.Connector;
using DigitalTwinMaker.Scene;
using Gfi.Utils.Json;
using System.Collections;
using System.Linq;
using umi3d.common.userCapture;
using umi3d.edk;
using umi3d.edk.collaboration;
using umi3d.edk.interaction;
using umi3d.edk.userCapture;
using umi3d.edk.userCapture.binding;
using UnityEngine;

/// <summary>
/// This class defines an operation which can be done by a ComponentManipulationGrab.
/// </summary>
public class GrabOperation : AbstractManipulationOperation
{
    #region Fields

    /// <summary>
    /// Target position (world space).
    /// </summary>
    private Vector3 targetPosition;

    /// <summary>
    /// Getter for <see cref=" targetPosition"/>.
    /// </summary>
    public Vector3 TargetPosition => targetPosition;

    /// <summary>
    /// Target rotation (world rotation).
    /// </summary>
    private Quaternion targetRotation;

    /// <summary>
    /// Getter for <see cref="targetRotation"/>
    /// </summary>
    public Quaternion TargetRotation => targetRotation;

    /// <summary>
    /// Does have to check rotation to consider the operation is done ?
    /// </summary>
    private bool checkRotation = true;

    /// <summary>
    /// Tolerence between targetPosition and grabbed objet position.
    /// </summary>
    private float distanceTolerance;

    /// <summary>
    /// Tolerance between targetRotation and grabbed object rotation.
    /// </summary>
    private float rotationTolerance;

    /// <summary>
    /// Target transform ghost.
    /// </summary>
    private GameObject ghost;

    /// <summary>
    /// Destination referentialFrame.
    /// </summary>
    private AbstractAsset referentialFrame;

    /// <summary>
    /// Getter for <see cref="referentialFrame"/>
    /// </summary>
    public AbstractAsset ReferentialFrame => referentialFrame;

    /// <summary>
    /// Destination referential frame id if <see cref="referentialFrame"/> is not a <see cref="GenericPart"/>.
    /// </summary>
    private int referentialFrameId = -1;

    /// <summary>
    /// Associated product for <see cref="referentialFrame"/> if it is a <see cref="GenericPart"/>.
    /// </summary>
    private int referentialAssociatedProductId = -1;

    /// <summary>
    /// Referential name, required if <see cref="referentialFrame"/> if it is a <see cref="GenericPart"/>.
    /// </summary>
    private string referentialFrameName = string.Empty;

    /// <summary>
    /// Binding used for users who do not have hand tracking;
    /// </summary>
    private BoneBinding binding;

    #endregion

    #region Methods

    public GrabOperation(InformationManipulationOperationMessage msg, AbstractManipulationComponent manipulation) : base(msg, manipulation)
    {
        ConnectorManager.StartCoroutine(CreateGhostCoroutine());

        UpdateSpecificData(msg);
    }

    /// <summary>
    /// <inheritdoc/>
    /// </summary>
    /// <param name="interaction"></param>
    public override void OnPick(AbstractInteraction.InteractionEventContent interaction)
    {
        base.OnPick(interaction);
        var user = (interaction.user as UMI3DCollaborationUser);

        if (user != null)
        {
            var grab = manipulation as ComponentManipulationGrab;
            grab.user = user;
            Transaction transaction = TransactionHelper.Create(true);

            (Vector3 vPpos, Quaternion vProt) vP = TwinPlayer.Instance.GetControllerTransform(user, BoneType.Viewpoint);

            transaction.AddIfNotNull(grab.releaseTool.GetSwitchTool(grab.Interactable, false, new System.Collections.Generic.HashSet<UMI3DUser> { user }));

            Vector3 localDistanceFromUser = Matrix4x4.TRS(vP.vPpos, vP.vProt, Vector3.one).inverse.MultiplyPoint(grab.Asset.transform.position);
            Quaternion rotationOffset = Quaternion.Inverse(vP.vProt) * grab.Asset.transform.rotation;

            binding = new BoneBinding(grab.Asset.object3D.Id(), user.Id(), BoneType.Viewpoint)
            {
                offsetRotation = rotationOffset,
                offsetPosition = localDistanceFromUser,
                syncPosition = true,
                syncRotation = true,
                bindToController = true
            };
            grab.binding = binding;

            transaction.AddIfNotNull(umi3d.edk.binding.BindingManager.Instance.AddBinding(binding));

            TransactionHelper.Dispatch(transaction);

            grab.StartUpdatePositionCoroutine(user, BoneType.Viewpoint, localDistanceFromUser, rotationOffset);

            grab.OnManipulationStart(user);

            grab.oldOnGrabEvent.RaiseEvent(user.Id(), false);
            grab.unityOnGrabEvent?.Invoke(user);
        }
    }

    private IEnumerator CreateGhostCoroutine()
    {
        while (TwinPlayer.Instance.IsSceneLoading() || TwinPlayer.Instance.IsSceneDiffLoading())
        {
            yield return null;
        }

        CreateGhost();
        ghost.transform.position = targetPosition;
        ghost.transform.rotation = targetRotation;
    }

    /// <summary>
    /// Creates a ghost from ComponentGrabManipulation.Asset.
    /// </summary>
    private void CreateGhost()
    {
        var grab = manipulation as ComponentManipulationGrab;
        ghost = GameObject.Instantiate(grab.Asset.gameObject);
        ghost.transform.localScale = grab.AssetTransform.lossyScale;
        ghost.name = grab.Asset.name + "_Ghost";

        foreach (AbstractAsset abstractAsset in ghost.GetComponentsInChildren<AbstractAsset>())
        {
            abstractAsset.Name = System.Guid.NewGuid().ToString();
            abstractAsset.id = -1;
            abstractAsset.currentState = null;
            abstractAsset.needDeleteDiff = false;
            Object.Destroy(abstractAsset);
        }


        foreach (UMI3DInteractable interactable in ghost.GetComponentsInChildren<UMI3DInteractable>())
            Object.Destroy(interactable);

        foreach (UMI3DModel model in ghost.GetComponentsInChildren<UMI3DModel>())
            Object.Destroy(model);

        foreach (UMI3DSubModel model in ghost.GetComponentsInChildren<UMI3DSubModel>())
            Object.Destroy(model);

        foreach (UMI3DEvent ev in ghost.GetComponentsInChildren<UMI3DEvent>())
            Object.Destroy(ev);

        foreach (Collider collider in ghost.GetComponentsInChildren<Collider>())
            Object.Destroy(collider);

        foreach (DigitalTwinMaker.Viewport.ClickableObject clickable in ghost.GetComponentsInChildren<DigitalTwinMaker.Viewport.ClickableObject>()) //Back end is not supposed to modify this, it's a trick for now
            Object.Destroy(clickable);

        var ghostMat = new Material(Shader.Find("Universal Render Pipeline/Lit"));
        ghostMat.SetColor("_BaseColor", new Color(1f, .66f, .17f, .333f));
        ghostMat.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.One);
        ghostMat.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
        ghostMat.SetInt("_ZWrite", 0);
        ghostMat.DisableKeyword("_ALPHATEST_ON");
        ghostMat.DisableKeyword("_ALPHABLEND_ON");
        ghostMat.EnableKeyword("_ALPHAPREMULTIPLY_ON");
        ghostMat.SetFloat("_Surface", 1);
        ghostMat.renderQueue = 3000;

        foreach (Renderer renderer in ghost.GetComponentsInChildren<Renderer>())
        {
            int nbOfMat = renderer.sharedMaterials.Length;
            Material[] mats = Enumerable.Repeat(ghostMat, nbOfMat).ToArray();
            renderer.materials = mats;
        }

    }

    private void SetReferentialData()
    {
        var grab = manipulation as ComponentManipulationGrab;

        if (!string.IsNullOrEmpty(referentialFrameName)) // It means referentialFrame is a part
        {
            grab.Asset.StartCoroutine(SetReferentialFrame(referentialAssociatedProductId, referentialFrameName));
        }
        else if (referentialFrameId != -1)// It means referentialFrame is a Twin Asset or a product
        {
            grab.Asset.StartCoroutine(SetReferentialFrame(referentialFrameId));
        }
        else
        {
            referentialFrame = null;
        }
    }

    /// <summary>
    /// Inits <see cref="referentialFrame"/> if it is a <see cref="TwinAsset"/> or a <see cref="GenericProduct"/>.
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    private IEnumerator SetReferentialFrame(int id)
    {
        while (TwinPlayer.Instance.IsSceneLoading() || TwinPlayer.Instance.IsSceneDiffLoading())
            yield return null;

        referentialFrame = TwinPlayer.Instance.GetAsset(id);

        if (referentialFrame == null)
            Debug.LogError("Impossible to set referential frame for grab operation. Object with id " + id + " not found");
    }

    /// <summary>
    ///Inits <see cref="referentialFrame"/> if it is a <see cref="GenericPart"/>.
    /// </summary>
    /// <param name="productId"></param>
    /// <param name="partName"></param>
    /// <returns></returns>
    private IEnumerator SetReferentialFrame(int productId, string partName)
    {
        while (TwinPlayer.Instance.IsSceneLoading() || TwinPlayer.Instance.IsSceneDiffLoading())
            yield return null;

        var associatedProduct = TwinPlayer.Instance.GetAsset(productId) as GenericProduct;
        if (associatedProduct != null)
        {
            referentialFrame = associatedProduct.GetChildPartWithName(partName) as AbstractAsset;
            yield return null;
        }

        if (referentialFrame == null)
            Debug.LogError("Impossible to set referential frame for grab operation. Part with name " + partName + " not found");
    }

    #endregion


    #region Abstract Manipulation Operation

    public override InformationProcessOperationMessage GetInformation()
    {
        int id = referentialFrame == null ? -1 : referentialFrame.id;

        var msg = new InformationOperationGrabMessage
        {
            targetPosition = targetPosition,
            targetRotation = targetRotation,
            checkRotation = checkRotation,
            distanceTolerance = distanceTolerance,
            rotationTolerance = rotationTolerance,
            referentialFrameId = id,
            referentialFrameName = referentialFrameName,
            referentialAssociatedProductId = referentialAssociatedProductId,
        };
        SetInformationMessage(msg);

        return msg;
    }

    /// <summary>
    /// <inheritdoc></inheritdoc>/>
    /// </summary>
    /// <param name="message"></param>
    protected override void UpdateSpecificData(InformationProcessOperationMessage message)
    {
        if (message is InformationOperationGrabMessage grabMsg)
        {
            targetPosition = grabMsg.targetPosition;
            targetRotation = grabMsg.targetRotation;
            checkRotation = grabMsg.checkRotation;
            distanceTolerance = grabMsg.distanceTolerance;
            rotationTolerance = grabMsg.rotationTolerance;
            referentialFrameId = grabMsg.referentialFrameId;
            referentialAssociatedProductId = grabMsg.referentialAssociatedProductId;
            referentialFrameName = grabMsg.referentialFrameName;

            if (ghost != null)
            {
                ghost.transform.position = targetPosition;
                ghost.transform.rotation = targetRotation;
            }

            SetReferentialData();
        }
        else
        {
            Debug.LogError("This operation can only be updated with a InformationOperationGrabMessage, not a " + message.GetType());
        }
    }

    public void SetTargetTransform(Vector3 position, Quaternion rotation)
    {
        targetRotation = rotation;
        targetPosition = position;

        ghost.transform.position = targetPosition;
        ghost.transform.rotation = targetRotation;
    }

    /// <summary>
    /// <inheritdoc/>
    /// </summary>
    /// <returns></returns>
    public override bool CheckStartState()
    {
        var grab = manipulation as ComponentManipulationGrab;

        bool res = false;

        if (grab != null)
        {
            if (grab.Asset is GenericPart && referentialFrame == null)
            {
                res = false;
            }
            else
                res = true;
        }
        else
        {
            Debug.LogError("This operation can only work with a ComponentManipulationGrab, not a " + manipulation.GetType());
        }

        return res;
    }

    /// <summary>
    /// <inheritdoc/>
    /// </summary>
    /// <returns></returns>
    public override bool CheckIfValidationCondition(AbstractManipulationComponent manipulation)
    {
        var grab = manipulation as ComponentManipulationGrab;

        if (grab != null)
        {
            bool res = Vector3.Distance(grab.AssetTransform.position, targetPosition) < distanceTolerance;

            if (checkRotation && res == true && TwinPlayer.AreUserHandsTracked(grab.user))
            {
                res = Quaternion.Angle(grab.AssetTransform.rotation, targetRotation) < rotationTolerance;
            }

            return res;
        }
        else
            return false;
    }


    /// <summary>
    /// <inheritdoc/>
    /// </summary>
    public override void Clear()
    {
        base.Clear();
        Object.Destroy(ghost);
    }

    #endregion
}

#region Message 

/// <summary>
/// <inheritdoc/>
/// </summary>
public class InformationOperationGrabMessage : InformationManipulationOperationMessage
{
    public SerializableVector3 targetPosition = Vector3.zero;

    public SerializableQuaternion targetRotation = Quaternion.identity;

    public bool checkRotation;

    public float distanceTolerance;

    public float rotationTolerance;

    public int referentialFrameId = -1;

    public int referentialAssociatedProductId = -1;

    public string referentialFrameName;
}

#endregion