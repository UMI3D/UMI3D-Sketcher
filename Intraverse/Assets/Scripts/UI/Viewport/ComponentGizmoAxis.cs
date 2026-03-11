using UnityEngine;

namespace DigitalTwinMaker.Viewport
{
    /// <summary>
    /// This class represents a gizmo which performs either  a translation, a rotation (1axis) or a scale (3axis). 
    /// </summary>
    public class ComponentGizmoAxis : MonoBehaviour
    {
        #region Fields

        [SerializeField] private ComponentGizmo gizmo;
        [SerializeField] private Axis axis;

        [SerializeField] private AxisType axisType;

        [SerializeField] private MeshRenderer axisRenderer;
        [SerializeField] private Material material;
        [SerializeField] private Material hoverMaterial;

        [SerializeField] private GameObject[] othersAxis;

        /// <summary>
        /// Raised when a user starts using this axis.
        /// </summary>
        public ComponentGizmoEvent onGizmoAxisSelected = new ComponentGizmoEvent();

        /// <summary>
        /// Raised when a user stops using this axis.
        /// </summary>
        public  ComponentGizmoEvent onGizmoAxisUnselected = new ComponentGizmoEvent();

        //Status
        private bool isHovered = false;
        private bool isSelected = false;
        private bool hasStartedUsingGizmo = false;

        //  ---- SCALE ----
        private Vector2 start;
        private Vector3 originalScale;

        //  ---- TRANSLATION ----
        // The 3d position of the mouse cursor when the axis is hovered.
        private Vector3 mousePosition3D;

        // The 3d position (projected along the axis) of the mouse cursor when the axis was selected.
        private Vector3 startPos3D;

        // The offset between the center of the gizmo and the startPos3D.
        private Vector3 offset;

        //The plane used to project the 3d psoition of the cursor when a translation is performed.
        private Plane projectionPlane;

        // ---- ROTATION ----
        private Vector3 targetDirection;
        private Vector3 upwardDirection;
        private bool isTargetDirectionComputed = false;

        #endregion

        #region Methods

        private void Start()
        {
            Debug.Assert(axisRenderer != null);
            Debug.Assert(material != null);
            Debug.Assert(hoverMaterial != null);
            Debug.Assert(axisRenderer != null);
            originalScale = transform.localScale;
        }

        /// <summary>
        /// Change the color and the status of a gizmo to show the user it is hovered.
        /// </summary>
        public void Hover(Vector3 mousePosition3D)
        {
            this.mousePosition3D = mousePosition3D;
            axisRenderer.material = hoverMaterial;
            if (axisType == AxisType.Translate)
            {
                switch (axis)
                {
                    case Axis.X:
                        GizmoDrawer.SetHovered(new Vector3(1, 0, 0));
                        break;
                    case Axis.Y:
                        GizmoDrawer.SetHovered(new Vector3(0, 1, 0));
                        break;
                    case Axis.Z:
                        GizmoDrawer.SetHovered(new Vector3(0, 0, 1));
                        break;
                    default:
                        break;
                }
            }
            isHovered = true;
        }

        public void OnHoverExit()
        {
            isHovered = false;

            if (!isSelected)
            {
                axisRenderer.material = material;
                GizmoDrawer.SetHovered(Vector3.zero);
            }
        }

        /// <summary>
        /// Set up the modification at the beginning of the gizmo use.
        /// </summary>
        private void Select()
        {
            if (!isSelected)
                onGizmoAxisSelected?.Invoke(axis, axisType);

            isSelected = true;

            switch (axisType)
            {
                case AxisType.Translate:
                    InitTranslation();
                    break;
                case AxisType.Rotate:
                    switch (axis)
                    {
                        case Axis.X:
                            GizmoDrawer.SetRotatingAxis(new Vector3(0, 1, 0));
                            break;
                        case Axis.Y:
                            GizmoDrawer.SetRotatingAxis(new Vector3(0, 0, 1));
                            break;
                        case Axis.Z:
                            GizmoDrawer.SetRotatingAxis(new Vector3(1, 0, 0));
                            break;
                        default:
                            break;
                    }

                    break;
                case AxisType.Scale:
                    start = Input.mousePosition;
                    break;
                default:
                    break;
            }

            gizmo.isGizmoCurrentlyUsed = true;
        }

        private void InitTranslation()
        {
            startPos3D = transform.position + transform.up * Vector3.Dot(transform.up, mousePosition3D - transform.position);
            offset = transform.up * Vector3.Dot(gizmo.position - startPos3D, transform.up);

            float dotProduct;
            switch (axis)
            {
                case Axis.X:
                    dotProduct = Mathf.Abs(Vector3.Dot(gizmo.cam.transform.up, transform.right));
                    if (dotProduct < .9f)
                    {
                        projectionPlane = new Plane(transform.right, transform.position);
                    }
                    else
                    {
                        projectionPlane = new Plane(transform.forward, transform.position);
                    }
                    break;
                case Axis.Y:
                    dotProduct = Mathf.Abs(Vector3.Dot(gizmo.cam.transform.forward, transform.forward));
                    if (dotProduct > .5f)
                    {
                        projectionPlane = new Plane(transform.forward, transform.position);
                    }
                    else
                    {
                        projectionPlane = new Plane(transform.right, transform.position);
                    }
                    break;
                case Axis.Z:
                    dotProduct = Mathf.Abs(Vector3.Dot(gizmo.cam.transform.up, transform.forward));
                    if (dotProduct < .9f)
                    {
                        projectionPlane = new Plane(transform.forward, transform.position);
                    }
                    else
                    {
                        projectionPlane = new Plane(transform.right, transform.position);
                    }
                    break;
                default:
                    break;
            }
        }

