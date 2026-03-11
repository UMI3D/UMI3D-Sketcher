using Intraverse.GraphEditor.Common.Model;
using System;
using System.Collections;
using System.Collections.Generic;

namespace Intraverse.GraphEditor.Controller.Node.UtilityList
{
    public abstract class Linker
    {
        protected readonly AbstractNodeController controller;
        protected readonly int inputIndex;
        protected Type type;
        public List<AbstractAnchorSetter> anchorSetters;

        public Linker(AbstractNodeController controller, int inputIndex, List<AbstractAnchorSetter> anchorSetters)
        {
            this.controller = controller;
            this.inputIndex = inputIndex;
            this.anchorSetters = anchorSetters ?? new();
        }

        public virtual void OnLinkCreated(GraphAnchor anchor, GraphLink link)
        {
            foreach (AbstractAnchorSetter anchorSetter in this.anchorSetters)
            {
                anchorSetter.SetAnchorType(this.type);
            }

            Common.GraphEditor.NotifyViewSetEntity(this.controller.GraphController.Graph.Id, this.controller.Node);
        }

        public virtual void OnLinkDeleted(GraphAnchor anchor)
        {
            GraphAnchor input = this.controller.Inputs[this.inputIndex];
            if (input.Links.Count == 0)
            {
                input.Type = typeof(IEnumerable).AssemblyQualifiedName;

                foreach (AbstractAnchorSetter anchorSetter in this.anchorSetters)
                    anchorSetter.ResetAnchor();

                Common.GraphEditor.NotifyViewSetEntity(this.controller.GraphController.Graph.Id, this.controller.Node);
                this.type = null;
            }
        }

        public abstract bool? CanLink(GraphAnchor from, GraphAnchor to);
    }
}