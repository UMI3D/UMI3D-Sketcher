using Intraverse.GraphEditor.Common.Model;
using System;
using System.Collections.Generic;

namespace Intraverse.GraphEditor.Controller.Interface
{
    /// <summary>
    /// Base Controller for a <see cref="GraphNode"/>.
    /// </summary>
    public interface INodeController
    {
        /// <summary>
        /// List of all input anchors.
        /// </summary>
        public IReadOnlyList<GraphAnchor> Inputs { get; }

        /// <summary>
        /// List of all output anchors.
        /// </summary>
        public IReadOnlyList<GraphAnchor> Outputs { get; }

        /// <summary>
        /// Reference to node model.
        /// </summary>
        public GraphNode Node { get; }

        /// <summary>
        /// Reference to associated <see cref="Graph"/>.
        /// </summary>
        public IGraphController GraphController { get; }

        /// <summary>
        /// Gets the service provider used to resolve application services.
        /// </summary>
        public IServiceProvider ServiceProvider { get; }

        /// <summary>
        /// Called when the Node is deleted
        /// </summary>
        void OnDelete();

        /// <summary>
        /// Set current node state from an external data.
        /// </summary>
        /// <param name="data"></param>
        void SetData(string data);

        /// <summary>
        /// Registers all anchors created to <paramref name="graphController"/>.
        /// </summary>
        /// <param name="graphController"></param>
        public void RegisterAnchors(GraphController graphController);

        /// <summary>
        /// Loads all anchors from save and registers them to <paramref name="controller"/>.
        /// </summary>
        /// <param name="controller"></param>
        /// <param name="node"></param>
        public void SetAnchorFromSave(GraphController controller, GraphNode node);
    }
}
