using DigitalTwinMaker.Connector;
using DigitalTwinMaker.Scene;
using UnityEngine;

namespace DigitalTwinMaker
{
    public class AssetDeleteUndoRedoAction : AbstractUndoRedoAction
    {
        #region Fields

        private readonly int id;
        private readonly int parentId = -1;
        private readonly string parentName = null;
        private readonly AssetInstance assetInstance;

        #endregion

        #region Constructor

        public AssetDeleteUndoRedoAction(TwinAsset asset)
        {
            this.id = asset.id;

            var parent = asset.GetParent() as AbstractAsset;

            if (parent == null)
            {
                Console.Log("Parent of <b>" + asset.Label + "</b> not found while creating the undo action of deleting <b>" + asset.Label + "</b>.", LOG_SEVERITY.High);
            }
            else if (parent is GenericPart part)
            {
                this.parentId = part.Product.id;
                this.parentName = part.Name;
            }
            else
                this.parentId = parent.id;

            this.assetInstance = TwinMemory.currentTwinMemory.ObjectToAssetInstance(asset);
        }

        #endregion

        #region Undo/Redo

        public override void Undo()
        {
            AbstractAsset asset;

            asset = UndoRedoManager.GetAsset(this.parentId, this.parentName, "Passing its delete undo.");

            if (asset != null)
            {
                IConnector connector = (IAssetConnector)ConnectorManager.Instance.GetConnector(this.assetInstance.connectorId);

                TwinMemory.currentTwinMemory.nextTimeCheck = Time.realtimeSinceStartup + 60000f;
                TwinPlayer.StartCoroutine(TwinMemory.currentTwinMemory.LoadAssetInSceneFromConnector(connector, asset.transform, this.assetInstance, true));
            }

            UndoRedoManager.CanUndoOrRedo = true;
        }

        public override void Redo()
        {
            TwinAsset asset;

            asset = (TwinAsset)UndoRedoManager.GetAsset(this.id, null, "Passing its delete redo.");

            if (asset != null)
            {
                PlayAPI.Delete(asset, false);
            }

            UndoRedoManager.CanUndoOrRedo = true;
        }

        #endregion
    }
}