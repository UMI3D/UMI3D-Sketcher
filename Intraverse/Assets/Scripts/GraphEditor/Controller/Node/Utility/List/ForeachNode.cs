using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Common.Model;
using System;
using System.Collections;
using System.Collections.Generic;

namespace Intraverse.GraphEditor.Controller.Node.UtilityList
{
    [NodeLabel("Utility/List/Foreach")]
    [NodeDocumentation("When the 'Trigger' input is triggered, this node will iterate through all elements of the 'List' input.\n" +
        "The 'Count' input is set, then for each element of the list:\n" +
        "   * The 'Element' input is set \n" +
        "   * The 'Index' input is set \n" +
        "   * Then the 'Loop Step' input is triggered\n" +
        "After all elements have been processed, the 'Loop End' input is triggered."
    )]
    public class ForeachNode : AbstractNodeController
    {
        public ForeachNode(IGraphController controller) : base(controller)
        {
        }

        protected override void DefineNode()
        {
            this.Node.Color = GraphEditorColor.enumColor;
            this.Node.Tooltip = "Iterate through each element of a given list";
        }

        protected override void DefineInputsAndOutputs()
        {
            this.InternalInputs = new()
            {
                CreateTriggerInAnchor("")
                    .Tooltip("Trigger the loop handle")
                    .OnTrigger(Trigger)
                    .Build(),
                CreateValueInAnchor("List", typeof(IEnumerable<object>))
                    .CanLink(CanLink)
                    .Tooltip("List to iterate through")
                    .DefaultValue(null)
                    .OnLinkCreate(OnLinkCreated)
                    .OnLinkDeleted(OnLinkDeleted)
                    .Build()
            };

            this.InternalOutputs = new()
            {
                CreateTriggerOutAnchor("Loop Step")
                    .Tooltip("Is triggered when iterating through a new element")
                    .Build(),
                CreateTriggerOutAnchor("Loop End")
                    .Tooltip("Is triggered when the last element has been reached")
                    .Build(),
                CreateValueOutAnchor("Element",typeof(object))
                    .Tooltip("Current element")
                    .DefaultValue(null)
                    .Build(),
                CreateValueOutAnchor("Index", typeof(int))
                    .Tooltip("Current index")
                    .DefaultValue(-1)
                    .Build(),
                CreateValueOutAnchor("Count", typeof(int))
                    .Tooltip("Total count")
                    .DefaultValue(-1)
                    .Build()
            };
        }

        private void OnLinkCreated(GraphAnchor _, GraphLink link)
        {
            GraphAnchor from = this.GraphController.Entities.GetEntity<GraphAnchor>(link.From);

            if (from is not null)
            {
                Type type = Type.GetType(from.Type);

                if (typeof(IEnumerable).IsAssignableFrom(type) && type.IsGenericType)
                {
                    this.Outputs[2].Type = type.GetGenericArguments()[0].AssemblyQualifiedName;
                }
                else
                {
                    this.Outputs[2].Type = type.AssemblyQualifiedName;
                }

                Common.GraphEditor.NotifyViewSetEntity(this.GraphController.Graph.Id, this.Outputs[2]);
            }
        }

        private void OnLinkDeleted(GraphAnchor _)
        {
            this.Outputs[2].Type = typeof(object).AssemblyQualifiedName;

            Common.GraphEditor.NotifyViewSetEntity(this.GraphController.Graph.Id, this.Outputs[2]);
        }

        private bool? CanLink(GraphAnchor anchor1, GraphAnchor anchor2)
        {
            Type type = anchor1.ComputedType();
            return typeof(IEnumerable).IsAssignableFrom(type);
        }

        private void Trigger(GraphAnchor anchor, object arg2)
        {
            object obj = this.Inputs[1].Value;

            if (obj is not IEnumerable list)
            {
                this.Outputs[2].Value = null;
                this.Outputs[3].Value = -2;
                this.Outputs[4].Value = 0;
                this.Outputs[1].TriggerObservers();
                return;
            }

            int count = 0;
            List<(object, int)> list2 = new();
            foreach (object item in list)
            {
                list2.Add((item, count++));
            }

            if (count == 0)
            {
                this.Outputs[2].Value = null;
                this.Outputs[3].Value = -2;
                this.Outputs[4].Value = 0;
                this.Outputs[1].TriggerObservers();
                return;
            }

            this.Outputs[4].Value = count;
            foreach ((object, int) item in list2)
            {
                this.Outputs[2].Value = item.Item1;
                this.Outputs[3].Value = item.Item2;
                this.Outputs[0].TriggerObservers();
            }

            this.Outputs[1].TriggerObservers();
        }
    }
}