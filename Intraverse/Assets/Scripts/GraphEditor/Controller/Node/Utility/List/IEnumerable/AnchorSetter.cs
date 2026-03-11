using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Common.Model;
using System;
using System.Collections;
using System.Linq;

namespace Intraverse.GraphEditor.Controller.Node.UtilityList
{
    public class AnchorSetter : AbstractAnchorSetter
    {
        public AnchorSetter(AbstractNodeController controller, GraphAnchor anchor) : base(controller, anchor)
        {
        }

        public override void SetAnchorType(Type type)
        {
            if (typeof(IEnumerable).IsAssignableFrom(type))
                this.anchor.Type = GetElementType(type)?.AssemblyQualifiedName;
            else
            {
                this.anchor.Type = type?.AssemblyQualifiedName;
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

        public override void ResetAnchor()
        {
            this.anchor.Type = typeof(object).AssemblyQualifiedName;
        }

        public static Type GetElementType(Type ListType)
        {
            if (typeof(IEnumerable).IsAssignableFrom(ListType) && ListType.IsGenericType)
            {
                Type listGenericType = ListType.GetGenericArguments()[0];

                return listGenericType;
            }
#if UNITY_REFERENCES
            UnityEngine.Debug.Log($"[ListLinker] object linked is not a list : {ListType}");
#endif
            return typeof(object);
        }
    }
}