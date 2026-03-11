using inetum.unityUtils;
using Intraverse.Common.Services;
using Intraverse.Common.Services.Metadata;
using Newtonsoft.Json;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using umi3d.common;
using umi3d.edk.collaboration;
using UnityEngine;
using UnityEngine.Networking;

namespace DigitalTwinMaker
{

    public class MetadataManager : SingleBehaviour<MetadataManager>, IMetaDataService, IMetadataManager
    {
        public enum MetadataRequestError { SuccessResponseCodeNotImplemented, WebRequestError, NoUrlSetup, WrongParameters, DeserializationError }

        #region Fields

        /// <summary>
        /// Authentication token used to pull addon data (it's the ProxyToken)
        /// </summary>
        private const string SERVICE_TOKEN_NAME = "serviceToken";

        /// <summary>
        /// Authentication token used to pull user data
        /// </summary>
        private const string USER_TOKEN_NAME = "userToken";

        /// <summary>
        /// Authentication token used to pull workspaces data
        /// </summary>
        private const string API_TOKEN_NAME = "apiKey";

        private const string ADD_ENDPOINT = "/MetaData/insert";
        private const string GET_ENDPOINT = "/MetaData/getbyid";

        private const string DELETE_ADDON_DATA_ENDPOINT = "/AdvancedMetaData/AddonData/DeleteById";
        private const string DELETE_ALL_ADDON_DATA_ENDPOINT = "/AdvancedMetaData/AddonData/DeleteAll";
        private const string GET_ADDON_DATA_ENDPOINT = "/AdvancedMetaData/AddonData/GetById";
        private const string GET_ALL_ADDON_DATA_ENDPOINT = "/AdvancedMetaData/AddonData/GetAll";
        private const string GET_ADDON_DATA_BY_SIMILARITY_ENDPOINT = "/AdvancedMetaData/AddonData/GetBySimilarity";
        private const string INSERT_ADDON_DATA_ENDPOINT = "/AdvancedMetaData/AddonData/Insert";

        private const string DELETE_USER_DATA_ENDPOINT = "/AdvancedMetaData/UserData/DeleteById";
        private const string DELETE_ALL_USER_DATA_ENDPOINT = "/AdvancedMetaData/UserData/DeleteAll";
        private const string GET_USER_DATA_ENDPOINT = "/AdvancedMetaData/UserData/GetById";
        private const string GET_ALL_USER_DATA_ENDPOINT = "/AdvancedMetaData/UserData/GetAll";
        private const string GET_USER_DATA_BY_SIMILARITY_ENDPOINT = "/AdvancedMetaData/UserData/GetBySimilarity";
        private const string INSERT_USER_DATA_ENDPOINT = "/AdvancedMetaData/UserData/Insert";

        private const string INITIALIZALIZE_SEMANTIC_SEARCH_ENDPOINT = "/AdvancedMetaData/InitSemanticSearch";

        private string url = null;

        internal string Url => this.url;
        string IMetaDataService.Url => this.url;
        #endregion

        #region Metadata api v1

        #region Pull Metadata

        #region String

        public void PullMetadata(string id, Action<string> success, Action<MetadataRequestError> failure)
        {
            if (this.url == null)
            {
                failure?.Invoke(MetadataRequestError.NoUrlSetup);

                return;
            }

            StartCoroutine(PullMetadataCoroutine(id, success, failure));
        }

        private IEnumerator PullMetadataCoroutine(string id, Action<string> success, Action<MetadataRequestError> failure)
        {
            if (string.IsNullOrWhiteSpace(id))
            {
                failure?.Invoke(MetadataRequestError.WrongParameters);

                yield break;
            }

            id = UnityWebRequest.EscapeURL(id);

            string fullUrl = this.url + GET_ENDPOINT + "?id=" + id;
            using UnityWebRequest webRequest = UnityWebRequest.Get(fullUrl);
            webRequest.SetRequestHeader(SERVICE_TOKEN_NAME, TwinPlayer.PortalServicesToken);
            webRequest.downloadHandler = new DownloadHandlerBuffer();

            yield return webRequest.SendWebRequest();

            if (webRequest.error != null)
            {
                Console.Log($"Failed to pull metadata (Error : <b>{webRequest.responseCode}</b>) on <b>{fullUrl}</b> :\n{webRequest.downloadHandler.text}", LOG_SEVERITY.High);

                failure?.Invoke(MetadataRequestError.WebRequestError);
            }
            else
            {
                if (webRequest.responseCode == 200)
                {
                    success?.Invoke(webRequest.downloadHandler.text);

                    yield break;
                }
                else if (webRequest.responseCode == 204)
                {
                    success?.Invoke("");

                    yield break;
                }
                else
                {
                    Console.Log($"Response code not implemented while pulling metadata : <b>{webRequest.responseCode}</b>. Body : \n{webRequest.downloadHandler.text}.", LOG_SEVERITY.Comment);

                    failure?.Invoke(MetadataRequestError.SuccessResponseCodeNotImplemented);
                }
            }
        }

