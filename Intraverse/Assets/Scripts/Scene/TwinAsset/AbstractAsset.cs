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
        private readonly Dictionary<AbstractComponent, Vector3> deltaPositions = new Dictionary<AbstractComponent, Vector3>();
        private readonly Dictionary<AbstractComponent, Vector3> deltaRotations = new Dictionary<AbstractComponent, Vector3>();
        private readonly Dictionary<AbstractComponent, Vector3> deltaScales = new Dictionary<AbstractComponent, Vector3>();
        private readonly Dictionary<AbstractComponent, Vector3> lockPositions = new Dictionary<AbstractComponent, Vector3>();
        private readonly Dictionary<AbstractComponent, Vector3> lockRotations = new Dictionary<AbstractComponent, Vector3>();
        private readonly Dictionary<AbstractComponent, bool> lockScale = new Dictionary<AbstractComponent, bool>();
        private readonly HashSet<object> InteractableUse = new ();
        private readonly HashSet<AbstractComponent> TrackUse = new HashSet<AbstractComponent>();
        private readonly HashSet<object> RigidbodyUse = new ();
        private readonly HashSet<object> PositionInterpolator = new ();
        private readonly HashSet<object> RotationInterpolator = new ();

        private Vector3 position = Vector3.zero;
        private Vector3 scale = Vector3.one;
        private Vector3 rotation = Vector3.zero;

        private Vector3 componentPosition = Vector3.zero;
        private Vector3 componentScale = Vector3.zero;
        private Vector3 componentRotation = Vector3.zero;

        private Vector3 positionTransformModifiable = Vector3.one;
        private Vector3 rotationTransformModifiable = Vector3.one;
        private bool scaleTransformModifiable = true;

        protected HashSet<DataSource> dataSources = new HashSet<DataSource>();

        private string label;
        public int id;
        public string Name;
        private bool isAlwaysVisible = false;
        private bool immersiveOnly = false;
        private bool traversable = true;
        private bool partOfNavMesh = false;
        private bool blockingInteraction = true;

        private bool failedToLoad = false;
        public bool needPreview = true;

        private bool isVisible = true;
        private bool forcedToHide = false;

        private bool isClickableWhenHidden = false;

        /// <summary>
        /// UMI3DModel associated with this Asset
        /// </summary>
        public UMI3DModel model => object3D as UMI3DModel;
        public UMI3DSubModel subModel => object3D as UMI3DSubModel;
        public UMI3DAbstractNode object3D { get; private set; }


        /// <summary>
        /// UMI3DInteractable associated with this Asset
        /// </summary>
        protected UMI3DInteractable interactable = null;

        /// <summary>
        /// Position of the AbstractAsset without component modification.
        /// </summary>
        public Vector3 Position => position;

        /// <summary>
        /// Rotation of the AbstractAsset without component modification.
        /// </summary>
        public Vector3 Rotation => rotation;

        /// <summary>
        /// Scale of the AbstractAsset without component modification.
        /// </summary>
        public Vector3 Scale => scale;

        /// <summary>
        /// Label of the AbstractAsset.
        /// </summary>
        public string Label
        {
            get => label;

            set
            {
                if (label != value && !string.IsNullOrWhiteSpace(value))
                {
                    label = value;
                    gameObject.name = label;

                    PlayAPI.OnAssetLabelModified(this);
                }
            }
        }

        /// <summary>
        /// Is the AbstractAsset always visible when isolating objects ?
        /// </summary>
        public bool IsAlwaysVisible
        {
            get => isAlwaysVisible;

            set
            {
                if (isAlwaysVisible != value)
                {
                    isAlwaysVisible = value;

                    if (isAlwaysVisible)
                        TwinPlayer.Instance.nonIsolable.Add(id, this);
                    else
                        TwinPlayer.Instance.nonIsolable.Remove(id);

                    PlayAPI.OnAssetAlwaysVisibleModified(this);
                }
            }
        }

        /// <summary>
        /// Immersive only option.
        /// </summary>
        public bool ImmersiveOnly => immersiveOnly;

        /// <summary>
        /// Traversable parameter.
        /// </summary>
        public bool Traversable => traversable;

        /// <summary>
        /// Part of Nav Mesh parameter.
        /// </summary>
        public bool PartOfNavMesh => partOfNavMesh;

        /// <summary>
        /// Traversable parameter.
        /// </summary>
        public bool BlockingInteraction => blockingInteraction;

        /// <summary>
        /// Failed to load the AbstractAsset.
        /// </summary>
        public bool FailedToLoad
        {
            get => failedToLoad;

            set
            {
                if (failedToLoad != value)
                {
                    failedToLoad = value;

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
            var gameObject = new GameObject((name == null) ? typeof(S).Name : name);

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

                resources.variants = variants;
                t.model.objectModel.SetValue(resources);
            }
            foreach (UMI3DLoadableEntity node in gameObject.GetComponentsInChildren<UMI3DLoadableEntity>())
                transaction.AddIfNotNull(node.GetLoadEntity());

            var res = (S)t.SetupInstance(gameObject);
            res.Label = (name == null) ? typeof(S).Name : name;
            res.Name = (name == null) ? typeof(S).Name : name;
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

            if (p != null && !(res is SceneNode))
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

            t.object3D = (obj.GetComponent<UMI3DAbstractNode>() != null) ? (UMI3DAbstractNode)obj.GetComponent<UMI3DAbstractNode>() : (UMI3DAbstractNode)obj.AddComponent<UMI3DNode>();
            switch (t.object3D)
            {
                case UMI3DModel model:
                    model.objectHasCollider.SetValue(true);
                    break;
                case UMI3DSubModel subModel:
                    subModel.objectHasCollider.SetValue(true);
                    break;
            }

            var res = (S)t.SetupInstance(obj);
            res.isVisible = t.object3D.objectActive.GetValue();
            res.Label = (name == null) ? obj.name : name;
            res.Name = (name == null) ? obj.name : name;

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
                var loadOperation = node.GetLoadEntity();
                if (loadOperation != null)
                    operations.Add(loadOperation);
            }
            var setTransformOperation = res.SetPositionRotationScale();
            foreach (var op in setTransformOperation)
            {
                if (op != null)
                    operations.Add(op);
            }

            obj.layer = LayerMask.NameToLayer("Default");

            res.needPreview = false;

            PlayAPI.OnAssetAdded(res);

            if (p != null && !(res is SceneNode))
            {
                if (p.GetComponent<AbstractAsset>() != null)
                    p.GetComponent<AbstractAsset>().Add(res);
            }

            if (res.model != null)
            {
                Operation opTraversable = res.SetTraversable(res.model.isTraversable);
                if (opTraversable != null)
                    operations.Add(opTraversable);
                Operation opNavmesh = res.SetPartOfNavMesh(res.model.isPartOfNavmesh);
                if (opTraversable != null)
                    operations.Add(opNavmesh);
            }
            else if (res.subModel != null)
            {
                Operation opTraversable = res.SetTraversable(res.subModel.isTraversable);
                if (opTraversable != null)
                    operations.Add(opTraversable);
                Operation opNavmesh = res.SetPartOfNavMesh(res.subModel.isPartOfNavmesh);
                if (opTraversable != null)
                    operations.Add(opNavmesh);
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
            List<Operation> operationsToDispatch = new List<Operation>();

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

            if (position != value)
            {
                position = value;
                operation = SetPosition();

                PlayAPI.OnAssetPositionModified(this);
            }

            return operation;
        }

        public Operation SetRotation(Vector3 value)
        {
            Operation operation = null;

            if (rotation != value)
            {
                rotation = value;
                operation = SetRotation();

                PlayAPI.OnAssetRotationModified(this);
            }

            return operation;
        }

        public Operation SetScale(Vector3 value)
        {
            Operation operation = null;

            if (scale != value)
            {
                scale = value;
                operation = SetScale();

                PlayAPI.OnAssetScaleModified(this);
            }

            return operation;
        }

        public Operation SetImmersiveOnly(bool value)
        {
            Operation operation = null;

            if (immersiveOnly != value)
            {
                immersiveOnly = value;

                operation = object3D.objectImmersiveOnly.SetValue(immersiveOnly);

                PlayAPI.OnAssetImmersiveOnlyModified(this);
            }

            return operation;
        }

        public Operation SetTraversable(bool value)
        {
            Operation operation = null;

            if (traversable != value)
            {
                traversable = value;

                if (model != null)
                {
                    model.isTraversable = traversable;
                    operation = model.objectTraversable.SetValue(value);
                }
                if (subModel != null)
                {
                    subModel.isTraversable = traversable;
                    operation = subModel.objectTraversable.SetValue(value);
                }

                PlayAPI.OnAssetTraversableModified(this);
            }

            return operation;
        }

        public Operation SetBlockingInteraction(bool value)
        {
            Operation operation = null;

            if (blockingInteraction != value)
            {
                blockingInteraction = value;

                if (model != null)
                {
                    model.isBlockingInteraction = blockingInteraction;
                    operation = model.objectIsBlockingInteraction.SetValue(value);
                }
                if (subModel != null)
                {
                    subModel.isBlockingInteraction = blockingInteraction;
                    operation = subModel.objectIsBlockingInteraction.SetValue(value);
                }

                PlayAPI.OnAssetBlockingInteractionModified(this);
            }

            return operation;
        }


        public Operation SetPartOfNavMesh(bool value)
        {
            Operation operation = null;

            if (partOfNavMesh != value)
            {
                partOfNavMesh = value;

                if (model != null)
                {
                    model.isPartOfNavmesh = partOfNavMesh;
                    operation = model.objectPartOfNavmesh.SetValue(value);
                }

                if (subModel != null)
                {
                    operation = subModel.objectPartOfNavmesh.SetValue(value);
                    subModel.isPartOfNavmesh = partOfNavMesh;
                }

                PlayAPI.OnAssetPartOfNavMeshModified(this);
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

            List<AbstractComponent> originalComponents = original.components;
            List<AbstractComponent> newComponents = this.components;

            foreach (AbstractComponent componentToCopy in originalComponents)
            {
                AbstractComponent newComponent = newComponents.FirstOrDefault(x => x.GetType() == componentToCopy.GetType());

                if (componentToCopy is ComponentGraph graphComponent)
                {
                    newComponent = new ComponentGraph();
                    this.AddComponent(newComponent);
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
            Transaction transaction = TransactionHelper.Create(true);

            foreach (AbstractComponent component in components)
            {
                component.needDeleteDiff = false;
                component.Enabled = false;
                component.OnClear(transaction, this is SceneNode);
            }

            TransactionHelper.Dispatch(transaction);

            if (TwinPlayer.Instance != null)
            {
                if (this is TwinAsset)
                    TwinPlayer.Instance.RemoveAsset(id);
                else if (this is GenericPart p)
                {
                    TwinPlayer.Instance.RemovePart(id);

                    if (p.Product != null)
                        p.Product.parts.Remove(p);
                }
                else if (this is SceneNode)
                    PlayAPI.OnAssetRemoved(this);
            }

            UMI3DServer.Instance.OnUserActive.RemoveListener(OnUserActiveInterpolation);

            if (this.PositionInterpolator.Count > 0 || this.RotationInterpolator.Count > 0)
                transaction.AddIfNotNull(GetStopInterpolateTransform());

            if (parent != null)
                parent.GetChilds()?.Remove(this);

            TwinMemoryDiff.Instance.AddToDeleteDiff(GetDiffDelete());

            IsDestroyed = true;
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
                foreach (UMI3DLoadableEntity node in gameObject.GetComponentsInChildren<UMI3DLoadableEntity>())
                    transaction.AddIfNotNull(node.GetDeleteEntity());
            }
            catch { }

            TransactionHelper.Dispatch(transaction);

            Destroy(gameObject);
        }

        #endregion

        #region Show/Hide

        /// <summary>
        /// Is the AbstractAsset visible.
        /// </summary>
        /// <returns></returns>
        public bool IsVisible()
        {
            return isVisible && !forcedToHide;
        }

        /// <summary>
        /// Is the AbstractAsset visible. TWINMEMORY ONLY.
        /// </summary>
        /// <returns></returns>
        public bool IsVisibleForMemory()
        {
            return isVisible;
        }

        /// <summary>
        /// Is the AbstractAsset forced to hide by a parent.
        /// </summary>
        /// <returns></returns>
        public bool IsForcedToHide()
        {
            return forcedToHide;
        }

        /// <summary>
        /// Make the AbstractAsset visible if not.
        /// </summary>
        public List<Operation> Show()
        {
            isVisible = true;
            forcedToHide = false;

            var lst = new List<Operation>();

            bool showedParent = false;
            if (parent != null && !(parent as AbstractAsset).IsVisible())
            {
                lst.AddRange((parent as AbstractAsset).ShowAsParent());
                showedParent = true;
            }

            lst.Add(UpdateShownObject());
            PlayAPI.OnAssetVisibleModified(this);

            if (!showedParent)
            {
                foreach (Listable child in childs)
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
            isVisible = true;
            forcedToHide = false;

            var lst = new List<Operation>
            {
                UpdateShownObject()
            };
            PlayAPI.OnAssetVisibleModified(this);

            if (parent != null && !(parent as AbstractAsset).IsVisible())
                lst.AddRange((parent as AbstractAsset).ShowAsParent());

            return lst;
        }

        /// <summary>
        /// Behaviour when one of the AbstractAsset parent is being made visible.
        /// </summary>
        private List<Operation> ShowAsChild()
        {
            var lst = new List<Operation>();

            forcedToHide = false;

            if (isVisible)
            {
                lst.Add(UpdateShownObject());
                PlayAPI.OnAssetVisibleModified(this);

                foreach (Listable child in childs)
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
            isVisible = false;
            forcedToHide = true;

            var lst = new List<Operation>
            {
                UpdateShownObject()
            };
            PlayAPI.OnAssetVisibleModified(this);

            foreach (Listable child in childs)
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
            forcedToHide = true;

            var lst = new List<Operation>
            {
                UpdateShownObject()
            };
            PlayAPI.OnAssetVisibleModified(this);

            foreach (Listable child in childs)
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

            foreach (AbstractComponent component in components)
            {
                if (visible)
                    component.OnCollectionShow();
                else
                    component.OnCollectionHide();
            }

            return object3D.objectActive.SetValue(IsVisibleForMemory());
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
                        forcedToHide = true;
                }
                else
                {
                    transaction.AddIfNotNull(HideAsChild());
                }
            }
            else
            {
                this.isVisible = isVisible;
                forcedToHide = isForcedToHide;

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
            if (!isVisible)
            {
                return isClickableWhenHidden;
            }
            else if (IsForcedToHide())
            {
                return isClickableWhenHidden;
            }
            return true;
        }

        public void SetClickabilityWhenHidden(bool isIt)
        {
            isClickableWhenHidden = isIt;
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

            if (model != null)
            {
                if (user != null)
                    operation = model.objectMaterialsOverrided.SetValue(user, state);
                else
                {
                    operation = model.objectMaterialsOverrided.SetValue(state);

                    PlayAPI.OnAssetMaterialOverrideStateModified(this, state);
                }
            }
            if (subModel != null)
            {
                if (user != null)
                    operation = subModel.objectMaterialsOverrided.SetValue(user, state);
                else
                {
                    operation = subModel.objectMaterialsOverrided.SetValue(state);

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
            if (model != null)
            {
                operations = new List<Operation>();

                if (user != null)
                {
                    operations.Add(model.objectMaterialOverriders.Add(user, materialOverrider));
                    operations.Add(SetMaterialOverrideState(true, user));
                }
                else
                {
                    operations.Add(model.objectMaterialOverriders.Add(materialOverrider));
                    operations.Add(SetMaterialOverrideState(true));

                    PlayAPI.OnAssetMaterialAdded(this, materialOverrider);
                }
            }
            if (subModel != null)
            {
                operations = new List<Operation>();

                if (user != null)
                {
                    operations.Add(subModel.objectMaterialOverriders.Add(user, materialOverrider));
                    operations.Add(SetMaterialOverrideState(true, user));
                }
                else
                {
                    operations.Add(subModel.objectMaterialOverriders.Add(materialOverrider));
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
            if (model != null)
            {
                if (user != null)
                    return model.objectMaterialOverriders.GetValue(user);
                else
                    return model.objectMaterialOverriders.GetValue();
            }
            if (subModel != null)
            {
                List<MaterialOverrider> mats = subModel.parentModel?.objectMaterialOverriders.GetValue();
                if (mats == null)
                {
                    if (user != null)
                        return subModel.objectMaterialOverriders.GetValue(user);
                    else
                        return subModel.objectMaterialOverriders.GetValue();
                }
                else
                {
                    if (user != null)
                        mats.AddRange(subModel.objectMaterialOverriders.GetValue(user));
                    else
                        mats.AddRange(subModel.objectMaterialOverriders.GetValue());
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

            if (model != null)
            {
                operations = new List<Operation>();

                if (setOverrideState && model.objectMaterialOverriders.GetValue().Count == 1 && model.objectMaterialOverriders.GetValue(0) == materialOverrider)
                {
                    if (user != null)
                        operations.Add(SetMaterialOverrideState(false, user));
                    else
                        operations.Add(SetMaterialOverrideState(false));
                }

                if (user != null)
                    operations.Add(model.objectMaterialOverriders.Remove(user, materialOverrider));
                else
                {
                    operations.Add(model.objectMaterialOverriders.Remove(materialOverrider));

                    PlayAPI.OnAssetMaterialRemoved(this, materialOverrider);
                }
            }
            if (subModel != null)
            {
                operations = new List<Operation>();

                if (setOverrideState && subModel.objectMaterialOverriders.GetValue().Count == 1 && subModel.objectMaterialOverriders.GetValue(0) == materialOverrider)
                {
                    if (user != null)
                        operations.Add(SetMaterialOverrideState(false, user));
                    else
                        operations.Add(SetMaterialOverrideState(false));
                }
                if (user != null)
                    operations.Add(subModel.objectMaterialOverriders.Remove(user, materialOverrider));
                else
                {
                    operations.Add(subModel.objectMaterialOverriders.Remove(materialOverrider));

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
            deltaPositions[component] = position;
            deltaRotations[component] = rotation;
            deltaScales[component] = scale;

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
            deltaPositions[component] = position;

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
            deltaRotations[component] = rotation;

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
            deltaScales[component] = scale;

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
            componentPosition = Vector3.zero;
            foreach (Vector3 pos in deltaPositions.Values)
                componentPosition += pos;
        }

        /// <summary>
        /// Compute the new componentRotation property without setting the rotation.
        /// </summary>
        private void ComputeComponentRotation()
        {
            componentRotation = Vector3.zero;
            foreach (Vector3 rot in deltaRotations.Values)
                componentRotation += rot;
        }

        /// <summary>
        /// Compute the new componentScale property without setting the scale.
        /// </summary>
        private void ComputeComponentScale()
        {
            componentScale = Vector3.zero;
            foreach (Vector3 scl in deltaScales.Values)
                componentScale.Scale(scl);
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
            lockPositions[component] = positionLock;

            RecalculateTransformPositionModifiable();
        }

        /// <summary>
        /// Lock rotation axes by the demand of a component.
        /// </summary>
        /// <param name="component">Component that needs to lock a rotation axe.</param>
        /// <param name="rotationLock">Rotation axes to be locked. (ex : vector3(1,0,1) x is locked, z is locked but y isn't) </param>
        public void LockRotation(AbstractComponent component, Vector3 rotationLock)
        {
            lockRotations[component] = rotationLock;

            RecalculateTransformRotationModifiable();
        }

        /// <summary>
        /// Lock the scale by the demand of a component.
        /// </summary>
        /// <param name="component">Component that needs to lock the scale.</param>
        /// <param name="positionLock">Scale to be locked.</param>
        public void LockScale(AbstractComponent component, bool scaleLock)
        {
            lockScale[component] = scaleLock;

            RecalculateTransformScaleModifiable();
        }

        /// <summary>
        /// Recalculate if each axe of the position is modifiable or not.
        /// </summary>
        private void RecalculateTransformPositionModifiable()
        {
            Vector3 v = Vector3.one;
            foreach (Vector3 lck in lockPositions.Values)
            {
                v.x *= 1 - ((lck.x == 0f) ? 0f : 1f);
                v.y *= 1 - ((lck.y == 0f) ? 0f : 1f);
                v.z *= 1 - ((lck.z == 0f) ? 0f : 1f);
            }

            if (v.x != positionTransformModifiable.x || v.y != positionTransformModifiable.y || v.z != positionTransformModifiable.z)
            {
                positionTransformModifiable = v;

                PlayAPI.OnAssetPositionTransformModifiableModified(this);
            }
        }

        /// <summary>
        /// Recalculate if each axe of the rotation is modifiable or not.
        /// </summary>
        private void RecalculateTransformRotationModifiable()
        {
            Vector3 v = Vector3.one;
            foreach (Vector3 lck in lockRotations.Values)
            {
                v.x *= 1 - ((lck.x == 0f) ? 0f : 1f);
                v.y *= 1 - ((lck.y == 0f) ? 0f : 1f);
                v.z *= 1 - ((lck.z == 0f) ? 0f : 1f);
            }

            if (v.x != rotationTransformModifiable.x || v.y != rotationTransformModifiable.y || v.z != rotationTransformModifiable.z)
            {
                rotationTransformModifiable = v;

                PlayAPI.OnAssetRotationTransformModifiableModified(this);
            }
        }

        /// <summary>
        /// Recalculate if the scale is modifiable or not.
        /// </summary>
        private void RecalculateTransformScaleModifiable()
        {
            bool b = true;
            foreach (bool lck in lockScale.Values)
            {
                b = b && !lck;
            }

            if (b != scaleTransformModifiable)
            {
                scaleTransformModifiable = b;

                PlayAPI.OnAssetScaleTransformModifiableModified(this);
            }
        }

        /// <summary>
        /// Returns a vector containing if each position axis is modifiable by the UI.
        /// </summary>
        /// <returns>The vector (x,y,z) with 0 (not available) or 1 (available).</returns>
        public Vector3 IsTransformPositionModifiable()
        {
            return positionTransformModifiable;
        }

        /// <summary>
        /// Returns a vector containing if each rotation axis is modifiable by the UI.
        /// </summary>
        /// <returns>The vector (x,y,z) with 0 (not available) or 1 (available).</returns>
        public Vector3 IsTransformRotationModifiable()
        {
            return rotationTransformModifiable;
        }

        /// <summary>
        /// Returns a boolean containing if the scale is modifiable by the UI.
        /// </summary>
        /// <returns>if the scale is modifiable or not.</returns>
        public bool IsTransformScaleModifiable()
        {
            return scaleTransformModifiable;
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
                transform.localPosition = position;
                transform.position += moveVector;
                return SetPosition(transform.localPosition);
            }
            else
            {
                return SetPosition(Position + moveVector);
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
            transform.localPosition = position + componentPosition;

            return object3D.objectPosition.SetValue(transform.localPosition, forceNotNullOperation);
        }

        /// <summary>
        /// Force the Asset to calculate its rotation according to its default rotation and the component rotation
        /// </summary>
        private Operation SetRotation(bool forceNotNullOperation = false)
        {
            transform.localRotation = Quaternion.Euler(rotation + componentRotation);

            return object3D.objectRotation.SetValue(transform.localRotation, forceNotNullOperation);
        }

        /// <summary>
        /// Force the Asset to calculate its scale according to its default scale and the component scale
        /// </summary>
        private Operation SetScale(bool forceNotNullOperation = false)
        {
            transform.localScale = scale + componentScale;

            return object3D.objectScale.SetValue(transform.localScale, forceNotNullOperation);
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
            List<Operation> operations = new ();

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
                if (InteractableUse.Count == 0)
                {
                    if (interactable == null)
                    {
                        interactable = gameObject.AddComponent<UMI3DInteractable>();

                        interactable.objectNodeId.SetValue(object3D as UMI3DNode);
                        operation = interactable.GetLoadEntity();
                    }
                }
                InteractableUse.Add(owner);
            }
            else if (InteractableUse.Contains(owner))
            {
                InteractableUse.Remove(owner);
                if (TrackUse.Count == 0 && InteractableUse.Count == 0 && interactable != null && UMI3DEnvironment.Exists)
                {
                    operation = interactable.GetDeleteEntity();
                    Destroy(interactable);
                    interactable = null;
                }
            }
            return interactable;
        }

        public override void DeclareTrackHoverPosition(AbstractComponent component, bool trackHoverPosition, out List<Operation> operations)
        {
            operations = null;
            if (trackHoverPosition)
            {
                if (TrackUse.Count == 0)
                {
                    operations = new List<Operation>();
                    if (interactable == null)
                    {
                        interactable = gameObject.AddComponent<UMI3DInteractable>();

                        interactable.objectNodeId.SetValue(object3D as UMI3DNode);
                        interactable.objectNotifyHoverPosition.SetValue(true);
                        interactable.objectNotifySubObject.SetValue(true);
                        operations.Add(interactable.GetLoadEntity());
                    }
                    else
                    {
                        operations.Add(interactable.objectNotifyHoverPosition.SetValue(true));
                        operations.Add(interactable.objectNotifySubObject.SetValue(true));
                    }
                }
                TrackUse.Add(component);

            }
            else if (TrackUse.Contains(component))
            {
                TrackUse.Remove(component);
                if (TrackUse.Count == 0 && InteractableUse.Count == 0 && interactable != null)
                {
                    operations = new List<Operation>() { interactable.GetDeleteEntity() };
                    Destroy(interactable);
                    interactable = null;
                }
                else if (TrackUse.Count == 0 && interactable != null)
                {
                    operations = new List<Operation>() { interactable.objectNotifyHoverPosition.SetValue(false), interactable.objectNotifySubObject.SetValue(false) };
                }
            }
        }

        #endregion

        #region Components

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

            foreach (AbstractComponent c in Components)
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
                component.OnClear(transaction);
                deltaPositions.Remove(component);
                deltaRotations.Remove(component);
                deltaScales.Remove(component);
                lockPositions.Remove(component);
                lockRotations.Remove(component);
                lockScale.Remove(component);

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
            if (RigidbodyUse.Count == 0)
            {
                rb = gameObject.AddComponent<Rigidbody>();
            }

            RigidbodyUse.Add(component); 

            return rb;
        }

        /// <summary>
        /// Notifies <paramref name="component"/> no longer required a Rigidbody.
        /// </summary>
        /// <param name="component"></param>
        /// <returns></returns>
        public void RemoveRigidbody(AbstractComponent component)
        {
            RigidbodyUse.Remove(component);

            if (RigidbodyUse.Count == 0)
            {
                Destroy(rb);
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
            transform.localPosition = Position;
            transform.localRotation = Quaternion.Euler(Rotation);
            transform.localScale = Scale;

            bool ret = base.SetParent(element, position, updateAPI);

            this.position = transform.localPosition;
            this.rotation = transform.localRotation.eulerAngles;
            this.scale = transform.localScale;

            if (ret)
            {
                Transaction transaction = TransactionHelper.Create(true);

                transaction.AddIfNotNull(object3D.objectParentId.SetValue((parent as AbstractAsset)?.object3D ?? transform.parent.GetComponent<UMI3DAbstractNode>()));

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

            if (parent == null)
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
            if (!dataSources.Contains(dataSource))
            {
                dataSources.Add(dataSource);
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

            if (dataSources.Contains(dataSource))
            {
                dataSources.Remove(dataSource);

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
            return dataSources;
        }

        /// <summary>
        /// Get all DataSources associated to this AbstractAsset or his parents.
        /// </summary>
        /// <returns>List of DataSources associated to this AbstractAsset or his parents.</returns>
        public ICollection<DataSource> GetDataSourcesRecursively()
        {
            var lst = new HashSet<DataSource>(dataSources);

            if (parent != null)
                lst.UnionWith(((AbstractAsset)parent).GetDataSourcesRecursively());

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

        public Gfi.Utils.Json.JSONObject currentState = null;
        public Gfi.Utils.Json.JSONObject CurrentState => currentState;

        public bool needDeleteDiff = false;
        public bool NeedDeleteDiff { get => needDeleteDiff; set => needDeleteDiff = value; }

        public virtual Gfi.Utils.Json.JSONObject GetDiffSave()
        {
            if (currentState == null)
            {
                Debug.LogError("Shouldn't pass by here. We should never get a diff save if current state has not been set.");
                return null;
            }

            var diffJson = new Gfi.Utils.Json.JSONObject();

            diffJson.AddField("type", DiffType.Asset.ToString());

            if (currentState.GetField("isAlwaysVisible").b != isAlwaysVisible)
                diffJson.AddField("isAlwaysVisible", isAlwaysVisible);

            if (currentState.GetField("label").str != label)
                diffJson.AddField("label", label);

            if (currentState.GetField("isVisible").b != IsVisibleForMemory())
                diffJson.AddField("isVisible", IsVisibleForMemory());

            if (currentState.GetField("immersiveOnly").b != immersiveOnly)
                diffJson.AddField("immersiveOnly", immersiveOnly);

            if (currentState.GetField("traversable").b != traversable)
                diffJson.AddField("traversable", traversable);

            if (currentState.GetField("partOfNavMesh").b != partOfNavMesh)
                diffJson.AddField("partOfNavMesh", partOfNavMesh);

            if (currentState.GetField("posX").f != Position.x)
                diffJson.AddField("posX", Position.x);

            if (currentState.GetField("posY").f != Position.y)
                diffJson.AddField("posY", Position.y);

            if (currentState.GetField("posZ").f != Position.z)
                diffJson.AddField("posZ", Position.z);

            if (currentState.GetField("rotX").f != Rotation.x)
                diffJson.AddField("rotX", Rotation.x);

            if (currentState.GetField("rotY").f != Rotation.y)
                diffJson.AddField("rotY", Rotation.y);

            if (currentState.GetField("rotZ").f != Rotation.z)
                diffJson.AddField("rotZ", Rotation.z);

            if (currentState.GetField("sclX").f != Scale.x)
                diffJson.AddField("sclX", Scale.x);

            if (currentState.GetField("sclY").f != Scale.y)
                diffJson.AddField("sclY", Scale.y);

            if (currentState.GetField("sclZ").f != Scale.z)
                diffJson.AddField("sclZ", Scale.z);

            // DataSources

            if (!currentState.HasField("dataSources") && dataSources.Count > 0)
            {
                var res = Gfi.Utils.Json.JSONObject.Create(Gfi.Utils.Json.JSONObject.Type.ARRAY);

                foreach (DataSource dataSource in dataSources)
                {
                    res.Add(Gfi.Utils.Json.JsonUtility.PreSerialize(new DataSourceDescription()
                    {
                        connectorId = dataSource.connector.connectorId,
                        id = dataSource.id,
                        name = dataSource.name,
                        isThing = (dataSource is GenericThing)
                    }));
                }

                diffJson.AddField("addedDataSources", res);
            }
            else if (currentState.HasField("dataSources") && dataSources.Count == 0)
            {
                diffJson.AddField("removedDataSources", currentState.GetField("dataSources"));
            }
            else if (currentState.HasField("dataSources") && dataSources.Count > 0)
            {
                var lst = new List<DataSourceDescription>();

                foreach (Gfi.Utils.Json.JSONObject json in currentState.GetField("dataSources").list)
                    lst.Add(Gfi.Utils.Json.JsonUtility.Deserialize(json) as DataSourceDescription);

                var removedList = new List<DataSourceDescription>();
                var addedList = new List<DataSource>();

                foreach (DataSourceDescription desc in lst)
                {
                    bool found = false;
                    foreach (DataSource dataSource in dataSources)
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

                foreach (DataSource dataSource in dataSources)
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
                    var res = Gfi.Utils.Json.JSONObject.Create(Gfi.Utils.Json.JSONObject.Type.ARRAY);

                    foreach (DataSource dataSource in addedList)
                    {
                        res.Add(Gfi.Utils.Json.JsonUtility.PreSerialize(new DataSourceDescription()
                        {
                            connectorId = dataSource.connector.connectorId,
                            id = dataSource.id,
                            name = dataSource.name,
                            isThing = (dataSource is GenericThing)
                        }));
                    }

                    diffJson.AddField("addedDataSources", res);
                }

                if (removedList.Count > 0)
                {
                    var res = Gfi.Utils.Json.JSONObject.Create(Gfi.Utils.Json.JSONObject.Type.ARRAY);

                    foreach (DataSourceDescription desc in removedList)
                    {
                        res.Add(Gfi.Utils.Json.JsonUtility.PreSerialize(desc));
                    }

                    diffJson.AddField("removedDataSources", res);
                }
            }

            return diffJson;
        }

        public virtual Gfi.Utils.Json.JSONObject GetDiffDelete()
        {
            Gfi.Utils.Json.JSONObject deleteJson = null;

            if (NeedDeleteDiff)
            {
                deleteJson = new Gfi.Utils.Json.JSONObject();
                deleteJson.AddField("type", DiffType.Asset.ToString());
                deleteJson.AddField("assetId", id);
            }

            return deleteJson;
        }

        public virtual List<Operation> ReceiveDiff(Gfi.Utils.Json.JSONObject diff)
        {
            var operations = new List<Operation>();

            if (diff.HasField("isAlwaysVisible"))
                IsAlwaysVisible = diff.GetField("isAlwaysVisible").b;

            if (diff.HasField("label"))
                Label = diff.GetField("label").str;

            if (diff.HasField("isVisible"))
            {
                if (diff.GetField("isVisible").b)
                    operations.AddRange(Show());
                else
                    operations.AddRange(Hide());
            }

            if (diff.HasField("immersiveOnly"))
                operations.Add(SetImmersiveOnly(diff.GetField("immersiveOnly").b));

            if (diff.HasField("traversable"))
                operations.Add(SetTraversable(diff.GetField("traversable").b));

            if (diff.HasField("partOfNavMesh"))
                operations.Add(SetPartOfNavMesh(diff.GetField("partOfNavMesh").b));

            if (diff.HasField("posX"))
                operations.Add(SetPosition(new Vector3(diff.GetField("posX").f, Position.y, Position.z)));

            if (diff.HasField("posY"))
                operations.Add(SetPosition(new Vector3(Position.x, diff.GetField("posY").f, Position.z)));

            if (diff.HasField("posZ"))
                operations.Add(SetPosition(new Vector3(Position.x, Position.y, diff.GetField("posZ").f)));

            if (diff.HasField("rotX"))
                operations.Add(SetRotation(new Vector3(diff.GetField("rotX").f, Rotation.y, Rotation.z)));

            if (diff.HasField("rotY"))
                operations.Add(SetRotation(new Vector3(Rotation.x, diff.GetField("rotY").f, Rotation.z)));

            if (diff.HasField("rotZ"))
                operations.Add(SetRotation(new Vector3(Rotation.x, Rotation.y, diff.GetField("rotZ").f)));

            if (diff.HasField("sclX"))
                operations.Add(SetScale(new Vector3(diff.GetField("sclX").f, Scale.y, Scale.z)));

            if (diff.HasField("sclY"))
                operations.Add(SetScale(new Vector3(Scale.x, diff.GetField("sclY").f, Scale.z)));

            if (diff.HasField("sclZ"))
                operations.Add(SetScale(new Vector3(Scale.x, Scale.y, diff.GetField("sclZ").f)));

            if (diff.HasField("addedDataSources"))
            {
                var toAdd = new List<DataSourceDescription>();

                foreach (Gfi.Utils.Json.JSONObject json in currentState.GetField("addedDataSources").list)
                    toAdd.Add(Gfi.Utils.Json.JsonUtility.Deserialize(json) as DataSourceDescription);

                Debug.LogError("Adding a DataSource to do.");
            }

            if (diff.HasField("removedDataSources"))
            {
                var toRemove = new List<DataSourceDescription>();

                foreach (Gfi.Utils.Json.JSONObject json in currentState.GetField("addedDataSources").list)
                    toRemove.Add(Gfi.Utils.Json.JsonUtility.Deserialize(json) as DataSourceDescription);

                Debug.LogError("Removing a DataSource to do.");
            }

            return operations;
        }

        public virtual void SetCurrentState()
        {
            if (currentState == null)
                currentState = new Gfi.Utils.Json.JSONObject();

            currentState.SetField("isAlwaysVisible", isAlwaysVisible);
            currentState.SetField("label", label);
            currentState.SetField("isVisible", IsVisibleForMemory());
            currentState.SetField("immersiveOnly", immersiveOnly);
            currentState.SetField("traversable", traversable);
            currentState.SetField("partOfNavMesh", partOfNavMesh);
            currentState.SetField("posX", Position.x);
            currentState.SetField("posY", Position.y);
            currentState.SetField("posZ", Position.z);
            currentState.SetField("rotX", Rotation.x);
            currentState.SetField("rotY", Rotation.y);
            currentState.SetField("rotZ", Rotation.z);
            currentState.SetField("sclX", Scale.x);
            currentState.SetField("sclY", Scale.y);
            currentState.SetField("sclZ", Scale.z);

            if (currentState.HasField("dataSources") && dataSources.Count == 0)
                currentState.RemoveField("dataSources");
            else if (dataSources.Count > 0)
            {
                var res = Gfi.Utils.Json.JSONObject.Create(Gfi.Utils.Json.JSONObject.Type.ARRAY);

                foreach (DataSource dataSource in dataSources)
                {
                    res.Add(Gfi.Utils.Json.JsonUtility.PreSerialize(new DataSourceDescription()
                    {
                        connectorId = dataSource.connector.connectorId,
                        id = dataSource.id,
                        name = dataSource.name,
                        isThing = (dataSource is GenericThing)
                    }));
                }

                currentState.SetField("dataSources", res);
            }

            needDeleteDiff = true;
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
            return $"{ GetType().Name } : { Label }";
        }

        #endregion
    }
}