using System.Collections;

namespace Intraverse.GraphEditor.Controller.Node.UtilityList
{
    [NodeLabel("Utility/List/List : Remove")]
    public class ListRemoveNode : AbstractModifyListNode
    {
        public ListRemoveNode(IGraphController controller) : base(controller)
        {
        }

        protected override void DefineNode()
        {
            this.Node.Tooltip = "Return list created from input List with Value remove. Do not modify the input list.";
        }

        protected override string GetActionName() => "Remove";

        protected override string GetActionTooltip() => "Remove Value from List if exists";

        protected override string GetResultValueTooltip() => "List without first occurrence of Value";

        protected override string GetValueTooltip() => "Object to remove";

        protected override void ActionInternal(IList list, object value)
        {
            if (list.Contains(value))
                list.Remove(value);
        }
    }
}