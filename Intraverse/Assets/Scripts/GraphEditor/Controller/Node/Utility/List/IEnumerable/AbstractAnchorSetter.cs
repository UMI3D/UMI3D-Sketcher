using Intraverse.GraphEditor.Common.Model;
using System;

namespace Intraverse.GraphEditor.Controller.Node.UtilityList
{
    public abstract class AbstractAnchorSetter
    {
        public readonly AbstractNodeController controller;
        public readonly GraphAnchor anchor;

        protected AbstractAnchorSetter(AbstractNodeController controller, GraphAnchor anchor)
        {
            this.controller = controller;
            this.anchor = anchor;
        }

        public abstract void SetAnchorType(Type type);

        public abstract void ResetAnchor();
    }
}