        #endregion

        #endregion

        #region Push Metadata

        #region String

        public void PushMetadata(string id, string data, Action success, Action<MetadataRequestError> failure)
        {
            if (this.url == null)
            {
                failure?.Invoke(MetadataRequestError.NoUrlSetup);

                return;
            }

            StartCoroutine(PushMetadataCoroutine(id, data, success, failure));
        }

        private IEnumerator PushMetadataCoroutine(string id, string data, Action success, Action<MetadataRequestError> failure)
        {
            if (string.IsNullOrEmpty(id) || data == null)
            {
                failure?.Invoke(MetadataRequestError.WrongParameters);

                yield break;
            }

            WWWForm form = new();

            form.AddField("id", id);
            form.AddField("text", data);

            using UnityWebRequest webRequest = UnityWebRequest.Post(this.url + ADD_ENDPOINT, form);
            webRequest.SetRequestHeader(SERVICE_TOKEN_NAME, TwinPlayer.PortalServicesToken);
            webRequest.downloadHandler = new DownloadHandlerBuffer();

            yield return webRequest.SendWebRequest();

            if (webRequest.error != null)
            {
                Console.Log($"Failed to push metadata (Error : <b>{webRequest.responseCode}</b>) on <b>{this.url + ADD_ENDPOINT}</b> :\n{webRequest.downloadHandler.text}", LOG_SEVERITY.High);

                failure?.Invoke(MetadataRequestError.WebRequestError);
            }
            else
            {
                if (webRequest.responseCode == 200)
                {
                    success?.Invoke();

                    yield break;
                }
                else
                {
                    Console.Log($"Response code not implemented while pushing metadata : <b>{webRequest.responseCode}</b>. Body : \n{webRequest.downloadHandler.text}.", LOG_SEVERITY.Comment);

                    failure?.Invoke(MetadataRequestError.SuccessResponseCodeNotImplemented);
                }
            }
        }

        #endregion

        #endregion

        #endregion

        #region Metadata api v2

        #region Addon Data

        private (string headerName, string headerValue) GetAddonDataAuthenticationHeader()
        {
            if (!string.IsNullOrEmpty(TwinPlayer.PortalServicesToken))
            {
                return (SERVICE_TOKEN_NAME, TwinPlayer.PortalServicesToken);
            }
            else
            {
                return (USER_TOKEN_NAME, TwinPlayer.instance.factoryAuthenticator.UserToken);
            }
        }

        private void CheckAddonDataAuthentication()
        {
            if (string.IsNullOrEmpty(TwinPlayer.PortalServicesToken) && string.IsNullOrEmpty(TwinPlayer.instance.factoryAuthenticator.UserToken))
                throw new ArgumentException("Cannot access addon metadata, not authenticated");
        }

        public async Task<MetadataDeleteResult> DeleteAddonData(string _, string addonId, string id)
        {
            return await DeleteAddonData(addonId, id);
        }

        public async Task<MetadataDeleteResult> DeleteAddonData(string addonId, string id)
        {
            if (string.IsNullOrEmpty(this.url))
                throw new ArgumentException("No url provided");

            CheckAddonDataAuthentication();

            if (string.IsNullOrWhiteSpace(addonId) || string.IsNullOrWhiteSpace(id))
                throw new ArgumentException("AddonId or Id not provided");

            string route = DELETE_ADDON_DATA_ENDPOINT + "?addonId=" + addonId + "&Id=" + id;
            return await DeleteRequest<MetadataDeleteResult>(route, new() { GetAddonDataAuthenticationHeader() });
        }

        public async Task<MetadataDeleteResult> DeleteAllAddonData(string organizationId, string addonId,
            string? worldId = null,
            string? experienceId = null,
            string? placeId = null,
            string[]? tags = null)
        {
            return await DeleteAllAddonData(addonId, new()
            {
                worldId = worldId,
                experienceId = experienceId,
                placeId = placeId,
                tags = tags
            });
        }

        public async Task<MetadataDeleteResult> DeleteAllAddonData(string addonId, MetadataAddonRequestSettings settings = null)
        {
            if (string.IsNullOrEmpty(this.url))
                throw new ArgumentException("No url provided");

            CheckAddonDataAuthentication();

            if (string.IsNullOrWhiteSpace(addonId))
                throw new ArgumentException("AddonId not provided");

            string route = DELETE_ALL_ADDON_DATA_ENDPOINT + "?addonId=" + addonId;

            if (settings?.worldId != null)
                route += "&worldId=" + settings.worldId;
            if (settings?.experienceId != null)
                route += "&experienceId=" + settings.experienceId;
            if (settings?.placeId != null)
                route += "&placeId=" + settings.placeId;
            if (settings?.tags != null)
                route += "&tags=" + JsonConvert.SerializeObject(settings.tags);

            return await DeleteRequest<MetadataDeleteResult>(route, new() { GetAddonDataAuthenticationHeader() });
        }

