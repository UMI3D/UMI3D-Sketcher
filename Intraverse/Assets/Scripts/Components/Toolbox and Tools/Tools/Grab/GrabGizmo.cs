using System.Collections;
using System.Collections.Generic;
using umi3d.edk;
using umi3d.edk.collaboration;
using umi3d.edk.interaction;
using UnityEngine;
using UnityEngine.Events;

public class GrabGizmo : MonoBehaviour
{
    #region Fields

    public UMI3DAbstractNode umi3dNode;

    public UMI3DModel[] modelsWithSubtrack;

    [Header("Gizmo Translation Axis")]
    public UMI3DAbstractNode axisX;
    public UMI3DAbstractNode axisY;
    public UMI3DAbstractNode axisZ;

    [Header("Gizmo Translation Plan")]
    public UMI3DAbstractNode planXY;
    public UMI3DAbstractNode planXZ;
    public UMI3DAbstractNode planYZ;

    [Header("Gizmo Scale Axis")]
    public UMI3DAbstractNode scaleX;
    public UMI3DAbstractNode scaleY;
    public UMI3DAbstractNode scaleZ;

    [Header("Gizmo Rotation Axis")]
    public UMI3DAbstractNode rotationX;
    public UMI3DAbstractNode rotationY;
    public UMI3DAbstractNode rotationZ;

    [Header("Buttons Features")]
    public UMI3DAbstractNode featureToggle;

    private bool isFeatureToggle = false;
    // public bool IsWorldSpace => isFeatureToggle;

    public MaterialSO FeatureHoverMat;
    public MaterialSO FeatureEnabledMat;

    private MaterialOverrider featureHoverMaterialOverrider, featureEnabledMaterialOverrider;

    private List<UMI3DAbstractNode> featureOptions;

    [Header("Local/World space Features")]
    [Tooltip("Button to change gizmo space referential (Local / world)")]
    public UMI3DAbstractNode spaceGizmo;
    public MaterialSO hoverSpaceLocalMaterial;
    public MaterialSO hoverSpaceWorldMaterial;
    public MaterialSO spaceLocalMaterial;
    private bool isWorldSpace = true;
    public bool IsWorldSpace => this.isWorldSpace;

    private MaterialOverrider hoverSpaceLocalMaterialOverrider, hoverSpaceWorldMaterialOverrider, spaceLocalMaterialOverrider;
    private UMI3DEvent spaceEvent = null;

    [Header("Pivot Features")]
    [Tooltip("Button to change gizmo Positionning (OnPivot / On Center)")]
    public UMI3DAbstractNode pivotGizmo;
    private bool isPivot = true;
    public bool IsPivot => this.isPivot;

    public MaterialSO hoverPivotMaterial;
    public MaterialSO hoverPivotCenteredMaterial;
    public MaterialSO pivotcenteredMaterial;
    private MaterialOverrider hoverPivotMaterialOverrider, hoverCenterMaterialOverrider, pivotCenterMaterialOverrider;
    private UMI3DEvent pivotEvent = null;

    [Header("Snap Features")]
    [Tooltip("Button to enable/disable Snapping Function")]
    public UMI3DAbstractNode snapGizmo;
    [Range(0.01f, 5f)]
    [SerializeField] private float snapMovement = 1f; //.25f;

    [Range(5, 90)]
    [SerializeField] private int snapRotation = 15; // 15°

    public MaterialSO hoverSnapMaterial;
    public MaterialSO EnabledSnapMaterial;
    private MaterialOverrider hoverSnapMaterialOverrider, enabledSnapMaterialOverrider;

    private UMI3DEvent snapEvent = null;
    private bool snapping = false;

    [Header("Gizmo display Features")]
    public UMI3DAbstractNode featurePosition;
    public UMI3DAbstractNode featureRotation;
    public UMI3DAbstractNode featureScale;
    private UMI3DEvent positionEvent = null;
    private UMI3DEvent rotationEvent = null;
    private UMI3DEvent scaleEvent = null;

    public MaterialSO positionFeatureDisabledMat;
    public MaterialSO rotationFeatureDisabledMat;
    public MaterialSO scaleFeatureDisabledMat;

    private MaterialOverrider positionMaterialOverrider, rotationMaterialOverrider, scaleMaterialOverrider;

    private bool showPosition = true, showRotation = true, showScale = true;

    [Header("Gizmo Features")]

    public bool autoUpdateSize = false;

    [Tooltip("If true, it can be used in environments by users to move objects")]
    [SerializeField] private bool isInteractable = false;

    [Header("Manipulation")]
    [Header("Translation")]
    [Tooltip("Order : x, y,z")]
    public UMI3DManipulation[] translationManipulations;

    [Header("Plane")]
    [Tooltip("Order : xz, yx, yz")]
    public UMI3DManipulation[] planeManipulations;

    [Header("Rotation")]
    [Tooltip("Order : x, y, z")]
    public UMI3DManipulation[] rotationManipulations;

    [Header("Scale")]
    [Tooltip("Order : x, y, z")]
    public UMI3DManipulation[] scaleManipulations;

    [Header("Interactable")]
    public UMI3DInteractable[] interactables;

    public MaterialSO hoverMaterial;
    private MaterialOverrider hoverMaterialOverrider;

    public MaterialSO selectMaterial;
    private MaterialOverrider selectMaterialOverrider;
    private UMI3DSubModel currentSelectedObject;

    public UMI3DCollaborationUser currentUser;

    public float defaultSize = .6f;

    #endregion

    #region Events

    [Header("Events")]
    /// <summary>
    /// Return the new position from the referentialFrame.
    /// </summary>
    [HideInInspector] public OnVector3Changed OnMoved = new();
    /// <summary>
    /// Return the new scale.
    /// </summary>
    [HideInInspector] public OnVector3Changed OnScaled = new();

    /// <summary>
    /// Return the new rotation from the referentialFrame.
    /// </summary>
    [HideInInspector] public OnQuaternionChanged OnRotated = new();

    [HideInInspector] public OnStopUsingEvent OnStopUsing = new();

