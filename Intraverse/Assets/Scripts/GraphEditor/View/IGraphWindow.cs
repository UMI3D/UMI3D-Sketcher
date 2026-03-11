using Intraverse.GraphEditor.View.CustomElement;
using System.Collections.Generic;
using UnityEngine.UIElements;

namespace Intraverse.GraphEditor.View
{
    public interface IGraphWindow
    {
        #region Fields

        /// <summary>
        /// Root visual element of the view.
        /// </summary>
        VisualElement WindowElement { get; }

        VisualElement ViewportElement { get; }

        /// <summary>
        /// Current level of zoom.
        /// </summary>
        float Zoom { get; }

        /// <summary>
        /// Is snap enabled.
        /// </summary>
        bool IsSnapModeEnabled { get; }

        DragAndDropCursor DragAndDropCursor { get; }

        /// <summary>
        /// Current graph displayed, can be null.
        /// </summary>
        GraphElement CurrentGraphDisplayed { get; }

        /// <summary>
        /// All current selected nodes.
        /// </summary>
        IReadOnlyList<GraphNodeElement> SelectedNodes { get; }

        #endregion

        /// <summary>
        /// Displays graph associated to the given id.
        /// </summary>
        /// <param name="graphId"></param>
        public void DisplayGraph(ulong graphId);

        /// <summary>
        /// Adds a node to the selection.
        /// </summary>
        /// <param name="node"></param>
        /// <param name="unSelectAllOthers">If true unselects all previous selected nodes.</param>
        void AddNodeToSelection(GraphNodeElement node, bool unSelectAllOthers = true);

        /// <summary>
        /// Removes a node from selected node list.
        /// </summary>
        /// <param name="node"></param>
        void RemoveNodeFromSelection(GraphNodeElement node);

        /// <summary>
        /// Clear all selected entities.
        /// </summary>
        void ClearSelection();
    }
}
