# Using Services in Nodes

Nodes can access application-wide services through the `ServiceProvider` field, which is of type `System.IServiceProvider`. This field is typically available in the node controller and allows nodes to retrieve registered services and dependencies.

### Accessing Services

To access a service, use the `GetService` method provided by `IServiceProvider`.

```cs
this.ServiceProvider.GetService(typeof(IYourServiceType)) as IYourServiceType;
```

### Benefits

- **Decoupling:** Nodes do not need to know how services are implemented.
- **Testability:** Services can be mocked or replaced for testing.
- **Flexibility:** New services can be added without modifying node logic.

### Best Practices

- Always check for `null` when retrieving services.
- Prefer using interfaces for service types.
- All services are registered during application startup before any node controllers are constructed.

By leveraging the `ServiceProvider` field, nodes can efficiently utilize shared functionality and maintain clean architecture.

## Services

### IGenericLogger

The `IGenericLogger` service provides a standardized way to log messages, warnings, errors, and exceptions within nodes. It is also directly accessible in a nodeController using `this.GraphController.Logger`.

```cs
namespace Intraverse.Common.Logging
{
    public interface IGenericLogger
    {
        /// <summary>
        /// Log an end user info message.
        /// </summary>
        /// <param name="message"></param>
        /// <param name="popUp"></param>
        public void Log(string message, bool popUp = false);

        /// <summary>
        /// Log an end user error message.
        /// </summary>
        /// <param name="message"></param>
        /// <param name="popUp"></param>
        public void LogError(string message, bool popUp = false);

        /// <summary>
        /// Log an end user info message.
        /// </summary>
        /// <param name="message"></param>
        /// <param name="popUp"></param>
        public void LogWarning(string message, bool popUp = false);

        /// <summary>
        /// Log an exception as is.
        /// </summary>
        /// <param name="exception"></param>
        /// <param name="popUp"></param>
        public void LogException(Exception exception, bool popUp = false);
    }
}
```

### Event Controller

A `IInternalEventController` is a service which manages the `Intraverse Events`(CRUD). If you don't need all its features, you can just retrieve the `IEventController` (`IInternalEventController` implements `IEventController`), its the same service but only with the methods required by the Sketcher frontend.

```cs

namespace Intraverse.EventModule.Common
{
    //...

    IEnumerable<IntraverseEvent> GetEvents();

    IntraverseEvent GetEvent(ulong id);

    IntraverseEvent CreateEvent(string name, bool canBeDeletedByUser, bool canBeModifiedByUser);

    /// <summary>
    /// Deletes an event by its id if if <see cref="IntraverseEventcanBeDeletedByUser"/> is true.
    /// </summary>
    /// <param name="entityId"></param>
    void DeleteEvent(ulong entityId);

    void SetEventName(IntraverseEvent entity, string name);

    void SetEventAwaitedValues(ulong entityId, List<(Type, string)> awaitedValues);

    // Specific to IInternalEventController

    /// <summary>
    /// Deletes an event not matter if<see cref="IntraverseEvent.canBeDeletedByUser"/> is true.
    /// </summary>
    /// <param name="entityId"></param>
    void ForceDeleteEvent(ulong entityId);

    void Clear();

    // ...
}

```


### IFilesService

This service let you get IFiles by key and manipulate them.
It is used by converter and deserializer.
The IFile interface represents a file abstraction.

```cs
namespace Intraverse.Common.Services
{
    /// <summary>
    /// Define a file abstraction.
    /// </summary>
    public interface IFile
    {
        string MediaType { get; }
        string FileName { get; }

        System.IO.Stream OpenReadStream();
        void CopyTo(System.IO.Stream target);
        System.Threading.Tasks.Task CopyToAsync(System.IO.Stream target);
    }

    /// <summary>
    /// Service to manage files.
    /// </summary>
    public interface IFilesService
    {
        IFile GetFile(string key);

        System.IO.Stream OpenReadStream(string key) => GetFile(key).OpenReadStream();

        void CopyTo(string key, System.IO.Stream target) => GetFile(key).CopyTo(target);

        System.Threading.Tasks.Task CopyToAsync(string key, System.IO.Stream target) => GetFile(key).CopyToAsync(target);
    }
}
```

### IMailSender

This service allows sending emails with attachments.

```cs
namespace Intraverse.Common.Services
{
    public interface IMailSender
    {
        System.Threading.Tasks.Task SendMailAsync(MailContent mailContent);
    }

    public readonly struct MailContent
    {
        public readonly string subject;

        public readonly string body;

        public readonly IEnumerable<string> emails;

        public readonly IEnumerable<string> userLogins;

        public readonly IEnumerable<(byte[] file, string name)> files;

        public readonly string fromUserLogin;

        public MailContent(string subject, string body,
            IEnumerable<string> emails = null,
            IEnumerable<string> userLogins = null,
            string fromUserLogin = null,
            IEnumerable<(byte[] file, string name)> files = null)
        {
            this.subject = subject;
            this.body = body;
            this.emails = emails;
            this.userLogins = userLogins;
            this.fromUserLogin = fromUserLogin;
            this.files = files;
        }
    }
}
```

### IRemoteGraphRunner

This service runs graphics hosted in the cloud.

```cs
public interface IRemoteGraphRunner
{
    /// <summary>
    /// Runs a a remote graph.
    /// </summary>
    /// <param name="data"></param>
    Task<RemoteGraphAnswer> ExecuteGraph(RemoteGraphData data);
}
```

