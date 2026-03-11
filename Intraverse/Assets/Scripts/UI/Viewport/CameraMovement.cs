using DigitalTwinMaker.UI;
using Dreamtime.inputs;
using UnityEngine;
using UnityEngine.UIElements;

namespace DigitalTwinMaker.Viewport
{
    public enum CameraView { Front, Back, Right, Left, Top, Bottom };

    [RequireComponent(typeof(Camera))]
    public class CameraMovement : inetum.unityUtils.SingleBehaviour<CameraMovement>
    {
        #region Fields

        #region User's settings

        [HideInInspector]
        public bool isFocusActive = false;
        [HideInInspector]
        public bool isCameraUsed = false;
        [HideInInspector]
        public Button focusButton;

        [Header("Settings")]
        [SerializeField]
        private Transform focusPoint;

        [SerializeField]
        private float lookSpeedV = 2f;

        [SerializeField]
        private float zoomSpeed = 2f;

        [SerializeField]
        private float zoomWheelSpeed = 10f;

        [SerializeField]
        private float translationSpeed = 10f;

        [SerializeField]
        private float rotationAroundSpeed = 20;

        [SerializeField]
        private float focusSpeed = 10;

        [Space]
        [SerializeField]
        private GameObject grid;

        #endregion

        private Vector3 translationDirection;
        private float distanceFromFocusPoint;
        private bool isFocusCurrentlyPerformed = false;
        private float distanceToSeeObject;
        private bool hasCameraMovedSinceFocus = false;
        private Vector3 positionBeforeFocus;
        private Quaternion rotationBeforeFocus;
        private bool isAligningToViewPerformed = false;
        private Vector3 positionToBeAligned;
        private Vector3 upwardToBeAligned;

        [HideInInspector]
        public Camera cam;

        [SerializeField]
        public Camera gizmoCam;

        private Vector3 startPosition;

        private float timeSpentWithRightClickPressed = 0.0f;

        public bool SouldOpenContextualMenu()
        {
            bool res;
            if (this.timeSpentWithRightClickPressed > .2f)
            {
                res = false;
            }
            else
            {
                res = true;
            }

            this.timeSpentWithRightClickPressed = 0.0f;

            return res;
        }

        #endregion

        private void Start()
        {
            this.transform.LookAt(this.focusPoint.position);
            this.cam = GetComponent<Camera>();

            this.startPosition = this.transform.position;

            SketchAPI.OnItemAddedToSelection += () => { this.focusButton.style.color = Color.white; this.isFocusActive = false; };
            SketchAPI.OnItemRemovedFromSelection += Defocus;
            SketchAPI.NothingIsSelected += Defocus;

            SketchAPI.OnReset += ResetCamera;

        }

        /// <summary>
        /// Called when a new projet is opened
        /// </summary>
        private void ResetCamera()
        {
            this.isFocusActive = false;

            this.isCameraUsed = false;

            this.transform.position = this.startPosition;
            this.focusPoint.position = Vector3.zero;
            this.focusPoint.rotation = Quaternion.identity;
            this.transform.LookAt(this.focusPoint.position);

            this.focusButton.style.color = new Color(0.5f, 0.5f, 0.5f);
            this.focusButton.RemoveFromClassList("previewHeaderSelectedBtn");
        }

        #region Realtime behavior

        private void Update()
        {
            Focus();
            AlignToView();

            if (UIManager.Instance.IsInputBeingModified)
                return;

            if (InputManager.Instance.GetFocusInputDown() && !UIManager.Instance.IsPopUpOrMenuOpen)
            {
                WantToFocus();
            }

            if (!UIManager.Instance.IsMouseHoveringViewport && !this.isCameraUsed)
                return;

            if (Input.GetMouseButtonDown(1))
            {
                this.timeSpentWithRightClickPressed = 0.0f;
            }

            MoveAndRotate();
        }

