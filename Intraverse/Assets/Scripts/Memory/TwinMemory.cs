using DigitalTwinMaker.Connector;
using DigitalTwinMaker.MaterialAsset;
using DigitalTwinMaker.Scene;
using Dreamtime.Modding.Import;
using DigitalTwinMaker.ScriptableObjectAsset;
using dtm.process.localization;
using Gfi.Utils.Json;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Intraverse.GraphEditor.Implementation.Controller;
using Intraverse.GraphEditor.Common;
using Intraverse.EventModule;
using Intraverse.EventModule.Common;
using Intraverse;
using umi3d.edk.collaboration;

namespace DigitalTwinMaker
{
    [Serializable]
    public class TwinMemory : MonoBehaviour
    {
        [HideInInspector] public ProjectType projectType = ProjectType.VR;

        [HideInInspector] public string nameUMI3D = "";
        [HideInInspector] public int httpPortUMI3D = -1;
        [HideInInspector] public bool openToLan = true;
        [HideInInspector] public int udpPortUMI3D = -1;
        [HideInInspector] public int websocketPortUMI3D = -1;
        [HideInInspector] public string serverDomain = "";
        [HideInInspector] public string natUrl = "";
        [HideInInspector] public int natPort = -1;
        [HideInInspector] public string masterUrl = "";
        [HideInInspector] public int masterPort = -1;
        [HideInInspector] public string worldControllerUrl = "";
        [HideInInspector] public string mumbleIp = "";
        [HideInInspector] public string mumbleHttpIp = "";
        [HideInInspector] public bool requestMumble = false;
        [HideInInspector] public string proxyIp = "";
        [HideInInspector] public bool requestProxyIp = false;
        [HideInInspector] public AssetInstance sceneNode = null;
        [HideInInspector] public List<AssetInstance> rootAssetList = new List<AssetInstance>();
        [HideInInspector] public List<RequiredConnector> requiredConnectors = new List<RequiredConnector>();
        [HideInInspector] public List<ResourceInformation> resourcesList = new List<ResourceInformation>();
        [HideInInspector] public List<LayerDescription> layerList = new List<LayerDescription>();
        [HideInInspector] public List<ViewDescription> viewList = new List<ViewDescription>();
        [HideInInspector] public JsonEntity processEditorSave = new JsonEntity();
        [HideInInspector] public string eventModuleData = "";
        [HideInInspector] public string graphEditorSave = "";
        [HideInInspector] public List<AssetMaterialAssetInformation> Materials = new List<AssetMaterialAssetInformation>();
        [HideInInspector] public List<AssetScriptableObjectAssetInformation> ScriptableObjects = new List<AssetScriptableObjectAssetInformation>();
        [HideInInspector] public JsonEntity UISave = new JsonEntity();
        [HideInInspector] public List<LocalizedStringInformation> localizedStrings = new List<LocalizedStringInformation>();

        [HideInInspector] public float nextTimeCheck = 0f;

        public static TwinMemory currentTwinMemory;

        private readonly Dictionary<IConnector, List<DataSource>> dataSources = new Dictionary<IConnector, List<DataSource>>();
        private readonly HashSet<DataSource> dataSourceEntriesLoaded = new HashSet<DataSource>();

        // Start is called before the first frame update
        private void Start()
        {
            currentTwinMemory = this;
        }

        // Update is called once per frame
        private void Update()
        {
            //      Debug.Log("assets length = " + TwinPlayer.Instance.assets.Count.ToString() + "  rootAssetList lenght = " + rootAssetList.Count.ToString());
        }

        public void ClearMemory()
        {
            rootAssetList.Clear();
            requiredConnectors.Clear();
            resourcesList.Clear();
            layerList.Clear();
            localizedStrings?.Clear();
        }

        #region Load Memory

        private int progressCount;
        private int progressTotal;

        public void LoadSceneFromMemory(Transform root, TwinData data, ITwinReader reader)
        {
            StartCoroutine(Load(root, data, reader));
        }

