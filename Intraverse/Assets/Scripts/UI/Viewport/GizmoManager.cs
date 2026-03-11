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
            return this.mode switch
            {
                GizmoMode.Global => "Global",
                GizmoMode.Local => "Local",
                _ => "",
            };
        }

        [HideInInspector]
        public GizmoCenterMode centerMode = GizmoCenterMode.Pivot;

        public string CenterModeToString()
        {
            return this.centerMode switch
            {
                GizmoCenterMode.Center => "Center",
                GizmoCenterMode.Pivot => "Pivot",
                _ => "",
            };
        }

        [HideInInspector]
        public GizmoAxis currentAxisHovered;
        #endregion

        #region Methods

        private void Start()
        {
            Debug.Assert(this.gizmo != null);
            Debug.Assert(this.cam != null);

            this.gizmo.SetActive(false);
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
                if (!this.isRotationPerformed)
                {
                    this.gizmoPosition = GetCurrentSelectionCentre();
                    this.gizmo.transform.position = this.gizmoPosition;
                    GizmoDrawer.SetPosition(this.gizmoPosition);
                }

                // 2. Set its Rotation
                if (this.mode == GizmoMode.Global)
                {
                    if (!this.isGizmoCurrentlyUsed)
                    {
                        this.axis.rotation = Quaternion.identity;
                        GizmoDrawer.SetRotation(Quaternion.identity);
                    }
                }
                else if (this.mode == GizmoMode.Local) //Only available when one object is selected
                {
                    Quaternion rot = SketchAPI.CurrentItemsSelected[0].transform.rotation;
                    this.axis.rotation = rot;
                    GizmoDrawer.SetRotation(rot);
                }

                // 3. Set its size
                float distanceFromCamera;
                if (this.cam.orthographic)
                {
                    distanceFromCamera = this.cam.orthographicSize * 2;
                }
                else
                {
                    distanceFromCamera = Mathf.Abs(Vector3.Dot((this.cam.transform.position - this.gizmo.transform.position), this.cam.transform.forward));
                }

                if (!this.isGizmoCurrentlyUsed)
                {
                    this.gizmo.transform.localScale = Vector3.one * distanceFromCamera * this.gizmoSizeFactor;
                    GizmoDrawer.SetScale(Vector3.one * distanceFromCamera * this.gizmoSizeFactor);
                }

                // Display the axis available
                this.gizmo.SetActive(true);
                GizmoDrawer.isDisplayed = true;

                (Vector3 DOFTransalation, Vector3 DOFRotation, bool isScaleAvailable) = SketchAPI.GetDofOfSelection();

                this.translationGizmo[0].SetActive(DOFTransalation.x == 1);
                this.translationGizmo[1].SetActive(DOFTransalation.y == 1);
                this.translationGizmo[2].SetActive(DOFTransalation.z == 1);
                if (!this.isGizmoCurrentlyUsed)
                    GizmoDrawer.SetDOF(DOFTransalation);

                this.rotationGizmo[0].SetActive(DOFRotation.x == 1);
                this.rotationGizmo[1].SetActive(DOFRotation.y == 1);
                this.rotationGizmo[2].SetActive(DOFRotation.z == 1);

                this.scaleGizmo.SetActive(isScaleAvailable);

                HoverGizmo();
            }
            else
            {
                if (this.previousModeCursor == ModeCursor.Move)
                {
                    this.gizmo.SetActive(false);
                    GizmoDrawer.isDisplayed = false;
                }
            }

            this.previousModeCursor = UIManager.Instance.currentCursorMode;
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
                if (this.centerMode == GizmoCenterMode.Center)
                {
                    temp += obj.GetBounds(true).center;
                }
                else if (this.centerMode == GizmoCenterMode.Pivot)
                {
                    temp += obj.transform.position;
                }
            }

            if (this.centerMode == GizmoCenterMode.Center)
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
            if (this.isGizmoCurrentlyUsed || CameraMovement.Instance.isCameraUsed)
                return;

            Ray ray = this.cam.ScreenPointToRay(Input.mousePosition);

            if (Physics.Raycast(ray, out RaycastHit hit, Mathf.Infinity, this.layerMask))
            {
                GizmoAxis axis = hit.transform.GetComponent<GizmoAxis>();
                if (axis != null)
                {
                    if (axis != this.currentAxisHovered)
                    {
                        this.currentAxisHovered?.OnHoverExit();
                    }

                    this.currentAxisHovered = axis;
                    axis.Hover(hit.point);
                }
            }
            else
            {
                this.currentAxisHovered?.OnHoverExit();
                this.currentAxisHovered = null;
            }
        }

        #endregion
    }
}