    [HideInInspector] public UnityEvent OnSpaceModeChanged = new();
    [HideInInspector] public UnityEvent OnPivotModeChanged = new();

    #endregion

    private void Awake()
    {
        foreach (UMI3DModel umi3dModel in this.modelsWithSubtrack)
            umi3dModel.SetSubHierarchy();

        if (this.isInteractable)
        {
            Debug.Assert(this.translationManipulations.Length == 3);
            Debug.Assert(this.planeManipulations.Length == 3);
            Debug.Assert(this.rotationManipulations.Length == 3);
            Debug.Assert(this.scaleManipulations.Length == 3);

            SetUpManipulation();
            SetUpFeature();
        }

        StartCoroutine(AutoUpdateSize());
    }

    #region Loading

    public List<Operation> Load(UMI3DUser user)
    {
        // Debug.Log("Load User");
        var lst = new List<Operation>();

        foreach (UMI3DLoadableEntity node in this.umi3dNode.GetComponentsInChildren<UMI3DLoadableEntity>(true))
            lst.Add(node.GetLoadEntity(new HashSet<UMI3DUser> { user }));

        if (this.hoverMaterial != null && this.selectMaterial != null)
        {
            this.hoverMaterialOverrider = new MaterialOverrider()
            {
                newMaterial = this.hoverMaterial,
                addMaterialIfNotExists = true,
                overrideAllMaterial = true
            };

            lst.Add(this.hoverMaterialOverrider.newMaterial.GetLoadEntity(new HashSet<UMI3DUser> { user }));

            UMI3DScene scene = UMI3DEnvironment.Instance.GetComponentInChildren<UMI3DScene>();
            if (!scene.PreloadedMaterials.Contains(this.hoverMaterial))
            {
                scene.PreloadedMaterials.Add(this.hoverMaterial);
            }

            this.selectMaterialOverrider = new MaterialOverrider()
            {
                newMaterial = this.selectMaterial,
                addMaterialIfNotExists = true,
                overrideAllMaterial = true
            };

            lst.Add(this.selectMaterialOverrider.newMaterial.GetLoadEntity(new HashSet<UMI3DUser> { user }));

            if (!scene.PreloadedMaterials.Contains(this.selectMaterial))
                scene.PreloadedMaterials.Add(this.selectMaterial);
        }

        // Debug.Log("Load User - initMaterialOverrider");

        //Material Overrider for Snap button
        lst.Add(InitMaterialOverrider(out this.hoverSnapMaterialOverrider, this.hoverSnapMaterial, user));
        lst.Add(InitMaterialOverrider(out this.enabledSnapMaterialOverrider, this.EnabledSnapMaterial, user));
        lst.Add(InitMaterialOverrider(out this.hoverPivotMaterialOverrider, this.hoverPivotMaterial, user));
        lst.Add(InitMaterialOverrider(out this.hoverCenterMaterialOverrider, this.hoverPivotCenteredMaterial, user));
        lst.Add(InitMaterialOverrider(out this.pivotCenterMaterialOverrider, this.pivotcenteredMaterial, user));
        lst.Add(InitMaterialOverrider(out this.hoverSpaceLocalMaterialOverrider, this.hoverSpaceLocalMaterial, user));
        lst.Add(InitMaterialOverrider(out this.hoverSpaceWorldMaterialOverrider, this.hoverSpaceWorldMaterial, user));
        lst.Add(InitMaterialOverrider(out this.spaceLocalMaterialOverrider, this.spaceLocalMaterial, user));

        lst.Add(InitMaterialOverrider(out this.positionMaterialOverrider, this.positionFeatureDisabledMat, user));
        lst.Add(InitMaterialOverrider(out this.rotationMaterialOverrider, this.rotationFeatureDisabledMat, user));
        lst.Add(InitMaterialOverrider(out this.scaleMaterialOverrider, this.scaleFeatureDisabledMat, user));

        lst.Add(InitMaterialOverrider(out this.featureHoverMaterialOverrider, this.FeatureHoverMat, user));
        lst.Add(InitMaterialOverrider(out this.featureEnabledMaterialOverrider, this.FeatureEnabledMat, user));

        return lst;
    }

    private Operation InitMaterialOverrider(out MaterialOverrider matOverrider, MaterialSO material, UMI3DUser user)
    {

        matOverrider = new MaterialOverrider();

        if (material == null)
        {
            Debug.LogError("Material SO is not defined ");
            return null;
        }

        matOverrider.newMaterial = material;
        matOverrider.addMaterialIfNotExists = true;
        matOverrider.overrideAllMaterial = true;

        // Debug.Log($"initMaterialOverrider  is NewMaterial Null {matOverrider.newMaterial == null}   SO is null = {material == null}") ;

        Operation op = (matOverrider.newMaterial.GetLoadEntity(new HashSet<UMI3DUser> { user }));

        UMI3DScene scene = UMI3DEnvironment.Instance.GetComponentInChildren<UMI3DScene>();
        if (!scene.PreloadedMaterials.Contains(material))
        {
            scene.PreloadedMaterials.Add(material);
        }

        return op;
    }

    public List<Operation> Load()
    {
        var lst = new List<Operation>();

        foreach (UMI3DLoadableEntity node in this.umi3dNode.GetComponentsInChildren<UMI3DLoadableEntity>(true))
            lst.Add(node.GetLoadEntity());

        return lst;
    }

    #endregion

    #region Getters & Setters

    public Operation SetPosition(Vector3 position)
    {
        this.umi3dNode.transform.position = position;

        return this.umi3dNode.objectPosition.SetValue(this.umi3dNode.transform.localPosition);
    }

    public Vector3 GetPosition()
    {
        return this.umi3dNode.transform.position;
    }

    public Operation SetRotation(Quaternion rotation)
    {
        this.umi3dNode.transform.rotation = rotation;

        return this.umi3dNode.objectRotation.SetValue(this.umi3dNode.transform.localRotation);
    }

    public Quaternion GetRotation()
    {
        return this.umi3dNode.transform.rotation;
    }