        public async Task<Metadata> GetAddonData(string organizationId, string addonId, string id)
        {
            return await GetAddonData(addonId, id);
        }

        public async Task<Metadata> GetAddonData(string addonId, string id)
        {
            if (string.IsNullOrEmpty(this.url))
                throw new ArgumentException("No url provided");

            CheckAddonDataAuthentication();

            if (string.IsNullOrWhiteSpace(addonId) || string.IsNullOrWhiteSpace(id))
                throw new ArgumentException("AddonId or Id not provided");

            string route = GET_ADDON_DATA_ENDPOINT + "?addonId=" + addonId + "&Id=" + id;
            return await GetRequest<Metadata>(route, new() { GetAddonDataAuthenticationHeader() });
        }

        public async Task<List<Metadata>> GetAllAddonData(
            string organizationId,
            string addonId,
            string? worldId = null,
            string? experienceId = null,
            string? placeId = null,
            string[]? tags = null)
        {
            return await GetAllAddonData(addonId, new()
            {
                worldId = worldId,
                experienceId = experienceId,
                placeId = placeId,
                tags = tags
            });
        }

        public async Task<List<Metadata>> GetAllAddonData(string addonId, MetadataAddonRequestSettings settings = null)
        {
            if (string.IsNullOrEmpty(this.url))
                throw new ArgumentException("No url provided");

            CheckAddonDataAuthentication();

            if (string.IsNullOrWhiteSpace(addonId))
                throw new ArgumentException("AddonId not provided");

            string route = GET_ALL_ADDON_DATA_ENDPOINT + "?addonId=" + addonId;
            if (settings?.worldId != null)
                route += "&worldId=" + settings.worldId;
            if (settings?.experienceId != null)
                route += "&experienceId=" + settings.experienceId;
            if (settings?.placeId != null)
                route += "&placeId=" + settings.placeId;
            if (settings?.tags != null)
                route += "&tags=" + JsonConvert.SerializeObject(settings.tags);

            return await GetRequest<List<Metadata>>(route, new() { GetAddonDataAuthenticationHeader() });
        }

        public async Task<List<MetadataSearchResult>> GetAddonDataBySimilarity(
            string organizationId,
            string addonId,
            float[] vector,
            string? worldId = null,
            string? experienceId = null,
            string? placeId = null,
            string[]? tags = null,
            float? threshold = 0.7f,
            int? resultNumber = 3)
        {
            return await GetAddonDataBySimilarity(addonId, vector, new()
            {
                worldId = worldId,
                experienceId = experienceId,
                placeId = placeId,
                tags = tags,
                threshold = threshold,
                resultNumber = resultNumber
            });
        }

        public async Task<List<MetadataSearchResult>> GetAddonDataBySimilarity(
            string addonId,
            float[] vector,
            MetadataAddonRequestBySimilaritySettings settings = null)
        {
            if (string.IsNullOrEmpty(this.url))
                throw new ArgumentException("No url provided");

            CheckAddonDataAuthentication();

            if (string.IsNullOrWhiteSpace(addonId))
                throw new ArgumentException("AddonId not provided");

            string route = GET_ADDON_DATA_BY_SIMILARITY_ENDPOINT + "?addonId=" + addonId + "&vector=" + JsonConvert.SerializeObject(vector);
            if (settings?.worldId != null)
                route += "&worldId=" + settings.worldId;
            if (settings?.experienceId != null)
                route += "&experienceId=" + settings.experienceId;
            if (settings?.placeId != null)
                route += "&placeId=" + settings.placeId;
            if (settings?.tags != null)
                route += "&tags=" + JsonConvert.SerializeObject(settings.tags);
            if (settings?.threshold != null)
                route += "&threshold=" + ((float)settings.threshold).ToString(CultureInfo.InvariantCulture);
            if (settings?.resultNumber != null)
                route += "&resultNumber=" + settings.resultNumber;

            return await GetRequest<List<MetadataSearchResult>>(route, new() { GetAddonDataAuthenticationHeader() });
        }

        public Task<List<MetadataSearchResult>> GetAddonDataBySimilarity(
            string addonId,
            double[] vector,
            MetadataAddonRequestBySimilaritySettings settings = null)
        {
            float[] vectorCast = vector.Select(x => (float)x).ToArray();
            return GetAddonDataBySimilarity(addonId, vectorCast, settings);
        }

