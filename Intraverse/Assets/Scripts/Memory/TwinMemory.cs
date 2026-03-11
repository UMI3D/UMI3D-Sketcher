using DigitalTwinMaker.Connector;
using DigitalTwinMaker.MaterialAsset;
using DigitalTwinMaker.Scene;
using DigitalTwinMaker.ScriptableObjectAsset;
using Dreamtime.Modding.Import;
using Gfi.Utils.Json;
using Intraverse.EventModule.Common;
using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Implementation.Controller;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace DigitalTwinMaker
{
    [Serializable]
    public class TwinMemory : MonoBehaviour
    {
        [HideInInspector] public ProjectType projectType = ProjectType.VR;

        [HideInInspector] public IUMI3DManagementService.UMI3DServerSettings serverSettings = new();

        [HideInInspector] public AssetInstance sceneNode = null;
        [HideInInspector] public List<AssetInstance> rootAssetList = new();
        [HideInInspector] public List<RequiredConnector> requiredConnectors = new();
        [HideInInspector] public List<ResourceInformation> resourcesList = new();
        [HideInInspector] public List<LayerDescription> layerList = new();
        [HideInInspector] public List<ViewDescription> viewList = new();
        [HideInInspector] public string eventModuleData = "";
        [HideInInspector] public string graphEditorSave = "";
        [HideInInspector] public List<AssetMaterialAssetInformation> Materials = new();
        [HideInInspector] public List<AssetScriptableObjectAssetInformation> ScriptableObjects = new();
        [HideInInspector] public JsonEntity UISave = new();

        [HideInInspector] public float nextTimeCheck = 0f;

        public static TwinMemory currentTwinMemory;

        private readonly Dictionary<IConnector, List<DataSource>> dataSources = new();
        private readonly HashSet<DataSource> dataSourceEntriesLoaded = new();

        // Start is called before the first frame update
        private void Start()
        {
            currentTwinMemory = this;
        }

        public void ClearMemory()
        {
            this.rootAssetList.Clear();
            this.requiredConnectors.Clear();
            this.resourcesList.Clear();
            this.layerList.Clear();
        }

        #region Load Memory

        private int progressCount;
        private int progressTotal;

        /// <summary>
        /// Contains all components and their data of the current loaded save.
        /// </summary>
        private List<(AbstractComponent, AbstractComponentMessage)> componentsData = new();

        public void LoadSceneFromMemory(Transform root, TwinData data, ITwinReader reader)
        {
            StartCoroutine(Load(root, data, reader));
        }

        public IEnumerator Load(Transform root, TwinData data, ITwinReader reader)
        {
            this.progressCount = 0;
            this.progressTotal = 0;
            this.componentsData.Clear();

            reader.ReadToTwinMemoryFirstPass(data, this);

            this.dataSources.Clear();
            this.dataSourceEntriesLoaded.Clear();

            TwinPlayer.Instance.projectType = this.projectType;

            if (Application.isBatchMode)
                Debug.Log("Servers settings are not loaded from save in batchmode, they are read from command line parameters");
            else
                TwinPlayer.Instance.SetUMI3DSettings(this.serverSettings);

            PlayAPI.OnLoadingProgress("Loading Save (UI)..", 0);

            PlayAPI.OnUILoaded(this.UISave);

            PlayAPI.OnLoadingProgress("Loading Save (Local Resources)..", 10);

            yield return LoadResources();

            PlayAPI.OnLoadingProgress("Loading Save (Connectors)..", 30);

            yield return LoadConnectorsFromMemory(() =>
            {
                reader.ReadToTwinMemorySecondPass(data, this);

                PlayAPI.OnLoadingProgress("Loading Save (Events)..", 35);
                LoadEvents();

                PlayAPI.OnLoadingProgress("Loading Save (Layers)..", 40);
                LoadLayers();

                PlayAPI.OnLoadingProgress("Loading Save (Views)..", 50);
                LoadViews();

                PlayAPI.OnLoadingProgress("Loading Save (Materials)..", 60);
                LoadMaterials();

                PlayAPI.OnLoadingProgress("Loading Save (ScriptableObjects)..", 65);
                LoadScriptableObjects();

                PlayAPI.OnLoadingProgress("Loading Save (Assets)..", 70);

                StartCoroutine(CheckIfFinished());
                StartCoroutine(UpdateNextTimeCheck());
                StartCoroutine(LoadAssetsFromMemory(this.sceneNode, this.rootAssetList, root));
            });
        }

        public IEnumerator CheckIfFinished()
        {
            yield return null;

            do
            {
                yield return null;
            } while (this.progressCount < this.progressTotal);

            LoadComponentData();

            LoadGraphEditor();

            LocalLibrary.Instance.CheckResourcesWithoutDefault();

            PlayAPI.OnProjectLoadFinished(this.projectType);
        }

        private void LoadComponentData()
        {
            foreach ((AbstractComponent component, AbstractComponentMessage information) in this.componentsData)
                component.ReceiveMessage(information);
        }

        public IEnumerator UpdateNextTimeCheck()
        {
            this.nextTimeCheck = Time.realtimeSinceStartup + TwinPlayer.timeStuckOnCoroutine;

            yield return null;

            do
            {
                this.nextTimeCheck = Time.realtimeSinceStartup + TwinPlayer.timeStuckOnCoroutine;
                PlayAPI.OnLoadingProgress($"Loading Save (Assets {this.progressCount}/{this.progressTotal})..", 70);

                yield return null;
            } while (this.progressCount < this.progressTotal);
        }

        public IEnumerator LoadResources()
        {
            float nextTimeCheck = Time.realtimeSinceStartup + TwinPlayer.timeStuckOnCoroutine;

            foreach (ResourceInformation resource in this.resourcesList)
            {
                resource.SetupFromMemory();
                LocalLibrary.Instance.AddResource(resource);

                if (Time.realtimeSinceStartup >= nextTimeCheck)
                {
                    yield return null;

                    nextTimeCheck = Time.realtimeSinceStartup + TwinPlayer.timeStuckOnCoroutine;
                }
            }
        }

        public void LoadLayers()
        {
            foreach (LayerDescription layerDescription in this.layerList)
            {
                if (layerDescription is ConnectorLayerDescription description)
                {
                    var connector = ConnectorManager.Instance.GetConnector(description.connectorId) as IPlmConnector;
                    _ = new ConnectorLayer(layerDescription.name, connector, layerDescription.id);
                }
                else
                {
                    _ = new Layer(layerDescription.name, layerDescription.id);
                }
            }
        }

        public void LoadViews()
        {
            foreach (ViewDescription viewDescription in this.viewList)
            {
                var view = new View(viewDescription.name, viewDescription.id);

                ViewNode node = LoadViewNode(viewDescription.root);

                view.SetRoot(node);
            }
        }

        public ViewNode LoadViewNode(ViewNodeDescription nodeDescription)
        {
            if (nodeDescription == null)
                return null;

            var viewNode = new ViewNode(nodeDescription.name, nodeDescription.type, nodeDescription.id);

            switch (viewNode.type)
            {
                case ViewNode.NODE_TYPE.Custom:
                    int layerId = ((CustomViewNodeDescription)nodeDescription).layerId;

                    if (layerId != -1)
                    {
                        Layer layer = TwinPlayer.Instance.GetLayer(layerId);

                        viewNode.SetCustomLayer(layer);
                    }

                    break;
                case ViewNode.NODE_TYPE.Imported:
                    string connectorId = ((ImportedViewNodeDescription)nodeDescription).connectorId;

                    if (connectorId != "")
                    {
                        var connector = ConnectorManager.Instance.GetConnector(connectorId) as IPlmConnector;
                        string layerName = ((ImportedViewNodeDescription)nodeDescription).layerName;

                        ConnectorLayer connectorLayer = TwinPlayer.Instance.GetLayer(connector, layerName);

                        viewNode.SetImportedLayer(connectorLayer);
                    }

                    break;
                case ViewNode.NODE_TYPE.SQL:
                    string sql = ((SqlViewNodeDescription)nodeDescription).sql;

                    viewNode.SetSQLRequest(sql);

                    break;
            }

            foreach (ViewNodeDescription childNodeDescription in nodeDescription.childs)
            {
                viewNode.AddNode(LoadViewNode(childNodeDescription));
            }

            return viewNode;
        }

        public IEnumerator LoadConnectorsFromMemory(Action callback)
        {
            int testsToDo = 0;
            int testsDone = 0;
            int connectorErrors = 0;
            int errors = 0;

            foreach (RequiredConnector reqConnector in this.requiredConnectors)
            {
                if (reqConnector.id != TwinPlayer.stdAssetId)
                {
                    var connector = (IConnector)ConnectorCreator.CreateConnector(reqConnector.connectorType, reqConnector.id, reqConnector.ConnectorVersion, reqConnector.CreationInfo);
                    // TODO tester si la connection est bien établie

                    if (connector == null)
                    {
                        connectorErrors++;
                        PlayAPI.Log("Connector " + reqConnector.id + " could not be loaded on save loading.", LOG_SEVERITY.Medium);
                    }
                    else
                    {
                        if (connector is IAssetConnector assetConnector)
                        {
                            testsToDo++;
                            StartCoroutine(assetConnector.GetAssets((List<AssetInformation> lst) =>
                            {
                                testsDone++;
                            },
                            (WebRequestError err) =>
                            {
                                testsDone++;
                                errors++;
                            }));
                        }

                        if (connector is IPlmConnector plmConnector)
                        {
                            testsToDo++;
                            StartCoroutine(plmConnector.GetProducts((List<ProductInformation> lst) =>
                            {
                                testsDone++;
                            },
                            (WebRequestError err) =>
                            {
                                testsDone++;
                                errors++;
                            }));
                        }
                    }
                }
            }

            do // Need to do 1 yield return so that TwinPlayer has time to call LoadStandardConnectors()
            {
                yield return null;
            }
            while (testsDone < testsToDo);

            callback();
        }

        private IEnumerator LoadAssetsFromMemory(AssetInstance scene, List<AssetInstance> assetList, Transform parent)
        {
            if (scene != null)
            {
                this.progressTotal++;
                bool working = true;

                SceneNode sceneNode = AbstractAsset.CreateOn<SceneNode>(TwinPlayer.Instance.root.gameObject);

                SetScene(sceneNode, scene);

                StartCoroutine(SetAssetDataSources(sceneNode, scene.dataSourceList, () =>
                {
                    SetAssetComponents(sceneNode, scene.components, false);

                    working = false;
                    this.progressCount++;
                }));

                while (working)
                {
                    yield return null;
                }

                TwinPlayer.Instance.SetupSceneNode(sceneNode);
            }
            else
            {
                this.progressTotal++;

                SceneNode sceneNode = AbstractAsset.CreateOn<SceneNode>(TwinPlayer.Instance.root.gameObject);

                TwinPlayer.Instance.SetupSceneNode(sceneNode);

                this.progressCount++;
            }

            foreach (AssetInstance rootAsset in assetList)
            {
                this.progressTotal++;

                var assetConnector = (IAssetConnector)ConnectorManager.Instance.GetConnector(rootAsset.connectorId);
                StartCoroutine(LoadAssetInSceneFromConnector(assetConnector, parent, rootAsset, false));

                // TODO tester si la connection est bien établie et gérer les erreurs 
            }
        }

        public void LoadAssetFromMemory(AssetInstance asset, TwinAsset parent, bool setComponentData)
        {
            this.progressTotal++;

            var assetConnector = (IAssetConnector)ConnectorManager.Instance.GetConnector(asset.connectorId);

            if (asset.parentAssetID != -1)
                StartCoroutine(LoadAssetInSceneFromConnector(assetConnector, parent.transform, asset, setComponentData));
            else
            {
                var part = parent.GetChildPartWithName(asset.parentAssetName) as GenericPart;

                if (part != null)
                    StartCoroutine(LoadAssetInSceneFromConnector(assetConnector, part.transform, asset, setComponentData));
                else
                {
                    Console.Log("Parent (GenericPart) with name <b>" + asset.parentAssetName + "</b> could not be found. Moved to root of part's container.", LOG_SEVERITY.Medium);
                    StartCoroutine(LoadAssetInSceneFromConnector(assetConnector, parent.transform, asset, setComponentData));
                }
            }
        }

        private void SetScene(SceneNode scene, AssetInstance assetInstance)
        {
            scene.Label = assetInstance.label;
            scene.IsAlwaysVisible = assetInstance.isAlwaysVisible;
            scene.SetImmersiveOnly(assetInstance.immersiveOnly);
            scene.SetTraversable(assetInstance.traversable);
            scene.SetPartOfNavMesh(assetInstance.partOfNavMesh);
            scene.SetBlockingInteraction(assetInstance.blockingInteraction);

            scene.SetPosition((Vector3)assetInstance.pos);
            scene.SetRotation((Vector3)assetInstance.rot);
            scene.SetScale((Vector3)assetInstance.scale);

            if (assetInstance.isHidden)
                scene.Hide();
        }

        private void SetAsset(TwinAsset asset, AssetInstance assetInstance)
        {
            asset.IsNew = false;
            asset.Label = assetInstance.label;
            asset.IsAlwaysVisible = assetInstance.isAlwaysVisible;
            asset.SetImmersiveOnly(assetInstance.immersiveOnly);
            asset.SetTraversable(assetInstance.traversable);
            asset.SetPartOfNavMesh(assetInstance.partOfNavMesh);
            asset.SetBlockingInteraction(assetInstance.blockingInteraction);

            asset.SetPosition((Vector3)assetInstance.pos);
            asset.SetRotation((Vector3)assetInstance.rot);
            asset.SetScale((Vector3)assetInstance.scale);

            if (assetInstance.isHidden)
                asset.Hide();
        }

        private void SetAssetParts(TwinAsset asset, List<AssetInstance> partsToModify)
        {
            foreach (AssetInstance instance in partsToModify)
            {
                var part = (GenericPart)asset.GetChildPartWithName(instance.name);

                if (part != null)
                {
                    part.Label = instance.label;
                    part.IsAlwaysVisible = instance.isAlwaysVisible;
                    part.SetImmersiveOnly(instance.immersiveOnly);
                    part.SetTraversable(instance.traversable);
                    part.SetPartOfNavMesh(instance.partOfNavMesh);
                    part.SetBlockingInteraction(instance.blockingInteraction);

                    if (instance.parentAssetName != "" && ((part.GetParent() is TwinAsset) || ((part.GetParent() is GenericPart) && ((part.GetParent() as GenericPart).Name != instance.parentAssetName))))
                    {
                        Listable newParent = asset.GetChildPartWithName(instance.parentAssetName);

                        if (newParent != null)
                            newParent.Add(part);
                        else
                            Console.Log("SetAssetParts error : the saved parent part <b>" + instance.parentAssetName + "</b> could not be found.", LOG_SEVERITY.Medium);
                    }
                    else if (instance.parentAssetID != -1 && (part.GetParent() is GenericPart))
                        asset.Add(part);

                    part.SetPosition((Vector3)instance.pos);
                    part.SetRotation((Vector3)instance.rot);
                    part.SetScale((Vector3)instance.scale);

                    if (instance.isHidden)
                        part.Hide();
                }
                else if (instance.connectorId == "") // Means the part is a "new" part.
                {
                    AbstractAsset newPart = null;

                    if (instance.parentAssetName != "")
                    {
                        var newParent = asset.GetChildPartWithName(instance.parentAssetName) as GenericPart;

                        newPart = PlayAPI.CreateNewAsset((newParent != null) ? newParent as AbstractAsset : asset, instance.assetId);

                        if (newParent == null)
                            Console.Log("SetAssetParts error : the saved parent part <b>" + instance.parentAssetName + "</b> could not be found.", LOG_SEVERITY.Medium);
                    }
                    else if (instance.parentAssetID != -1)
                        newPart = PlayAPI.CreateNewAsset(asset, instance.assetId);

                    newPart.Name = instance.name;
                    newPart.Label = instance.label;
                    newPart.IsAlwaysVisible = instance.isAlwaysVisible;
                    newPart.SetImmersiveOnly(instance.immersiveOnly);
                    newPart.SetTraversable(instance.traversable);
                    newPart.SetPartOfNavMesh(instance.partOfNavMesh);
                    newPart.SetBlockingInteraction(instance.blockingInteraction);

                    newPart.SetPosition((Vector3)instance.pos);
                    newPart.SetRotation((Vector3)instance.rot);
                    newPart.SetScale((Vector3)instance.scale);

                    if (instance.isHidden)
                        newPart.Hide();
                }
                else
                    Console.Log("Couldn't find the part <b>" + instance.name + "</b> saved in memory.", LOG_SEVERITY.Medium);
            }
        }

        private IEnumerator SetAssetDataSources(AbstractAsset asset, List<DataSourceDescription> dataSourceDescriptions, Action callback)
        {
            foreach (DataSourceDescription dataSourceDescription in dataSourceDescriptions)
            {
                IConnector connector = ConnectorManager.Instance.GetConnector(dataSourceDescription.connectorId);

                if (!this.dataSources.ContainsKey(ConnectorManager.Instance.GetConnector(dataSourceDescription.connectorId)))
                {
                    if (dataSourceDescription.isThing)
                    {
                        var iotConnector = (IIotConnector)connector;

                        yield return iotConnector.GetThings((List<GenericThing> lst) => SetDataSources(iotConnector, new List<DataSource>(lst)), null);
                    }
                    else
                    {
                        var dataSourceConnector = (IDataSourceConnector)connector;

                        yield return dataSourceConnector.GetDataSources((List<DataSource> lst) => SetDataSources(dataSourceConnector, lst), null);
                    }
                }

                bool dataSourceFound = false;

                foreach (DataSource dataSource in this.dataSources[connector])
                {
                    if (dataSource.name == dataSourceDescription.name)
                    {
                        dataSourceFound = true;

                        asset.AddDataSource(dataSource);

                        if (dataSource.id != dataSourceDescription.id)
                            TwinPlayer.Instance.ChangeDataSourceId(dataSource, dataSourceDescription.id);

                        if (!this.dataSourceEntriesLoaded.Contains(dataSource))
                        {
                            if (dataSourceDescription.isThing)
                                yield return ((IIotConnector)connector).GetThingProperties((GenericThing)dataSource, () => this.dataSourceEntriesLoaded.Add(dataSource), null);
                            else
                                yield return ((IDataSourceConnector)connector).GetDataSourceProperties(dataSource, () => this.dataSourceEntriesLoaded.Add(dataSource), null);
                        }

                        break;
                    }
                }

                if (!dataSourceFound)
                {
                    ((IDataSourceConnector)connector).WaitForDataSource(dataSourceDescription.name, (DataSource dataSource) =>
                    {
                        asset.AddDataSource(dataSource);

                        if (dataSource.id != dataSourceDescription.id)
                            TwinPlayer.Instance.ChangeDataSourceId(dataSource, dataSourceDescription.id);
                    });
                }
            }

            callback.Invoke();
        }

        private void SetDataSources(IConnector connector, List<DataSource> lst)
        {
            this.dataSources[connector] = lst;
        }

        /// <summary>
        /// Set components on an asset from component descriptions.
        /// </summary>
        /// <param name="asset"></param>
        /// <param name="components"></param>
        /// <param name="setComponentData">If false, the component is only created with the correct id, its data is not loaded</param>
        private void SetAssetComponents(AbstractAsset asset, List<ComponentDescription> components, bool setComponentsData)
        {
            foreach (ComponentDescription component in components)
            {
                Listable l = (asset.Name == component.parentAssetName) ? asset : asset.GetChildPartWithName(component.parentAssetName);

                if (l != null)
                {
                    if (l is AbstractAsset)
                    {
                        AbstractAssetPrefab assetPrefab = l.GetComponent<AbstractAssetPrefab>();
                        AbstractHierarchicalAssetPrefab productPrefab = null;

                        if (l is GenericPart p)
                            productPrefab = p.Product.GetComponent<AbstractHierarchicalAssetPrefab>();

                        if (productPrefab != null && productPrefab.HasPartComponent((l as AbstractAsset).Name, component.componentName))
                        {
                            AbstractComponent abstractComponent = productPrefab.GetAbstractComponentFromPart((l as AbstractAsset).Name, component.componentName);

                            if (abstractComponent == null)
                                Console.Log("Component <b>" + component.componentName + "</b> not found. The component script might have been removed from " + Application.productName + " or from the prefab.", LOG_SEVERITY.High);
                            else
                            {
                                TwinPlayer.Instance.ChangeComponentId(abstractComponent, component.componentId);

                                PreSetComponent(abstractComponent, component);

                                if (setComponentsData)
                                    SetComponent(abstractComponent, component);

                                this.componentsData.Add((abstractComponent, component.componentInformation));
                            }
                        }
                        else if (assetPrefab != null && assetPrefab.HasComponent(component.componentName))
                        {
                            AbstractComponent abstractComponent = assetPrefab.GetAbstractComponent(component.componentName);

                            if (abstractComponent == null)
                                Console.Log("Component <b>" + component.componentName + "</b> not found. The component script might have been removed from " + Application.productName + " or from the prefab.", LOG_SEVERITY.High);
                            else
                            {
                                TwinPlayer.Instance.ChangeComponentId(abstractComponent, component.componentId);

                                PreSetComponent(abstractComponent, component);

                                if (setComponentsData)
                                    SetComponent(abstractComponent, component);

                                this.componentsData.Add((abstractComponent, component.componentInformation));
                            }
                        }
                        else
                        {
                            AbstractComponent abstractComponent = TwinPlayer.Instance.GetDTMComponent(component.componentName);

                            if (abstractComponent != null)
                            {
                                abstractComponent.id = component.componentId;
                                PreSetComponent(abstractComponent, component);
                            }

                            if (abstractComponent == null)
                                Console.Log("Component <b>" + component.componentName + "</b> not found. The component script might have been removed from " + Application.productName + ".", LOG_SEVERITY.High);
                            else if ((l as AbstractAsset).AddComponent(abstractComponent))
                            {
                                if (setComponentsData)
                                    SetComponent(abstractComponent, component);

                                this.componentsData.Add((abstractComponent, component.componentInformation));
                            }
                            else
                                Console.Log("Component <b>" + component.componentName + "</b> could not be added to the AbstractAsset.", LOG_SEVERITY.High);
                        }
                    }
                }
                else
                    Console.Log("Couldn't find the part <b>" + component.parentAssetName + "</b> saved in memory while loading components.", LOG_SEVERITY.Medium);
            }

            RemoveDeletedComponents(asset, components);
        }

        /// <summary>
        /// Deletes default components added on prefab if they were removed by users.
        /// </summary>
        /// <param name="asset"></param>
        /// <param name="savedComponents"></param>
        private void RemoveDeletedComponents(AbstractAsset asset, List<ComponentDescription> savedComponents)
        {
            AbstractAssetPrefab assetPrefab = asset.GetComponent<AbstractAssetPrefab>();

            if (assetPrefab != null)
            {
                foreach (AbstractComponent c in assetPrefab.GetComponentAdded())
                {
                    ComponentDescription description = savedComponents.Find(d => d.parentAssetName == asset.Name && c.GetType().ToString() == d.componentName);

                    if (description == null)
                        asset.RemoveComponent(c);
                }
            }

            if (assetPrefab is AbstractHierarchicalAssetPrefab productPrefab)
            {
                foreach (KeyValuePair<string, List<AbstractComponent>> entry in productPrefab.GetComponentsAddedByPreloaderOnPart())
                {
                    foreach (AbstractComponent c in entry.Value)
                    {
                        ComponentDescription description = savedComponents.Find(d => d.parentAssetName == entry.Key && c.GetType().ToString() == d.componentName);

                        if (description == null)
                            (asset.GetChildPartWithName(entry.Key) as GenericPart).RemoveComponent(c);
                    }
                }
            }
        }

        private void PreSetComponent(AbstractComponent component, ComponentDescription description)
        {
            component.Information = description.information;
            if (description.connectorId != null || description.connectorId != "")
            {
                component.Connector = ConnectorManager.Instance.GetConnector(description.connectorId) as IAssetComponentConnector;
                if (component.Information != null)
                    component.Information.connector = component.Connector;
            }
        }
        private void SetComponent(AbstractComponent component, ComponentDescription description)
        {
            component.ReceiveMessage(description.componentInformation);
        }

        public IEnumerator LoadAssetInSceneFromConnector(IConnector connector, Transform parent, AssetInstance assetInstance, bool setComponentData)
        {
            while (Time.realtimeSinceStartup >= this.nextTimeCheck)
                yield return null;

            if (connector == null)
            {
                LoadNewAssetInScene(parent, assetInstance, setComponentData);
                yield break;
            }

            switch (assetInstance.assetType)
            {
                case AssetInstance.AssetType.PRODUCT:
                    ProductInformation prodInfo = assetInstance.productInformation;
                    prodInfo.connector = connector;

                    StartCoroutine(((IPlmConnector)connector).LoadProduct(parent, prodInfo, (prod) =>
                    {
                        SetAsset(prod, assetInstance);
                        SetAssetParts(prod, assetInstance.childrenParts);

                        StartCoroutine(SetAssetDataSources(prod, assetInstance.dataSourceList, () =>
                        {
                            SetAssetComponents(prod, assetInstance.components, setComponentData);

                            foreach (AssetInstance instance in assetInstance.childrenAssets)
                                LoadAssetFromMemory(instance, prod, setComponentData);

                            this.progressCount++;
                        }));
                    }, (prod) =>
                    {
                        Console.Log("Failed to load the product <b>" + assetInstance.name + "</b> while loading a save file.", LOG_SEVERITY.High);
                        this.progressCount++;
                    }, assetInstance.assetId));
                    break;
                case AssetInstance.AssetType.RESOURCE:
                    ResourceAddonInformation raInfo = assetInstance.assetInformation as ResourceAddonInformation;
                    raInfo.connector = connector;

                    var go = (GameObject)UnityEngine.Object.Instantiate((connector as Addon).GetResource(raInfo.id) as GameObject, parent);

                    TwinAsset asset = AbstractAsset.CreateOn<TwinAsset>(go, parent, assetInstance.assetId, raInfo.name);

                    AbstractAssetPrefab assetPrefab = asset.GetComponent<AbstractAssetPrefab>();
                    if (assetPrefab != null)
                    {
                        assetPrefab.GenerateComponents(asset);

                        SetAsset(asset, assetInstance);

                        StartCoroutine(SetAssetDataSources(asset, assetInstance.dataSourceList, () =>
                        {
                            SetAssetComponents(asset, assetInstance.components, setComponentData);

                            foreach (AssetInstance instance in assetInstance.childrenAssets)
                                LoadAssetFromMemory(instance, asset, setComponentData);

                            this.progressCount++;
                        }));
                    }
                    else
                    {
                        DigitalTwinMaker.Console.Log("The developer forgot to add the MonoBehaviour <b>" + raInfo.file + "</b> to the prefab of the same name.", LOG_SEVERITY.High);

                        asset.FailedToLoad = true;

                        Console.Log("Failed to load the TwinAsset <b>" + assetInstance.name + "</b> while loading a save file.", LOG_SEVERITY.High);
                    }

                    asset.assetInformation = raInfo;
                    asset.Connector = raInfo.connector as IAssetConnector;
                    break;

                case AssetInstance.AssetType.ASSET:
                    AssetInformation asInfo = assetInstance.assetInformation;
                    asInfo.connector = connector;

                    StartCoroutine(((IAssetConnector)connector).LoadAsset(parent, asInfo, (prod) =>
                    {
                        SetAsset(prod, assetInstance);

                        StartCoroutine(SetAssetDataSources(prod, assetInstance.dataSourceList, () =>
                        {
                            SetAssetComponents(prod, assetInstance.components, setComponentData);

                            foreach (AssetInstance instance in assetInstance.childrenAssets)
                                LoadAssetFromMemory(instance, prod, setComponentData);

                            this.progressCount++;
                        }));
                    }, (prod) =>
                    {
                        this.progressCount++;
                        Console.Log("Failed to load the TwinAsset <b>" + assetInstance.name + "</b> while loading a save file.", LOG_SEVERITY.High);
                    }, assetInstance.assetId));
                    break;
                case AssetInstance.AssetType.PART:
                    Console.LogError("Can't load a part from a connector. You should not be able to attain this line without modifying the save file by hand.", LOG_SEVERITY.High, new System.Diagnostics.StackTrace());
                    break;
                default:
                    break;
            }
        }

        private void LoadNewAssetInScene(Transform parent, AssetInstance assetInstance, bool setComponentData)
        {
            switch (assetInstance.assetType)
            {
                case AssetInstance.AssetType.PRODUCT:
                    Console.LogError("New Object can't be a product. You should not be able to attain this line without modifying the save file by hand.", LOG_SEVERITY.High, new System.Diagnostics.StackTrace());
                    break;
                case AssetInstance.AssetType.ASSET:
                    var asset = PlayAPI.CreateNewAsset(null, assetInstance.assetId) as TwinAsset;

                    if (parent.GetComponent<AbstractAsset>() != null)
                        parent.GetComponent<AbstractAsset>().Add(asset);

                    SetAsset(asset, assetInstance);

                    StartCoroutine(SetAssetDataSources(asset, assetInstance.dataSourceList, () =>
                    {
                        SetAssetComponents(asset, assetInstance.components, setComponentData);

                        foreach (AssetInstance instance in assetInstance.childrenAssets)
                            LoadAssetFromMemory(instance, asset, setComponentData);

                        this.progressCount++;
                    }));

                    break;
                case AssetInstance.AssetType.PART:
                    Console.LogError("Can't load a new part from this function. You should not be able to attain this line without modifying the save file by hand.", LOG_SEVERITY.High, new System.Diagnostics.StackTrace());
                    break;
                default:
                    break;
            }
        }

        private void LoadEvents()
        {
            if (this.eventModuleData != null)
            {
                TwinPlayer.Instance.ServiceProvider.GetService<IInternalEventController>().Load(this.eventModuleData);
            }
        }

        private void LoadGraphEditor()
        {
            if (this.graphEditorSave != null)
            {
                GraphEditor.controller.LoadEditor(this.graphEditorSave);
            }
        }

        private void LoadMaterials()
        {
            if (this.Materials != null)
                MaterialAssetManager.Instance.LoadFromSave(this.Materials);
        }
        private void LoadScriptableObjects()
        {
            if (this.ScriptableObjects != null)
                ScriptableObjectAssetManager.Instance.LoadFromSave(this.ScriptableObjects);
        }

        #endregion

        #region Update Memory

        public void UpdateMemoryFromScene(Transform room, JsonEntity UISave)
        {
            this.projectType = TwinPlayer.Instance.projectType;

            TwinPlayer.Instance.GetUMI3DSettings(out IUMI3DManagementService.UMI3DServerSettings settings, true);
            this.serverSettings = settings;

            MemorizeEvents();

            MemorizeAssets(room);

            MemorizeConnectors();

            MemorizeResources();

            MemorizeLayers();

            MemorizeViews();

            MemorizeGraphEditor();

            MemorizeMaterialAssets();

            MemorizeScriptableObjectAssets();

            this.UISave = UISave;
        }

        private void MemorizeConnectors()
        {
            this.requiredConnectors.Clear();
            RequiredConnector rConnector;

            foreach (IConnector connector in ConnectorManager.Instance.GetConnectors())
            {
                if (connector is not ILocalLoader)
                {
                    rConnector = new RequiredConnector()
                    {
                        connectorType = connector.GetType().ToString(),
                        id = connector.connectorId,
                        ConnectorVersion = connector.connectorVersion,
                        CreationInfo = connector.info,
                    };
                    this.requiredConnectors.Add(rConnector);
                }
            }
        }
        public void MemorizeResources()
        {
            this.resourcesList.Clear();

            foreach (ResourceInformation information in LocalLibrary.Instance.resources.Values)
                information.SetupMemory();

            this.resourcesList.AddRange(LocalLibrary.Instance.resources.Values);
        }

        private void MemorizeLayers()
        {
            this.layerList.Clear();

            foreach (Layer layer in TwinPlayer.Instance.GetAllLayers())
            {
                if (layer is ConnectorLayer l)
                {
                    this.layerList.Add(new ConnectorLayerDescription
                    {
                        id = layer.id,
                        name = layer.name,
                        connectorId = l.connector.connectorId
                    });
                }
                else
                {
                    this.layerList.Add(new LayerDescription
                    {
                        id = layer.id,
                        name = layer.name
                    });
                }
            }
        }

        private void MemorizeViews()
        {
            this.viewList.Clear();

            foreach (View view in TwinPlayer.Instance.GetAllViews())
            {
                this.viewList.Add(new ViewDescription
                {
                    id = view.id,
                    name = view.name,
                    root = ViewNodeToDescription(view.root)
                });
            }
        }

        private ViewNodeDescription ViewNodeToDescription(ViewNode viewNode)
        {
            if (viewNode == null)
                return null;
            ViewNodeDescription nodeDescription = viewNode.type switch
            {
                ViewNode.NODE_TYPE.Custom => new CustomViewNodeDescription
                {
                    layerId = (viewNode.layer != null) ? viewNode.id : -1
                },
                ViewNode.NODE_TYPE.Imported => new ImportedViewNodeDescription
                {
                    connectorId = (viewNode.importedLayer != null) ? viewNode.importedLayer.connector.connectorId : "",
                    layerName = (viewNode.importedLayer != null) ? viewNode.importedLayer.name : ""
                },
                ViewNode.NODE_TYPE.SQL => new SqlViewNodeDescription
                {
                    sql = viewNode.sql
                },
                // ViewNode.NODE_TYPE.None
                _ => new ViewNodeDescription(),
            };
            nodeDescription.id = viewNode.id;
            nodeDescription.name = viewNode.Name;
            nodeDescription.type = viewNode.type;

            foreach (ViewNode child in viewNode.GetChilds())
            {
                nodeDescription.childs.Add(ViewNodeToDescription(child));
            }

            return nodeDescription;
        }

        private void MemorizeAssets(Transform room)
        {
            this.rootAssetList.Clear();

            this.sceneNode = ObjectToAssetInstance(room.GetComponent<SceneNode>());

            foreach (AssetInstance ai in this.sceneNode.childrenAssets)
            {
                this.rootAssetList.Add(ai);
            }

            this.sceneNode.childrenAssets = new List<AssetInstance>();
        }

        private AssetInstance GenericProductToAssetInstance(GenericProduct gp)
        {
            AssetInstance res = TwinAssetToAssetInstance(gp);
            res.assetType = AssetInstance.AssetType.PRODUCT;
            res.productInformation = gp.productInformation;

            return res;
        }

        private AssetInstance TwinAssetToAssetInstance(TwinAsset ta)
        {
            AssetInstance res = AbstractAssetToAssetInstance(ta);
            if (ta.assetInformation is ResourceAddonInformation)
            {
                res.assetType = AssetInstance.AssetType.RESOURCE;
            }
            else
            {
                res.assetType = AssetInstance.AssetType.ASSET;
            }

            res.assetInformation = ta.assetInformation;
            res.connectorId = (ta.Connector != null) ? ta.Connector.connectorId : "";

            return res;
        }

        private AssetInstance AbstractAssetToAssetInstance(AbstractAsset aa)
        {
            var res = new AssetInstance()
            {
                assetId = aa.id,
                connectorId = "",
                label = aa.Label,
                isHidden = !aa.IsVisibleForMemory(),
                isAlwaysVisible = aa.IsAlwaysVisible,
                immersiveOnly = aa.ImmersiveOnly,
                traversable = aa.Traversable,
                blockingInteraction = aa.BlockingInteraction,
                partOfNavMesh = aa.PartOfNavMesh,
                pos = (Vector3)aa.Position,
                rot = (Vector3)aa.Rotation,
                scale = (Vector3)aa.Scale,
                childrenAssets = new List<AssetInstance>(),
                childrenParts = new List<AssetInstance>(),
                parentAssetID = -1,
                components = new List<ComponentDescription>(),
                dataSourceList = new List<DataSourceDescription>(),
                assetType = AssetInstance.AssetType.ASSET,
                assetInformation = null
            };

            foreach (DataSource dataSource in aa.GetDataSources())
            {
                res.dataSourceList.Add(new DataSourceDescription()
                {
                    connectorId = dataSource.connector.connectorId,
                    id = dataSource.id,
                    name = dataSource.name,
                    isThing = (dataSource is GenericThing)
                });
            }

            foreach (AbstractComponent component in aa.Components)
            {
                if (component is not MaterialIsolated)
                    res.components.Add(ComponentToComponentDescription(component, aa.Name));
            }

            foreach (Listable child in aa.GetChilds())
            {
                if (child is GenericPart)
                {
                    ProcessPart(child as GenericPart, res);
                }

                if (child is TwinAsset)
                {
                    AssetInstance childInstance = ObjectToAssetInstance(child);

                    if (childInstance != null)
                    {
                        childInstance.parentAssetID = aa.id;
                        res.childrenAssets.Add(childInstance);
                    }
                }
            }

            return res;
        }

        private void ProcessPart(GenericPart part, AssetInstance assetParent)
        {
            if (part.NeedToBeMemoried())
            {
                var resPart = new AssetInstance()
                {
                    assetId = part.id,
                    connectorId = (part.isNewPart) ? "" : assetParent.connectorId,
                    label = part.Label,
                    isHidden = !part.IsVisibleForMemory(),
                    isAlwaysVisible = part.IsAlwaysVisible,
                    immersiveOnly = part.ImmersiveOnly,
                    traversable = part.Traversable,
                    blockingInteraction = part.BlockingInteraction,
                    partOfNavMesh = part.PartOfNavMesh,
                    name = part.Name,
                    pos = (Vector3)part.Position,
                    rot = (Vector3)part.Rotation,
                    scale = (Vector3)part.Scale,//* ta.RealScale,
                    parentAssetID = (part.GetParent() is GenericProduct) ? (part.GetParent() as GenericProduct).id : -1,
                    parentAssetName = (part.GetParent() is GenericPart) ? (part.GetParent() as GenericPart).Name : "",
                    components = null,
                    dataSourceList = new List<DataSourceDescription>(),
                    assetType = AssetInstance.AssetType.PART,
                };
                assetParent.childrenParts.Add(resPart);

                foreach (DataSource dataSource in part.GetDataSources())
                {
                    resPart.dataSourceList.Add(new DataSourceDescription()
                    {
                        connectorId = dataSource.connector.connectorId,
                        id = dataSource.id,
                        name = dataSource.name,
                        isThing = (dataSource is GenericThing)
                    });
                }
            }

            foreach (AbstractComponent component in part.Components)
            {
                if (component is not MaterialIsolated)
                    assetParent.components.Add(ComponentToComponentDescription(component, part.Name));
            }

            foreach (Listable child in part.GetChilds())
            {
                if (child is GenericPart)
                {
                    ProcessPart(child as GenericPart, assetParent);
                }

                if (child is TwinAsset)
                {
                    AssetInstance childInstance = ObjectToAssetInstance(child);

                    if (childInstance != null)
                    {
                        childInstance.parentAssetName = part.Name;
                        assetParent.childrenAssets.Add(childInstance);
                    }
                }
            }
        }

        private ComponentDescription ComponentToComponentDescription(AbstractComponent component, string parentName)
        {
            var des = new ComponentDescription
            {
                componentName = component.GetType().ToString(),
                parentAssetName = parentName,
                componentInformation = component.GetInformation(),
                componentId = component.id,
                connectorId = component.Connector?.connectorId,
                information = component.Information,
            };

            return des;
        }

        public AssetInstance ObjectToAssetInstance(object o)
        {
            switch (o)
            {
                case GenericProduct GP:
                    return GenericProductToAssetInstance(GP);
                case TwinAsset TA:
                    return TwinAssetToAssetInstance(TA);
                case SceneNode SN:
                    return AbstractAssetToAssetInstance(SN);
            }

            Console.LogError("<b>ObjectToAssetInstance(object o)</b> : object is not a product, twinAsset or sceneNode.", LOG_SEVERITY.High, new System.Diagnostics.StackTrace());

            return null;
        }

        /// <summary>
        /// Memorizes all data about <see cref="IntraverseGraphEditorController"/>.
        /// </summary>
        private void MemorizeGraphEditor()
        {
            this.graphEditorSave = GraphEditor.controller.SaveEditor();
        }

        /// <summary>
        /// Memorizes all data about <see cref="Intraverse.EventModule"/>.
        /// </summary>
        private void MemorizeEvents()
        {
            this.eventModuleData = TwinPlayer.Instance.ServiceProvider.GetService<IInternalEventController>().Save();
        }

        /// <summary>
        /// Memorizes all data about <see cref=" MaterialAssetManager"/>.
        /// </summary>
        private void MemorizeMaterialAssets()
        {
            this.Materials = MaterialAssetManager.Instance.GetSave();
        }

        /// <summary>
        /// Memorizes all data about <see cref=" ScriptableObjectAssetManager"/>.
        /// </summary>
        private void MemorizeScriptableObjectAssets()
        {
            this.ScriptableObjects = ScriptableObjectAssetManager.Instance.GetSave();
        }
        #endregion
    }
}