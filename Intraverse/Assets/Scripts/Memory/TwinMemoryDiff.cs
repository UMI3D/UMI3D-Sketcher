using DigitalTwinMaker.Connector;
using DigitalTwinMaker.MaterialAsset;
using DigitalTwinMaker.Scene;
using DigitalTwinMaker.ScriptableObjectAsset;
using Dreamtime.Modding.Import;
using inetum.unityUtils;
using Intraverse.GraphEditor.Implementation.Controller;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using umi3d.edk;
using UnityEngine;

namespace DigitalTwinMaker
{
    public class TwinMemoryDiff : MonoBehaviour
    {
        // For Zipper Reader and Writer
        [HideInInspector] public List<string> pathToZip = new();
        [HideInInspector] public List<string> modPathToZip = new();

        //For Json Reader and Writer
        [HideInInspector] public List<AssetInstance> assetToAdd = new();
        [HideInInspector] public List<AssetMaterialAssetInformation> materialsToAdd = new();
        [HideInInspector] public List<AssetScriptableObjectAssetInformation> scriptableObjectsToAdd = new();
        [HideInInspector] public List<RequiredConnector> connectorToAdd = new();
        [HideInInspector] public List<ResourceInformation> resourceToAdd = new();
        [HideInInspector] public List<ComponentDescription> componentToAdd = new();
        [HideInInspector] public List<LayerDescription> layerToAdd = new();
        [HideInInspector] public List<ViewDescription> viewToAdd = new();
        [HideInInspector] public List<TwinMemoryDiffModification> toModify = new();
        [HideInInspector] public List<TwinMemoryDiffModification> toDelete = new();

        // Utility
        [HideInInspector] public static TwinMemoryDiff Instance;

        private bool acceptDeleteDiff = true;

        [HideInInspector] public bool lockDiffs = false;

        private readonly Dictionary<IConnector, List<DataSource>> dataSources = new();
        private readonly HashSet<DataSource> dataSourceEntriesLoaded = new();

        // Start is called before the first frame update
        private void Start()
        {
            Instance = this;
        }

        public void ClearMemory()
        {
            /*
            rootAssetList.Clear();
            requiredConnectors.Clear();
            resourcesList.Clear();
            layerList.Clear();
            */
        }

        public void AddToDeleteDiff(TwinMemoryDiffModification json)
        {
            if (json != null && this.acceptDeleteDiff && !this.lockDiffs)
                this.toDelete.Add(json);
        }

        public void Clean()
        {
            this.toDelete.Clear();
            this.modPathToZip.Clear();
        }

        public void AddToModifyDiff(TwinMemoryDiffModification json)
        {
            if (json != null && !this.lockDiffs)
                this.toModify.Add(json);
        }

        public bool HasSomethingToSave()
        {
            return (this.assetToAdd.Count > 0 || this.connectorToAdd.Count > 0 || this.resourceToAdd.Count > 0 ||
                    this.componentToAdd.Count > 0 || this.layerToAdd.Count > 0 || this.viewToAdd.Count > 0 ||
                    this.materialsToAdd.Count > 0 || this.scriptableObjectsToAdd.Count > 0 ||
                    this.toModify.Count > 0 || this.toDelete.Count > 0 || this.modPathToZip.Count > 0 || this.pathToZip.Count > 0);
        }

        #region Load Diff Memory

        private int progressCount;
        private int progressTotal;

        public void LoadFromMemory(Action callback, TwinData data, ITwinReader reader)
        {
            this.progressCount = 0;
            this.progressTotal = 0;

            reader.ReadToTwinMemoryDiffFirstPass(data, this);

            this.dataSources.Clear();
            this.dataSourceEntriesLoaded.Clear();

            PlayAPI.OnLoadingProgress("Loading Local Resources..", 10);

            LoadResources();

            PlayAPI.OnLoadingProgress("Loading Connectors..", 30);

            StartCoroutine(LoadConnectors(() =>
            {
                reader.ReadToTwinMemoryDiffSecondPass(data, this);

                PlayAPI.OnLoadingProgress("Loading Layers..", 40);
                LoadLayers();

                PlayAPI.OnLoadingProgress("Loading Views..", 50);
                LoadViews();

                PlayAPI.OnLoadingProgress("Loading Material Assets..", 60);
                LoadMaterialAssets();

                PlayAPI.OnLoadingProgress("Loading ScriptableObject Assets..", 65);
                LoadScriptableObjectAssets();

                PlayAPI.OnLoadingProgress("Loading Assets..", 70);
                StartCoroutine(CheckIfFinished(callback));
                StartCoroutine(LoadAssets());
            }));
        }

