using DigitalTwinMaker.Scene;
using System.Collections.Generic;

namespace DigitalTwinMaker
{
    public class IsolateUndoRedoAction : AbstractUndoRedoAction
    {
        #region Fields

        private readonly List<int> id = new List<int>();
        private readonly List<string> name = new List<string>();

        #endregion

        #region Constructor

        public IsolateUndoRedoAction(List<AbstractAsset> assets)
        {
            foreach (AbstractAsset asset in assets)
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

        #endregion

        #region Undo/Redo

        public override void Undo()
        {
            PlayAPI.UnIsolate();

            UndoRedoManager.CanUndoOrRedo = true;
        }

        public override void Redo()
        {
            var assets = new List<AbstractAsset>();
            AbstractAsset asset;

            for (int i = 0; i < id.Count; i++)
            {
                asset = UndoRedoManager.GetAsset(id[i], name[i], "Passing its Isolate redo.");

                if (asset != null)
                    assets.Add(asset);
            }

            PlayAPI.Isolate(assets);

            UndoRedoManager.CanUndoOrRedo = true;
        }

        #endregion
    }
}