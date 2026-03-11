using DigitalTwinMaker.Connector;
using DigitalTwinMaker.MaterialAsset;
using DigitalTwinMaker.ScriptableObjectAsset;
using DigitalTwinMaker.Scene;
using Dreamtime.Modding.Import;
using dtm.process;
using dtm.process.localization;
using Gfi.Utils.Json;
using inetum.unityUtils;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using umi3d.edk;
using UnityEngine;
using Intraverse.GraphEditor.Implementation.Controller;

namespace DigitalTwinMaker
{
    public class TwinMemoryDiff : MonoBehaviour
    {
        // For Zipper Reader and Writer
        [HideInInspector] public List<string> pathToZip = new List<string>();
        [HideInInspector] public List<string> modPathToZip = new List<string>();

        //For Json Reader and Writer
        [HideInInspector] public List<AssetInstance> assetToAdd = new List<AssetInstance>();
        [HideInInspector] public List<AssetMaterialAssetInformation> materialsToAdd = new List<AssetMaterialAssetInformation>();
        [HideInInspector] public List<AssetScriptableObjectAssetInformation> scriptableObjectsToAdd = new List<AssetScriptableObjectAssetInformation>();
        [HideInInspector] public List<RequiredConnector> connectorToAdd = new List<RequiredConnector>();
        [HideInInspector] public List<ResourceInformation> resourceToAdd = new List<ResourceInformation>();
        [HideInInspector] public List<ComponentDescription> componentToAdd = new List<ComponentDescription>();
        [HideInInspector] public List<LayerDescription> layerToAdd = new List<LayerDescription>();
        [HideInInspector] public List<ViewDescription> viewToAdd = new List<ViewDescription>();
        [HideInInspector] public List<LocalizedStringInformation> localizedStrings = new List<LocalizedStringInformation>();
        [HideInInspector] public List<JSONObject> toModify = new List<JSONObject>();
        [HideInInspector] public List<JSONObject> toDelete = new List<JSONObject>();

        // Utility
        [HideInInspector] public static TwinMemoryDiff Instance;

        private bool acceptDeleteDiff = true;

        [HideInInspector] public bool lockDiffs = false;

        private readonly Dictionary<IConnector, List<DataSource>> dataSources = new Dictionary<IConnector, List<DataSource>>();
        private readonly HashSet<DataSource> dataSourceEntriesLoaded = new HashSet<DataSource>();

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

        public void AddToDeleteDiff(JSONObject json)
        {
            if (json != null && acceptDeleteDiff && !lockDiffs)
                toDelete.Add(json);
        }

        public void Clean()
        {
            toDelete.Clear();
            modPathToZip.Clear();
        }

        public void AddToModifyDiff(JSONObject json)
        {
            if (json != null && !lockDiffs)
                toModify.Add(json);
        }

        public bool HasSomethingToSave()
        {
            return (assetToAdd.Count > 0 || connectorToAdd.Count > 0 || resourceToAdd.Count > 0 ||
                    componentToAdd.Count > 0 || layerToAdd.Count > 0 || viewToAdd.Count > 0 ||
                    materialsToAdd.Count > 0 || scriptableObjectsToAdd.Count > 0 ||
                    toModify.Count > 0 || toDelete.Count > 0 || modPathToZip.Count > 0 || pathToZip.Count > 0 ||
                    (localizedStrings?.Count ?? 0) > 0);
        }

        #region Load Diff Memory

        private int progressCount;
        private int progressTotal;

        public void LoadFromMemory(Action callback, TwinData data, ITwinReader reader)
        {
            progressCount = 0;
            progressTotal = 0;

            reader.ReadToTwinMemoryDiffFirstPass(data, this);

            dataSources.Clear();
            dataSourceEntriesLoaded.Clear();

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
            } while (progressCount < progressTotal);

            LoadComponents();

            LoadLocalizedStrings();

            LoadDiffs();

            LoadDeletes();

            TwinPlayer.Instance.SetCurrentStateToEveryDiff();