        public IEnumerator CheckIfFinished(Action callback)
        {
            yield return null;
            yield return null;
            yield return null;

            do
            {
                yield return null;
            } while (this.progressCount < this.progressTotal);

            LoadComponents();

            LoadDiffs();

            LoadDeletes();

            TwinPlayer.Instance.SetCurrentStateToEveryDiff();

            this.toDelete.Clear();

            callback?.Invoke();
        }

        public void LoadDiffs()
        {
            Transaction transaction = TransactionHelper.Create(true);

            foreach (TwinMemoryDiffModification json in this.toModify)
            {
                switch (json.Type)
                {
                    case DiffType.Asset:
                        if (json.HasField("productId"))
                        {
                            AbstractAsset asset = TwinPlayer.Instance.GetAsset(json.GetField<int>("productId"));

                            if (asset == null)
                            {
                                //Console.LogError("Couldn't find asset of id " + json.GetField("productId").i + " while loading a diff.", LOG_SEVERITY.Medium);
                                continue;
                            }

                            asset = asset.GetChildPartWithName(json.GetField<string>("partName")) as AbstractAsset;

                            if (asset == null)
                            {
                                //Console.LogError("Couldn't find asset of name " + json.GetField("partName").str + " part of " + asset.Name + " while loading a diff.", LOG_SEVERITY.Medium);
                                continue;
                            }

                            transaction.AddIfNotNull(asset.ReceiveDiff(json));
                        }
                        else
                        {
                            AbstractAsset asset = TwinPlayer.Instance.GetAsset(json.GetField<int>("assetId"));

                            if (asset == null)
                            {
                                //Console.LogError("Couldn't find asset of id " + json.GetField("assetId").i + " while loading a diff.", LOG_SEVERITY.Medium);
                                continue;
                            }

                            transaction.AddIfNotNull(asset.ReceiveDiff(json));
                        }

                        break;
                    case DiffType.Component:
                        AbstractComponent component = TwinPlayer.Instance.GetComponent(json.GetField<int>("componentId"));
                        if (component == null)
                        {
                            //Console.LogError("Couldn't find component of id " + json.GetField("componentId").i + " while loading a diff.", LOG_SEVERITY.Medium);
                            continue;
                        }

                        transaction.AddIfNotNull(component.ReceiveDiff(json));
                        break;
                    case DiffType.MaterialAsset:
                        DigitalTwinMaker.MaterialAsset.MaterialAsset material;

                        if (!MaterialAssetManager.Instance.materialAssetDictionary.TryGetValue(json.GetField<string>("materialId"), out material) || material == null)
                            continue;

                        transaction.AddIfNotNull(material.ReceiveDiff(json));
                        break;

                    case DiffType.Connector:
                        IConnector connector = ConnectorManager.Instance.GetConnector(json.GetField<string>("connectorId"));
                        if (connector == null)
                        {
                            //Console.LogError("Couldn't find connector of id " + json.GetField("componentId").str + " while loading a diff.", LOG_SEVERITY.Medium);
                            continue;
                        }

                        transaction.AddIfNotNull(connector.ReceiveDiff(json));
                        break;
                    case DiffType.Layer:
                        Layer layer = TwinPlayer.Instance.GetLayer(json.GetField<int>("layerId"));
                        if (layer == null)
                        {
                            //Console.LogError("Couldn't find Layer of id " + json.GetField("layerId").i + " while loading a diff.", LOG_SEVERITY.Medium);
                            continue;
                        }

                        transaction.AddIfNotNull(layer.ReceiveDiff(json));
                        break;
                    case DiffType.Resource:
                        if (!LocalLibrary.Instance.resources.ContainsKey(json.GetField<string>("resourceId")))
                        {
                            //Console.LogError("Couldn't find component of id " + json.GetField("resourceId").str + " while loading a diff.", LOG_SEVERITY.Medium);
                            continue;
                        }

                        ResourceInformation resource = LocalLibrary.Instance.resources[json.GetField<string>("resourceId")];

                        transaction.AddIfNotNull(resource.ReceiveDiff(json));
                        break;
                    case DiffType.TwinPlayer:
                        transaction.AddIfNotNull(TwinPlayer.Instance.ReceiveDiff(json));
                        break;
                    case DiffType.View:
                        /*View view = TwinPlayer.Instance.GetView((int)json.GetField("componentId").i);
                        if (component == null)
                        {
                            Console.LogError("Couldn't find component of id " + json.GetField("componentId").i + " while loading a diff.", LOG_SEVERITY.Medium);
                            continue;
                        }

                        transaction.AddIfNotNull(component.ReceiveDiff(json));*/
                        break;
                    case DiffType.GraphEditor:
                        transaction.AddIfNotNull((Intraverse.GraphEditor.Common.GraphEditor.controller as IntraverseGraphEditorController).ReceiveDiff(json));
                        break;
                    default:
                        Console.LogError("Forgot to add a new DiffType switch case for <b>" + json.Type.ToString() + "</b>, contact a Dreamtime " + Application.productName + ".", LOG_SEVERITY.High);
                        break;
                }
            }

            TransactionHelper.Dispatch(transaction);
        }

