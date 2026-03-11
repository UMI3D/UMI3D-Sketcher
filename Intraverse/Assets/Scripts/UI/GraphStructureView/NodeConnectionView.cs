using DigitalTwinMaker.UI;
using dtm.graph;
using dtm.graphview.visualelement;
using dtm.process.view.manipulator;
using System.Collections;
using UnityEngine;
using UnityEngine.UIElements;

namespace dtm.graphview
{
    /// <summary>
    /// Displays the connection between two nodes, represents a <see cref="NodeConnection"/>.
    /// </summary>
    public class NodeConnectionView
    {
        #region Fields

        #region Data

        /// <summary>
        /// Unique id, same as its related <see cref="dtm.graph.NodeConnection"/>.
        /// </summary>
        public ulong Id { get; set; }

        /// <summary>
        /// Start port.
        /// </summary>
        public NodePortView startPort;

        /// <summary>
        /// End port.
        /// </summary>
        public NodePortView endPort;

        #endregion

        #region UI

        /// <summary>
        /// VisualElement used to display the connection.
        /// </summary>
        private ConnectionElement element;

        /// <summary>
        /// VisualElement where the graph is drawn.
        /// </summary>
        private readonly VisualElement mainContainer;

        #endregion

        #endregion

        public NodeConnectionView(ulong id, NodePortView portA, NodePortView portB)
        {
            GraphNodeResources.StartCoroutine(DrawCoroutine());
            this.Id = id;

            if (portA.Type == NodePortType.Output)
            {
                this.startPort = portA;
                this.endPort = portB;
            }
            else
            {
                this.startPort = portB;
                this.endPort = portA;
            }

            GraphView graph = startPort.Node.Graph;
            mainContainer = graph.Container;
            BindUI(false);

            graph.RegisterNodeConnection(this);
        }

        /// <summary>
        /// Constructor to create a view to draw a connection previsualisation.
        /// </summary>
        public NodeConnectionView(VisualElement mainContainer)
        {
            this.mainContainer = mainContainer;
            BindUI(true);
        }


        private void BindUI(bool bringToFront)
        {
            this.element = new ConnectionElement(20, 3, bringToFront);
            this.element.style.position = Position.Absolute;
            this.element.style.color = Color.grey;

            if (bringToFront)
                mainContainer.Add(element);
            else
                mainContainer.Insert(0, element);


            this.element.RegisterCallback<MouseDownEvent>(e =>
            {
                if (e.clickCount == 1 && e.button == 1)
                    SketchAPI.RemoveNodeConnectionProcess(startPort.Node.Graph.Id, Id);
            });

            this.element.RegisterCallback<MouseDownEvent>(e =>
            {
                if (e.clickCount == 2 && e.button == 0)
                {
                    SketchAPI.SendMessageToProcessNodeConnection(startPort.Node.Graph.Id, Id, new SetDisplayedStraightNodeConnectionMessage { displayStraight = !element.DisplayStraight });
                }
            });

            this.element.AddManipulator(new DisplayShortcutProcessEditorHelperManipulator("Double left click : straight/curve line"));
        }

        private IEnumerator DrawCoroutine()
        {
            yield return null;
            this.Draw();
        }

        /// <summary>
        /// Draws the connection.
        /// </summary>
        public void Draw()
        {
            float zoom = GraphEditorWindow.Instance.Zoom;

            Vector2 port1Center = startPort.GetWordCenter();
            port1Center = (port1Center - mainContainer.worldBound.position) * 1 / zoom;

            Vector2 port2Center = endPort.GetWordCenter();
            port2Center = (port2Center - mainContainer.worldBound.position) * 1 / zoom;

            Draw(port1Center, port2Center);
        }

        /// <summary>
        /// Draws the connection0
        /// </summary>
        /// <param name="startPosition"></param>
        /// <param name="endPosition"></param>
        public void Draw(Vector2 startPosition, Vector2 endPosition)
        {
            element.StartPoint = startPosition;
            element.EndPoint = endPosition;
        }

        /// <summary>
        /// Deletes the connections.
        /// </summary>
        public void Delete()
        {
            if (startPort != null)
                startPort.RemoveConnection(this.Id);
            if (endPort != null)
                endPort.RemoveConnection(this.Id);

            element.RemoveFromHierarchy();

            startPort?.Node.Graph.UnregisterNodeConnection(this);
        }

        /// <summary>
        /// Sets paramaters from <paramref name="information"/>.
        /// </summary>
        /// <param name="information"></param>
        public void SetParameters(NodeConnectionInformation information)
        {
            element.DisplayStraight = information.isDisplayedStraight;
        }
    }
}
