using DigitalTwinMaker.UI;
using dtm.graph;
using dtm.graphview.manipulator;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;

namespace dtm.graphview
{
    /// <summary>
    /// This class is responsible for displaying <see cref="AbstractGraphNode"/>.
    /// </summary>
    public abstract class AbstractGraphNodeView
    {
        #region Fields 

        #region Data

        /// <summary>
        /// Unique id for the node, it is the same as its related <see cref="AbstractGraphNode"/>.
        /// </summary>
        public ulong Id { get; private set; }

        /// <summary>
        /// Position of the node in the graph.
        /// </summary>
        public Vector2 position { get; private set; }


        /// <summary>
        /// List of input ports.
        /// </summary>
        protected List<NodePortView> inputPorts;

        /// <summary>
        /// List of output ports.
        /// </summary>
        protected List<NodePortView> outputPorts;

        /// <summary>
        /// Reference to the graph which owns this node.
        /// </summary>
        protected GraphView graph;

        public GraphView Graph => graph;

        /// <summary>
        /// Is the node selected ?
        /// </summary>
        public bool IsSelected { get; private set; }

        #endregion

        #region UI

        /// <summary>
        /// UCSS class used to show users the node is selected. Overrides it to custom the selection feedback.
        /// </summary>
        public virtual string selectionClassName { get; } = "node-selected";

        /// <summary>
        /// VisualElement root to display the node.
        /// </summary>
        public VisualElement element;

        /// <summary>
        /// VisualElement used to display the highlight.
        /// </summary>
        protected VisualElement nodeContainer;

        #endregion

        #endregion

        #region Methods

        #region Init

        /// <summary>
        /// To create a node from a <see cref="AbstractGraphNodeInformation"/>.
        /// </summary>
        /// <param name="graph"></param>
        /// <param name="information"></param>
        public AbstractGraphNodeView(GraphView graph, AbstractGraphNodeInformation information)
        {
            this.Id = Convert.ToUInt64(information.id);
            this.graph = graph;
            this.position = information.position;

            InitUI(information);

            Debug.Assert(inputPorts.Count == information.inputPortIds.Count, "The view has not the same number of input ports than the back end structure of the node.");
            for (int i = 0; i < inputPorts.Count; i++)
            {
                inputPorts[i].Id = Convert.ToUInt64(information.inputPortIds[i]);
            }

            Debug.Assert(outputPorts.Count == information.outputPortIds.Count, "The view has not the same number of output ports than the back end structure of the node : " + outputPorts.Count + " vs " + information.outputPortIds.Count);
            for (int i = 0; i < outputPorts.Count; i++)
            {
                outputPorts[i].Id = Convert.ToUInt64(information.outputPortIds[i]);
            }
        }

        /// <summary>
        /// Inits the UI of the node.
        /// </summary>
        private void InitUI(AbstractGraphNodeInformation information)
        {
            VisualTreeAsset treeAsset = GraphNodeResources.Instance.GetNodeVisualTreeAsset(this.GetType().ToString()).Item1;

            element = treeAsset.Instantiate().Children().First();
            Debug.Assert(element != null);
            element.name = element.name + "-" + GetType() + "-" + Id;

            nodeContainer = element.Q<VisualElement>("node-container");
            Debug.Assert(nodeContainer != null);

            Manipulator dragManipulator = new NodeDraggerManipulator(this, MouseButton.LeftMouse, graph.Window);
            element.AddManipulator(dragManipulator);

            InitViewAndParameters(information);
        }

        /// <summary>
        /// Sets up the characteristic of the node (view type, number of input and output ports).
        /// </summary>
        protected abstract void InitViewAndParameters(AbstractGraphNodeInformation information);

        #endregion

        #region Action

        /// <summary>
        /// Selects the node.
        /// </summary>
        public virtual void Select(bool unSelectOthers = true)
        {
            if (!IsSelected)
            {
                IsSelected = true;
                if (!nodeContainer.ClassListContains(selectionClassName))
                    nodeContainer.AddToClassList(selectionClassName);
            }
        }

        /// <summary>
        /// Unselects the node.
        /// </summary>
        public virtual void Unselect()
        {
            if (IsSelected)
            {
                if (nodeContainer.ClassListContains(selectionClassName))
                    nodeContainer.RemoveFromClassList(selectionClassName);
                IsSelected = false;
            }
        }


        /// <summary>
        /// Creates a connection between the node which has start port and the node which has end port.
        /// </summary>
        /// <param name="portA"></param>
        /// <param name="portB"></param>
        public void ConnectTo(ulong connectionId, NodePortView portA, NodePortView portB)
        {
            if (!(inputPorts.Contains(portA) || inputPorts.Contains(portB) || outputPorts.Contains(portA) || outputPorts.Contains(portB)))
                UnityEngine.Debug.LogError("Impossible to create the connection because this node has not any of the ports given");

            portA.ConnectTo(connectionId, portB);
        }

        /// <summary>
        /// Asks the view to update the draw of the node. Connections will be drawn the next frame.
        /// </summary>
        public virtual void Draw()
        {
            element.SetPosition(position);

            GraphNodeResources.StartCoroutine(DrawCoroutine());
        }

        private IEnumerator DrawCoroutine()
        {
            yield return null;

            foreach (NodePortView port in inputPorts)
            {
                port.Draw();
            }

            foreach (NodePortView port in outputPorts)
            {
                port.Draw();
            }
        }

        /// <summary>
        /// Deletes the node.
        /// </summary>
        public void Delete()
        {
            graph.RemoveNode(this.Id);

            foreach (NodePortView port in inputPorts)
                port.DeleteAllConnections();

            foreach (NodePortView port in outputPorts)
                port.DeleteAllConnections();

            element.RemoveFromHierarchy();

            Clear();
        }

        /// <summary>
        /// Clear all specific data.
        /// </summary>
        protected abstract void Clear();

        #endregion

        #region Getters and setters

        /// <summary>
        /// Returns all inputPorts.
        /// </summary>
        /// <returns></returns>
        public List<NodePortView> GetInputPorts()
        {
            return inputPorts;
        }

        /// <summary>
        /// Returns all outputPorts.
        /// </summary>
        /// <returns></returns>
        public List<NodePortView> GetOutputPorts()
        {
            return outputPorts;
        }

        /// <summary>
        /// Gets a port view from its id.
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public NodePortView GetPort(ulong id)
        {
            NodePortView port = inputPorts.Find(p => p.Id == id);
            if (port == null)
                port = outputPorts.Find(p => p.Id == id);
            ;
            return port;
        }

        /// <summary>
        /// Returns the VisualElement used to display the node.
        /// </summary>
        /// <returns></returns>
        public VisualElement GetVisualElement()
        {
            return element;
        }

        /// <summary>
        /// Sets the position of the node and draw it.
        /// </summary>
        /// <param name="position"></param>
        public void SetPosition(Vector2 position)
        {
            this.position = position;
            Draw();
        }

        #endregion

        #endregion
    }
}