        public void LoadDeletes()
        {
            this.acceptDeleteDiff = false;

            foreach (TwinMemoryDiffModification json in this.toDelete)
            {
                switch (json.Type)
                {
                    case DiffType.Asset:
                        if (json.HasField("productId"))
                        {
                            AbstractAsset asset = TwinPlayer.Instance.GetAsset(json.GetField<int>("productId"));

                            if (asset == null)
                            {
                                //Console.LogError("Couldn't find asset of id " + json.GetField("productId").i + " while loading a diff.", LOG_SEVERITY.Medium);
                                continue;
                            }

                            asset = asset.GetChildPartWithName(json.GetField<string>("partName")) as AbstractAsset;

                            if (asset == null)
                            {
                                //Console.LogError("Couldn't find asset of name " + json.GetField("partName").str + " part of " + asset.Name + " while loading a diff.", LOG_SEVERITY.Medium);
                                continue;
                            }

                            asset.GetDeleted();
                        }
                        else
                        {
                            AbstractAsset asset = TwinPlayer.Instance.GetAsset(json.GetField<int>("assetId"));

                            if (asset == null)
                            {
                                //Console.LogError("Couldn't find asset of id " + json.GetField("assetId").i + " to delete while loading a diff.", LOG_SEVERITY.Medium);
                                continue;
                            }

                            asset.GetDeleted();
                        }

                        break;
                    case DiffType.Component:
                        AbstractComponent component = TwinPlayer.Instance.GetComponent(json.GetField<int>("componentId"));

                        if (component == null)
                        {
                            //Console.LogError("Couldn't find component of id " + json.GetField("componentId").i + " while loading a diff.", LOG_SEVERITY.Medium);
                            continue;
                        }

                        component.GetCollection().RemoveComponent(component);
                        break;
                    case DiffType.MaterialAsset:
                        DigitalTwinMaker.MaterialAsset.MaterialAsset material;

                        if (!MaterialAssetManager.Instance.materialAssetDictionary.TryGetValue(json.GetField<string>("materialId"), out material) || material == null)
                            continue;

                        MaterialAssetManager.Instance.DeleteMaterialAsset(material);
                        break;
                    case DiffType.Connector:
                        AbstractConnector connector = ConnectorManager.Instance.GetConnector(json.GetField<string>("connectorId"));

                        if (connector == null)
                        {
                            //Console.LogError("Couldn't find connector of id " + json.GetField("componentId").str + " while loading a diff.", LOG_SEVERITY.Medium);
                            continue;
                        }

                        ConnectorManager.Instance.DeleteConnector(connector);
                        break;
                    case DiffType.Layer:
                        Layer layer = TwinPlayer.Instance.GetLayer(json.GetField<int>("layerId"));

                        if (layer == null)
                        {
                            //Console.LogError("Couldn't find Layer of id " + json.GetField("layerId").i + " while loading a diff.", LOG_SEVERITY.Medium);
                            continue;
                        }

                        layer.GetDeleted();
                        break;
                    case DiffType.Resource:
                        string resourceIdToDelete = json.GetField<string>("resourceId");

                        foreach (ResourceInformation info in this.resourceToAdd)
                            if (info.id == resourceIdToDelete)
                                continue;

                        if (!LocalLibrary.Instance.resources.ContainsKey(resourceIdToDelete))
                        {
                            //Console.LogError("Couldn't find component of id " + resourceIdToDelete + " while loading a diff.", LOG_SEVERITY.Medium);
                            continue;
                        }

                        ResourceInformation resource = LocalLibrary.Instance.resources[resourceIdToDelete];

                        PlayAPI.Delete(resource);
                        break;
                    case DiffType.TwinPlayer:
                        Console.LogError("Can't delete TwinPlayer from a diff save.", LOG_SEVERITY.Low);
                        break;
                    case DiffType.View:
                        /*View view = TwinPlayer.Instance.GetView((int)json.GetField("componentId").i);
                        if (component == null)
                        {
                            Console.LogError("Couldn't find component of id " + json.GetField("componentId").i + " while loading a diff.", LOG_SEVERITY.Medium);
                            continue;
                        }

                        transaction.AddIfNotNull(component.ReceiveDiff(json));*/
                        break;
                    case DiffType.ConnectorResource:
                        string pathToDelete = inetum.unityUtils.systemIO.Path.Combine(Application.dataPath, UMI3DServer.dataPath, json.GetField<string>("resourcePath"));

                        if (File.Exists(pathToDelete))
                            File.Delete(pathToDelete);

                        if (Directory.Exists(pathToDelete))
                            Directory.Delete(pathToDelete, true);

                        break;
                    default:
                        Console.LogError("Forgot to add a new DiffType switch case for <b>" + json.Type.ToString() + "</b>, contact a " + Application.productName + " Administrator.", LOG_SEVERITY.High);
                        break;
                }
            }

            this.acceptDeleteDiff = true;
        }

