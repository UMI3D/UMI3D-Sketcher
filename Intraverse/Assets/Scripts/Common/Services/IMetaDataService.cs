using Intraverse.Common.Services.Metadata;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Intraverse.Common.Services
{
    public interface IMetaDataService
    {
        bool IsUrlSet();

        string Url { get; }

        Task<MetadataDeleteResult> DeleteAddonData(string addonId, string id);

        Task<MetadataDeleteResult> DeleteAllAddonData(string addonId, MetadataAddonRequestSettings settings = null);

        Task<Metadata.Metadata> GetAddonData(string addonId, string id);

        Task<List<Metadata.Metadata>> GetAllAddonData(string addonId, MetadataAddonRequestSettings settings = null);

        Task<List<MetadataSearchResult>> GetAddonDataBySimilarity(string addonId, float[] vector, MetadataAddonRequestBySimilaritySettings settings = null);
        Task<List<MetadataSearchResult>> GetAddonDataBySimilarity(string addonId, double[] vector, MetadataAddonRequestBySimilaritySettings settings = null);

        Task<MetadataInsertResult> InsertAddonData(string addonId, Metadata.Metadata metadata);

        Task<MetadataDeleteResult> DeleteUserData(string addonId, IUser user, string id);

        Task<MetadataDeleteResult> DeleteAllUserData(string addonId, IUser user, MetadataUserRequestSettings settings = null);

        Task<Metadata.Metadata> GetUserData(string addonId, IUser user, string id);

        Task<Metadata.Metadata> GetUserData(string addonId, IUser user, string id, string[] tags, bool isOwner);

        Task<List<Metadata.Metadata>> GetAllUserData(string addonId, IUser user, MetadataUserRequestAdvancedSettings settings = null);

        Task<List<MetadataSearchResult>> GetUserDataBySimilarity(string addonId, IUser user, float[] vector, MetadataUserRequestBySimilaritySettings settings = null);
        Task<List<MetadataSearchResult>> GetUserDataBySimilarity(string addonId, IUser user, double[] vector, MetadataUserRequestBySimilaritySettings settings = null);

        Task<MetadataInsertResult> InsertUserData(string addonId, IUser user, Metadata.Metadata metadata);

        Task<SemanticSearchConfig> InitializeSemanticSearch(string addonId, int vectorSize);
    }
}
