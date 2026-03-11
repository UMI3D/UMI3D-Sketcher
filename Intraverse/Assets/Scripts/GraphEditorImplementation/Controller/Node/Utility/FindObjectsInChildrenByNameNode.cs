using DigitalTwinMaker.Scene;
using Intraverse.GraphEditor.Controller;
using MathNet.Numerics.Distributions;
using System.Collections.Generic;

namespace Intraverse.GraphEditor.Implementation.Controller.Node.Utility
{
    [NodeLabel("Utility/Find Objects In Children With Name")]
    public class FindObjectsInChildrenByNameNode : AbstractFindObjectInChildrenByNameNode<IEnumerable<AbstractAsset>>
    {
        public FindObjectsInChildrenByNameNode(IGraphController controller) : base(controller)
        {
        }

        protected override IEnumerable<AbstractAsset> GetDefaultValue() => new List<AbstractAsset>();

        protected override string GetTooltip() => "Gets references to all objects matching query among children of this object.";

        protected override IEnumerable<AbstractAsset> SearchInternal(AbstractAsset root, FindStrategy strategy, string name, bool ignoreCase, bool includeSelf)
        {
            if (ignoreCase)
                name = name.ToLower();

            var res = new List<AbstractAsset>();

            foreach (AbstractAsset child in root.gameObject.GetComponentsInChildren<AbstractAsset>())
            {
                if (child == root && !includeSelf)
                    continue;

                if (Match(ignoreCase ? child.Label.ToLower() : child.Label, name, strategy))
                {
                    res.Add(child);
                }
            }

            return res;
        }
    }
}
