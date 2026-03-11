using Intraverse.EventModule.Common;
using System.Collections.Generic;

namespace Intraverse.GraphEditor.Common.Model
{
    /// <summary>
    /// To model to export a graph to a file.
    /// </summary>
    [System.Serializable]
    public class GraphSaveData
    {
        public const string EXTENSION = "intraverse-graph";

        public string GraphEditorVersion { get; set; } = "";

        public Graph Graph { get; set; } = null;

        public List<GraphVariable> GlobalVariables { get; set; } = new();

        public List<IntraverseEvent> Events { get; set; } = new();

        public List<Graph> GraphDependencies { get; set; } = new();
    }
}