        public async Task<MetadataInsertResult> InsertAddonData(string _, string addonId, Metadata metadata)
        {
            return await InsertAddonData(addonId, metadata);
        }

        public async Task<MetadataInsertResult> InsertAddonData(string addonId, Metadata metadata)
        {
            if (string.IsNullOrEmpty(this.url))
                throw new ArgumentException("No url provided");

            CheckAddonDataAuthentication();

            if (string.IsNullOrWhiteSpace(addonId))
                throw new ArgumentException("AddonId not provided");

            if (metadata == null)
                throw new ArgumentException("Metadata not provided");

            WWWForm form = CreateAddonDataForm(addonId, metadata);
            return await PostRequest<MetadataInsertResult>(INSERT_ADDON_DATA_ENDPOINT, form, new() { GetAddonDataAuthenticationHeader() });
        }

        #endregion

        #region User Data

        private async Task<string> GetUserToken(UMI3DCollaborationUser user)
        {
            if (Application.isBatchMode)
            {
                return await DTMWorldController.GetUserTokenAsync(user);
            }
            else
            {
                return TwinPlayer.instance.factoryAuthenticator.UserToken;
            }
        }

        private UMI3DCollaborationUser GetUserFromLogin(string login)
        {
            foreach (UMI3DCollaborationUser user in UMI3DCollaborationServer.Instance.UserSetWhenHasJoined())
            {
                if (user.login == login)
                    return user;
            }

            return null;
        }

        public async Task<MetadataDeleteResult> DeleteUserData(
            string organizationId,
            string addonId,
            string requesterId,
            string id)
        {
            return await DeleteUserData(addonId, GetUserFromLogin(requesterId), id);
        }

        public async Task<MetadataDeleteResult> DeleteUserData(
            string addonId,
            UMI3DCollaborationUser user,
            string id)
        {
            if (this.url == null)
                throw new ArgumentException("No url provided");

            if (user == null)
                throw new ArgumentException("No user provided");

            if (string.IsNullOrWhiteSpace(addonId) || string.IsNullOrWhiteSpace(id))
                throw new ArgumentException("No addonId or Id provided");

            string userToken = await GetUserToken(user);
            if (string.IsNullOrWhiteSpace(userToken))
                throw new ArgumentException("User token not valid");

            string route = DELETE_USER_DATA_ENDPOINT + "?addonId=" + addonId + "&Id=" + id;
            return await DeleteRequest<MetadataDeleteResult>(route, new() { (USER_TOKEN_NAME, userToken) });
        }

        public async Task<MetadataDeleteResult> DeleteAllUserData(
            string organizationId,
            string addonId,
            string requesterId,
            string? worldId = null,
            string? experienceId = null,
            string? placeId = null,
            string[]? tags = null)
        {
            return await DeleteAllUserData(
                addonId,
                GetUserFromLogin(requesterId),
                new MetadataUserRequestSettings
                {
                    worldId = worldId,
                    experienceId = experienceId,
                    placeId = placeId,
                    tags = tags
                });
        }

        public async Task<MetadataDeleteResult> DeleteAllUserData(
            string addonId,
            UMI3DCollaborationUser user,
            MetadataUserRequestSettings settings = null)
        {
            if (this.url == null)
                throw new ArgumentException("No url provided");

            if (user == null)
                throw new ArgumentException("No user provided");

            if (string.IsNullOrWhiteSpace(addonId))
                throw new ArgumentException("No addonId provided");

            string userToken = await GetUserToken(user);
            if (string.IsNullOrWhiteSpace(userToken))
                throw new ArgumentException("User token not valid");

            string route = DELETE_ALL_USER_DATA_ENDPOINT + "?addonId=" + addonId;
            if (settings?.worldId != null)
                route += "&worldId=" + settings.worldId;
            if (settings?.experienceId != null)
                route += "&experienceId=" + settings.experienceId;
            if (settings?.placeId != null)
                route += "&placeId=" + settings.placeId;
            if (settings?.tags != null)
                route += "&tags=" + JsonConvert.SerializeObject(settings.tags);

            return await DeleteRequest<MetadataDeleteResult>(route, new() { (USER_TOKEN_NAME, userToken) });
        }

        public async Task<Metadata> GetUserData(
            string organizationId,
            string addonId,
            string requesterId,
            string[] requesterGroups,
            bool isInternalRequester,
            string id)
        {
            return await GetUserData(addonId, GetUserFromLogin(requesterId), id);
        }

