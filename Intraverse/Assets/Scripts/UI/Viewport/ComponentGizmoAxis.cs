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
        public ComponentGizmoEvent onGizmoAxisSelected = new();

        /// <summary>
        /// Raised when a user stops using this axis.
        /// </summary>
        public ComponentGizmoEvent onGizmoAxisUnselected = new();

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
            Debug.Assert(this.axisRenderer != null);
            Debug.Assert(this.material != null);
            Debug.Assert(this.hoverMaterial != null);
            Debug.Assert(this.axisRenderer != null);
            this.originalScale = this.transform.localScale;
        }

        /// <summary>
        /// Change the color and the status of a gizmo to show the user it is hovered.
        /// </summary>
        public void Hover(Vector3 mousePosition3D)
        {
            this.mousePosition3D = mousePosition3D;
            this.axisRenderer.material = this.hoverMaterial;
            if (this.axisType == AxisType.Translate)
            {
                switch (this.axis)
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

            this.isHovered = true;
        }

        public void OnHoverExit()
        {
            this.isHovered = false;

            if (!this.isSelected)
            {
                this.axisRenderer.material = this.material;
                GizmoDrawer.SetHovered(Vector3.zero);
            }
        }

        /// <summary>
        /// Set up the modification at the beginning of the gizmo use.
        /// </summary>
        private void Select()
        {
            if (!this.isSelected)
                this.onGizmoAxisSelected?.Invoke(this.axis, this.axisType);

            this.isSelected = true;

            switch (this.axisType)
            {
                case AxisType.Translate:
                    InitTranslation();
                    break;
                case AxisType.Rotate:
                    switch (this.axis)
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
                    this.start = Input.mousePosition;
                    break;
                default:
                    break;
            }

            this.gizmo.isGizmoCurrentlyUsed = true;
        }

        private void InitTranslation()
        {
            this.startPos3D = this.transform.position + this.transform.up * Vector3.Dot(this.transform.up, this.mousePosition3D - this.transform.position);
            this.offset = this.transform.up * Vector3.Dot(this.gizmo.position - this.startPos3D, this.transform.up);

            float dotProduct;
            switch (this.axis)
            {
                case Axis.X:
                    dotProduct = Mathf.Abs(Vector3.Dot(this.gizmo.cam.transform.up, this.transform.right));
                    if (dotProduct < .9f)
                    {
                        this.projectionPlane = new Plane(this.transform.right, this.transform.position);
                    }
                    else
                    {
                        this.projectionPlane = new Plane(this.transform.forward, this.transform.position);
                    }

                    break;
                case Axis.Y:
                    dotProduct = Mathf.Abs(Vector3.Dot(this.gizmo.cam.transform.forward, this.transform.forward));
                    if (dotProduct > .5f)
                    {
                        this.projectionPlane = new Plane(this.transform.forward, this.transform.position);
                    }
                    else
                    {
                        this.projectionPlane = new Plane(this.transform.right, this.transform.position);
                    }

                    break;
                case Axis.Z:
                    dotProduct = Mathf.Abs(Vector3.Dot(this.gizmo.cam.transform.up, this.transform.forward));
                    if (dotProduct < .9f)
                    {
                        this.projectionPlane = new Plane(this.transform.forward, this.transform.position);
                    }
                    else
                    {
                        this.projectionPlane = new Plane(this.transform.right, this.transform.position);
                    }

                    break;
                default:
                    break;
            }
        }

        public void UnSelect()
        {
            if (this.isSelected)
                this.onGizmoAxisUnselected?.Invoke(this.axis, this.axisType);

            this.isSelected = false;
            this.hasStartedUsingGizmo = false;

            this.gizmo.isGizmoCurrentlyUsed = false;
            this.gizmo.isRotationPerformed = false;

            this.axisRenderer.material = this.material;

            if (this.axisType == AxisType.Rotate)
            {
                GizmoDrawer.SetRotatingAxis(Vector3.zero);

                this.gizmo.localZFrame.rotation = this.gizmo.rotation;
                this.gizmo.localXFrame.rotation = this.gizmo.rotation;
                this.gizmo.localYFrame.rotation = this.gizmo.rotation;
            }

            this.transform.localScale = this.originalScale;
        }

        /// <summary>
        /// Makes sur that all status are reset when the gizmo is disabled.
        /// </summary>
        public void Reset()
        {
            this.isHovered = false;
            UnSelect();
        }

        /// <summary>
        /// Computes a delta for every use of the gizmo. The methode used depends on the axisType;
        /// </summary>
        private void LateUpdate()
        {
            if (this.isHovered)
                if (Input.GetMouseButtonDown(0))
                    Select();

            if (Input.GetMouseButtonUp(0))
                UnSelect();

            if (this.isSelected)
            {
                Ray ray = this.gizmo.cam.ScreenPointToRay(Input.mousePosition);

                if (Input.GetAxis("Mouse X") != 0 || Input.GetAxis("Mouse Y") != 0)
                    this.hasStartedUsingGizmo = true;

                if (!this.hasStartedUsingGizmo)
                    return;

                if (this.axisType == AxisType.Translate)
                {
                    if (this.projectionPlane.Raycast(ray, out float enter))
                    {
                        Vector3 pos = (this.startPos3D + this.transform.up * Vector3.Dot(this.transform.up, ray.GetPoint(enter) - this.startPos3D));
                        Vector3 delta = pos - this.startPos3D;
                        this.startPos3D = pos;

                        this.gizmo.AddTranslationDelta(delta);

                        CameraMovement.Instance.Defocus();
                    }
                }
                else if (this.axisType == AxisType.Rotate)
                {
                    var plane = new Plane(this.transform.forward, this.gizmo.position);
                    if (plane.Raycast(ray, out float d))
                    {
                        Vector3 hitPoint = ray.GetPoint(d);
                        Vector3 vector = hitPoint - this.gizmo.position;
                        float angle = Vector3.SignedAngle(this.transform.up, vector, -this.transform.forward);
                        PerformRotation(angle);

                        Debug.DrawRay(this.transform.position, this.transform.up * 10, Color.green, 10);
                    }
                }
                else
                {
                    Vector2 delta = (Vector2)Input.mousePosition - this.start;
                    this.start = Input.mousePosition;
                    float deltaMagnitude;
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
            this.gizmo.isRotationPerformed = true;
            switch (this.axis)
            {
                case Axis.X:
                    if (!Snap(delta, Axis.X))
                    {
                        this.isTargetDirectionComputed = false;

                        //gizmo.axis.transform.Rotate(0, delta, 0, Space.World);
                        GizmoDrawer.Rotate(0, delta, 0);

                        this.gizmo.AddRotationDelta(new Vector3(0, delta, 0));
                        this.gizmo.localZFrame.rotation = this.gizmo.rotation;
                        this.gizmo.localYFrame.rotation = this.gizmo.rotation;
                    }

                    break;
                case Axis.Y:
                    if (!Snap(delta, Axis.Y))
                    {
                        this.isTargetDirectionComputed = false;

                        //gizmo.axis.transform.Rotate(0, 0, -delta, Space.World);
                        GizmoDrawer.Rotate(0, 0, -delta);

                        this.gizmo.AddRotationDelta(new Vector3(0, 0, -delta));
                        this.gizmo.localZFrame.rotation = this.gizmo.rotation;
                        this.gizmo.localXFrame.rotation = this.gizmo.rotation;
                    }

                    break;
                case Axis.Z:
                    if (!Snap(delta, Axis.Z))
                    {
                        this.isTargetDirectionComputed = false;

                        //gizmo.axis.transform.Rotate(delta, 0, 0, Space.World);
                        GizmoDrawer.Rotate(delta, 0, 0);

                        this.gizmo.AddRotationDelta(new Vector3(delta, 0, 0));
                        this.gizmo.localXFrame.rotation = this.gizmo.rotation;
                        this.gizmo.localYFrame.rotation = this.gizmo.rotation;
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
                    float deltaAngleX = Vector3.Angle(this.transform.up, NearestLocalAxis(this.transform.up, this.gizmo.localXFrame));
                    if ((deltaAngleX < this.gizmo.deltaSnapAngle) && (Mathf.Abs(delta) < this.gizmo.deltaSnapMouse))
                    {
                        if (!this.isTargetDirectionComputed)
                        {
                            this.targetDirection = NearestLocalAxis(-this.transform.right, this.gizmo.localXFrame);
                            Vector3 upwardDirection = this.gizmo.localXFrame.up;

                            this.gizmo.rotation = Quaternion.LookRotation(this.targetDirection, upwardDirection);
                            this.isTargetDirectionComputed = true;
                        }

                        snapPerformed = true;
                    }

                    break;
                case Axis.Y:
                    float deltaAngleY = Vector3.Angle(this.transform.up, NearestLocalAxis(this.transform.up, this.gizmo.localYFrame));
                    if ((deltaAngleY < this.gizmo.deltaSnapAngle) && (Mathf.Abs(delta) < this.gizmo.deltaSnapMouse))
                    {
                        if (!this.isTargetDirectionComputed)
                        {
                            this.targetDirection = NearestLocalAxis(this.transform.up, this.gizmo.localYFrame);
                            this.gizmo.rotation = Quaternion.LookRotation(this.transform.forward, this.targetDirection);
                            this.isTargetDirectionComputed = true;
                        }

                        snapPerformed = true;
                    }

                    break;
                case Axis.Z:
                    float deltaAngleZ = Vector3.Angle(this.transform.up, NearestLocalAxis(this.transform.up, this.gizmo.localZFrame));
                    if ((deltaAngleZ < this.gizmo.deltaSnapAngle) && (Mathf.Abs(delta) < this.gizmo.deltaSnapMouse))
                    {
                        if (!this.isTargetDirectionComputed)
                        {
                            this.targetDirection = NearestLocalAxis(this.transform.up, this.gizmo.localZFrame);
                            this.upwardDirection = Vector3.Cross(this.targetDirection, -this.transform.forward);

                            this.gizmo.rotation = Quaternion.LookRotation(this.targetDirection, this.upwardDirection);

                            this.isTargetDirectionComputed = true;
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
            float scaleFactor = delta * this.gizmo.scaleSpeed * Time.deltaTime * 0.01f;
            this.transform.localScale += new Vector3(scaleFactor, scaleFactor, scaleFactor) * 0.05f;
            this.gizmo.scale = new Vector3(scaleFactor, scaleFactor, scaleFactor);
        }

        #endregion
    }
}