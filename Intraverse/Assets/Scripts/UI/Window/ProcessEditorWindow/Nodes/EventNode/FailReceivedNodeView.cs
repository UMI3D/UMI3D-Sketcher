using DigitalTwinMaker.UI;
using dtm.graph;
using System;

namespace dtm.process.view.nodes
{
    public class FailReceivedNodeView : EventReceivedNodeView
    {

        public override string selectionClassName { get; } = "node-selected-red";

        public FailReceivedNodeView(GoalGraphView graph, AbstractGraphNodeInformation information) : base(graph, information)
        {

        }

        protected override void UpdateDropdownChoices()
        {
            throw new NotImplementedException();
            //dropdownEvent.ClearChoices(false);

            //foreach ((ulong eventId, string eventName) in SketchAPI.GetAllProcessGoalFailEvent())
            //{
            //    dropdownEvent.AddChoice(eventName, eventId);
            //}
        }
    }
}
