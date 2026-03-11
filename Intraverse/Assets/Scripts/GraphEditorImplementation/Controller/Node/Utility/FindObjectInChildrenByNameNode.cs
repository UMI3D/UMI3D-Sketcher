using DigitalTwinMaker.Scene;
using Intraverse.GraphEditor.Controller;

namespace Intraverse.GraphEditor.Implementation.Controller.Node.Utility
{
    [NodeLabel("Utility/Find Object In Children With Name")]
    public class FindObjectInChildrenByNameNode : AbstractFindObjectInChildrenByNameNode<AbstractAsset>
    {
        public FindObjectInChildrenByNameNode(IGraphController controller) : base(controller)
        {
        }

        protected override AbstractAsset GetDefaultValue() => null;

        protected override string GetTooltip() => "Gets reference to first object matching query among children of this object.";

        protected override AbstractAsset SearchInternal(AbstractAsset root, FindStrategy strategy, string name, bool ignoreCase, bool includeSelf)
        {
            if (ignoreCase)
                name = name.ToLower();

            foreach (AbstractAsset child in root.gameObject.GetComponentsInChildren<AbstractAsset>())
            {
                if (child == root && !includeSelf)
                    continue;

                if (Match(ignoreCase ? child.Label.ToLower() : child.Label, name, strategy))
                    return child;
            }

            return null;
        }
    }
}