    private List<Operation> Set(UMI3DUser user, bool aX, bool aY, bool aZ, bool pXY, bool pXZ, bool pYZ, bool rX, bool rY, bool rZ, bool sX, bool sY, bool sZ)
    {
        var lst = new List<Operation>();
        // Debug.Log($"Set bool aX {aX}, bool aY {aY}, bool aZ {aZ}, bool pXY {pXY}, bool pXZ {pXZ}, bool pYZ {pYZ}, bool rX {rX}, bool rY {rY}, bool rZ{rZ}, bool sX{sX}, bool sY {sY}, bool sZ {sZ}");
        if (!this.umi3dNode.gameObject.activeInHierarchy)
        {
            lst.Add(this.umi3dNode.objectActive.SetValue(user, true));
            this.umi3dNode.gameObject.SetActive(true);
        }

        lst.Add(UpdateStateNode(this.axisX, aX, user));
        lst.Add(UpdateStateNode(this.axisY, aY, user));
        lst.Add(UpdateStateNode(this.axisZ, aZ, user));

        lst.Add(UpdateStateNode(this.planXY, pXY, user));
        lst.Add(UpdateStateNode(this.planXZ, pXZ, user));
        lst.Add(UpdateStateNode(this.planYZ, pYZ, user));

        lst.Add(UpdateStateNode(this.rotationX, rX, user));
        lst.Add(UpdateStateNode(this.rotationY, rY, user));
        lst.Add(UpdateStateNode(this.rotationZ, rZ, user));

        lst.Add(UpdateStateNode(this.scaleX, sX, user));
        lst.Add(UpdateStateNode(this.scaleY, sY, user));
        lst.Add(UpdateStateNode(this.scaleZ, sZ, user));

        // if (axisX.gameObject.activeInHierarchy != aX)
        // {
        //     lst.Add(axisX.objectActive.SetValue(user, aX));
        //     axisX.gameObject.SetActive(aX);
        // }

        // if (axisY.gameObject.activeInHierarchy != aY)
        // {
        //     lst.Add(axisY.objectActive.SetValue(user, aY));
        //     axisY.gameObject.SetActive(aY);
        // }

        // if (axisZ.gameObject.activeInHierarchy != aZ)
        // {
        //     lst.Add(axisZ.objectActive.SetValue(user, aZ));
        //     axisZ.gameObject.SetActive(aZ);
        // }

        // if (planXY.gameObject.activeInHierarchy != pXY)
        // {
        //     lst.Add(planXY.objectActive.SetValue(user, pXY));
        //     planXY.gameObject.SetActive(pXY);
        // }

        // if (planXZ.gameObject.activeInHierarchy != pXZ)
        // {
        //     lst.Add(planXZ.objectActive.SetValue(user, pXZ));
        //     planXZ.gameObject.SetActive(pXZ);
        // }

        // if (planYZ.gameObject.activeInHierarchy != pYZ)
        // {
        //     lst.Add(planYZ.objectActive.SetValue(user, pYZ));
        //     planYZ.gameObject.SetActive(pYZ);
        // }

        // if (rotationX.gameObject.activeInHierarchy != rX)
        // {
        //     lst.Add(rotationX.objectActive.SetValue(user, rX));
        //     rotationX.gameObject.SetActive(rX);
        // }

        // if (rotationY.gameObject.activeInHierarchy != rY)
        // {
        //     lst.Add(rotationY.objectActive.SetValue(user, rY));
        //     rotationY.gameObject.SetActive(rY);
        // }

        // if (rotationZ.gameObject.activeInHierarchy != rZ)
        // {
        //     lst.Add(rotationZ.objectActive.SetValue(user, rZ));
        //     rotationZ.gameObject.SetActive(rZ);
        // }

        // if(scaleX.gameObject.activeInHierarchy != sX)
        // {
        //     lst.Add(scaleX.objectActive.SetValue(user, sX));
        //     scaleX.gameObject.SetActive(sX);
        // }

        // if(scaleY.gameObject.activeInHierarchy != sY)
        // {
        //     lst.Add(scaleY.objectActive.SetValue(user, sY));
        //     scaleY.gameObject.SetActive(sY);
        // }

        // if(scaleZ.gameObject.activeInHierarchy != sZ)
        // {
        //     lst.Add(scaleZ.objectActive.SetValue(user, sZ));
        //     scaleZ.gameObject.SetActive(sZ);
        // }

        return lst;
    }

    private Operation UpdateStateNode(UMI3DAbstractNode node, bool nextState, UMI3DUser user)
    {
        // Debug.Log($"Before UpdateStateNode Name = {node.gameObject.name} => activeInHierarchy = {node.gameObject.activeInHierarchy} ===> NextState = {nextState} ");

        if (node.gameObject.activeInHierarchy != nextState)
        {
            node.gameObject.SetActive(nextState);

            // Debug.Log($"After UpdateStateNode Name = {node.gameObject.name} => activeInHierarchy = {node.gameObject.activeInHierarchy} ===> NextState = {nextState} ");

            return node.objectActive.SetValue(user, nextState);
        }

        return null;
    }

    public void SetFrameOfReference(UMI3DNode node)
    {
        if (node == null)
        {
            Debug.LogError("Frame of reference null");
            return;
        }

        foreach (UMI3DManipulation manip in this.translationManipulations)
            manip.frameOfReference = node;
        foreach (UMI3DManipulation manip in this.planeManipulations)
            manip.frameOfReference = node;
        foreach (UMI3DManipulation manip in this.rotationManipulations)
            manip.frameOfReference = node;
        foreach (UMI3DManipulation manip in this.scaleManipulations)
            manip.frameOfReference = node;

    }

    #endregion

    #region Show / Hide

