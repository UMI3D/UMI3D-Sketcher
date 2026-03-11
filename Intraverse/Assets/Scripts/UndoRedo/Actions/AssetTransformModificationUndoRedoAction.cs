using DigitalTwinMaker.Scene;
using System.Collections.Generic;
using umi3d.edk;
using UnityEngine;

namespace DigitalTwinMaker
{
    public class AssetTransformModificationUndoRedoAction : AbstractUndoRedoAction
    {
        #region Fields

        private readonly List<int> id = new();
        private readonly List<string> name = new();
        private readonly List<Vector3> position = new();
        private readonly List<Vector3> rotation = new();
        private readonly List<Vector3> scale = new();

        #endregion

        #region Constructor

        public AssetTransformModificationUndoRedoAction(List<AbstractAsset> assets)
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

                this.position.Add(asset.Position);
                this.rotation.Add(asset.Rotation);
                this.scale.Add(asset.Scale);
            }
        }

        public AssetTransformModificationUndoRedoAction(AbstractAsset asset)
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

            this.position.Add(asset.Position);
            this.rotation.Add(asset.Rotation);
            this.scale.Add(asset.Scale);
        }

        #endregion

        #region Undo/Redo

        public override void Undo()
        {
            Do("undo");
        }

        public override void Redo()
        {
            Do("redo");
        }

        private void Do(string undoOrRedo)
        {
            AbstractAsset asset;

            Vector3 pos;
            Vector3 rot;
            Vector3 scl;

            Transaction transaction = TransactionHelper.Create(true);

            for (int i = 0; i < this.id.Count; i++)
            {
                asset = UndoRedoManager.GetAsset(this.id[i], this.name[i], "Passing its Transform Modification " + undoOrRedo + ".");

                if (asset != null)
                {
                    pos = asset.Position;
                    rot = asset.Rotation;
                    scl = asset.Scale;

                    transaction.AddIfNotNull(asset.SetPosition(this.position[i]));
                    transaction.AddIfNotNull(asset.SetRotation(this.rotation[i]));
                    transaction.AddIfNotNull(asset.SetScale(this.scale[i]));

                    this.position[i] = pos;
                    this.rotation[i] = rot;
                    this.scale[i] = scl;
                }
            }

            TransactionHelper.Dispatch(transaction);

            UndoRedoManager.CanUndoOrRedo = true;
        }

        #endregion
    }
}