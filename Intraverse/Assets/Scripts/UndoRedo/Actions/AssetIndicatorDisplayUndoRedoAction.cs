using DigitalTwinMaker.Scene;
using System.Collections.Generic;

namespace DigitalTwinMaker
{
    public class AssetIndicatorDisplayUndoRedoAction : AbstractUndoRedoAction
    {
        #region Fields

        private readonly List<int> id = new();
        private readonly List<string> name = new();
        private readonly bool value;

        #endregion

        #region Constructor

        public AssetIndicatorDisplayUndoRedoAction(List<AbstractAsset> assets, bool value)
        {
            foreach (AbstractAsset asset in assets)
            {
                if (asset.IndicatorDisplay != value)
                {
                    if (asset is GenericPart part)
                    {
                        this.id.Add(part.Product.id);
                        this.name.Add(part.Name);
                    }
                    else
                    {
                        this.id.Add(asset.id);
                        this.name.Add(null);
                    }
                }
            }

            this.value = value;
        }

        public AssetIndicatorDisplayUndoRedoAction(AbstractAsset asset, bool value)
        {
            if (asset is GenericPart part)
            {
                this.id.Add(part.Product.id);
                this.name.Add(part.Name);
            }
            else
            {
                this.id.Add(asset.id);
                this.name.Add(null);
            }

            this.value = value;
        }

        #endregion

        #region Undo/Redo

        public override void Undo()
        {
            var assets = new List<AbstractAsset>();
            AbstractAsset asset;

            for (int i = 0; i < this.id.Count; i++)
            {
                asset = UndoRedoManager.GetAsset(this.id[i], this.name[i], "Passing its Set Indicator Display undo.");

                if (asset != null)
                    assets.Add(asset);
            }

            if (assets.Count == 1)
                PlayAPI.SetIndicatorDisplay(assets[0], !this.value);
            else if (assets.Count > 1)
                PlayAPI.SetIndicatorDisplay(assets, !this.value);

            UndoRedoManager.CanUndoOrRedo = true;
        }

        public override void Redo()
        {
            var assets = new List<AbstractAsset>();
            AbstractAsset asset;

            for (int i = 0; i < this.id.Count; i++)
            {
                asset = UndoRedoManager.GetAsset(this.id[i], this.name[i], "Passing its Set Indicator Display redo.");

                if (asset != null)
                    assets.Add(asset);
            }

            if (assets.Count == 1)
                PlayAPI.SetIndicatorDisplay(assets[0], this.value);
            else if (assets.Count > 1)
                PlayAPI.SetIndicatorDisplay(assets, this.value);

            UndoRedoManager.CanUndoOrRedo = true;
        }

        #endregion
    }
}