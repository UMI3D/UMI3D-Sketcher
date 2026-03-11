using Intraverse.GraphEditor.Common.Model;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Intraverse.GraphEditor.Controller.Node.Event
{
    public static class ProcessOperationNodeUpdater
    {
        /// <summary>
        /// Converts ProcessOperationNode with 2 outputs to ProcessOperationNode with 3 outputs.
        /// </summary>
        /// <param name="node"></param>
        /// <param name="controller"></param>
        /// <param name="actionsAfterLoad"></param>
        /// <returns></returns>
        public static bool UpdateFromNodeData(GraphNode node, GraphController controller, List<Action> actionsAfterLoad)
        {
            if (node.Outputs.Count != 2)
                return true;

            actionsAfterLoad.Add(async () =>
            {
                await Task.Yield();

                GraphNode newNode = controller.Entities.GetEntity<GraphNode>(node.Id);

                if (newNode.Outputs.Count != 3)
                    return;

                List<(ulong from, ulong to)> linksToCreate = new();

                foreach (GraphLink link in newNode.Outputs[0].Links.ToArray())
                {
                    controller.Controller.DeleteLink(controller.Graph.Id, link.Id);
                    linksToCreate.Add((newNode.Outputs[1].Id, link.To));
                }

                foreach (GraphLink link in newNode.Outputs[1].Links.ToArray())
                {
                    controller.Controller.DeleteLink(controller.Graph.Id, link.Id);
                    linksToCreate.Add((newNode.Outputs[2].Id, link.To));
                }

                foreach ((ulong from, ulong to) in linksToCreate)
                {
                    controller.Controller.CreateLink(controller.Graph.Id, from, to);
                }
            });

            return true;
        }
    }
}
