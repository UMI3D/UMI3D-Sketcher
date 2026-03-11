using DigitalTwinMaker;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using umi3d.common;
using umi3d.edk;
using umi3d.edk.collaboration;
using umi3d.edk.interaction;
using UnityEngine;

/// <summary>
/// This class displays a measure done by a user in 3D space.
/// </summary>
public class DimensionsDisplayer : MonoBehaviour
{
    #region Fields

    [Header("Main elements")]
    public UMI3DNode mainNode;

    /// <summary>
    /// Start and end of measure.
    /// </summary>
    public DimensionPoint[] points;

    public UMI3DNode diagonal;

    public UMI3DNode volume;

    [Header("Volume corners")]
    public UMI3DNode[] bottomCorners;

    public UMI3DNode[] topCorners;

    [Header("Volume edges")]
    public UMI3DNode[] bottomEdges;

    public UMI3DNode[] heightEdges;

    public UMI3DNode[] topEdges;

    [Header("Text")]
    public UIText diagonalText;
    public UICanvas diagonalCanvas;

    public UIText widthText;
    public UICanvas widthCanvas;

    public UIText depthText;
    public UICanvas depthCanvas;

    public UIText heightText;
    public UICanvas heightCanvas;

    [Space]
    public float minTextScale = 0.001f;
    public float maxTextScale = 0.005f;

    /// <summary>
    /// Unique ID
    /// </summary>
    public string GUID { get; private set; }

    /// <summary>
    /// Associated design review tool.
    /// </summary>
    private DimensionsTool dimensionsTool;

    /// <summary>
    /// Framerate used to update the server when a user edits this object.
    /// </summary>
    private readonly float sendDataFramerate = 1 / 25f;

    /// <summary>
    /// Is this object currently edited ?
    /// </summary>
    public bool IsBeingEdited { get; private set; } = false;

    public bool IsBeingEditedFirstTime { get; private set; } = true;

    /// <summary>
    /// Maximum distance used to snap point to an object.
    /// </summary>
    private readonly float snapDistance = 20;

    /// <summary>
    /// True if the two point was set after being initialized.
    /// </summary>
    public bool IsCompletelyInitialized => this.points[0].isInitialized && this.points[1].isInitialized;

    public Vector3 FrameOfReferenceUp => this.dimensionsTool.FrameOfReference != null ? this.dimensionsTool.FrameOfReference.transform.up : Vector3.up;

    public Vector3 FrameOfReferenceRight => this.dimensionsTool.FrameOfReference != null ? this.dimensionsTool.FrameOfReference.transform.right : Vector3.right;

    public Vector3 FrameOfReferenceForward => this.dimensionsTool.FrameOfReference != null ? this.dimensionsTool.FrameOfReference.transform.forward : Vector3.forward;

    //Edition data
    private UMI3DCollaborationUser editedBy;
    private uint editionBone;
    private DimensionPoint pointEdited;
    private Vector3 previousPosition;
    private Coroutine editionCoroutine;
    private float width;
    private float height;
    private float depth;
    private float diagonaleDistance;

    #endregion

    #region Methods

    #region Load/Delete

    private void Awake()
    {
        Debug.Assert(this.points.Length == 2);
    }

    /// <summary>
    /// Returns necessary operations to load this prefab.
    /// </summary>
    /// <returns></returns>
    public List<Operation> GetLoad()
    {
        var operations = new List<Operation>();

        foreach (UMI3DLoadableEntity node in this.gameObject.GetComponentsInChildren<UMI3DLoadableEntity>())
            operations.Add(node.GetLoadEntity());

        return operations;
    }

    /// <summary>
    /// Returns necessary operations to remove this prefab.
    /// </summary>
    /// <returns></returns>
    public List<Operation> Delete()
    {
        var operations = new List<Operation>();

        this.dimensionsTool.NotifyDelete(this);

        foreach (UMI3DLoadableEntity node in this.gameObject.GetComponentsInChildren<UMI3DLoadableEntity>())
            operations.Add(node.GetDeleteEntity());

        Destroy(this.mainNode.gameObject);

        return operations;
    }

