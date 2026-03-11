using DigitalTwinMaker.Scene;
using System.Collections.Generic;
using UnityEngine;

namespace DigitalTwinMaker
{
    public class AssetIndicatorDeltaUndoRedoAction : AbstractUndoRedoAction
    {
        #region Fields

        private readonly List<int> id = new();
        private readonly List<string> name = new();
        private readonly List<Vector3> oldValue = new();

        #endregion

        #region Constructor

        public AssetIndicatorDeltaUndoRedoAction(List<AbstractAsset> assets)
        {
            foreach (AbstractAsset asset in assets)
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

                this.oldValue.Add(asset.IndicatorDelta);
            }
        }

        public AssetIndicatorDeltaUndoRedoAction(AbstractAsset asset)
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

            this.oldValue.Add(asset.IndicatorDelta);
        }

        #endregion

        #region Undo/Redo

        public override void Undo() => Do("Passing its Set Indicator Delta undo.");

        public override void Redo() => Do("Passing its Set Indicator Delta redo.");

        private void Do(string message)
        {
            var assets = new List<(AbstractAsset, Vector3)>();
            AbstractAsset asset;

            for (int i = 0; i < this.id.Count; i++)
            {
                asset = UndoRedoManager.GetAsset(this.id[i], this.name[i], message);

                if (asset != null)
                    assets.Add((asset, this.oldValue[i]));
                this.oldValue[i] = asset.IndicatorDelta;
            }

            if (assets.Count == 1)
                PlayAPI.SetIndicatorDelta(assets[0].Item1, assets[0].Item2, false);
            else if (assets.Count > 1)
                foreach ((AbstractAsset a, Vector3 p) in assets)
                    PlayAPI.SetIndicatorDelta(a, p, false);

            UndoRedoManager.CanUndoOrRedo = true;
        }

        #endregion
    }
}