        public IEnumerator Load(Transform root, TwinData data, ITwinReader reader)
        {
            progressCount = 0;
            progressTotal = 0;

            reader.ReadToTwinMemoryFirstPass(data, this);

            dataSources.Clear();
            dataSourceEntriesLoaded.Clear();

            TwinPlayer.Instance.projectType = projectType;

            IUMI3DManagementService.UMI3DServerSettings settings = new(
                nameUMI3D,
                httpPortUMI3D ,
                openToLan,
                udpPortUMI3D,
                websocketPortUMI3D,
                serverDomain,
                natPort ,
                natUrl ,
                masterPort ,
                masterUrl ,
                worldControllerUrl ,
                mumbleIp ,
                mumbleHttpIp,
                requestMumble,
                proxyIp,
                requestProxyIp
            );

            TwinPlayer.Instance.SetUMI3DSettings(settings);

            PlayAPI.OnLoadingProgress("Loading Save (UI)..", 0);

            PlayAPI.OnUILoaded(UISave);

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
                StartCoroutine(LoadAssetsFromMemory(sceneNode, rootAssetList, root));
            });
        }

        public IEnumerator CheckIfFinished()
        {
            yield return null;

            do
            {
                yield return null;
            } while (progressCount < progressTotal);

            LoadProcessEditor();

            LoadGraphEditor();

            LocalLibrary.Instance.CheckResourcesWithoutDefault();

            PlayAPI.OnProjectLoadFinished(projectType);
        }

        public IEnumerator UpdateNextTimeCheck()
        {
            nextTimeCheck = Time.realtimeSinceStartup + TwinPlayer.timeStuckOnCoroutine;

            yield return null;

            do
            {
                nextTimeCheck = Time.realtimeSinceStartup + TwinPlayer.timeStuckOnCoroutine;
                PlayAPI.OnLoadingProgress($"Loading Save (Assets {progressCount}/{progressTotal})..", 70);

                yield return null;
            } while (progressCount < progressTotal);
        }

        public IEnumerator LoadResources()
        {
            float nextTimeCheck = Time.realtimeSinceStartup + TwinPlayer.timeStuckOnCoroutine;

            foreach (ResourceInformation resource in resourcesList)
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
            foreach (LayerDescription layerDescription in layerList)
            {
                Layer layer;
                if (layerDescription is ConnectorLayerDescription)
                {
                    var connector = ConnectorManager.Instance.GetConnector(((ConnectorLayerDescription)layerDescription).connectorId) as IPlmConnector;
                    layer = new ConnectorLayer(layerDescription.name, connector, layerDescription.id);
                }
                else
                {
                    layer = new Layer(layerDescription.name, layerDescription.id);
                }
            }
        }

        public void LoadViews()
        {
            foreach (ViewDescription viewDescription in viewList)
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

            foreach (RequiredConnector reqConnector in requiredConnectors)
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
                progressTotal++;
                bool working = true;

                SceneNode sceneNode = AbstractAsset.CreateOn<SceneNode>(TwinPlayer.Instance.root.gameObject);

                SetScene(sceneNode, scene);

                StartCoroutine(SetAssetDataSources(sceneNode, scene.dataSourceList, () =>
                {
                    SetAssetComponents(sceneNode, scene.components);

                    working = false;
                    progressCount++;
                }));

                while (working)
                {
                    yield return null;
                }

                TwinPlayer.Instance.SetupSceneNode(sceneNode);
            }
            else
            {
                progressTotal++;

                SceneNode sceneNode = AbstractAsset.CreateOn<SceneNode>(TwinPlayer.Instance.root.gameObject);

                TwinPlayer.Instance.SetupSceneNode(sceneNode);

                progressCount++;
            }

            foreach (AssetInstance rootAsset in assetList)
            {
                progressTotal++;

                var assetConnector = (IAssetConnector)ConnectorManager.Instance.GetConnector(rootAsset.connectorId);
                StartCoroutine(LoadAssetInSceneFromConnector(assetConnector, parent, rootAsset));

                // TODO tester si la connection est bien établie et gérer les erreurs 
            }
        }

        public void LoadAssetFromMemory(AssetInstance asset, TwinAsset parent)
        {
            progressTotal++;

            var assetConnector = (IAssetConnector)ConnectorManager.Instance.GetConnector(asset.connectorId);

            if (asset.parentAssetID != -1)
                StartCoroutine(LoadAssetInSceneFromConnector(assetConnector, parent.transform, asset));
            else
            {
                var part = parent.GetChildPartWithName(asset.parentAssetName) as GenericPart;

                if (part != null)
                    StartCoroutine(LoadAssetInSceneFromConnector(assetConnector, part.transform, asset));
                else
                {
                    Console.Log("Parent (GenericPart) with name <b>" + asset.parentAssetName + "</b> could not be found. Moved to root of part's container.", LOG_SEVERITY.Medium);
                    StartCoroutine(LoadAssetInSceneFromConnector(assetConnector, parent.transform, asset));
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

                if (!dataSources.ContainsKey(ConnectorManager.Instance.GetConnector(dataSourceDescription.connectorId)))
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

                foreach (DataSource dataSource in dataSources[connector])
                {
                    if (dataSource.name == dataSourceDescription.name)
                    {
                        dataSourceFound = true;

                        asset.AddDataSource(dataSource);

                        if (dataSource.id != dataSourceDescription.id)
                            TwinPlayer.Instance.ChangeDataSourceId(dataSource, dataSourceDescription.id);

                        if (!dataSourceEntriesLoaded.Contains(dataSource))
                        {
                            if (dataSourceDescription.isThing)
                                yield return ((IIotConnector)connector).GetThingProperties((GenericThing)dataSource, () => dataSourceEntriesLoaded.Add(dataSource), null);
                            else
                                yield return ((IDataSourceConnector)connector).GetDataSourceProperties(dataSource, () => dataSourceEntriesLoaded.Add(dataSource), null);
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
            dataSources[connector] = lst;
        }

        private void SetAssetComponents(AbstractAsset asset, List<ComponentDescription> components)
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
                                SetComponent(abstractComponent, component);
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
                                SetComponent(abstractComponent, component);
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
                                SetComponent(abstractComponent, component);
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

        public IEnumerator LoadAssetInSceneFromConnector(IConnector connector, Transform parent, AssetInstance assetInstance)
        {
            while (Time.realtimeSinceStartup >= nextTimeCheck)
                yield return null;

            if (connector == null)
            {
                LoadNewAssetInScene(parent, assetInstance);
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
                            SetAssetComponents(prod, assetInstance.components);

                            foreach (AssetInstance instance in assetInstance.childrenAssets)
                                LoadAssetFromMemory(instance, prod);

                            progressCount++;
                        }));
                    }, (prod) =>
                    {
                        Console.Log("Failed to load the product <b>" + assetInstance.name + "</b> while loading a save file.", LOG_SEVERITY.High);
                        progressCount++;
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
                            SetAssetComponents(asset, assetInstance.components);

                            foreach (AssetInstance instance in assetInstance.childrenAssets)
                                LoadAssetFromMemory(instance, asset);

                            progressCount++;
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
                            SetAssetComponents(prod, assetInstance.components);

                            foreach (AssetInstance instance in assetInstance.childrenAssets)
                                LoadAssetFromMemory(instance, prod);

                            progressCount++;
                        }));
                    }, (prod) =>
                    {
                        progressCount++;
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

        private void LoadNewAssetInScene(Transform parent, AssetInstance assetInstance)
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
                        SetAssetComponents(asset, assetInstance.components);

                        foreach (AssetInstance instance in assetInstance.childrenAssets)
                            LoadAssetFromMemory(instance, asset);

                        progressCount++;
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
            if (eventModuleData != null)
            {
                EventModuleController.Load(eventModuleData);
            }
        }

        private void LoadProcessEditor()
        {
            if (localizedStrings != null)
                LocalizedStringManager.Load(localizedStrings);

            if (processEditorSave != null)
                dtm.process.ProcessEditorModel.Instance.LoadFromSave(processEditorSave);
        }

        private void LoadGraphEditor()
        {
            if (graphEditorSave != null)
            {
                GraphEditor.controller.LoadEditor(graphEditorSave);
            }
        }

        private void LoadMaterials()
        {
            if (Materials != null)
                MaterialAssetManager.Instance.LoadFromSave(Materials);
        }
        private void LoadScriptableObjects()
        {
            if (ScriptableObjects != null)
                ScriptableObjectAssetManager.Instance.LoadFromSave(ScriptableObjects);
        }

        #endregion


        #region update Memory

        public void UpdateMemoryFromScene(Transform room, JsonEntity UISave)
        {
            projectType = TwinPlayer.Instance.projectType;


            TwinPlayer.Instance.GetUMI3DSettings(out IUMI3DManagementService.UMI3DServerSettings settings, true);
            nameUMI3D = settings.name;
            httpPortUMI3D = settings.httpPort;
            openToLan = settings.openToLan;
            udpPortUMI3D = settings.udpPort;
            websocketPortUMI3D = settings.websocketPort;
            serverDomain = settings.domain;
            natPort = settings.natPort;
            natUrl = settings.natUrl;
            masterPort = settings.masterPort;
            masterUrl = settings.masterUrl;
            worldControllerUrl = settings.worldControllerUrl;
            mumbleHttpIp = settings.mumbleHttpIp;
            mumbleIp = settings.mumbleIp;
            requestMumble = settings.requestMumble;
            proxyIp = settings.proxyIp;
            requestProxyIp = settings.requestProxy;

            MemorizeEvents();

            MemorizeAssets(room);

            MemorizeConnectors();

            MemorizeResources();

            MemorizeLayers();

            MemorizeViews();

            MemorizeProcessEditor();

            MemorizeGraphEditor();

            MemorizeMaterialAssets();

            MemorizeScriptableObjectAssets();

            this.UISave = UISave;
        }

        private void MemorizeConnectors()
        {
            requiredConnectors.Clear();
            RequiredConnector rConnector;

            foreach (IConnector connector in ConnectorManager.Instance.GetConnectors())
            {
                if (!(connector is ILocalLoader))
                {
                    rConnector = new RequiredConnector()
                    {
                        connectorType = connector.GetType().ToString(),
                        id = connector.connectorId,
                        ConnectorVersion = connector.connectorVersion,
                        CreationInfo = connector.info,
                    };
                    requiredConnectors.Add(rConnector);
                }
            }
        }
        public void MemorizeResources()
        {
            resourcesList.Clear();

            foreach (ResourceInformation information in LocalLibrary.Instance.resources.Values)
                information.SetupMemory();

            resourcesList.AddRange(LocalLibrary.Instance.resources.Values);
        }

        private void MemorizeLayers()
        {
            layerList.Clear();

            foreach (Layer layer in TwinPlayer.Instance.GetAllLayers())
            {
                if (layer is ConnectorLayer)
                {
                    layerList.Add(new ConnectorLayerDescription
                    {
                        id = layer.id,
                        name = layer.name,
                        connectorId = ((ConnectorLayer)layer).connector.connectorId
                    });
                }
                else
                {
                    layerList.Add(new LayerDescription
                    {
                        id = layer.id,
                        name = layer.name
                    });
                }
            }
        }

        private void MemorizeViews()
        {
            viewList.Clear();

            foreach (View view in TwinPlayer.Instance.GetAllViews())
            {
                viewList.Add(new ViewDescription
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

            ViewNodeDescription nodeDescription;

            switch (viewNode.type)
            {
                case ViewNode.NODE_TYPE.Custom:
                    nodeDescription = new CustomViewNodeDescription
                    {
                        layerId = (viewNode.layer != null) ? viewNode.id : -1
                    };
                    break;
                case ViewNode.NODE_TYPE.Imported:
                    nodeDescription = new ImportedViewNodeDescription
                    {
                        connectorId = (viewNode.importedLayer != null) ? viewNode.importedLayer.connector.connectorId : "",
                        layerName = (viewNode.importedLayer != null) ? viewNode.importedLayer.name : ""
                    };
                    break;
                case ViewNode.NODE_TYPE.SQL:
                    nodeDescription = new SqlViewNodeDescription
                    {
                        sql = viewNode.sql
                    };
                    break;
                default: // ViewNode.NODE_TYPE.None
                    nodeDescription = new ViewNodeDescription();
                    break;
            }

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
            rootAssetList.Clear();

            sceneNode = ObjectToAssetInstance(room.GetComponent<SceneNode>());

            foreach (AssetInstance ai in sceneNode.childrenAssets)
            {
                rootAssetList.Add(ai);
            }

            sceneNode.childrenAssets = new List<AssetInstance>();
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
                if (!(component is MaterialIsolated))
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
                if (!(component is MaterialIsolated))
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
        /// Memorizezs all data about <see cref="dtm.process.ProcessEditorModel"/>.
        /// </summary>
        private void MemorizeProcessEditor()
        {
            localizedStrings = LocalizedStringManager.GetSave();

            processEditorSave = dtm.process.ProcessEditorModel.Instance.GetInformation();
        }

        /// <summary>
        /// Memorizezs all data about <see cref="IntraverseGraphEditorController"/>.
        /// </summary>
        private void MemorizeGraphEditor()
        {
            graphEditorSave = GraphEditor.controller.SaveEditor();
        }

        /// <summary>
        /// Memorizezs all data about <see cref="Intraverse.EventModule"/>.
        /// </summary>
        private void MemorizeEvents()
        {
            eventModuleData = EventModuleController.Save();
        }

        /// <summary>
        /// Memorizezs all data about <see cref=" MaterialAssetManager"/>.
        /// </summary>
        private void MemorizeMaterialAssets()
        {
            Materials = MaterialAssetManager.Instance.GetSave();
        }

        /// <summary>
        /// Memorizezs all data about <see cref=" ScriptableObjectAssetManager"/>.
        /// </summary>
        private void MemorizeScriptableObjectAssets()
        {
            ScriptableObjects = ScriptableObjectAssetManager.Instance.GetSave();
        }
        #endregion
    }
}