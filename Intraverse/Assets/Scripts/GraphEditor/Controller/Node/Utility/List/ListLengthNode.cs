using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Common.Model;
using System.Collections;

namespace Intraverse.GraphEditor.Controller.Node.UtilityList
{
    [NodeLabel("Utility/List/List : Length")]
    [NodeFilters(NodeFilters.CORE)]
    public class ListLengthNode : AbstractNodeController
    {
        public ListLengthNode(IGraphController controller) : base(controller)
        {
        }

        protected override void DefineNode()
        {
            this.Node.Tooltip = "Returns length of a list, i.e. the number of elements the list contains.";
        }

        protected override void DefineInputsAndOutputs()
        {
            this.InternalInputs = new()
            {
                CreateValueInAnchor("List", typeof(IEnumerable))
                    .OnTrigger(ComputeLength)
                    .Build()
            };

            this.InternalOutputs = new()
            {
                CreateValueOutAnchor("Length", typeof(int))
                    .Build()
            };
        }

        private void ComputeLength(GraphAnchor anchor, object value)
        {
            anchor.Value = GraphObjectConverter.TryConvert<IEnumerable>(value);

            int res = 0;

            if (anchor.Value is IEnumerable enumerable)
            {
                foreach (object _ in enumerable)
                    res++;
            }

            this.Outputs[0].Value = res;
        }
    }
}

