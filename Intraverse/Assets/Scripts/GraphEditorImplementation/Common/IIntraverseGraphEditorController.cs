using DigitalTwinMaker.Scene;
using Intraverse.GraphEditor.Common.Model;
using Intraverse.GraphEditor.Controller.Interface;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Intraverse.GraphEditor.Implementation
{
    public interface IIntraverseGraphEditorController : IInternalGraphEditorController
    {
        /// <summary>
        /// Adds a graph to an asset.
        /// </summary>
        /// <param name="asset"></param>
        /// <param name="graphId"></param>
        void AddGraphToObject(AbstractAsset asset, ulong graphId);

        /// <summary>
        /// Uploads a remote graph.
        /// </summary>
        /// <param name="graphId"></param>
        /// <returns></returns>
        Task<bool> UploadRemoteGraph(ulong graphId);

        /// <summary>
        /// Retrieve RemoteGraphDescription from the portal 
        /// </summary>
        /// <returns></returns>
        Task<List<RemoteGraphDescription>> PullRemoteGraphDescription();
    }
}
