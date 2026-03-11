using DigitalTwinMaker;
using DigitalTwinMaker.Scene;
using umi3d.common;
using umi3d.edk;
using UnityEngine;

namespace Intraverse.Back.Component.Scene
{
    [ComponentLabel("Navigation Settings")]
    [HiddenComponent(true, false)]
    [NonDeletable]
    [ComponentGizmo("Intraverse.Front.Sketcher.Component.Scene.ComponentNavigationModeGizmo")]
    public class ComponentNavigationMode : AbstractGenericComponent
    {
        #region Fields

        private readonly IUMI3DEnvironmentManager environmentManager;
        private readonly IUMI3DServer server;

        public const float MAX_ANGLE = 90;
        public const float MIN_ANGLE = -90;
        public const float DEFAULT_ANGLE = 70;

        public const float MAX_FOV = 90;
        public const float MIN_FOV = -90;
        public const float DEFAULT_FOV = 60;

        public const float MAX_FAR_PLANES = 10000;
        public const float MIN_FAR_PLANES = 0;
        public const float DEFAULT_FAR_PLANES = 1000;

        public const float MAX_NEAR_PLANES = 1000;
        public const float MIN_NEAR_PLANES = 0.001f;
        public const float DEFAULT_NEAR_PLANES = 3f;

        public const float MAX_ZOOM = 110;
        public const float MIN_ZOOM = 15;
        public const float DEFAULT_ZOOM = 20;

        public const float MAX_ZOOM_SPEED = 100;
        public const float MIN_ZOOM_SPEED = 1;
        public const float DEFAULT_ZOOM_SPEED = 30;

        public const float MAX_FLYING_SPEED = 100;
        public const float MIN_FLYING_SPEED = 1;
        public const float DEFAULT_FLYING_SPEED = 15;

        public const float DEFAULT_BOX_CENTER = 0;

        public const float DEFAULT_BOX_SIZE = 10;
        public const float DEFAULT_BOX_SIZE_MIN = 0;
        public const float DEFAULT_BOX_SIZE_MAX = 10000;

        public const float DEFAULT_DISTANCE = 10;

        #endregion

        public ComponentNavigationMode(IIntraverseLogger logger) : this(logger, UMI3DEnvironment.Instance, UMI3DServer.Instance) { }

        internal ComponentNavigationMode(IIntraverseLogger logger, IUMI3DEnvironmentManager manager, IUMI3DServer server) : base(logger)
        {
            this.environmentManager = manager;
            this.server = server;
        }

        #region Omniscient View

        private bool omniscientViewEnable;
        [PropertyLabel("Enable Omnsicient View")]
        public bool OmniscientViewEnable
        {
            get => this.omniscientViewEnable;
            set
            {
                if (this.omniscientViewEnable == value)
                    return;
                this.omniscientViewEnable = value;
                if (!this.omniscientViewEnable)
                {
                    RemoveParameter();
                }
                else
                {
                    SetDefaultValues();
                }
            }
        }

        private bool defaultOmniscientView;
        [DisplayOnCondition(nameof(OmniscientViewEnable)), PropertyLabel("Is Default Navigation Mode ?")]
        public bool DefaultOmniscientView
        {
            get => this.defaultOmniscientView;
            set
            {
                this.defaultOmniscientView = value;
                if (this.defaultOmniscientView)
                {
                    this.environmentManager.objectStartNavigationMode.SetValue(umi3d.common.NavigationMode.Omniscient);
                }
                else
                {
                    this.environmentManager.objectStartNavigationMode.SetValue(umi3d.common.NavigationMode.Default);
                }
            }
        }

        [ComponentAction(name: "Reset Default Values")]
        public void Action() => SetDefaultValues();

        #endregion

        #region Omniscient User Parameter

        private Vector2 omniscientCameraAngleLimit, omniscientCameraZoomMinMaxLimit;

        private float omniscientDistance, omniscientCameraFOV, omniscientCameraNearPLanes, omniscientCameraFarPLanes, omniscientFlyingSpeed, omniscientZoomSpeed;

        [DisplayOnCondition(nameof(DefaultOmniscientView)), PropertyLabel("Angle Limit (-90°,0) (0,90°)"), PropertySection("Omniscient Camera Parameter")]
        public Vector2 OmniscientCameraAngleLimit
        {
            get => this.omniscientCameraAngleLimit;
            set
            {
                value.x = Mathf.Clamp(value.x, MIN_ANGLE, MAX_ANGLE);
                value.y = Mathf.Clamp(value.y, MIN_ANGLE, MAX_ANGLE);

                if (this.omniscientCameraAngleLimit == value)
                    return;
                this.omniscientCameraAngleLimit = value;
                this.environmentManager.objectOmniscientCameraLimit.SetValue(this.omniscientCameraAngleLimit);
            }
        }

