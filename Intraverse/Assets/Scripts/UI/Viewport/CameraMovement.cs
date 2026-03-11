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
            if (timeSpentWithRightClickPressed > .2f)
            {
                res = false;
            }
            else
            {
                res = true;
            }
            timeSpentWithRightClickPressed = 0.0f;

            return res;
        }

        #endregion

        private void Start()
        {
            transform.LookAt(focusPoint.position);
            cam = GetComponent<Camera>();

            startPosition = transform.position;

            SketchAPI.OnItemAddedToSelection += () => { focusButton.style.color = Color.white; isFocusActive = false; };
            SketchAPI.OnItemRemovedFromSelection += Defocus;
            SketchAPI.NothingIsSelected += Defocus;

            SketchAPI.OnReset += ResetCamera;

        }

        /// <summary>
        /// Called when a new projet is opened
        /// </summary>
        private void ResetCamera()
        {
            isFocusActive = false;

            isCameraUsed = false;


            transform.position = startPosition;
            focusPoint.position = Vector3.zero;
            focusPoint.rotation = Quaternion.identity;
            transform.LookAt(focusPoint.position);

            focusButton.style.color = new Color(0.5f, 0.5f, 0.5f);
            focusButton.RemoveFromClassList("previewHeaderSelectedBtn");
        }

        #region Realtime behavior

        private void Update()
        {
            Focus();
            AlignToView();

            if (UIManager.Instance.inputBeingModified.Count > 0)
                return;

            if (InputManager.Instance.GetFocusInputDown() && !UIManager.Instance.IsPopUpOrMenuOpen)
            {
                WantToFocus();
            }

            if (!UIManager.Instance.IsMouseHoveringViewport && !isCameraUsed)
                return;

            if (Input.GetMouseButtonDown(1))
            {
                timeSpentWithRightClickPressed = 0.0f;
            }
            MoveAndRotate();
        }

        private void MoveAndRotate()
        {
            distanceFromFocusPoint = Vector3.Distance(transform.position, focusPoint.position);

            int forwardBackwardAxis = InputManager.Instance.GetTravellingForwardBackwardAxis();
            int upDownAxis = InputManager.Instance.GetTravellingUpDownAxis();
            int leftRightAxis = InputManager.Instance.GetTravellingRightLeftAxis();

            //Translation with LShift + mouse wheel
            if (InputManager.Instance.GetShift())
            {
                isCameraUsed = true;
                if (Input.GetMouseButton(2))
                {
                    translationDirection.x = -Input.GetAxisRaw("Mouse X");
                    translationDirection.y = -Input.GetAxisRaw("Mouse Y");
                    Translate();

                    Defocus();
                    StopFocus();
                }
            }
            //FP camera rotation with right click
            else if (Input.GetMouseButton(1))
            {
                FPSRotation(Input.GetAxis("Mouse X"), Input.GetAxis("Mouse Y"));
                timeSpentWithRightClickPressed += Time.deltaTime;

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

                    transform.Rotate(-lookSpeedV * upDownAxis, 0, 0);
                    transform.Rotate(0, lookSpeedV * leftRightAxis, 0, Space.World);

                    Defocus();
                    StopFocus();
                }
            }
            else if (InputManager.Instance.GetControl())
            {
                isCameraUsed = true;

                //Travelling Forward or Backward with LControl and left click
                if (Input.GetMouseButton(2))
                {
                    if (cam.orthographic)
                    {
                        float travelling = Mathf.Sign(Input.GetAxisRaw("Mouse Y")) * cam.orthographicSize * 0.1f;
                        cam.orthographicSize -= travelling;
                        cam.orthographicSize = Mathf.Clamp(cam.orthographicSize, 0.1f, 1000);

                    }
                    else
                    {
                        Vector3 travellingVector;

                        if (!isFocusActive)
                        {
                            travellingVector = new Vector3(0, 0, Input.GetAxisRaw("Mouse Y") * zoomSpeed);
                            Vector3 translationWorldSpace = transform.TransformDirection(travellingVector);
                        }
                        else
                        {
                            travellingVector = new Vector3(0, 0, Input.GetAxisRaw("Mouse Y") * distanceFromFocusPoint * 0.1f);
                        }

                        transform.Translate(travellingVector, Space.Self);
                    }

                    hasCameraMovedSinceFocus = true;

                    Defocus();
                    StopFocus();
                } //Rotation around with LControl + arrow 
                else if ((Mathf.Abs(leftRightAxis) > 0 || Mathf.Abs(upDownAxis) > 0) && forwardBackwardAxis == 0)
                {
                    translationDirection.x = leftRightAxis;
                    translationDirection.y = upDownAxis;
                    RotateAround();
                    hasCameraMovedSinceFocus = true;

                    Defocus();
                    StopFocus();
                }
            }
            //Rotation around with mouse wheel
            else if (Input.GetMouseButton(2))
            {
                isCameraUsed = true;

                translationDirection.x = -Input.GetAxisRaw("Mouse X");
                translationDirection.y = -Input.GetAxisRaw("Mouse Y");

                RotateAround();

                hasCameraMovedSinceFocus = true;

                Defocus();
                StopFocus();
            }
            else
            {
                isCameraUsed = false;
            }

            //Translation with Arrows or QD
            if ((Mathf.Abs(leftRightAxis) > 0 || Mathf.Abs(upDownAxis) > 0))
            {
                isCameraUsed = true;

                translationDirection.x = leftRightAxis;
                translationDirection.y = upDownAxis;
                Translate();

                Defocus();
                StopFocus();
            }

            if (!SelectionController.isPreselectionCurrentlyPerformed)
            {
                //ZOOM with mouse wheel
                if (Mathf.Abs(Input.GetAxis("Mouse ScrollWheel")) > 0)
                {
                    hasCameraMovedSinceFocus = true;
                    if (cam.orthographic)
                    {
                        float travelling = Mathf.Sign(Input.GetAxis("Mouse ScrollWheel")) * cam.orthographicSize * 0.1f;
                        cam.orthographicSize -= travelling;
                        cam.orthographicSize = Mathf.Clamp(cam.orthographicSize, 0.1f, 1000);
                        gizmoCam.orthographicSize = cam.orthographicSize;
                    }
                    else
                    {
                        float travelling = Mathf.Sign(Input.GetAxis("Mouse ScrollWheel")) * distanceFromFocusPoint * Time.deltaTime * zoomWheelSpeed;

                        transform.Translate(0, 0, travelling, Space.Self);
                    }

                    Defocus();
                    StopFocus();
                }
                else if (Mathf.Abs(forwardBackwardAxis) > 0)
                {
                    transform.Translate(0, 0, 3 * forwardBackwardAxis * translationSpeed * Time.deltaTime, Space.Self); //Travelling Forward or Backward with ZS (Azerty)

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
            translationDirection *= Time.deltaTime * translationSpeed * Mathf.Sqrt(distanceFromFocusPoint);

            transform.Translate(translationDirection);
            Vector3 translationWorldSpace = transform.TransformDirection(translationDirection);
            focusPoint.Translate(translationWorldSpace, Space.World);
            isFocusActive = false;
        }

        /// <summary>
        /// Rotates around the focus point.
        /// </summary>
        private void RotateAround()
        {
            ReturnToPerspective();

            transform.RotateAround(focusPoint.position, Vector3.up, Input.GetAxisRaw("Mouse X") * rotationAroundSpeed);
            transform.RotateAround(focusPoint.position, transform.right, -Input.GetAxisRaw("Mouse Y") * rotationAroundSpeed);
        }

        private void FPSRotation(float xAxis, float yAxis)
        {
            isCameraUsed = true;

            float distanceBeforeRotation = Vector3.Distance(transform.position, focusPoint.position);

            ReturnToPerspective();

            transform.Rotate(-lookSpeedV * yAxis, 0, 0);
            transform.Rotate(0, lookSpeedV * xAxis, 0, Space.World);

            focusPoint.position = transform.position + transform.forward * distanceBeforeRotation;

            Defocus();
        }

        private void ReturnToPerspective(bool unselectButtons = true)
        {
            if (isAligningToViewPerformed && unselectButtons)
            {
                AlignToView(false);
            }

            if (cam.orthographic == true)
            {
                gizmoCam.orthographic = false;
                cam.orthographic = false;
            }

            if (unselectButtons)
                UIManager.Instance.UnSelectAllViewButtons();

            if (UIManager.Instance.IsGridShown())
                grid.SetActive(true);
        }
        #endregion

        #region Camera adjustment to fit the viewport's size

        private float distanceToAdjustView = 0.0f;
        /// <summary>
        /// Moves the camera to have the focus point aligned with the screen position. Can be used when a window is resized for instance.
        /// </summary>
        public void AdjustView(Vector2 screenPosition)
        {
            if (distanceToAdjustView == 0.0f)
                distanceToAdjustView = Vector3.Distance(transform.position, focusPoint.position);

            Ray ray = cam.ScreenPointToRay(screenPosition);

            Vector3 newPos = ray.GetPoint(distanceToAdjustView);
            Vector3 delta = newPos - focusPoint.position;
            transform.position -= delta;
        }

        public void ResetAjustingView()
        {
            distanceToAdjustView = 0.0f;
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

            if (!isFocusActive)
            {
                ComputeFocusPoint();
            }
            else if (isFocusActive && !hasCameraMovedSinceFocus)
            {
                transform.position = positionBeforeFocus;
                transform.rotation = rotationBeforeFocus;
                Defocus();
            }
            else if (isFocusActive && hasCameraMovedSinceFocus)
            {
                ComputeFocusPoint();
            }
        }

        private void ComputeFocusPoint()
        {
            isFocusActive = true;
            isFocusCurrentlyPerformed = true;
            hasCameraMovedSinceFocus = false;

            //Update UI
            focusButton.AddToClassList("previewHeaderSelectedBtn");
            focusButton.style.color = new StyleColor(Color.white);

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
            distanceToSeeObject = 1.75f * (maxSize * .5f) / (Mathf.Tan(cam.fieldOfView * Mathf.Deg2Rad * 0.5f));

            if (ComponentGizmo.IsEnabled)
            {
                focusPoint.position = ComponentGizmo.Position;
            } else
            {
                focusPoint.position = totalBounds.center;
            }

            positionBeforeFocus = transform.position;
            rotationBeforeFocus = transform.rotation;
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
            if (isFocusCurrentlyPerformed)
            {
                Vector3 targetPosition = focusPoint.position - transform.forward * distanceToSeeObject;
                var smoothPosition = Vector3.Lerp(transform.position, targetPosition, Time.deltaTime * focusSpeed);
                var targetRotation = Quaternion.LookRotation(focusPoint.transform.position - targetPosition);
                var smoothTargetRotation = Quaternion.Lerp(transform.rotation, targetRotation, Time.deltaTime * focusSpeed);

                transform.position = smoothPosition;

                if (!cam.orthographic)
                {
                    transform.rotation = smoothTargetRotation;
                }
                else
                {
                    float smoothOrtographicSize = Mathf.Lerp(cam.orthographicSize, distanceToSeeObject, 1);
                    cam.orthographicSize = smoothOrtographicSize;
                }

                if ((Vector3.Distance(transform.position, targetPosition) < 0.001f) && (Quaternion.Angle(transform.rotation, targetRotation) < 1f))
                {
                    StopFocus();
                }
            }
        }

        public void StopFocus()
        {
            if (isFocusCurrentlyPerformed)
            {
                focusButton.RemoveFromClassList("previewHeaderSelectedBtn");
                isFocusCurrentlyPerformed = false;
            }
        }

        public void Defocus()
        {
            isFocusActive = false;
            if (SketchAPI.CurrentItemsSelected.Count == 0)
            {
                focusButton.style.color = new Color(0.5f, 0.5f, 0.5f);
            }
        }

        public void WandToAligneToView(CameraView view)
        {
            isAligningToViewPerformed = true;

            ReturnToPerspective(false);

            float distanceToFocusPoint = Vector3.Distance(transform.position, focusPoint.position);

            switch (view)
            {
                case CameraView.Front:
                    positionToBeAligned = focusPoint.position - Vector3.forward * distanceToFocusPoint;
                    upwardToBeAligned = Vector3.up;
                    grid.SetActive(false);
                    break;
                case CameraView.Back:
                    positionToBeAligned = focusPoint.position + Vector3.forward * distanceToFocusPoint;
                    upwardToBeAligned = Vector3.up;
                    grid.SetActive(false);
                    break;
                case CameraView.Right:
                    positionToBeAligned = focusPoint.position + Vector3.right * distanceToFocusPoint;
                    upwardToBeAligned = Vector3.up;
                    grid.SetActive(false);
                    break;
                case CameraView.Left:
                    positionToBeAligned = focusPoint.position - Vector3.right * distanceToFocusPoint;
                    upwardToBeAligned = Vector3.up;
                    grid.SetActive(false);
                    break;
                case CameraView.Top:
                    positionToBeAligned = focusPoint.position + Vector3.up * distanceToFocusPoint;
                    upwardToBeAligned = Vector3.forward;
                    break;
                case CameraView.Bottom:
                    positionToBeAligned = focusPoint.position - Vector3.up * distanceToFocusPoint;
                    upwardToBeAligned = Vector3.forward;
                    break;
                default:
                    break;
            }
        }

        private void AlignToView(bool smooth = true)
        {
            if (isAligningToViewPerformed)
            {
                
                Vector3 smoothPosition = smooth ? Vector3.Lerp(transform.position, positionToBeAligned, Time.deltaTime * focusSpeed) : positionToBeAligned;
                
                transform.position = smoothPosition;
                transform.LookAt(focusPoint.position, upwardToBeAligned);

                cam.orthographic = true;
                gizmoCam.orthographic = true;

                if (Vector3.Distance(transform.position, positionToBeAligned) < .1)
                {
                    isAligningToViewPerformed = false;

                    transform.position = positionToBeAligned;
                    transform.LookAt(focusPoint.position, upwardToBeAligned);
                }
            }
        }

        #endregion
    }
}