    #endregion

    #region Setup

    /// <summary>
    /// Must be call just after being initialized to correctly set up the displayer. (so before calling this.Load()).
    /// </summary>
    /// <param name="tool"></param>
    public void SetUp(DimensionsTool tool, bool firstSetUp = false)
    {
        this.dimensionsTool = tool;
        this.GUID = System.Guid.NewGuid().ToString();

        foreach (DimensionPoint point in this.points)
        {
            point.interactable.onHoverEnter.AddListener(OnHoverEnter);
            point.interactable.onHoverExit.AddListener(OnHoverExit);
            point.interactable.objectInteractions.Add(tool.editDimensionDisplayer);
            point.interactable.objectInteractions.Add(tool.deleteDimensionDisplayer);

            if (!firstSetUp)
            {
                point.isInitialized = true;
                this.IsBeingEditedFirstTime = false;
            }
        }
    }

    #endregion

    #region Interactions

    /// <summary>
    /// If this displayer is not already edited, starts a mode to let users set the <see cref="point"/> position.
    /// </summary>
    /// <param name="interaction"></param>
    /// <param name="point"></param>
    public List<Operation> OnEdit(AbstractInteraction.InteractionEventContent interaction, DimensionPoint point, bool onlyDisplayFirstPoint, UMI3DInteractable toolToReplace)
    {
        var operations = new List<Operation>();

        if (!this.IsBeingEdited)
        {
            if (point == this.points[1])
                this.IsBeingEditedFirstTime = false;

            if (onlyDisplayFirstPoint)
            {
                operations.Add(this.points[1].node.objectActive.SetValue(false));
                operations.Add(this.diagonal.objectActive.SetValue(false));
                operations.Add(this.diagonalCanvas.objectActive.SetValue(false));
                operations.Add(this.volume.objectActive.SetValue(false));
            }
            else
            {
                operations.Add(this.points[1].node.objectActive.SetValue(true));
                operations.Add(this.diagonal.objectActive.SetValue(true));
                operations.Add(this.diagonalCanvas.objectActive.SetValue(true));
                operations.Add(this.volume.objectActive.SetValue(true));
            }

            operations.Add(this.dimensionsTool.editDimensionsTool.GetSwitchTool(toolToReplace, false, new HashSet<UMI3DUser> { interaction.user }));

            foreach (DimensionPoint pt in this.points)
            {
                operations.Add(pt.interactable.objectActive.SetValue(false));
                if (this.dimensionsTool.FrameOfReference != null)
                {
                    pt.node.transform.rotation = this.dimensionsTool.FrameOfReference.transform.rotation;
                    operations.Add(pt.node.objectRotation.SetValue(pt.node.transform.localRotation));
                }

                foreach (UMI3DNode model in pt.models)
                {
                    operations.Add(model.objectHasCollider.SetValue(false));
                }
            }

            this.dimensionsTool.OnUserStartEditing(interaction.user, this);
            this.previousPosition = point.node.transform.position;
            this.editionCoroutine = StartCoroutine(EditCoroutine(interaction.user, point, interaction.boneType));
        }
        else
        {
            NotifyImpossibleToEdit(interaction.user);
        }

        return operations;
    }

    /// <summary>
    /// Make the point follow the user's interaction's bone.
    /// </summary>
    /// <param name="interaction"></param>
    /// <param name="point"></param>
    /// <returns></returns>
    private IEnumerator EditCoroutine(UMI3DUser u, DimensionPoint point, uint boneType)
    {
        if (u is not UMI3DCollaborationUser user)
        {
            Debug.LogError("User must be a UMI3DCollaborationUser. Please contact an UMI3D Expert");
        }
        else
        {
            this.IsBeingEdited = true;
            this.editedBy = user;
            this.editionBone = boneType;
            this.pointEdited = point;

            (Vector3 position, Quaternion rotation) bone;
            bone = TwinPlayer.Instance.GetControllerTransform(user, boneType);

            Transaction transaction;

            Vector3 offset = Vector3.forward;

            if (this.IsCompletelyInitialized)
            {
                offset = Quaternion.Inverse(bone.rotation) * (point.node.transform.position - bone.position);
            }
            else
            {
                if (TwinPlayer.AreUserHandsTracked(user))
                    offset *= .1f;
                else
                    offset *= .75f;
            }

            while (user != null)
            {
                transaction = TransactionHelper.Create(false);

                bone = TwinPlayer.Instance.GetControllerTransform(user, boneType);

                point.node.transform.position = bone.position + bone.rotation * offset;
                transaction.AddIfNotNull(point.node.objectPosition.SetValue(point.node.transform.position));

                transaction.AddIfNotNull(UpdateDisplay());

                TransactionHelper.Dispatch(transaction);

                yield return new WaitForSeconds(this.sendDataFramerate);
            }
        }
    }