        private void MoveAndRotate()
        {
            this.distanceFromFocusPoint = Vector3.Distance(this.transform.position, this.focusPoint.position);

            int forwardBackwardAxis = InputManager.Instance.GetTravellingForwardBackwardAxis();
            int upDownAxis = InputManager.Instance.GetTravellingUpDownAxis();
            int leftRightAxis = InputManager.Instance.GetTravellingRightLeftAxis();

            //Translation with LShift + mouse wheel
            if (InputManager.Instance.GetShift())
            {
                this.isCameraUsed = true;
                if (Input.GetMouseButton(2))
                {
                    this.translationDirection.x = -Input.GetAxisRaw("Mouse X");
                    this.translationDirection.y = -Input.GetAxisRaw("Mouse Y");
                    Translate();

                    Defocus();
                    StopFocus();
                }
            }
            //FP camera rotation with right click
            else if (Input.GetMouseButton(1))
            {
                FPSRotation(Input.GetAxis("Mouse X"), Input.GetAxis("Mouse Y"));
                this.timeSpentWithRightClickPressed += Time.deltaTime;

                Defocus();
                StopFocus();
            }
            //FPS camera rotation iew with ALlt and arrows
            else if (InputManager.Instance.GetAlt())
            {
                if (Mathf.Abs(leftRightAxis) > 0 || Mathf.Abs(upDownAxis) > 0)
                {
                    FPSRotation(leftRightAxis, upDownAxis);

                    ReturnToPerspective();

                    this.transform.Rotate(-this.lookSpeedV * upDownAxis, 0, 0);
                    this.transform.Rotate(0, this.lookSpeedV * leftRightAxis, 0, Space.World);

                    Defocus();
                    StopFocus();
                }
            }
            else if (InputManager.Instance.GetControl())
            {
                this.isCameraUsed = true;

                //Travelling Forward or Backward with LControl and left click
                if (Input.GetMouseButton(2))
                {
                    if (this.cam.orthographic)
                    {
                        float travelling = Mathf.Sign(Input.GetAxisRaw("Mouse Y")) * this.cam.orthographicSize * 0.1f;
                        this.cam.orthographicSize -= travelling;
                        this.cam.orthographicSize = Mathf.Clamp(this.cam.orthographicSize, 0.1f, 1000);

                    }
                    else
                    {
                        Vector3 travellingVector;

                        if (!this.isFocusActive)
                        {
                            travellingVector = new Vector3(0, 0, Input.GetAxisRaw("Mouse Y") * this.zoomSpeed);
                            _ = this.transform.TransformDirection(travellingVector);
                        }
                        else
                        {
                            travellingVector = new Vector3(0, 0, Input.GetAxisRaw("Mouse Y") * this.distanceFromFocusPoint * 0.1f);
                        }

                        this.transform.Translate(travellingVector, Space.Self);
                    }

                    this.hasCameraMovedSinceFocus = true;

                    Defocus();
                    StopFocus();
                } //Rotation around with LControl + arrow 
                else if ((Mathf.Abs(leftRightAxis) > 0 || Mathf.Abs(upDownAxis) > 0) && forwardBackwardAxis == 0)
                {
                    this.translationDirection.x = leftRightAxis;
                    this.translationDirection.y = upDownAxis;
                    RotateAround();
                    this.hasCameraMovedSinceFocus = true;

                    Defocus();
                    StopFocus();
                }
            }
            //Rotation around with mouse wheel
            else if (Input.GetMouseButton(2))
            {
                this.isCameraUsed = true;

                this.translationDirection.x = -Input.GetAxisRaw("Mouse X");
                this.translationDirection.y = -Input.GetAxisRaw("Mouse Y");

                RotateAround();

                this.hasCameraMovedSinceFocus = true;

                Defocus();
                StopFocus();
            }
            else
            {
                this.isCameraUsed = false;
            }

            //Translation with Arrows or QD
            if ((Mathf.Abs(leftRightAxis) > 0 || Mathf.Abs(upDownAxis) > 0))
            {
                this.isCameraUsed = true;

                this.translationDirection.x = leftRightAxis;
                this.translationDirection.y = upDownAxis;
                Translate();

                Defocus();
                StopFocus();
            }

            if (!SelectionController.isPreselectionCurrentlyPerformed)
            {
                //ZOOM with mouse wheel
                if (Mathf.Abs(Input.GetAxis("Mouse ScrollWheel")) > 0)
                {
                    this.hasCameraMovedSinceFocus = true;
                    if (this.cam.orthographic)
                    {
                        float travelling = Mathf.Sign(Input.GetAxis("Mouse ScrollWheel")) * this.cam.orthographicSize * 0.1f;
                        this.cam.orthographicSize -= travelling;
                        this.cam.orthographicSize = Mathf.Clamp(this.cam.orthographicSize, 0.1f, 1000);
                        this.gizmoCam.orthographicSize = this.cam.orthographicSize;
                    }
                    else
                    {
                        float travelling = Mathf.Sign(Input.GetAxis("Mouse ScrollWheel")) * this.distanceFromFocusPoint * Time.deltaTime * this.zoomWheelSpeed;

                        this.transform.Translate(0, 0, travelling, Space.Self);
                    }

                    Defocus();
                    StopFocus();
                }
                else if (Mathf.Abs(forwardBackwardAxis) > 0)
                {
                    this.transform.Translate(0, 0, 3 * forwardBackwardAxis * this.translationSpeed * Time.deltaTime, Space.Self); //Travelling Forward or Backward with ZS (Azerty)

                    Defocus();
                    StopFocus();
                }
            }
        }

