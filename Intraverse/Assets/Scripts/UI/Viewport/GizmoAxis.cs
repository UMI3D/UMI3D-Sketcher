using DigitalTwinMaker.UI;
using System.Linq;
using UnityEngine;

namespace DigitalTwinMaker.Viewport
{
    public enum Axis { X, Y, Z, XYZ };
    public enum AxisType { Translate, Rotate, Scale }

    /// <summary>
    /// This class represents a gizmo which performs either  a translation, a rotation (1axis) or a scale (3axis). 
    /// </summary>
    public class GizmoAxis : MonoBehaviour
    {
        [SerializeField] private Axis axis = Axis.XYZ;

        [SerializeField] private AxisType axisType;

        [SerializeField] private MeshRenderer axisRenderer;
        [SerializeField] private Material material;
        [SerializeField] private Material hoverMaterial;

        [SerializeField] private GameObject[] othersAxis;

        //Status
        private bool isHovered = false;
        private bool isSelected = false;
        private bool hasStartedUsingGizmo = false;
        private bool firstSendToAPI = false;

        //  ---- SCALE ----
        private Vector2 start;
        private Vector3 originalScale;
        private Transform baseTransform;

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
        private Vector3 objectBarycentre;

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
            if (isSelected)
                return;

            isSelected = true;
            firstSendToAPI = true;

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
                    if (GizmoManager.Instance.mode == GizmoMode.Global)
                    {
                        //1.Disable other rotation gizmos
                        foreach (GameObject obj in othersAxis)
                            obj.SetActive(false);

                        //2 Disable other Arrow
                        switch (axis)
                        {
                            case Axis.X:
                                GizmoDrawer.SetDOF(new Vector3(1, 0, 0));
                                break;
                            case Axis.Y:
                                GizmoDrawer.SetDOF(new Vector3(0, 1, 0));
                                break;
                            case Axis.Z:
                                GizmoDrawer.SetDOF(new Vector3(0, 0, 1));
                                break;
                            default:
                                break;
                        }
                    }

                    break;
                case AxisType.Scale:
                    start = Input.mousePosition;
                    baseTransform = SketchAPI.CurrentItemsSelected.OrderBy(panel => panel.transform.localScale.magnitude).Last().transform;
                    break;
                default:
                    break;
            }