    public List<Operation> SetInactive()
    {
        var lst = new List<Operation>
        {
            this.umi3dNode.objectActive.SetValue(false),
            this.umi3dNode.objectActive.Sync()
        };
        this.umi3dNode.gameObject.SetActive(false);

        lst.Add(this.axisX.objectActive.SetValue(false));
        lst.Add(this.axisX.objectActive.Sync());
        this.axisX.gameObject.SetActive(false);
        lst.Add(this.axisY.objectActive.SetValue(false));
        lst.Add(this.axisY.objectActive.Sync());
        this.axisY.gameObject.SetActive(false);
        lst.Add(this.axisZ.objectActive.SetValue(false));
        lst.Add(this.axisZ.objectActive.Sync());
        this.axisZ.gameObject.SetActive(false);

        lst.Add(this.planXY.objectActive.SetValue(false));
        lst.Add(this.planXY.objectActive.Sync());
        this.planXY.gameObject.SetActive(false);
        lst.Add(this.planXZ.objectActive.SetValue(false));
        lst.Add(this.planXZ.objectActive.Sync());
        this.planXZ.gameObject.SetActive(false);
        lst.Add(this.planYZ.objectActive.SetValue(false));
        lst.Add(this.planYZ.objectActive.Sync());
        this.planYZ.gameObject.SetActive(false);

        lst.Add(this.rotationX.objectActive.SetValue(false));
        lst.Add(this.rotationX.objectActive.Sync());
        this.rotationX.gameObject.SetActive(false);
        lst.Add(this.rotationY.objectActive.SetValue(false));
        lst.Add(this.rotationY.objectActive.Sync());
        this.rotationY.gameObject.SetActive(false);
        lst.Add(this.rotationZ.objectActive.SetValue(false));
        lst.Add(this.rotationZ.objectActive.Sync());
        this.rotationZ.gameObject.SetActive(false);

        lst.Add(this.scaleX.objectActive.SetValue(false));
        lst.Add(this.scaleX.objectActive.Sync());
        this.scaleX.gameObject.SetActive(false);
        lst.Add(this.scaleY.objectActive.SetValue(false));
        lst.Add(this.scaleY.objectActive.Sync());
        this.scaleY.gameObject.SetActive(false);
        lst.Add(this.scaleZ.objectActive.SetValue(false));
        lst.Add(this.scaleZ.objectActive.Sync());
        this.scaleZ.gameObject.SetActive(false);

        return lst;
    }

    public List<Operation> ShowAllPlanAndAxis(UMI3DUser user)
    {
        return Set(user, true, true, true, true, true, true, false, false, false, false, false, false);
    }

    public List<Operation> ShowAllAxis(UMI3DUser user)
    {
        return Set(user, true, true, true, false, false, false, false, false, false, false, false, false);
    }

    public List<Operation> ShowAllPlan(UMI3DUser user)
    {
        return Set(user, false, false, false, true, true, true, false, false, false, false, false, false);
    }

    public List<Operation> ShowAllRotation(UMI3DUser user)
    {
        return Set(user, false, false, false, false, false, false, true, true, true, false, false, false);
    }

    public List<Operation> ShowAxisX(UMI3DUser user)
    {
        return Set(user, true, false, false, false, false, false, false, false, false, false, false, false);
    }

    public List<Operation> ShowAxisY(UMI3DUser user)
    {
        return Set(user, false, true, false, false, false, false, false, false, false, false, false, false);
    }

    public List<Operation> ShowAxisZ(UMI3DUser user)
    {
        return Set(user, false, false, true, false, false, false, false, false, false, false, false, false);
    }

    public List<Operation> ShowPlanXY(UMI3DUser user)
    {
        return Set(user, false, false, false, true, false, false, false, false, false, false, false, false);
    }

    public List<Operation> ShowPlanXZ(UMI3DUser user)
    {
        return Set(user, false, false, false, false, true, false, false, false, false, false, false, false);
    }

    public List<Operation> ShowPlanYZ(UMI3DUser user)
    {
        return Set(user, false, false, false, false, false, true, false, false, false, false, false, false);
    }

    public List<Operation> ShowRotationY(UMI3DUser user)
    {
        return Set(user, false, false, false, false, false, false, false, true, false, false, false, false);
    }

    public List<Operation> ShowScaleX(UMI3DUser user)
    {
        return Set(user, false, false, false, false, false, false, false, false, false, true, false, false);
    }

    public List<Operation> ShowScaleY(UMI3DUser user)
    {
        return Set(user, false, false, false, false, false, false, false, false, false, false, true, false);
    }

    public List<Operation> ShowScaleZ(UMI3DUser user)
    {
        return Set(user, false, false, false, false, false, false, false, false, false, false, false, true);
    }

    public List<Operation> ShowAllScale(UMI3DUser user)
    {
        return Set(user, false, false, false, false, false, false, false, false, false, true, true, true);
    }

    public List<Operation> ShowSelectedGizmo(UMI3DUser user)
    {
        // Debug.Log($"ShowSelectedGizmo showPosition {showPosition}, showRotation {showRotation}, showScale {showScale} ");
        return Set(user, this.showPosition, this.showPosition, this.showPosition, this.showPosition, this.showPosition, this.showPosition, this.showRotation, this.showRotation, this.showRotation, this.showScale, this.showScale, this.showScale);
    }

    private IEnumerator AutoUpdateSize()
    {
        Transaction transaction;

        while (true)
        {
            if (this.autoUpdateSize && !this.isManipulationUsed && this.currentUser != null)
            {
                Vector3? position = AvatarTrackingManager.Instance.GetPositionFor(this.currentUser);
                if (position.HasValue)
                {
                    transaction = TransactionHelper.Create(false);

                    float distance = Vector3.Distance(position.Value, this.transform.position);
                    transaction.AddIfNotNull(this.umi3dNode.objectScale.SetValue(this.currentUser, this.defaultSize * distance * Vector3.one));

                    TransactionHelper.Dispatch(transaction);
                }
            }

            yield return new WaitForSeconds(.1f);
        }
    }

    #endregion

    #region Delete

    public List<Operation> GetDelete()
    {
        var lst = new List<Operation>();

        foreach (UMI3DInteractable interactable in this.umi3dNode.GetComponentsInChildren<UMI3DInteractable>(true))
            lst.Add(interactable.GetDeleteEntity());

        foreach (UMI3DLoadableEntity node in this.umi3dNode.GetComponentsInChildren<UMI3DLoadableEntity>(true))
            lst.Add(node.GetDeleteEntity());
        lst.Reverse();
        return lst;
    }