            toDelete.Clear();

            callback?.Invoke();
        }

        public void LoadLocalizedStrings()
        {
            if (localizedStrings != null)
            {
                LocalizedStringManager.Load(localizedStrings);
            }
        }

        public void LoadDiffs()
        {
            Transaction transaction = TransactionHelper.Create(true);

            foreach (JSONObject json in toModify)
            {
                if (Enum.TryParse(json.GetField("type").str, out DiffType type))
                {
                    switch (type)
                    {
                        case DiffType.Asset:
                            if (json.HasField("productId"))
                            {
                                AbstractAsset asset = TwinPlayer.Instance.GetAsset((int)json.GetField("productId").i);

                                if (asset == null)
                                {
                                    //Console.LogError("Couldn't find asset of id " + json.GetField("productId").i + " while loading a diff.", LOG_SEVERITY.Medium);
                                    continue;
                                }

                                asset = asset.GetChildPartWithName(json.GetField("partName").str) as AbstractAsset;

                                if (asset == null)
                                {
                                    //Console.LogError("Couldn't find asset of name " + json.GetField("partName").str + " part of " + asset.Name + " while loading a diff.", LOG_SEVERITY.Medium);
                                    continue;
                                }

                                transaction.AddIfNotNull(asset.ReceiveDiff(json));
                            }
                            else
                            {
                                AbstractAsset asset = TwinPlayer.Instance.GetAsset((int)json.GetField("assetId").i);

                                if (asset == null)
                                {
                                    //Console.LogError("Couldn't find asset of id " + json.GetField("assetId").i + " while loading a diff.", LOG_SEVERITY.Medium);
                                    continue;
                                }

                                transaction.AddIfNotNull(asset.ReceiveDiff(json));
                            }

                            break;
                        case DiffType.Component:
                            AbstractComponent component = TwinPlayer.Instance.GetComponent((int)json.GetField("componentId").i);
                            if (component == null)
                            {
                                //Console.LogError("Couldn't find component of id " + json.GetField("componentId").i + " while loading a diff.", LOG_SEVERITY.Medium);
                                continue;
                            }

                            transaction.AddIfNotNull(component.ReceiveDiff(json));
                            break;
                        case DiffType.MaterialAsset:
                            DigitalTwinMaker.MaterialAsset.MaterialAsset material;

                            if (!MaterialAssetManager.Instance.materialAssetDictionary.TryGetValue(json.GetField("materialId").str, out material) || material == null)
                                continue;

                            transaction.AddIfNotNull(material.ReceiveDiff(json));
                            break;

                        case DiffType.Connector:
                            IConnector connector = ConnectorManager.Instance.GetConnector(json.GetField("connectorId").str);
                            if (connector == null)
                            {
                                //Console.LogError("Couldn't find connector of id " + json.GetField("componentId").str + " while loading a diff.", LOG_SEVERITY.Medium);
                                continue;
                            }

                            transaction.AddIfNotNull(connector.ReceiveDiff(json));
                            break;
                        case DiffType.Layer:
                            Layer layer = TwinPlayer.Instance.GetLayer((int)json.GetField("layerId").i);
                            if (layer == null)
                            {
                                //Console.LogError("Couldn't find Layer of id " + json.GetField("layerId").i + " while loading a diff.", LOG_SEVERITY.Medium);
                                continue;
                            }

                            transaction.AddIfNotNull(layer.ReceiveDiff(json));
                            break;
                        case DiffType.Resource:
                            if (!LocalLibrary.Instance.resources.ContainsKey(json.GetField("resourceId").str))
                            {
                                //Console.LogError("Couldn't find component of id " + json.GetField("resourceId").str + " while loading a diff.", LOG_SEVERITY.Medium);
                                continue;
                            }

                            ResourceInformation resource = LocalLibrary.Instance.resources[json.GetField("resourceId").str];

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
                        case DiffType.ProcessEditor:
                            transaction.AddIfNotNull(ProcessEditorModel.Instance.ReceiveDiff(json));
                            break;
                        case DiffType.GraphEditor:
                            transaction.AddIfNotNull((Intraverse.GraphEditor.Common.GraphEditor.controller as IntraverseGraphEditorController).ReceiveDiff(json));
                            break;
                        default:
                            Console.LogError("Forgot to add a new DiffType switch case for <b>" + type.ToString() + "</b>, contact a Dreamtime " + Application.productName + ".", LOG_SEVERITY.High);
                            break;
                    }
                }
                else
                {
                    Console.LogError("Diff Save type <b>" + json.GetField("type").str + "</b> to modify couldn't be found.", LOG_SEVERITY.High);
                }
            }

            TransactionHelper.Dispatch(transaction);
        }

