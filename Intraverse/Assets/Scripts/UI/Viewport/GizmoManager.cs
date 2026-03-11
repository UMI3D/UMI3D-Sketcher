using DigitalTwinMaker.UI;
using UnityEngine;


namespace DigitalTwinMaker.Viewport
{
    //Local mode is only available when only one object is selected
    public enum GizmoMode { Global, Local };

    public enum GizmoCenterMode { Center, Pivot };

    /// <summary>
    /// This class (singleton) manages the gizmo and all its axis.
    /// </summary>
    public class GizmoManager : MonoBehaviour
    {
        #region Singleton
        public static GizmoManager Instance;
        private void Awake()
        {
            if (Instance == null)
                Instance = this;
            else
                Debug.LogError("Only one GizmoManager in the scene");
        }
        #endregion

        #region Public Fields

        [Header("Gizmo objects")]
        public GameObject gizmo;
        public Transform localXFrame;
        public Transform localYFrame;
        public Transform localZFrame;
        public Transform axis;
        public GameObject[] translationGizmo = new GameObject[3];
        public GameObject[] rotationGizmo = new GameObject[3];
        public GameObject scaleGizmo;

        [Header("Gizmo settings")]
        public float gizmoSizeFactor = 0.15f;
        public float translationSpeed = 0.2f;
        public float rotationSpeed = .2f;
        public float scaleSpeed = .0001f;
        [Tooltip("Snapping for rotation won't be applied if the angle between the gizmo and the nearest snap axis is higher tan this value")]
        public float deltaSnapAngle = 10;
        [Tooltip("Snapping for rotation won't be applied if the movment of the mouse is high")]
        public float deltaSnapMouse = 15;


        [Header("Render settings")]
        public Camera cam;
        [SerializeField]
        private LayerMask layerMask;

        [HideInInspector]
        public bool isGizmoCurrentlyUsed = false;
        [HideInInspector]
        public bool isRotationPerformed = false;
        [HideInInspector]
        public Vector3 gizmoPosition;

        [HideInInspector]
        public GizmoMode mode = GizmoMode.Local;

        public string ModeToString()
        {
            switch (mode)
            {
                case GizmoMode.Global:
                    return "Global";
                case GizmoMode.Local:
                    return "Local";
                default:
                    return "";
            }
        }

        [HideInInspector]
        public GizmoCenterMode centerMode = GizmoCenterMode.Pivot;

        public string CenterModeToString()
        {
            switch (centerMode)
            {
                case GizmoCenterMode.Center:
                    return "Center";
                case GizmoCenterMode.Pivot:
                    return "Pivot";
                default:
                    return "";
            }
        }

        [HideInInspector]
        public GizmoAxis currentAxisHovered;
        #endregion

        #region Methods

        private void Start()
        {
            Debug.Assert(gizmo != null);
            Debug.Assert(cam != null);

            gizmo.SetActive(false);
        }

        private ModeCursor previousModeCursor;

