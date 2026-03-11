using DigitalTwinMaker;
using Intraverse.GraphEditor.Common.Model;

namespace Intraverse.GraphEditor.Implementation.Controller.UndoRedo
{
    public class CreateDeleteGraphUndoRedoAction : AbstractUndoRedoAction
    {
        private readonly bool isCreation;

        private readonly Graph graph;

        public CreateDeleteGraphUndoRedoAction(Graph graph, bool isCreation)
        {
            this.isCreation = isCreation;
            this.graph = graph;
        }

        public override void Redo()
        {
            UndoRedoManager.CanUndoOrRedo = false;

            if (isCreation)
                Create();
            else
                Delete();

            UndoRedoManager.CanUndoOrRedo = true;
        }

        public override void Undo()
        {
            UndoRedoManager.CanUndoOrRedo = false;

            if (isCreation)
                Delete();
            else
                Create();

            UndoRedoManager.CanUndoOrRedo = true;
        }

        private void Delete()
        {
            Common.GraphEditor.controller.DeleteGraph(graph.Id);
        }

        private void Create()
        {
            (Common.GraphEditor.controller as IntraverseGraphEditorController).CreateGraphFromSave(graph);
        }
    }
}
