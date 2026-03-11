using DigitalTwinMaker.Connector;
using DigitalTwinMaker.Factory;
using DigitalTwinMaker.Scene;
using System;
using System.Collections.Generic;

namespace DigitalTwinMaker
{
    public interface IProjectEditionService
    {
        bool IsSceneLoading();

        bool IsSceneDiffLoading();

        /// <summary>
        /// Create a component by its name.
        /// </summary>
        /// <param name="typeName">Name of the component.</param>
        /// <returns>The created component.</returns>
        AbstractComponent GetDTMComponent(string typeName);

        // TwinAssets

        TwinAsset GetAsset(int id);

        void AddAsset(TwinAsset asset);

        void RemoveAsset(TwinAsset asset);

        void RemoveAsset(int id);

        IEnumerable<TwinAsset> GetAllAssets();

        /*
        void ChangeAssetId(TwinAsset twinAsset, int newId);
        {
            if (assets.ContainsKey(newId););
            {
                ChangeAssetId(assets[newId], IdGenerator(););;
            }

            RemoveAsset(twinAsset.id);;
            twinAsset.id = newId;
            AddAsset(twinAsset);;
        }
        */

        // SceneNode

        SceneNode GetSceneNode(int id);

        void AddSceneNode(SceneNode sceneNode);

        void RemoveSceneNode(SceneNode sceneNode);

        void RemoveSceneNode(int id);

        IEnumerable<SceneNode> GetAllSceneNode();


        // GenericParts

        GenericPart GetPart(int id);

        void AddPart(GenericPart part);

        void RemovePart(GenericPart part);

        void RemovePart(int id);

        IEnumerable<GenericPart> GetAllParts();

        // AbstractComponents

        AbstractComponent GetComponent(int id);

        void AddComponent(AbstractComponent component);

        void RemoveComponent(AbstractComponent component);

        void RemoveComponent(int id);

        IEnumerable<AbstractComponent> GetAllComponents();

        void ChangeComponentId(AbstractComponent component, int newId);

        // DataSources

        DataSource GetDataSource(int id);

        void AddDataSource(DataSource dataSource);

        void RemoveDataSource(DataSource dataSource);

        void RemoveDataSource(int id);

        IEnumerable<DataSource> GetAllDataSources();

        void ChangeDataSourceId(DataSource dataSource, int newId);

        void WaitForDataSource(int id, Action<DataSource> callback);

        void RemoveWaitForDataSource(int id, Action<DataSource> callback);

        // Layers

        Layer GetLayer(int id);

        ConnectorLayer GetLayer(IPlmConnector connector, string name);

        Layer GetLayer(string name);

        bool OnLayerRename(Layer layer, string lastName, string newName);

        void AddLayer(Layer layer);

        void RemoveLayer(Layer layer);

        void RemoveLayer(int id);

        void RemoveLayer(string name);

        IEnumerable<Layer> GetAllLayers();

        IEnumerable<Layer> GetAllCustomLayers();

        IEnumerable<ConnectorLayer> GetAllConnectorLayers();

        void ChangeLayerId(Layer layer, int newId);

        // Views

        View GetView(int id);

        View GetView(string name);

        bool OnViewRename(View view, string lastName, string newName);

        void AddView(View view);

        void RemoveView(View view);

        void RemoveView(int id);

        void RemoveView(string name);

        IEnumerable<View> GetAllViews();

        void ChangeViewId(View view, int newId);

        // View Nodes

        ViewNode GetViewNode(int id);

        void AddViewNode(ViewNode viewNode);

        void RemoveViewNode(ViewNode viewNode);

        void RemoveViewNode(int id);

        IEnumerable<ViewNode> GetAllViewNodes();

        void ChangeViewNodeId(ViewNode viewNode, int newId);


        List<Addon.AddonMemory> GetAddonsInScene();
    }
}