    public List<Operation> GetDelete(UMI3DCollaborationUser user)
    {
        var lst = new List<Operation>();

        foreach (UMI3DInteractable interactable in this.umi3dNode.GetComponentsInChildren<UMI3DInteractable>(true))
            lst.Add(interactable.GetDeleteEntity(new HashSet<UMI3DUser> { user }));

        foreach (UMI3DLoadableEntity node in this.umi3dNode.GetComponentsInChildren<UMI3DLoadableEntity>(true))
            lst.Add(node.GetDeleteEntity(new HashSet<UMI3DUser> { user }));

        lst.Reverse();

        return lst;
    }

    #endregion

    #region Manipulation

    private float lastTimeManipulationWasUsed;
    private bool isManipulationUsed = false;

    private void SetUpManipulation()
    {
        foreach (UMI3DManipulation manip in this.translationManipulations)
        {
            manip.onManipulated.AddListener(e => OnManipulated(e, manip.gameObject));
        }

        foreach (UMI3DManipulation manip in this.planeManipulations)
        {
            manip.onManipulated.AddListener(e => OnManipulated(e, manip.gameObject));
        }

        foreach (UMI3DManipulation manip in this.rotationManipulations)
        {
            manip.onManipulated.AddListener((e) => OnRotationManipulated(e, manip.gameObject));
        }

        foreach (UMI3DManipulation manip in this.scaleManipulations)
        {
            manip.onManipulated.AddListener(e => OnScaleManipulated(e, manip.gameObject));
        }

        foreach (UMI3DInteractable interactable in this.interactables)
        {
            interactable.onHoverEnter.AddListener(e => OnHoverEnter(interactable));
            interactable.onHoverExit.AddListener(e => OnHoverExit(interactable));
        }
    }

