using Intraverse.GraphEditor.Common.Interface;
using Intraverse.GraphEditor.Common.Model;
using System;

namespace Intraverse.GraphEditor.Common
{
    public static class GraphEditor
    {
        /// <summary>
        /// Non valid graph id, means the entity is a global entity.
        /// </summary>
        public const ulong NON_VALID_GRAPH_ID = 0;

#pragma warning disable IDE1006 // Naming Styles
        public static IGraphEditorController _controller;

        public static IGraphEditorController controller
        {
            get => _controller;
            set
            {
                _controller = value;
                if (value != null)
                {
                    value.OnLoadingFinished += () => OnLoadingFinished?.Invoke();
                }
            }
        }
#pragma warning restore IDE1006 // Naming Styles

        public static bool IsLoading
        {
            get => controller.IsLoading;
            set => controller.IsLoading = value;
        }

        public static event Action OnLoadingFinished;

        public static void RegisterView(IGraphEditorView editorView) => controller.RegisterView(editorView);

        public static void UnregisterView(IGraphEditorView editorView) => controller.UnregisterView(editorView);

        public static void NotifyViewSetEntity(ulong graphId, GraphEntity entity) => controller.NotifyViewSetEntity(graphId, entity);

        public static void NotifyViewDeleteEntity(ulong graphId, ulong entityId) => controller.NotifyViewDeleteEntity(graphId, entityId);

        public static void NotifyViewAddGraph(Graph graph) => controller.NotifyViewAddGraph(graph);

        public static void NotifyViewDeleteGraph(Graph graph) => controller.NotifyViewDeleteGraph(graph);

        public static void NotifyViewSetGraphProperties(Graph graph) => controller.NotifyViewSetGraphProperties(graph);

        public static void NotifyViewGraphFlow(ulong graphId, ulong anchorId) => controller.NotifyViewGraphFlow(graphId, anchorId);

        public static void Clear()
        {
            controller?.Clear();
            controller = null;
        }
    }
}