        public void UnSelect()
        {
            if (isSelected)
                onGizmoAxisUnselected?.Invoke(axis, axisType);

            isSelected = false;
            hasStartedUsingGizmo = false;

            gizmo.isGizmoCurrentlyUsed = false;
            gizmo.isRotationPerformed = false;

            axisRenderer.material = material;

            if (axisType == AxisType.Rotate)
            {
                GizmoDrawer.SetRotatingAxis(Vector3.zero);

                gizmo.localZFrame.rotation = gizmo.rotation;
                gizmo.localXFrame.rotation = gizmo.rotation;
                gizmo.localYFrame.rotation = gizmo.rotation;
            }

            this.transform.localScale = originalScale;
        }

        /// <summary>
        /// Makes sur that all status are reset when the gizmo is disabled.
        /// </summary>
        public void Reset()
        {
            isHovered = false;
            UnSelect();
        }


        /// <summary>
        /// Computes a delta for every use of the gizmo. The methode used depends on the axisType;
        /// </summary>
        private void LateUpdate()
        {
            if (isHovered)
                if (Input.GetMouseButtonDown(0))
                    Select();

            if (Input.GetMouseButtonUp(0))
                UnSelect();

            if (isSelected)
            {
                Ray ray = gizmo.cam.ScreenPointToRay(Input.mousePosition);

                if (Input.GetAxis("Mouse X") != 0 || Input.GetAxis("Mouse Y") != 0)
                    hasStartedUsingGizmo = true;

                if (!hasStartedUsingGizmo)
                    return;


                if (axisType == AxisType.Translate)
                {
                    if (projectionPlane.Raycast(ray, out float enter))
                    {
                        Vector3 pos = (startPos3D + transform.up * Vector3.Dot(transform.up, ray.GetPoint(enter) - startPos3D));
                        Vector3 delta = pos - startPos3D;
                        startPos3D = pos;

                        gizmo.AddTranslationDelta(delta);

                        CameraMovement.Instance.Defocus();
                    }
                }
                else if (axisType == AxisType.Rotate)
                {
                    var plane = new Plane(transform.forward, gizmo.position);
                    if (plane.Raycast(ray, out float d))
                    {
                        Vector3 hitPoint = ray.GetPoint(d);
                        Vector3 vector = hitPoint - gizmo.position;
                        float angle = Vector3.SignedAngle(transform.up, vector, -transform.forward);
                        PerformRotation(angle);

                        Debug.DrawRay(transform.position, transform.up * 10, Color.green, 10);
                    }
                }
                else
                {
                    Vector2 delta = (Vector2)Input.mousePosition - start;
                    start = Input.mousePosition;
                    float deltaMagnitude = 0.0f;
                    if (Mathf.Abs(delta.x) > Mathf.Abs(delta.y))
                    {
                        deltaMagnitude = delta.x;
                    }
                    else
                    {
                        deltaMagnitude = delta.y;
                    }
                    PerformScale(deltaMagnitude);
                }
            }

        }

        /// <summary>
        /// Returns the neareast axis for a vector in localFrame space.
        /// </summary>
        /// <param name="vector"></param>
        /// <param name="localFrame"></param>
        /// <returns></returns>
        private Vector3 NearestLocalAxis(Vector3 vector, Transform localFrame)
        {
            var v = new Vector3(Vector3.Dot(vector, localFrame.right), Vector3.Dot(vector, localFrame.up), Vector3.Dot(vector, localFrame.forward));

            if (Mathf.Abs(v.x) < Mathf.Abs(v.y))
            {
                if (Mathf.Abs(v.y) < Mathf.Abs(v.z))
                    if (Vector3.Dot(vector, localFrame.forward) >= 0)
                        return localFrame.forward;
                    else
                        return -localFrame.forward;
                else
                    if (Vector3.Dot(vector, localFrame.up) >= 0)
                    return localFrame.up;
                else
                    return -localFrame.up;
            }
            else
            {
                if (Mathf.Abs(v.x) < Mathf.Abs(v.z))
                    if (Vector3.Dot(vector, localFrame.forward) >= 0)
                        return localFrame.forward;
                    else
                        return -localFrame.forward;
                else
                    if (Vector3.Dot(vector, localFrame.right) >= 0)
                    return localFrame.right;
                else
                    return -localFrame.right;
            }
        }