        public async Task<Metadata> GetUserData(
            string addonId,
            UMI3DCollaborationUser user,
            string id)
        {
            if (this.url == null)
                throw new ArgumentException("No url provided");

            if (user == null)
                throw new ArgumentException("No user provided");

            if (string.IsNullOrWhiteSpace(addonId))
                throw new ArgumentException("No addonId provided");

            string userToken = await GetUserToken(user);
            if (string.IsNullOrWhiteSpace(userToken))
                throw new ArgumentException("User token not valid");

            string route = GET_USER_DATA_ENDPOINT + "?addonId=" + addonId + "&Id=" + id;
            return await GetRequest<Metadata>(route, new() { (USER_TOKEN_NAME, userToken) });
        }

        public async Task<Metadata> GetUserData(
            string organizationId,
            string addonId,
            string requesterId,
            string[] requesterGroups,
            bool isInternalRequester,
            string id,
            string[] tags,
            bool isOwner)
        {
            return await GetUserData(addonId, GetUserFromLogin(requesterId), id, tags, isOwner);
        }

        public async Task<Metadata> GetUserData(
            string addonId,
            UMI3DCollaborationUser user,
            string id,
            string[] tags,
            bool isOwner)
        {
            if (this.url == null)
                throw new ArgumentException("No url provided");

            if (user == null)
                throw new ArgumentException("No user provided");

            if (string.IsNullOrWhiteSpace(addonId) || string.IsNullOrWhiteSpace(id))
                throw new ArgumentException("No addonId or id provided");

            string userToken = await GetUserToken(user);
            if (string.IsNullOrWhiteSpace(userToken))
                throw new ArgumentException("User token not valid");

            string route = GET_USER_DATA_ENDPOINT + "?addonId=" + addonId + "&tags=" + JsonConvert.SerializeObject(tags) + "&isOwner=" + isOwner.ToString().ToLower() + "&Id=" + id;
            return await GetRequest<Metadata>(route, new() { (USER_TOKEN_NAME, userToken) });
        }

        public async Task<List<Metadata>> GetAllUserData(
            string organizationId,
            string addonId,
            string requesterId,
            string[] requesterGroups,
            bool isInternalRequester,
            string? worldId = null,
            string? experienceId = null,
            string? placeId = null,
            string[]? tags = null,
            bool? withShareRight = null,
            bool? withUpdateRight = null,
            bool? isOwner = null)
        {
            return await GetAllUserData(addonId, GetUserFromLogin(requesterId), new()
            {
                worldId = worldId,
                experienceId = experienceId,
                placeId = placeId,
                tags = tags,
                withShareRight = withShareRight,
                withUpdateRight = withUpdateRight,
                isOwner = isOwner
            });
        }

        public async Task<List<Metadata>> GetAllUserData(
        string addonId,
        UMI3DCollaborationUser user,
        MetadataUserRequestAdvancedSettings settings = null)
        {
            if (this.url == null)
                throw new ArgumentException("No url provided");

            if (user == null)
                throw new ArgumentException("No user provided");

            if (string.IsNullOrWhiteSpace(addonId))
                throw new ArgumentException("No addonId provided");

            string userToken = await GetUserToken(user);
            if (string.IsNullOrWhiteSpace(userToken))
                throw new ArgumentException("User token not valid");

            string route = GET_ALL_USER_DATA_ENDPOINT + "?addonId=" + addonId;

            if (settings?.worldId != null)
                route += "&worldId=" + settings.worldId;
            if (settings?.experienceId != null)
                route += "&experienceId=" + settings.experienceId;
            if (settings?.placeId != null)
                route += "&placeId=" + settings.placeId;
            if (settings?.tags != null)
                route += "&tags=" + JsonConvert.SerializeObject(settings.tags);
            if (settings?.withShareRight != null)
                route += "&withShareRight=" + settings.withShareRight;
            if (settings?.withUpdateRight != null)
                route += "&withUpdateRight=" + settings.withUpdateRight;
            if (settings?.isOwner != null)
                route += "&isOwner=" + settings.isOwner;

            return await GetRequest<List<Metadata>>(route, new() { (USER_TOKEN_NAME, userToken) });
        }

        public async Task<List<MetadataSearchResult>> GetUserDataBySimilarity(
            string organizationId,
            string addonId,
            string requesterId,
            string[] requesterGroups,
            bool isInternalRequester,
            float[] vector,
            string? worldId = null,
            string? experienceId = null,
            string? placeId = null,
            string[]? tags = null,
            float? threshold = 0.7f,
            int? resultNumber = 3,
            bool? withShareRight = null,
            bool? withUpdateRight = null,
            bool? isOwner = null)
        {
            return await GetUserDataBySimilarity(addonId, GetUserFromLogin(requesterId), vector, new()
            {
                worldId = worldId,
                experienceId = experienceId,
                placeId = placeId,
                tags = tags,
                threshold = threshold,
                resultNumber = resultNumber,
                withShareRight = withShareRight,
                withUpdateRight = withUpdateRight,
                isOwner = isOwner
            });
        }

