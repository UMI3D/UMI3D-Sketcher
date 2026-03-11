using DigitalTwinMaker.Scene;
using System.Collections.Generic;
using umi3d.edk;
using UnityEngine;

namespace DigitalTwinMaker
{
    public class AssetTransformModificationUndoRedoAction : AbstractUndoRedoAction
    {
        #region Fields

        private readonly List<int> id = new List<int>();
        private readonly List<string> name = new List<string>();
        private readonly List<Vector3> position = new List<Vector3>();
        private readonly List<Vector3> rotation = new List<Vector3>();
        private readonly List<Vector3> scale = new List<Vector3>();

        #endregion

        #region Constructor

        public AssetTransformModificationUndoRedoAction(List<AbstractAsset> assets)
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

                position.Add(asset.Position);
                rotation.Add(asset.Rotation);
                scale.Add(asset.Scale);
            }
        }

        public AssetTransformModificationUndoRedoAction(AbstractAsset asset)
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

            position.Add(asset.Position);
            rotation.Add(asset.Rotation);
            scale.Add(asset.Scale);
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

            for (int i = 0; i < id.Count; i++)
            {
                asset = UndoRedoManager.GetAsset(id[i], name[i], "Passing its Transform Modification " + undoOrRedo + ".");

                if (asset != null)
                {
                    pos = asset.Position;
                    rot = asset.Rotation;
                    scl = asset.Scale;

                    transaction.AddIfNotNull(asset.SetPosition(position[i]));
                    transaction.AddIfNotNull(asset.SetRotation(rotation[i]));
                    transaction.AddIfNotNull(asset.SetScale(scale[i]));

                    position[i] = pos;
                    rotation[i] = rot;
                    scale[i] = scl;
                }
            }

            TransactionHelper.Dispatch(transaction);

            UndoRedoManager.CanUndoOrRedo = true;
        }

        #endregion
    }
}