    private void SetUpFeature()
    {

        this.featureOptions = new List<UMI3DAbstractNode>();

        this.featureOptions.Add(this.snapGizmo);
        this.featureOptions.Add(this.spaceGizmo);
        this.featureOptions.Add(this.pivotGizmo);
        this.featureOptions.Add(this.featurePosition);
        this.featureOptions.Add(this.featureRotation);
        this.featureOptions.Add(this.featureScale);

        UMI3DEvent featureToggleEvent = this.featureToggle.gameObject.GetComponent<UMI3DEvent>();
        featureToggleEvent.Display.name = "Hide/Show Gizmo feature";
        featureToggleEvent.Hold = false;
        featureToggleEvent.onTrigger.AddListener(e => OnFeatureToggle(e.user));

        UMI3DInteractable featureInteractable = this.featureToggle.gameObject.GetComponent<UMI3DInteractable>();

        featureInteractable.onHoverEnter.AddListener(e => OnUIHoverEnter(featureInteractable, this.featureHoverMaterialOverrider));
        featureInteractable.onHoverExit.AddListener(e =>
        {
            if (this.isFeatureToggle) OnUIHoverExit(featureInteractable, this.featureEnabledMaterialOverrider); //if snap Enabled return to EnabledTexture
            else OnUIHoverExit(featureInteractable);   // else return to Disable Texture (the default one)
        }
        );

        //Snapping
        this.snapEvent = this.snapGizmo.gameObject.GetComponent<UMI3DEvent>();
        UMI3DInteractable snapInteractable = this.snapGizmo.gameObject.GetComponent<UMI3DInteractable>();

        this.snapEvent.Display.name = "Enable/Disable Snap";
        this.snapEvent.Hold = false;
        this.snapEvent.onTrigger.AddListener(e => OnSnapFeatureClicked(e.user));

        snapInteractable.onHoverEnter.AddListener(e => OnUIHoverEnter(snapInteractable, this.hoverSnapMaterialOverrider));
        snapInteractable.onHoverExit.AddListener(e =>
        {
            if (this.snapping) OnUIHoverExit(snapInteractable, this.enabledSnapMaterialOverrider); //if snap Enabled return to EnabledTexture
            else OnUIHoverExit(snapInteractable);   // else return to Disable Texture (the default one)
        }
        );

        //Spacing
        this.spaceEvent = this.spaceGizmo.gameObject.GetComponent<UMI3DEvent>();
        UMI3DInteractable spaceInteractable = this.spaceGizmo.gameObject.GetComponent<UMI3DInteractable>();

        this.spaceEvent.Display.name = "switch Local / World Space";
        this.spaceEvent.Hold = false;
        this.spaceEvent.onTrigger.AddListener(e => OnSpaceFeatureClicked(e.user));
        spaceInteractable.onHoverEnter.AddListener(e =>
        {
            // Debug.Log("OnSpaceUIHovered Enter isWorldSpace " +isWorldSpace );
            if (this.isWorldSpace) OnUIHoverEnter(spaceInteractable, this.hoverSpaceWorldMaterialOverrider);
            else OnUIHoverEnter(spaceInteractable, this.hoverSpaceLocalMaterialOverrider);
        });
        spaceInteractable.onHoverExit.AddListener(e =>
        {
            // Debug.Log("OnSpaceUIHovered Exit isWorldSpace " +isWorldSpace );
            if (this.isWorldSpace) OnUIHoverExit(spaceInteractable); //if world Sapce return to the default Texture
            else OnUIHoverExit(spaceInteractable, this.spaceLocalMaterialOverrider);
        });

        //Pivot
        this.pivotEvent = this.pivotGizmo.gameObject.GetComponent<UMI3DEvent>();
        UMI3DInteractable pivotInteractable = this.pivotGizmo.gameObject.GetComponent<UMI3DInteractable>();

        this.pivotEvent.Display.name = "switch On Pivot / On Center";
        this.pivotEvent.Hold = false;
        this.pivotEvent.onTrigger.AddListener(e => OnPivotFeatureClicked(e.user));
        pivotInteractable.onHoverEnter.AddListener(e =>
        {
            //  Debug.Log("OnPivotUIHovered Enter isPivot " +isPivot );
            if (this.isPivot) OnUIHoverEnter(pivotInteractable, this.hoverPivotMaterialOverrider);
            else OnUIHoverEnter(pivotInteractable, this.hoverCenterMaterialOverrider);
        });
        pivotInteractable.onHoverExit.AddListener(e =>
        {
            // Debug.Log("OnPivotUIHovered Exit isPivot " +isPivot );
            if (this.isPivot) OnUIHoverExit(pivotInteractable); //if isPivot position return to the default Texture
            else OnUIHoverExit(pivotInteractable, this.pivotCenterMaterialOverrider);
        });

        this.positionEvent = this.featurePosition.gameObject.GetComponent<UMI3DEvent>();
        UMI3DInteractable positionInteractable = this.positionEvent.gameObject.GetComponent<UMI3DInteractable>();

        this.positionEvent.Display.name = "Enable / Disable Moving Gizmo";
        this.positionEvent.Hold = false;
        this.positionEvent.onTrigger.AddListener(e =>
        {
            Transaction transaction = TransactionHelper.Create(true);
            this.showPosition = !this.showPosition;
            transaction.AddIfNotNull(ShowSelectedGizmo(e.user));
            TransactionHelper.Dispatch(transaction);

            UMI3DSubModel subModel = this.featurePosition.gameObject.GetComponent<UMI3DSubModel>();
            if (this.showPosition)
            {
                transaction.AddIfNotNull(subModel.objectMaterialsOverrided.SetValue(false));
            }
            else
            {
                transaction.AddIfNotNull(subModel.objectMaterialsOverrided.SetValue(true));
                transaction.AddIfNotNull(subModel.objectMaterialOverriders.SetValue(new List<MaterialOverrider> { this.positionMaterialOverrider }));
            }

            TransactionHelper.Dispatch(transaction);

        });

        this.rotationEvent = this.featureRotation.gameObject.GetComponent<UMI3DEvent>();

        this.rotationEvent.Display.name = "Enable / Disable Rotation Gizmo";
        this.rotationEvent.Hold = false;
        this.rotationEvent.onTrigger.AddListener(e =>
        {
            Transaction transaction = TransactionHelper.Create(true);
            this.showRotation = !this.showRotation;
            transaction.AddIfNotNull(ShowSelectedGizmo(e.user));
            TransactionHelper.Dispatch(transaction);

            UMI3DSubModel subModel = this.featureRotation.gameObject.GetComponent<UMI3DSubModel>();
            if (this.showRotation)
            {
                transaction.AddIfNotNull(subModel.objectMaterialsOverrided.SetValue(false));
            }
            else
            {
                transaction.AddIfNotNull(subModel.objectMaterialsOverrided.SetValue(true));
                transaction.AddIfNotNull(subModel.objectMaterialOverriders.SetValue(new List<MaterialOverrider> { this.rotationMaterialOverrider }));
            }

            TransactionHelper.Dispatch(transaction);

        });

        this.scaleEvent = this.featureScale.gameObject.GetComponent<UMI3DEvent>();

        this.scaleEvent.Display.name = "Enable / Disable Scale Gizmo";
        this.scaleEvent.Hold = false;
        this.scaleEvent.onTrigger.AddListener(e =>
        {
            Transaction transaction = TransactionHelper.Create(true);
            this.showScale = !this.showScale;
            transaction.AddIfNotNull(ShowSelectedGizmo(e.user));
            TransactionHelper.Dispatch(transaction);

            UMI3DSubModel subModel = this.featureScale.gameObject.GetComponent<UMI3DSubModel>();

            if (this.showScale)
            {
                transaction.AddIfNotNull(subModel.objectMaterialsOverrided.SetValue(false));
            }
            else
            {
                transaction.AddIfNotNull(subModel.objectMaterialsOverrided.SetValue(true));
                transaction.AddIfNotNull(subModel.objectMaterialOverriders.SetValue(new List<MaterialOverrider> { this.scaleMaterialOverrider }));
            }

            TransactionHelper.Dispatch(transaction);

        });

        //Hide all Feature Buttons
        Transaction transaction = TransactionHelper.Create(true);
        foreach (UMI3DAbstractNode absNode in this.featureOptions)
        {
            transaction.Add(absNode.objectActive.SetValue(false));
            absNode.gameObject.SetActive(false);
        }

        TransactionHelper.Dispatch(transaction);

    }

    private void OnFeatureToggle(UMI3DUser user)
    {
        Transaction transaction = TransactionHelper.Create(true);

        this.isFeatureToggle = !this.isFeatureToggle; //featureOptions.First.gameObject.activeSelf;

        foreach (UMI3DAbstractNode absNode in this.featureOptions)
        {
            transaction.Add(absNode.objectActive.SetValue(user, this.isFeatureToggle));
            absNode.gameObject.SetActive(this.isFeatureToggle);
        }

        UMI3DSubModel subModel = this.featureToggle.gameObject.GetComponent<UMI3DSubModel>();

        if (!this.isFeatureToggle)
        {
            transaction.AddIfNotNull(subModel.objectMaterialsOverrided.SetValue(false));
        }
        else
        {
            transaction.AddIfNotNull(subModel.objectMaterialsOverrided.SetValue(true));
            transaction.AddIfNotNull(subModel.objectMaterialOverriders.SetValue(new List<MaterialOverrider> { this.featureEnabledMaterialOverrider }));
        }

        // lst.Add(InitMaterialOverrider(out featureHoverMaterialOverrider, FeatureHoverMat, user));
        // lst.Add(InitMaterialOverrider(out featureEnabledMaterialOverrider, FeatureEnabledMat, user));

        TransactionHelper.Dispatch(transaction);
    }

