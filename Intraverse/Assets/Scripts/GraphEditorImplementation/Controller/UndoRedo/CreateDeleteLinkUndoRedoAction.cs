using DigitalTwinMaker;
using Intraverse.GraphEditor.Common.Model;

namespace Intraverse.GraphEditor.Implementation.Controller.UndoRedo
{
    public class CreateDeleteLinkUndoRedoAction : AbstractUndoRedoAction
    {
        private readonly ulong graphId;

        private readonly bool isCreation;

        private readonly GraphLink link;

        public CreateDeleteLinkUndoRedoAction(ulong graphId, GraphLink link, bool isCreation)
        {
            this.graphId = graphId;
            this.isCreation = isCreation;
            this.link = link;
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

        public override void Redo()
        {
            UndoRedoManager.CanUndoOrRedo = false;

            if (isCreation)
                Create();
            else
                Delete();

            UndoRedoManager.CanUndoOrRedo = true;
        }

        private void Create()
        {
            if (link is not null)
                (Common.GraphEditor.controller as IntraverseGraphEditorController).CreateLinkFromSave(graphId, link);
        }

        private void Delete()
        {
            if (link is not null)
                Common.GraphEditor.controller.DeleteLink(graphId, link.Id);
        }
    }
}