### IMetaDataService

This service provides methods to get and set metadata.<br/>
*Metadata can be found in the `Intraverse.Common.Services.Metadata` namespace.*

```cs
namespace Intraverse.Common.Services
{
    public interface IMetaDataService
    {
        bool IsUrlSet();

        Task<MetadataDeleteResult> DeleteAddonData(string addonId, string id);

        Task<MetadataDeleteResult> DeleteAllAddonData(string addonId, MetadataAddonRequestSettings settings = null);

        Task<Metadata.Metadata> GetAddonData(string addonId, string id);

        Task<List<Metadata.Metadata>> GetAllAddonData(string addonId, MetadataAddonRequestSettings settings = null);

        Task<List<MetadataSearchResult>> GetAddonDataBySimilarity(string addonId, float[] vector, MetadataAddonRequestBySimilaritySettings settings = null);

        Task<MetadataInsertResult> InsertAddonData(string addonId, Metadata.Metadata metadata);

        Task<MetadataDeleteResult> DeleteUserData(string addonId, IUser user, string id);

        Task<MetadataDeleteResult> DeleteAllUserData(string addonId, IUser user, MetadataUserRequestSettings settings = null);

        Task<Metadata.Metadata> GetUserData(string addonId, IUser user, string id);

        Task<Metadata.Metadata> GetUserData(string addonId, IUser user, string id, string[] tags, bool isOwner);

        Task<List<Metadata.Metadata>> GetAllUserData(string addonId, IUser user, MetadataUserRequestAdvancedSettings settings = null);

        Task<List<MetadataSearchResult>> GetUserDataBySimilarity(string addonId, IUser user, float[] vector, MetadataUserRequestBySimilaritySettings settings = null);

        Task<MetadataInsertResult> InsertUserData(string addonId, IUser user, Metadata.Metadata metadata);

        Task<SemanticSearchConfig> InitializeSemanticSearch(string addonId, int vectorSize);
    }
}
```

### IPythonRunner

This service provides methods to run python code and get the parameters and return values of the first function.

```cs
namespace Intraverse.Common.Services
{
    public interface IPythonRunner
    {
        /// <summary>
        /// Run Python code.
        /// </summary>
        /// <param name="code"></param>
        /// <param name="args"></param>
        List<object> Run(string code, List<object> args = null);

        /// <summary>
        /// Returns the input and output parameters of a Python function defined in the given code.
        /// If several functions are defined, only the first one is considered.
        /// </summary>
        /// <param name="code"></param>
        /// <param name="inParams"></param>
        /// <param name="outParams"></param>
        void GetFunctionParameters(string code, List<(string, Type)> inParams, List<(string, Type)> outParams);
    }
}
```

## IUploadAPIService

Provide an access to the UploadAPI to chunk sharepoint documents.

```cs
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
```

### AI Services

### IGPTRequestService

Provides a service to perform LLM requests.

```cs
namespace com.inetum.agent.gpt
{
    public interface IGPTRequestService
    {
        ...

        /// <summary>
        /// Request the generation of a response from the GPT service based on the current conversation context.
        /// </summary>
        /// Directly get the content of the response as a string.
        /// <param name="gptContext"></param>
        /// <param name="parameters"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        public Task<(bool success, string response)> RequestAsync(GPTContext gptContext,
            string instruction,
            RequestParameters parameters = default,
            CancellationToken cancellationToken = default);

        public Task<Message> RequestMessageAsync(GPTContext gptContext,
            string instruction,
            RequestParameters parameters = default,
            CancellationToken cancellationToken = default);

        ...
    }
}
```

#### ILLMEmbeddingService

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

### Token Services

#### IApiKeyService

this service provides the API key.

```cs
namespace Intraverse.Common.Services
{
    public interface IApiKeyService
    {
        string ApiKey { get; }
    }
}
```

#### IProxyConfiguration

this service provides intraverse proxy configuration details.<br/>
The proxy token is also called service token.

```cs
namespace Intraverse.Common.Services
{
    public interface IProxyConfiguration
    {
        string ProxyUrl { get; }
        string ProxyToken { get; }
    }
}
```

#### IUserTokenService

this service provides the current user's token.

```cs
namespace Intraverse.Common.Services
{
    public interface IUserTokenService
    {
        Task<string> GetUserTokenAsync(object user);
    }
}
```

#### IUserService

this service helps with the management of current users.

```cs
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Intraverse.Common.Services
{
    public interface IUserService
    {
        /// <summary>
        /// Gets a list of all connected users.
        /// </summary>
        /// <returns></returns>
        Task<List<IUser>> GetConnectedUsersAsync();

        /// <summary>
        /// Asynchronously retrieves the unique identifier of the organization associated with the specified user on the Intraverse platform.
        /// </summary>
        /// <param name="user">The user whose associated organization's identifier is to be retrieved. Cannot be <see langword="null"/>.</param>
        /// <returns>A task that represents the asynchronous operation. The task result contains the unique identifier of the
        /// organization.</returns>
        Task<int> GetOrganizationIdAsync(IUser user);

        /// <summary>
        /// Asynchronously retrieves the Intraverse ID associated with the specified user on the Intraverse platform.
        /// </summary>
        /// <param name="user">The user for whom the Intraverse ID is to be retrieved. Cannot be <see langword="null"/>.</param>
        /// <returns>A task that represents the asynchronous operation. The task result contains the Intraverse ID as a string.</returns>
        Task<string> GetIntraverseIdAsync(IUser user);
    }
}
```