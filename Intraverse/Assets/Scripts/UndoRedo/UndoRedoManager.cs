using DigitalTwinMaker.Scene;
using System.Collections.Generic;

namespace DigitalTwinMaker
{
    public class UndoRedoManager
    {
        private static readonly List<AbstractUndoRedoAction> undoActions = new List<AbstractUndoRedoAction>();
        private static readonly List<AbstractUndoRedoAction> redoActions = new List<AbstractUndoRedoAction>();

        private static readonly int maxActions = 500;

        private static bool canUndoOrRedo = true;

        public static bool CanUndoOrRedo
        {
            get => canUndoOrRedo;

            set
            {
                if (canUndoOrRedo != value)
                {
                    canUndoOrRedo = value;
                    PlayAPI.OnUndoRedoChanged(canUndoOrRedo, undoActions.Count, redoActions.Count);
                }
            }
        }

        #region Has Undo/Redo

        public static bool HasUndo()
        {
            return undoActions.Count > 0;
        }

        public static bool HasRedo()
        {
            return redoActions.Count > 0;
        }

        #endregion

        #region Undo/Redo

        public static void Undo()
        {
            if (!HasUndo() || !CanUndoOrRedo)
                return;

            AbstractUndoRedoAction action = undoActions[undoActions.Count - 1];

            undoActions.RemoveAt(undoActions.Count - 1);

            redoActions.Add(action);

            CanUndoOrRedo = false;

            action.Undo();
        }

        public static void Redo()
        {
            if (!HasRedo() || !CanUndoOrRedo)
                return;

            AbstractUndoRedoAction action = redoActions[redoActions.Count - 1];

            redoActions.RemoveAt(redoActions.Count - 1);

            undoActions.Add(action);

            CanUndoOrRedo = false;

            action.Redo();
        }

        #endregion

        #region Add Undo/Redo

        public static void AddUndo(AbstractUndoRedoAction action)
        {
            if (!CanUndoOrRedo)
                return;

            undoActions.Add(action);

            if (undoActions.Count > maxActions)
                undoActions.RemoveAt(0);

            redoActions.Clear();

            PlayAPI.OnUndoRedoChanged(canUndoOrRedo, undoActions.Count, redoActions.Count);
        }

        #endregion

        #region Utility

        public static AbstractAsset GetAsset(int id, string partName = null, string consoleInfo = "", LOG_SEVERITY consoleSeverity = LOG_SEVERITY.Low)
        {
            AbstractAsset asset = (AbstractAsset)TwinPlayer.Instance.GetAsset(id) ?? TwinPlayer.Instance.GetSceneNode(id);

            if (asset == null)
            {
                Console.Log($"Couldn't find asset of id <b>{id}</b>. {consoleInfo}", consoleSeverity);

                return null;
            }

            if (partName != null)
            {
                asset = asset.GetChildPartWithName(partName) as AbstractAsset;

                if (asset == null)
                {
                    Console.Log($"Couldn't find part named <b>{partName}</b> from product labeled <b>{((AbstractAsset)TwinPlayer.Instance.GetAsset(id) ?? TwinPlayer.Instance.GetSceneNode(id)).Label}</b>. {consoleInfo}", consoleSeverity);

                    return null;
                }
            }

            return asset;
        }

        #endregion

        #region Reset

        public static void Reset()
        {
            undoActions.Clear();
            redoActions.Clear();

            CanUndoOrRedo = false;
        }

        #endregion
    }
}