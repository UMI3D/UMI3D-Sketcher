using Intraverse.GraphEditor.Common.Model;
using System;
using System.Collections.Generic;

namespace Intraverse.GraphEditor.Controller.Node.UtilityList
{
    public class ElementLinker : Linker
    {
        public ElementLinker(AbstractNodeController controller, int inputIndex, List<AbstractAnchorSetter> anchorSetters) : base(controller, inputIndex, anchorSetters)
        {
        }

        public override bool? CanLink(GraphAnchor from, GraphAnchor to)
        {
            GraphAnchor input = this.controller.Inputs[this.inputIndex];
            GraphAnchor other;

            if (to != input)
                return null;

            other = from;

            Type type = other.ComputedType();

            this.type = type;

            input.Type = other.Type;

            Common.GraphEditor.NotifyViewSetEntity(this.controller.GraphController.Graph.Id, this.controller.Node);
            return true;
        }
    }
}