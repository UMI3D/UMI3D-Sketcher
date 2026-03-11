using DigitalTwinMaker.Scene;
using System.Collections.Generic;

namespace DigitalTwinMaker
{
    public class AssetAlwaysVisibleUndoRedoAction : AbstractUndoRedoAction
    {
        #region Fields

        private readonly List<int> id = new List<int>();
        private readonly List<string> name = new List<string>();
        private readonly bool value;

        #endregion

        #region Constructor

        public AssetAlwaysVisibleUndoRedoAction(List<AbstractAsset> assets, bool value)
        {
            foreach (AbstractAsset asset in assets)
            {
                if (asset.IsAlwaysVisible != value)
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

        public AssetAlwaysVisibleUndoRedoAction(AbstractAsset asset, bool value)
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
                asset = UndoRedoManager.GetAsset(id[i], name[i], "Passing its Set Always Visible undo.");

                if (asset != null)
                    assets.Add(asset);
            }

            if (assets.Count == 1)
                PlayAPI.SetIsAlwaysVisible(assets[0], !value);
            else if (assets.Count > 1)
                PlayAPI.SetIsAlwaysVisible(assets, !value);

            UndoRedoManager.CanUndoOrRedo = true;
        }

        public override void Redo()
        {
            var assets = new List<AbstractAsset>();
            AbstractAsset asset;

            for (int i = 0; i < id.Count; i++)
            {
                asset = UndoRedoManager.GetAsset(id[i], name[i], "Passing its Set Always Visible redo.");

                if (asset != null)
                    assets.Add(asset);
            }

            if (assets.Count == 1)
                PlayAPI.SetIsAlwaysVisible(assets[0], value);
            else if (assets.Count > 1)
                PlayAPI.SetIsAlwaysVisible(assets, value);

            UndoRedoManager.CanUndoOrRedo = true;
        }

        #endregion
    }
}