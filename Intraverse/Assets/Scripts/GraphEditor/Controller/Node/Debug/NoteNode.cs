using UnityEngine;

namespace Intraverse.GraphEditor.Controller.Node.Debug
{
    [NodeLabel("Note")]
    public class NoteNode : AbstractNodeController
    {
        public NoteNode(GraphController controller) : base(controller)
        {
        }

        protected override void DefineNode()
        {
            this.Node.CustomViewType = "Intraverse.GraphEditor.View.CustomElement.CustomNode.NoteNodeElement";
            this.Node.Tooltip = "Create a note to add comments to graphs.";
        }

        protected override void DefineInputsAndOutputs()
        {
            this.InternalInputs = new()
            {
                CreateValueInAnchor("Header", typeof(string)).DefaultValue("Note").Build(),
                CreateValueInAnchor("Size", typeof(Vector2)).DefaultValue(new Vector2(150, 50)).Build(),
            };

            this.InternalOutputs = new();
        }
    }
}
