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
    public bool IsCompletelyInitialized => points[0].isInitialized && points[1].isInitialized;

    public Vector3 FrameOfReferenceUp => dimensionsTool.FrameOfReference != null ? dimensionsTool.FrameOfReference.transform.up : Vector3.up;

    public Vector3 FrameOfReferenceRight => dimensionsTool.FrameOfReference != null ? dimensionsTool.FrameOfReference.transform.right : Vector3.right;

    public Vector3 FrameOfReferenceForward => dimensionsTool.FrameOfReference != null ? dimensionsTool.FrameOfReference.transform.forward : Vector3.forward;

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
        Debug.Assert(points.Length == 2);
    }

    /// <summary>
    /// Returns necessary operations to load this prefab.
    /// </summary>
    /// <returns></returns>
    public List<Operation> GetLoad()
    {
        var operations = new List<Operation>();

        foreach (UMI3DLoadableEntity node in gameObject.GetComponentsInChildren<UMI3DLoadableEntity>())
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

        dimensionsTool.NotifyDelete(this);

        foreach (UMI3DLoadableEntity node in gameObject.GetComponentsInChildren<UMI3DLoadableEntity>())
            operations.Add(node.GetDeleteEntity());

        Destroy(mainNode.gameObject);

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
        dimensionsTool = tool;
        GUID = System.Guid.NewGuid().ToString();

        foreach (DimensionPoint point in points)
        {
            point.interactable.onHoverEnter.AddListener(OnHoverEnter);
            point.interactable.onHoverExit.AddListener(OnHoverExit);
            point.interactable.objectInteractions.Add(tool.editDimensionDisplayer);
            point.interactable.objectInteractions.Add(tool.deleteDimensionDisplayer);

            if (!firstSetUp)
            {
                point.isInitialized = true;
                IsBeingEditedFirstTime = false;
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

        if (!IsBeingEdited)
        {
            if (point == points[1])
                IsBeingEditedFirstTime = false;

            if (onlyDisplayFirstPoint)
            {
                operations.Add(points[1].node.objectActive.SetValue(false));
                operations.Add(diagonal.objectActive.SetValue(false));
                operations.Add(diagonalCanvas.objectActive.SetValue(false));
                operations.Add(volume.objectActive.SetValue(false));
            }
            else
            {
                operations.Add(points[1].node.objectActive.SetValue(true));
                operations.Add(diagonal.objectActive.SetValue(true));
                operations.Add(diagonalCanvas.objectActive.SetValue(true));
                operations.Add(volume.objectActive.SetValue(true));
            }

            operations.Add(dimensionsTool.editDimensionsTool.GetSwitchTool(toolToReplace, false, new HashSet<UMI3DUser> { interaction.user }));

            foreach (DimensionPoint pt in points)
            {
                operations.Add(pt.interactable.objectActive.SetValue(false));
                if (dimensionsTool.FrameOfReference != null)
                {
                    pt.node.transform.rotation = dimensionsTool.FrameOfReference.transform.rotation;
                    operations.Add(pt.node.objectRotation.SetValue(pt.node.transform.localRotation));
                }
                foreach (UMI3DNode model in pt.models)
                {
                    operations.Add(model.objectHasCollider.SetValue(false));
                }
            }

            dimensionsTool.OnUserStartEditing(interaction.user, this);
            previousPosition = point.node.transform.position;
            editionCoroutine = StartCoroutine(EditCoroutine(interaction.user, point, interaction.boneType));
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
        var user = u as UMI3DCollaborationUser;

        if (user == null)
        {
            Debug.LogError("User must be a UMI3DCollaborationUser. Please contact an UMI3D Expert");
        }
        else
        {
            IsBeingEdited = true;
            editedBy = user;
            editionBone = boneType;
            pointEdited = point;

            (Vector3 position, Quaternion rotation) bone;
            bone = TwinPlayer.Instance.GetControllerTransform(user, boneType);

            Transaction transaction;

            Vector3 offset = Vector3.forward;

            if (IsCompletelyInitialized)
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

                yield return new WaitForSeconds(sendDataFramerate);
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

        if (editionCoroutine != null)
        {
            StopCoroutine(editionCoroutine);
            if (useSnap)
                operations.AddRange(SnapPoint(pointEdited));
            else
                operations.AddRange(SetPosition(pointEdited));
        }
        else
        {
            Debug.Log("No edition coroutine found. Should not happen.");
        }

        foreach (DimensionPoint pt in points)
        {
            operations.Add(pt.interactable.objectActive.SetValue(true));
            foreach (UMI3DNode model in pt.models)
            {
                operations.Add(model.objectHasCollider.SetValue(true));
            }
        }

        dimensionsTool.OnUserStopEditing(editedBy, this);

        IsBeingEdited = false;
        editedBy = null;
        editionBone = 0;
        pointEdited = null;

        return operations;
    }

    /// <summary>
    /// Updates all texts and volumes according to <see cref="points"/> positions.
    /// </summary>
    public List<Operation> UpdateDisplay()
    {
        Vector3 up = FrameOfReferenceUp;
        Vector3 forward = FrameOfReferenceForward;
        Vector3 right = FrameOfReferenceRight;

        var operations = new List<Operation>();

        Vector3 start = points[0].node.transform.position;
        Vector3 end = points[1].node.transform.position;

        Vector3 diag = end - start;

        diagonaleDistance = Vector3.Distance(start, end);

        //Set diagonal text
        operations.Add(diagonalText.Text.SetValue(MeasureToString(diagonaleDistance)));
        diagonalCanvas.transform.position = (start + end) / 2 + Vector3.up * 0.1f * diagonaleDistance;
        operations.Add(diagonalCanvas.objectPosition.SetValue(diagonalCanvas.transform.localPosition));
        diagonalCanvas.transform.localScale = Vector3.one * Mathf.Clamp(Mathf.Abs(diagonaleDistance) * maxTextScale, minTextScale, maxTextScale);
        operations.Add(diagonalCanvas.objectScale.SetValue(diagonalCanvas.transform.localScale));

        //Set diagonal position
        diagonal.transform.position = points[0].node.transform.position;
        diagonal.transform.LookAt(points[1].node.transform.position);
        diagonal.transform.localScale = new Vector3(1, 1, diagonaleDistance);
        operations.Add(diagonal.objectPosition.SetValue(diagonal.transform.localPosition));
        operations.Add(diagonal.objectRotation.SetValue(diagonal.transform.localRotation));
        operations.Add(diagonal.objectScale.SetValue(diagonal.transform.localScale));

        //Set bottomCorners.
        width = Vector3.Dot(diag, right);
        depth = Vector3.Dot(diag, forward);
        height = Vector3.Dot(diag, up);

        bottomCorners[0].transform.position = start + right * width;
        bottomCorners[1].transform.position = start + right * width + forward * depth;
        bottomCorners[2].transform.position = start + forward * depth;
        operations.Add(bottomCorners[0].objectPosition.SetValue(bottomCorners[0].transform.localPosition));
        operations.Add(bottomCorners[1].objectPosition.SetValue(bottomCorners[1].transform.localPosition));
        operations.Add(bottomCorners[2].objectPosition.SetValue(bottomCorners[2].transform.localPosition));

        //Set topCorners.
        topCorners[0].transform.position = end - forward * depth;
        topCorners[1].transform.position = end - right * width;
        topCorners[2].transform.position = end - right * width - forward * depth;
        operations.Add(topCorners[0].objectPosition.SetValue(topCorners[0].transform.localPosition));
        operations.Add(topCorners[1].objectPosition.SetValue(topCorners[1].transform.localPosition));
        operations.Add(topCorners[2].objectPosition.SetValue(topCorners[2].transform.localPosition));

        //Set edges      
        //Bottom
        UMI3DNode currentEdge = bottomEdges[0];
        currentEdge.transform.position = start;
        currentEdge.transform.LookAt(bottomCorners[0].transform.position);
        currentEdge.transform.localScale = new Vector3(1, 1, Mathf.Abs(width));
        operations.Add(currentEdge.objectPosition.SetValue(currentEdge.transform.localPosition));
        operations.Add(currentEdge.objectRotation.SetValue(currentEdge.transform.localRotation));
        operations.Add(currentEdge.objectScale.SetValue(currentEdge.transform.localScale));

        currentEdge = bottomEdges[1];
        currentEdge.transform.position = bottomCorners[0].transform.position;
        currentEdge.transform.LookAt(bottomCorners[1].transform.position);
        currentEdge.transform.localScale = new Vector3(1, 1, Mathf.Abs(depth));
        operations.Add(currentEdge.objectPosition.SetValue(currentEdge.transform.localPosition));
        operations.Add(currentEdge.objectRotation.SetValue(currentEdge.transform.localRotation));
        operations.Add(currentEdge.objectScale.SetValue(currentEdge.transform.localScale));

        currentEdge = bottomEdges[2];
        currentEdge.transform.position = bottomCorners[1].transform.position;
        currentEdge.transform.LookAt(bottomCorners[2].transform.position);
        currentEdge.transform.localScale = new Vector3(1, 1, Mathf.Abs(width));
        operations.Add(currentEdge.objectPosition.SetValue(currentEdge.transform.localPosition));
        operations.Add(currentEdge.objectRotation.SetValue(currentEdge.transform.localRotation));
        operations.Add(currentEdge.objectScale.SetValue(currentEdge.transform.localScale));

        currentEdge = bottomEdges[3];
        currentEdge.transform.position = start;
        currentEdge.transform.LookAt(bottomCorners[2].transform.position);
        currentEdge.transform.localScale = new Vector3(1, 1, Mathf.Abs(depth));
        operations.Add(currentEdge.objectPosition.SetValue(currentEdge.transform.localPosition));
        operations.Add(currentEdge.objectRotation.SetValue(currentEdge.transform.localRotation));
        operations.Add(currentEdge.objectScale.SetValue(currentEdge.transform.localScale));

        //Top
        currentEdge = topEdges[0];
        currentEdge.transform.position = end;
        currentEdge.transform.LookAt(topCorners[0].transform.position);
        currentEdge.transform.localScale = new Vector3(1, 1, Mathf.Abs(depth));
        operations.Add(currentEdge.objectPosition.SetValue(currentEdge.transform.localPosition));
        operations.Add(currentEdge.objectRotation.SetValue(currentEdge.transform.localRotation));
        operations.Add(currentEdge.objectScale.SetValue(currentEdge.transform.localScale));

        currentEdge = topEdges[1];
        currentEdge.transform.position = topCorners[0].transform.position;
        currentEdge.transform.LookAt(topCorners[2].transform.position);
        currentEdge.transform.localScale = new Vector3(1, 1, Mathf.Abs(width));
        operations.Add(currentEdge.objectPosition.SetValue(currentEdge.transform.localPosition));
        operations.Add(currentEdge.objectRotation.SetValue(currentEdge.transform.localRotation));
        operations.Add(currentEdge.objectScale.SetValue(currentEdge.transform.localScale));

        currentEdge = topEdges[2];
        currentEdge.transform.position = topCorners[1].transform.position;
        currentEdge.transform.LookAt(topCorners[2].transform.position);
        currentEdge.transform.localScale = new Vector3(1, 1, Mathf.Abs(depth));
        operations.Add(currentEdge.objectPosition.SetValue(currentEdge.transform.localPosition));
        operations.Add(currentEdge.objectRotation.SetValue(currentEdge.transform.localRotation));
        operations.Add(currentEdge.objectScale.SetValue(currentEdge.transform.localScale));

        currentEdge = topEdges[3];
        currentEdge.transform.position = end;
        currentEdge.transform.LookAt(topCorners[1].transform.position);
        currentEdge.transform.localScale = new Vector3(1, 1, Mathf.Abs(width));
        operations.Add(currentEdge.objectPosition.SetValue(currentEdge.transform.localPosition));
        operations.Add(currentEdge.objectRotation.SetValue(currentEdge.transform.localRotation));
        operations.Add(currentEdge.objectScale.SetValue(currentEdge.transform.localScale));

        //Height
        currentEdge = heightEdges[0];
        currentEdge.transform.position = start;
        currentEdge.transform.LookAt(topCorners[2].transform.position);
        currentEdge.transform.localScale = new Vector3(1, 1, Mathf.Abs(height));
        operations.Add(currentEdge.objectPosition.SetValue(currentEdge.transform.localPosition));
        operations.Add(currentEdge.objectRotation.SetValue(currentEdge.transform.localRotation));
        operations.Add(currentEdge.objectScale.SetValue(currentEdge.transform.localScale));

        currentEdge = heightEdges[1];
        currentEdge.transform.position = bottomCorners[0].transform.position;
        currentEdge.transform.LookAt(topCorners[0].transform.position);
        currentEdge.transform.localScale = new Vector3(1, 1, Mathf.Abs(height));
        operations.Add(currentEdge.objectPosition.SetValue(currentEdge.transform.localPosition));
        operations.Add(currentEdge.objectRotation.SetValue(currentEdge.transform.localRotation));
        operations.Add(currentEdge.objectScale.SetValue(currentEdge.transform.localScale));

        currentEdge = heightEdges[2];
        currentEdge.transform.position = bottomCorners[1].transform.position;
        currentEdge.transform.LookAt(end);
        currentEdge.transform.localScale = new Vector3(1, 1, Mathf.Abs(height));
        operations.Add(currentEdge.objectPosition.SetValue(currentEdge.transform.localPosition));
        operations.Add(currentEdge.objectRotation.SetValue(currentEdge.transform.localRotation));
        operations.Add(currentEdge.objectScale.SetValue(currentEdge.transform.localScale));

        currentEdge = heightEdges[3];
        currentEdge.transform.position = bottomCorners[2].transform.position;
        currentEdge.transform.LookAt(topCorners[1].transform.position);
        currentEdge.transform.localScale = new Vector3(1, 1, Mathf.Abs(height));
        operations.Add(currentEdge.objectPosition.SetValue(currentEdge.transform.localPosition));
        operations.Add(currentEdge.objectRotation.SetValue(currentEdge.transform.localRotation));
        operations.Add(currentEdge.objectScale.SetValue(currentEdge.transform.localScale));

        //Set width text
        operations.Add(widthText.Text.SetValue(MeasureToString(width)));
        widthCanvas.transform.position = (start + bottomCorners[0].transform.position) / 2 + up * 0.1f * Mathf.Abs(width);
        operations.Add(widthCanvas.objectPosition.SetValue(widthCanvas.transform.localPosition));
        widthCanvas.transform.localScale = Vector3.one * Mathf.Clamp(Mathf.Abs(width) * maxTextScale, minTextScale, maxTextScale);
        operations.Add(widthCanvas.objectScale.SetValue(widthCanvas.transform.localScale));

        //Set depth text
        operations.Add(depthText.Text.SetValue(MeasureToString(depth)));
        depthCanvas.transform.position = (start + bottomCorners[2].transform.position) / 2 + up * 0.1f * Mathf.Abs(depth);
        operations.Add(depthCanvas.objectPosition.SetValue(depthCanvas.transform.localPosition));
        depthCanvas.transform.localScale = Vector3.one * Mathf.Clamp(Mathf.Abs(depth) * maxTextScale, minTextScale, maxTextScale);
        operations.Add(depthCanvas.objectScale.SetValue(depthCanvas.transform.localScale));

        //Set height text
        operations.Add(heightText.Text.SetValue(MeasureToString(height)));
        heightCanvas.transform.position = (topCorners[0].transform.position + bottomCorners[0].transform.position) / 2 + right * 0.1f * Mathf.Abs(height);
        operations.Add(heightCanvas.objectPosition.SetValue(heightCanvas.transform.localPosition));
        heightCanvas.transform.localScale = Vector3.one * Mathf.Clamp(Mathf.Abs(height) * maxTextScale, minTextScale, maxTextScale);
        operations.Add(heightCanvas.objectScale.SetValue(heightCanvas.transform.localScale));

        return operations;
    }

    public List<Operation> UpdateMeasureLabels()
    {
        var operations = new List<Operation>
        {
            diagonalText.Text.SetValue(MeasureToString(diagonaleDistance)),
            widthText.Text.SetValue(MeasureToString(width)),
            depthText.Text.SetValue(MeasureToString(depth)),
            heightText.Text.SetValue(MeasureToString(height))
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

        (Vector3 position, Quaternion rotation) bone = TwinPlayer.Instance.GetControllerTransform(editedBy, editionBone);

        RaycastHit[] hits = UnityEngine.Physics.RaycastAll(bone.position, bone.rotation * Vector3.forward, snapDistance);

        hits.Where(h => h.transform.GetComponent<UMI3DModel>() != null).OrderBy(h => Vector3.Distance(h.point, bone.position));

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

        dimensionsTool.OnUserStopEditing(editedBy, this);

        if (!IsCompletelyInitialized)
        {
            operations.AddRange(Delete());
        }
        else
        {
            pointEdited.node.transform.position = previousPosition;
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

        if (!dimensionsTool.IsUserEditing(user))
        {
            bool ok = false;

            UMI3DInteractable editInteractable = null;

            foreach (DimensionPoint point in points)
            {
                if (point.models.Find(m => m.Id() == content.hoveredId) != null)
                {
                    dimensionsTool.OnUserStartHovering(content.user, this, point);
                    editInteractable = point.interactable;
                    ok = true;
                }
            }

            if (ok)
            {
                if (dimensionsTool.IsToolDeployedFor(user))
                {
                    Transaction transaction = TransactionHelper.Create(true);
                    transaction.AddIfNotNull(editInteractable.GetSwitchTool(dimensionsTool.createDimensionTool, false, new HashSet<UMI3DUser> { user }));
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

        if (!dimensionsTool.IsUserEditing(user) && dimensionsTool.IsToolDeployedFor(user))
        {
            Transaction transaction = TransactionHelper.Create(true);

            transaction.AddIfNotNull(dimensionsTool.createDimensionTool.GetSwitchTool(dimensionsTool.usersHovering[user].Item2.interactable, false, new HashSet<UMI3DUser> { user }));

            TransactionHelper.Dispatch(transaction);

            dimensionsTool.OnUserStopsHovering(content.user);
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
            guid = GUID,
            startPosition = points[0].node.transform.position,
            endPosition = points[1].node.transform.position,
        };
    }

    public List<Operation> SetInformation(DimensionsDisplayersInformation information)
    {
        var operations = new List<Operation>();

        GUID = information.guid;

        points[0].node.transform.position = information.startPosition;
        points[1].node.transform.position = information.endPosition;

        operations.AddRange(SetPosition(points[0]));
        operations.AddRange(SetPosition(points[1]));

        return operations;
    }

    #endregion

    #region Utility 

    public string MeasureToString(float distance)
    {
        distance = Mathf.Abs(distance);
        string res = string.Empty;

        switch (dimensionsTool.Unit)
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