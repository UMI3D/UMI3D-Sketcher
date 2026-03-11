namespace DigitalTwinMaker
{
    public abstract class AbstractUndoRedoAction
    {
        public abstract void Undo();
        public abstract void Redo();
    }
}