        /// <summary>
        /// Translate the object and the focus point.
        /// </summary>
        private void Translate()
        {
            this.translationDirection *= Time.deltaTime * this.translationSpeed * Mathf.Sqrt(this.distanceFromFocusPoint);

            this.transform.Translate(this.translationDirection);
            Vector3 translationWorldSpace = this.transform.TransformDirection(this.translationDirection);
            this.focusPoint.Translate(translationWorldSpace, Space.World);
            this.isFocusActive = false;
        }

        /// <summary>
        /// Rotates around the focus point.
        /// </summary>
        private void RotateAround()
        {
            ReturnToPerspective();

            this.transform.RotateAround(this.focusPoint.position, Vector3.up, Input.GetAxisRaw("Mouse X") * this.rotationAroundSpeed);
            this.transform.RotateAround(this.focusPoint.position, this.transform.right, -Input.GetAxisRaw("Mouse Y") * this.rotationAroundSpeed);
        }

        private void FPSRotation(float xAxis, float yAxis)
        {
            this.isCameraUsed = true;

            float distanceBeforeRotation = Vector3.Distance(this.transform.position, this.focusPoint.position);

            ReturnToPerspective();

            this.transform.Rotate(-this.lookSpeedV * yAxis, 0, 0);
            this.transform.Rotate(0, this.lookSpeedV * xAxis, 0, Space.World);

            this.focusPoint.position = this.transform.position + this.transform.forward * distanceBeforeRotation;

            Defocus();
        }

        private void ReturnToPerspective(bool unselectButtons = true)
        {
            if (this.isAligningToViewPerformed && unselectButtons)
            {
                AlignToView(false);
            }

            if (this.cam.orthographic == true)
            {
                this.gizmoCam.orthographic = false;
                this.cam.orthographic = false;
            }

            if (unselectButtons)
                UIManager.Instance.UnSelectAllViewButtons();

            if (UIManager.Instance.IsGridShown())
                this.grid.SetActive(true);
        }
        #endregion

        #region Camera adjustment to fit the viewport's size

        private float distanceToAdjustView = 0.0f;
        /// <summary>
        /// Moves the camera to have the focus point aligned with the screen position. Can be used when a window is resized for instance.
        /// </summary>
        public void AdjustView(Vector2 screenPosition)
        {
            if (this.distanceToAdjustView == 0.0f)
                this.distanceToAdjustView = Vector3.Distance(this.transform.position, this.focusPoint.position);

            Ray ray = this.cam.ScreenPointToRay(screenPosition);

            Vector3 newPos = ray.GetPoint(this.distanceToAdjustView);
            Vector3 delta = newPos - this.focusPoint.position;
            this.transform.position -= delta;
        }