    /// <summary>
    /// Stops displayer edition.
    /// </summary>
    /// <param name="useSnap"></param>
    public List<Operation> StopEditing(bool useSnap)
    {
        var operations = new List<Operation>();

        if (this.editionCoroutine != null)
        {
            StopCoroutine(this.editionCoroutine);
            if (useSnap)
                operations.AddRange(SnapPoint(this.pointEdited));
            else
                operations.AddRange(SetPosition(this.pointEdited));
        }
        else
        {
            Debug.Log("No edition coroutine found. Should not happen.");
        }

        foreach (DimensionPoint pt in this.points)
        {
            operations.Add(pt.interactable.objectActive.SetValue(true));
            foreach (UMI3DNode model in pt.models)
            {
                operations.Add(model.objectHasCollider.SetValue(true));
            }
        }

        this.dimensionsTool.OnUserStopEditing(this.editedBy, this);

        this.IsBeingEdited = false;
        this.editedBy = null;
        this.editionBone = 0;
        this.pointEdited = null;

        return operations;
    }

    /// <summary>
    /// Updates all texts and volumes according to <see cref="points"/> positions.
    /// </summary>
    public List<Operation> UpdateDisplay()
    {
        Vector3 up = this.FrameOfReferenceUp;
        Vector3 forward = this.FrameOfReferenceForward;
        Vector3 right = this.FrameOfReferenceRight;

        var operations = new List<Operation>();

        Vector3 start = this.points[0].node.transform.position;
        Vector3 end = this.points[1].node.transform.position;

        Vector3 diag = end - start;

        this.diagonaleDistance = Vector3.Distance(start, end);

        //Set diagonal text
        operations.Add(this.diagonalText.Text.SetValue(MeasureToString(this.diagonaleDistance)));
        this.diagonalCanvas.transform.position = (start + end) / 2 + Vector3.up * 0.1f * this.diagonaleDistance;
        operations.Add(this.diagonalCanvas.objectPosition.SetValue(this.diagonalCanvas.transform.localPosition));
        this.diagonalCanvas.transform.localScale = Vector3.one * Mathf.Clamp(Mathf.Abs(this.diagonaleDistance) * this.maxTextScale, this.minTextScale, this.maxTextScale);
        operations.Add(this.diagonalCanvas.objectScale.SetValue(this.diagonalCanvas.transform.localScale));

        //Set diagonal position
        this.diagonal.transform.position = this.points[0].node.transform.position;
        this.diagonal.transform.LookAt(this.points[1].node.transform.position);
        this.diagonal.transform.localScale = new Vector3(1, 1, this.diagonaleDistance);
        operations.Add(this.diagonal.objectPosition.SetValue(this.diagonal.transform.localPosition));
        operations.Add(this.diagonal.objectRotation.SetValue(this.diagonal.transform.localRotation));
        operations.Add(this.diagonal.objectScale.SetValue(this.diagonal.transform.localScale));

        //Set bottomCorners.
        this.width = Vector3.Dot(diag, right);
        this.depth = Vector3.Dot(diag, forward);
        this.height = Vector3.Dot(diag, up);

        this.bottomCorners[0].transform.position = start + right * this.width;
        this.bottomCorners[1].transform.position = start + right * this.width + forward * this.depth;
        this.bottomCorners[2].transform.position = start + forward * this.depth;
        operations.Add(this.bottomCorners[0].objectPosition.SetValue(this.bottomCorners[0].transform.localPosition));
        operations.Add(this.bottomCorners[1].objectPosition.SetValue(this.bottomCorners[1].transform.localPosition));
        operations.Add(this.bottomCorners[2].objectPosition.SetValue(this.bottomCorners[2].transform.localPosition));

        //Set topCorners.
        this.topCorners[0].transform.position = end - forward * this.depth;
        this.topCorners[1].transform.position = end - right * this.width;
        this.topCorners[2].transform.position = end - right * this.width - forward * this.depth;
        operations.Add(this.topCorners[0].objectPosition.SetValue(this.topCorners[0].transform.localPosition));
        operations.Add(this.topCorners[1].objectPosition.SetValue(this.topCorners[1].transform.localPosition));
        operations.Add(this.topCorners[2].objectPosition.SetValue(this.topCorners[2].transform.localPosition));

        //Set edges      
        //Bottom
        UMI3DNode currentEdge = this.bottomEdges[0];
        currentEdge.transform.position = start;
        currentEdge.transform.LookAt(this.bottomCorners[0].transform.position);
        currentEdge.transform.localScale = new Vector3(1, 1, Mathf.Abs(this.width));
        operations.Add(currentEdge.objectPosition.SetValue(currentEdge.transform.localPosition));
        operations.Add(currentEdge.objectRotation.SetValue(currentEdge.transform.localRotation));
        operations.Add(currentEdge.objectScale.SetValue(currentEdge.transform.localScale));

        currentEdge = this.bottomEdges[1];
        currentEdge.transform.position = this.bottomCorners[0].transform.position;
        currentEdge.transform.LookAt(this.bottomCorners[1].transform.position);
        currentEdge.transform.localScale = new Vector3(1, 1, Mathf.Abs(this.depth));
        operations.Add(currentEdge.objectPosition.SetValue(currentEdge.transform.localPosition));
        operations.Add(currentEdge.objectRotation.SetValue(currentEdge.transform.localRotation));
        operations.Add(currentEdge.objectScale.SetValue(currentEdge.transform.localScale));

        currentEdge = this.bottomEdges[2];
        currentEdge.transform.position = this.bottomCorners[1].transform.position;
        currentEdge.transform.LookAt(this.bottomCorners[2].transform.position);
        currentEdge.transform.localScale = new Vector3(1, 1, Mathf.Abs(this.width));
        operations.Add(currentEdge.objectPosition.SetValue(currentEdge.transform.localPosition));
        operations.Add(currentEdge.objectRotation.SetValue(currentEdge.transform.localRotation));
        operations.Add(currentEdge.objectScale.SetValue(currentEdge.transform.localScale));

        currentEdge = this.bottomEdges[3];
        currentEdge.transform.position = start;
        currentEdge.transform.LookAt(this.bottomCorners[2].transform.position);
        currentEdge.transform.localScale = new Vector3(1, 1, Mathf.Abs(this.depth));
        operations.Add(currentEdge.objectPosition.SetValue(currentEdge.transform.localPosition));
        operations.Add(currentEdge.objectRotation.SetValue(currentEdge.transform.localRotation));
        operations.Add(currentEdge.objectScale.SetValue(currentEdge.transform.localScale));

        //Top
        currentEdge = this.topEdges[0];
        currentEdge.transform.position = end;
        currentEdge.transform.LookAt(this.topCorners[0].transform.position);
        currentEdge.transform.localScale = new Vector3(1, 1, Mathf.Abs(this.depth));
        operations.Add(currentEdge.objectPosition.SetValue(currentEdge.transform.localPosition));
        operations.Add(currentEdge.objectRotation.SetValue(currentEdge.transform.localRotation));
        operations.Add(currentEdge.objectScale.SetValue(currentEdge.transform.localScale));

        currentEdge = this.topEdges[1];
        currentEdge.transform.position = this.topCorners[0].transform.position;
        currentEdge.transform.LookAt(this.topCorners[2].transform.position);
        currentEdge.transform.localScale = new Vector3(1, 1, Mathf.Abs(this.width));
        operations.Add(currentEdge.objectPosition.SetValue(currentEdge.transform.localPosition));
        operations.Add(currentEdge.objectRotation.SetValue(currentEdge.transform.localRotation));
        operations.Add(currentEdge.objectScale.SetValue(currentEdge.transform.localScale));

        currentEdge = this.topEdges[2];
        currentEdge.transform.position = this.topCorners[1].transform.position;
        currentEdge.transform.LookAt(this.topCorners[2].transform.position);
        currentEdge.transform.localScale = new Vector3(1, 1, Mathf.Abs(this.depth));
        operations.Add(currentEdge.objectPosition.SetValue(currentEdge.transform.localPosition));
        operations.Add(currentEdge.objectRotation.SetValue(currentEdge.transform.localRotation));
        operations.Add(currentEdge.objectScale.SetValue(currentEdge.transform.localScale));

        currentEdge = this.topEdges[3];
        currentEdge.transform.position = end;
        currentEdge.transform.LookAt(this.topCorners[1].transform.position);
        currentEdge.transform.localScale = new Vector3(1, 1, Mathf.Abs(this.width));
        operations.Add(currentEdge.objectPosition.SetValue(currentEdge.transform.localPosition));
        operations.Add(currentEdge.objectRotation.SetValue(currentEdge.transform.localRotation));
        operations.Add(currentEdge.objectScale.SetValue(currentEdge.transform.localScale));

        //Height
        currentEdge = this.heightEdges[0];
        currentEdge.transform.position = start;
        currentEdge.transform.LookAt(this.topCorners[2].transform.position);
        currentEdge.transform.localScale = new Vector3(1, 1, Mathf.Abs(this.height));
        operations.Add(currentEdge.objectPosition.SetValue(currentEdge.transform.localPosition));
        operations.Add(currentEdge.objectRotation.SetValue(currentEdge.transform.localRotation));
        operations.Add(currentEdge.objectScale.SetValue(currentEdge.transform.localScale));

        currentEdge = this.heightEdges[1];
        currentEdge.transform.position = this.bottomCorners[0].transform.position;
        currentEdge.transform.LookAt(this.topCorners[0].transform.position);
        currentEdge.transform.localScale = new Vector3(1, 1, Mathf.Abs(this.height));
        operations.Add(currentEdge.objectPosition.SetValue(currentEdge.transform.localPosition));
        operations.Add(currentEdge.objectRotation.SetValue(currentEdge.transform.localRotation));
        operations.Add(currentEdge.objectScale.SetValue(currentEdge.transform.localScale));

        currentEdge = this.heightEdges[2];
        currentEdge.transform.position = this.bottomCorners[1].transform.position;
        currentEdge.transform.LookAt(end);
        currentEdge.transform.localScale = new Vector3(1, 1, Mathf.Abs(this.height));
        operations.Add(currentEdge.objectPosition.SetValue(currentEdge.transform.localPosition));
        operations.Add(currentEdge.objectRotation.SetValue(currentEdge.transform.localRotation));
        operations.Add(currentEdge.objectScale.SetValue(currentEdge.transform.localScale));

        currentEdge = this.heightEdges[3];
        currentEdge.transform.position = this.bottomCorners[2].transform.position;
        currentEdge.transform.LookAt(this.topCorners[1].transform.position);
        currentEdge.transform.localScale = new Vector3(1, 1, Mathf.Abs(this.height));
        operations.Add(currentEdge.objectPosition.SetValue(currentEdge.transform.localPosition));
        operations.Add(currentEdge.objectRotation.SetValue(currentEdge.transform.localRotation));
        operations.Add(currentEdge.objectScale.SetValue(currentEdge.transform.localScale));

        //Set width text
        operations.Add(this.widthText.Text.SetValue(MeasureToString(this.width)));
        this.widthCanvas.transform.position = (start + this.bottomCorners[0].transform.position) / 2 + up * 0.1f * Mathf.Abs(this.width);
        operations.Add(this.widthCanvas.objectPosition.SetValue(this.widthCanvas.transform.localPosition));
        this.widthCanvas.transform.localScale = Vector3.one * Mathf.Clamp(Mathf.Abs(this.width) * this.maxTextScale, this.minTextScale, this.maxTextScale);
        operations.Add(this.widthCanvas.objectScale.SetValue(this.widthCanvas.transform.localScale));

        //Set depth text
        operations.Add(this.depthText.Text.SetValue(MeasureToString(this.depth)));
        this.depthCanvas.transform.position = (start + this.bottomCorners[2].transform.position) / 2 + up * 0.1f * Mathf.Abs(this.depth);
        operations.Add(this.depthCanvas.objectPosition.SetValue(this.depthCanvas.transform.localPosition));
        this.depthCanvas.transform.localScale = Vector3.one * Mathf.Clamp(Mathf.Abs(this.depth) * this.maxTextScale, this.minTextScale, this.maxTextScale);
        operations.Add(this.depthCanvas.objectScale.SetValue(this.depthCanvas.transform.localScale));

        //Set height text
        operations.Add(this.heightText.Text.SetValue(MeasureToString(this.height)));
        this.heightCanvas.transform.position = (this.topCorners[0].transform.position + this.bottomCorners[0].transform.position) / 2 + right * 0.1f * Mathf.Abs(this.height);
        operations.Add(this.heightCanvas.objectPosition.SetValue(this.heightCanvas.transform.localPosition));
        this.heightCanvas.transform.localScale = Vector3.one * Mathf.Clamp(Mathf.Abs(this.height) * this.maxTextScale, this.minTextScale, this.maxTextScale);
        operations.Add(this.heightCanvas.objectScale.SetValue(this.heightCanvas.transform.localScale));

        return operations;
    }