        [DisplayOnCondition(nameof(DefaultOmniscientView)), PropertyLabel("Zoom Limit (15, 110)"), PropertySection("Omniscient Camera Parameter")]
        public Vector2 OmniscientCameraZoomMinMaxLimit
        {
            get => this.omniscientCameraZoomMinMaxLimit;
            set
            {
                value.x = Mathf.Clamp(value.x, MIN_ZOOM, value.y);
                value.y = Mathf.Clamp(value.y, value.x, MAX_ZOOM);
                if (this.omniscientCameraZoomMinMaxLimit == value)
                    return;
                this.omniscientCameraZoomMinMaxLimit = value;
                this.environmentManager.objectOmniscientCameraZoomMinMaxLimit.SetValue(this.omniscientCameraZoomMinMaxLimit);
            }
        }

        [DisplayOnCondition(nameof(DefaultOmniscientView)), PropertyLabel("Zoom Speed (1, 100)"), PropertySection("Omniscient Camera Parameter")]
        public float OmniscientZoomSpeed
        {
            get => this.omniscientZoomSpeed;
            set
            {
                value = Mathf.Clamp(value, MIN_ZOOM_SPEED, MAX_ZOOM_SPEED);
                if (this.omniscientZoomSpeed == value)
                    return;
                this.omniscientZoomSpeed = value;
                this.environmentManager.objectOmniscientZoomSpeed.SetValue(this.omniscientZoomSpeed);
            }
        }

        [DisplayOnCondition(nameof(DefaultOmniscientView)), PropertyLabel("Distance"), PropertySection("Omniscient Camera Parameter")]
        public float OmniscientDistance
        {
            get => this.omniscientDistance;
            set
            {
                if (this.omniscientDistance == value)
                    return;
                this.omniscientDistance = value;
                this.environmentManager.objectOmniscientDistance.SetValue(this.omniscientDistance);
            }
        }
        [DisplayOnCondition(nameof(DefaultOmniscientView)), PropertyLabel("Field of View (10, 90)"), PropertySection("Omniscient Camera Parameter")]
        public float OmniscientCameraFOV
        {
            get => this.omniscientCameraFOV;
            set
            {
                value = Mathf.Clamp(value, MIN_FOV, MAX_FOV);
                if (this.omniscientCameraFOV == value)
                    return;
                this.omniscientCameraFOV = value;
                this.environmentManager.objectOmniscientFOV.SetValue(this.omniscientCameraFOV);
            }
        }
        [DisplayOnCondition(nameof(DefaultOmniscientView)), PropertyLabel("Near Planes"), PropertySection("Omniscient Camera Parameter")]
        public float OmniscientCameraNearPLanes
        {
            get => this.omniscientCameraNearPLanes;
            set
            {
                value = Mathf.Clamp(value, MIN_NEAR_PLANES, MAX_NEAR_PLANES);
                if (this.omniscientCameraNearPLanes == value)
                    return;
                this.omniscientCameraNearPLanes = value;
                this.environmentManager.objectOmniscientNearPlane.SetValue(this.omniscientCameraNearPLanes);
            }
        }
        [DisplayOnCondition(nameof(DefaultOmniscientView)), PropertyLabel("Far Planes"), PropertySection("Omniscient Camera Parameter")]
        public float OmniscientCameraFarPLanes
        {
            get => this.omniscientCameraFarPLanes;
            set
            {
                value = Mathf.Clamp(value, MIN_FAR_PLANES, MAX_FAR_PLANES);
                if (this.omniscientCameraFarPLanes == value)
                    return;
                this.omniscientCameraFarPLanes = value;
                this.environmentManager.objectOmniscientFarPlane.SetValue(this.omniscientCameraFarPLanes);
            }
        }
        [DisplayOnCondition(nameof(DefaultOmniscientView)), PropertyLabel("Flying Speed (1, 100)"), PropertySection("Omniscient Camera Parameter")]
        public float OmniscientFlyingSpeed
        {
            get => this.omniscientFlyingSpeed;
            set
            {
                value = Mathf.Clamp(value, MIN_FLYING_SPEED, MAX_FLYING_SPEED);
                if (this.omniscientFlyingSpeed == value)
                    return;
                this.omniscientFlyingSpeed = value;
                this.environmentManager.objectOmniscientFlyingSpeed.SetValue(this.omniscientFlyingSpeed);
            }
        }
        #endregion

        #region Omniscient Bounding Box

        public Vector3 boundingBoxCenter = Vector3.zero;
        public Vector3 boundingBoxSize;

