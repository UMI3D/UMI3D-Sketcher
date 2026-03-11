using Intraverse.GraphEditor.Common.Model;

namespace Intraverse.GraphEditor.Common.Interface
{
    public interface IGraphEditorView
    {
        /// <summary>
        /// Notifies the view that <paramref name="entity"/> of <see cref="Graph"/> associated to <paramref name="graphId"/> has changed.
        /// </summary>
        /// <param name="graphId"></param>
        /// <param name="entity"></param>
        void SetEntity(ulong graphId, GraphEntity entity);

        /// <summary>
        /// Notifies the view that entity associated to <paramref name="entityId"/> from <see cref="Graph"/> associated to <paramref name="graphId"/> was deleted.
        /// </summary>
        /// <param name="graphId"></param>
        /// <param name="entityId"></param>
        void DeleteEntity(ulong graphId, ulong entityId);

        /// <summary>
        /// Notifies the view a <paramref name="graph"/> was created.
        /// </summary>
        /// <param name="graph"></param>
        void AddGraph(Graph graph);

        /// <summary>
        /// Notifies the view <see cref="Graph"/> associated to <paramref name="graphId"/> was deleted.
        /// </summary>
        /// <param name="graph"></param>
        void DeleteGraph(ulong graphId);

        /// <summary>
        /// Notifies the view <see cref="Graph"/> properties has changed.
        /// </summary>
        /// <param name="graph"></param>
        void SetGraphProperties(Graph graph);

        /// <summary>
        /// Display a feedback when a value is passed by an anchor to its linked anchors.
        /// </summary>
        /// <param name="graphId"></param>
        /// <param name="anchorId"></param>
        void DisplayGraphFlow(ulong graphId, ulong anchorId);

        void Clear();
    }
}