        public void LoadResources()
        {
            foreach (ResourceInformation resource in this.resourceToAdd)
            {
                if (LocalLibrary.Instance.resources.ContainsKey(resource.id))
                    ReplaceResource(resource);
                else
                    LoadResource(resource);
            }
        }

        public void LoadMaterialAssets()
        {
            if (this.materialsToAdd.Count > 0)
                MaterialAssetManager.Instance.LoadFromSave(this.materialsToAdd);
        }
        public void LoadScriptableObjectAssets()
        {
            if (this.scriptableObjectsToAdd.Count > 0)
                ScriptableObjectAssetManager.Instance.LoadFromSave(this.scriptableObjectsToAdd);
        }

        public void ReplaceResource(ResourceInformation resource)
        {
            resource.SetupFromMemory();

            ResourceInformation resourceToReplace = LocalLibrary.Instance.resources[resource.id];

            LocalLibrary.Instance.ReplaceResourceAndRemoveUnnecessaryFiles(resourceToReplace, resource);
        }

        public void LoadResource(ResourceInformation resource)
        {
            resource.SetupFromMemory();
            LocalLibrary.Instance.AddResource(resource);
        }

        public void LoadLayers()
        {
            foreach (LayerDescription layerDescription in this.layerToAdd)
            {
                if (layerDescription is ConnectorLayerDescription)
                {
                    var connector = ConnectorManager.Instance.GetConnector(((ConnectorLayerDescription)layerDescription).connectorId) as IPlmConnector;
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
            foreach (ViewDescription viewDescription in this.viewToAdd)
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

        public IEnumerator LoadConnectors(Action callback)
        {
            int tests = 0;
            int connectorErrors = 0;
            int errors = 0;

            foreach (RequiredConnector reqConnector in this.connectorToAdd)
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
                            tests++;
                            StartCoroutine(assetConnector.GetAssets((List<AssetInformation> lst) =>
                            {
                                tests--;
                            },
                            (WebRequestError err) =>
                            {
                                tests--;
                                errors++;
                            }));
                        }

                        if (connector is IPlmConnector plmConnector)
                        {
                            tests++;
                            StartCoroutine(plmConnector.GetProducts((List<ProductInformation> lst) =>
                            {
                                tests--;
                            },
                            (WebRequestError err) =>
                            {
                                tests--;
                                errors++;
                            }));
                        }
                    }
                }
            }

            do
            {
                yield return null;
            }
            while (tests > 0);

            callback();
        }

