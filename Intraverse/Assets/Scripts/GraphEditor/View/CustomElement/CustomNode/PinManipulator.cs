using Intraverse.GraphEditor.View.Manipulator;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;

namespace Intraverse.GraphEditor.View.CustomElement.CustomNode
{
    internal class PinManipulator : NodeManipulator
    {
        #region Methods

        PinNodeElement pin;

        internal PinManipulator(GraphElement graph, PinNodeElement node, IGraphWindow window) : base(graph, node, window)
        {
            this.pin = node;
        }

        protected override void OnOtherMouseDown(MouseDownEvent e)
        {
            if (e.clickCount == 1 && e.button == 1)
            {
                if (e.modifiers == EventModifiers.Control)
                {
                    var leftLinks = this.pin.LeftAnchor.LinkElements.Select(a => a.From.Id).ToList();
                    var rightLinks = this.pin.RightAnchor.LinkElements.Select(a => a.To.Id).ToList();

                    foreach (ulong leftId in leftLinks)
                        foreach (ulong rightId in rightLinks)
                            Common.GraphEditor.controller.CreateLink(this.graph.Id, leftId, rightId);
                }

                Common.GraphEditor.controller.DeleteNodes(this.graph.Id, this.node.Model.Id);
                e.StopPropagation();
                e.StopImmediatePropagation();
            }

            ;
        }
        #endregion
    }
}