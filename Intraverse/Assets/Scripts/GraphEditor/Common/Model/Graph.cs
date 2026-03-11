using Newtonsoft.Json;
using System.Collections.Generic;
#if UNITY_REFERENCES
using UnityEngine;
#else
using Intraverse.Common.Common;
#endif

namespace Intraverse.GraphEditor.Common.Model
{
    /// <summary>
    /// Base model for a graph.
    /// </summary>
    public class Graph : GraphNamedEntity
    {
        public const string DEFAULT_GRAPH_TYPE = "ScriptingGraph";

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
        /// List of all local graph functions.
        /// </summary>
        public List<GraphFunction> Functions { get; set; } = new();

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

        public Graph(string type) : base("", type, Vector2.zero)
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

                this.Functions = new();
                foreach (GraphFunction function in otherGraph.Functions)
                {
                    this.Functions.Add(new(function));
                }

                this.Links = new();
                foreach (GraphLink link in otherGraph.Links)
                {
                    this.Links.Add(new(link));
                }
            }
        }

        /// <summary>
        /// Checks i <paramref name="other"/> is similar to this graph : it only checks the name, the variables and the functions.
        /// </summary>
        /// <param name="other"></param>
        /// <returns></returns>
        public bool IsSimilarTo(Graph other)
        {
            if (this.Name != other.Name)
                return false;

            if (this.Variables.Count != other.Variables.Count)
                return false;

            for (int i = 0; i < this.Variables.Count; i++)
            {
                if (!this.Variables[i].ContentEquals(other.Variables[i]))
                    return false;
            }

            if (this.Functions.Count != other.Functions.Count)
                return false;

            for (int i = 0; i < this.Functions.Count; i++)
            {
                if (!this.Functions[i].ContentEquals(other.Functions[i]))
                    return false;
            }

            return true;
        }
    }
}