        private IEnumerator LoadAssets()
        {
            foreach (AssetInstance rootAsset in this.assetToAdd)
            {
                this.progressTotal++;

                var assetConnector = (IAssetConnector)ConnectorManager.Instance.GetConnector(rootAsset.connectorId);
                LoadAssetInSceneFromConnector(assetConnector, rootAsset);
            }

            yield return null;
        }

        private void LoadComponents()
        {
            foreach (ComponentDescription componentDescription in this.componentToAdd)
            {
                this.progressTotal++;

                AbstractAsset parent = null;
                if (componentDescription.parentAssetName != "")
                {
                    AbstractAsset assetParent = TwinPlayer.Instance.GetAsset(componentDescription.parentAssetId) as AbstractAsset ?? TwinPlayer.Instance.root.GetComponent<SceneNode>();
                    if (assetParent == null)
                        Debug.LogError("Shouldn't pass by here.");
                    else
                    {
                        parent = assetParent.GetChildPartWithName(componentDescription.parentAssetName) as AbstractAsset ?? assetParent;
                    }
                }
                else
                {
                    parent = TwinPlayer.Instance.GetAsset(componentDescription.parentAssetId) ?? TwinPlayer.Instance.root.GetComponent<AbstractAsset>();
                }

                SetAssetComponent(parent, componentDescription);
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
                    {
                        asset.Add(part);
                    }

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
                    {
                        newPart = PlayAPI.CreateNewAsset(asset, instance.assetId);
                    }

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

        private void SetAssetComponent(AbstractAsset asset, ComponentDescription component)
        {
            Listable l = (asset.Name == component.parentAssetName) ? asset : asset.GetChildPartWithName(component.parentAssetName);

            if (l != null)
            {
                if (l is AbstractAsset)
                {
                    AbstractAssetPrefab assetPrefab = l.GetComponent<AbstractAssetPrefab>();
                    AbstractHierarchicalAssetPrefab productPrefab = null;
                    if (l is GenericPart p)
                    {
                        productPrefab = p.Product.GetComponent<AbstractHierarchicalAssetPrefab>();
                    }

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
                        {
                            Console.Log("Component <b>" + component.componentName + "</b> could not be added to the AbstractAsset.", LOG_SEVERITY.High);
                        }
                    }
                }
            }
            else
                Console.Log("Couldn't find the part <b>" + component.parentAssetName + "</b> saved in memory while loading components.", LOG_SEVERITY.Medium);

            this.progressCount++;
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

        private void LoadAssetInSceneFromConnector(IConnector connector, AssetInstance assetInstance)
        {
            if (connector == null)
            {
                LoadNewAssetInScene(assetInstance);
                return;
            }

            Transform parent = null;
            if (assetInstance.parentAssetName != "")
            {
                AbstractAsset assetParent = TwinPlayer.Instance.GetAsset(assetInstance.parentAssetID) as AbstractAsset ?? TwinPlayer.Instance.root.GetComponent<SceneNode>();
                if (assetParent == null)
                    Debug.LogError("Shouldn't pass by here.");
                else
                {
                    parent = assetParent.GetChildPartWithName(assetInstance.parentAssetName)?.transform ?? assetParent.transform;
                }
            }
            else
            {
                parent = TwinPlayer.Instance.GetAsset(assetInstance.parentAssetID)?.transform ?? TwinPlayer.Instance.root;
            }

            switch (assetInstance.assetType)
            {
                case AssetInstance.AssetType.PRODUCT:
                    ProductInformation prodInfo = assetInstance.productInformation;
                    prodInfo.connector = connector;

                    StartCoroutine(((IPlmConnector)connector).LoadProduct(parent, prodInfo, (prod) =>
                    {
                        SetAsset(prod, assetInstance);

                        StartCoroutine(SetAssetDataSources(prod, assetInstance.dataSourceList, () =>
                        {
                            this.progressCount++;
                        }));
                    }, (prod) =>
                    {
                        Console.Log("Failed to load the product <b>" + assetInstance.name + "</b> while loading a save file.", LOG_SEVERITY.High);
                    }, assetInstance.assetId));
                    break;
                case AssetInstance.AssetType.RESOURCE:
                    ResourceAddonInformation raInfo = assetInstance.assetInformation as ResourceAddonInformation;
                    raInfo.connector = connector;

                    GameObject go = Instantiate((connector as Addon).GetResource(raInfo.id) as GameObject, parent);

                    TwinAsset asset = AbstractAsset.CreateOn<TwinAsset>(go, parent, assetInstance.assetId, raInfo.name);

                    AbstractAssetPrefab assetPrefab = asset.GetComponent<AbstractAssetPrefab>();
                    if (assetPrefab != null)
                    {
                        assetPrefab.GenerateComponents(asset);

                        SetAsset(asset, assetInstance);

                        StartCoroutine(SetAssetDataSources(asset, assetInstance.dataSourceList, () =>
                        {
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
                            this.progressCount++;
                        }));
                    }, (prod) =>
                    {
                        Console.Log("Failed to load the TwinAsset <b>" + assetInstance.name + "</b> while loading a save file.", LOG_SEVERITY.High);
                    }, assetInstance.assetId));
                    break;
                case AssetInstance.AssetType.PART:
                    Console.LogError("Can't load a part from a connector. You should not be able to attain this line without forgetting to set current state of a part after setting their origin.", LOG_SEVERITY.High, new System.Diagnostics.StackTrace());
                    break;
                default:
                    break;
            }
        }

