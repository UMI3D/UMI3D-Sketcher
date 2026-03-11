using DigitalTwinMaker.UI;
using UnityEngine;
using UnityEngine.Events;

namespace DigitalTwinMaker.Viewport
{
    /// <summary>
    /// This class provides a gizmo which can be used for components (while it is used, it disabled the other <see cref="GizmoManager"/>).
    /// </summary>
    public class ComponentGizmo : MonoBehaviour
    {
        #region Static field

        public static bool IsEnabled { get; private set; }

        /// <summary>
        /// Field which can be used to store any type of data required for a component.
        /// </summary>
        public static object ComponentData;

        /// <summary>
        /// Raised when a user starts using a gizmo axis.
        /// </summary>
        public static ComponentGizmoEvent OnGizmoAxisSelected = new();

        /// <summary>
        /// Raised when a user stops using a gizmo axis.
        /// </summary>
        public static ComponentGizmoEvent OnGizmoAxisUnselected = new();

        #endregion

        #region Static Methods

        /// <summary>
        /// Displays the gizmo and hides the vieport gizmo which manipulates <see cref="AssetGraphPanel"/>.
        /// </summary>
        public static void EnableGizmo()
        {
            if (!IsEnabled)
            {
                IsEnabled = true;
                UIManager.Instance.currentCursorMode = ModeCursor.Select;
                GizmoDrawer.isDisplayed = true;
            }
        }

        /// <summary>
        /// Hides the gizmo.
        /// </summary>
        public static void DisableGizmo(bool updateGizmoDrawer = true)
        {
            if (IsEnabled)
            {
                IsEnabled = false;
                if (updateGizmoDrawer)
                    GizmoDrawer.isDisplayed = false;

                Instance.currentAxisHovered = null;

                foreach (ComponentGizmoAxis axe in Instance.allAxis)
                {
                    axe.Reset();
                }
            }
        }

        /// <summary>
        /// Sets the position of the gizmo.
        /// </summary>
        public static void SetPosition(Vector3 position)
        {
            Instance.position = position;
        }

        public static Vector3 Position => Instance.position;

        /// <summary>
        /// Sets the rotation of the gizmo.
        /// </summary>
        /// <param name="rotation"></param>
        public static void SetRotation(Quaternion rotation)
        {
            Instance.rotation = rotation;
        }

        public static Quaternion Rotation => Instance.rotation;

        /// <summary>
        /// Sets the rotation of the gizmo.
        /// </summary>
        /// <param name="rotation"></param>
        public static void SetRotation(Vector3 rotation)
        {
            SetRotation(Quaternion.Euler(rotation));
        }

        /// <summary>
        /// Sets the translation degrees of freedom of the gizmo.
        /// </summary>
        /// <param name="dof">(1, 1, 1) means you can use the gizmo along the 3 axis</param>
        public static void SetTranslationDOF(Vector3 dof)
        {
            Instance.translationDOF = dof;
        }

        /// <summary>
        /// Sets the rotation degrees of freedom of the gizmo.
        /// </summary>
        /// <param name="dof">(1, 1, 1) means you can use the gizmo around the 3 axis</param>
        public static void SetRotationDOF(Vector3 dof)
        {
            Instance.rotationDOF = dof;
        }

        /// <summary>
        /// Enables or disables the use of the scale gizmo.
        /// </summary>
        /// <param name="v"></param>
        public static void EnableScaleModification(bool v)
        {
            Instance.isScaleResizingEnabled = v;
        }

        #endregion

        #region Singleton

        public static ComponentGizmo Instance;

        private void Awake()
        {
            if (Instance == null)
                Instance = this;
            else
                Debug.LogError("Only one GizmoManager in the scene");

            foreach (ComponentGizmoAxis axis in this.allAxis)
            {
                axis.onGizmoAxisSelected.AddListener((axis, axisType) => OnGizmoAxisSelected?.Invoke(axis, axisType));
                axis.onGizmoAxisUnselected.AddListener((axis, axisType) => OnGizmoAxisUnselected?.Invoke(axis, axisType));
            }
        }

        #endregion

        #region Fields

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
        public Material highlightMaterial;
        public Material previewMaterial;

        [HideInInspector]
        public bool isGizmoCurrentlyUsed = false;
        [HideInInspector]
        public bool isRotationPerformed = false;
        [HideInInspector]
        public ComponentGizmoAxis currentAxisHovered;

        //Data
        public Vector3 position = Vector3.zero;
        private Vector3 translationDOF = Vector3.one;
        public Quaternion rotation = Quaternion.identity;
        private Vector3 rotationDOF = Vector3.one;
        public Vector3 scale = Vector3.one;
        private bool isScaleResizingEnabled = true;

        public ComponentGizmoAxis[] allAxis;

        #endregion

        #region Methods

        private void Update()
        {
            if (IsEnabled)
            {
                DisplayGizmo();
                HoverGizmo();
            }
            else
            {
                this.gizmo.SetActive(false);
            }

            if (UIManager.Instance.currentCursorMode == ModeCursor.Move)
                DisableGizmo(false);
        }

        private void DisplayGizmo()
        {
            if (!this.isRotationPerformed)
            {
                this.gizmo.transform.position = this.position;
                GizmoDrawer.SetPosition(this.position);
            }

            this.axis.rotation = this.rotation;
            GizmoDrawer.SetRotation(this.rotation);

            float distanceFromCamera;
            if (this.cam.orthographic)
            {
                distanceFromCamera = this.cam.orthographicSize * 2;
            }
            else
            {
                distanceFromCamera = Mathf.Abs(Vector3.Dot((this.cam.transform.position - this.gizmo.transform.position), this.cam.transform.forward));
            }

            this.gizmo.transform.localScale = Vector3.one * distanceFromCamera * this.gizmoSizeFactor;
            GizmoDrawer.SetScale(Vector3.one * distanceFromCamera * this.gizmoSizeFactor);

            // Display the axis available
            this.gizmo.SetActive(true);
            GizmoDrawer.isDisplayed = true;

            this.translationGizmo[0].SetActive(this.translationDOF.x == 1);
            this.translationGizmo[1].SetActive(this.translationDOF.y == 1);
            this.translationGizmo[2].SetActive(this.translationDOF.z == 1);
            if (!this.isGizmoCurrentlyUsed)
                GizmoDrawer.SetDOF(this.translationDOF);

            this.rotationGizmo[0].SetActive(this.rotationDOF.x == 1);
            this.rotationGizmo[1].SetActive(this.rotationDOF.y == 1);
            this.rotationGizmo[2].SetActive(this.rotationDOF.z == 1);

            this.scaleGizmo.SetActive(this.isScaleResizingEnabled);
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
                ComponentGizmoAxis axis = hit.transform.GetComponent<ComponentGizmoAxis>();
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

        public void AddTranslationDelta(Vector3 delta)
        {
            this.position += delta;
        }

        public void AddRotationDelta(Quaternion delta)
        {
            this.rotation *= delta;
        }

        public void AddRotationDelta(Vector3 delta)
        {
            AddRotationDelta(Quaternion.Euler(delta));
        }

        public void AddScaleDelta(float delta)
        {
            float newScale = this.scale.x + delta;
            if (newScale > 0)
                this.scale = Vector3.one * newScale;
        }

        #endregion
    }

    public class ComponentGizmoEvent : UnityEvent<Axis, AxisType>
    {

    }
}