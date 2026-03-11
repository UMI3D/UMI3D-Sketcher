using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Common.Model;
using System.Linq;

namespace Intraverse.GraphEditor.Controller.Node
{
    public class PinLinker
    {
        private readonly AbstractNodeController controller;
        private readonly int inputIndex;
        private readonly int outputIndex;

        public PinLinker(AbstractNodeController controller, int inputIndex, int outputIndex)
        {
            this.controller = controller;
            this.inputIndex = inputIndex;
            this.outputIndex = outputIndex;
        }

        public void OnLinkCreated(GraphAnchor anchor, GraphLink link)
        {
            GraphAnchor output = this.controller.Outputs[this.outputIndex];
            GraphAnchor input = this.controller.Inputs[this.inputIndex];

            if (input.Links.Count + output.Links.Count == 1)
            {
                GraphAnchor other;
                bool multipleLink;

                if (anchor == input)
                {
                    other = this.controller.GraphController.Entities.GetEntity<GraphAnchor>(link.From);
                    multipleLink = !other.MultipleLink;

                    output.AnchorType = other.AnchorType;
                    input.AnchorType = other.AnchorType == AnchorType.ValueOut ? AnchorType.ValueIn : AnchorType.TriggerIn;
                }
                else
                {
                    other = this.controller.GraphController.Entities.GetEntity<GraphAnchor>(link.To);
                    multipleLink = other.MultipleLink;

                    input.AnchorType = other.AnchorType;
                    output.AnchorType = other.AnchorType == AnchorType.ValueIn ? AnchorType.ValueOut : AnchorType.TriggerOut;
                }

                output.Type = input.Type = other.Type;
                output.MultipleLink = !(input.MultipleLink = multipleLink);

                Common.GraphEditor.NotifyViewSetEntity(this.controller.GraphController.Graph.Id, this.controller.Node);
                return;
            }

            if (anchor == output && input.Links.Count == 0)
            {
                foreach (GraphLink _link in output.Links.ToList())
                {
                    if (link == _link)
                        continue;

                    GraphAnchor _anchor = this.controller.GraphController.Entities.GetEntity<GraphAnchor>(_link.To);

                    if (_anchor == null || !GraphObjectConverter.AreTypesCompatible(output.Type, _anchor.Type))
                        this.controller.GraphController.DeleteLink(_link.Id);
                }
            }
        }

        public void OnLinkDeleted(GraphAnchor anchor)
        {
            GraphAnchor output = this.controller.Outputs[this.outputIndex];
            GraphAnchor input = this.controller.Inputs[this.inputIndex];
            if (input.Links.Count == 0 && output.Links.Count == 0)
            {
                output.Type = input.Type = typeof(object).AssemblyQualifiedName;
                output.AnchorType = AnchorType.ValueOut;
                input.AnchorType = AnchorType.ValueIn;
                Common.GraphEditor.NotifyViewSetEntity(this.controller.GraphController.Graph.Id, this.controller.Node);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="from"></param>
        /// <param name="to"></param>
        /// <returns></returns>
        public bool? CanLink(GraphAnchor from, GraphAnchor to)
        {
            GraphAnchor output = this.controller.Outputs[this.outputIndex];
            GraphAnchor input = this.controller.Inputs[this.inputIndex];
            GraphAnchor other;
            bool multipleLink;

            if (from == output)
            {
                other = to;
                multipleLink = to.MultipleLink;
                if (input.Links.Count > 0 || output.Links.Count > 1)
                    return null;

                AnchorType anchorType = output.AnchorType;

                input.AnchorType = other.AnchorType;
                output.AnchorType = other.AnchorType == AnchorType.ValueIn ? AnchorType.ValueOut : AnchorType.TriggerOut;

                if (anchorType != output.AnchorType)
                {
                    foreach (GraphLink link in output.Links.ToList())
                        this.controller.GraphController.DeleteLink(link.Id);
                }
            }
            else if (to == input)
            {
                other = from;
                multipleLink = !from.MultipleLink;
                if (output.Links.Count > 0 || input.Links.Count > 1)
                    return null;

                AnchorType anchorType = input.AnchorType;

                output.AnchorType = other.AnchorType;
                input.AnchorType = other.AnchorType == AnchorType.ValueOut ? AnchorType.ValueIn : AnchorType.TriggerIn;

                if (anchorType != input.AnchorType)
                {
                    foreach (GraphLink link in input.Links.ToList())
                        this.controller.GraphController.DeleteLink(link.Id);
                }
            }
            else
            {
                return null;
            }

            output.Type = input.Type = other.Type;
            output.MultipleLink = !(input.MultipleLink = multipleLink);

            Common.GraphEditor.NotifyViewSetEntity(this.controller.GraphController.Graph.Id, this.controller.Node);
            return true;
        }
    }
}