    private void OnPivotFeatureClicked(UMI3DUser user)
    {
        this.isPivot = !this.isPivot;

        Transaction transaction = TransactionHelper.Create(true);
        UMI3DSubModel subModel = this.pivotGizmo.gameObject.GetComponent<UMI3DSubModel>();

        if (this.isPivot)
        {
            transaction.AddIfNotNull(subModel.objectMaterialsOverrided.SetValue(false));
        }
        else
        {
            transaction.AddIfNotNull(subModel.objectMaterialsOverrided.SetValue(true));
            transaction.AddIfNotNull(subModel.objectMaterialOverriders.SetValue(new List<MaterialOverrider> { this.pivotCenterMaterialOverrider }));
        }

        string notifText = "Gizmo Positionning mode Changed ";
        string content = "Position Mode : " + (this.isPivot ? " on Pivot" : " on Mesh Center");
        var notif = new UMI3DNotification(umi3d.common.NotificationPriority.Low, notifText, content, 3.0f, null, null);
        transaction.AddIfNotNull(notif.GetLoadEntity(new HashSet<UMI3DUser>() { user }));
        TransactionHelper.Dispatch(transaction);

        this.OnPivotModeChanged.Invoke();
    }

    private void OnSpaceFeatureClicked(UMI3DUser user)
    {
        this.isWorldSpace = !this.isWorldSpace;

        Transaction transaction = TransactionHelper.Create(true);
        UMI3DSubModel subModel = this.spaceGizmo.gameObject.GetComponent<UMI3DSubModel>();

        if (this.isWorldSpace)
        {
            transaction.AddIfNotNull(subModel.objectMaterialsOverrided.SetValue(false));
        }
        else
        {
            transaction.AddIfNotNull(subModel.objectMaterialsOverrided.SetValue(true));
            transaction.AddIfNotNull(subModel.objectMaterialOverriders.SetValue(new List<MaterialOverrider> { this.spaceLocalMaterialOverrider }));
        }

        string notifText = "Gizmo Space mode changed ";
        string content = "Space Mode : " + (this.isWorldSpace ? "World" : "Local");
        var notif = new UMI3DNotification(umi3d.common.NotificationPriority.Low, notifText, content, 3.0f, null, null);
        transaction.AddIfNotNull(notif.GetLoadEntity(new HashSet<UMI3DUser>() { user }));
        TransactionHelper.Dispatch(transaction);

        this.OnSpaceModeChanged.Invoke();
    }

    private void OnSnapFeatureClicked(UMI3DUser user)
    {
        this.snapping = !this.snapping;
        Transaction transaction = TransactionHelper.Create(true);
        UMI3DSubModel subModel = this.snapGizmo.gameObject.GetComponent<UMI3DSubModel>();

        if (this.snapping)
        {
            transaction.AddIfNotNull(subModel.objectMaterialsOverrided.SetValue(true));
            transaction.AddIfNotNull(subModel.objectMaterialOverriders.SetValue(new List<MaterialOverrider> { this.enabledSnapMaterialOverrider }));
        }
        else
        {
            transaction.AddIfNotNull(subModel.objectMaterialsOverrided.SetValue(false));
        }

        string notifText = "Gizmo Snap Mode Changed";
        string content = "Snap Mode : " + (this.snapping ? "enabled" : "disabled") + $" [{this.snapMovement}m][{this.snapRotation}°]";

        var notif = new UMI3DNotification(umi3d.common.NotificationPriority.Low, notifText, content, 3.0f, null, null);
        transaction.AddIfNotNull(notif.GetLoadEntity(new HashSet<UMI3DUser>() { user }));
        TransactionHelper.Dispatch(transaction);
    }

    private void OnUIHoverEnter(UMI3DInteractable interactable, MaterialOverrider materialOverrider)
    {
        // Debug.Log($"OnUIHoverEnter {interactable.gameObject.name} materialOverrider.newMaterial != null = {materialOverrider != null} ");
        if (materialOverrider.newMaterial != null)
        {
            UMI3DSubModel subModel = interactable.GetComponent<UMI3DSubModel>();
            // Debug.Log($"OnUIHoverEnter {subModel.gameObject.name}  subModel != null = {subModel != null} ");
            if (subModel != null)
            {
                Transaction transaction = TransactionHelper.Create(true);
                transaction.AddIfNotNull(subModel.objectMaterialsOverrided.SetValue(true));
                transaction.AddIfNotNull(subModel.objectMaterialOverriders.SetValue(new List<MaterialOverrider> { materialOverrider }));
                TransactionHelper.Dispatch(transaction);
            }
        }
    }

    private void OnUIHoverExit(UMI3DInteractable interactable, MaterialOverrider materialOverrider = null)
    {
        UMI3DSubModel subModel = interactable.GetComponent<UMI3DSubModel>();
        // Debug.Log($"OnUIHoverExit {subModel.gameObject.name}  subModel != null = {subModel != null} ");

        if (subModel != null)
        {
            // Debug.Log($"OnUIHoverExit {subModel.gameObject.name} materialOverrider.newMaterial != null = {materialOverrider != null} ");

            Transaction transaction = TransactionHelper.Create(true);
            if (materialOverrider == null)
            {
                transaction.AddIfNotNull(subModel.objectMaterialsOverrided.SetValue(false));
            }
            else
            {
                transaction.AddIfNotNull(subModel.objectMaterialsOverrided.SetValue(true));
                transaction.AddIfNotNull(subModel.objectMaterialOverriders.SetValue(new List<MaterialOverrider> { materialOverrider }));
            }

            TransactionHelper.Dispatch(transaction);
        }
    }

    private void OnManipulated(UMI3DManipulation.ManipulationEventContent e, GameObject obj)
    {
        bool startUsing = false;

        if (!this.isManipulationUsed)
        {
            Highlight(obj);
            this.isManipulationUsed = true;
            startUsing = true;
        }

        this.lastTimeManipulationWasUsed = Time.time;
        Vector3 movement = e.translation;

        if (this.snapping) movement = CalculateMovementSnapAmount(movement);

        if (movement != Vector3.zero || this.isManipulationUsed)
        {
            this.OnMoved.Invoke(e.user as UMI3DCollaborationUser, movement, startUsing, this.snapping);
        }
    }

