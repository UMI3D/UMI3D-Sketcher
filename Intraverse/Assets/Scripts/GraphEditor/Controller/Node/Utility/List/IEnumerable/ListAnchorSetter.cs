using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Common.Model;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace Intraverse.GraphEditor.Controller.Node.UtilityList
{
    public class ListAnchorSetter : AbstractAnchorSetter
    {
        public ListAnchorSetter(AbstractNodeController controller, GraphAnchor anchor) : base(controller, anchor)
        {
        }

        public override void SetAnchorType(Type type)
        {
            if (typeof(IEnumerable).IsAssignableFrom(type))
                this.anchor.Type = type.AssemblyQualifiedName;
            else
            {
                this.anchor.Type = CreateListFromType(type)?.AssemblyQualifiedName;
            }

            if (this?.anchor?.Links is not null)
                foreach (GraphLink _link in this.anchor.Links.ToList())
                {
                    GraphAnchor from = this.controller.GraphController.Entities.GetEntity<GraphAnchor>(_link.From);
                    GraphAnchor to = this.controller.GraphController.Entities.GetEntity<GraphAnchor>(_link.To);

                    if (!GraphObjectConverter.CanCreateLink(from, to))
                        this.controller.GraphController.DeleteLink(_link.Id);
                }
        }

        public static Type CreateListFromType(Type type)
        {
            if (type == null)
                return typeof(IEnumerable);

            Type listGenericType = typeof(IEnumerable<>);
            Type list = listGenericType.MakeGenericType(type);

            return list;
        }

        public override void ResetAnchor()
        {
            this.anchor.Type = typeof(IEnumerable).AssemblyQualifiedName;
        }
    }
}