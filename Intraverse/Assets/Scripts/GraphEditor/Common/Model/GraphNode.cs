using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Intraverse.GraphEditor.Common.Model
{
    /// <summary>
    /// Base model for a <see cref="Graph"/> node.
    /// </summary>
    public class GraphNode : GraphNamedEntity
    {
        /// <summary>
        /// Id of associated <see cref="Graph"/>.
        /// </summary>
        public ulong GraphId { get; set; } = 0;

        /// <summary>
        /// List of input anchors.
        /// </summary>
        public List<GraphAnchor> Inputs { get; set; } = new();

        /// <summary>
        /// List of output anchors.
        /// </summary>
        public List<GraphAnchor> Outputs { get; set; } = new();

        /// <summary>
        /// List of internal anchors.
        /// </summary>
        public List<GraphAnchor> Internal { get; set; } = new();

        /// <summary>
        /// Color associated to the node (uss class name, check for <see cref="GraphEditorColor"/> for a class list).
        /// </summary>
        [JsonIgnore]
        public (Color bckColor, Color hoverColor)? Color { get; set; } = default;

        /// <summary>
        /// Fully qualified name of custom view if implemented.
        /// </summary>
        public string CustomViewType { get; set; } = string.Empty;

        public GraphNode(Type type) : base("", type, Vector2.zero)
        {
        }

        public GraphNode() : base() { }

        public GraphNode(GraphNode other) : base(other)
        {
        }

        /// <inheritdoc/>
        public override bool ContentEquals(GraphNamedEntity other)
        {
            if (other is not GraphNode otherNode) return false;

            if (base.ContentEquals(other))
            {
                if (this.Inputs != otherNode.Inputs) return false;
                else if (this.Outputs != otherNode.Outputs) return false;
                else if (this.Internal != otherNode.Internal) return false;
                else if (this.Color != otherNode.Color) return false;
                else if (this.CustomViewType != otherNode.CustomViewType) return false;

                return true;
            }
            else
            {
                return false;
            }
        }

        /// <inheritdoc/>
        public override void SetFrom(GraphNamedEntity other)
        {
            base.SetFrom(other);

            if (other is GraphNode otherNode)
            {
                this.Inputs = new(otherNode.Inputs);
                this.Outputs = new(otherNode.Outputs);
                this.Internal = new(otherNode.Internal);
                this.Color = otherNode.Color;
                this.CustomViewType = otherNode.CustomViewType;
            }
        }
    }
}