using Intraverse.GraphEditor.Common.Model;
using Intraverse.GraphEditor.View.CustomElement;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;

namespace Intraverse.GraphEditor.View
{

    /// <summary>
    /// Manages the graph tree view of <see cref="GraphWindow"/>
    /// </summary>
    public class GraphWindowTreeView
    {
        #region Fields

        /// <summary>
        /// UI Element
        /// </summary>
        private readonly TreeView graphTreeView;

        /// <summary>
        /// Root graph 
        /// </summary>
        private readonly Dictionary<ulong, GraphEntry> rootGraphEntries = new();

        /// <summary>
        /// All graphs
        /// </summary>
        private readonly Dictionary<ulong, GraphEntry> graphEntries = new();

        private readonly GraphWindow graphWindow;

        #endregion

        #region Methods

        #endregion

        public GraphWindowTreeView(GraphWindow window, VisualElement root)
        {
            this.graphWindow = window;

            this.graphTreeView = root.Q<TreeView>("graph-tree-view");
            Debug.Assert(this.graphTreeView != null);

            this.graphTreeView.makeItem += MakeItemTreeView;
            this.graphTreeView.bindItem += BindItemTreeView;

            Hide();

            Common.GraphEditor.OnLoadingFinished += ForceUpdateTreeView;
        }

        public void Show()
        {
            this.graphTreeView.style.display = DisplayStyle.Flex;
            ForceUpdateTreeView();
        }

        public void Hide()
        {
            this.graphTreeView.style.display = DisplayStyle.None;
        }

        public void Clear()
        {
            Common.GraphEditor.OnLoadingFinished -= ForceUpdateTreeView;
        }

        /// <summary>
        /// Returns tree root element of the tree view.
        /// </summary>
        private IList<TreeViewItemData<GraphEntry>> TreeRoots
        {
            get
            {
                List<TreeViewItemData<GraphEntry>> roots = new();

                int id = 0;

                foreach (GraphEntry graph in this.rootGraphEntries.Values
                    .OrderBy(item => item.Graph.Name == RUNTIME_GRAPH_NAME ? 1 : 0)
                    .ThenBy(item => item.Graph.Name))
                {
                    roots.Add(GenerateTreeViewHierarchy(graph, ref id));
                }

                return roots;
            }
        }

        private TreeViewItemData<GraphEntry> GenerateTreeViewHierarchy(GraphEntry graph, ref int id)
        {
            List<TreeViewItemData<GraphEntry>> children = new();
            TreeViewItemData<GraphEntry> entry = new(id++, graph, children);

            foreach (GraphEntry child in graph.Children.OrderBy(item => item.Graph.Name))
            {
                children.Add(GenerateTreeViewHierarchy(child, ref id));
            }

            return entry;
        }

        private void ForceUpdateTreeView() => UpdateTreeView(true);

        /// <summary>
        /// Refresh tree view.
        /// </summary>
        /// <param name="rebuild">If true, rebuild tree hierarchy</param>
        private void UpdateTreeView(bool rebuild = true)
        {
            if (Common.GraphEditor.IsLoading)
            {
                return;
            }

            if (rebuild)
            {
                this.graphTreeView.SetRootItems(this.TreeRoots);
                this.graphTreeView.Rebuild();
            }
            else
            {
                this.graphTreeView.RefreshItems();
            }
        }

        private VisualElement MakeItemTreeView()
        {
            GraphEntryElement entry = new(this.graphWindow);
            entry.OnSelect += this.graphWindow.DisplayGraph;
            return entry;
        }

        private void BindItemTreeView(VisualElement element, int index)
        {
            Graph graph = this.graphTreeView.GetItemDataForIndex<GraphEntry>(index).Graph;

            (element as GraphEntryElement).SetGraph(graph);
#if UNITY_REFERENCES
            (element as GraphEntryElement).SetContextualActions(this.graphWindow.GetGraphEntryContextualActions(graph));
#endif
            element.parent.parent.style.backgroundColor = (graph.Id == 0) ? new Color(40f / 255f, 40f / 255f, 40f / 255f) : new Color(0, 0, 0, 0);
        }

