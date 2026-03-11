namespace DigitalTwinMaker
{
    public class SketcherUndoRedoAction : AbstractUndoRedoAction
    {
        #region Fields



        #endregion

        #region Constructor

        public SketcherUndoRedoAction()
        {

        }

        #endregion

        #region Undo/Redo

        public override void Undo()
        {
            PlayAPI.OnSketcherUndo();

            UndoRedoManager.CanUndoOrRedo = true;
        }

        public override void Redo()
        {
            PlayAPI.OnSketcherRedo();

            UndoRedoManager.CanUndoOrRedo = true;
        }

        #endregion
    }
}