        public async Task<List<MetadataSearchResult>> GetUserDataBySimilarity(
            string addonId,
            UMI3DCollaborationUser user,
            float[] vector,
            MetadataUserRequestBySimilaritySettings settings = null)
        {

            if (this.url == null)
                throw new ArgumentException("No url provided");

            if (user == null)
                throw new ArgumentException("No user provided");

            if (string.IsNullOrWhiteSpace(addonId))
                throw new ArgumentException("No addonId provided");

            if (vector == null)
                throw new ArgumentException("No vector provided");

            string userToken = await GetUserToken(user);
            if (string.IsNullOrWhiteSpace(userToken))
                throw new ArgumentException("User token not valid");

            string route = GET_USER_DATA_BY_SIMILARITY_ENDPOINT + "?addonId=" + addonId + "&vector=" + JsonConvert.SerializeObject(vector);
            if (settings?.worldId != null)
                route += "&worldId=" + settings.worldId;
            if (settings?.experienceId != null)
                route += "&experienceId=" + settings.experienceId;
            if (settings?.placeId != null)
                route += "&placeId=" + settings.placeId;
            if (settings?.tags != null)
                route += "&tags=" + JsonConvert.SerializeObject(settings.tags);
            if (settings?.threshold != null)
                route += "&threshold=" + ((float)settings.threshold).ToString(CultureInfo.InvariantCulture);
            if (settings?.resultNumber != null)
                route += "&resultNumber=" + settings.resultNumber;
            if (settings?.withShareRight != null)
                route += "&withShareRight=" + settings.withShareRight;
            if (settings?.withUpdateRight != null)
                route += "&withUpdateRight=" + settings.withUpdateRight;
            if (settings?.isOwner != null)
                route += "&isOwner=" + settings.isOwner;

            return await GetRequest<List<MetadataSearchResult>>(route, new() { (USER_TOKEN_NAME, userToken) });
        }

        public async Task<MetadataInsertResult> InsertUserData(
            string organizationId,
            string addonId,
            string requesterId,
            string[] requesterGroups,
            bool isInternalRequester,
            Metadata metadata)
        {
            return await InsertUserData(
                addonId,
                GetUserFromLogin(requesterId),
                metadata);
        }

        public async Task<MetadataInsertResult> InsertUserData(
            string addonId,
            UMI3DCollaborationUser user,
            Metadata metadata)
        {
            if (this.url == null)
                throw new ArgumentException("No url provided");

            if (user == null)
                throw new ArgumentException("No user provided");

            if (string.IsNullOrWhiteSpace(addonId))
                throw new ArgumentException("No addonId provided");

            if (metadata == null)
                throw new ArgumentException("No metadata provided");

            string userToken = await GetUserToken(user);
            if (string.IsNullOrWhiteSpace(userToken))
                throw new ArgumentException("User token not valid");

            //Init same form as AddonData
            //Requires user to have an Update Right on the data
            WWWForm form = CreateAddonDataForm(addonId, metadata);
            //Add optional fields that are updated when provided
            //Requires user to have a Share Right on the data
            if (metadata.OwnerIds != null)
                form.AddField("ownerIds", JsonConvert.SerializeObject(metadata.OwnerIds));
            if (metadata.UserId != null)
                form.AddField("userId", metadata.UserId);
            if (metadata.IsPublic != null)
                form.AddField("isPublic", ((bool)metadata.IsPublic).ToString());
            if (metadata.IsInternal != null)
                form.AddField("isInternal", ((bool)metadata.IsInternal).ToString());
            if (metadata.SharedWithGroups != null)
                form.AddField("sharedWithGroups", JsonConvert.SerializeObject(metadata.SharedWithGroups));
            if (metadata.SharedWithUsers != null)
                form.AddField("sharedWithUsers", JsonConvert.SerializeObject(metadata.SharedWithUsers));

            return await PostRequest<MetadataInsertResult>(INSERT_USER_DATA_ENDPOINT, form, new() { (USER_TOKEN_NAME, userToken) });
        }

        #endregion

        public async Task<SemanticSearchConfig> InitializalizeSemanticSearch(string _, string addonId, int vectorSize)
        {
            return await InitializalizeSemanticSearch(addonId, vectorSize);
        }

