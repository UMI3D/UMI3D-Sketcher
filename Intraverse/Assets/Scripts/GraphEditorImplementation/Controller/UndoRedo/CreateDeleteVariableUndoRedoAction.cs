using DigitalTwinMaker;
using Intraverse.GraphEditor.Common.Model;

namespace Intraverse.GraphEditor.Implementation.Controller.UndoRedo
{
    public class CreateDeleteVariableUndoRedoAction : AbstractUndoRedoAction
    {
        private readonly ulong graphId;
        private readonly GraphVariable variable;
        private readonly bool isCreation;

        public CreateDeleteVariableUndoRedoAction(ulong graphId, GraphVariable variable, bool isCreation)
        {
            this.graphId = graphId;
            this.variable = variable;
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
            (Common.GraphEditor.controller as IntraverseGraphEditorController).CreateVariableFromSave(this.graphId, this.variable);
        }

        private void Delete()
        {
            Common.GraphEditor.controller.DeleteVariable(this.graphId, this.variable.Id);
        }
    }
}
