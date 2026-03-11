using Intraverse.GraphEditor.Common;
using System.Collections;

namespace Intraverse.GraphEditor.Controller.Node.UtilityList
{
    [NodeLabel("Utility/List/List : Add")]
    public class ListAddNode : AbstractModifyListNode
    {
        public ListAddNode(IGraphController controller) : base(controller)
        {
        }

        protected override void DefineNode()
        {
            this.Node.Tooltip = "Return list created from input List with Value added. Do not modify the input list.";
        }

        protected override string GetActionName() => "Add";

        protected override string GetActionTooltip() => "Add Value to List";

        protected override string GetValueTooltip() => "Value to add to List";

        protected override string GetResultValueTooltip() => "List with Value added.";

        protected override void DefineInputsAndOutputs()
        {
            base.DefineInputsAndOutputs();

            this.InternalInputs.Add(
                CreateValueInAnchor("Only if don't exist", typeof(bool))
                    .Tooltip("Only add value if list does not already contain value")
                    .ValueInteractable()
                    .Build());
        }

        protected override void ActionInternal(IList list, object value)
        {
            bool addOnlyIfExist = GraphObjectConverter.TryConvert<bool>(this.Inputs[3].Value);
            // Add new value
            if (!addOnlyIfExist || (addOnlyIfExist && !list.Contains(value)))
                list.Add(value);
        }
    }
}