        /// <summary>
        /// Returns the neareast axis for a vector in flobal space.
        /// </summary>
        /// <param name="vector"></param>
        /// <returns></returns>
        private Vector3 NearestWorldAxis(Vector3 vector)
        {
            if (Mathf.Abs(vector.x) < Mathf.Abs(vector.y))
            {
                vector.x = 0;
                if (Mathf.Abs(vector.y) < Mathf.Abs(vector.z))
                    vector.y = 0;
                else
                    vector.z = 0;
            }
            else
            {
                vector.y = 0;
                if (Mathf.Abs(vector.x) < Mathf.Abs(vector.z))
                    vector.x = 0;
                else
                    vector.z = 0;
            }
            return vector;
        }

        /// <summary>
        /// Performs a rotation toward local axis and applies a snap if transform.up is close its nearest local axis.
        /// </summary>
        /// <param name="delta"></param>
        private void PerformRotation(float delta)
        {
            gizmo.isRotationPerformed = true;
            switch (axis)
            {
                case Axis.X:
                    if (!Snap(delta, Axis.X))
                    {
                        isTargetDirectionComputed = false;

                        //gizmo.axis.transform.Rotate(0, delta, 0, Space.World);
                        GizmoDrawer.Rotate(0, delta, 0);

                        gizmo.AddRotationDelta(new Vector3(0, delta, 0));
                        gizmo.localZFrame.rotation = gizmo.rotation;
                        gizmo.localYFrame.rotation = gizmo.rotation;
                    }
                    break;
                case Axis.Y:
                    if (!Snap(delta, Axis.Y))
                    {
                        isTargetDirectionComputed = false;


                        //gizmo.axis.transform.Rotate(0, 0, -delta, Space.World);
                        GizmoDrawer.Rotate(0, 0, -delta);

                        gizmo.AddRotationDelta(new Vector3(0, 0, -delta));
                        gizmo.localZFrame.rotation = gizmo.rotation;
                        gizmo.localXFrame.rotation = gizmo.rotation;
                    }
                    break;
                case Axis.Z:
                    if (!Snap(delta, Axis.Z))
                    {
                        isTargetDirectionComputed = false;

                        //gizmo.axis.transform.Rotate(delta, 0, 0, Space.World);
                        GizmoDrawer.Rotate(delta, 0, 0);

                        gizmo.AddRotationDelta(new Vector3(delta, 0, 0));
                        gizmo.localXFrame.rotation = gizmo.rotation;
                        gizmo.localYFrame.rotation = gizmo.rotation;
                    }
                    break;
                default:
                    break;
            }
        }

        /// <summary>
        /// Snaps rotation. Returns true if a snap was performed.
        /// </summary>
        /// <returns></returns>
        private bool Snap(float delta, Axis axis)
        {
            bool snapPerformed = false;

            switch (axis)
            {
                case Axis.X:
                    float deltaAngleX = Vector3.Angle(transform.up, NearestLocalAxis(transform.up, gizmo.localXFrame));
                    if ((deltaAngleX < gizmo.deltaSnapAngle) && (Mathf.Abs(delta) < gizmo.deltaSnapMouse))
                    {
                        if (!isTargetDirectionComputed)
                        {
                            targetDirection = NearestLocalAxis(-transform.right, gizmo.localXFrame);
                            Vector3 upwardDirection = gizmo.localXFrame.up;

                            gizmo.rotation = Quaternion.LookRotation(targetDirection, upwardDirection);
                            isTargetDirectionComputed = true;
                        }
                        snapPerformed = true;
                    }
                    break;
                case Axis.Y:
                    float deltaAngleY = Vector3.Angle(transform.up, NearestLocalAxis(transform.up, gizmo.localYFrame));
                    if ((deltaAngleY < gizmo.deltaSnapAngle) && (Mathf.Abs(delta) < gizmo.deltaSnapMouse))
                    {
                        if (!isTargetDirectionComputed)
                        {
                            targetDirection = NearestLocalAxis(transform.up, gizmo.localYFrame);
                            gizmo.rotation = Quaternion.LookRotation(transform.forward, targetDirection);
                            isTargetDirectionComputed = true;
                        }
                        snapPerformed = true;
                    }
                    break;
                case Axis.Z:
                    float deltaAngleZ = Vector3.Angle(transform.up, NearestLocalAxis(transform.up, gizmo.localZFrame));
                    if ((deltaAngleZ < gizmo.deltaSnapAngle) && (Mathf.Abs(delta) < gizmo.deltaSnapMouse))
                    {
                        if (!isTargetDirectionComputed)
                        {
                            targetDirection = NearestLocalAxis(transform.up, gizmo.localZFrame);
                            upwardDirection = Vector3.Cross(targetDirection, -transform.forward);

                            gizmo.rotation = Quaternion.LookRotation(targetDirection, upwardDirection);

                            isTargetDirectionComputed = true;
                        }
                        snapPerformed = true;
                    }
                    break;
                default:
                    break;
            }

            return snapPerformed;
        }

        private void PerformScale(float delta)
        {
            float scaleFactor = delta * gizmo.scaleSpeed * Time.deltaTime * 0.01f;
            this.transform.localScale += new Vector3(scaleFactor, scaleFactor, scaleFactor) * 0.05f;
            gizmo.scale = new Vector3(scaleFactor, scaleFactor, scaleFactor);
        }

        #endregion
    }
}