        public void ResetAjustingView()
        {
            this.distanceToAdjustView = 0.0f;
        }

        #endregion

        #region Focus And Aligned Views

        /// <summary>
        /// Initiates the focus by computing the new position of the focus point.
        /// </summary>
        public void WantToFocus()
        {
            if (SketchAPI.CurrentItemsSelected.Count == 0)
                return;

            if (!this.isFocusActive)
            {
                ComputeFocusPoint();
            }
            else if (this.isFocusActive && !this.hasCameraMovedSinceFocus)
            {
                this.transform.position = this.positionBeforeFocus;
                this.transform.rotation = this.rotationBeforeFocus;
                Defocus();
            }
            else if (this.isFocusActive && this.hasCameraMovedSinceFocus)
            {
                ComputeFocusPoint();
            }
        }

        private void ComputeFocusPoint()
        {
            this.isFocusActive = true;
            this.isFocusCurrentlyPerformed = true;
            this.hasCameraMovedSinceFocus = false;

            //Update UI
            this.focusButton.AddToClassList("previewHeaderSelectedBtn");
            this.focusButton.style.color = new StyleColor(Color.white);

            //Compute the camera position
            Bounds totalBounds;
            Bounds tempBounds = GetTotalBoundsOfSelection();

            if (tempBounds.size == Vector3.zero) //it means the object is an empty as all its children
            {
                totalBounds = new Bounds(tempBounds.center, Vector3.one);
            }
            else
            {
                totalBounds = tempBounds;
            }

            float maxSize = Mathf.Max(totalBounds.size.x, totalBounds.size.z, totalBounds.size.y);
            this.distanceToSeeObject = 1.75f * (maxSize * .5f) / (Mathf.Tan(this.cam.fieldOfView * Mathf.Deg2Rad * 0.5f));

            if (ComponentGizmo.IsEnabled)
            {
                this.focusPoint.position = ComponentGizmo.Position;
            }
            else
            {
                this.focusPoint.position = totalBounds.center;
            }

            this.positionBeforeFocus = this.transform.position;
            this.rotationBeforeFocus = this.transform.rotation;
        }

        private Bounds GetTotalBoundsOfSelection()
        {
            Bounds tempBounds = SketchAPI.CurrentItemsSelected[0].GetBounds();

            if (SketchAPI.CurrentItemsSelected.Count == 1)
            {
                if (tempBounds.size == Vector3.zero)
                {
                    tempBounds = SketchAPI.CurrentItemsSelected[0].GetBounds(true);
                }
            }
            else
            {
                for (int i = 0; i < SketchAPI.CurrentItemsSelected.Count; i++)
                {
                    if (tempBounds.size == Vector3.zero)
                    {
                        Bounds bound = SketchAPI.CurrentItemsSelected[i].GetBounds();
                        if (bound.size != Vector3.zero)
                            tempBounds = bound;
                        else
                        {
                            bound = SketchAPI.CurrentItemsSelected[i].GetBounds(true);
                            if (bound.size != Vector3.zero)
                                tempBounds = bound;
                        }
                    }
                    else
                    {
                        Bounds bound = SketchAPI.CurrentItemsSelected[i].GetBounds();
                        if (bound.size != Vector3.zero)
                            tempBounds.Encapsulate(bound);
                        else
                        {
                            bound = SketchAPI.CurrentItemsSelected[i].GetBounds(true);
                            if (bound.size != Vector3.zero)
                                tempBounds.Encapsulate(bound);
                        }
                    }
                }
            }

            return tempBounds;
        }

