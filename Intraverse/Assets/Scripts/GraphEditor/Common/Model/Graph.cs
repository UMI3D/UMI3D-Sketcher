using Newtonsoft.Json;
using System;
using System.Collections.Generic;

namespace Intraverse.GraphEditor.Common.Model
{
    /// <summary>
    /// Base model for a graph.
    /// </summary>
    public class Graph : GraphNamedEntity
    {
        /// <summary>
        /// List of all graph nodes.
        /// </summary>
        public List<GraphNode> Nodes { get; set; } = new();

        /// <summary>
        /// List of all graph links between nodes.
        /// </summary>
        public List<GraphLink> Links { get; set; } = new();

        /// <summary>
        /// List of all local graph variables.
        /// </summary>
        public List<GraphVariable> Variables { get; set; } = new();

        /// <summary>
        /// If not null, means this graph is an instance of a <see cref="Graph"/> with this id. 
        /// </summary>
        public ulong? GraphTemplateId { get; set; }

        /// <summary>
        /// If not null, means this graph is an sub graph instance (instance of <see cref="GraphTemplateId>"/>) for graph associated to <see cref="GraphParentId"/>.
        /// </summary>
        public ulong? GraphParentId { get; set; }

        [JsonIgnore]
        public bool IsInstance { get; set; }

        public Graph(Type type) : base("", type, UnityEngine.Vector2.zero)
        {

        }

        public Graph(Graph other) : base(other)
        {

        }

        public Graph() : base()
        {

        }

        public override void SetFrom(GraphNamedEntity other)
        {
            base.SetFrom(other);

            if (other is Graph otherGraph)
            {
                this.Nodes = new();
                foreach (GraphNode node in otherGraph.Nodes)
                {
                    this.Nodes.Add(new(node));
                }

                this.Variables = new();
                foreach (GraphVariable var in otherGraph.Variables)
                {
                    this.Variables.Add(new(var));
                }

                this.Links = new();
                foreach (GraphLink link in otherGraph.Links)
                {
                    this.Links.Add(new(link));
                }
            }
        }
    }
}