        public async Task<SemanticSearchConfig> InitializalizeSemanticSearch(string addonId, int vectorSize)
        {
            if (this.url == null)
                throw new ArgumentException("No url provided");

            if (string.IsNullOrWhiteSpace(addonId))
                throw new ArgumentException("No addonId provided");

            if (vectorSize < 4)
                throw new ArgumentException("vectorSize must be at least 4");

            string route = INITIALIZALIZE_SEMANTIC_SEARCH_ENDPOINT + "?addonId=" + addonId + "&vectorSize=" + vectorSize;

            return await GetRequest<SemanticSearchConfig>(route, new() { (SERVICE_TOKEN_NAME, TwinPlayer.PortalServicesToken) });
        }

        /// <summary>
        /// Retrieves a <see cref="UMI3DCollaborationUser"/> instance corresponding to the specified <see
        /// cref="IUser"/>.
        /// </summary>
        /// <param name="iUser">The <see cref="IUser"/> whose corresponding <see cref="UMI3DCollaborationUser"/> is to be retrieved.</param>
        /// <returns>The <see cref="UMI3DCollaborationUser"/> instance that matches the specified <see cref="IUser"/>,  or <see
        /// langword="null"/> if no matching user is found.</returns>
        private UMI3DCollaborationUser UserFromIUser(IUser iUser)
            => UMI3DCollaborationServer.Collaboration.Users.FirstOrDefault(u => u.Id() == iUser.Id) as UMI3DCollaborationUser;

        public Task<MetadataDeleteResult> DeleteUserData(string addonId, IUser user, string id)
            => DeleteUserData(addonId, UserFromIUser(user), id);
        public Task<MetadataDeleteResult> DeleteAllUserData(string addonId, IUser user, MetadataUserRequestSettings settings = null)
            => DeleteAllUserData(addonId, UserFromIUser(user), settings);

        public Task<Metadata> GetUserData(string addonId, IUser user, string id)
            => GetUserData(addonId, UserFromIUser(user), id);

        public Task<Metadata> GetUserData(string addonId, IUser user, string id, string[] tags, bool isOwner)
            => GetUserData(addonId, UserFromIUser(user), id, tags, isOwner);

        public Task<List<Metadata>> GetAllUserData(string addonId, IUser user, MetadataUserRequestAdvancedSettings settings = null)
            => GetAllUserData(addonId, UserFromIUser(user), settings);

        public Task<List<MetadataSearchResult>> GetUserDataBySimilarity(string addonId, IUser user, float[] vector, MetadataUserRequestBySimilaritySettings settings = null)
            => GetUserDataBySimilarity(addonId, UserFromIUser(user), vector, settings);

        public Task<List<MetadataSearchResult>> GetUserDataBySimilarity(string addonId, IUser user, double[] vector, MetadataUserRequestBySimilaritySettings settings = null)
            => GetUserDataBySimilarity(addonId, UserFromIUser(user), vector.Select(x => (float)x).ToArray(), settings);

        public Task<MetadataInsertResult> InsertUserData(string addonId, IUser user, Metadata metadata)
            => InsertUserData(addonId, UserFromIUser(user), metadata);

        public Task<SemanticSearchConfig> InitializeSemanticSearch(string addonId, int vectorSize)
            => InitializalizeSemanticSearch(addonId, vectorSize);

        #endregion

        #region Utility

        private async Task<T> GetRequest<T>(string rootAndParameters, List<(string, string)> headers = null, string headerToken = null) where T : class
        {
            string fullUrl = this.url + rootAndParameters;
            using UnityWebRequest www = new(fullUrl, UnityWebRequest.kHttpVerbGET);
            www.downloadHandler = new DownloadHandlerBuffer();

            if (headerToken != null) www.SetRequestHeader(UMI3DNetworkingKeys.Authorization, headerToken);
            if (headers != null)
            {
                foreach ((string, string) item in headers)
                {
                    www.SetRequestHeader(item.Item1, item.Item2);
                }
            }

            DateTime date = DateTime.UtcNow;
            UnityWebRequestAsyncOperation operation = www.SendWebRequest();
            while (!operation.isDone)
                await UMI3DAsyncManager.Yield();

            if (www.result > UnityWebRequest.Result.Success)
            {
                Console.LogError($"GET Metadata request failed {www.error}.{www.responseCode}. {www.downloadHandler?.text}", LOG_SEVERITY.High);
                throw new Exception("Failed to get: " + www.error);
            }

            if (www.responseCode == 200)
            {
                string json = www.downloadHandler.text;
                T result = JsonConvert.DeserializeObject<T>(json);
                return result;
            }
            else if (www.responseCode == 204)
            {
                //No content found
                return null;
            }
            else
            {
                Console.Log($"Response code not implemented while pulling metadata : <b>{www.responseCode}</b>. Body : \n{www.downloadHandler.text}.", LOG_SEVERITY.Comment);
                throw new Exception("Response code not implemented");
            }
        }