    public List<Operation> UpdateMeasureLabels()
    {
        var operations = new List<Operation>
        {
            this.diagonalText.Text.SetValue(MeasureToString(this.diagonaleDistance)),
            this.widthText.Text.SetValue(MeasureToString(this.width)),
            this.depthText.Text.SetValue(MeasureToString(this.depth)),
            this.heightText.Text.SetValue(MeasureToString(this.height))
        };

        return operations;
    }

    /// <summary>
    /// Make sure that <see cref="points"/> are correctly set on clients and updates information displayed.
    /// </summary>
    /// <param name="point"></param>
    /// <param name="useSnap">TRye to snap the point on a surface ?</param>
    private List<Operation> SetPosition(DimensionPoint point)
    {
        var operations = new List<Operation>
        {
            point.node.objectPosition.SetValue(point.node.transform.position)
        };
        operations.AddRange(UpdateDisplay());
        point.isInitialized = true;

        return operations;
    }

    private List<Operation> SnapPoint(DimensionPoint point)
    {
        var operations = new List<Operation>();

        (Vector3 position, Quaternion rotation) = TwinPlayer.Instance.GetControllerTransform(this.editedBy, this.editionBone);

        RaycastHit[] hits = UnityEngine.Physics.RaycastAll(position, rotation * Vector3.forward, this.snapDistance);

        hits.Where(h => h.transform.GetComponent<UMI3DModel>() != null).OrderBy(h => Vector3.Distance(h.point, position));

        if (hits.Length >= 1)
        {
            point.node.transform.position = hits[0].point;
        }

        operations.AddRange(SetPosition(point));

        return operations;
    }

