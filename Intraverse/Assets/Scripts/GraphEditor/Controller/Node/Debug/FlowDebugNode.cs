using Intraverse.Common.Logging;
using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Common.Model;
using Intraverse.GraphEditor.Controller.Node.UtilityList;
using System.Collections;
using System.Collections.Generic;
using System.Text;

namespace Intraverse.GraphEditor.Controller.Node.Debug
{
    [NodeLabel("Debug/Flow Debug Log")]
    [NodeFilters(NodeFilters.CORE)]
    public class FlowDebugNode : AbstractNodeController
    {
        private GraphAnchor objectAnchor;

        public FlowDebugNode(GraphController controller) : base(controller)
        {
        }

        protected override void DefineNode() => this.Node.Tooltip = "Log object input in Sketcher console each time the input is triggered.\nUse Debug to log on evry value update.";

        protected override void DefineInputsAndOutputs()
        {
            ElementLinker linker = new(this, 1, null);
            this.InternalInputs = new List<GraphAnchor>()
            {
                CreateTriggerInAnchor("Trigger")
                    .OnTrigger(Log)
                    .Build(),
                CreateValueInAnchor("Object", typeof(object))
                    .ValueDisplayed()
                    .DefaultValue(null)
                    .CanLink(linker.CanLink)
                    .OnLinkCreate(linker.OnLinkCreated)
                    .OnLinkDeleted(linker.OnLinkDeleted)
                    .Build(out this.objectAnchor),
            };

            this.InternalOutputs = new List<GraphAnchor>()
            {
                CreateTriggerOutAnchor("").Build()
            };
        }

        private void Log(GraphAnchor anchor, object value)
        {
            Log(this.objectAnchor?.Value, this.GraphController.Logger);

            this.Outputs[0].TriggerObservers();
        }

        public static void Log(object o, IGenericLogger logger)
        {
            string log;

            if (o is not null)
            {
                if (o.GetType().IsGenericType && o is IEnumerable enumerable)
                {
                    StringBuilder builder = new();

                    int length = 0;

                    foreach (object item in enumerable)
                    {
                        builder.AppendLine($"- {item?.ToString()}");
                        length++;
                    }

                    builder.Insert(0, $"List of {length} elements :\n");

                    log = builder.ToString();
                }
                else
                {
                    log = o.ToString();
                }
            }
            else
            {
                log = "Null";
            }

            logger.Log(log);
        }
    }
}