    private void OnRotationManipulated(UMI3DManipulation.ManipulationEventContent e, GameObject obj)
    {
        bool startUsing = false;

        if (!this.isManipulationUsed)
        {
            Highlight(obj);
            this.isManipulationUsed = true;
            startUsing = true;
        }

        this.lastTimeManipulationWasUsed = Time.time;
        Quaternion rotation = e.rotation;

        if (this.snapping) rotation = CalculateRotationSnapAmount(rotation);

        if (rotation != Quaternion.identity)
        {
            this.OnRotated.Invoke(e.user as UMI3DCollaborationUser, rotation, startUsing, this.snapping);
        }
    }

    private void OnScaleManipulated(UMI3DManipulation.ManipulationEventContent e, GameObject obj)
    {
        bool startUsing = false;

        if (!this.isManipulationUsed)
        {
            Highlight(obj);
            this.isManipulationUsed = true;
            startUsing = true;
        }

        this.lastTimeManipulationWasUsed = Time.time;

        Vector3 movement = e.translation;

        if (this.snapping) movement = CalculateMovementSnapAmount(movement);

        if (movement != Vector3.zero)
        {
            this.OnScaled.Invoke(e.user as UMI3DCollaborationUser, movement, startUsing, this.snapping);
        }
    }

    #region Utility

    public Vector3 CalculateMovementSnapAmount(Vector3 vectorToSnap)
    {
        Vector3 vectorSnapped = Vector3.zero;
        vectorSnapped.x = CalculateSnapAmount(this.snapMovement, vectorToSnap.x);
        vectorSnapped.y = CalculateSnapAmount(this.snapMovement, vectorToSnap.y);
        vectorSnapped.z = CalculateSnapAmount(this.snapMovement, vectorToSnap.z);
        return vectorSnapped;
    }

    public Quaternion CalculateRotationSnapAmount(Quaternion rotationToSnap)
    {
        _ = Vector3.zero;

        float angle;
        Vector3 axis;
        rotationToSnap.ToAngleAxis(out angle, out axis);

        float angleAmount = CalculateSnapAmount(this.snapRotation, angle);

        Quaternion snappedQuaternion = Quaternion.AngleAxis(angleAmount, axis);

        return snappedQuaternion;

    }

    public float CalculateSnapAmount(float snapValue, float currentAmount)
    {
        // float remainder = 0;
        if (snapValue <= 0) return currentAmount;

        float currentAmountAbs = Mathf.Abs(currentAmount);
        if (currentAmountAbs > snapValue)
        {
            if ((currentAmountAbs % snapValue) >= (snapValue / 2))
            {
                return snapValue * (Mathf.Sign(currentAmount) * Mathf.Ceil(currentAmountAbs / snapValue));

            }
            else
            {
                return snapValue * (Mathf.Sign(currentAmount) * Mathf.Floor(currentAmountAbs / snapValue));

            }
            // remainder = currentAmountAbs % snapValue;
        }

        return 0;
    }

    #endregion

    private void FixedUpdate()
    {
        if (Time.time - this.lastTimeManipulationWasUsed > 0.3 && this.isManipulationUsed)
        {
            UnHighlight(this.currentSelectedObject);
            this.currentSelectedObject = null;
            this.isManipulationUsed = false;
            this.OnStopUsing.Invoke(this.currentUser);
        }
    }

    private void OnHoverEnter(UMI3DInteractable interactable)
    {
        if (!this.isManipulationUsed && this.hoverMaterial != null)
        {
            UMI3DSubModel subModel = interactable.GetComponent<UMI3DSubModel>();

            if (subModel != null)
            {
                Transaction transaction = TransactionHelper.Create(true);
                transaction.AddIfNotNull(subModel.objectMaterialsOverrided.SetValue(true));
                transaction.AddIfNotNull(subModel.objectMaterialOverriders.SetValue(new List<MaterialOverrider> { this.hoverMaterialOverrider }));
                TransactionHelper.Dispatch(transaction);
            }
        }
    }

    private void OnHoverExit(UMI3DInteractable interactable)
    {
        if (!this.isManipulationUsed && this.hoverMaterial != null)
        {
            UMI3DSubModel subModel = interactable.GetComponent<UMI3DSubModel>();
            if (subModel != null)
            {
                Transaction transaction = TransactionHelper.Create(true);
                transaction.AddIfNotNull(subModel.objectMaterialsOverrided.SetValue(false));
                TransactionHelper.Dispatch(transaction);
            }
        }
    }

    private void Highlight(GameObject obj)
    {
        if (this.selectMaterial != null)
        {
            UMI3DSubModel subModel = obj.GetComponent<UMI3DSubModel>();
            if (subModel != null)
            {
                this.currentSelectedObject = subModel;
                Transaction transaction = TransactionHelper.Create(true);
                transaction.AddIfNotNull(subModel.objectMaterialsOverrided.SetValue(true));
                transaction.AddIfNotNull(subModel.objectMaterialOverriders.SetValue(new List<MaterialOverrider> { this.selectMaterialOverrider }));
                TransactionHelper.Dispatch(transaction);
            }
        }
    }

    private void UnHighlight(UMI3DSubModel subModel)
    {
        if (this.selectMaterial != null)
        {
            if (subModel != null)
            {
                Transaction transaction = TransactionHelper.Create(true);
                transaction.AddIfNotNull(subModel.objectMaterialsOverrided.SetValue(false));
                TransactionHelper.Dispatch(transaction);
            }
        }
    }

    #endregion

    /// <summary>
    /// UMI3DCollaborationUser : user who is manipulating
    /// Vector3 : position in frame of reference
    /// bool : did user start using the manipulation
    /// </summary>
    [System.Serializable]
    public class OnVector3Changed : UnityEvent<UMI3DCollaborationUser, Vector3, bool, bool>
    {

    }

    /// <summary>
    /// UMI3DCollaborationUser : user who is manipulating
    /// Quaternion : rotation in frame of reference
    /// bool : did user start using the manipulation
    /// </summary>
    [System.Serializable]
    public class OnQuaternionChanged : UnityEvent<UMI3DCollaborationUser, Quaternion, bool, bool>
    {

    }

    [System.Serializable]
    public class OnStopUsingEvent : UnityEvent<UMI3DCollaborationUser>
    {

    }
}