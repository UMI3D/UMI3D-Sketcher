using Intraverse.GraphEditor.Common.Model;

namespace Intraverse.GraphEditor.Implementation
{
    /// <summary>
    /// To model to export a graph to a file.
    /// </summary>
    [System.Serializable]
    public class IntraverseGraphData
    {
        public const string EXTENSION = "intraverse-graph";

        public string SketcherLoaderVersion { get; set; } = "";

        public string GraphEditorVersion { get; set; } = "";

        public Graph Graph { get; set; } = null;
    }
}

