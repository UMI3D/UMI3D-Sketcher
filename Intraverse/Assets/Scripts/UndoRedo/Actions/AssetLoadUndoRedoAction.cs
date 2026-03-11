using DigitalTwinMaker.Connector;
using DigitalTwinMaker.Scene;
using UnityEngine;

namespace DigitalTwinMaker
{
    public class AssetLoadUndoRedoAction : AbstractUndoRedoAction
    {
        #region Fields

        private readonly int id;
        private readonly int parentId = -1;
        private readonly string parentName = null;
        private readonly AssetInstance assetInstance;

        #endregion

        #region Constructor

        public AssetLoadUndoRedoAction(AbstractAsset asset)
        {
            id = asset.id;

            var parent = asset.GetParent() as AbstractAsset;

            if (parent == null)
            {
                Console.Log("Parent of <b>" + asset.Label + "</b> not found while creating the undo action of loading <b>" + asset.Label + "</b>.", LOG_SEVERITY.High);
            }
            else if (parent is GenericPart part)
            {
                parentId = part.Product.id;
                parentName = part.Name;
            }
            else
                parentId = parent.id;

            assetInstance = TwinMemory.currentTwinMemory.ObjectToAssetInstance(asset);
        }

        #endregion

        #region Undo/Redo

        public override void Undo()
        {
            TwinAsset asset;

            asset = (TwinAsset)UndoRedoManager.GetAsset(id, null, "Passing its Loading undo.");

            if (asset != null)
                PlayAPI.Delete(asset, false);

            UndoRedoManager.CanUndoOrRedo = true;
        }

        public override void Redo()
        {
            AbstractAsset asset;

            asset = UndoRedoManager.GetAsset(parentId, parentName, "Loading the asset under the root instead of as its child on this redo.");

            IConnector connector = (IAssetConnector)ConnectorManager.Instance.GetConnector(assetInstance.connectorId);

            TwinMemory.currentTwinMemory.nextTimeCheck = Time.realtimeSinceStartup + 60000f;
            TwinPlayer.StartCoroutine(TwinMemory.currentTwinMemory.LoadAssetInSceneFromConnector(connector, asset?.transform, assetInstance));

            UndoRedoManager.CanUndoOrRedo = true;
        }

        #endregion
    }
}