using System.Collections.Generic;

namespace Intraverse.GraphEditor.Common.Model
{
    /// <summary>
    /// Global graph save.
    /// </summary>
    [System.Serializable]
    public class GraphEditorData
    {
        /// <summary>
        /// Save version.
        /// </summary>
        public string Version { get; set; }

        /// <summary>
        /// List of all graphs.
        /// </summary>
        public Dictionary<ulong, Graph> Graphs { get; set; } = new();

        /// <summary>
        /// List of all global variable.
        /// </summary>
        public Dictionary<ulong, GraphVariable> Variables { get; set; } = new();
    }
}