    /// <summary>
    /// Cancels a measure edition.
    /// </summary>
    public List<Operation> CancelEdit()
    {
        var operations = new List<Operation>();

        this.dimensionsTool.OnUserStopEditing(this.editedBy, this);

        if (!this.IsCompletelyInitialized)
        {
            operations.AddRange(Delete());
        }
        else
        {
            this.pointEdited.node.transform.position = this.previousPosition;
            operations.AddRange(StopEditing(false));
        }

        return operations;
    }

    /// <summary>
    /// Sends a notification to <see cref="user"/> to tell them t is not possible to currently edit this displayer.
    /// </summary>
    /// <param name="user"></param>
    public void NotifyImpossibleToEdit(UMI3DUser user)
    {
        Console.Log("Measure already used by another user.", DigitalTwinMaker.LOG_SEVERITY.Comment);

        Transaction transaction = TransactionHelper.Create(true);

        var notif = new UMI3DNotification(NotificationPriority.Low, "Measure mode enabled", "", 5.0f, null, null);
        transaction.AddIfNotNull(notif.GetLoadEntity(new HashSet<UMI3DUser> { user }));

        TransactionHelper.Dispatch(transaction);
    }

    /// <summary>
    /// When a point is hovered, project a tool to edit it.
    /// </summary>
    /// <param name="content"></param>
    private void OnHoverEnter(UMI3DInteractable.HoverEventContent content)
    {
        UMI3DUser user = content.user;

        if (!this.dimensionsTool.IsUserEditing(user))
        {
            bool ok = false;

            UMI3DInteractable editInteractable = null;

            foreach (DimensionPoint point in this.points)
            {
                if (point.models.Find(m => m.Id() == content.hoveredId) != null)
                {
                    this.dimensionsTool.OnUserStartHovering(content.user, this, point);
                    editInteractable = point.interactable;
                    ok = true;
                }
            }

            if (ok)
            {
                if (this.dimensionsTool.IsToolDeployedFor(user))
                {
                    Transaction transaction = TransactionHelper.Create(true);
                    transaction.AddIfNotNull(editInteractable.GetSwitchTool(this.dimensionsTool.createDimensionTool, false, new HashSet<UMI3DUser> { user }));
                    TransactionHelper.Dispatch(transaction);
                }
            }
            else
            {
                Debug.LogError("No match id for hover.interaction (" + content.hoveredId + " ) id and points' interactable ids");
            }
        }
    }

