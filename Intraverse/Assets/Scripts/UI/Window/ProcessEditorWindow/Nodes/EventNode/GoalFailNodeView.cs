using dtm.graph;
using dtm.graphview;
using System.Collections.Generic;
using UnityEngine.UIElements;

namespace dtm.process.view.nodes
{
    public class GoalFailNodeView : SendEventNodeView
    {

        public GoalFailNodeView(GoalGraphView graph, AbstractGraphNodeInformation information) : base(graph, information)
        {

        }

        protected override void InitViewAndParameters(AbstractGraphNodeInformation information)
        {
            inputPorts = new List<NodePortView> { new NodePortView(0, this, element.Q<VisualElement>("port-input"), NodePortType.Input) };

            outputPorts = new List<NodePortView>();
        }
    }
}
