using DigitalTwinMaker.Connector;
using Intraverse.Back.Component;
using Newtonsoft.Json;
using System;
using System.Collections;
using System.Collections.Generic;
using umi3d.edk;
using UnityEngine;

namespace DigitalTwinMaker.Scene
{
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Interface | AttributeTargets.Struct)]
    public class ComponentLabel : Attribute
    {
        private string label;

        public ComponentLabel(string label)
        {
            this.label = label;
        }

        public virtual string Label
        {
            get => this.label;

            set => this.label = value;
        }
    }

    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Interface | AttributeTargets.Struct)]
    public class ComponentGizmoAttribute : Attribute
    {
        public string FullGizmoClassName { get; }

        public ComponentGizmoAttribute(string gizmoClassName)
        {
            this.FullGizmoClassName = gizmoClassName;
        }

        public ComponentGizmoAttribute(Type gizmoClassType)
        {
            this.FullGizmoClassName = gizmoClassType?.FullName;
        }
    }

    public class ComponentIconAttribute : Attribute
    {
        public string IconKey { get; }

        public ComponentIconAttribute(string iconKey) => this.IconKey = iconKey;
    }

    public class HiddenComponent : Attribute
    {
        private bool hideAddToAsset;
        private bool hideInAsset;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="hideAddToAsset">If true, component will not be available in asset explorer</param>
        /// <param name="hideInAsset">If true, component not displayed in inspector, not implemented</param>
        public HiddenComponent(bool hideAddToAsset, bool hideInAsset)
        {
            this.hideAddToAsset = hideAddToAsset;
            this.hideInAsset = hideInAsset;
        }

        /// <summary>
        /// If true, component will not be available in asset explorer
        /// </summary>
        public virtual bool HideAddToAsset
        {
            get => this.hideAddToAsset;

            set => this.hideAddToAsset = value;
        }

        /// <summary>
        /// If true, component not displayed in inspector, not implemented
        /// </summary>
        public virtual bool HideInAsset
        {
            get => this.hideInAsset;

            set => this.hideInAsset = value;
        }
    }

    public abstract class AbstractComponent : IDiffSave
    {
        private bool enabled = false;

        [HideProperty]
        public bool Enabled
        {
            get => this.enabled;
            set
            {
                try
                {
                    if (value && !this.enabled)
                        OnEnable();
                    else if (!value && this.enabled)
                        OnDisable();
                }
                catch (Exception ex)
                {
                    Console.LogError($"Error while {(value ? "enabling" : "disabling")} component {GetType().Name}.", LOG_SEVERITY.High);
                    Debug.LogError(ex);
                }

                this.enabled = value;
            }
        }

        public Connector.IAssetComponentConnector Connector = null;
        public Connector.AssetComponentInformation Information = null;

        public int id = -1;

        protected IComponentCollection collection { get; private set; }

        public AbstractComponent()
        {
        }

        /// <summary>
        /// Create an empty component for clonning.
        /// </summary>
        /// <returns>an empty component.</returns>
        protected abstract AbstractComponent Clone_CreateEmptyComponent();

        /// <summary>
        /// Clone the component.
        /// </summary>
        /// <returns>The cloned component.</returns>
        public AbstractComponent Clone()
        {
            AbstractComponent cloned = Clone_CreateEmptyComponent();
            cloned.Connector = this.Connector;
            cloned.Information = this.Information;
            _Clone(cloned);
            return cloned;
        }

        /// <summary>
        /// Clone the component.
        /// </summary>
        /// <returns>The cloned component.</returns>
        public virtual void _Clone(AbstractComponent cloned)
        {
            cloned?.ReceiveMessage(GetInformation());
        }

        public virtual void CopyComponent(AbstractComponent original)
        {
            ReceiveMessage(original.GetInformation());
        }

        /// <summary>
        /// Init this component.
        /// </summary>
        public virtual void Init()
        {
            this.id = TwinPlayer.IdGenerator(this.id);

            TwinPlayer.Instance.AddComponent(this);
            PlayAPI.OnComponentAdded(this);
        }

        /// <summary>
        /// Load Data.
        /// </summary>
        //public abstract void LoadData();

        #region Setter 

        /// <summary>
        /// If<paramref name="field"/>'s value is different form <paramref name="value"/> sets it and notifies PlayAPI.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="field"></param>
        /// <param name="value"></param>
        /// <returns>If value has changed</returns>
        public bool SetValueAndNotifyIfChanged<T>(ref T field, T value)
        {
            bool res = SetValue(ref field, value);

            if (res)
                PlayAPI.OnComponentModified(this);

            return res;
        }

        /// <summary>
        /// If <paramref name="field"/>'s value is different form <paramref name="value"/> sets it.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="field"></param>
        /// <param name="value"></param>
        /// <returns>If value has changed</returns>
        public bool SetValue<T>(ref T field, T value)
        {
            if (field == null && value == null)
            {
                return false;
            }

            if (field == null || !field.Equals(value))
            {
                field = value;

                return true;
            }
            else
            {
                return false;
            }
        }

        /// <summary>
        /// If<paramref name="field"/>'s value is different form <paramref name="value"/> sets it and notifies PlayAPI.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="field"></param>
        /// <param name="value"></param>
        /// <param name="minValue"></param>
        /// <param name="maxValue"></param>
        /// <returns></returns>
        public bool SetValueClampAndNotifyIfChanged<T>(ref T field, T value, T minValue, T maxValue) where T : IComparable
        {
            bool res = SetValueClamp(ref field, value, minValue, maxValue);
            if (res)
                PlayAPI.OnComponentModified(this);

            return res;
        }

        /// <summary>
        /// If <paramref name="field"/>'s value is different form <paramref name="value"/> sets it.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="field"></param>
        /// <param name="value"></param>
        /// <param name="minValue"></param>
        /// <param name="maxValue"></param>
        /// <returns>If value has changed</returns>
        public bool SetValueClamp<T>(ref T field, T value, T minValue, T maxValue) where T : IComparable
        {
            if (value.CompareTo(minValue) < 0)
                value = minValue;
            else if (value.CompareTo(maxValue) > 0)
                value = maxValue;

            return SetValue(ref field, value);
        }

        /// <summary>
        /// Sets a <see cref="ResourceInformation"/> field.
        /// </summary>
        /// <param name="field"></param>
        /// <param name="resourceId"></param>
        /// <param name="onLoadSuccess"></param>
        /// <returns></returns>
        public void SetResource(ResourceInformation previousValue, string resourceId, Action<ResourceInformation> onLoadSuccess)
        {
            if (string.IsNullOrEmpty(resourceId) && previousValue != null)
            {
                onLoadSuccess?.Invoke(null);

                PlayAPI.OnComponentModified(this);

            }
            else if (resourceId != previousValue?.id)
            {
                TwinPlayer.StartCoroutine(SetResourceCoroutine(previousValue, resourceId, onLoadSuccess));
            }
        }

        /// <summary>
        /// Coroutine for <see cref="SetResource(ref ResourceInformation, string, Action{ResourceInformation})"/>.
        /// </summary>
        /// <param name="field"></param>
        /// <param name="resourceId"></param>
        /// <returns></returns>
        private IEnumerator SetResourceCoroutine(ResourceInformation previousValue, string resourceId, Action<ResourceInformation> onLoadSuccess)
        {
            while (TwinPlayer.Instance.IsSceneLoading() || TwinPlayer.Instance.IsSceneDiffLoading())
                yield return null;

            if (LocalLibrary.Instance.resources.TryGetValue(resourceId, out ResourceInformation info))
            {
                onLoadSuccess?.Invoke(info);

                PlayAPI.OnComponentModified(this);

                var resources = new UMI3DResource();

                List<UMI3DResourceFile> variants = new();

                foreach (KeyValuePair<string, string> pair in info.formatPaths)
                {
                    var variant = new UMI3DResourceFile();
                    variant.format = TwinPlayer.GetFormat(pair.Key, System.IO.Path.GetExtension(pair.Value));
                    variant.isLocalFile = true;

                    variant.path = pair.Value;

                    variant.extension = System.IO.Path.GetExtension(pair.Value);

                    variants.Add(variant);
                    LocalLibrary.Instance.TryAddLibraryToVariant(variant);
                }

                resources.variants = variants;

                Transaction transaction = TransactionHelper.Create(true);
                transaction.AddIfNotNull(UMI3DEnvironment.Instance.objectAmbientSkyboxImage.SetValue(resources));
                TransactionHelper.Dispatch(transaction);

            }
        }

        /// <summary>
        /// Helper to set an <see cref="AbstractAsset"/>.
        /// If the asset to set is a <see cref="TwinAsset"/> or a <see cref="GenericProduct"/> only <paramref name="assetId"/> needs to be given.
        /// If the asset to set is a <see cref="GenericPart"/>, <paramref name="associateProductId"/> and <paramref name="partName"/> needs to be given.
        /// </summary>
        /// <param name="success">Returns found asset from other parameters</param>
        /// <param name="assetId"></param>
        /// <param name="associateProductId"></param>
        /// <param name="partName"></param>
        public void SetAbstractAsset(Action<AbstractAsset> success, int assetId, int associateProductId = -1, string partName = "")
        {
            if (assetId == -1 && associateProductId == -1)
            {
                success?.Invoke(null);
                PlayAPI.OnComponentModified(this);

                return;
            }

            TwinPlayer.StartCoroutine(SetAssetCoroutine(success, assetId, associateProductId, partName));
        }

        private IEnumerator SetAssetCoroutine(Action<AbstractAsset> success, int assetId, int associateProductId, string partName)
        {
            while (TwinPlayer.Instance.IsSceneLoading() || TwinPlayer.Instance.IsSceneDiffLoading())
                yield return null;

            AbstractAsset asset = TwinPlayer.Instance.GetAsset(assetId);

            if (asset == null)
            {
                var associatedProduct = TwinPlayer.Instance.GetAsset(associateProductId) as GenericProduct;
                if (associatedProduct != null)
                {
                    asset = associatedProduct.GetChildPartWithName(partName) as AbstractAsset;
                }
                else
                {
                    Debug.LogError(GetType() + ". No product found with id " + associateProductId);
                }
            }

            if (asset == null)
                Debug.LogError("Impossible to set asset of " + GetType() + ". Asset id " + assetId + "; product id " + associateProductId + "; part name " + partName);

            success?.Invoke(asset);

            PlayAPI.OnComponentModified(this);
        }

        #endregion

        /// <summary>
        /// Action to take when the collection is going from invisible to visible.
        /// </summary>
        public virtual void OnCollectionShow()
        {

        }

        /// <summary>
        /// Action to take when the collection is going from visible to invisible.
        /// </summary>
        public virtual void OnCollectionHide()
        {

        }

        public IComponentCollection GetCollection()
        {
            return this.collection;
        }

        /// <summary>
        /// ?
        /// </summary>
        [Obsolete("Deprecated feature : will be removed in 2.11. Should be deleted")]
        public virtual void OnValueChange() { }

        /// <summary>
        /// Behaviour of the component when a DataEntry is refreshed with a new value.
        /// </summary>
        /// <param name="entry">The entry which value changed.</param>
        public virtual void OnDataEntryChange(DataEntry entry)
        {

        }

        /// <summary>
        /// Behaviour of the component when a DataSource is deleted, if it is using it.
        /// </summary>
        /// <param name="dataSource">DataSource removed from the parents of this component.</param>
        public virtual void OnDataSourceRemovedFromParents(DataSource dataSource)
        {

        }

        /// <summary>
        /// Behaviour of the component when a DataEntry is deleted, if it is using it.
        /// </summary>
        /// <param name="entry">DataEntry deleted from the dataSource.</param>
        public virtual void OnDataEntryDeleted(DataEntry entry)
        {

        }

        /// <summary>
        /// Setup this component with a component collection.
        /// </summary>
        /// <param name="collection"></param>
        public virtual void Setup(IComponentCollection collection)
        {
            this.collection = collection;
        }

        /// <summary>
        /// Behaviour when a message is received.
        /// </summary>
        /// <param name="message">The message to read.</param>
        public abstract void ReceiveMessage(AbstractComponentMessage message);

        /// <summary>
        /// Get the information about the component.
        /// </summary>
        /// <returns>The information about the component.</returns>
        public abstract AbstractComponentMessage GetInformation();

        /// <summary>
        /// Does the component is compatible with an other component.
        /// </summary>
        /// <param name="otherComponent">the other component</param>
        /// <returns>True if the other component is compatible with this component</returns>
        public abstract bool IsCompatibleWith(AbstractComponent otherComponent);

        /// <summary>
        /// Can the component be added to the component collection.
        /// </summary>
        /// <param name="collection">The collection the component will be added to.</param>
        /// <returns>If the component can be added to the collection.</returns>
        public virtual bool CanBeAddedTo(IComponentCollection collection)
        {
            return true;
        }

        /// <summary>
        /// Get the dependencies needed by the component
        /// </summary>
        /// <returns></returns>
        public virtual IEnumerable<AbstractComponent> GetDependencies()
        {
            return new List<AbstractComponent>();
        }

        #region dependents

        private readonly HashSet<AbstractComponent> dependents = new();

        /// <summary>
        /// add a Dependent to this component.
        /// </summary>
        /// <param name="component"></param>
        /// <returns></returns>
        protected virtual bool SetDependent(AbstractComponent component)
        {
            return this.dependents.Add(component);
        }

        /// <summary>
        /// remove a dependent from this component.
        /// </summary>
        /// <param name="component"></param>
        /// <returns></returns>
        protected virtual bool RemoveDependent(AbstractComponent component)
        {
            return this.dependents.Remove(component);
        }

        /// <summary>
        /// Get all the dependents of this component.
        /// </summary>
        /// <returns></returns>
        public IEnumerable<AbstractComponent> GetDependents()
        {
            return this.dependents;
        }

        /// <summary>
        /// Does this component has at least one dependent.
        /// </summary>
        /// <returns></returns>
        public bool HasDependents() { return this.dependents.Count > 0; }

        #endregion

        #region dependencies

        private readonly HashSet<AbstractComponent> dependencies = new();

        /// <summary>
        /// Add a dependecy instance in the dependencies and inform it it has a dependent.
        /// </summary>
        /// <param name="component"></param>
        /// <returns></returns>
        public virtual bool SetDependencies(AbstractComponent component)
        {
            component.SetDependent(this);
            return this.dependencies.Add(component);
        }

        #endregion

        /// <summary>
        /// Clear function called when the component is deleted.
        /// </summary>
        public virtual void OnClear(Transaction transaction, bool notifyPlayAPI = true)
        {
            if (this.dependents.Count > 0)
            {
                Console.Log(new ShouldNotHaveReachThisLine("The dependencies instance list should be empty at this point.", new System.Diagnostics.StackTrace()));
            }

            foreach (AbstractComponent c in this.dependencies)
            {
                c.RemoveDependent(this);
            }

            this.dependencies.Clear();

            if (TwinPlayer.Instance != null)
                TwinPlayer.Instance.RemoveComponent(this.id);
            if (notifyPlayAPI)
                PlayAPI.OnComponentRemoved(this);

            TwinMemoryDiff.Instance.AddToDeleteDiff(GetDiffDelete());
        }

        /// <summary>
        /// Call when a component switch from <see cref="Enabled"/> equals false to true.
        /// </summary>
        protected virtual void OnEnable()
        {

        }

        /// <summary>
        /// Call when a component swicth from <see cref="Enabled"/> equals true to false.
        /// </summary>
        protected virtual void OnDisable()
        {

        }

        public bool IsMultiEditable()
        {
            return (this is IMultiEditable);
        }

        public bool OverrideOnDuplicate()
        {
            return (this is IOverrideOnDuplicate);
        }

        #region DataSource and DataEntries Utilitary

        #region DataSource and DataEntries

        protected void SetDataSource(int dataSourceId, DataEntry relativeComponentEntry, Action<DataSource> setDataSource, Action setEntryNull)
        {
            DataSource dtsrc = ((AbstractAsset)this.collection).GetDataSource(dataSourceId);

            if (dtsrc != null)
            {
                setDataSource.Invoke(dtsrc);
                if (relativeComponentEntry != null)
                {
                    relativeComponentEntry.UnSubscribe(this);
                    setEntryNull.Invoke();
                }

                OnDataEntryChange(null);

                PlayAPI.OnComponentModified(this);
            }
        }

        protected void SetDataSource(int dataSourceId, IEnumerable<DataEntry> relativeComponentEntries, Action<DataSource> setDataSource, Action setEntriesNull)
        {
            DataSource dtsrc = ((AbstractAsset)this.collection).GetDataSource(dataSourceId);

            if (dtsrc != null)
            {
                setDataSource.Invoke(dtsrc);
                foreach (DataEntry relativeComponentEntry in relativeComponentEntries)
                    relativeComponentEntry?.UnSubscribe(this);

                setEntriesNull.Invoke();

                OnDataEntryChange(null);

                PlayAPI.OnComponentModified(this);
            }
        }

        protected void SetDataEntry(DataSource dataSource, string dataEntryName, DataEntry relativeComponentEntry, Action<DataEntry> setDataEntry)
        {
            if (dataSource != null)
            {
                DataEntry entry = dataSource.GetEntry(dataEntryName);

                if (entry != null)
                {
                    relativeComponentEntry?.UnSubscribe(this);

                    setDataEntry.Invoke(entry);
                    entry.Subscribe(this);

                    OnDataEntryChange(entry);

                    PlayAPI.OnComponentModified(this);
                }
            }
        }

        #endregion

        #region DataSource and DataEntry removed

        protected void OnDataSourceRemoved(DataSource currentDataSource, DataSource removedDataSource, DataEntry relativeComponentEntry, Action<DataSource> setDataSource, Action setEntryNull)
        {
            if (currentDataSource == removedDataSource)
            {
                setDataSource.Invoke(null);

                if (relativeComponentEntry != null)
                {
                    relativeComponentEntry.UnSubscribe(this);
                    setEntryNull.Invoke();

                    OnDataEntryChange(null);
                }

                PlayAPI.OnComponentModified(this);
            }
        }

        protected void OnDataSourceRemoved(DataSource currentDataSource, DataSource removedDataSource, IEnumerable<DataEntry> relativeComponentEntries, Action<DataSource> setDataSource, Action setEntriesNull)
        {
            if (currentDataSource == removedDataSource)
            {
                setDataSource.Invoke(null);

                foreach (DataEntry relativeComponentEntry in relativeComponentEntries)
                    relativeComponentEntry?.UnSubscribe(this);

                setEntriesNull.Invoke();

                OnDataEntryChange(null);

                PlayAPI.OnComponentModified(this);
            }
        }

        protected void OnDataEntryRemoved(DataEntry currentDataEntry, DataEntry removedDataEntry, Action setEntryNull)
        {
            if (currentDataEntry == removedDataEntry && currentDataEntry != null)
            {
                currentDataEntry.UnSubscribe(this);

                setEntryNull.Invoke();

                OnDataEntryChange(null);

                PlayAPI.OnComponentModified(this);
            }
        }

        #endregion

        #region DataSource and DataEntry when loading save

        //private Dictionary<int, List<Action<DataSource>>> dataSourceWaitList = null;
        //private Dictionary<string, List<Action<DataEntry>>> dataEntryWaitList = null;

        protected void SetDataSourceOnSave(int dataSourceId, DataEntry relativeComponentEntry, Action<DataSource> setDataSource, Action setEntryNull, Action onDataSourceLoaded)
        {
            DataSource dtsrc = ((AbstractAsset)this.collection).GetDataSource(dataSourceId);

            if (dtsrc != null)
            {
                setDataSource.Invoke(dtsrc);
                if (relativeComponentEntry != null)
                {
                    relativeComponentEntry.UnSubscribe(this);
                    setEntryNull.Invoke();
                }

                OnDataEntryChange(null);

                PlayAPI.OnComponentModified(this);

                onDataSourceLoaded.Invoke();
            }
            else
            {
                Action<DataSource> callback = (DataSource dt) =>
                {
                    if (((AbstractAsset)this.collection).GetDataSource(dataSourceId) != null)
                    {
                        setDataSource.Invoke(dt);
                        if (relativeComponentEntry != null)
                        {
                            relativeComponentEntry.UnSubscribe(this);
                            setEntryNull.Invoke();
                        }

                        OnDataEntryChange(null);

                        PlayAPI.OnComponentModified(this);

                        onDataSourceLoaded.Invoke();
                    }
                    else
                    {
                        Console.Log("Parents of the component doesn't have the DataSource when loading a DataSource from a Save.", LOG_SEVERITY.Comment);
                    }
                };
                /*
                if (dataSourceWaitList == null)
                    dataSourceWaitList = new Dictionary<int, List<Action<DataSource>>>();
                if (!dataSourceWaitList.ContainsKey(dataSourceId))
                    dataSourceWaitList.Add(dataSourceId, new List<Action<DataSource>>());

                dataSourceWaitList[dataSourceId].Add(callback);
                */
                TwinPlayer.Instance.WaitForDataSource(dataSourceId, callback);
            }
        }

        protected void SetDataSourceOnSave(int dataSourceId, IEnumerable<DataEntry> relativeComponentEntries, Action<DataSource> setDataSource, Action setEntriesNull, Action onDataSourceLoaded)
        {
            DataSource dtsrc = ((AbstractAsset)this.collection).GetDataSource(dataSourceId);

            if (dtsrc != null)
            {
                setDataSource.Invoke(dtsrc);
                foreach (DataEntry relativeComponentEntry in relativeComponentEntries)
                    relativeComponentEntry?.UnSubscribe(this);

                setEntriesNull.Invoke();

                OnDataEntryChange(null);

                PlayAPI.OnComponentModified(this);

                onDataSourceLoaded.Invoke();
            }
            else
            {
                Action<DataSource> callback = (DataSource dt) =>
                {
                    if (((AbstractAsset)this.collection).GetDataSource(dt.id) != null)
                    {
                        setDataSource.Invoke(dtsrc);
                        foreach (DataEntry relativeComponentEntry in relativeComponentEntries)
                            relativeComponentEntry?.UnSubscribe(this);

                        setEntriesNull.Invoke();

                        OnDataEntryChange(null);

                        PlayAPI.OnComponentModified(this);

                        onDataSourceLoaded.Invoke();
                    }
                    else
                    {
                        Console.Log("Parents of the component doesn't have the DataSource when loading a DataSource from a Save.", LOG_SEVERITY.Comment);
                    }
                };
                /*
                if (dataSourceWaitList == null)
                    dataSourceWaitList = new Dictionary<int, List<Action<DataSource>>>();
                if (!dataSourceWaitList.ContainsKey(dataSourceId))
                    dataSourceWaitList.Add(dataSourceId, new List<Action<DataSource>>());

                dataSourceWaitList[dataSourceId].Add(callback);
                */
                TwinPlayer.Instance.WaitForDataSource(dataSourceId, callback);
            }
        }

        protected void SetDataEntryOnSave(DataSource dataSource, string dataEntryName, DataEntry relativeComponentEntry, Action<DataEntry> setDataEntry)
        {
            if (dataSource != null)
            {
                DataEntry entry = dataSource.GetEntry(dataEntryName);

                if (entry != null)
                {
                    relativeComponentEntry?.UnSubscribe(this);

                    setDataEntry.Invoke(entry);
                    entry.Subscribe(this);

                    OnDataEntryChange(entry);

                    PlayAPI.OnComponentModified(this);
                }
                else
                {
                    Action<DataEntry> callback = (DataEntry entry2) =>
                    {
                        relativeComponentEntry?.UnSubscribe(this);

                        setDataEntry.Invoke(entry2);
                        entry2.Subscribe(this);

                        OnDataEntryChange(entry2);

                        PlayAPI.OnComponentModified(this);
                    };
                    /*
                    if (dataEntryWaitList == null)
                        dataEntryWaitList = new Dictionary<string, List<Action<DataEntry>>>();
                    if (!dataEntryWaitList.ContainsKey(dataEntryName))
                        dataEntryWaitList.Add(dataSource.id + "§" + dataEntryName, new List<Action<DataEntry>>());

                    dataEntryWaitList[dataEntryName].Add(callback);
                    */
                    dataSource.WaitForDataEntry(dataEntryName, callback);
                }
            }
        }

        #endregion

        #endregion

        #region Diff

        public TwinMemoryDiffModification currentState = null;

        public TwinMemoryDiffModification CurrentState => this.currentState;

        public bool needDeleteDiff = false;

        [HideProperty]
        public bool NeedDeleteDiff { get => this.needDeleteDiff; set => this.needDeleteDiff = value; }

        private Intraverse.Back.Memory.NewtonsoftSaveSerializer serializer = new(null);

        public virtual TwinMemoryDiffModification GetDiffSave()
        {
            if (this.currentState == null)
            {
                Debug.LogError("Shouldn't pass by here. We should never get a diff save if current state has not been set.");
                return null;
            }

            var diffJson = new TwinMemoryDiffModification { Type = DiffType.Component };
            int diffs = 0;

            diffJson.SetField("componentId", this.id);

            string currentInformation = JsonConvert.SerializeObject(GetInformation(), this.serializer.SerializationSettings);
            string currentStateInformation = JsonConvert.SerializeObject(this.currentState.GetField<AbstractComponentMessage>("information"), this.serializer.SerializationSettings);
            //we should compare differently ...
            if (currentInformation.ToString().CompareTo(currentStateInformation) != 0 && ++diffs >= 0)
                diffJson.SetField("information", GetInformation());

            return (diffs > 0) ? diffJson : null;
        }

        public virtual TwinMemoryDiffModification GetDiffDelete()
        {
            TwinMemoryDiffModification deleteJson = null;

            if (this.NeedDeleteDiff)
            {
                deleteJson = new TwinMemoryDiffModification { Type = DiffType.Component };
                deleteJson.SetField("componentId", this.id);
            }

            return deleteJson;
        }

        public virtual List<Operation> ReceiveDiff(TwinMemoryDiffModification diff)
        {
            var operations = new List<Operation>();

            if (diff.HasField("information"))
                ReceiveMessage(diff.GetField<AbstractComponentMessage>("information"));

            return operations;
        }

        public virtual void SetCurrentState()
        {
            if (this.currentState == null)
                this.currentState = new TwinMemoryDiffModification { Type = DiffType.Component };

            this.currentState.SetField("information", GetInformation());

            this.needDeleteDiff = true;
        }

        #endregion
    }
}