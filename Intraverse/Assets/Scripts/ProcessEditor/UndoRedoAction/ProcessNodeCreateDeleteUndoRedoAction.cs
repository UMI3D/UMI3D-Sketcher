using DigitalTwinMaker;
using dtm.graph;
using dtm.process.nodes;
using System.Collections.Generic;
using UnityEngine;

namespace dtm.process
{
    public class ProcessNodeCreateDeleteUndoRedoAction : AbstractUndoRedoAction
    {
        private readonly List<AbstractProcessNode> nodes;
        private readonly HashSet<NodeConnection> connections;
        private readonly bool isCreation;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="nodes"></param>
        /// <param name="isCreation">If true, it means this action was used for a creation otherwise for a delete.</param>
        public ProcessNodeCreateDeleteUndoRedoAction(bool isCreation, params AbstractProcessNode[] nodes)
        {
            this.nodes = new List<AbstractProcessNode>(nodes);
            this.isCreation = isCreation;

            connections = new HashSet<NodeConnection>();

            foreach (AbstractProcessNode node in nodes)
            {
                foreach (NodePort port in node.GetInputPorts())
                    foreach (NodeConnection co in port.GetConnections())
                        connections.Add(co);

                foreach (NodePort port in node.GetOutputPorts())
                    foreach (NodeConnection co in port.GetConnections())
                        connections.Add(co);
            }
        }

        public override void Undo()
        {
            if (isCreation)
                Delete();
            else
                Create();

            UndoRedoManager.CanUndoOrRedo = true;
        }

        public override void Redo()
        {
            if (!isCreation)
                Delete();
            else
                Create();

            UndoRedoManager.CanUndoOrRedo = true;
        }

        private void Delete()
        {
            foreach (AbstractProcessNode node in nodes)
            {
                ProcessEditorModel.Instance.DeleteNode(node.Graph.Id, node.Id);
            }
        }

        private void Create()
        {
            var nodeCreated = new List<AbstractProcessNode>();

            foreach (AbstractProcessNode n in nodes)
            {
                GoalGraphModel graph = ProcessEditorModel.Instance.GetGoalGraph(n.Graph.Id);

                if (graph != null)
                {
                    var node = (AbstractProcessNode)System.Activator.CreateInstance(n.GetType(), graph, n.GetInformationForUI());
                    graph.AddNode(node);
                    nodeCreated.Add(node);
                }
            }

            foreach (AbstractProcessNode n in nodeCreated)
                PlayAPI.onProcessNodeModified.Invoke(n.Graph.Id, n.GetInformationForUI() as ProcessNodeInformation);

            var created = new List<NodeConnection>();
            foreach (NodeConnection connection in connections)
            {

                AbstractGraphNode startNode = null, endNode = null;
                NodePort startPort = null, endPort = null;

                startNode = ProcessEditorModel.Instance.GetNode(connection.startPort.Node.Graph.Id, connection.startPort.Node.Id);
                endNode = ProcessEditorModel.Instance.GetNode(connection.endPort.Node.Graph.Id, connection.endPort.Node.Id);

                if (startNode == null || endNode == null)
                {
                    Debug.LogError("Impossible to find nodes associated to this connection " + connection.startPort.Node.Id + " and " + connection.endPort.Node.Id);
                    continue;
                }

                startPort = startNode.GetPort(connection.startPort.Id);
                endPort = endNode.GetPort(connection.endPort.Id);
                if (startNode == null || endPort == null)
                {
                    Debug.LogError("Impossible to find ports associated to this connection");
                    continue;
                }

                NodeConnection co = startNode.ConnectTo(startPort, endPort).Item1;

                if (co != null)
                    created.Add(co);
            }

            foreach (NodeConnection co in created)
            {
                PlayAPI.onProcessConnectionCreated.Invoke(co.startPort.Node.Graph.Id, co.Id, co.GetInformation());
            }
        }
    }
}