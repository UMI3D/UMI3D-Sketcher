using DigitalTwinMaker;
using Intraverse.GraphEditor.Common.Model;
using System.Linq;

namespace Intraverse.GraphEditor.Implementation.Controller.UndoRedo
{
    public class CreateDeleteNodeUndoRedoAction : AbstractUndoRedoAction
    {
        /// <summary>
        /// If true means this action was created when a node was created, other wise when a node was deleted.
        /// </summary>
        private readonly bool isCreation;

        private readonly ulong graphId;

        private readonly GraphNode[] nodes;

        private readonly GraphLink[] links;

        public CreateDeleteNodeUndoRedoAction(ulong graphId, bool isCreation, GraphNode[] nodes, GraphLink[] links)
        {
            this.isCreation = isCreation;
            this.graphId = graphId;
            this.nodes = nodes;
            this.links = links;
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
            if (this.nodes is null)
                return;

            foreach (GraphNode node in this.nodes)
            {
                (Common.GraphEditor.controller as IntraverseGraphEditorController).CreateNodeFromSave(this.graphId, node);
            }

            if (this.links is null)
                return;

            foreach (GraphLink link in this.links)
            {
                Common.GraphEditor.controller.CreateLink(this.graphId, link.From, link.To);
            }
        }

        private void Delete()
        {
            if (this.nodes is null || this.nodes.Length == 0)
                return;

            Common.GraphEditor.controller.DeleteNodes(this.graphId, this.nodes.Select(n => n.Id).ToArray());
        }
    }
}