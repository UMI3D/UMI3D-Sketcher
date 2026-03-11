using DigitalTwinMaker.Component;
using DigitalTwinMaker.Connector;
using System;
using System.Collections.Generic;
using System.Linq;
using umi3d.common;
using umi3d.edk;
using umi3d.edk.collaboration;
using umi3d.edk.interaction;
using UnityEngine;

namespace DigitalTwinMaker.Scene
{
    public abstract class AbstractAsset : Tree, IDiffSave
    {
        private readonly Dictionary<AbstractComponent, Vector3> deltaPositions = new();
        private readonly Dictionary<AbstractComponent, Vector3> deltaRotations = new();
        private readonly Dictionary<AbstractComponent, Vector3> deltaScales = new();
        private readonly Dictionary<AbstractComponent, Vector3> lockPositions = new();
        private readonly Dictionary<AbstractComponent, Vector3> lockRotations = new();
        private readonly Dictionary<AbstractComponent, bool> lockScale = new();
        private readonly HashSet<object> InteractableUse = new();
        private readonly HashSet<AbstractComponent> TrackUse = new();
        private readonly HashSet<object> RigidbodyUse = new();
        private readonly HashSet<object> PositionInterpolator = new();
        private readonly HashSet<object> RotationInterpolator = new();

        private Vector3 position = Vector3.zero;
        private Vector3 scale = Vector3.one;
        private Vector3 rotation = Vector3.zero;

        private Vector3 componentPosition = Vector3.zero;
        private Vector3 componentScale = Vector3.zero;
        private Vector3 componentRotation = Vector3.zero;

        private Vector3 positionTransformModifiable = Vector3.one;
        private Vector3 rotationTransformModifiable = Vector3.one;
        private bool scaleTransformModifiable = true;

        protected HashSet<DataSource> dataSources = new();

        private string label;
        public int id;
        public string Name;
        private bool isAlwaysVisible = false;
        private bool immersiveOnly = false;
        private bool traversable = false;
        private bool partOfNavMesh = false;
        private bool blockingInteraction = true;
        private bool indicatorDisplay = true;
        private Vector3 indicatorDelta = Vector3.zero;

        private bool failedToLoad = false;
        public bool needPreview = true;

        private bool isVisible = true;
        private bool forcedToHide = false;

        private bool isClickableWhenHidden = false;

        /// <summary>
        /// UMI3DModel associated with this Asset
        /// </summary>
        public UMI3DModel model => this.object3D as UMI3DModel;
        public UMI3DSubModel subModel => this.object3D as UMI3DSubModel;
        public UMI3DAbstractNode object3D { get; private set; }

        /// <summary>
        /// UMI3DInteractable associated with this Asset
        /// </summary>
        protected UMI3DInteractable interactable = null;

        /// <summary>
        /// Position of the AbstractAsset without component modification.
        /// </summary>
        public Vector3 Position => this.position;

        /// <summary>
        /// Rotation of the AbstractAsset without component modification.
        /// </summary>
        public Vector3 Rotation => this.rotation;

        /// <summary>
        /// Scale of the AbstractAsset without component modification.
        /// </summary>
        public Vector3 Scale => this.scale;

        /// <summary>
        /// Label of the AbstractAsset.
        /// </summary>
        public string Label
        {
            get => this.label;

            set
            {
                if (this.label != value && !string.IsNullOrWhiteSpace(value))
                {
                    this.label = value;
                    this.gameObject.name = this.label;

                    PlayAPI.OnAssetLabelModified(this);
                }
            }
        }

        /// <summary>
        /// Is the AbstractAsset always visible when isolating objects ?
        /// </summary>
        public bool IsAlwaysVisible
        {
            get => this.isAlwaysVisible;

            set
            {
                if (this.isAlwaysVisible != value)
                {
                    this.isAlwaysVisible = value;

                    if (this.isAlwaysVisible)
                        TwinPlayer.Instance.nonIsolable.Add(this.id, this);
                    else
                        TwinPlayer.Instance.nonIsolable.Remove(this.id);

                    PlayAPI.OnAssetAlwaysVisibleModified(this);
                }
            }
        }

        /// <summary>
        /// Immersive only option.
        /// </summary>
        public bool ImmersiveOnly => this.immersiveOnly;

        /// <summary>
        /// Traversable parameter.
        /// </summary>
        public bool Traversable => this.traversable;

        /// <summary>
        /// Part of Nav Mesh parameter.
        /// </summary>
        public bool PartOfNavMesh => this.partOfNavMesh;

        /// <summary>
        /// Traversable parameter.
        /// </summary>
        public bool BlockingInteraction => this.blockingInteraction;

        /// <summary>
        /// Traversable parameter.
        /// </summary>
        public bool IndicatorDisplay => this.indicatorDisplay;

        /// <summary>
        /// Traversable parameter.
        /// </summary>
        public Vector3 IndicatorDelta => this.indicatorDelta;

        /// <summary>
        /// Failed to load the AbstractAsset.
        /// </summary>
        public bool FailedToLoad
        {
            get => this.failedToLoad;

            set
            {
                if (this.failedToLoad != value)
                {
                    this.failedToLoad = value;

                    PlayAPI.OnAssetFailedToLoadModified(this);
                }
            }
        }

        /// <summary>
        /// Rigidbody added by <see cref="AbstractComponent"/>.
        /// </summary>
        private Rigidbody rb = null;

        /// <summary>
        /// Retruns true if the object has been destroyed.
        /// </summary>
        public bool IsDestroyed { get; private set; } = false;

        #region Creation

        private void Awake()
        {
            UMI3DServer.Instance.OnUserActive.AddListener(OnUserActiveInterpolation);
            UMI3DCollaborationServer.Instance.OnServerStart.AddListener(OnServerStart);
        }