        private async Task<T> PostRequest<T>(string rootAndParameters, WWWForm form, List<(string, string)> headers = null, string headerToken = null) where T : class
        {
            string fullUrl = this.url + rootAndParameters;
            using UnityWebRequest www = UnityWebRequest.Post(fullUrl, form);
            www.downloadHandler = new DownloadHandlerBuffer();

            if (headerToken != null) www.SetRequestHeader(UMI3DNetworkingKeys.Authorization, headerToken);
            if (headers != null)
            {
                foreach ((string, string) item in headers)
                {
                    www.SetRequestHeader(item.Item1, item.Item2);
                }
            }

            DateTime date = DateTime.UtcNow;
            UnityWebRequestAsyncOperation operation = www.SendWebRequest();
            while (!operation.isDone)
                await UMI3DAsyncManager.Yield();

            if (www.result > UnityWebRequest.Result.Success)
            {
                Console.LogError($"POST Metadata request failed {www.error}.{www.responseCode}. {www.downloadHandler?.text}", LOG_SEVERITY.High);
                throw new Exception("Failed to post: " + www.error);
            }

            if (www.responseCode == 200)
            {
                string json = www.downloadHandler.text;
                T result = JsonConvert.DeserializeObject<T>(json);
                return result;
            }
            else if (www.responseCode == 204)
            {
                return null;
            }
            else
            {
                Console.Log($"Response code not implemented while pulling metadata : <b>{www.responseCode}</b>. Body : \n{www.downloadHandler.text}.", LOG_SEVERITY.Comment);
                throw new Exception("Response code not implemented");
            }
        }

        private async Task<T> DeleteRequest<T>(string rootAndParameters, List<(string, string)> headers = null, string headerToken = null) where T : class
        {
            string fullUrl = this.url + rootAndParameters;
            using UnityWebRequest www = UnityWebRequest.Delete(fullUrl);
            www.downloadHandler = new DownloadHandlerBuffer();

            if (headerToken != null) www.SetRequestHeader(UMI3DNetworkingKeys.Authorization, headerToken);
            if (headers != null)
            {
                foreach ((string, string) item in headers)
                {
                    www.SetRequestHeader(item.Item1, item.Item2);
                }
            }

            DateTime date = DateTime.UtcNow;
            UnityWebRequestAsyncOperation operation = www.SendWebRequest();
            while (!operation.isDone)
                await UMI3DAsyncManager.Yield();

            if (www.result > UnityWebRequest.Result.Success)
            {
                Console.LogError($"DELETE Metadata request failed {www.error}.{www.responseCode}. {www.downloadHandler?.text}", LOG_SEVERITY.High);
                throw new Exception("Failed to delete: " + www.error);
            }

            if (www.responseCode == 200)
            {
                string json = www.downloadHandler.text;
                T result = JsonConvert.DeserializeObject<T>(json);
                return result;
            }
            else if (www.responseCode == 204)
            {
                //No content found
                return null;
            }
            else
            {
                Console.Log($"Response code not implemented while pulling metadata : <b>{www.responseCode}</b>. Body : \n{www.downloadHandler.text}.", LOG_SEVERITY.Comment);
                throw new Exception("Response code not implemented");
            }
        }

        private WWWForm CreateAddonDataForm(string addonId, Metadata metadata)
        {
            WWWForm form = new();
            form.AddField("addonId", addonId);
            form.AddField("text", metadata.Data);

            if (metadata.IntraverseId != null) //provide a null value for Creation, existing Id for update
                form.AddField("id", metadata.IntraverseId);

            if (metadata.WorldId != null) //provide "null" as value to remove attachment
                form.AddField("worldId", metadata.WorldId);

            if (metadata.ExperienceId != null) //provide "null" as value to remove attachment
                form.AddField("experienceId", metadata.ExperienceId);

            if (metadata.PlaceId != null) //provide "null" as value to remove attachment
                form.AddField("placeId", metadata.PlaceId);

            if (metadata.Tags != null)
                form.AddField("tags", JsonConvert.SerializeObject(metadata.Tags));

            if (metadata.Vector != null)
                form.AddField("vector", JsonConvert.SerializeObject(metadata.Vector));

            return form;
        }

        public void SetUrl(string url)
        {
            if (string.IsNullOrWhiteSpace(url))
                return;

            //Security: transform MetaData V1 url to the api root enabling reaching V1 and V2
            string _url = url;
            if (_url.EndsWith("/Metadata"))
            {
                _url = _url.Replace("/Metadata", "");
            }
            else if (_url.EndsWith("/MetaData"))
            {
                _url = _url.Replace("/MetaData", "");
            }

            this.url = _url;
        }

        public bool IsUrlSet()
        {
            return !string.IsNullOrWhiteSpace(this.url);
        }

        public void ResetTwin()
        {

        }

        #endregion
    }
}