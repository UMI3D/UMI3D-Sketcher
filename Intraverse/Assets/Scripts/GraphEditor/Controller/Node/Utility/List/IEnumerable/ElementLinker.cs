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

            bool compatibleType =
                (from.AnchorType == AnchorType.ValueOut && to.AnchorType == AnchorType.ValueIn)
                || (from.AnchorType == AnchorType.TriggerOut && to.AnchorType == AnchorType.TriggerIn);

            if (!compatibleType)
                return false;

            other = from;

            Type type = other.ComputedType();

            this.type = type;

            input.Type = other.Type;

            this.controller.NotifyViewSetEntity(this.controller.Node);

            return true;
        }
    }
}