        [DisplayOnCondition(nameof(OmniscientViewEnable)), PropertyLabel("Box Size"), PropertySection("Omniscient Bounding Box Parameter")]
        public Vector3 BoundingBoxSize
        {
            get => this.boundingBoxSize;
            set
            {
                value.x = Mathf.Clamp(value.x, DEFAULT_BOX_SIZE_MIN, DEFAULT_BOX_SIZE_MAX);
                value.y = Mathf.Clamp(value.y, DEFAULT_BOX_SIZE_MIN, DEFAULT_BOX_SIZE_MAX);
                value.z = Mathf.Clamp(value.z, DEFAULT_BOX_SIZE_MIN, DEFAULT_BOX_SIZE_MAX);

                if (this.boundingBoxSize == value)
                    return;
                this.boundingBoxSize = value;
                UpdateBoxSize();
            }
        }

        [DisplayOnCondition(nameof(OmniscientViewEnable)), PropertyLabel("Center"), PropertySection("Omniscient Bounding Box Parameter")]
        public Vector3 BoundingBoxCenter
        {
            get => this.boundingBoxCenter;
            set
            {
                if (this.boundingBoxCenter == value)
                    return;
                this.boundingBoxCenter = value;
                UpdateBoxSize();
            }
        }

        private bool omniscientBoxGizmoEnable;
        [DisplayOnCondition(nameof(OmniscientViewEnable)), PropertyLabel("Permanent Box Visualization"), PropertySection("Omniscient Bounding Box Parameter")]
        public bool OmniscientBoxGizmoEnable
        {
            get => this.omniscientBoxGizmoEnable;
            set
            {
                if (this.omniscientBoxGizmoEnable == value)
                    return;
                this.omniscientBoxGizmoEnable = value;
            }
        }

        #endregion

        #region Methods

        private void UpdateBoxSize()
        {
            Transaction trans = new() { reliable = true };
            trans.AddIfNotNull(this.environmentManager.objectOmniscientBounds.SetValue(new BoundsDto() { center = this.BoundingBoxCenter.Dto(), size = this.BoundingBoxSize.Dto() }));
            this.server.DispatchTransaction(trans);
        }

        protected override void OnSetup(AbstractAsset asset) => UpdateBoxSize();

        private void RemoveParameter()
        {
            this.DefaultOmniscientView = false;
        }

        private void SetDefaultValues()
        {
            this.OmniscientCameraAngleLimit = new Vector2(-DEFAULT_ANGLE, DEFAULT_ANGLE);
            this.OmniscientCameraFOV = DEFAULT_FOV;
            this.OmniscientCameraNearPLanes = DEFAULT_NEAR_PLANES;
            this.OmniscientCameraFarPLanes = DEFAULT_FAR_PLANES;
            this.OmniscientCameraZoomMinMaxLimit = new(-DEFAULT_ZOOM, DEFAULT_ZOOM);
            this.OmniscientZoomSpeed = DEFAULT_ZOOM_SPEED;
            this.OmniscientFlyingSpeed = DEFAULT_FLYING_SPEED;
            this.OmniscientDistance = DEFAULT_DISTANCE;
            this.BoundingBoxCenter = new Vector3(DEFAULT_BOX_CENTER, DEFAULT_BOX_CENTER, DEFAULT_BOX_CENTER);
            this.BoundingBoxSize = new Vector3(DEFAULT_BOX_SIZE, DEFAULT_BOX_SIZE, DEFAULT_BOX_SIZE);

            this.environmentManager.objectOmniscientCameraLimit.SetValue(this.omniscientCameraAngleLimit);
            this.environmentManager.objectOmniscientDistance.SetValue(this.omniscientDistance);
            this.environmentManager.objectOmniscientCameraZoomMinMaxLimit.SetValue(this.omniscientCameraZoomMinMaxLimit);
            this.environmentManager.objectOmniscientZoomSpeed.SetValue(this.omniscientZoomSpeed);
            this.environmentManager.objectOmniscientFOV.SetValue(this.omniscientCameraFOV);
            this.environmentManager.objectOmniscientNearPlane.SetValue(this.omniscientCameraNearPLanes);
            this.environmentManager.objectOmniscientFarPlane.SetValue(this.omniscientCameraFarPLanes);
            this.environmentManager.objectOmniscientFlyingSpeed.SetValue(this.omniscientFlyingSpeed);
        }

        [ComponentAction("Auto Bouding Box")]
        public void ComputeAutoBoudingBox()
        {
            bool initialized = false;
            Transform root = TwinPlayer.Instance.Umi3dRoot;
            Bounds bounds = default;
            foreach (MeshRenderer renderer in root.GetComponentsInChildren<MeshRenderer>())
            {
                if (!initialized)
                {
                    bounds = renderer.bounds;
                    initialized = true;
                }
                else
                {
                    bounds.Encapsulate(renderer.bounds);
                }
            }

            this.BoundingBoxSize = bounds.size;
            this.boundingBoxCenter = bounds.center;
            PlayAPI.OnComponentModified(this);
        }

        #endregion
    }
}