        /// <summary>
        /// This methods makes sur that the gizmo always follow SketchAPI.CurrentItemSelected and is visible only when 
        /// an object is selected.
        /// </summary>
        private void Update()
        {
            if (SketchAPI.CurrentItemsSelected.Count > 0 && UIManager.Instance.currentCursorMode == ModeCursor.Move)
            {
                // 1.Set the position of the gizmo 
                if (!isRotationPerformed)
                {
                    gizmoPosition = GetCurrentSelectionCentre();
                    gizmo.transform.position = gizmoPosition;
                    GizmoDrawer.SetPosition(gizmoPosition);
                }

                // 2. Set its Rotation
                if (mode == GizmoMode.Global)
                {
                    if (!isGizmoCurrentlyUsed)
                    {
                        axis.rotation = Quaternion.identity;
                        GizmoDrawer.SetRotation(Quaternion.identity);
                    }

                }
                else if (mode == GizmoMode.Local) //Only available when one object is selected
                {
                    Quaternion rot = SketchAPI.CurrentItemsSelected[0].transform.rotation;
                    axis.rotation = rot;
                    GizmoDrawer.SetRotation(rot);
                }

                // 3. Set its size
                float distanceFromCamera = 0.0f;
                if (cam.orthographic)
                {
                    distanceFromCamera = cam.orthographicSize * 2;
                }
                else
                {
                    distanceFromCamera = Mathf.Abs(Vector3.Dot((cam.transform.position - gizmo.transform.position), cam.transform.forward));
                }

                if (!isGizmoCurrentlyUsed)
                {
                    gizmo.transform.localScale = Vector3.one * distanceFromCamera * gizmoSizeFactor;
                    GizmoDrawer.SetScale(Vector3.one * distanceFromCamera * gizmoSizeFactor);
                }

                // Display the axis available
                gizmo.SetActive(true);
                GizmoDrawer.isDisplayed = true;

                (Vector3 DOFTransalation, Vector3 DOFRotation, bool isScaleAvailable) = SketchAPI.GetDofOfSelection();

                translationGizmo[0].SetActive(DOFTransalation.x == 1);
                translationGizmo[1].SetActive(DOFTransalation.y == 1);
                translationGizmo[2].SetActive(DOFTransalation.z == 1);
                if (!isGizmoCurrentlyUsed)
                    GizmoDrawer.SetDOF(DOFTransalation);

                rotationGizmo[0].SetActive(DOFRotation.x == 1);
                rotationGizmo[1].SetActive(DOFRotation.y == 1);
                rotationGizmo[2].SetActive(DOFRotation.z == 1);

                scaleGizmo.SetActive(isScaleAvailable);

                HoverGizmo();
            }
            else
            {
                if (previousModeCursor == ModeCursor.Move)
                {
                    gizmo.SetActive(false);
                    GizmoDrawer.isDisplayed = false;
                }

            }

            previousModeCursor = UIManager.Instance.currentCursorMode;
        }

        /// <summary>
        /// Gets the center of the current selection.
        /// Center computed from an average of object centers if <see cref="centerMode"/> is equal to <see cref="GizmoCenterMode.Center"/>
        /// otherwise it is computed from an average of object pivot positions.
        /// </summary>
        /// <returns></returns>
        public Vector3 GetCurrentSelectionCentre()
        {
            Vector3 temp = Vector3.zero;

            foreach (AssetGraphPanel obj in SketchAPI.CurrentItemsSelected)
            {
                if (centerMode == GizmoCenterMode.Center)
                {
                    temp += obj.GetBounds(true).center;
                }
                else if (centerMode == GizmoCenterMode.Pivot)
                {
                    temp += obj.transform.position;
                }
            }

            if (centerMode == GizmoCenterMode.Center)
            {
                if (temp == Vector3.zero && SketchAPI.CurrentItemsSelected.Count == 1)
                    temp = SketchAPI.CurrentItemsSelected[0].transform.position;
            }

            return temp / SketchAPI.CurrentItemsSelected.Count;
        }


        /// <summary>
        /// Computes when an axis is hovered and when its hover ends.
        /// </summary>
        private void HoverGizmo()
        {
            if (isGizmoCurrentlyUsed || CameraMovement.Instance.isCameraUsed)
                return;

            Ray ray = cam.ScreenPointToRay(Input.mousePosition);

            if (Physics.Raycast(ray, out RaycastHit hit, Mathf.Infinity, layerMask))
            {
                GizmoAxis axis = hit.transform.GetComponent<GizmoAxis>();
                if (axis != null)
                {
                    if (axis != currentAxisHovered)
                    {
                        currentAxisHovered?.OnHoverExit();
                    }
                    currentAxisHovered = axis;
                    axis.Hover(hit.point);
                }
            }
            else
            {
                currentAxisHovered?.OnHoverExit();
                currentAxisHovered = null;
            }
        }

        #endregion
    }
}

