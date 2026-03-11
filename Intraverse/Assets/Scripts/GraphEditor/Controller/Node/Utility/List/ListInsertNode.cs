using Intraverse.GraphEditor.Common;
using System.Collections;

namespace Intraverse.GraphEditor.Controller.Node.UtilityList
{
    [NodeLabel("Utility/List/List : Insert")]
    public class ListInsertNode : AbstractModifyListNode
    {
        public ListInsertNode(IGraphController controller) : base(controller)
        {
        }

        protected override void DefineNode()
        {
            this.Node.Tooltip = "Return list created from input List with Value insert at desired index. Do not modify the input list.";
        }

        protected override string GetActionName() => "Insert";

        protected override string GetActionTooltip() => "Insert Value to List";

        protected override string GetValueTooltip() => "Value to insert";

        protected override string GetResultValueTooltip() => "List with Value inserted.";

        protected override void DefineInputsAndOutputs()
        {
            base.DefineInputsAndOutputs();

            this.InternalInputs.Add(
                CreateValueInAnchor("Index", typeof(int))
                    .Tooltip("Index to insert. Must be in range [0, list length [")
                    .ValueInteractable()
                    .Build());
        }

        protected override void ActionInternal(IList list, object value)
        {
            int index = GraphObjectConverter.TryConvert<int>(this.Inputs[3].Value);

            if (index >= 0 && index < list.Count)
            {
                list.Insert(index, value);
            }
            else
            {
                this.GraphController.Logger.LogError($"[List : Insert] : index out of range {index}");
            }
        }
    }
}