        /// <summary>
        /// Performs a smooth focus.
        /// </summary>
        private void Focus()
        {
            if (this.isFocusCurrentlyPerformed)
            {
                Vector3 targetPosition = this.focusPoint.position - this.transform.forward * this.distanceToSeeObject;
                var smoothPosition = Vector3.Lerp(this.transform.position, targetPosition, Time.deltaTime * this.focusSpeed);
                var targetRotation = Quaternion.LookRotation(this.focusPoint.transform.position - targetPosition);
                var smoothTargetRotation = Quaternion.Lerp(this.transform.rotation, targetRotation, Time.deltaTime * this.focusSpeed);

                this.transform.position = smoothPosition;

                if (!this.cam.orthographic)
                {
                    this.transform.rotation = smoothTargetRotation;
                }
                else
                {
                    float smoothOrtographicSize = Mathf.Lerp(this.cam.orthographicSize, this.distanceToSeeObject, 1);
                    this.cam.orthographicSize = smoothOrtographicSize;
                }

                if ((Vector3.Distance(this.transform.position, targetPosition) < 0.001f) && (Quaternion.Angle(this.transform.rotation, targetRotation) < 1f))
                {
                    StopFocus();
                }
            }
        }

        public void StopFocus()
        {
            if (this.isFocusCurrentlyPerformed)
            {
                this.focusButton.RemoveFromClassList("previewHeaderSelectedBtn");
                this.isFocusCurrentlyPerformed = false;
            }
        }

        public void Defocus()
        {
            this.isFocusActive = false;
            if (SketchAPI.CurrentItemsSelected.Count == 0)
            {
                this.focusButton.style.color = new Color(0.5f, 0.5f, 0.5f);
            }
        }

        public void WandToAligneToView(CameraView view)
        {
            this.isAligningToViewPerformed = true;

            ReturnToPerspective(false);

            float distanceToFocusPoint = Vector3.Distance(this.transform.position, this.focusPoint.position);

            switch (view)
            {
                case CameraView.Front:
                    this.positionToBeAligned = this.focusPoint.position - Vector3.forward * distanceToFocusPoint;
                    this.upwardToBeAligned = Vector3.up;
                    this.grid.SetActive(false);
                    break;
                case CameraView.Back:
                    this.positionToBeAligned = this.focusPoint.position + Vector3.forward * distanceToFocusPoint;
                    this.upwardToBeAligned = Vector3.up;
                    this.grid.SetActive(false);
                    break;
                case CameraView.Right:
                    this.positionToBeAligned = this.focusPoint.position + Vector3.right * distanceToFocusPoint;
                    this.upwardToBeAligned = Vector3.up;
                    this.grid.SetActive(false);
                    break;
                case CameraView.Left:
                    this.positionToBeAligned = this.focusPoint.position - Vector3.right * distanceToFocusPoint;
                    this.upwardToBeAligned = Vector3.up;
                    this.grid.SetActive(false);
                    break;
                case CameraView.Top:
                    this.positionToBeAligned = this.focusPoint.position + Vector3.up * distanceToFocusPoint;
                    this.upwardToBeAligned = Vector3.forward;
                    break;
                case CameraView.Bottom:
                    this.positionToBeAligned = this.focusPoint.position - Vector3.up * distanceToFocusPoint;
                    this.upwardToBeAligned = Vector3.forward;
                    break;
                default:
                    break;
            }
        }

        private void AlignToView(bool smooth = true)
        {
            if (this.isAligningToViewPerformed)
            {

                Vector3 smoothPosition = smooth ? Vector3.Lerp(this.transform.position, this.positionToBeAligned, Time.deltaTime * this.focusSpeed) : this.positionToBeAligned;

                this.transform.position = smoothPosition;
                this.transform.LookAt(this.focusPoint.position, this.upwardToBeAligned);

                this.cam.orthographic = true;
                this.gizmoCam.orthographic = true;

                if (Vector3.Distance(this.transform.position, this.positionToBeAligned) < .1)
                {
                    this.isAligningToViewPerformed = false;

                    this.transform.position = this.positionToBeAligned;
                    this.transform.LookAt(this.focusPoint.position, this.upwardToBeAligned);
                }
            }
        }

        #endregion
    }
}