            GizmoManager.Instance.isGizmoCurrentlyUsed = true;
        }

        private void InitTranslation()
        {
            startPos3D = transform.position + transform.up * Vector3.Dot(transform.up, mousePosition3D - transform.position);
            offset = transform.up * Vector3.Dot(GizmoManager.Instance.gizmoPosition - startPos3D, transform.up);

            float dotProduct;
            switch (axis)
            {
                case Axis.X:
                    dotProduct = Mathf.Abs(Vector3.Dot(GizmoManager.Instance.cam.transform.up, transform.right));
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
                    dotProduct = Mathf.Abs(Vector3.Dot(GizmoManager.Instance.cam.transform.forward, transform.forward));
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
                    dotProduct = Mathf.Abs(Vector3.Dot(GizmoManager.Instance.cam.transform.up, transform.forward));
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

        private void UnSelect()
        {
            if (!isSelected)
                return;

            isSelected = false;
            hasStartedUsingGizmo = false;

            GizmoManager.Instance.isGizmoCurrentlyUsed = false;
            GizmoManager.Instance.isRotationPerformed = false;

            axisRenderer.material = material;

            if (axisType == AxisType.Rotate)
            {
                GizmoDrawer.SetRotatingAxis(Vector3.zero);
                if (GizmoManager.Instance.mode == GizmoMode.Local && SketchAPI.CurrentItemsSelected.Count > 0)
                {
                    GizmoManager.Instance.localZFrame.rotation = Quaternion.Euler(SketchAPI.CurrentItemsSelected[0].Rotation);
                    GizmoManager.Instance.localXFrame.rotation = Quaternion.Euler(SketchAPI.CurrentItemsSelected[0].Rotation);
                    GizmoManager.Instance.localYFrame.rotation = Quaternion.Euler(SketchAPI.CurrentItemsSelected[0].Rotation);
                }
                else if (GizmoManager.Instance.mode == GizmoMode.Global)
                    foreach (GameObject obj in othersAxis)
                        obj.SetActive(true);
            }

            this.transform.localScale = originalScale;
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
                Ray ray = GizmoManager.Instance.cam.ScreenPointToRay(Input.mousePosition);

                if ((Input.GetAxis("Mouse X") != 0 || Input.GetAxis("Mouse Y") != 0) && !hasStartedUsingGizmo)
                {
                    hasStartedUsingGizmo = true;
                    objectBarycentre = GizmoManager.Instance.GetCurrentSelectionCentre();
                }

                if (!hasStartedUsingGizmo)
                    return;


                if (axisType == AxisType.Translate)
                {
                    if (projectionPlane.Raycast(ray, out float enter))
                    {
                        Vector3 pos = (startPos3D + transform.up * Vector3.Dot(transform.up, ray.GetPoint(enter) - startPos3D));
                        Vector3 delta = pos - startPos3D;
                        startPos3D = pos;

                        //Call the SkethAPI
                        bool isGlobal = GizmoManager.Instance.mode == GizmoMode.Global;
                        SketchAPI.Move(delta, true, firstSendToAPI);
                        firstSendToAPI = false;


                        CameraMovement.Instance.Defocus();
                    }
                }
                else if (axisType == AxisType.Rotate)
                {
                    var plane = new Plane(transform.forward, GizmoManager.Instance.gizmoPosition);
                    if (plane.Raycast(ray, out float d))
                    {
                        Vector3 hitPoint = ray.GetPoint(d);
                        Vector3 vector = hitPoint - GizmoManager.Instance.gizmoPosition;
                        float angle = Vector3.SignedAngle(transform.up, vector, -transform.forward);
                        PerformRotation(angle);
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
            GizmoManager.Instance.isRotationPerformed = true;
            switch (axis)
            {
                case Axis.X:
                    if (!Snap(delta, Axis.X))
                    {
                        isTargetDirectionComputed = false;

                        if (GizmoManager.Instance.mode == GizmoMode.Global)
                        {
                            GizmoManager.Instance.axis.transform.Rotate(0, delta, 0, Space.World);
                            GizmoDrawer.Rotate(0, delta, 0);

                            SketchAPI.Rotate(new Vector3(0, delta, 0), objectBarycentre, true, firstSendToAPI);
                            firstSendToAPI = false;
                        }
                        else if (GizmoManager.Instance.mode == GizmoMode.Local)
                        {
                            SketchAPI.Rotate(new Vector3(0, delta, 0), objectBarycentre, false, firstSendToAPI);
                            firstSendToAPI = false;
                        }
                    }
                    if (GizmoManager.Instance.mode == GizmoMode.Local)
                    {
                        GizmoManager.Instance.localZFrame.rotation = Quaternion.Euler(SketchAPI.CurrentItemsSelected[0].Rotation);
                        GizmoManager.Instance.localYFrame.rotation = Quaternion.Euler(SketchAPI.CurrentItemsSelected[0].Rotation);
                    }
                    break;
                case Axis.Y:
                    if (!Snap(delta, Axis.Y))
                    {
                        isTargetDirectionComputed = false;

                        if (GizmoManager.Instance.mode == GizmoMode.Global)
                        {
                            GizmoManager.Instance.axis.transform.Rotate(0, 0, -delta, Space.World);
                            GizmoDrawer.Rotate(0, 0, -delta);

                            SketchAPI.Rotate(new Vector3(0, 0, -delta), objectBarycentre, true, firstSendToAPI);
                            firstSendToAPI = false;
                        }
                        else if (GizmoManager.Instance.mode == GizmoMode.Local)
                        {
                            SketchAPI.Rotate(new Vector3(0, 0, -delta), objectBarycentre, false, firstSendToAPI);
                            firstSendToAPI = false;
                        }
                    }
                    if (GizmoManager.Instance.mode == GizmoMode.Local)
                    {
                        GizmoManager.Instance.localZFrame.rotation = Quaternion.Euler(SketchAPI.CurrentItemsSelected[0].Rotation);
                        GizmoManager.Instance.localXFrame.rotation = Quaternion.Euler(SketchAPI.CurrentItemsSelected[0].Rotation);
                    }
                    break;
                case Axis.Z:
                    if (!Snap(delta, Axis.Z))
                    {
                        isTargetDirectionComputed = false;


                        if (GizmoManager.Instance.mode == GizmoMode.Global)
                        {
                            GizmoManager.Instance.axis.transform.Rotate(delta, 0, 0, Space.World);
                            GizmoDrawer.Rotate(delta, 0, 0);

                            SketchAPI.Rotate(new Vector3(delta, 0, 0), objectBarycentre, true, firstSendToAPI);
                            firstSendToAPI = false;
                        }
                        else
                        {
                            SketchAPI.Rotate(new Vector3(delta, 0, 0), objectBarycentre, false, firstSendToAPI);
                            firstSendToAPI = false;
                        }
                    }
                    if (GizmoManager.Instance.mode == GizmoMode.Local)
                    {
                        GizmoManager.Instance.localXFrame.rotation = Quaternion.Euler(SketchAPI.CurrentItemsSelected[0].Rotation);
                        GizmoManager.Instance.localYFrame.rotation = Quaternion.Euler(SketchAPI.CurrentItemsSelected[0].Rotation);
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

            if (GizmoManager.Instance.mode == GizmoMode.Global)
            {
                // Not implemented yet
            }
            else if (GizmoManager.Instance.mode == GizmoMode.Local)
            {

                switch (axis)
                {
                    case Axis.X:
                        float deltaAngleX = Vector3.Angle(transform.up, NearestLocalAxis(transform.up, GizmoManager.Instance.localXFrame));
                        if ((deltaAngleX < GizmoManager.Instance.deltaSnapAngle) && (Mathf.Abs(delta) < GizmoManager.Instance.deltaSnapMouse))
                        {
                            if (!isTargetDirectionComputed)
                            {
                                targetDirection = NearestLocalAxis(-transform.right, GizmoManager.Instance.localXFrame);
                                Vector3 upwardDirection = GizmoManager.Instance.localXFrame.up;

                                SketchAPI.SetRotation(Quaternion.LookRotation(targetDirection, upwardDirection).eulerAngles, firstSendToAPI);
                                if (GizmoManager.Instance.centerMode == GizmoCenterMode.Center)
                                    SketchAPI.Move(objectBarycentre - SketchAPI.CurrentItemsSelected[0].GetBounds(true).center, false, firstSendToAPI);

                                firstSendToAPI = false;
                                isTargetDirectionComputed = true;
                            }
                            snapPerformed = true;
                        }
                        break;
                    case Axis.Y:
                        float deltaAngleY = Vector3.Angle(transform.up, NearestLocalAxis(transform.up, GizmoManager.Instance.localYFrame));
                        if ((deltaAngleY < GizmoManager.Instance.deltaSnapAngle) && (Mathf.Abs(delta) < GizmoManager.Instance.deltaSnapMouse))
                        {
                            if (!isTargetDirectionComputed)
                            {
                                targetDirection = NearestLocalAxis(transform.up, GizmoManager.Instance.localYFrame);

                                SketchAPI.SetRotation(Quaternion.LookRotation(transform.forward, targetDirection).eulerAngles, firstSendToAPI);
                                if (GizmoManager.Instance.centerMode == GizmoCenterMode.Center)
                                    SketchAPI.Move(objectBarycentre - SketchAPI.CurrentItemsSelected[0].GetBounds(true).center, false, firstSendToAPI);

                                firstSendToAPI = false;
                                isTargetDirectionComputed = true;
                            }
                            snapPerformed = true;
                        }
                        break;
                    case Axis.Z:
                        float deltaAngleZ = Vector3.Angle(transform.up, NearestLocalAxis(transform.up, GizmoManager.Instance.localZFrame));
                        if ((deltaAngleZ < GizmoManager.Instance.deltaSnapAngle) && (Mathf.Abs(delta) < GizmoManager.Instance.deltaSnapMouse))
                        {
                            if (!isTargetDirectionComputed)
                            {
                                targetDirection = NearestLocalAxis(transform.up, GizmoManager.Instance.localZFrame);
                                upwardDirection = Vector3.Cross(targetDirection, -transform.forward);

                                SketchAPI.SetRotation(Quaternion.LookRotation(targetDirection, upwardDirection).eulerAngles, firstSendToAPI);
                                if (GizmoManager.Instance.centerMode == GizmoCenterMode.Center)
                                    SketchAPI.Move(objectBarycentre - SketchAPI.CurrentItemsSelected[0].GetBounds(true).center, false, firstSendToAPI);

                                firstSendToAPI = false;

                                isTargetDirectionComputed = true;
                            }
                            snapPerformed = true;
                        }
                        break;
                    default:
                        break;
                }
            }

            return snapPerformed;
        }

        private void PerformScale(float delta)
        {
            if (delta == 0)
                return;

            float scaleFactor = 0.0f;
            if (baseTransform.localScale.x >= 1)
            {
                scaleFactor = Mathf.Clamp(delta * GizmoManager.Instance.scaleSpeed * Mathf.Log(baseTransform.localScale.x + 1) * Time.deltaTime * 0.1f, -0.05f, 0.05f);
            }
            else
            {
                scaleFactor = delta * baseTransform.localScale.x * Time.deltaTime;
            }

            SketchAPI.Scale(new Vector3(scaleFactor, scaleFactor, scaleFactor), firstSendToAPI);
            firstSendToAPI = false;
        }
    }
}