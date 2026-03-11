using DigitalTwinMaker.UI;
using dtm.process.view;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace dtm.graphview.manipulator
{
    /// <summary>
    /// Manipulator to enable users to add <see cref="NodeConnectionView"/> or edit them.
    /// </summary>
    public class PortManipulator : MouseManipulator
    {
        #region Init

        private NodeConnectionView connectionPreview;
        private static readonly List<NodePortView> ports = new List<NodePortView>();
        private readonly NodePortView port;

        protected bool m_Active;

        public PortManipulator(NodePortView port, MouseButton button)
        {
            this.port = port;

            ports.Add(port);

            activators.Add(new ManipulatorActivationFilter { button = button });
            m_Active = false;
        }

        #endregion

        #region Registrations
        protected override void RegisterCallbacksOnTarget()
        {
            target.RegisterCallback<MouseDownEvent>(OnMouseDown);
            target.RegisterCallback<MouseMoveEvent>(OnMouseMove);
            target.RegisterCallback<MouseUpEvent>(OnMouseUp);
        }

        protected override void UnregisterCallbacksFromTarget()
        {
            target.UnregisterCallback<MouseDownEvent>(OnMouseDown);
            target.RegisterCallback<MouseMoveEvent>(OnMouseMove);
            target.UnregisterCallback<MouseUpEvent>(OnMouseUp);

        }

        #endregion

        #region OnMouseDown

        protected virtual void OnMouseDown(MouseDownEvent e)
        {
            if (m_Active)
            {
                e.StopImmediatePropagation();
                return;
            }

            if (CanStartManipulation(e))
            {

                m_Active = true;
                target.CaptureMouse();
                e.StopPropagation();

                Rect mainBound = ProcessEditorWindow.Instance.CurrentGraphDisplayed.Container.worldBound;

                connectionPreview = new NodeConnectionView(ProcessEditorWindow.Instance.CurrentGraphDisplayed.Container);

                Vector2 portCenter = (this.port.GetWordCenter() - mainBound.position) / ProcessEditorWindow.Instance.Zoom;
                connectionPreview.Draw(portCenter, (target.LocalToWorld(e.localMousePosition) - mainBound.position) / ProcessEditorWindow.Instance.Zoom);
            }
        }


        #endregion

        #region OnMouseMove

        protected virtual void OnMouseMove(MouseMoveEvent e)
        {
            if (!m_Active || !target.HasMouseCapture())
                return;

            e.StopPropagation();

            Rect mainBound = ProcessEditorWindow.Instance.CurrentGraphDisplayed.Container.worldBound;

            Vector2 portCenter = (this.port.GetWordCenter() - mainBound.position) / ProcessEditorWindow.Instance.Zoom;

            connectionPreview.Draw(portCenter, (target.LocalToWorld(e.localMousePosition) - mainBound.position) / ProcessEditorWindow.Instance.Zoom);
        }

        #endregion

        #region OnMouseUp

        private readonly float distanceToPortTolerance = 10;

        protected virtual void OnMouseUp(MouseUpEvent e)
        {
            if (!m_Active || !target.HasMouseCapture() || !CanStopManipulation(e))
                return;

            m_Active = false;
            target.ReleaseMouse();
            e.StopPropagation();

            Vector2 mousePosition = e.localMousePosition;

            Rect mainBound = ProcessEditorWindow.Instance.CurrentGraphDisplayed.Container.worldBound;

            foreach (NodePortView p in ports)
            {
                if (port != p)
                {
                    if (Vector3.Distance(p.GetWordCenter() - mainBound.position, target.LocalToWorld(mousePosition) - mainBound.position) < distanceToPortTolerance / ProcessEditorWindow.Instance.Zoom)
                    {
                        SketchAPI.ConnectNodeProcess(port.Node.Graph.Id, port.Node.Id, port.Id, p.Node.Id, p.Id);
                        break;
                    }
                }
            }

            connectionPreview.Delete();

            connectionPreview = null;
        }

        #endregion
    }
}
