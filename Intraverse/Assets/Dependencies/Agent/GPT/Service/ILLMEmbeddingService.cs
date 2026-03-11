using System.Threading;
using System.Threading.Tasks;

namespace com.inetum.agent.gpt
{
    public interface ILLMEmbeddingService
    {
        /// <summary>
        /// Create a vector embedding (vectorized representation) for the given text input.
        /// </summary>
        /// <param name="textInput"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        Task<double[]> CreateVectorEmbedding(string textInput, CancellationToken cancellationToken = default);
    }
}