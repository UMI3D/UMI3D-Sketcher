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
    public bool IsWorldSpace => isWorldSpace;

    private MaterialOverrider hoverSpaceLocalMaterialOverrider,  hoverSpaceWorldMaterialOverrider, spaceLocalMaterialOverrider;
    private UMI3DEvent spaceEvent = null;


    [Header("Pivot Features")]
    [Tooltip("Button to change gizmo Positionning (OnPivot / On Center)")]
    public UMI3DAbstractNode pivotGizmo;
    private bool isPivot = true;
    public bool IsPivot => isPivot;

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

    private bool showPosition = true ,showRotation = true, showScale = true;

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
    [HideInInspector]public OnVector3Changed OnMoved = new OnVector3Changed();
    /// <summary>
    /// Return the new scale.
    /// </summary>
    [HideInInspector]public OnVector3Changed OnScaled = new OnVector3Changed();

    /// <summary>
    /// Return the new rotation from the referentialFrame.
    /// </summary>
    [HideInInspector]public OnQuaternionChanged OnRotated = new OnQuaternionChanged();

    [HideInInspector]public OnStopUsingEvent OnStopUsing = new OnStopUsingEvent();

    [HideInInspector]public UnityEvent OnSpaceModeChanged = new UnityEvent();
    [HideInInspector]public UnityEvent OnPivotModeChanged = new UnityEvent();

    #endregion

    private void Awake()
    {
        foreach (UMI3DModel umi3dModel in modelsWithSubtrack)
            umi3dModel.SetSubHierarchy();

        if (isInteractable)
        {
            Debug.Assert(translationManipulations.Length == 3);
            Debug.Assert(planeManipulations.Length == 3);
            Debug.Assert(rotationManipulations.Length == 3);
            Debug.Assert(scaleManipulations.Length == 3);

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

        foreach (UMI3DLoadableEntity node in umi3dNode.GetComponentsInChildren<UMI3DLoadableEntity>(true))
            lst.Add(node.GetLoadEntity(new HashSet<UMI3DUser> { user }));

        if (hoverMaterial != null && selectMaterial != null)
        {
            hoverMaterialOverrider = new MaterialOverrider()
            {
                newMaterial = hoverMaterial,
                addMaterialIfNotExists = true,
                overrideAllMaterial = true
            };

            lst.Add(hoverMaterialOverrider.newMaterial.GetLoadEntity(new HashSet<UMI3DUser> { user }));

            UMI3DScene scene = UMI3DEnvironment.Instance.GetComponentInChildren<UMI3DScene>();
            if (!scene.PreloadedMaterials.Contains(hoverMaterial))
            {
                scene.PreloadedMaterials.Add(hoverMaterial);
            }


            selectMaterialOverrider = new MaterialOverrider()
            {
                newMaterial = selectMaterial,
                addMaterialIfNotExists = true,
                overrideAllMaterial = true
            };

            lst.Add(selectMaterialOverrider.newMaterial.GetLoadEntity(new HashSet<UMI3DUser> { user }));

            if (!scene.PreloadedMaterials.Contains(selectMaterial))
                scene.PreloadedMaterials.Add(selectMaterial);
        }

        // Debug.Log("Load User - initMaterialOverrider");

        //Material Overrider for Snap button
        lst.Add(InitMaterialOverrider(out hoverSnapMaterialOverrider, hoverSnapMaterial, user));
        lst.Add(InitMaterialOverrider(out enabledSnapMaterialOverrider, EnabledSnapMaterial, user));
        lst.Add(InitMaterialOverrider(out hoverPivotMaterialOverrider, hoverPivotMaterial, user));
        lst.Add(InitMaterialOverrider(out hoverCenterMaterialOverrider, hoverPivotCenteredMaterial, user));
        lst.Add(InitMaterialOverrider(out pivotCenterMaterialOverrider, pivotcenteredMaterial, user));
        lst.Add(InitMaterialOverrider(out hoverSpaceLocalMaterialOverrider, hoverSpaceLocalMaterial, user));
        lst.Add(InitMaterialOverrider(out hoverSpaceWorldMaterialOverrider, hoverSpaceWorldMaterial, user));
        lst.Add(InitMaterialOverrider(out spaceLocalMaterialOverrider, spaceLocalMaterial, user));
   
        lst.Add(InitMaterialOverrider(out positionMaterialOverrider, positionFeatureDisabledMat, user));
        lst.Add(InitMaterialOverrider(out rotationMaterialOverrider, rotationFeatureDisabledMat, user));
        lst.Add(InitMaterialOverrider(out scaleMaterialOverrider, scaleFeatureDisabledMat, user));

        lst.Add(InitMaterialOverrider(out featureHoverMaterialOverrider, FeatureHoverMat, user));
        lst.Add(InitMaterialOverrider(out featureEnabledMaterialOverrider, FeatureEnabledMat, user));
    
        return lst;
    }

    private Operation InitMaterialOverrider(out MaterialOverrider matOverrider, MaterialSO material, UMI3DUser user){

            matOverrider = new MaterialOverrider();

            if (material == null){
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

        foreach (UMI3DLoadableEntity node in umi3dNode.GetComponentsInChildren<UMI3DLoadableEntity>(true))
            lst.Add(node.GetLoadEntity());

        return lst;
    }

    #endregion

    #region Getters & Setters

    public Operation SetPosition(Vector3 position)
    {
        umi3dNode.transform.position = position;

        return umi3dNode.objectPosition.SetValue(umi3dNode.transform.localPosition);
    }

    public Vector3 GetPosition()
    {
        return umi3dNode.transform.position;
    }

    
    public Operation SetRotation(Quaternion rotation)
    {
        umi3dNode.transform.rotation = rotation;

        return umi3dNode.objectRotation.SetValue(umi3dNode.transform.localRotation);
    }

    public Quaternion GetRotation()
    {
        return umi3dNode.transform.rotation;
    }



    private List<Operation> Set(UMI3DUser user, bool aX, bool aY, bool aZ, bool pXY, bool pXZ, bool pYZ, bool rX, bool rY, bool rZ, bool sX, bool sY, bool sZ)
    {
        var lst = new List<Operation>();
        // Debug.Log($"Set bool aX {aX}, bool aY {aY}, bool aZ {aZ}, bool pXY {pXY}, bool pXZ {pXZ}, bool pYZ {pYZ}, bool rX {rX}, bool rY {rY}, bool rZ{rZ}, bool sX{sX}, bool sY {sY}, bool sZ {sZ}");
        if (!umi3dNode.gameObject.activeInHierarchy)
        {
            lst.Add(umi3dNode.objectActive.SetValue(user, true));
            umi3dNode.gameObject.SetActive(true);
        }

        lst.Add(UpdateStateNode(axisX,       aX,     user));
        lst.Add(UpdateStateNode(axisY,       aY,     user));
        lst.Add(UpdateStateNode(axisZ,       aZ,     user));

        lst.Add(UpdateStateNode(planXY,      pXY,    user));
        lst.Add(UpdateStateNode(planXZ,      pXZ,    user));
        lst.Add(UpdateStateNode(planYZ,      pYZ,    user));

        lst.Add(UpdateStateNode(rotationX,   rX,     user));
        lst.Add(UpdateStateNode(rotationY,   rY,     user));
        lst.Add(UpdateStateNode(rotationZ,   rZ,     user));

        lst.Add(UpdateStateNode(scaleX,      sX,     user));
        lst.Add(UpdateStateNode(scaleY,      sY,     user));
        lst.Add(UpdateStateNode(scaleZ,      sZ,     user));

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

        if(node.gameObject.activeInHierarchy != nextState)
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

        foreach (UMI3DManipulation manip in translationManipulations)
            manip.frameOfReference = node;
        foreach (UMI3DManipulation manip in planeManipulations)
            manip.frameOfReference = node;
        foreach (UMI3DManipulation manip in rotationManipulations)
            manip.frameOfReference = node;
        foreach (UMI3DManipulation manip in scaleManipulations)
            manip.frameOfReference = node;

    }

    #endregion

    #region Show / Hide

    public List<Operation> SetInactive()
    {
        var lst = new List<Operation>
        {
            umi3dNode.objectActive.SetValue(false),
            umi3dNode.objectActive.Sync()
        };
        umi3dNode.gameObject.SetActive(false);

        lst.Add(axisX.objectActive.SetValue(false));
        lst.Add(axisX.objectActive.Sync());
        axisX.gameObject.SetActive(false);
        lst.Add(axisY.objectActive.SetValue(false));
        lst.Add(axisY.objectActive.Sync());
        axisY.gameObject.SetActive(false);
        lst.Add(axisZ.objectActive.SetValue(false));
        lst.Add(axisZ.objectActive.Sync());
        axisZ.gameObject.SetActive(false);

        lst.Add(planXY.objectActive.SetValue(false));
        lst.Add(planXY.objectActive.Sync());
        planXY.gameObject.SetActive(false);
        lst.Add(planXZ.objectActive.SetValue(false));
        lst.Add(planXZ.objectActive.Sync());
        planXZ.gameObject.SetActive(false);
        lst.Add(planYZ.objectActive.SetValue(false));
        lst.Add(planYZ.objectActive.Sync());
        planYZ.gameObject.SetActive(false);

        lst.Add(rotationX.objectActive.SetValue(false));
        lst.Add(rotationX.objectActive.Sync());
        rotationX.gameObject.SetActive(false);
        lst.Add(rotationY.objectActive.SetValue(false));
        lst.Add(rotationY.objectActive.Sync());
        rotationY.gameObject.SetActive(false);
        lst.Add(rotationZ.objectActive.SetValue(false));
        lst.Add(rotationZ.objectActive.Sync());
        rotationZ.gameObject.SetActive(false);

        lst.Add(scaleX.objectActive.SetValue(false));
        lst.Add(scaleX.objectActive.Sync());
        scaleX.gameObject.SetActive(false);
        lst.Add(scaleY.objectActive.SetValue(false));
        lst.Add(scaleY.objectActive.Sync());
        scaleY.gameObject.SetActive(false);
        lst.Add(scaleZ.objectActive.SetValue(false));
        lst.Add(scaleZ.objectActive.Sync());
        scaleZ.gameObject.SetActive(false);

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
        return Set(user, showPosition,showPosition,showPosition,showPosition,showPosition,showPosition,showRotation,showRotation,showRotation,showScale,showScale,showScale);
    }


    private IEnumerator AutoUpdateSize()
    {
        Transaction transaction;

        while (true)
        {
            if (autoUpdateSize && !isManipulationUsed && currentUser != null)
            {
                var position = AvatarTrackingManager.Instance.GetPositionFor(currentUser);
                if (position.HasValue)
                {
                    transaction = TransactionHelper.Create(false);

                    float distance = Vector3.Distance(position.Value, transform.position);
                    transaction.AddIfNotNull(umi3dNode.objectScale.SetValue(currentUser, defaultSize * distance * Vector3.one));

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

        foreach (UMI3DInteractable interactable in umi3dNode.GetComponentsInChildren<UMI3DInteractable>(true))
            lst.Add(interactable.GetDeleteEntity());

        foreach (UMI3DLoadableEntity node in umi3dNode.GetComponentsInChildren<UMI3DLoadableEntity>(true))
            lst.Add(node.GetDeleteEntity());
        lst.Reverse();
        return lst;
    }

    public List<Operation> GetDelete(UMI3DCollaborationUser user)
    {
        var lst = new List<Operation>();

        foreach (UMI3DInteractable interactable in umi3dNode.GetComponentsInChildren<UMI3DInteractable>(true))
            lst.Add(interactable.GetDeleteEntity(new HashSet<UMI3DUser> { user }));

        foreach (UMI3DLoadableEntity node in umi3dNode.GetComponentsInChildren<UMI3DLoadableEntity>(true))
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
        foreach (UMI3DManipulation manip in translationManipulations)
        {
            manip.onManipulated.AddListener(e => OnManipulated(e, manip.gameObject));
        }

        foreach (UMI3DManipulation manip in planeManipulations)
        {
            manip.onManipulated.AddListener(e => OnManipulated(e, manip.gameObject));
        }

        foreach (UMI3DManipulation manip in rotationManipulations)
        {
            manip.onManipulated.AddListener((e) => OnRotationManipulated(e, manip.gameObject));
        }

        foreach (UMI3DManipulation manip in scaleManipulations)
        {
            manip.onManipulated.AddListener(e => OnScaleManipulated(e, manip.gameObject));
        }

        foreach (UMI3DInteractable interactable in interactables)
        {
            interactable.onHoverEnter.AddListener(e => OnHoverEnter(interactable));
            interactable.onHoverExit.AddListener(e => OnHoverExit(interactable));
        }
    }

            
    private void SetUpFeature()
    {
            
            featureOptions = new List<UMI3DAbstractNode>();

            featureOptions.Add(snapGizmo);
            featureOptions.Add(spaceGizmo);
            featureOptions.Add(pivotGizmo);
            featureOptions.Add(featurePosition);
            featureOptions.Add(featureRotation);
            featureOptions.Add(featureScale);
            
            UMI3DEvent featureToggleEvent = featureToggle.gameObject.GetComponent<UMI3DEvent>();
            featureToggleEvent.Display.name = "Hide/Show Gizmo feature";
            featureToggleEvent.Hold = false;
            featureToggleEvent.onTrigger.AddListener(e => OnFeatureToggle(e.user));

            UMI3DInteractable featureInteractable = featureToggle.gameObject.GetComponent<UMI3DInteractable>();

            featureInteractable.onHoverEnter.AddListener(e => OnUIHoverEnter(featureInteractable, featureHoverMaterialOverrider));
            featureInteractable.onHoverExit.AddListener(e => {
                    if(isFeatureToggle)     OnUIHoverExit(featureInteractable, featureEnabledMaterialOverrider); //if snap Enabled return to EnabledTexture
                    else                    OnUIHoverExit(featureInteractable);   // else return to Disable Texture (the default one)
                }
            );

            //Snapping
            snapEvent = snapGizmo.gameObject.GetComponent<UMI3DEvent>();
            UMI3DInteractable snapInteractable = snapGizmo.gameObject.GetComponent<UMI3DInteractable>();

            snapEvent.Display.name = "Enable/Disable Snap";
            snapEvent.Hold = false;
            snapEvent.onTrigger.AddListener(e => OnSnapFeatureClicked(e.user));

            snapInteractable.onHoverEnter.AddListener(e => OnUIHoverEnter(snapInteractable, hoverSnapMaterialOverrider));
            snapInteractable.onHoverExit.AddListener(e => {
                if(snapping)    OnUIHoverExit(snapInteractable, enabledSnapMaterialOverrider); //if snap Enabled return to EnabledTexture
                else            OnUIHoverExit(snapInteractable);   // else return to Disable Texture (the default one)
                }
            );


            //Spacing
            spaceEvent = spaceGizmo.gameObject.GetComponent<UMI3DEvent>();
            UMI3DInteractable spaceInteractable = spaceGizmo.gameObject.GetComponent<UMI3DInteractable>();
            
            spaceEvent.Display.name = "switch Local / World Space";
            spaceEvent.Hold = false;
            spaceEvent.onTrigger.AddListener(e => OnSpaceFeatureClicked(e.user));
            spaceInteractable.onHoverEnter.AddListener(e => {
                // Debug.Log("OnSpaceUIHovered Enter isWorldSpace " +isWorldSpace );
                if(isWorldSpace) OnUIHoverEnter(spaceInteractable, hoverSpaceWorldMaterialOverrider);
                else             OnUIHoverEnter(spaceInteractable, hoverSpaceLocalMaterialOverrider);
            });
            spaceInteractable.onHoverExit.AddListener(e => {
                // Debug.Log("OnSpaceUIHovered Exit isWorldSpace " +isWorldSpace );
                if(isWorldSpace) OnUIHoverExit(spaceInteractable); //if world Sapce return to the default Texture
                else             OnUIHoverExit(spaceInteractable, spaceLocalMaterialOverrider);
            });


            //Pivot
            pivotEvent = pivotGizmo.gameObject.GetComponent<UMI3DEvent>();
            UMI3DInteractable pivotInteractable = pivotGizmo.gameObject.GetComponent<UMI3DInteractable>();
            
            pivotEvent.Display.name = "switch On Pivot / On Center";
            pivotEvent.Hold = false;
            pivotEvent.onTrigger.AddListener(e => OnPivotFeatureClicked(e.user));
            pivotInteractable.onHoverEnter.AddListener(e => {
                //  Debug.Log("OnPivotUIHovered Enter isPivot " +isPivot );
                if(isPivot)     OnUIHoverEnter(pivotInteractable, hoverPivotMaterialOverrider);
                else            OnUIHoverEnter(pivotInteractable, hoverCenterMaterialOverrider);
            });
            pivotInteractable.onHoverExit.AddListener(e => {
                // Debug.Log("OnPivotUIHovered Exit isPivot " +isPivot );
                if(isPivot)      OnUIHoverExit(pivotInteractable); //if isPivot position return to the default Texture
                else             OnUIHoverExit(pivotInteractable, pivotCenterMaterialOverrider);
            });


            positionEvent = featurePosition.gameObject.GetComponent<UMI3DEvent>();
            UMI3DInteractable positionInteractable = positionEvent.gameObject.GetComponent<UMI3DInteractable>();

            positionEvent.Display.name = "Enable / Disable Moving Gizmo";
            positionEvent.Hold = false;
            positionEvent.onTrigger.AddListener(e => {
                Transaction transaction = TransactionHelper.Create(true);
                showPosition = !showPosition;
                transaction.AddIfNotNull(ShowSelectedGizmo(e.user));
                TransactionHelper.Dispatch(transaction);

                UMI3DSubModel subModel = featurePosition.gameObject.GetComponent<UMI3DSubModel>();
                if(showPosition)
                {
                    transaction.AddIfNotNull(subModel.objectMaterialsOverrided.SetValue(false));
                }
                else 
                {
                    transaction.AddIfNotNull(subModel.objectMaterialsOverrided.SetValue(true));
                    transaction.AddIfNotNull(subModel.objectMaterialOverriders.SetValue(new List<MaterialOverrider> { positionMaterialOverrider }));
                }
                TransactionHelper.Dispatch(transaction);

            });

            
            rotationEvent = featureRotation.gameObject.GetComponent<UMI3DEvent>();

            rotationEvent.Display.name = "Enable / Disable Rotation Gizmo";
            rotationEvent.Hold = false;
            rotationEvent.onTrigger.AddListener(e => {
                Transaction transaction = TransactionHelper.Create(true);
                showRotation = !showRotation;
                transaction.AddIfNotNull(ShowSelectedGizmo(e.user));
                TransactionHelper.Dispatch(transaction);

                
                UMI3DSubModel subModel = featureRotation.gameObject.GetComponent<UMI3DSubModel>();
                if(showRotation)
                {
                    transaction.AddIfNotNull(subModel.objectMaterialsOverrided.SetValue(false));
                }
                else 
                {
                    transaction.AddIfNotNull(subModel.objectMaterialsOverrided.SetValue(true));
                    transaction.AddIfNotNull(subModel.objectMaterialOverriders.SetValue(new List<MaterialOverrider> { rotationMaterialOverrider }));
                }
                TransactionHelper.Dispatch(transaction);

            });
            
            scaleEvent = featureScale.gameObject.GetComponent<UMI3DEvent>();

            scaleEvent.Display.name = "Enable / Disable Scale Gizmo";
            scaleEvent.Hold = false;
            scaleEvent.onTrigger.AddListener(e => {
                Transaction transaction = TransactionHelper.Create(true);
                showScale = !showScale;
                transaction.AddIfNotNull(ShowSelectedGizmo(e.user));
                TransactionHelper.Dispatch(transaction);    
                
                UMI3DSubModel subModel = featureScale.gameObject.GetComponent<UMI3DSubModel>();

                if(showScale)
                {
                    transaction.AddIfNotNull(subModel.objectMaterialsOverrided.SetValue(false));
                }
                else 
                {
                    transaction.AddIfNotNull(subModel.objectMaterialsOverrided.SetValue(true));
                    transaction.AddIfNotNull(subModel.objectMaterialOverriders.SetValue(new List<MaterialOverrider> { scaleMaterialOverrider }));
                }
                TransactionHelper.Dispatch(transaction);

            });
            


            //Hide all Feature Buttons
            Transaction transaction = TransactionHelper.Create(true);
            foreach(UMI3DAbstractNode absNode in featureOptions){
                transaction.Add(absNode.objectActive.SetValue(false));
                absNode.gameObject.SetActive(false);
            }
            TransactionHelper.Dispatch(transaction);
            
    }

    private void OnFeatureToggle(UMI3DUser user){
        Transaction transaction = TransactionHelper.Create(true);
        
        isFeatureToggle = !isFeatureToggle; //featureOptions.First.gameObject.activeSelf;

        foreach(UMI3DAbstractNode absNode in featureOptions){
            transaction.Add(absNode.objectActive.SetValue(user, isFeatureToggle));
            absNode.gameObject.SetActive(isFeatureToggle);
        }

        UMI3DSubModel subModel = featureToggle.gameObject.GetComponent<UMI3DSubModel>();

        if(!isFeatureToggle)
        {
            transaction.AddIfNotNull(subModel.objectMaterialsOverrided.SetValue(false));
        }
        else 
        {
            transaction.AddIfNotNull(subModel.objectMaterialsOverrided.SetValue(true));
            transaction.AddIfNotNull(subModel.objectMaterialOverriders.SetValue(new List<MaterialOverrider> { featureEnabledMaterialOverrider }));
        }

           
        // lst.Add(InitMaterialOverrider(out featureHoverMaterialOverrider, FeatureHoverMat, user));
        // lst.Add(InitMaterialOverrider(out featureEnabledMaterialOverrider, FeatureEnabledMat, user));
   


        TransactionHelper.Dispatch(transaction);
    }


    private void OnPivotFeatureClicked(UMI3DUser user){
        isPivot = !isPivot;

        Transaction transaction = TransactionHelper.Create(true);
        UMI3DSubModel subModel = pivotGizmo.gameObject.GetComponent<UMI3DSubModel>();
        
        if(isPivot) 
        {
            transaction.AddIfNotNull(subModel.objectMaterialsOverrided.SetValue(false));
        }
        else 
        {
            transaction.AddIfNotNull(subModel.objectMaterialsOverrided.SetValue(true));
            transaction.AddIfNotNull(subModel.objectMaterialOverriders.SetValue(new List<MaterialOverrider> { pivotCenterMaterialOverrider }));
        }
        
        string notifText = "Gizmo Positionning mode Changed ";
        string content = "Position Mode : " + (isPivot ? " on Pivot" : " on Mesh Center");
        var notif = new UMI3DNotification(umi3d.common.NotificationPriority.Low, notifText, content, 3.0f, null, null);
        transaction.AddIfNotNull(notif.GetLoadEntity(new HashSet<UMI3DUser>() { user }));
        TransactionHelper.Dispatch(transaction);

        OnPivotModeChanged.Invoke();
    }

    private void OnSpaceFeatureClicked(UMI3DUser user){
        isWorldSpace = !isWorldSpace;
        
        Transaction transaction = TransactionHelper.Create(true);
        UMI3DSubModel subModel = spaceGizmo.gameObject.GetComponent<UMI3DSubModel>();
        
        if(isWorldSpace) 
        {
            transaction.AddIfNotNull(subModel.objectMaterialsOverrided.SetValue(false));
        }
        else 
        {
            transaction.AddIfNotNull(subModel.objectMaterialsOverrided.SetValue(true));
            transaction.AddIfNotNull(subModel.objectMaterialOverriders.SetValue(new List<MaterialOverrider> { spaceLocalMaterialOverrider }));
        }
        
        string notifText = "Gizmo Space mode changed ";
        string content = "Space Mode : " + (isWorldSpace ? "World" : "Local");
        var notif = new UMI3DNotification(umi3d.common.NotificationPriority.Low, notifText, content, 3.0f, null, null);
        transaction.AddIfNotNull(notif.GetLoadEntity(new HashSet<UMI3DUser>() { user }));
        TransactionHelper.Dispatch(transaction);

        OnSpaceModeChanged.Invoke();
    }

    private void OnSnapFeatureClicked(UMI3DUser user)
    {
        snapping = !snapping; 
        Transaction transaction = TransactionHelper.Create(true);
        UMI3DSubModel subModel = snapGizmo.gameObject.GetComponent<UMI3DSubModel>();
        
        if(snapping) 
        {
            transaction.AddIfNotNull(subModel.objectMaterialsOverrided.SetValue(true));
            transaction.AddIfNotNull(subModel.objectMaterialOverriders.SetValue(new List<MaterialOverrider> { enabledSnapMaterialOverrider }));
        }
        else 
        {
            transaction.AddIfNotNull(subModel.objectMaterialsOverrided.SetValue(false));
        }
        
        string notifText = "Gizmo Snap Mode Changed";
        string content = "Snap Mode : " + (snapping ? "enabled" : "disabled") + $" [{snapMovement}m][{snapRotation}°]";

        var notif = new UMI3DNotification(umi3d.common.NotificationPriority.Low, notifText, content, 3.0f, null, null);
        transaction.AddIfNotNull(notif.GetLoadEntity(new HashSet<UMI3DUser>() { user }));
        TransactionHelper.Dispatch(transaction);
    }

    private void OnUIHoverEnter(UMI3DInteractable interactable, MaterialOverrider materialOverrider)
    {
        // Debug.Log($"OnUIHoverEnter {interactable.gameObject.name} materialOverrider.newMaterial != null = {materialOverrider != null} ");
        if(materialOverrider.newMaterial != null)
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
            if(materialOverrider == null){
                transaction.AddIfNotNull(subModel.objectMaterialsOverrided.SetValue(false));
            } else {
                transaction.AddIfNotNull(subModel.objectMaterialsOverrided.SetValue(true));
                transaction.AddIfNotNull(subModel.objectMaterialOverriders.SetValue(new List<MaterialOverrider> { materialOverrider }));
            }
            TransactionHelper.Dispatch(transaction);
        }
    }

    private void OnManipulated(UMI3DManipulation.ManipulationEventContent e, GameObject obj)
    {
        bool startUsing = false;

        if (!isManipulationUsed)
        {
            Highlight(obj);
            isManipulationUsed = true;
            startUsing = true;
        }

        lastTimeManipulationWasUsed = Time.time;
        Vector3 movement = e.translation; 
         
        if(snapping) movement = CalculateMovementSnapAmount(movement);

        if (movement != Vector3.zero || isManipulationUsed)
        {
            OnMoved.Invoke(e.user as UMI3DCollaborationUser, movement, startUsing, snapping);
        }
    }

    private void OnRotationManipulated(UMI3DManipulation.ManipulationEventContent e, GameObject obj)
    {
        bool startUsing = false;

        if (!isManipulationUsed)
        {
            Highlight(obj);
            isManipulationUsed = true;
            startUsing = true;
        }

        lastTimeManipulationWasUsed = Time.time;
        Quaternion rotation = e.rotation; 

        if(snapping) rotation = CalculateRotationSnapAmount(rotation);

        if (rotation != Quaternion.identity)
        {
            OnRotated.Invoke(e.user as UMI3DCollaborationUser, rotation, startUsing, snapping);
        }
    }

    private void OnScaleManipulated(UMI3DManipulation.ManipulationEventContent e, GameObject obj)
    {
        bool startUsing = false;

        if (!isManipulationUsed)
        {
            Highlight(obj);
            isManipulationUsed = true;
            startUsing = true;
        }

        lastTimeManipulationWasUsed = Time.time;

        Vector3 movement = e.translation; 
         
        if(snapping) movement = CalculateMovementSnapAmount(movement);

        if (movement != Vector3.zero)
        {
            OnScaled.Invoke(e.user as UMI3DCollaborationUser, movement, startUsing, snapping);
        }
    }


 #region Utility
  
    public Vector3 CalculateMovementSnapAmount(Vector3 vectorToSnap){
        Vector3 vectorSnapped = Vector3.zero;
        vectorSnapped.x =  CalculateSnapAmount(snapMovement,vectorToSnap.x);
        vectorSnapped.y =  CalculateSnapAmount(snapMovement,vectorToSnap.y);
        vectorSnapped.z =  CalculateSnapAmount(snapMovement,vectorToSnap.z);
        return vectorSnapped;
    }

    public Quaternion CalculateRotationSnapAmount(Quaternion rotationToSnap){
        
        float angle = 0.0f;
        Vector3 axis = Vector3.zero;

        rotationToSnap.ToAngleAxis(out angle,out axis);

        float angleAmount =  CalculateSnapAmount(snapRotation ,angle);
         
        Quaternion snappedQuaternion = Quaternion.AngleAxis(angleAmount, axis);

      
        return snappedQuaternion;

    }

    public float CalculateSnapAmount(float snapValue, float currentAmount)
    {
        // float remainder = 0;
        if(snapValue <= 0) return currentAmount;

        float currentAmountAbs = Mathf.Abs(currentAmount);
        if(currentAmountAbs > snapValue)
        {
            if((currentAmountAbs % snapValue) >= (snapValue / 2)){
                return snapValue * (Mathf.Sign(currentAmount) * Mathf.Ceil(currentAmountAbs / snapValue));

            } else {
                return snapValue * (Mathf.Sign(currentAmount) * Mathf.Floor(currentAmountAbs / snapValue));

            }
            // remainder = currentAmountAbs % snapValue;
        }

        return 0;
    }

  
    #endregion


    private void FixedUpdate()
    {
        if (Time.time - lastTimeManipulationWasUsed > 0.3 && isManipulationUsed)
        {
            UnHighlight(currentSelectedObject);
            currentSelectedObject = null;
            isManipulationUsed = false;
            OnStopUsing.Invoke(currentUser);
        }
    }

    private void OnHoverEnter(UMI3DInteractable interactable)
    {
        if (!isManipulationUsed && hoverMaterial != null)
        {
            UMI3DSubModel subModel = interactable.GetComponent<UMI3DSubModel>();

            if (subModel != null)
            {
                Transaction transaction = TransactionHelper.Create(true);
                transaction.AddIfNotNull(subModel.objectMaterialsOverrided.SetValue(true));
                transaction.AddIfNotNull(subModel.objectMaterialOverriders.SetValue(new List<MaterialOverrider> { hoverMaterialOverrider }));
                TransactionHelper.Dispatch(transaction);
            }
        }
    }

    private void OnHoverExit(UMI3DInteractable interactable)
    {
        if (!isManipulationUsed && hoverMaterial != null)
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
        if (selectMaterial != null)
        {
            UMI3DSubModel subModel = obj.GetComponent<UMI3DSubModel>();
            if (subModel != null)
            {
                currentSelectedObject = subModel;
                Transaction transaction = TransactionHelper.Create(true);
                transaction.AddIfNotNull(subModel.objectMaterialsOverrided.SetValue(true));
                transaction.AddIfNotNull(subModel.objectMaterialOverriders.SetValue(new List<MaterialOverrider> { selectMaterialOverrider }));
                TransactionHelper.Dispatch(transaction);
            }
        }
    }

    private void UnHighlight(UMI3DSubModel subModel)
    {
        if (selectMaterial != null)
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