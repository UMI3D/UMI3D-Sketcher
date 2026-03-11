using Intraverse.GraphEditor.Common.Model;
using System;
using System.Collections;
using System.Collections.Generic;

namespace Intraverse.GraphEditor.Controller.Node.UtilityList
{
    public class ListLinker : Linker
    {
        public ListLinker(AbstractNodeController controller, int inputIndex, List<AbstractAnchorSetter> anchorSetters) : base(controller, inputIndex, anchorSetters)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="from"></param>
        /// <param name="to"></param>
        /// <returns></returns>
        public override bool? CanLink(GraphAnchor from, GraphAnchor to)
        {
            GraphAnchor input = this.controller.Inputs[this.inputIndex];
            GraphAnchor other;

            if (to != input)
                return null;

            other = from;

            Type type = other.ComputedType();
            if (!typeof(IEnumerable).IsAssignableFrom(type))
                return false;

            this.type = type;

            input.Type = other.Type;

            Common.GraphEditor.NotifyViewSetEntity(this.controller.GraphController.Graph.Id, this.controller.Node);
            return true;
        }
    }
}