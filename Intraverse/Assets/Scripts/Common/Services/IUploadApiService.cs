using System.Net;
using System.Threading;
using System.Threading.Tasks;

namespace Intraverse.Common.Services
{
    public interface IUploadApiService
    {
        Task<UploadApiResult> FeedKnowledgeBase(
            string sharepointTeamName,
            string knowledgeBaseId,
            int refreshPeriod,
            CancellationToken cancellationToken = default);
    }

    public sealed class UploadApiResult
    {
        public bool Success { get; private set; }
        public HttpStatusCode StatusCode { get; private set; }
        public string ResponseBody { get; private set; }
        public string ErrorMessage { get; private set; }

        private UploadApiResult() { }

        public static UploadApiResult FromSuccess(HttpStatusCode statusCode, string responseBody) => new()
        {
            Success = true,
            StatusCode = statusCode,
            ResponseBody = responseBody ?? string.Empty,
            ErrorMessage = string.Empty
        };

        public static UploadApiResult FromFailure(HttpStatusCode statusCode, string responseBody, string errorMessage) => new()
        {
            Success = false,
            StatusCode = statusCode,
            ResponseBody = responseBody ?? string.Empty,
            ErrorMessage = errorMessage ?? "An error occurred."
        };
    }
}