        public void LoadDeletes()
        {
            acceptDeleteDiff = false;
            foreach (JSONObject json in toDelete)
            {
                if (Enum.TryParse(json.GetField("type").str, out DiffType type))
                {
                    switch (type)
                    {
                        case DiffType.Asset:
                            if (json.HasField("productId"))
                            {
                                AbstractAsset asset = TwinPlayer.Instance.GetAsset((int)json.GetField("productId").i);

                                if (asset == null)
                                {
                                    //Console.LogError("Couldn't find asset of id " + json.GetField("productId").i + " while loading a diff.", LOG_SEVERITY.Medium);
                                    continue;
                                }

                                asset = asset.GetChildPartWithName(json.GetField("partName").str) as AbstractAsset;

                                if (asset == null)
                                {
                                    //Console.LogError("Couldn't find asset of name " + json.GetField("partName").str + " part of " + asset.Name + " while loading a diff.", LOG_SEVERITY.Medium);
                                    continue;
                                }

                                asset.GetDeleted();
                            }
                            else
                            {
                                AbstractAsset asset = TwinPlayer.Instance.GetAsset((int)json.GetField("assetId").i);

                                if (asset == null)
                                {
                                    //Console.LogError("Couldn't find asset of id " + json.GetField("assetId").i + " to delete while loading a diff.", LOG_SEVERITY.Medium);
                                    continue;
                                }

                                asset.GetDeleted();
                            }

                            break;
                        case DiffType.Component:
                            AbstractComponent component = TwinPlayer.Instance.GetComponent((int)json.GetField("componentId").i);

                            if (component == null)
                            {
                                //Console.LogError("Couldn't find component of id " + json.GetField("componentId").i + " while loading a diff.", LOG_SEVERITY.Medium);
                                continue;
                            }

                            component.GetCollection().RemoveComponent(component);
                            break;
                        case DiffType.MaterialAsset:
                            DigitalTwinMaker.MaterialAsset.MaterialAsset material;

                            if (!MaterialAssetManager.Instance.materialAssetDictionary.TryGetValue(json.GetField("materialId").str, out material) || material == null)
                                continue;

                            MaterialAssetManager.Instance.DeleteMaterialAsset(material);
                            break;
                        case DiffType.Connector:
                            AbstractConnector connector = ConnectorManager.Instance.GetConnector(json.GetField("connectorId").str);

                            if (connector == null)
                            {
                                //Console.LogError("Couldn't find connector of id " + json.GetField("componentId").str + " while loading a diff.", LOG_SEVERITY.Medium);
                                continue;
                            }

                            ConnectorManager.Instance.DeleteConnector(connector);
                            break;
                        case DiffType.Layer:
                            Layer layer = TwinPlayer.Instance.GetLayer((int)json.GetField("layerId").i);

                            if (layer == null)
                            {
                                //Console.LogError("Couldn't find Layer of id " + json.GetField("layerId").i + " while loading a diff.", LOG_SEVERITY.Medium);
                                continue;
                            }

                            layer.GetDeleted();
                            break;
                        case DiffType.Resource:
                            string resourceIdToDelete = json.GetField("resourceId").str;

                            foreach (ResourceInformation info in resourceToAdd)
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
                            string pathToDelete = inetum.unityUtils.Path.Combine(Application.dataPath, UMI3DServer.dataPath, json.GetField("resourcePath").str);

                            if (File.Exists(pathToDelete))
                                File.Delete(pathToDelete);

                            if (Directory.Exists(pathToDelete))
                                Directory.Delete(pathToDelete, true);

                            break;
                        default:
                            Console.LogError("Forgot to add a new DiffType switch case for <b>" + type.ToString() + "</b>, contact a " + Application.productName + " Administrator.", LOG_SEVERITY.High);
                            break;
                    }
                }
                else
                {
                    Console.LogError("Diff Save type <b>" + json.GetField("type") + "</b> to modify couldn't be found.", LOG_SEVERITY.High);
                }
            }

            acceptDeleteDiff = true;
        }

