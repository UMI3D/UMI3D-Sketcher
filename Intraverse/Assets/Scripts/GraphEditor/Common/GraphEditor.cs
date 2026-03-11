using Intraverse.GraphEditor.Common.Interface;
using Intraverse.GraphEditor.Common.Model;
using UnityEngine;

namespace Intraverse.GraphEditor.Common
{
    public static class GraphEditor
    {
        public static IGraphEditorController controller;

        public static IGraphEditorView view;

        public static bool isLoading = false;

        public static void SetView(IGraphEditorView editorView) => view = editorView;

        public static void NotifyViewSetEntity(ulong graphId, GraphEntity entity)
        {
            if (!CanNotifyView() || (isLoading && graphId != 0))
                return;

            view.SetEntity(graphId, entity);
        }

        public static void NotifyViewDeleteEntity(ulong graphId, ulong entityId)
        {
            if (!CanNotifyView() || isLoading)
                return;

            view.DeleteEntity(graphId, entityId);
        }

        public static void NotifyViewAddGraph(Graph graph)
        {
            if (!CanNotifyView())
                return;

            view.AddGraph(graph);
        }

        public static void NotifyViewDeleteGraph(ulong graphId)
        {
            if (!CanNotifyView())
                return;

            view.DeleteGraph(graphId);
        }

        public static void NotifyViewSetGraphProperties(Graph graph)
        {
            if (!CanNotifyView())
                return;

            view.SetGraphProperties(graph);
        }

        public static void NotifyViewGraphFlow(ulong graphId, ulong anchorId)
        {
            if (!CanNotifyView())
                return;

            view.DisplayGraphFlow(graphId, anchorId);
        }

        private static bool CanNotifyView() => !Application.isBatchMode && view is not null;
    }
}