        private void LoadNewAssetInScene(AssetInstance assetInstance)
        {
            switch (assetInstance.assetType)
            {
                case AssetInstance.AssetType.PRODUCT:
                    Console.LogError("New Object can't be a product. You should not be able to attain this line without modifying the save file by hand.", LOG_SEVERITY.High, new System.Diagnostics.StackTrace());
                    break;
                case AssetInstance.AssetType.ASSET:
                    AbstractAsset parent = null;
                    if (assetInstance.parentAssetName != "")
                    {
                        AbstractAsset assetParent = TwinPlayer.Instance.GetAsset(assetInstance.parentAssetID) as AbstractAsset ?? TwinPlayer.Instance.root.GetComponent<SceneNode>();
                        if (assetParent == null)
                            Debug.LogError("Shouldn't pass by here.");
                        else
                        {
                            parent = assetParent.GetChildPartWithName(assetInstance.parentAssetName) as AbstractAsset ?? assetParent;
                        }
                    }
                    else
                    {
                        parent = TwinPlayer.Instance.GetAsset(assetInstance.parentAssetID) ?? TwinPlayer.Instance.root.GetComponent<AbstractAsset>();
                    }

                    var asset = PlayAPI.CreateNewAsset(parent, assetInstance.assetId) as TwinAsset;

                    SetAsset(asset, assetInstance);

                    StartCoroutine(SetAssetDataSources(asset, assetInstance.dataSourceList, () =>
                    {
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

        #endregion // NEED TO DELETE THIS

        #region Update Diff Memory

        public void UpdateMemory(bool updateCurrentState = true)
        {
            this.toModify.Clear();
            this.pathToZip.Clear();

            MemorizeTwinPlayerSettings(updateCurrentState);

            MemorizeConnectors(updateCurrentState);

            MemorizeResources(updateCurrentState);

            MemorizeLayers(updateCurrentState);

            MemorizeViews(updateCurrentState);

            MemorizeAssets(updateCurrentState);

            MemorizeComponents(updateCurrentState);

            MemorizeGraphEditor(updateCurrentState);

            MemorizeMaterialAsset(updateCurrentState);

            MemorizeScriptableObjectAsset(updateCurrentState);
        }

        private void MemorizeTwinPlayerSettings(bool updateCurrentState)
        {
            AddToModifyDiff(TwinPlayer.Instance.GetDiffSave());

            if (updateCurrentState)
                TwinPlayer.Instance.SetCurrentState();
        }

        private void MemorizeConnectors(bool updateCurrentState)
        {
            this.connectorToAdd.Clear();

            RequiredConnector rConnector;

            foreach (AbstractConnector connector in ConnectorManager.Instance.GetConnectors())
            {
                if (connector.CurrentState == null)
                {
                    rConnector = new RequiredConnector()
                    {
                        connectorType = connector.GetType().ToString(),
                        id = connector.connectorId,
                        ConnectorVersion = connector.connectorVersion,
                        CreationInfo = connector.info
                    };
                    this.connectorToAdd.Add(rConnector);
                }
                else
                {
                    AddToModifyDiff(connector.GetDiffSave());
                }

                if (updateCurrentState)
                    connector.SetCurrentState();
            }
        }

        public void MemorizeResources(bool updateCurrentState)
        {
            this.resourceToAdd.Clear();

            foreach (ResourceInformation information in LocalLibrary.Instance.resources.Values)
            {
                if (information.CurrentState == null)
                {
                    information.SetupMemory();

                    this.resourceToAdd.Add(information);

                    this.pathToZip.AddRange(information.formatValuesForMemory);
                }
                else
                {
                    TwinMemoryDiffModification json = information.GetDiffSave();

                    AddToModifyDiff(json);

                    if (json != null && json.HasField("addedFormatValues"))
                    {
                        var values = new List<string>();

                        foreach (string str in json.GetField<List<string>>("addedFormatValues"))
                            this.pathToZip.Add(str);
                    }
                }

                if (updateCurrentState)
                    information.SetCurrentState();
            }
        }

        private void MemorizeLayers(bool updateCurrentState)
        {
            this.layerToAdd.Clear();

            foreach (Layer layer in TwinPlayer.Instance.GetAllLayers())
            {
                if (layer.CurrentState == null)
                {
                    if (layer is ConnectorLayer)
                    {
                        this.layerToAdd.Add(new ConnectorLayerDescription
                        {
                            id = layer.id,
                            name = layer.name,
                            connectorId = ((ConnectorLayer)layer).connector.connectorId
                        });
                    }
                    else
                    {
                        this.layerToAdd.Add(new LayerDescription
                        {
                            id = layer.id,
                            name = layer.name
                        });
                    }
                }
                else
                {
                    AddToModifyDiff(layer.GetDiffSave());
                }

                if (updateCurrentState)
                    layer.SetCurrentState();
            }
        }

        private void MemorizeViews(bool updateCurrentState)
        {
            /*
            viewToAdd.Clear();

            foreach (View view in TwinPlayer.Instance.GetAllViews())
            {
                if (view.CurrentState == null)
                {
                    viewToAdd.Add(new ViewDescription
                    {
                        id = view.id,
                        name = view.name,
                        root = ViewNodeToDescription(view.root)
                    });
                }
                else
                {
                    AddToModifyDiff(view.GetDiffSave());
                }
                
                if (updateCurrentState)
                    view.SetCurrentState();
            }
            */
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

        private void MemorizeAssets(bool updateCurrentState)
        {
            this.assetToAdd.Clear();

            foreach (SceneNode sceneNode in TwinPlayer.Instance.GetAllSceneNode())
            {
                if (sceneNode.CurrentState == null)
                    this.assetToAdd.Add(ObjectToAssetInstance(sceneNode));
                else
                    AddToModifyDiff(sceneNode.GetDiffSave());

                if (updateCurrentState)
                    sceneNode.SetCurrentState();
            }

            foreach (TwinAsset asset in TwinPlayer.Instance.GetAllAssets())
            {
                if (asset.CurrentState == null)
                    this.assetToAdd.Add(ObjectToAssetInstance(asset));
                else
                    AddToModifyDiff(asset.GetDiffSave());

                if (updateCurrentState)
                    asset.SetCurrentState();
            }

            foreach (GenericPart part in TwinPlayer.Instance.GetAllParts())
            {
                if (part.CurrentState == null)
                    this.assetToAdd.Add(ObjectToAssetInstance(part));
                else
                    AddToModifyDiff(part.GetDiffSave());

                if (updateCurrentState)
                    part.SetCurrentState();
            }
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

            return res;
        }

        private AssetInstance ProcessPart(GenericPart part)
        {
            var resPart = new AssetInstance()
            {
                assetId = part.id,
                connectorId = (part.isNewPart) ? "" : part.Product.Connector.connectorId,
                label = part.Label,
                isHidden = !part.IsVisibleForMemory(),
                isAlwaysVisible = part.IsAlwaysVisible,
                immersiveOnly = part.ImmersiveOnly,
                blockingInteraction = part.BlockingInteraction,
                traversable = part.Traversable,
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

            return resPart;
        }

        private ComponentDescription ComponentToComponentDescription(AbstractComponent component)
        {
            bool parentIsPart = component.GetCollection() is GenericPart;
            int parentId = (parentIsPart && !(component.GetCollection() as GenericPart).isNewPart) ? (component.GetCollection() as GenericPart).Product.id : (component.GetCollection() as AbstractAsset).id;
            var des = new ComponentDescription
            {
                componentName = component.GetType().ToString(),
                parentAssetId = parentId,
                parentAssetName = (component.GetCollection() as AbstractAsset).Name,
                componentInformation = component.GetInformation(),
                componentId = component.id,
                connectorId = component.Connector?.connectorId,
                information = component.Information,
            };

            return des;
        }

        private AssetInstance ObjectToAssetInstance(object o)
        {

            if (o.GetType() == typeof(GenericProduct))
            {
                return GenericProductToAssetInstance(o as GenericProduct);
            }

            if (o.GetType() == typeof(TwinAsset))
            {
                return TwinAssetToAssetInstance(o as TwinAsset);
            }

            if (o.GetType() == typeof(SceneNode))
            {
                return AbstractAssetToAssetInstance(o as SceneNode);
            }

            if (o.GetType() == typeof(GenericPart))
            {
                return ProcessPart(o as GenericPart);
            }

            Console.LogError("<b>ObjectToAssetInstance(object o)</b> : object is not a product or twinAsset.", LOG_SEVERITY.High, new System.Diagnostics.StackTrace());

            return null;
        }

        public void MemorizeComponents(bool updateCurrentState)
        {
            this.componentToAdd.Clear();

            foreach (AbstractComponent component in TwinPlayer.Instance.GetAllComponents())
            {
                if (component.CurrentState == null)
                {
                    this.componentToAdd.Add(ComponentToComponentDescription(component));
                }
                else
                {
                    AddToModifyDiff(component.GetDiffSave());
                }

                if (updateCurrentState)
                    component.SetCurrentState();
            }
        }

        public void MemorizeGraphEditor(bool updateCurrentState)
        {
            AddToModifyDiff((Intraverse.GraphEditor.Common.GraphEditor.controller as IntraverseGraphEditorController).GetDiffSave());

            if (updateCurrentState)
                (Intraverse.GraphEditor.Common.GraphEditor.controller as IntraverseGraphEditorController).SetCurrentState();
        }

        public void MemorizeMaterialAsset(bool updateCurrentState)
        {
            this.materialsToAdd.Clear();
            MaterialAssetManager.Instance.materialAssetDictionary.Values.ForEach(v =>
            {
                if (v.CurrentState == null)
                    this.materialsToAdd.Add(v.GetInformation());
                else
                    AddToModifyDiff(v.GetDiffSave());

                if (updateCurrentState)
                    v.SetCurrentState();
            });
        }
        public void MemorizeScriptableObjectAsset(bool updateCurrentState)
        {
            this.scriptableObjectsToAdd.Clear();
            ScriptableObjectAssetManager.Instance.scriptableObjectAssetDictionary.Values.ForEach(v =>
            {
                if (v.CurrentState == null)
                    this.scriptableObjectsToAdd.Add(v.GetInformation());
                else
                    AddToModifyDiff(v.GetDiffSave());

                if (updateCurrentState)
                    v.SetCurrentState();
            });
        }
        #endregion
    }

    /// <summary>
    /// Represents a save modification
    /// </summary>
    [Serializable]
    public class TwinMemoryDiffModification
    {
        public DiffType Type { get; set; }

        /// <summary>
        /// One entry per modification. Modification objects must be serializable.
        /// </summary>
        public Dictionary<string, object> Modifications { get; set; } = new();

        [Newtonsoft.Json.JsonIgnore]
        public int ModificationsCount => this.Modifications.Count;

        #region Methods

        public void SetField(string fieldName, object value)
        {
            this.Modifications[fieldName] = value;
        }

        public T GetField<T>(string fieldName)
        {
            if (this.Modifications.ContainsKey(fieldName) && this.Modifications[fieldName] is T val)
                return val;
            else
            {
                object data = this.Modifications[fieldName];

                if (typeof(T) == typeof(int) && data is long l)
                {
                    object i = System.Convert.ToInt32(l);

                    return (T)i;
                }

                return default;
            }
        }

        public bool HasField(string fieldName) => this.Modifications.ContainsKey(fieldName);

        public void RemoveField(string fieldName)
        {
            if (HasField(fieldName))
                this.Modifications.Remove(fieldName);
        }

        #endregion
    }
}