using Intraverse.Common.Services.Metadata;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using umi3d.edk.collaboration;

namespace DigitalTwinMaker
{
    public interface IMetadataManager
    {
        bool IsUrlSet();

        [Obsolete("Use DeleteAddonData(string addonId, string id) instead. Deprecated feature : will be removed in 2.11.")]
        Task<MetadataDeleteResult> DeleteAddonData(string organizationId, string addonId, string id);

        Task<MetadataDeleteResult> DeleteAddonData(string addonId, string id);

        [Obsolete("Use DeleteAllAddonData(string addonId, MetadataAddonRequestSettings settings = null) instead. Deprecated feature : will be removed in 2.11.")]
        Task<MetadataDeleteResult> DeleteAllAddonData(string organizationId, string addonId, string? worldId = null, string? experienceId = null, string? placeId = null, string[]? tags = null);

        Task<MetadataDeleteResult> DeleteAllAddonData(string addonId, MetadataAddonRequestSettings settings = null);

        [Obsolete("Use GetAddonData(string addonId, string id) instead. Deprecated feature : will be removed in 2.11.")]
        Task<Metadata> GetAddonData(string organizationId, string addonId, string id);

        Task<Metadata> GetAddonData(string addonId, string id);

        [Obsolete("Use GetAllAddonData(string addonId, MetadataAddonRequestSettings settings = null) instead. Deprecated feature : will be removed in 2.11.")]
        Task<List<Metadata>> GetAllAddonData(string organizationId, string addonId, string? worldId = null, string? experienceId = null, string? placeId = null, string[]? tags = null);

        Task<List<Metadata>> GetAllAddonData(string addonId, MetadataAddonRequestSettings settings = null);

        [Obsolete("Use GetAddonDataBySimilarity(string addonId, float[] vector, MetadataAddonRequestBySimilaritySettings settings = null) instead. Deprecated feature : will be removed in 2.11.")]
        Task<List<MetadataSearchResult>> GetAddonDataBySimilarity(string organizationId, string addonId, float[] vector, string? worldId = null, string? experienceId = null, string? placeId = null, string[]? tags = null, float? threshold = 0.7f, int? resultNumber = 3);

        Task<List<MetadataSearchResult>> GetAddonDataBySimilarity(string addonId, float[] vector, MetadataAddonRequestBySimilaritySettings settings = null);

        [Obsolete("Use InsertAddonData(string addonId, Metadata metadata) instead. Deprecated feature : will be removed in 2.11.")]
        Task<MetadataInsertResult> InsertAddonData(string organizationId, string addonId, Metadata metadata);

        Task<MetadataInsertResult> InsertAddonData(string addonId, Metadata metadata);

        [Obsolete("Use DeleteUserData(string addonId, UMI3DCollaborationUser user, string id) instead. Deprecated feature : will be removed in 2.11.")]
        Task<MetadataDeleteResult> DeleteUserData(string organizationId, string addonId, string requesterId, string id);

        Task<MetadataDeleteResult> DeleteUserData(string addonId, UMI3DCollaborationUser user, string id);

        [Obsolete("Use DeleteAllUserData(string addonId, UMI3DCollaborationUser user, MetadataUserRequestSettings settings = null) instead. Deprecated feature : will be removed in 2.11.")]
        Task<MetadataDeleteResult> DeleteAllUserData(string organizationId, string addonId, string requesterId, string? worldId = null, string? experienceId = null, string? placeId = null, string[]? tags = null);

        Task<MetadataDeleteResult> DeleteAllUserData(string addonId, UMI3DCollaborationUser user, MetadataUserRequestSettings settings = null);

        [Obsolete("Use GetUserData(string addonId, UMI3DCollaborationUser user, string id) instead. Deprecated feature : will be removed in 2.11.")]
        Task<Metadata> GetUserData(string organizationId, string addonId, string requesterId, string[] requesterGroups, bool isInternalRequester, string id);

        Task<Metadata> GetUserData(string addonId, UMI3DCollaborationUser user, string id);

        [Obsolete("Use GetUserData(string addonId, UMI3DCollaborationUser user, string id, string[] tags, bool isOwner) instead. Deprecated feature : will be removed in 2.11.")]
        Task<Metadata> GetUserData(string organizationId, string addonId, string requesterId, string[] requesterGroups, bool isInternalRequester, string id, string[] tags, bool isOwner);

        Task<Metadata> GetUserData(string addonId, UMI3DCollaborationUser user, string id, string[] tags, bool isOwner);

        [Obsolete("Use GetAllUserData(string addonId, UMI3DCollaborationUser user, MetadataUserRequestAdvancedSettings settings = null) instead. Deprecated feature : will be removed in 2.11.")]
        Task<List<Metadata>> GetAllUserData(string organizationId, string addonId, string requesterId, string[] requesterGroups, bool isInternalRequester, string? worldId = null, string? experienceId = null, string? placeId = null, string[]? tags = null, bool? withShareRight = null, bool? withUpdateRight = null, bool? isOwner = null);

        Task<List<Metadata>> GetAllUserData(string addonId, UMI3DCollaborationUser user, MetadataUserRequestAdvancedSettings settings = null);

        [Obsolete("Use GetUserDataBySimilarity(string addonId, UMI3DCollaborationUser user, float[] vector, MetadataUserRequestBySimilaritySettings settings = null) instead. Deprecated feature : will be removed in 2.11.")]
        Task<List<MetadataSearchResult>> GetUserDataBySimilarity(string organizationId, string addonId, string requesterId, string[] requesterGroups, bool isInternalRequester, float[] vector, string? worldId = null, string? experienceId = null, string? placeId = null, string[]? tags = null, float? threshold = 0.7f, int? resultNumber = 3, bool? withShareRight = null, bool? withUpdateRight = null, bool? isOwner = null);

        Task<List<MetadataSearchResult>> GetUserDataBySimilarity(string addonId, UMI3DCollaborationUser user, float[] vector, MetadataUserRequestBySimilaritySettings settings = null);

        [Obsolete("Use InsertUserData(string addonId, UMI3DCollaborationUser user,Metadata metadata) instead. Deprecated feature : will be removed in 2.11.")]
        Task<MetadataInsertResult> InsertUserData(string organizationId, string addonId, string requesterId, string[] requesterGroups, bool isInternalRequester, Metadata metadata);

        Task<MetadataInsertResult> InsertUserData(string addonId, UMI3DCollaborationUser user, Metadata metadata);

        [Obsolete("Use InitializalizeSemanticSearch(string addonId, int vectorSize) instead. Deprecated feature : will be removed in 2.11.")]
        Task<SemanticSearchConfig> InitializalizeSemanticSearch(string organizationId, string addonId, int vectorSize);

        Task<SemanticSearchConfig> InitializalizeSemanticSearch(string addonId, int vectorSize);
    }
}
