using System;
using System.Collections.Generic;

namespace Intraverse.GraphEditor.Common.Model
{
    /// <summary>
    /// Description of a remote graph
    /// </summary>
    [Serializable]
    public class RemoteGraphDescription
    {
        public string id;
        public string name;
        public List<RemoteVariableDescription> inputs;
        public List<RemoteVariableDescription> outputs;
    }

    /// <summary>
    /// Description of a remote graph variable
    /// </summary>
    [Serializable]
    public class RemoteVariableDescription
    {
        public ulong id;
        public string type;
        public string name;
    }

    /// <summary>
    /// 
    /// </summary>
    [Serializable]
    public class RemoteGraphData
    {
        public string Id { get; set; }
        public List<RemoteVariableData> Inputs { get; set; }
    }

    /// <summary>
    /// Remote graph outputs
    /// </summary>
    [Serializable]
    public class RemoteGraphAnswer
    {
        public List<RemoteVariableData> Output { get; set; }
    }

    /// <summary>
    /// Variable value
    /// </summary>
    [Serializable]
    public class RemoteVariableData
    {
        public string id;
        public string value;
    }

    [Serializable]
    public class RemoteGraphInputAndOutputDescriptions
    {
        public List<RemoteVariableDescription> inputs = new();
        public List<RemoteVariableDescription> outputs = new();
    }
}