        #region Manage Events

        private Dictionary<ulong, List<GraphEntry>> tempChildren = new();

        private const string RUNTIME_GRAPH_NAME = "Runtime (graph instances)";

        public void AddGraph(Graph graph)
        {
            GraphEntry graphEntry = new() { Graph = graph };
            this.graphEntries[graph.Id] = graphEntry;

            if (!graph.GraphParentId.HasValue) // It's a root graph
            {
                if (graph.IsInstance) // It's an instance, we make it a child of a fake graph named "Runtime"/
                {
                    GraphEntry runtimeParent;

                    if (this.rootGraphEntries.ContainsKey(0))
                        runtimeParent = this.rootGraphEntries[0];
                    else
                    {
                        runtimeParent = new GraphEntry { Graph = new Graph() { Name = RUNTIME_GRAPH_NAME, IsInstance = true } };
                        this.rootGraphEntries.Add(0, runtimeParent);
                    }

                    runtimeParent.Children.Add(graphEntry);
                }
                else // Not an instance, it's a root element
                {
                    this.rootGraphEntries.Add(graph.Id, graphEntry);
                }

                if (this.tempChildren.ContainsKey(graph.Id))
                {
                    graphEntry.Children.AddRange(this.tempChildren[graph.Id]);
                    this.tempChildren.Remove(graph.Id);
                }
            }
            else // It's a sub graph instance
            {
                if (this.graphEntries.TryGetValue(graph.GraphParentId.Value, out GraphEntry parent))
                {
                    parent.Children.Add(graphEntry);
                }
                else if (Common.GraphEditor.IsLoading) // If sub graph are loaded before its parents
                {
                    if (this.tempChildren.ContainsKey(graph.GraphParentId.Value))
                        this.tempChildren[graph.GraphParentId.Value].Add(graphEntry);
                    else
                        this.tempChildren[graph.GraphParentId.Value] = new List<GraphEntry>() { graphEntry };
                }
                else
                {
                    Debug.LogError($"GraphWindow.AddGraph : error no parent graph found with id {graph.GraphParentId.Value} for graph {graph.Id}");
                }
            }

            UpdateTreeView();
        }

        public void DeleteGraph(ulong graphId)
        {
            this.rootGraphEntries.TryGetValue(0, out GraphEntry runtime);

            if (this.rootGraphEntries.ContainsKey(graphId)) // Check if it was a root element
            {
                this.rootGraphEntries.Remove(graphId);
            }

            if (!this.graphEntries.ContainsKey(graphId))
            {
                Debug.LogError($"GraphWindow.DeleteGraph, no graph found with id {graphId}");
            }
            else
            {
                GraphEntry graphEntry = this.graphEntries[graphId];

                if (graphEntry.Graph.GraphParentId.HasValue)
                {
                    if (this.graphEntries.ContainsKey(graphEntry.Graph.GraphParentId.Value)) // otherwise it means parent was already deleted.
                    {
                        GraphEntry parent = this.graphEntries[graphEntry.Graph.GraphParentId.Value];
                        parent.Children.Remove(graphEntry);
                    }
                }
                else if (graphEntry.Graph.IsInstance)
                {
                    runtime?.Children.Remove(graphEntry);
                }

                this.graphEntries.Remove(graphId);
            }

            if (runtime is not null && runtime.Children.Count == 0)
            {
                this.rootGraphEntries.Remove(0);
                this.graphEntries.Remove(0);
            }

            UpdateTreeView();
        }

        public void SetGraph(Graph graph)
        {
            if (this.graphEntries.ContainsKey(graph.Id))
            {
                this.graphEntries[graph.Id].Graph = graph;
            }

            UpdateTreeView(true /*only to reorder if names have changed*/);
        }

        #endregion

        /// <summary>
        /// Represents an entry for <see cref="graphTreeView"/>.
        /// </summary>
        private class GraphEntry
        {
            public Graph Graph { get; set; }

            public List<GraphEntry> Children { get; set; } = new();
        }
    }
}