        public void LoadResources()
        {
            foreach (ResourceInformation resource in resourceToAdd)
            {
                if (LocalLibrary.Instance.resources.ContainsKey(resource.id))
                    ReplaceResource(resource);
                else
                    LoadResource(resource);
            }
        }

        public void LoadMaterialAssets()
        {
            if (materialsToAdd.Count > 0)
                MaterialAssetManager.Instance.LoadFromSave(materialsToAdd);
        }
        public void LoadScriptableObjectAssets()
        {
            if (scriptableObjectsToAdd.Count > 0)
                ScriptableObjectAssetManager.Instance.LoadFromSave(scriptableObjectsToAdd);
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
            foreach (LayerDescription layerDescription in layerToAdd)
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
            foreach (ViewDescription viewDescription in viewToAdd)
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

            foreach (RequiredConnector reqConnector in connectorToAdd)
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
            foreach (AssetInstance rootAsset in assetToAdd)
            {
                progressTotal++;

                var assetConnector = (IAssetConnector)ConnectorManager.Instance.GetConnector(rootAsset.connectorId);
                LoadAssetInSceneFromConnector(assetConnector, rootAsset);
            }

            yield return null;
        }

        private void LoadComponents()
        {
            foreach (ComponentDescription componentDescription in componentToAdd)
            {
                progressTotal++;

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

            progressCount++;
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
                            progressCount++;
                        }));
                    }, (prod) =>
                    {
                        Console.Log("Failed to load the product <b>" + assetInstance.name + "</b> while loading a save file.", LOG_SEVERITY.High);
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
                            progressCount++;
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

        #endregion // NEED TO DELETE THIS

        #region Update Diff Memory

        public void UpdateMemory(bool updateCurrentState = true)
        {
            toModify.Clear();
            pathToZip.Clear();

            MemorizeTwinPlayerSettings(updateCurrentState);

            MemorizeConnectors(updateCurrentState);

            MemorizeResources(updateCurrentState);

            MemorizeLayers(updateCurrentState);

            MemorizeViews(updateCurrentState);

            MemorizeAssets(updateCurrentState);

            MemorizeComponents(updateCurrentState);

            MemorizeLocalizedStrings(updateCurrentState);

            MemorizeProcessEditor(updateCurrentState);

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
            connectorToAdd.Clear();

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
                    connectorToAdd.Add(rConnector);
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
            resourceToAdd.Clear();

            foreach (ResourceInformation information in LocalLibrary.Instance.resources.Values)
            {
                if (information.CurrentState == null)
                {
                    information.SetupMemory();

                    resourceToAdd.Add(information);

                    pathToZip.AddRange(information.formatValuesForMemory);
                }
                else
                {
                    JSONObject json = information.GetDiffSave();

                    AddToModifyDiff(json);

                    if (json != null && json.HasField("addedFormatValues"))
                    {
                        var values = new List<string>();

                        foreach (Gfi.Utils.Json.JSONObject jsonObject in json.GetField("addedFormatValues").list)
                            pathToZip.Add(jsonObject.str);
                    }
                }

                if (updateCurrentState)
                    information.SetCurrentState();
            }
        }

        private void MemorizeLayers(bool updateCurrentState)
        {
            layerToAdd.Clear();

            foreach (Layer layer in TwinPlayer.Instance.GetAllLayers())
            {
                if (layer.CurrentState == null)
                {
                    if (layer is ConnectorLayer)
                    {
                        layerToAdd.Add(new ConnectorLayerDescription
                        {
                            id = layer.id,
                            name = layer.name,
                            connectorId = ((ConnectorLayer)layer).connector.connectorId
                        });
                    }
                    else
                    {
                        layerToAdd.Add(new LayerDescription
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

        private void MemorizeAssets(bool updateCurrentState)
        {
            assetToAdd.Clear();

            foreach (SceneNode sceneNode in TwinPlayer.Instance.GetAllSceneNode())
            {
                if (sceneNode.CurrentState == null)
                    assetToAdd.Add(ObjectToAssetInstance(sceneNode));
                else
                    AddToModifyDiff(sceneNode.GetDiffSave());

                if (updateCurrentState)
                    sceneNode.SetCurrentState();
            }

            foreach (TwinAsset asset in TwinPlayer.Instance.GetAllAssets())
            {
                if (asset.CurrentState == null)
                    assetToAdd.Add(ObjectToAssetInstance(asset));
                else
                    AddToModifyDiff(asset.GetDiffSave());

                if (updateCurrentState)
                    asset.SetCurrentState();
            }

            foreach (GenericPart part in TwinPlayer.Instance.GetAllParts())
            {
                if (part.CurrentState == null)
                    assetToAdd.Add(ObjectToAssetInstance(part));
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
            componentToAdd.Clear();

            foreach (AbstractComponent component in TwinPlayer.Instance.GetAllComponents())
            {
                if (component.CurrentState == null)
                {
                    componentToAdd.Add(ComponentToComponentDescription(component));
                }
                else
                {
                    AddToModifyDiff(component.GetDiffSave());
                }

                if (updateCurrentState)
                    component.SetCurrentState();
            }
        }

        public void MemorizeLocalizedStrings(bool updateCurrentState)
        {
            if (LocalizedStringManager.HasDiff)
                localizedStrings = LocalizedStringManager.GetSave();
            else
                localizedStrings = null;

            if (updateCurrentState)
                LocalizedStringManager.HasDiff = false;
        }

        public void MemorizeProcessEditor(bool updateCurrentState)
        {
            AddToModifyDiff(ProcessEditorModel.Instance.GetDiffSave());

            if (updateCurrentState)
                ProcessEditorModel.Instance.SetCurrentState();
        }

        public void MemorizeGraphEditor(bool updateCurrentState)
        {
            AddToModifyDiff((Intraverse.GraphEditor.Common.GraphEditor.controller as IntraverseGraphEditorController).GetDiffSave());

            if (updateCurrentState)
                (Intraverse.GraphEditor.Common.GraphEditor.controller as IntraverseGraphEditorController).SetCurrentState();
        }

        public void MemorizeMaterialAsset(bool updateCurrentState)
        {
            materialsToAdd.Clear();
            MaterialAssetManager.Instance.materialAssetDictionary.Values.ForEach(v =>
            {
                if (v.CurrentState == null)
                    materialsToAdd.Add(v.GetInformation());
                else
                    AddToModifyDiff(v.GetDiffSave());

                if (updateCurrentState)
                    v.SetCurrentState();
            });
        }
        public void MemorizeScriptableObjectAsset(bool updateCurrentState)
        {
            scriptableObjectsToAdd.Clear();
            ScriptableObjectAssetManager.Instance.scriptableObjectAssetDictionary.Values.ForEach(v =>
            {
                if (v.CurrentState == null)
                    scriptableObjectsToAdd.Add(v.GetInformation());
                else
                    AddToModifyDiff(v.GetDiffSave());

                if (updateCurrentState)
                    v.SetCurrentState();
            });
        }
        #endregion
    }
}