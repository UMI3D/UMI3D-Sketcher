using DigitalTwinMaker.Scene;
using System.Collections.Generic;

namespace DigitalTwinMaker
{
    public class AssetBlockingInteractionUndoRedoAction : AbstractUndoRedoAction
    {
        #region Fields

        private readonly List<int> id = new List<int>();
        private readonly List<string> name = new List<string>();
        private readonly bool value;

        #endregion

        #region Constructor

        public AssetBlockingInteractionUndoRedoAction(List<AbstractAsset> assets, bool value)
        {
            foreach (AbstractAsset asset in assets)
            {
                if (asset.BlockingInteraction != value)
                {
                    if (asset is GenericPart part)
                    {
                        id.Add(part.Product.id);
                        name.Add(part.Name);
                    }
                    else
                    {
                        id.Add(asset.id);
                        name.Add(null);
                    }
                }
            }

            this.value = value;
        }

        public AssetBlockingInteractionUndoRedoAction(AbstractAsset asset, bool value)
        {
            if (asset is GenericPart part)
            {
                id.Add(part.Product.id);
                name.Add(part.Name);
            }
            else
            {
                id.Add(asset.id);
                name.Add(null);
            }

            this.value = value;
        }

        #endregion

        #region Undo/Redo

        public override void Undo()
        {
            var assets = new List<AbstractAsset>();
            AbstractAsset asset;

            for (int i = 0; i < id.Count; i++)
            {
                asset = UndoRedoManager.GetAsset(id[i], name[i], "Passing its Set Blocking interaction undo.");

                if (asset != null)
                    assets.Add(asset);
            }

            if (assets.Count == 1)
                PlayAPI.SetBlockingInteraction(assets[0], !value);
            else if (assets.Count > 1)
                PlayAPI.SetBlockingInteraction(assets, !value);

            UndoRedoManager.CanUndoOrRedo = true;
        }

        public override void Redo()
        {
            var assets = new List<AbstractAsset>();
            AbstractAsset asset;

            for (int i = 0; i < id.Count; i++)
            {
                asset = UndoRedoManager.GetAsset(id[i], name[i], "Passing its Set Blocking Interaction redo.");

                if (asset != null)
                    assets.Add(asset);
            }

            if (assets.Count == 1)
                PlayAPI.SetBlockingInteraction(assets[0], value);
            else if (assets.Count > 1)
                PlayAPI.SetBlockingInteraction(assets, value);

            UndoRedoManager.CanUndoOrRedo = true;
        }

        #endregion
    }
}