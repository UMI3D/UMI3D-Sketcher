using com.inetum.agent.actions;
using Intraverse.Common.Serialization;
using Intraverse.GraphEditor.AI.Agent;
using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Common.Interface;
using Intraverse.GraphEditor.Common.Model;
using Intraverse.GraphEditor.Controller.Node.Variable;
using Intraverse.GraphEditor.View.CustomElement;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Intraverse.GraphEditor.Implementation.Controller
{
    public static class AgentNodesSetup
    {
        public const string ACTION_NAME = "Agent Action";

        public static void Setup()
        {
            GraphVariableElement.AddVariableType(ACTION_NAME, typeof(AgentAction), null);
            Common.GraphEditor.controller.AddGraphType(new()
            {
                Label = "Agent",
                Type = AgentConstants.AGENT_GRAPH_TYPE,
                NodeFilters = new List<string>() { AgentConstants.AGENT_NODE_FILTER, NodeFilters.CORE },
                InitGraph = (g) =>
                {
                    GraphVariable inVar = Common.GraphEditor.controller.CreateVariable(g.Id, new GraphVariable()
                    {
                        Name = "In",
                        GraphVariableType = GraphVariableType.Input,
                        Type = typeof(TriggerType).AssemblyQualifiedName,
                        Editable = false
                    }, string.Empty);

                    GraphNode getVariableNode = Common.GraphEditor.controller.CreateNodes(g.Id, new List<string>() { typeof(GetVariableNode).AssemblyQualifiedName }, new List<Vector2>() { Vector2.zero }).First();

                    Common.GraphEditor.controller.SetNodeInputValue(g.Id, getVariableNode.Id, getVariableNode.Inputs[0].Id, ObjectSerializer.Serialize((g.Id, inVar.Id)));

                }
            });
        }

        public static void Clear()
        {
            GraphVariableElement.RemoveVariableType(ACTION_NAME);
        }
    }
}
