using DigitalTwinMaker;
using Intraverse.GraphEditor.Common.Model;

namespace Intraverse.GraphEditor.Implementation.Controller.UndoRedo
{
    public class CreateDeleteFunctionUndoRedoAction : AbstractUndoRedoAction
    {
        private readonly ulong graphId;
        private readonly GraphFunction function;
        private readonly bool isCreation;

        public CreateDeleteFunctionUndoRedoAction(ulong graphId, GraphFunction function, bool isCreation)
        {
            this.graphId = graphId;
            this.function = function;
            this.isCreation = isCreation;
        }

        public override void Undo()
        {
            UndoRedoManager.CanUndoOrRedo = false;

            if (this.isCreation)
                Delete();
            else
                Create();

            UndoRedoManager.CanUndoOrRedo = true;
        }

        public override void Redo()
        {
            UndoRedoManager.CanUndoOrRedo = false;

            if (this.isCreation)
                Create();
            else
                Delete();

            UndoRedoManager.CanUndoOrRedo = true;
        }

        private void Create()
        {
            (Common.GraphEditor.controller as IntraverseGraphEditorController).CreateGraphFunctionFromSave(this.graphId, this.function);
        }

        private void Delete()
        {
            Common.GraphEditor.controller.DeleteGraphFunction(this.graphId, this.function.Id);
        }
    }
}
