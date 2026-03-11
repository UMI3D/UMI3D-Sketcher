using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Common.Model;
#if UNITY_REFERENCES
using UnityEngine;
#else
using Intraverse.Common.Common;
#endif

namespace Intraverse.GraphEditor.Controller.Node.Debug
{
    [NodeLabel("Note")]
    [NodeFilters(NodeFilters.CORE)]
    public class NoteNode : AbstractNodeController
    {
        public NoteNode(IGraphController controller) : base(controller)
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
                CreateValueInAnchor("Header", typeof(string))
                    .DefaultValue("Note")
                    .OnTrigger(SetValue)
                    .Build(),
                CreateValueInAnchor("Size", typeof(Vector2))
                    .DefaultValue(new Vector2(150, 100))
                    .OnTrigger(SetValue)
                    .Build(),
                CreateValueInAnchor("Color", typeof(Color))
                    .DefaultValue(Color.white)
                    .OnTrigger(SetValue)
                    .Build(),
            };

            this.InternalOutputs = new();
        }

        private void SetValue(GraphAnchor anchor, object value)
        {
            anchor.Value = value;
            NotifyViewSetEntity(this.Node);
        }
    }
}
