using Intraverse.Common.Services;
using Intraverse.GraphEditor.Common.Model;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Intraverse.GraphEditor.Common.Interface
{
    public interface IRemoteGraphRunner
    {
        /// <summary>
        /// Runs a a remote graph.
        /// </summary>
        /// <param name="data"></param>
        /// <param name="files">List of IFiles to add to the execution run</param>
        Task<RemoteGraphAnswer> ExecuteGraph(RemoteGraphData data, IEnumerable<(string, IFile)> files = null);
    }
}