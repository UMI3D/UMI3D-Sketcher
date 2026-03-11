using Intraverse.GraphEditor.Common.Model;
using UnityEngine.UIElements;

namespace Intraverse.GraphEditor.View
{
    public class GraphWindowRightInspector : GraphTabMenu<GraphTabMenuTab, GraphTabMenuTabContent>
    {
        public GraphWindowTreeView GraphTreeView { get; private set; }

        private GraphTabMenuTab projectGraphTab = new("Project Graph", "List of all project graphs.");

        public GraphWindowRightInspector(GraphWindow window, VisualElement inspector) : base(window, inspector, true)
        {
        }

        protected override void PreInit(GraphWindow window, VisualElement inspector)
        {
            base.PreInit(window, inspector);
            this.GraphTreeView = new(window, inspector);
        }

        protected override void InitTabs()
        {
            this.tabs = new() { this.projectGraphTab };
        }

        protected override void Select(GraphTabMenuTab tab)
        {
            base.Select(tab);

            if (tab == this.projectGraphTab)
            {
                this.GraphTreeView.Show();
                this.contentContainer.style.display = DisplayStyle.None;
            }
            else
            {
                this.GraphTreeView.Hide();
                this.contentContainer.style.display = DisplayStyle.Flex;
            }
        }

        public void AddGraph(Graph graph)
        {
            this.GraphTreeView.AddGraph(graph);
        }

        public void DeleteGraph(ulong graphId)
        {
            this.GraphTreeView.DeleteGraph(graphId);
        }

        public void SetGraph(Graph graph)
        {
            this.GraphTreeView.SetGraph(graph);
        }

        public void Clear()
        {
            this.GraphTreeView.Clear();
        }
    }
}