    /// <summary>
    /// When a point is no longer hovered, project switch to the tool to create new measures.
    /// </summary>
    /// <param name="content"></param>
    private void OnHoverExit(UMI3DInteractable.HoverEventContent content)
    {
        UMI3DUser user = content.user;

        if (!this.dimensionsTool.IsUserEditing(user) && this.dimensionsTool.IsToolDeployedFor(user))
        {
            Transaction transaction = TransactionHelper.Create(true);

            transaction.AddIfNotNull(this.dimensionsTool.createDimensionTool.GetSwitchTool(this.dimensionsTool.usersHovering[user].Item2.interactable, false, new HashSet<UMI3DUser> { user }));

            TransactionHelper.Dispatch(transaction);

            this.dimensionsTool.OnUserStopsHovering(content.user);
        }
    }

    #endregion

    #region Information

    /// <summary>
    /// Returns data which describes this prefab.
    /// </summary>
    /// <returns></returns>
    public DimensionsDisplayersInformation GetInformation()
    {
        return new DimensionsDisplayersInformation
        {
            guid = this.GUID,
            startPosition = this.points[0].node.transform.position,
            endPosition = this.points[1].node.transform.position,
        };
    }

    public List<Operation> SetInformation(DimensionsDisplayersInformation information)
    {
        var operations = new List<Operation>();

        this.GUID = information.guid;

        this.points[0].node.transform.position = information.startPosition;
        this.points[1].node.transform.position = information.endPosition;

        operations.AddRange(SetPosition(this.points[0]));
        operations.AddRange(SetPosition(this.points[1]));

        return operations;
    }

    #endregion

    #region Utility 

    public string MeasureToString(float distance)
    {
        distance = Mathf.Abs(distance);
        string res = string.Empty;

        switch (this.dimensionsTool.Unit)
        {
            case MeasureUnit.Meter:
                res = System.Math.Round(distance, 2) + " m";
                break;
            case MeasureUnit.Centimeter:
                res = System.Math.Round(distance * 100, 2) + " cm";
                break;
            case MeasureUnit.Millimeter:
                res = System.Math.Round(distance * 1000, 2) + " mm";
                break;
            default:
                break;
        }

        return res;
    }

    #endregion

    #endregion
}

[System.Serializable]
public class DimensionPoint
{
    public UMI3DInteractable interactable;

    public UMI3DNode node;

    public List<UMI3DNode> models;

    public bool isInitialized = false;
}