        private void OnServerStart()
        {
            if (this.object3D is UMI3DNode node)
                node.nodeName = this.gameObject.name;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="gameObject"></param>
        /// <returns></returns>
        protected abstract AbstractAsset SetupInstance(GameObject gameObject);

        /// <summary>
        /// Create an AbstractAsset.
        /// </summary>
        /// <typeparam name="S">Type of Asset.</typeparam>
        /// <param name="parent">Parent of the asset. Null by default, which is the root of the TwinPlayer.</param>
        /// <param name="name">Name of the asset.</param>
        /// <param name="isEmpty">Is the asset empty, or has it a model.</param>
        /// <param name="isLocalPath">Is it a local path, or a distant path.</param>
        /// <param name="path">Path of the model.</param>
        /// <param name="forceExtension">Extension forced for the path.</param>
        /// <param name="needPreview">Does the model need to load a preview or not.</param>
        /// <returns>The newly created AbstractAsset.</returns>
        public static S Create<S>(Transform parent = null, int id = -1, string name = null, bool isEmpty = false, bool isLocalPath = false, Dictionary<string, string> formatAndPath = null, string forceExtension = null, bool needPreview = true) where S : AbstractAsset
        {
            var gameObject = new GameObject(name ?? typeof(S).Name);

            Transaction transaction = TransactionHelper.Create(true);

            Transform p = parent ?? TwinPlayer.Instance.root;

            gameObject.transform.SetParent(p);
            AbstractAsset t = gameObject.AddComponent<S>();
            t.object3D = (isEmpty) ? (UMI3DAbstractNode)gameObject.AddComponent<UMI3DNode>() : (UMI3DAbstractNode)gameObject.AddComponent<UMI3DModel>();
            if (!isEmpty)
            {
                var resources = new UMI3DResource();

                var variants = new List<UMI3DResourceFile>();

                foreach (KeyValuePair<string, string> pair in formatAndPath)
                {

                    var variant = new UMI3DResourceFile
                    {
                        format = TwinPlayer.GetFormat(pair.Key, forceExtension ?? System.IO.Path.GetExtension(pair.Value)),
                        isLocalFile = isLocalPath
                    };

                    if (isLocalPath)
                        variant.path = pair.Value;
                    else
                    {
                        var uri = new Uri(pair.Value);

                        string[] split = pair.Value.Split(new string[1] { uri.Host }, StringSplitOptions.None);

                        variant.domain = split[0] + uri.Host;
                        variant.path = split[1];
                    }

                    variant.extension = forceExtension ?? System.IO.Path.GetExtension(pair.Value);

                    variant.metrics = new AssetMetric() { resolution = 100 };

                    LocalLibrary.Instance.TryAddLibraryToVariant(variant);
                    variants.Add(variant);
                }

                t.model.objectHasCollider.SetValue(true);
                t.model.objectColliderType.SetValue(ColliderType.Mesh);
                t.model.objectPartOfNavmesh.SetValue(t.PartOfNavMesh);
                t.model.objectTraversable.SetValue(t.Traversable);

                resources.variants = variants;
                t.model.objectModel.SetValue(resources);
            }

            foreach (UMI3DLoadableEntity node in gameObject.GetComponentsInChildren<UMI3DLoadableEntity>())
                transaction.AddIfNotNull(node.GetLoadEntity());

            var res = (S)t.SetupInstance(gameObject);
            res.Label = name ?? typeof(S).Name;
            res.Name = name ?? typeof(S).Name;
            res.id = TwinPlayer.IdGenerator(id);

            if (res is TwinAsset twinAsset)
                TwinPlayer.Instance.AddAsset(twinAsset);
            else if (res is GenericPart part)
                TwinPlayer.Instance.AddPart(part);
            else if (res is SceneNode sceneNode)
                TwinPlayer.Instance.AddSceneNode(sceneNode);
            else
                throw new Exception();

            transaction.AddIfNotNull(res.SetPositionRotationScale());

            res.needPreview = needPreview;

            gameObject.layer = LayerMask.NameToLayer("Default");

            PlayAPI.OnAssetAdded(res);

            if (p != null && res is not SceneNode)
            {
                if (p.GetComponent<AbstractAsset>() != null)
                    p.GetComponent<AbstractAsset>().Add(res);
            }

            TransactionHelper.Dispatch(transaction);

            return res;
        }

        /// <summary>
        /// Create an AbstractAsset on an already existing object.
        /// </summary>
        /// <typeparam name="S">Type of Asset.</typeparam>
        /// <param name="obj">Object to create the AbstractAsset on.</param>        
        /// <param name="operations"> List of operations created during the function, need to be dispatched .</param>
        /// <param name="parent">The parent of the new asset.</param>
        /// <param name="name">Name of the asset.</param>
        /// <returns>The created AbstractAsset on the object.</returns>
        public static S CreateOn<S>(GameObject obj, List<Operation> operations, Transform parent = null, int id = -1, string name = null, bool isHidden = false) where S : AbstractAsset
        {
            if (operations == null)
            {
                return CreateOn<S>(obj, parent, id, name);
            }

            Transform p = parent ?? TwinPlayer.Instance.root;

            obj.transform.SetParent(p);

            AbstractAsset t = obj.AddComponent<S>();
            if (t is TwinAsset)
            {
                (t as TwinAsset).isHidden = isHidden;
            }

            UMI3DAbstractNode n = obj.GetComponent<UMI3DAbstractNode>();
            t.object3D = (n != null)
                ? n
                : obj.AddComponent<UMI3DNode>();

            var res = (S)t.SetupInstance(obj);
            res.isVisible = t.object3D.objectActive.GetValue();
            res.Label = name ?? obj.name;
            res.Name = name ?? obj.name;

            res.position = res.transform.localPosition;
            res.rotation = res.transform.localRotation.eulerAngles;
            res.scale = res.transform.localScale;

            res.id = TwinPlayer.IdGenerator(id);

            if (res is TwinAsset twinAsset)
                TwinPlayer.Instance.AddAsset(twinAsset);
            else if (res is GenericPart part)
                TwinPlayer.Instance.AddPart(part);
            else if (res is SceneNode sceneNode)
                TwinPlayer.Instance.AddSceneNode(sceneNode);
            else
                throw new Exception();

            foreach (UMI3DLoadableEntity node in obj.GetComponentsInChildren<UMI3DLoadableEntity>())
            {
                LoadEntity loadOperation = node.GetLoadEntity();
                if (loadOperation != null)
                    operations.Add(loadOperation);
            }

            List<Operation> setTransformOperation = res.SetPositionRotationScale();
            foreach (Operation op in setTransformOperation)
            {
                if (op != null)
                    operations.Add(op);
            }

            obj.layer = LayerMask.NameToLayer("Default");

            res.needPreview = false;

            PlayAPI.OnAssetAdded(res);

            if (p != null && res is not SceneNode)
            {
                if (p.GetComponent<AbstractAsset>() != null)
                    p.GetComponent<AbstractAsset>().Add(res);
            }

            if (res.model != null)
            {
                Operation opTraversable = res.model.objectTraversable.SetValue(res.Traversable);
                if (opTraversable != null)
                    operations.Add(opTraversable);
                Operation opNavmesh = res.model.objectPartOfNavmesh.SetValue(res.PartOfNavMesh);
                if (opNavmesh != null)
                    operations.Add(opNavmesh);

                Operation opDisplay = res.model.indicatorDisplay.SetValue(res.indicatorDisplay);
                if (opDisplay != null)
                    operations.Add(opDisplay);
                Operation opDelta = res.model.indicatorDelta.SetValue(res.indicatorDelta);
                if (opDelta != null)
                    operations.Add(opDelta);

            }
            else if (res.subModel != null)
            {
                Operation opTraversable = res.subModel.objectTraversable.SetValue(res.Traversable);
                if (opTraversable != null)
                    operations.Add(opTraversable);
                Operation opNavmesh = res.subModel.objectPartOfNavmesh.SetValue(res.PartOfNavMesh);
                if (opNavmesh != null)
                    operations.Add(opNavmesh);

                Operation opDisplay = res.subModel.indicatorDisplay.SetValue(res.indicatorDisplay);
                if (opDisplay != null)
                    operations.Add(opDisplay);
                Operation opDelta = res.subModel.indicatorDelta.SetValue(res.indicatorDelta);
                if (opDelta != null)
                    operations.Add(opDelta);
            }

            Operation opImmersive = res.SetImmersiveOnly(res.object3D.objectImmersiveOnly.GetValue());
            if (opImmersive != null)
                operations.Add(opImmersive);

            return res;
        }

        /// <summary>
        /// Create an AbstractAsset on an already existing object.
        /// </summary>
        /// <typeparam name="S">Type of Asset.</typeparam>
        /// <param name="obj">Object to create the AbstractAsset on.</param>
        /// <param name="parent">The parent of the new asset.</param>
        /// <param name="name">Name of the asset.</param>
        /// <returns>The created AbstractAsset on the object.</returns>
        public static S CreateOn<S>(GameObject obj, Transform parent = null, int id = -1, string name = null, bool isHidden = false) where S : AbstractAsset
        {
            Transaction transaction = TransactionHelper.Create(true);
            List<Operation> operationsToDispatch = new();

            S res = CreateOn<S>(obj, operationsToDispatch, parent, id, name, isHidden);

            transaction.Add(operationsToDispatch);

            TransactionHelper.Dispatch(transaction);

            return res;
        }

        #endregion

        #region Setters

        public Operation SetPosition(Vector3 value)
        {
            Operation operation = null;

            if (this.position != value)
            {
                this.position = value;
                operation = SetPosition();

                PlayAPI.OnAssetPositionModified(this);
            }

            return operation;
        }

        public Operation SetRotation(Vector3 value)
        {
            Operation operation = null;

            if (this.rotation != value)
            {
                this.rotation = value;
                operation = SetRotation();

                PlayAPI.OnAssetRotationModified(this);
            }

            return operation;
        }

        public Operation SetScale(Vector3 value)
        {
            Operation operation = null;

            if (this.scale != value)
            {
                this.scale = value;
                operation = SetScale();

                PlayAPI.OnAssetScaleModified(this);
            }

            return operation;
        }

        public Operation SetImmersiveOnly(bool value)
        {
            Operation operation = null;

            if (this.immersiveOnly != value)
            {
                this.immersiveOnly = value;

                operation = this.object3D.objectImmersiveOnly.SetValue(this.immersiveOnly);

                PlayAPI.OnAssetImmersiveOnlyModified(this);
            }

            return operation;
        }

        public Operation SetTraversable(bool value)
        {
            Operation operation = null;

            if (this.traversable != value)
            {
                this.traversable = value;

                if (this.model != null)
                {
                    this.model.isTraversable = this.traversable;
                    operation = this.model.objectTraversable.SetValue(value);
                }

                if (this.subModel != null)
                {
                    this.subModel.isTraversable = this.traversable;
                    operation = this.subModel.objectTraversable.SetValue(value);
                }

                PlayAPI.OnAssetTraversableModified(this);
            }

            return operation;
        }

        public Operation SetBlockingInteraction(bool value)
        {
            Operation operation = null;

            if (this.blockingInteraction != value)
            {
                this.blockingInteraction = value;

                if (this.model != null)
                {
                    this.model.isBlockingInteraction = this.blockingInteraction;
                    operation = this.model.objectIsBlockingInteraction.SetValue(value);
                }

                if (this.subModel != null)
                {
                    this.subModel.isBlockingInteraction = this.blockingInteraction;
                    operation = this.subModel.objectIsBlockingInteraction.SetValue(value);
                }

                PlayAPI.OnAssetBlockingInteractionModified(this);
            }

            return operation;
        }

        public Operation SetPartOfNavMesh(bool value)
        {
            Operation operation = null;

            if (this.partOfNavMesh != value)
            {
                this.partOfNavMesh = value;

                if (this.model != null)
                {
                    this.model.isPartOfNavmesh = this.partOfNavMesh;
                    operation = this.model.objectPartOfNavmesh.SetValue(value);
                }

                if (this.subModel != null)
                {
                    operation = this.subModel.objectPartOfNavmesh.SetValue(value);
                    this.subModel.isPartOfNavmesh = this.partOfNavMesh;
                }

                PlayAPI.OnAssetPartOfNavMeshModified(this);
            }

            return operation;
        }

        public Operation SetIndicatorDisplay(bool value)
        {
            Operation operation = null;

            if (this.indicatorDisplay != value)
            {
                this.indicatorDisplay = value;

                if (this.model != null)
                {
                    operation = this.model.indicatorDisplay.SetValue(value);
                }

                if (this.subModel != null)
                {
                    operation = this.subModel.indicatorDisplay.SetValue(value);
                }

                PlayAPI.OnAssetIndicatorDisplayModified(this);
            }

            return operation;
        }

        public Operation SetIndicatorDelta(Vector3 value)
        {
            Operation operation = null;

            if (this.indicatorDelta != value)
            {
                this.indicatorDelta = value;

                if (this.model != null)
                {
                    operation = this.model.indicatorDelta.SetValue(value);
                }

                if (this.subModel != null)
                {
                    operation = this.subModel.indicatorDelta.SetValue(value);
                }

                PlayAPI.OnAssetIndicatorDeltaModified(this);
            }

            return operation;
        }

        public virtual void CopyValuesFrom(AbstractAsset original)
        {
            this.Label = original.label + "_Copy";
            PlayAPI.OnAssetLabelModified(this);

            SetPosition(original.position);
            SetRotation(original.rotation);
            SetScale(original.scale);
            SetImmersiveOnly(original.immersiveOnly);
            SetTraversable(original.traversable);
            SetPartOfNavMesh(original.partOfNavMesh);
            SetIndicatorDisplay(original.indicatorDisplay);
            SetIndicatorDelta(original.indicatorDelta);

            List<AbstractComponent> originalComponents = original.components;
            List<AbstractComponent> newComponents = this.components;

            foreach (AbstractComponent componentToCopy in originalComponents)
            {
                AbstractComponent newComponent = newComponents.FirstOrDefault(x => x.GetType() == componentToCopy.GetType());

                if (componentToCopy is ComponentGraph graphComponent)
                {
                    newComponent = new ComponentGraph();
                    AddComponent(newComponent);
                }
                else if (newComponent is null)
                {
                    newComponent = PlayAPI.AddComponent(componentToCopy.Information, this);
                }

                newComponent.CopyComponent(componentToCopy);
            }
        }

        #endregion

        #region Destroy/Delete

        public virtual void OnDestroy()
        {
            UMI3DCollaborationServer.Instance.OnServerStart.RemoveListener(OnServerStart);

            Transaction transaction = TransactionHelper.Create(true);

            foreach (AbstractComponent component in this.components)
            {
                component.needDeleteDiff = false;
                component.Enabled = false;
                component.OnClear(transaction, this is SceneNode);
            }

            TransactionHelper.Dispatch(transaction);

            if (TwinPlayer.Instance != null)
            {
                if (this is TwinAsset)
                    TwinPlayer.Instance.RemoveAsset(this.id);
                else if (this is GenericPart p)
                {
                    TwinPlayer.Instance.RemovePart(this.id);

                    if (p.Product != null)
                        p.Product.parts.Remove(p);
                }
                else if (this is SceneNode)
                    PlayAPI.OnAssetRemoved(this);
            }

            UMI3DServer.Instance.OnUserActive.RemoveListener(OnUserActiveInterpolation);

            if (this.PositionInterpolator.Count > 0 || this.RotationInterpolator.Count > 0)
                transaction.AddIfNotNull(GetStopInterpolateTransform());

            if (this.parent != null)
                this.parent.GetChilds()?.Remove(this);

            TwinMemoryDiff.Instance.AddToDeleteDiff(GetDiffDelete());

            this.IsDestroyed = true;
        }

        /// <summary>
        /// Delete the AbstractAsset from the project.
        /// </summary>
        public void GetDeleted()
        {
            PlayAPI.OnAssetRemoved(this);

            Transaction transaction = TransactionHelper.Create(true);

            try
            {
                foreach (UMI3DLoadableEntity node in this.gameObject.GetComponentsInChildren<UMI3DLoadableEntity>())
                    transaction.AddIfNotNull(node.GetDeleteEntity());
            }
            catch { }

            TransactionHelper.Dispatch(transaction);

            Destroy(this.gameObject);
        }

        #endregion

        #region Show/Hide

        /// <summary>
        /// Is the AbstractAsset visible.
        /// </summary>
        /// <returns></returns>
        public bool IsVisible()
        {
            return this.isVisible && !this.forcedToHide;
        }

        /// <summary>
        /// Is the AbstractAsset visible. TWINMEMORY ONLY.
        /// </summary>
        /// <returns></returns>
        public bool IsVisibleForMemory()
        {
            return this.isVisible;
        }

        /// <summary>
        /// Is the AbstractAsset forced to hide by a parent.
        /// </summary>
        /// <returns></returns>
        public bool IsForcedToHide()
        {
            return this.forcedToHide;
        }

        /// <summary>
        /// Make the AbstractAsset visible if not.
        /// </summary>
        public List<Operation> Show()
        {
            this.isVisible = true;
            this.forcedToHide = false;

            var lst = new List<Operation>();

            bool showedParent = false;
            if (this.parent != null && !(this.parent as AbstractAsset).IsVisible())
            {
                lst.AddRange((this.parent as AbstractAsset).ShowAsParent());
                showedParent = true;
            }

            lst.Add(UpdateShownObject());
            PlayAPI.OnAssetVisibleModified(this);

            if (!showedParent)
            {
                foreach (Listable child in this.childs)
                {
                    if (!(child as AbstractAsset).IsVisible())
                        lst.AddRange((child as AbstractAsset).ShowAsChild());
                }
            }

            return lst;
        }

        /// <summary>
        /// Behaviour when one of the AbstractAsset children is being made visible.
        /// </summary>
        private List<Operation> ShowAsParent()
        {
            this.isVisible = true;
            this.forcedToHide = false;

            var lst = new List<Operation>
            {
                UpdateShownObject()
            };
            PlayAPI.OnAssetVisibleModified(this);

            if (this.parent != null && !(this.parent as AbstractAsset).IsVisible())
                lst.AddRange((this.parent as AbstractAsset).ShowAsParent());

            return lst;
        }

        /// <summary>
        /// Behaviour when one of the AbstractAsset parent is being made visible.
        /// </summary>
        private List<Operation> ShowAsChild()
        {
            var lst = new List<Operation>();

            this.forcedToHide = false;

            if (this.isVisible)
            {
                lst.Add(UpdateShownObject());
                PlayAPI.OnAssetVisibleModified(this);

                foreach (Listable child in this.childs)
                {
                    if (!(child as AbstractAsset).IsVisible())
                        lst.AddRange((child as AbstractAsset).ShowAsChild());
                }
            }

            return lst;
        }

        /// <summary>
        /// Make the AbstractAsset not visible if it is.
        /// </summary>
        public List<Operation> Hide()
        {
            this.isVisible = false;
            this.forcedToHide = true;

            var lst = new List<Operation>
            {
                UpdateShownObject()
            };
            PlayAPI.OnAssetVisibleModified(this);

            foreach (Listable child in this.childs)
            {
                if ((child as AbstractAsset).IsVisible())
                    lst.AddRange((child as AbstractAsset).HideAsChild());
            }

            return lst;
        }

        /// <summary>
        /// Behaviour when one of the AbstractAsset parent is being hidden.
        /// </summary>
        private List<Operation> HideAsChild()
        {
            this.forcedToHide = true;

            var lst = new List<Operation>
            {
                UpdateShownObject()
            };
            PlayAPI.OnAssetVisibleModified(this);

            foreach (Listable child in this.childs)
            {
                if ((child as AbstractAsset).IsVisible())
                    lst.AddRange((child as AbstractAsset).HideAsChild());
            }

            return lst;
        }

        /// <summary>
        /// Update the UMI3D object and the components associated to this AbstractAsset depending on the visibility state.
        /// </summary>
        private Operation UpdateShownObject()
        {
            bool visible = IsVisible();

            foreach (AbstractComponent component in this.components)
            {
                if (visible)
                    component.OnCollectionShow();
                else
                    component.OnCollectionHide();
            }

            return this.object3D.objectActive.SetValue(IsVisibleForMemory());
        }

        /// <summary>
        /// Undo show action.
        /// </summary>
        /// <param name="isVisible"></param>
        /// <param name="isForcedToHide"></param>
        /// <param name="parents"></param>
        /// <param name="parentsVisible"></param>
        /// <param name="parentsForcedToHide"></param>
        public void UndoShow(bool isVisible, bool isForcedToHide, List<AbstractAsset> parents, List<bool> parentsVisible, List<bool> parentsForcedToHide)
        {
            Transaction transaction = TransactionHelper.Create(true);

            for (int i = 0; i < parents.Count; i++)
            {
                parents[i].isVisible = parentsVisible[i];
                parents[i].forcedToHide = parentsForcedToHide[i];

                transaction.AddIfNotNull(parents[i].UpdateShownObject());
                PlayAPI.OnAssetVisibleModified(parents[i]);
            }

            if (parents.Count == 0)
            {
                if (!isVisible)
                {
                    transaction.AddIfNotNull(Hide());

                    if (isForcedToHide)
                        this.forcedToHide = true;
                }
                else
                {
                    transaction.AddIfNotNull(HideAsChild());
                }
            }
            else
            {
                this.isVisible = isVisible;
                this.forcedToHide = isForcedToHide;

                transaction.AddIfNotNull(UpdateShownObject());
                PlayAPI.OnAssetVisibleModified(this);
            }

            TransactionHelper.Dispatch(transaction);
        }

        /// <summary>
        /// Undo hide action.
        /// </summary>
        /// <param name="parentsForcedToHide"></param>
        public void UndoHide(List<AbstractAsset> parentsForcedToHide)
        {
            Transaction transaction = TransactionHelper.Create(true);

            transaction.AddIfNotNull(Show());

            foreach (AbstractAsset asset in parentsForcedToHide)
            {
                asset.forcedToHide = true;

                transaction.AddIfNotNull(asset.UpdateShownObject());
                PlayAPI.OnAssetVisibleModified(asset);
            }

            TransactionHelper.Dispatch(transaction);
        }

        #endregion

        #region clickability

        public bool IsClickableWhenHidden()
        {
            if (!this.isVisible)
            {
                return this.isClickableWhenHidden;
            }
            else if (IsForcedToHide())
            {
                return this.isClickableWhenHidden;
            }

            return true;
        }

        public void SetClickabilityWhenHidden(bool isIt)
        {
            this.isClickableWhenHidden = isIt;
        }

        #endregion

        #region Material

        /// <summary>
        /// Set the Material Override state of the model.
        /// </summary>
        /// <param name="material">Material to set.</param>
        /// <param name="user">If not null, sets state only to this user.</param>
        protected Operation SetMaterialOverrideState(bool state, UMI3DCollaborationUser user = null)
        {
            Operation operation = null;

            if (this.model != null)
            {
                if (user != null)
                    operation = this.model.objectMaterialsOverrided.SetValue(user, state);
                else
                {
                    operation = this.model.objectMaterialsOverrided.SetValue(state);

                    PlayAPI.OnAssetMaterialOverrideStateModified(this, state);
                }
            }

            if (this.subModel != null)
            {
                if (user != null)
                    operation = this.subModel.objectMaterialsOverrided.SetValue(user, state);
                else
                {
                    operation = this.subModel.objectMaterialsOverrided.SetValue(state);

                    PlayAPI.OnAssetMaterialOverrideStateModified(this, state);
                }
            }

            return operation;
        }

        /// <summary>
        /// Add a Material overrider on the model.
        /// </summary>
        /// <param name="material">Material to set.</param>
        /// <param name="user">If not null, sets the material only to this specific user</param>
        public List<Operation> SetMaterial(MaterialOverrider materialOverrider, UMI3DCollaborationUser user = null)
        {
            if (materialOverrider == null)
            {
                return null;
            }

            List<Operation> operations = null;
            if (this.model != null)
            {
                operations = new List<Operation>();

                if (user != null)
                {
                    operations.Add(this.model.objectMaterialOverriders.Add(user, materialOverrider));
                    operations.Add(SetMaterialOverrideState(true, user));
                }
                else
                {
                    operations.Add(this.model.objectMaterialOverriders.Add(materialOverrider));
                    operations.Add(SetMaterialOverrideState(true));

                    PlayAPI.OnAssetMaterialAdded(this, materialOverrider);
                }
            }

            if (this.subModel != null)
            {
                operations = new List<Operation>();

                if (user != null)
                {
                    operations.Add(this.subModel.objectMaterialOverriders.Add(user, materialOverrider));
                    operations.Add(SetMaterialOverrideState(true, user));
                }
                else
                {
                    operations.Add(this.subModel.objectMaterialOverriders.Add(materialOverrider));
                    operations.Add(SetMaterialOverrideState(true));

                    PlayAPI.OnAssetMaterialAdded(this, materialOverrider);
                }
            }

            return operations;
        }

        /// <summary>
        /// Get overrider on the model.
        /// </summary>
        /// <param name="material">Material to set.</param>
        public List<MaterialOverrider> GetMaterials(UMI3DCollaborationUser user = null)
        {
            if (this.model != null)
            {
                if (user != null)
                    return this.model.objectMaterialOverriders.GetValue(user);
                else
                    return this.model.objectMaterialOverriders.GetValue();
            }

            if (this.subModel != null)
            {
                List<MaterialOverrider> mats = this.subModel.parentModel?.objectMaterialOverriders.GetValue();
                if (mats == null)
                {
                    if (user != null)
                        return this.subModel.objectMaterialOverriders.GetValue(user);
                    else
                        return this.subModel.objectMaterialOverriders.GetValue();
                }
                else
                {
                    if (user != null)
                        mats.AddRange(this.subModel.objectMaterialOverriders.GetValue(user));
                    else
                        mats.AddRange(this.subModel.objectMaterialOverriders.GetValue());
                    return mats;
                }
            }

            return null;
        }

        /// <summary>
        /// Remove a Material overrider on the model.
        /// </summary>
        /// <param name="material">Material removed.</param>
        public List<Operation> RemoveMaterial(MaterialOverrider materialOverrider, bool setOverrideState = true, UMI3DCollaborationUser user = null)
        {
            List<Operation> operations = null;

            if (this.model != null)
            {
                operations = new List<Operation>();

                if (setOverrideState && this.model.objectMaterialOverriders.GetValue().Count == 1 && this.model.objectMaterialOverriders.GetValue(0) == materialOverrider)
                {
                    if (user != null)
                        operations.Add(SetMaterialOverrideState(false, user));
                    else
                        operations.Add(SetMaterialOverrideState(false));
                }

                if (user != null)
                    operations.Add(this.model.objectMaterialOverriders.Remove(user, materialOverrider));
                else
                {
                    operations.Add(this.model.objectMaterialOverriders.Remove(materialOverrider));

                    PlayAPI.OnAssetMaterialRemoved(this, materialOverrider);
                }
            }

            if (this.subModel != null)
            {
                operations = new List<Operation>();

                if (setOverrideState && this.subModel.objectMaterialOverriders.GetValue().Count == 1 && this.subModel.objectMaterialOverriders.GetValue(0) == materialOverrider)
                {
                    if (user != null)
                        operations.Add(SetMaterialOverrideState(false, user));
                    else
                        operations.Add(SetMaterialOverrideState(false));
                }

                if (user != null)
                    operations.Add(this.subModel.objectMaterialOverriders.Remove(user, materialOverrider));
                else
                {
                    operations.Add(this.subModel.objectMaterialOverriders.Remove(materialOverrider));

                    PlayAPI.OnAssetMaterialRemoved(this, materialOverrider);
                }
            }

            return operations;
        }

        #endregion

        #region Components Transform modification

        /// <summary>
        /// Add a Pose delta to this asset
        /// </summary>
        /// <param name="component">the component which set this pose delta</param>
        /// <param name="position">position delta</param>
        /// <param name="rotation">rotation delta</param>
        /// <param name="scale">scale delta</param>
        public override List<Operation> AddTransformDelta(AbstractComponent component, Vector3 position, Vector3 rotation, Vector3 scale)
        {
            this.deltaPositions[component] = position;
            this.deltaRotations[component] = rotation;
            this.deltaScales[component] = scale;

            ComputeComponentDeltas();
            return SetPositionRotationScale();
        }

        /// <summary>
        /// Add a Position delta to this asset
        /// </summary>
        /// <param name="component">the component which set this position delta</param>
        /// <param name="position">position delta</param>
        public override Operation AddPositionDelta(AbstractComponent component, Vector3 position, bool forceNotNullOperation = false)
        {
            this.deltaPositions[component] = position;

            ComputeComponentPosition();
            return SetPosition(forceNotNullOperation);
        }

        /// <summary>
        /// Add a Rotation delta to this asset
        /// </summary>
        /// <param name="component">the component which set this rotation delta</param>
        /// <param name="rotation">rotation delta</param>
        /// <param name="forceNotNullOperation">force the creation of an operation</param>
        public override Operation AddRotationDelta(AbstractComponent component, Vector3 rotation, bool forceNotNullOperation = false)
        {
            this.deltaRotations[component] = rotation;

            ComputeComponentRotation();
            return SetRotation(forceNotNullOperation);
        }

        /// <summary>
        /// Add a Scale delta to this asset
        /// </summary>
        /// <param name="component">the component which set this scale delta</param>
        /// <param name="scale">scale delta</param>
        public override Operation AddScaleDelta(AbstractComponent component, Vector3 scale, bool forceNotNullOperation = false)
        {
            this.deltaScales[component] = scale;

            ComputeComponentScale();
            return SetScale(forceNotNullOperation);
        }

        /// <summary>
        /// Compute all the Pose deltas
        /// </summary>
        private void ComputeComponentDeltas()
        {
            ComputeComponentPosition();

            ComputeComponentRotation();

            ComputeComponentScale();
        }

        /// <summary>
        /// Compute the new componentPosition property without setting the position.
        /// </summary>
        private void ComputeComponentPosition()
        {
            this.componentPosition = Vector3.zero;
            foreach (Vector3 pos in this.deltaPositions.Values)
                this.componentPosition += pos;
        }

        /// <summary>
        /// Compute the new componentRotation property without setting the rotation.
        /// </summary>
        private void ComputeComponentRotation()
        {
            this.componentRotation = Vector3.zero;
            foreach (Vector3 rot in this.deltaRotations.Values)
                this.componentRotation += rot;
        }

        /// <summary>
        /// Compute the new componentScale property without setting the scale.
        /// </summary>
        private void ComputeComponentScale()
        {
            this.componentScale = Vector3.zero;
            foreach (Vector3 scl in this.deltaScales.Values)
                this.componentScale.Scale(scl);
        }

        #endregion

        #region Lock Transform

        /// <summary>
        /// Lock position axes by the demand of a component.
        /// </summary>
        /// <param name="component">Component that needs to lock a position axe.</param>
        /// <param name="positionLock">Position axes to be locked.</param>
        public void LockPosition(AbstractComponent component, Vector3 positionLock)
        {
            this.lockPositions[component] = positionLock;

            RecalculateTransformPositionModifiable();
        }

        /// <summary>
        /// Lock rotation axes by the demand of a component.
        /// </summary>
        /// <param name="component">Component that needs to lock a rotation axe.</param>
        /// <param name="rotationLock">Rotation axes to be locked. (ex : vector3(1,0,1) x is locked, z is locked but y isn't) </param>
        public void LockRotation(AbstractComponent component, Vector3 rotationLock)
        {
            this.lockRotations[component] = rotationLock;

            RecalculateTransformRotationModifiable();
        }

        /// <summary>
        /// Lock the scale by the demand of a component.
        /// </summary>
        /// <param name="component">Component that needs to lock the scale.</param>
        /// <param name="positionLock">Scale to be locked.</param>
        public void LockScale(AbstractComponent component, bool scaleLock)
        {
            this.lockScale[component] = scaleLock;

            RecalculateTransformScaleModifiable();
        }

        /// <summary>
        /// Recalculate if each axe of the position is modifiable or not.
        /// </summary>
        private void RecalculateTransformPositionModifiable()
        {
            Vector3 v = Vector3.one;
            foreach (Vector3 lck in this.lockPositions.Values)
            {
                v.x *= 1 - ((lck.x == 0f) ? 0f : 1f);
                v.y *= 1 - ((lck.y == 0f) ? 0f : 1f);
                v.z *= 1 - ((lck.z == 0f) ? 0f : 1f);
            }

            if (v.x != this.positionTransformModifiable.x || v.y != this.positionTransformModifiable.y || v.z != this.positionTransformModifiable.z)
            {
                this.positionTransformModifiable = v;

                PlayAPI.OnAssetPositionTransformModifiableModified(this);
            }
        }

        /// <summary>
        /// Recalculate if each axe of the rotation is modifiable or not.
        /// </summary>
        private void RecalculateTransformRotationModifiable()
        {
            Vector3 v = Vector3.one;
            foreach (Vector3 lck in this.lockRotations.Values)
            {
                v.x *= 1 - ((lck.x == 0f) ? 0f : 1f);
                v.y *= 1 - ((lck.y == 0f) ? 0f : 1f);
                v.z *= 1 - ((lck.z == 0f) ? 0f : 1f);
            }

            if (v.x != this.rotationTransformModifiable.x || v.y != this.rotationTransformModifiable.y || v.z != this.rotationTransformModifiable.z)
            {
                this.rotationTransformModifiable = v;

                PlayAPI.OnAssetRotationTransformModifiableModified(this);
            }
        }

        /// <summary>
        /// Recalculate if the scale is modifiable or not.
        /// </summary>
        private void RecalculateTransformScaleModifiable()
        {
            bool b = true;
            foreach (bool lck in this.lockScale.Values)
            {
                b = b && !lck;
            }

            if (b != this.scaleTransformModifiable)
            {
                this.scaleTransformModifiable = b;

                PlayAPI.OnAssetScaleTransformModifiableModified(this);
            }
        }

        /// <summary>
        /// Returns a vector containing if each position axis is modifiable by the UI.
        /// </summary>
        /// <returns>The vector (x,y,z) with 0 (not available) or 1 (available).</returns>
        public Vector3 IsTransformPositionModifiable()
        {
            return this.positionTransformModifiable;
        }

        /// <summary>
        /// Returns a vector containing if each rotation axis is modifiable by the UI.
        /// </summary>
        /// <returns>The vector (x,y,z) with 0 (not available) or 1 (available).</returns>
        public Vector3 IsTransformRotationModifiable()
        {
            return this.rotationTransformModifiable;
        }

        /// <summary>
        /// Returns a boolean containing if the scale is modifiable by the UI.
        /// </summary>
        /// <returns>if the scale is modifiable or not.</returns>
        public bool IsTransformScaleModifiable()
        {
            return this.scaleTransformModifiable;
        }

        #endregion

        #region Transform Update

        /// <summary>
        /// Move the position of the Asset.
        /// </summary>
        /// <param name="moveVector">The move vector.</param>
        /// <param name="onWorldTransform">Is the move vector on world transform or local transform.</param>
        public Operation Move(Vector3 moveVector, bool onWorldTransform)
        {
            if (onWorldTransform)
            {
                this.transform.localPosition = this.position;
                this.transform.position += moveVector;
                return SetPosition(this.transform.localPosition);
            }
            else
            {
                return SetPosition(this.Position + moveVector);
            }
        }

        /// <summary>
        /// Force the Asset to calculate its transform according to its default transform and the component transform
        /// </summary>
        internal List<Operation> SetPositionRotationScale()
        {
            var operations = new List<Operation>
            {
                SetPosition(),
                SetRotation(),
                SetScale()
            };

            return operations;
        }

        /// <summary>
        /// Force the Asset to calculate its position according to its default position and the component position
        /// </summary>
        private Operation SetPosition(bool forceNotNullOperation = false)
        {
            this.transform.localPosition = this.position + this.componentPosition;

            return this.object3D.objectPosition.SetValue(this.transform.localPosition, forceNotNullOperation);
        }

        /// <summary>
        /// Force the Asset to calculate its rotation according to its default rotation and the component rotation
        /// </summary>
        private Operation SetRotation(bool forceNotNullOperation = false)
        {
            this.transform.localRotation = Quaternion.Euler(this.rotation + this.componentRotation);

            return this.object3D.objectRotation.SetValue(this.transform.localRotation, forceNotNullOperation);
        }

        /// <summary>
        /// Force the Asset to calculate its scale according to its default scale and the component scale
        /// </summary>
        private Operation SetScale(bool forceNotNullOperation = false)
        {
            this.transform.localScale = this.scale + this.componentScale;

            return this.object3D.objectScale.SetValue(this.transform.localScale, forceNotNullOperation);
        }

        /// <summary>
        /// Returns operations to interpolate this object transform.
        /// </summary>
        /// <param name="interpolatePosition"></param>
        /// <param name="interpolateRotation"></param>
        /// <param name="users"></param>
        /// <returns></returns>
        public IEnumerable<Operation> GetStartInterpolateTransform(bool interpolatePosition = true, bool interpolateRotation = true, HashSet<UMI3DUser> users = null)
        {
            List<Operation> operations = new();

            users ??= UMI3DServer.Instance.UserSet();

            if (interpolatePosition)
            {
                operations.Add(new StartInterpolationProperty()
                {
                    users = users,
                    entityId = this.object3D.objectPosition.entityId,
                    property = this.object3D.objectPosition.propertyId,
                    startValue = this.object3D.transform.localPosition.Dto()
                });
            }

            if (interpolateRotation)
            {
                operations.Add(new StartInterpolationProperty()
                {
                    users = users,
                    entityId = this.object3D.objectRotation.entityId,
                    property = this.object3D.objectRotation.propertyId,
                    startValue = this.object3D.transform.localRotation.Dto()
                });
            }

            return operations;
        }

        /// <summary>
        /// Returns operations to stop interpolating this object transform.
        /// </summary>
        /// <param name="interpolatePosition"></param>
        /// <param name="interpolateRotation"></param>
        /// <param name="users"></param>
        /// <returns></returns>
        public IEnumerable<Operation> GetStopInterpolateTransform(bool interpolatePosition = true, bool interpolateRotation = true, HashSet<UMI3DUser> users = null)
        {
            List<Operation> operations = new();

            users ??= UMI3DServer.Instance.UserSet();

            if (interpolatePosition)
            {
                operations.Add(new StopInterpolationProperty()
                {
                    users = users,
                    entityId = this.object3D.objectPosition.entityId,
                    property = this.object3D.objectPosition.propertyId,
                    stopValue = this.object3D.transform.localPosition.Dto()
                });
            }

            if (interpolateRotation)
            {
                operations.Add(new StopInterpolationProperty()
                {
                    users = users,
                    entityId = this.object3D.objectRotation.entityId,
                    property = this.object3D.objectRotation.propertyId,
                    stopValue = this.object3D.transform.localRotation.Dto()
                });
            }

            return operations;
        }

        /// <summary>
        /// Defines this object transform must be interpolated. Use <see cref="StopInterpolatingTransform(object, bool, bool)"/> to stop this interpolation.
        /// Automatically interpolate transform for new users.
        /// 
        /// If you need a finer control, use <see cref="GetStartInterpolateTransform(bool, bool, HashSet{UMI3DUser})"/>
        /// and <see cref="GetStopInterpolateTransform(bool, bool, HashSet{UMI3DUser})"/>.
        /// 
        /// </summary>
        /// <param name="owner"></param>
        /// <param name="interpolatePosition"></param>
        /// <param name="interpolateRotation"></param>
        public void StartInterpolatingTransform(object owner, bool interpolatePosition = true, bool interpolateRotation = true)
        {
            Transaction transaction = TransactionHelper.Create(true);

            if (interpolatePosition)
            {
                if (this.PositionInterpolator.Count == 0)
                    transaction.AddIfNotNull(GetStartInterpolateTransform(interpolatePosition, interpolateRotation));

                this.PositionInterpolator.Add(owner);
            }

            if (interpolateRotation && this.RotationInterpolator.Count == 0)
            {
                if (this.RotationInterpolator.Count == 0)
                    transaction.AddIfNotNull(GetStartInterpolateTransform(interpolatePosition, interpolateRotation));

                this.RotationInterpolator.Add(owner);
            }

            TransactionHelper.Dispatch(transaction);
        }

        /// <summary>
        /// Notifies <paramref name="owner"/> stops interpolating transform.
        /// Transform interpolation will be stopped if they are no other objects which asked for interpolation.
        /// </summary>
        /// <param name="owner"></param>
        /// <param name="interpolatePosition"></param>
        /// <param name="interpolateRotation"></param>
        public void StopInterpolatingTransform(object owner, bool interpolatePosition = true, bool interpolateRotation = true)
        {
            Transaction transaction = TransactionHelper.Create(true);

            if (interpolatePosition)
            {
                this.PositionInterpolator.Remove(owner);

                if (this.PositionInterpolator.Count == 0)
                    transaction.AddIfNotNull(GetStopInterpolateTransform(interpolatePosition, interpolateRotation));
            }

            if (interpolateRotation && this.RotationInterpolator.Count == 0)
            {
                this.RotationInterpolator.Remove(owner);

                if (this.RotationInterpolator.Count == 0)
                    transaction.AddIfNotNull(GetStopInterpolateTransform(interpolatePosition, interpolateRotation));
            }

            TransactionHelper.Dispatch(transaction);
        }

        private void OnUserActiveInterpolation(UMI3DUser user)
        {
            if (this.PositionInterpolator.Count > 0 || this.RotationInterpolator.Count > 0)
            {
                Transaction transaction = TransactionHelper.Create(true);

                transaction.AddIfNotNull(GetStartInterpolateTransform(this.PositionInterpolator.Count > 0, this.RotationInterpolator.Count > 0, new HashSet<UMI3DUser>() { user }));

                TransactionHelper.Dispatch(transaction);
            }
        }

        #endregion

        #region UMI3D Interaction

        /// <summary>
        /// Declare the use of the Incteractable attached to this Asset. 
        /// Create or delete it if needed.
        /// </summary>
        /// <param name="component">The component which need it</param>
        /// <param name="haveInteraction">state if the component need an Interactable or don't need it anymore</param>
        /// <returns></returns>
        public override UMI3DInteractable DeclareInteraction(object owner, bool haveInteraction, out Operation operation)
        {
            operation = null;
            if (haveInteraction)
            {
                if (this.InteractableUse.Count == 0)
                {
                    if (this.interactable == null)
                    {
                        this.interactable = this.gameObject.AddComponent<UMI3DInteractable>();

                        this.interactable.objectNodeId.SetValue(this.object3D as UMI3DNode);
                        operation = this.interactable.GetLoadEntity();
                    }
                }

                this.InteractableUse.Add(owner);
            }
            else if (this.InteractableUse.Contains(owner))
            {
                this.InteractableUse.Remove(owner);
                if (this.TrackUse.Count == 0 && this.InteractableUse.Count == 0 && this.interactable != null && UMI3DEnvironment.Exists)
                {
                    operation = this.interactable.GetDeleteEntity();
                    Destroy(this.interactable);
                    this.interactable = null;
                }
            }

            return this.interactable;
        }

        public override void DeclareTrackHoverPosition(AbstractComponent component, bool trackHoverPosition, out List<Operation> operations)
        {
            operations = null;
            if (trackHoverPosition)
            {
                if (this.TrackUse.Count == 0)
                {
                    operations = new List<Operation>();
                    if (this.interactable == null)
                    {
                        this.interactable = this.gameObject.AddComponent<UMI3DInteractable>();

                        this.interactable.objectNodeId.SetValue(this.object3D as UMI3DNode);
                        this.interactable.objectNotifyHoverPosition.SetValue(true);
                        this.interactable.objectNotifySubObject.SetValue(true);
                        operations.Add(this.interactable.GetLoadEntity());
                    }
                    else
                    {
                        operations.Add(this.interactable.objectNotifyHoverPosition.SetValue(true));
                        operations.Add(this.interactable.objectNotifySubObject.SetValue(true));
                    }
                }

                this.TrackUse.Add(component);

            }
            else if (this.TrackUse.Contains(component))
            {
                this.TrackUse.Remove(component);
                if (this.TrackUse.Count == 0 && this.InteractableUse.Count == 0 && this.interactable != null)
                {
                    operations = new List<Operation>() { this.interactable.GetDeleteEntity() };
                    Destroy(this.interactable);
                    this.interactable = null;
                }
                else if (this.TrackUse.Count == 0 && this.interactable != null)
                {
                    operations = new List<Operation>() { this.interactable.objectNotifyHoverPosition.SetValue(false), this.interactable.objectNotifySubObject.SetValue(false) };
                }
            }
        }

        #endregion

        #region Components

        public bool HasComponentOfType<ComponentType>() where ComponentType : AbstractComponent
        {
            return this.components.Find(c => c is ComponentType) != null;
        }

        /// <summary>
        /// Add a Component to this asset without checking dependencies and compatibilities
        /// </summary>
        /// <param name="component">The component to add</param>
        /// <returns>state if the operation has succeded</returns>
        public virtual bool ForceAddComponent(AbstractComponent component)
        {
            bool ret = base.AddComponent(component);

            if (ret)
            {
                PlayAPI.OnAssetComponentAdded(this, component);
            }

            return ret;
        }

        /// <summary>
        /// Add a Component to this asset after checking dependencies and compatibilities
        /// </summary>
        /// <param name="component">the component to add</param>
        /// <returns>state if the operation has succeded</returns>
        public override bool AddComponent(AbstractComponent component)
        {
            if (!component.CanBeAddedTo(this))
                return false;

            bool noDuplicateInAsset = component.OverrideOnDuplicate();
            var dependencies = new List<AbstractComponent>(component.GetDependencies());
            var UncompatibleComponent = new List<AbstractComponent>();

            foreach (AbstractComponent c in this.Components)
            {
                if (noDuplicateInAsset && c.GetType() == component.GetType())
                {
                    //Console.Log("The object " + label + " already has a component of type " + component.GetType().ToString() + ", so it won't be added again.", LOG_SEVERITY.Comment);

                    return false;
                }

                if (!c.IsCompatibleWith(component) || !component.IsCompatibleWith(c))
                {
                    UncompatibleComponent.Add(c);
                }

                int index = -1;
                if ((index = dependencies.FindIndex((AbstractComponent abstractComponent) => abstractComponent.GetType().Equals(c.GetType()))) >= 0)
                {
                    dependencies.RemoveAt(index);
                }
            }

            if (UncompatibleComponent.Count > 0 || dependencies.Count > 0)
            {
                Console.Log(new CanNotAddComponent(UncompatibleComponent, dependencies));
                return false;
            }

            bool ret = base.AddComponent(component);

            if (ret)
            {
                PlayAPI.OnAssetComponentAdded(this, component);
            }

            return ret;
        }

        /// <summary>
        /// Remove a Component to this asset after checking dependents
        /// </summary>
        /// <param name="component"></param>
        /// <returns>state if the operation succeded</returns>
        public override bool RemoveComponent(AbstractComponent component)
        {
            if (component.HasDependents())
            {
                Console.Log(new CanNotRemoveWhileHavingDependents(component.GetDependents()));
                return false;
            }

            if (base.RemoveComponent(component))
            {
                Transaction transaction = TransactionHelper.Create(true);

                component.Enabled = false;

                try
                {
                    component.OnClear(transaction);
                }
                catch (Exception ex)
                {
                    Console.LogError($"Error while removing component {component.GetType().Name} from {this.Label}.OnClear failed.", LOG_SEVERITY.High);
                    Debug.LogError(ex);
                }

                this.deltaPositions.Remove(component);
                this.deltaRotations.Remove(component);
                this.deltaScales.Remove(component);
                this.lockPositions.Remove(component);
                this.lockRotations.Remove(component);
                this.lockScale.Remove(component);

                ComputeComponentDeltas();
                transaction.AddIfNotNull(SetPositionRotationScale());
                RecalculateTransformPositionModifiable();
                RecalculateTransformRotationModifiable();
                RecalculateTransformScaleModifiable();

                PlayAPI.OnAssetComponentRemoved(this, component);

                TransactionHelper.Dispatch(transaction);

                return true;
            }

            return false;
        }

        /// <summary>
        /// Returns a Rigidbody for this asset, adds it if required.
        /// </summary>
        /// <param name="component"></param>
        /// <returns></returns>
        public Rigidbody AddRigidbody(AbstractComponent component)
        {
            if (this.RigidbodyUse.Count == 0)
            {
                this.rb = this.gameObject.AddComponent<Rigidbody>();
            }

            this.RigidbodyUse.Add(component);

            return this.rb;
        }

        /// <summary>
        /// Notifies <paramref name="component"/> no longer required a Rigidbody.
        /// </summary>
        /// <param name="component"></param>
        /// <returns></returns>
        public void RemoveRigidbody(AbstractComponent component)
        {
            this.RigidbodyUse.Remove(component);

            if (this.RigidbodyUse.Count == 0)
            {
                Destroy(this.rb);
            }
        }

        #endregion

        #region Hierarchy Modification

        public override bool Add(Listable element, int position = -1)
        {
            bool ret = base.Add(element, position);

            if (ret)
            {
                Transaction transaction = TransactionHelper.Create(true);

                transaction.AddIfNotNull(SetPositionRotationScale());

                TransactionHelper.Dispatch(transaction);

                PlayAPI.OnAssetAddChild(this, element as AbstractAsset);
            }

            return ret;
        }

        public override bool Remove(Listable element, bool updateAPI = true)
        {
            bool ret = base.Remove(element, updateAPI);

            if (ret)
            {
                Transaction transaction = TransactionHelper.Create(true);

                transaction.AddIfNotNull(SetPositionRotationScale());

                TransactionHelper.Dispatch(transaction);

                if (updateAPI)
                    PlayAPI.OnAssetRemoveChild(this, element as AbstractAsset);
            }

            return ret;
        }

        protected override bool SetParent(Listable element, int position = -1, bool updateAPI = true)
        {
            this.transform.localPosition = this.Position;
            this.transform.localRotation = Quaternion.Euler(this.Rotation);
            this.transform.localScale = this.Scale;

            bool ret = base.SetParent(element, position, updateAPI);

            this.position = this.transform.localPosition;
            this.rotation = this.transform.localRotation.eulerAngles;
            this.scale = this.transform.localScale;

            if (ret)
            {
                Transaction transaction = TransactionHelper.Create(true);

                transaction.AddIfNotNull(this.object3D.objectParentId.SetValue((this.parent as AbstractAsset)?.object3D ?? this.transform.parent.GetComponent<UMI3DAbstractNode>()));

                transaction.AddIfNotNull(SetPositionRotationScale());

                if ((element == null) || (element as AbstractAsset).IsVisible())
                    transaction.AddIfNotNull(ShowAsChild());
                else
                    transaction.AddIfNotNull(HideAsChild());

                TransactionHelper.Dispatch(transaction);

                if (updateAPI)
                    PlayAPI.OnAssetParentChanged(this, element as AbstractAsset);
            }

            return ret;
        }

        public override void SetChildPosition(Listable element, int i)
        {
            base.SetChildPosition(element, i);

            PlayAPI.OnAssetPositionAsChildModified(element as AbstractAsset);
        }

        public override void SetPositionAsChild(int i)
        {
            base.SetPositionAsChild(i);

            if (this.parent == null)
            {
                PlayAPI.OnAssetPositionAsChildModified(this);
            }
        }

        #endregion

        #region DataSources

        /// <summary>
        /// Associate a DataSource to this AbstractAsset
        /// </summary>
        /// <param name="dataSource">DataSource to be associated.</param>
        public bool AddDataSource(DataSource dataSource)
        {
            if (!this.dataSources.Contains(dataSource))
            {
                this.dataSources.Add(dataSource);
                PlayAPI.OnAssetDataSourceAdded(this, dataSource);

                return true;
            }

            return false;
        }

        /// <summary>
        /// Remove a DataSource from this AbstractAsset, and inform the components if the DataSource doesn't appear in its parents or not.
        /// </summary>
        /// <param name="dataSource">DataSource to be removed.</param>
        public bool RemoveDataSource(DataSource dataSource, out bool parentHasSameDataSource)
        {
            parentHasSameDataSource = false;

            if (this.dataSources.Contains(dataSource))
            {
                this.dataSources.Remove(dataSource);

                ICollection<DataSource> dtsrcs = GetDataSourcesRecursively();

                parentHasSameDataSource = true;

                if (!dtsrcs.Contains(dataSource))
                {
                    parentHasSameDataSource = false;

                    ICollection<Listable> toCheck = GetChildsRecursive();

                    foreach (Listable listable in toCheck)
                    {
                        if (listable is AbstractAsset)
                        {
                            foreach (AbstractComponent component in (listable as AbstractAsset).components)
                                component.OnDataSourceRemovedFromParents(dataSource);
                        }
                    }
                }

                PlayAPI.OnAssetDataSourceRemoved(this, dataSource);

                return true;
            }

            return false;
        }

        /// <summary>
        /// Get all Datasources associated to this AbstractAsset.
        /// </summary>
        /// <returns>List of DataSources associated to this AbstractAsset.</returns>
        public ICollection<DataSource> GetDataSources()
        {
            return this.dataSources;
        }

        /// <summary>
        /// Get all DataSources associated to this AbstractAsset or his parents.
        /// </summary>
        /// <returns>List of DataSources associated to this AbstractAsset or his parents.</returns>
        public ICollection<DataSource> GetDataSourcesRecursively()
        {
            var lst = new HashSet<DataSource>(this.dataSources);

            if (this.parent != null)
                lst.UnionWith(((AbstractAsset)this.parent).GetDataSourcesRecursively());

            return lst;
        }

        /// <summary>
        /// Get a dataSource.
        /// </summary>
        /// <param name="name">Name of the dataSource.</param>
        /// <returns>The dataSource if found.</returns>
        public DataSource GetDataSource(string name)
        {
            ICollection<DataSource> lst = GetDataSourcesRecursively();

            foreach (DataSource dataSource in lst)
            {
                if (dataSource.name == name)
                    return dataSource;
            }

            return null;
        }

        /// <summary>
        /// Get a dataSource.
        /// </summary>
        /// <param name="id">Id of the dataSource.</param>
        /// <returns>The dataSource if found.</returns>
        public DataSource GetDataSource(int id)
        {
            ICollection<DataSource> lst = GetDataSourcesRecursively();

            foreach (DataSource dataSource in lst)
            {
                if (dataSource.id == id)
                    return dataSource;
            }

            return null;
        }

        #endregion

        #region Diff

        public TwinMemoryDiffModification currentState = null;

        public TwinMemoryDiffModification CurrentState => this.currentState;

        public bool needDeleteDiff = false;

        public bool NeedDeleteDiff { get => this.needDeleteDiff; set => this.needDeleteDiff = value; }

        public virtual TwinMemoryDiffModification GetDiffSave()
        {
            if (this.currentState == null)
            {
                Debug.LogError("Shouldn't pass by here. We should never get a diff save if current state has not been set.");
                return null;
            }

            TwinMemoryDiffModification diffJson = new() { Type = DiffType.Asset };

            if (this.currentState.GetField<bool>("isAlwaysVisible") != this.isAlwaysVisible)
                diffJson.SetField("isAlwaysVisible", this.isAlwaysVisible);

            if (this.currentState.GetField<string>("label") != this.label)
                diffJson.SetField("label", this.label);

            if (this.currentState.GetField<bool>("isVisible") != IsVisibleForMemory())
                diffJson.SetField("isVisible", IsVisibleForMemory());

            if (this.currentState.GetField<bool>("immersiveOnly") != this.immersiveOnly)
                diffJson.SetField("immersiveOnly", this.immersiveOnly);

            if (this.currentState.GetField<bool>("traversable") != this.traversable)
                diffJson.SetField("traversable", this.traversable);

            if (this.currentState.GetField<bool>("partOfNavMesh") != this.partOfNavMesh)
                diffJson.SetField("partOfNavMesh", this.partOfNavMesh);

            if (this.currentState.GetField<float>("posX") != this.Position.x)
                diffJson.SetField("posX", this.Position.x);

            if (this.currentState.GetField<float>("posY") != this.Position.y)
                diffJson.SetField("posY", this.Position.y);

            if (this.currentState.GetField<float>("posZ") != this.Position.z)
                diffJson.SetField("posZ", this.Position.z);

            if (this.currentState.GetField<float>("rotX") != this.Rotation.x)
                diffJson.SetField("rotX", this.Rotation.x);

            if (this.currentState.GetField<float>("rotY") != this.Rotation.y)
                diffJson.SetField("rotY", this.Rotation.y);

            if (this.currentState.GetField<float>("rotZ") != this.Rotation.z)
                diffJson.SetField("rotZ", this.Rotation.z);

            if (this.currentState.GetField<float>("sclX") != this.Scale.x)
                diffJson.SetField("sclX", this.Scale.x);

            if (this.currentState.GetField<float>("sclY") != this.Scale.y)
                diffJson.SetField("sclY", this.Scale.y);

            if (this.currentState.GetField<float>("sclZ") != this.Scale.z)
                diffJson.SetField("sclZ", this.Scale.z);

            // DataSources

            if (!this.currentState.HasField("dataSources") && this.dataSources.Count > 0)
            {
                var res = new List<DataSourceDescription>();

                foreach (DataSource dataSource in this.dataSources)
                {
                    res.Add((new DataSourceDescription()
                    {
                        connectorId = dataSource.connector.connectorId,
                        id = dataSource.id,
                        name = dataSource.name,
                        isThing = (dataSource is GenericThing)
                    }));
                }

                diffJson.SetField("addedDataSources", res);
            }
            else if (this.currentState.HasField("dataSources") && this.dataSources.Count == 0)
            {
                diffJson.SetField("removedDataSources", this.currentState.GetField<List<DataSourceDescription>>("dataSources"));
            }
            else if (this.currentState.HasField("dataSources") && this.dataSources.Count > 0)
            {
                var lst = new List<DataSourceDescription>();

                foreach (DataSourceDescription json in this.currentState.GetField<List<DataSourceDescription>>("dataSources"))
                    lst.Add(json);

                var removedList = new List<DataSourceDescription>();
                var addedList = new List<DataSource>();

                foreach (DataSourceDescription desc in lst)
                {
                    bool found = false;
                    foreach (DataSource dataSource in this.dataSources)
                    {
                        if (dataSource.connector.connectorId == desc.connectorId && dataSource.id == desc.id && dataSource.name == desc.name)
                        {
                            found = true;
                            break;
                        }
                    }

                    if (!found)
                        removedList.Add(desc);
                }

                foreach (DataSource dataSource in this.dataSources)
                {
                    bool found = false;
                    foreach (DataSourceDescription desc in lst)
                    {
                        if (dataSource.connector.connectorId == desc.connectorId && dataSource.id == desc.id && dataSource.name == desc.name)
                        {
                            found = true;
                            break;
                        }
                    }

                    if (!found)
                        addedList.Add(dataSource);
                }

                if (addedList.Count > 0)
                {
                    var res = new List<DataSourceDescription>();

                    foreach (DataSource dataSource in addedList)
                    {
                        res.Add(new DataSourceDescription()
                        {
                            connectorId = dataSource.connector.connectorId,
                            id = dataSource.id,
                            name = dataSource.name,
                            isThing = (dataSource is GenericThing)
                        });
                    }

                    diffJson.SetField("addedDataSources", res);
                }

                if (removedList.Count > 0)
                {
                    var res = new List<DataSourceDescription>();

                    foreach (DataSourceDescription desc in removedList)
                    {
                        res.Add(desc);
                    }

                    diffJson.SetField("removedDataSources", res);
                }
            }

            return diffJson;
        }

        public virtual TwinMemoryDiffModification GetDiffDelete()
        {
            TwinMemoryDiffModification deleteJson = null;

            if (this.NeedDeleteDiff)
            {
                deleteJson = new TwinMemoryDiffModification() { Type = DiffType.Asset };
                deleteJson.SetField("assetId", this.id);
            }

            return deleteJson;
        }

        public virtual List<Operation> ReceiveDiff(TwinMemoryDiffModification diff)
        {
            var operations = new List<Operation>();

            if (diff.HasField("isAlwaysVisible"))
                this.IsAlwaysVisible = diff.GetField<bool>("isAlwaysVisible");

            if (diff.HasField("label"))
                this.Label = diff.GetField<string>("label");

            if (diff.HasField("isVisible"))
            {
                if (diff.GetField<bool>("isVisible"))
                    operations.AddRange(Show());
                else
                    operations.AddRange(Hide());
            }

            if (diff.HasField("immersiveOnly"))
                operations.Add(SetImmersiveOnly(diff.GetField<bool>("immersiveOnly")));

            if (diff.HasField("traversable"))
                operations.Add(SetTraversable(diff.GetField<bool>("traversable")));

            if (diff.HasField("partOfNavMesh"))
                operations.Add(SetPartOfNavMesh(diff.GetField<bool>("partOfNavMesh")));

            if (diff.HasField("posX"))
                operations.Add(SetPosition(new Vector3(diff.GetField<float>("posX"), this.Position.y, this.Position.z)));

            if (diff.HasField("posY"))
                operations.Add(SetPosition(new Vector3(this.Position.x, diff.GetField<float>("posY"), this.Position.z)));

            if (diff.HasField("posZ"))
                operations.Add(SetPosition(new Vector3(this.Position.x, this.Position.y, diff.GetField<float>("posZ"))));

            if (diff.HasField("rotX"))
                operations.Add(SetRotation(new Vector3(diff.GetField<float>("rotX"), this.Rotation.y, this.Rotation.z)));

            if (diff.HasField("rotY"))
                operations.Add(SetRotation(new Vector3(this.Rotation.x, diff.GetField<float>("rotY"), this.Rotation.z)));

            if (diff.HasField("rotZ"))
                operations.Add(SetRotation(new Vector3(this.Rotation.x, this.Rotation.y, diff.GetField<float>("rotZ"))));

            if (diff.HasField("sclX"))
                operations.Add(SetScale(new Vector3(diff.GetField<float>("sclX"), this.Scale.y, this.Scale.z)));

            if (diff.HasField("sclY"))
                operations.Add(SetScale(new Vector3(this.Scale.x, diff.GetField<float>("sclY"), this.Scale.z)));

            if (diff.HasField("sclZ"))
                operations.Add(SetScale(new Vector3(this.Scale.x, this.Scale.y, diff.GetField<float>("sclZ"))));

            if (diff.HasField("addedDataSources"))
            {
                var toAdd = new List<DataSourceDescription>();

                foreach (DataSourceDescription json in this.currentState.GetField<List<DataSourceDescription>>("addedDataSources"))
                    toAdd.Add(json);

                Debug.LogError("Adding a DataSource to do.");
            }

            if (diff.HasField("removedDataSources"))
            {
                var toRemove = new List<DataSourceDescription>();

                foreach (DataSourceDescription json in this.currentState.GetField<List<DataSourceDescription>>("addedDataSources"))
                    toRemove.Add(json);

                Debug.LogError("Removing a DataSource to do.");
            }

            return operations;
        }

        public virtual void SetCurrentState()
        {
            if (this.currentState == null)
                this.currentState = new TwinMemoryDiffModification() { Type = DiffType.Asset };

            this.currentState.SetField("isAlwaysVisible", this.isAlwaysVisible);
            this.currentState.SetField("label", this.label);
            this.currentState.SetField("isVisible", IsVisibleForMemory());
            this.currentState.SetField("immersiveOnly", this.immersiveOnly);
            this.currentState.SetField("traversable", this.traversable);
            this.currentState.SetField("partOfNavMesh", this.partOfNavMesh);
            this.currentState.SetField("posX", this.Position.x);
            this.currentState.SetField("posY", this.Position.y);
            this.currentState.SetField("posZ", this.Position.z);
            this.currentState.SetField("rotX", this.Rotation.x);
            this.currentState.SetField("rotY", this.Rotation.y);
            this.currentState.SetField("rotZ", this.Rotation.z);
            this.currentState.SetField("sclX", this.Scale.x);
            this.currentState.SetField("sclY", this.Scale.y);
            this.currentState.SetField("sclZ", this.Scale.z);

            if (this.currentState.HasField("dataSources") && this.dataSources.Count == 0)
                this.currentState.RemoveField("dataSources");
            else if (this.dataSources.Count > 0)
            {
                var res = new List<DataSourceDescription>();

                foreach (DataSource dataSource in this.dataSources)
                {
                    res.Add((new DataSourceDescription()
                    {
                        connectorId = dataSource.connector.connectorId,
                        id = dataSource.id,
                        name = dataSource.name,
                        isThing = (dataSource is GenericThing)
                    }));
                }

                this.currentState.SetField("dataSources", res);
            }

            this.needDeleteDiff = true;
        }

        #endregion

        #region Utility

        /// <summary>
        /// Get a child part.
        /// </summary>
        /// <param name="name">Name of the searched part.</param>
        /// <returns>The part if found, or null.</returns>
        public Listable GetChildPartWithName(string name)
        {
            var toCheck = new List<Listable>();
            toCheck.AddRange(GetChilds());

            var toCheckBis = new List<Listable>();

            while (toCheck.Count > 0)
            {
                foreach (Listable listable in toCheck)
                {
                    if (listable is GenericPart part)
                    {
                        if (part.Name == name)
                            return listable;
                        else
                            toCheckBis.AddRange((listable as GenericPart).GetChilds());
                    }
                }

                toCheck.Clear();
                toCheck.AddRange(toCheckBis);
                toCheckBis.Clear();
            }

            return null;
        }

        /// <summary>
        /// Behaviour when the preview of the model is loaded.
        /// </summary>
        public void OnPreviewLoaded()
        {

        }

        public override string ToString()
        {
            return $"{GetType().Name} : {this.Label}";
        }

        #endregion
    }
}