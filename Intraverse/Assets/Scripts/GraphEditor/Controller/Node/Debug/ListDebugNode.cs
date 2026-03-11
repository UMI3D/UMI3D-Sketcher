using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Common.Model;
using System.Collections.Generic;

namespace Intraverse.GraphEditor.Controller.Node.Debug
{
    [NodeLabel("Debug/List Debug")]
    [NodeDocumentation("This node create a list of type int and a list of type string")]
    [DebugNode]
#if UNITY_REFERENCES
    [UnityEngine.TestTools.ExcludeFromCoverage]
#endif
    [NodeFilters(NodeFilters.CORE)]
    public class ListDebugNode : AbstractNodeController
    {
        public ListDebugNode(IGraphController controller) : base(controller)
        {
        }

        protected override void DefineNode()
        {
            this.Node.Color = GraphEditorColor.enumColor;
            this.Node.Tooltip = "Node only for internal development purposes.";
        }

        protected override void DefineInputsAndOutputs()
        {
            this.InternalInputs = new()
            {
                CreateValueInAnchor("int", typeof(int))
                    .OnTrigger(Trigger)
                    .ValueInteractable()
                    .DefaultValue(0)
                    .Build()
            };

            this.InternalOutputs = new()
            {
                CreateValueOutAnchor("Element",typeof(List<int>))
                    .DefaultValue(null)
                    .Build(),
                CreateValueOutAnchor("Element",typeof(List<string>))
                    .DefaultValue(null)
                    .Build(),
            };
        }

        private void Trigger(GraphAnchor anchor, object arg2)
        {
            int val = GraphObjectConverter.TryConvert<int>(arg2);
            if (val < 0)
                val = 0;

            anchor.Value = val;
#if UNITY_REFERENCES
            UnityEngine.Debug.Log($"Count {val}");
#endif
            List<int> li = new();
            List<string> ls = new();

            for (int i = 0; i < val; i++)
            {
                li.Add(i);
                ls.Add($"item_{i}");
            }

            this.Outputs[0].Value = li;
            this.Outputs[1].Value = ls;
        }
    }
}