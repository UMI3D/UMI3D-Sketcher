using DigitalTwinMaker;
using DigitalTwinMaker.Factory;
using DigitalTwinMaker.PopUp;
using Dreamtime.Security;
using Gfi.Utils.Json;
using Intraverse.GraphEditor.Common.Model;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Threading.Tasks;
using umi3d.common;
using UnityEngine;
using UnityEngine.Networking;
using Console = DigitalTwinMaker.Console;
using Version = DigitalTwinMaker.Factory.Version;

namespace Intraverse.Back.Portal
{
    public class PortalAuthenticator : MonoBehaviour, IPortalAuthenticator
    {
        private const string REGISTER_END_POINT = "";
        private const string AUTHENTICATE_END_POINT = "";
        private const string REFRESH_TOKEN_END_POINT = "";
        private const string PROJECT_AND_SCENARIO_LIST_END_POINT = "";
        private const string UPLOAD_SCENARIO_UNZIPPED_END_POINT = "";
        private const string UPLOAD_FILE_END_POINT = "";
        private const string DOWNLOAD_SCENARIO_END_POINT = "";
        private const string ADDON_LIST_END_POINT = "";
        private const string DOWNLOAD_ADDON_END_POINT = "";
        private const string GET_PUBLIC_KEY_END_POINT = "";
        private const string GET_LICENSE_END_POINT = "";
        private const string GET_MUMBLE_URLS_END_POINT = "";
        private const string GET_SERVICE_TOKEN_END_POINT = "";
        private const string GET_PROXY_URL_END_POINT = "";

        private const string GET_REMOTE_GRAPHS = "";
        private const string UPLOAD_REMOTE_GRAPH = "";
        private const string UPDATE_REMOTE_GRAPH = "";
        public const string DEFAULT_URL_NAME = "Empty Url";
        public const string DEFAULT_URL = "";

        private const string REQUEST_ABORTED_ERROR = "Request aborted";

        private const string LAST_USER_NAME_KEY = "lastUserNameKey";
        private const string LASTLOGIN_KEY = "factoryLoginKey";

        private string url = "";
        private string id = "";
        private string username = "";
        private string email = "";
        private TokenManager.Token token = null;

        public string Id => this.id;
        public string Url => this.url;
        public string UrlAsFolder
        {
            get
            {
                if (!PlayerPrefs.HasKey(this.url))
                    PlayerPrefs.SetString(this.url, Guid.NewGuid().ToString("N"));

                return PlayerPrefs.GetString(this.url);
            }
        }

        public string UserToken => this.token?.token ?? string.Empty;

        private bool coroutineRefreshTokenLaunched = false;
        private Action waitingForLogin = null;
        private Action<string> waitingForLoginFail = null;
        private UnityWebRequest currentWebRequest = null;

        public void Awake()
        {
            PlayAPI.onFactoryAuthenticationEndeed.AddListener(() =>
            {
                if (!PlayAPI.IsConnected() && this.waitingForLoginFail != null)
                {
                    this.waitingForLoginFail.Invoke("Connection aborted");
                    this.waitingForLoginFail = null;
                }
            });
        }

        #region Register, Authenticate and Login Back Before Expiration

        public void SetUrl(string url, string name)
        {
            this.url = url;
            FactoryUrl.SetSelectedUrl(url, name);
        }

        public IEnumerator Register(string url, string email, string username, string password, Action successCallback, Action failureCallback)
        {
            this.url = url;

            WWWForm form = new();

            form.AddField("email", email ?? "");
            form.AddField("username", username ?? "");
            form.AddField("password", password ?? "");

            using UnityWebRequest webRequest = UnityWebRequest.Post(url + REGISTER_END_POINT, form);
            webRequest.SetRequestHeader("Accept", "application/json");

            webRequest.downloadHandler = new DownloadHandlerBuffer();

            this.currentWebRequest = webRequest;
            yield return webRequest.SendWebRequest();
            this.currentWebRequest = null;

            if (webRequest.error != null)
                failureCallback?.Invoke();
            else
            {
                if (webRequest.responseCode == 200)
                    successCallback?.Invoke();
                else
                    failureCallback?.Invoke();
            }
        }

        public async void AuthenticateWithToken(string url, Action successCallback, Action<string> failureCallback)
        {
            this.url = url;
            TokenManager.Token token = await TokenManager.GetToken(url);
            this.token = token;
            if (token is null)
                failureCallback.Invoke(null);
            else if (token.expirationDate.Subtract(DateTime.Now).TotalSeconds < 0)
            {
                token.SetUnvalid();
                failureCallback.Invoke("The connection token is outdated, please reconnect");
            }
            else
            {
                this.waitingForLogin = successCallback;
                this.waitingForLoginFail = (s) =>
                {
                    this.username = PlayerPrefs.GetString(LAST_USER_NAME_KEY, null);
                    successCallback?.Invoke();
                };
                if (!this.coroutineRefreshTokenLaunched)
                    StartCoroutine(RefreshToken(true));
            }
        }

        public void Authenticate(string username)
        {
            if (username != null)
            {
                this.username = username;
                PlayerPrefs.SetString(LAST_USER_NAME_KEY, this.username);
                PlayerPrefs.Save();
            }
        }

        public IEnumerator Authenticate(string url, string username, string password, Action successCallback, Action failureCallback)
        {
            this.url = url;

            bool waitForSetToken = true;
            this.token = new(this.url, "", this.username, "", DateTime.MaxValue, "False");
            SetToken(() => waitForSetToken = false);

            //            var form = new WWWForm();

            //            form.AddField("username", username ?? "");
            //            form.AddField("password", password ?? "");

            //            using (var webRequest = UnityWebRequest.Post(url + AUTHENTICATE_END_POINT, form))
            //            {
            //                webRequest.SetRequestHeader("Accept", "application/json");

            //                webRequest.downloadHandler = new DownloadHandlerBuffer();

            //                this.currentWebRequest = webRequest;
            //                yield return webRequest.SendWebRequest();
            //                this.currentWebRequest = null;

            //                if (webRequest.error != null)
            //                    failureCallback?.Invoke();
            //                else
            //                {
            //                    if (webRequest.responseCode == 200)
            //                    {

            //                        bool waitForSetToken = false;
            //                        try
            //                        {
            //                            var response = new JSONObject(webRequest.downloadHandler.text);

            //                            if (response.HasField("id")) this.id = response.GetField("id").str;
            //                            if (response.HasField("username"))
            //                            {
            //                                this.username = response.GetField("username").str;
            //                                PlayerPrefs.SetString(LAST_USER_NAME_KEY, this.username);
            //                                PlayerPrefs.Save();
            //                            }

            //                            if (response.HasField("email"))
            //                            {
            //                                this.email = response.GetField("email").str;
            //                                PlayerPrefs.SetString(LASTLOGIN_KEY, this.email);
            //                                PlayerPrefs.Save();
            //                            }

            //                            string token = null;
            //                            DateTime tokenExpiration = DateTime.UtcNow;

            //                            if (response.HasField("token")) token = response.GetField("token").str;
            //#if UNITY_EDITOR
            //                            Debug.Log("Factory Token : " + token);
            //#endif
            //                            if (response.HasField("tokenExpirationDate"))
            //                            {
            //                                string tokenExpirationDate = response.GetField("tokenExpirationDate").str;

            //                                try
            //                                {
            //                                    tokenExpiration = DateTime.Parse(tokenExpirationDate);
            //                                }
            //                                catch (Exception e)
            //                                {
            //                                    Console.LogError("Error while parsing token expiration from factory : \n<i>" + e.StackTrace + "</i>", LOG_SEVERITY.Medium);
            //                                    tokenExpiration = DateTime.Now.AddMinutes(30);
            //                                }
            //                            }

            //                            if (token != null)
            //                            {
            //                                waitForSetToken = true;
            //                                this.token = new(this.url, token, this.username, tokenExpiration);
            //                                SetToken(() => waitForSetToken = false);

            //                            }
            //                        }
            //                        catch (Exception e)
            //                        {
            //                            Console.Log("Error while trying to authenticate to the factory. The file received did not match the awaited format.\n<i>" + e.StackTrace + "</i>", LOG_SEVERITY.Medium, true);
            //                            failureCallback?.Invoke();
            //                        }

            while (waitForSetToken)
            {
                yield return null;
            }

            try
            {
                successCallback?.Invoke();

                this.waitingForLogin?.Invoke();

                this.waitingForLogin = null;
                this.waitingForLoginFail = null;

                if (!this.coroutineRefreshTokenLaunched)
                    StartCoroutine(RefreshToken());
            }
            catch (Exception e)
            {
                Console.Log("Error while trying to authenticate to the factory. The file received did not match the awaited format.\n<i>" + e.StackTrace + "</i>", LOG_SEVERITY.Medium, true);
                failureCallback?.Invoke();
            }
            //        }
            //        else
            //        {
            //            failureCallback?.Invoke();
            //        }
            //    }
            //}
        }

        private async void SetToken(Action callback)
        {
            callback.Invoke();
        }

        private IEnumerator RefreshToken(bool force = false)
        {
            this.coroutineRefreshTokenLaunched = true;
            while (this.token == null)
            {
                yield return null;
            }

            float seconds = (float)(this.token.expirationDate.Subtract(DateTime.Now).TotalSeconds - 60);
            if (seconds > 0 && !force)
                yield return new WaitForSecondsRealtime(seconds);

            using (UnityWebRequest webRequest = new(this.url + REFRESH_TOKEN_END_POINT, UnityWebRequest.kHttpVerbGET))
            {
                webRequest.SetRequestHeader("Content-Type", "application/json");
                webRequest.SetRequestHeader("Accept", "application/json");

                webRequest.SetRequestHeader("Authorization", "Bearer " + this.token.token);

                webRequest.downloadHandler = new DownloadHandlerBuffer();

                yield return webRequest.SendWebRequest();

                if (webRequest.error != null)
                {
                    Console.Log("Error while trying to refresh the user token. Please enter your informations again.\n\nError was : <b>" + webRequest.error + "</b>", LOG_SEVERITY.High, true);
                    PlayAPI.OnFactoryAuthenticationRequired(true, true, false, "Error while trying to refresh the connection, Please enter your informations again");
                }
                else
                {
                    if (webRequest.responseCode == 200)
                    {
                        bool waitForSetToken = false;
                        try
                        {
                            JSONObject response = new(webRequest.downloadHandler.text);

                            if (response.HasField("id")) this.id = response.GetField("id").str;
                            if (response.HasField("username"))
                            {
                                this.username = response.GetField("username").str;
                                PlayerPrefs.SetString(LAST_USER_NAME_KEY, this.username);
                                PlayerPrefs.Save();
                            }

                            if (response.HasField("email"))
                            {
                                this.email = response.GetField("email").str;
                                PlayerPrefs.SetString(LASTLOGIN_KEY, this.email);
                                PlayerPrefs.Save();
                            }

                            string token = null;
                            DateTime tokenExpiration = DateTime.UtcNow;
                            if (response.HasField("token")) token = response.GetField("token").str;

#if UNITY_EDITOR
                            Debug.Log("Renewed Factory Token : " + token);
                            Debug.Log("Login : " + this.id.ToString());
#endif
                            if (response.HasField("tokenExpirationDate"))
                            {
                                string tokenExpirationDate = response.GetField("tokenExpirationDate").str;

                                try
                                {
                                    tokenExpiration = DateTime.Parse(tokenExpirationDate);
                                }
                                catch (Exception e)
                                {
                                    Console.LogError("Error while parsing token expiration from factory : \n<i>" + e.StackTrace + "</i>", LOG_SEVERITY.Medium);
                                    tokenExpiration = DateTime.Now.AddMinutes(30);
                                }
                            }

                            if (token != null)
                            {
                                waitForSetToken = true;
                                this.token = new(this.url, token, this.username, tokenExpiration);
                                SetToken(() => waitForSetToken = false);

                            }
                        }
                        catch (Exception e)
                        {
                            Console.Log("Error when trying to refresh the user token from the server. The file received did not match the awaited format.\n<i>" + e.StackTrace + "</i>", LOG_SEVERITY.Medium, true);
                            PlayAPI.OnFactoryAuthenticationRequired(true, true, false, "Error while trying to refresh the connection, Please enter your informations again");
                        }

                        while (waitForSetToken)
                        {
                            yield return null;
                        }

                        try
                        {
                            this.waitingForLogin?.Invoke();

                            this.waitingForLogin = null;
                            this.waitingForLoginFail = null;

                            StartCoroutine(RefreshToken());

                            yield break;
                        }
                        catch (Exception e)
                        {
                            Console.Log("Error when trying to refresh the user token from the server. The file received did not match the awaited format.\n<i>" + e.StackTrace + "</i>", LOG_SEVERITY.Medium, true);
                            PlayAPI.OnFactoryAuthenticationRequired(true, true, false, "Error while trying to refresh the connection, Please enter your informations again");
                        }
                    }
                    else
                    {
                        Console.Log("Error while trying to refresh the user token. Please enter your informations again.\n\nResponse code was : <b>" + webRequest.responseCode + "</b>", LOG_SEVERITY.High, true);
                        PlayAPI.OnFactoryAuthenticationRequired(true, true, false, "Error while trying to refresh the connection, Please enter your informations again");
                    }
                }
            }

            this.coroutineRefreshTokenLaunched = false;
        }

        public void ExecuteDecrypt(Action<LicenseReason> action, Action<string> failed, bool renew, bool first = true)
        {
            action.Invoke(new ValidLicense(DateTime.Now.AddDays(30), LicenseType.Default));
        }

        #endregion

        #region Check Login Before Doing Something

        public bool IsConnected()
        {
            return this.token != null && (float)this.token.expirationDate.Subtract(DateTime.Now).TotalSeconds - 3 > 0 && this.token.isValid;
        }

        public void CheckAuthenticationBeforeAction(Action callback, Action<string> failback)
        {
            if (this.token == null || DateTime.Now >= this.token.expirationDate || !this.token.isValid)
            {
                this.waitingForLogin = callback;
                this.waitingForLoginFail = failback;
                PlayAPI.OnFactoryAuthenticationRequired(true, true, false, "The Connection as expired, Please enter your informations again");
            }
            else
            {
                callback?.Invoke();
            }
        }

        #endregion

        #region Mumble Url

        public void GetMumbleUrls(Action<(string apiUrl, string commUrl)> onSuccess, Action<string> onFailure)
        {
            CheckAuthenticationBeforeAction(() => StartCoroutine(GetMumbleUrlsAfterCheck(onSuccess, onFailure)), onFailure);
        }

        private IEnumerator GetMumbleUrlsAfterCheck(Action<(string apiUrl, string commUrl)> onSuccess, Action<string> onFailure)
        {
            using UnityWebRequest webRequest = new(this.url + GET_MUMBLE_URLS_END_POINT, UnityWebRequest.kHttpVerbGET);
            webRequest.SetRequestHeader("Content-Type", "application/json");
            webRequest.SetRequestHeader("Accept", "application/json");

            webRequest.SetRequestHeader("Authorization", "Bearer " + this.token.token);

            webRequest.downloadHandler = new DownloadHandlerBuffer();

            this.currentWebRequest = webRequest;
            yield return webRequest.SendWebRequest();
            this.currentWebRequest = null;

            if (webRequest.error != null)
                onFailure?.Invoke("Error " + webRequest.responseCode + " : " + webRequest.error);
            else
            {
                if (webRequest.responseCode == 200)
                {
                    JSONObject response = new(webRequest.downloadHandler.text);

                    string mumbleApiUrl = string.Empty;
                    string mumbleCommUrl = string.Empty;

                    if (response.HasField("mumbleApiUrl")) mumbleApiUrl = response.GetField("mumbleApiUrl").str;
                    if (response.HasField("mumbleCommUrl")) mumbleCommUrl = response.GetField("mumbleCommUrl").str;

#if UNITY_EDITOR
                    Debug.Log($"api:{mumbleApiUrl} com:{mumbleCommUrl}");
#endif

                    onSuccess?.Invoke((apiUrl: mumbleApiUrl, commUrl: mumbleCommUrl));
                }
                else
                    onFailure?.Invoke($"Response Code : {webRequest.responseCode}\n\n" + webRequest.downloadHandler.text);
            }
        }

        #endregion

        #region Service Token

        public void GetServiceToken(Action<string> onSuccess, Action<string> onFailure)
        {
            CheckAuthenticationBeforeAction(() => StartCoroutine(GetServiceTokenAfterCheck(onSuccess, onFailure)), onFailure);
        }

        private IEnumerator GetServiceTokenAfterCheck(Action<string> onSuccess, Action<string> onFailure)
        {
            using UnityWebRequest webRequest = new(this.url + GET_SERVICE_TOKEN_END_POINT, UnityWebRequest.kHttpVerbGET);
            webRequest.SetRequestHeader("Content-Type", "application/json");

            webRequest.SetRequestHeader("Authorization", "Bearer " + this.token.token);

            webRequest.downloadHandler = new DownloadHandlerBuffer();

            this.currentWebRequest = webRequest;
            yield return webRequest.SendWebRequest();
            this.currentWebRequest = null;

            if (webRequest.error != null)
                onFailure?.Invoke("Error " + webRequest.responseCode + " : " + webRequest.error);
            else
            {
                if (webRequest.responseCode == 200)
                    onSuccess?.Invoke(webRequest.downloadHandler.text);
                else
                    onFailure?.Invoke($"Response Code : {webRequest.responseCode}\n\n" + webRequest.downloadHandler.text);
            }
        }

        #endregion

        #region Proxy Url

        public void GetProxyUrl(Action<string> onSuccess, Action<string> onFailure)
        {
            CheckAuthenticationBeforeAction(() => StartCoroutine(GetProxyUrlAfterCheck(onSuccess, onFailure)), onFailure);
        }

        private IEnumerator GetProxyUrlAfterCheck(Action<string> onSuccess, Action<string> onFailure)
        {
            using UnityWebRequest webRequest = new(this.url + GET_PROXY_URL_END_POINT, UnityWebRequest.kHttpVerbGET);
            webRequest.SetRequestHeader("Content-Type", "application/json");

            webRequest.SetRequestHeader("Authorization", "Bearer " + this.token.token);

            webRequest.downloadHandler = new DownloadHandlerBuffer();

            this.currentWebRequest = webRequest;
            yield return webRequest.SendWebRequest();
            this.currentWebRequest = null;

            if (webRequest.error != null)
                onFailure?.Invoke("Error " + webRequest.responseCode + " : " + webRequest.error);
            else
            {
                if (webRequest.responseCode == 200)
                    onSuccess?.Invoke(webRequest.downloadHandler.text);
                else
                    onFailure?.Invoke($"Response Code : {webRequest.responseCode}\n\n" + webRequest.downloadHandler.text);
            }
        }

        #endregion

        #region Utility

        #region List Project

        private DateTime RandomDay(int startYear = 1996, int startMonth = 1, int startDay = 1)
        {
            DateTime start = new(startYear, startMonth, startDay);
            int d = UnityEngine.Random.Range(0, (DateTime.Today - start).Days);
            start = start.AddHours(UnityEngine.Random.Range(0, 24));
            start = start.AddMinutes(UnityEngine.Random.Range(0, 60));
            start = start.AddSeconds(UnityEngine.Random.Range(0, 60));
            start = start.AddMilliseconds(UnityEngine.Random.Range(0, 1000));
            return start.AddDays(d);
        }

        public void GetProjectList(Action<List<Project>> onSuccess, Action<string> onFailure)
        {
            CheckAuthenticationBeforeAction(() => StartCoroutine(GetProjectListAfterCheck(onSuccess, onFailure)), onFailure);
        }

        private IEnumerator GetProjectListAfterCheck(Action<List<Project>> onSuccess, Action<string> onFailure)
        {
            using UnityWebRequest webRequest = new(this.url + PROJECT_AND_SCENARIO_LIST_END_POINT, UnityWebRequest.kHttpVerbGET);
            webRequest.SetRequestHeader("Content-Type", "application/json");
            webRequest.SetRequestHeader("Accept", "application/json");

            webRequest.SetRequestHeader("Authorization", "Bearer " + this.token.token);

            webRequest.downloadHandler = new DownloadHandlerBuffer();

            this.currentWebRequest = webRequest;
            yield return webRequest.SendWebRequest();
            this.currentWebRequest = null;

            if (webRequest.error != null)
            {
                if (webRequest.responseCode == 401)
                    onFailure?.Invoke("Your account doesn't have the designer role on the factory.");
                else
                    onFailure?.Invoke("Error " + webRequest.responseCode + " : " + webRequest.error);
            }
            else
            {
                if (webRequest.responseCode == 200)
                {
                    List<Project> lst = new();

                    try
                    {
                        JSONObject response = new(webRequest.downloadHandler.text);

                        foreach (JSONObject project in response.list)
                        {
                            Project p = new("", null, DateTime.MinValue);
                            lst.Add(p);
                            if (project.HasField("projectName")) p.name = project.GetField("projectName").str;
                            if (project.HasField("projectId")) p.projectId = (int)project.GetField("projectId").i;
                            if (project.HasField("scenarios"))
                            {
                                foreach (JSONObject scenario in project.GetField("scenarios").list)
                                {
                                    Scenario s = new(p, "", null, DateTime.MinValue, DateTime.MaxValue, null);
                                    p.scenarios.Add(s);

                                    if (scenario.HasField("scenarioName")) s.name = scenario.GetField("scenarioName").str;
                                    if (scenario.HasField("scenarioId")) s.scenarioId = (int)scenario.GetField("scenarioId").i;
                                    if (scenario.HasField("loaderVersion")) s.loaderVersion = scenario.GetField("loaderVersion").str;
                                    if (scenario.HasField("versions"))
                                    {
                                        foreach (JSONObject version in scenario.GetField("versions").list)
                                        {
                                            if (version.HasField("version") && version.HasField("versionId")) s.versions.Add((version.GetField("version").str, (int)version.GetField("versionId").i));
                                            if (version.HasField("creationDate"))
                                            {
                                                DateTime date;
                                                try
                                                {
                                                    date = DateTime.Parse(version.GetField("creationDate").str);

                                                    if (date > s.lastModification)
                                                    {
                                                        s.lastModification = date;
                                                        if (version.HasField("version") && version.HasField("versionId")) s.lastVersion = (version.GetField("version").str, (int)version.GetField("versionId").i);
                                                    }

                                                    if (date < s.creationDate)
                                                        s.creationDate = date;
                                                    if (date > p.lastModification)
                                                        p.lastModification = date;
                                                }
                                                catch (Exception e)
                                                {
                                                    Console.LogError("Error while parsing token expiration from factory : \n<i>" + e.StackTrace + "</i>", LOG_SEVERITY.Medium);
                                                }
                                            }
                                        }
                                    }

                                    s.CheckLastVersion();
                                }
                            }
                        }
                    }
                    catch (Exception e)
                    {
                        Console.Log("Error when trying to fetch the list of Projects and Scenarios from the server. The file received did not match the awaited format.\n<i>" + e.StackTrace + "</i>", LOG_SEVERITY.Medium, true);
                        onFailure?.Invoke(webRequest.downloadHandler.text);

                        yield break;
                    }

                    onSuccess?.Invoke(lst);
                }
                else if (webRequest.responseCode == 204)
                    onSuccess?.Invoke(new List<Project>());
                else
                    onFailure?.Invoke($"Response Code : {webRequest.responseCode}\n\n" + webRequest.downloadHandler.text);
            }
        }

        private IEnumerator GetAddonListAfterCheck(Action<List<Addon>> onSuccess, Action<string> onFailure)
        {
            using UnityWebRequest webRequest = new(this.url + ADDON_LIST_END_POINT, UnityWebRequest.kHttpVerbGET);
            webRequest.SetRequestHeader("Content-Type", "application/json");
            webRequest.SetRequestHeader("Accept", "application/json");

            webRequest.SetRequestHeader("Authorization", "Bearer " + this.token.token);

            webRequest.downloadHandler = new DownloadHandlerBuffer();

            this.currentWebRequest = webRequest;
            yield return webRequest.SendWebRequest();
            this.currentWebRequest = null;

            if (webRequest.error != null)
                onFailure?.Invoke("Error : " + webRequest.error);
            else
            {
                if (webRequest.responseCode == 200)
                {
                    List<Addon> lst = new();

                    try
                    {
                        JSONObject response = new(webRequest.downloadHandler.text);

                        foreach (JSONObject addon in response.list)
                        {
                            Addon a = new();
                            if (addon.HasField("name"))
                                a.name = addon.GetField("name").str;
                            if (addon.HasField("addonId"))
                                a.addonId = addon.GetField("addonId").str;
                            a.versions = new List<Addon.Version>();
                            if (addon.HasField("versions"))
                                foreach (JSONObject version in addon.GetField("versions").list)
                                {
                                    Addon.Version v = new();
                                    if (version.HasField("version"))
                                        v.version = version.GetField("version").str;
                                    if (version.HasField("creationDate"))
                                        v.creationDate = version.GetField("creationDate").str;
                                    a.versions.Add(v);
                                }

                            lst.Add(a);
                        }
                    }
                    catch (Exception e)
                    {
                        Console.Log("Error when trying to fetch the list of Addons from the server. The file received did not match the awaited format.\n<i>" + e.StackTrace + "</i>", LOG_SEVERITY.Medium, true);
                        onFailure?.Invoke(webRequest.downloadHandler.text);
                    }

                    onSuccess?.Invoke(lst);
                }
                else
                    onFailure?.Invoke(webRequest.downloadHandler.text);
            }
        }

        private IEnumerator GetAddonAfterCheck(Addon.AddonMemory addon, Action<byte[]> onSuccess, Action<string> onFailure)
        {
            using UnityWebRequest webRequest = new(this.url + DOWNLOAD_ADDON_END_POINT, UnityWebRequest.kHttpVerbPOST);
            webRequest.SetRequestHeader("Content-Type", "application/json");
            webRequest.SetRequestHeader("Accept", "application/json");

            webRequest.SetRequestHeader("Authorization", "Bearer " + this.token.token);

            JSONObject jobj = new();
            jobj.AddField("Name", addon.addon.name);
            jobj.AddField("Version", addon.version.version);

            byte[] bodyRaw = System.Text.Encoding.UTF8.GetBytes(jobj.ToString());

            webRequest.uploadHandler = new UploadHandlerRaw(bodyRaw);
            webRequest.downloadHandler = new DownloadHandlerBuffer();

            this.currentWebRequest = webRequest;
            yield return webRequest.SendWebRequest();
            this.currentWebRequest = null;

            if (webRequest.error != null)
                onFailure?.Invoke("Error : " + webRequest.error);
            else
            {
                if (webRequest.responseCode == 200)
                {
                    byte[] data = webRequest.downloadHandler.data;
                    onSuccess?.Invoke(data);
                }
                else
                    onFailure?.Invoke($"[{webRequest.responseCode}] {webRequest.downloadHandler.text}");
            }
        }

        private IEnumerator GetPublicKeyAfterCheck(Action<string> onSuccess, Action<string> onFailure)
        {
            yield return null;

            using UnityWebRequest webRequest = new(this.url + GET_PUBLIC_KEY_END_POINT, UnityWebRequest.kHttpVerbPOST);

            webRequest.SetRequestHeader("Authorization", "Bearer " + this.token.token);

            webRequest.downloadHandler = new DownloadHandlerBuffer();

            this.currentWebRequest = webRequest;
            yield return webRequest.SendWebRequest();
            this.currentWebRequest = null;

            if (webRequest.error != null)
                onFailure?.Invoke($"Error {webRequest.url} {webRequest.responseCode} : " + webRequest.error);
            else
            {
                if (webRequest.responseCode == 200)
                {
                    string text = webRequest.downloadHandler.text;

                    text = System.Net.WebUtility.HtmlDecode(text);
                    text = text.Replace(@"\r\n", "");

                    JSONObject response = new(text);
                    if (response.HasField("data"))
                        onSuccess?.Invoke(response.GetField("data").str);
                    else
                        onFailure?.Invoke($"Get public do not contain data field");
                }
                else
                    onFailure?.Invoke($"[{webRequest.responseCode}] {webRequest.downloadHandler.text}");
            }
        }

        private IEnumerator GetLicenseAfterCheck(Action<string> onSuccess, Action<string> onFailure)
        {

            WWWForm form = new();
            form.AddField("deviceId", "");

            using UnityWebRequest webRequest = UnityWebRequest.Post(this.url + GET_LICENSE_END_POINT, form);
            webRequest.SetRequestHeader("Authorization", "Bearer " + this.token.token);
            webRequest.downloadHandler = new DownloadHandlerBuffer();

            StartCoroutine(DownloadProgress(webRequest));

            this.currentWebRequest = webRequest;
            yield return webRequest.SendWebRequest();
            this.currentWebRequest = null;

            if (webRequest.error != null)
                onFailure?.Invoke("Error : " + webRequest.error + " - " + webRequest.downloadHandler.text);
            else
            {
                if (webRequest.responseCode == 200)
                    onSuccess?.Invoke(webRequest.downloadHandler.text);
                else
                {
                    onFailure?.Invoke(webRequest.downloadHandler.text);
                }
            }
        }

        #endregion

        #region List Scenario

        public void GetScenarioList(Project project, Action<List<Scenario>> onSuccess, Action<string> onFailure)
        {
            CheckAuthenticationBeforeAction(() => StartCoroutine(GetScenarioListAfterCheck(project, onSuccess, onFailure)), onFailure);
        }

        public void GetAddonList(Action<List<Addon>> onSuccess, Action<string> onFailure)
        {
            CheckAuthenticationBeforeAction(() => StartCoroutine(GetAddonListAfterCheck(onSuccess, onFailure)), onFailure);
        }

        public void GetAddon(Addon.AddonMemory addon, Action<byte[]> onSuccess, Action<string> onFailure)
        {
            CheckAuthenticationBeforeAction(() => StartCoroutine(GetAddonAfterCheck(addon, onSuccess, onFailure)), onFailure);
        }

        public void GetPublicKey(Action<string> onSuccess, Action<string> onFailure)
        {
            CheckAuthenticationBeforeAction(() => StartCoroutine(GetPublicKeyAfterCheck(onSuccess, onFailure)), onFailure);
        }

        public void GetLicense(Action<string> onSuccess, Action<string> onFailure)
        {
            CheckAuthenticationBeforeAction(() => StartCoroutine(GetLicenseAfterCheck(onSuccess, onFailure)), onFailure);
        }

        private IEnumerator GetScenarioListAfterCheck(Project project, Action<List<Scenario>> onSuccess, Action<string> onFailure)
        {
            if (project == null || project.name == null)
            {
                onFailure?.Invoke("Project is Null");

                yield break;
            }

            yield return GetProjectListAfterCheck((projects) =>
            {
                foreach (Project proj in projects)
                    if (project.name.CompareTo(proj.name) == 0)
                    {
                        onSuccess?.Invoke(proj.scenarios);
                        return;
                    }

                onFailure?.Invoke("Couldn't find the project " + project.name + " in the remote server.");
            }, onFailure);
        }

        #endregion

        #region Upload Scenario

        private bool uploadingScenario = false;

        /// <summary>
        /// Json class containing the addon name
        /// </summary>
        public class RessourceServerScenarioModel
        {
            public string addonId { get; set; }
        }

        [Serializable]
        public class GetFileUploadUrlResponseModel
        {
            public string Url { get; set; }

            public List<GetFileUploadHeader> RequiredHeaders { get; set; }
        }

        [Serializable]
        public class GetFileUploadHeader
        {
            public string Name { get; set; }

            public string Value { get; set; }
        }

        /// <summary>
        /// Checks for authentication and starts the upload process
        /// </summary>
        /// <param name="project"></param>
        /// <param name="scenario"></param>
        /// <param name="version"></param>
        /// <param name="dtmFilePath">The path of the save to be uploaded</param>
        /// <param name="onSuccess"></param>
        /// <param name="onFailure"></param>
        public void UploadScenario(Project project, Scenario scenario, Version version, string dtmFilePath, Action<int, int> onSuccess, Action<string> onFailure)
        {
            CheckAuthenticationBeforeAction(() => StartCoroutine(UploadScenarioAfterCheck(project, scenario, version, dtmFilePath, onSuccess, onFailure)), onFailure);
        }

        /// <summary>
        /// Checks for authentication and starts the upload process
        /// </summary>
        /// <param name="project"></param>
        /// <param name="scenario"></param>
        /// <param name="version"></param>
        /// <param name="files">A list of files to upload</param>
        /// <param name="onSuccess"></param>
        /// <param name="onFailure"></param>
        public void UploadScenario(Project project, Scenario scenario, Version version, FileListToUpload files, Action<int, int> onSuccess, Action<string> onFailure)
        {
            CheckAuthenticationBeforeAction(() => UploadScenarioAfterCheck(project, scenario, version, files, onSuccess, onFailure), onFailure);
        }

        /// <summary>
        /// Starts the upload process
        /// </summary>
        /// <param name="project"></param>
        /// <param name="scenario"></param>
        /// <param name="version"></param>
        /// <param name="files"></param>
        /// <param name="onSuccess"></param>
        /// <param name="onFailure"></param>
        /// <returns></returns>
        private async void UploadScenarioAfterCheck(Project project, Scenario scenario, Version version, FileListToUpload files, Action<int, int> onSuccess, Action<string> onFailure)
        {
            if (project == null || scenario == null || version == null || files == null)
            {
                string str = "is Null.";
                if (version == null) str += "Version ";
                if (scenario == null) str += "Scenario ";
                if (project == null) str += "Project ";
                if (files == null) str += "FileList ";

                onFailure?.Invoke(str);

                return;
            }

            await UploadToFactory(project, scenario, version, files, onSuccess, onFailure);
        }

        /// <summary>
        /// Starts the upload process
        /// </summary>
        /// <param name="project"></param>
        /// <param name="scenario"></param>
        /// <param name="version"></param>
        /// <param name="path">The path of the save to be uploaded</param>
        /// <param name="onSuccess"></param>
        /// <param name="onFailure"></param>
        /// <returns></returns>
        private IEnumerator UploadScenarioAfterCheck(Project project, Scenario scenario, Version version, string path, Action<int, int> onSuccess, Action<string> onFailure)
        {
            if (project == null || scenario == null || version == null || path == null)
            {
                string str = "is Null.";
                if (version == null) str += "Version ";
                if (scenario == null) str += "Scenario ";
                if (project == null) str += "Project ";
                if (path == null) str += "Path ";

                onFailure?.Invoke(str);

                yield break;
            }

            TwinData data = null;
            FileListToUpload files = null;
            yield return TwinPlayer.Instance.dTMInOutCreator.GetReader().ReadLocalFile(path, (d) => data = d, onFailure);
            yield return TwinPlayer.Instance.dTMInOutCreator.GetWriter().WritePathsForFactoryNotLoaded(data, "", path, (f) => files = f, onFailure);

            UploadToFactory(project, scenario, version, files, onSuccess, onFailure);
        }

        /// <summary>
        /// Upload the necessary files to the factory and get ResourcesServerInfos
        /// </summary>
        /// <param name="project"></param>
        /// <param name="scenario"></param>
        /// <param name="version"></param>
        /// <param name="files">List of all the files to upload</param>
        /// <param name="onSuccess"></param>
        /// <param name="onFailure"></param>
        /// <returns></returns>
        public async Task UploadToFactory(Project project, Scenario scenario, Version version, FileListToUpload files, Action<int, int> onSuccess, Action<string> onFailure)
        {
            try
            {
                //creates data to send to the factory 
                WWWForm form = new();
                form.AddField("ProjectId", (int)project.projectId);
                if (scenario.scenarioId != null)
                    form.AddField("ScenarioId", (int)scenario.scenarioId);
                else
                    form.AddField("ScenarioName", scenario.name);
                form.AddField("ScenarioVersion", version.ToString());
                form.AddField("SaveVersion", files.saveVersion);
                if (files.gatesFile != null)
                    form.AddField("Gates", files.gatesFile);
                else
                    form.AddField("Gates", "");
                if (files.parametersFile != null)
                    form.AddField("Parameters", files.parametersFile);
                else
                    form.AddField("Parameters", "");
                if (files.librariesFile != null)
                    form.AddField("Libraries", files.librariesFile);
                else
                    form.AddField("Libraries", "");

                using UnityWebRequest webRequest = UnityWebRequest.Post(this.url + UPLOAD_SCENARIO_UNZIPPED_END_POINT, form);
                webRequest.SetRequestHeader("Authorization", "Bearer " + this.token);

                webRequest.downloadHandler = new DownloadHandlerBuffer();

                this.currentWebRequest = webRequest;

                webRequest.SendWebRequest();
                while (!webRequest.isDone)
                    await Task.Yield();

                this.currentWebRequest = null;

                if (webRequest.error != null)
                    onFailure?.Invoke("Error : " + webRequest.error + " " + webRequest.downloadHandler.text);
                else
                {
                    if (webRequest.responseCode == 200)
                    {
                        //receives infos from the factory to communicate with the resources server
                        ResourceServerInfos infos = UnityEngine.JsonUtility.FromJson<ResourceServerInfos>(webRequest.downloadHandler.text);
                        await UploadToResourceServer(files, infos, onSuccess, onFailure);
                    }
                    else
                        onFailure?.Invoke(webRequest.downloadHandler.text);
                }
            }
            catch (Exception ex)
            {
                onFailure?.Invoke("Error while uploading the file to the factory.\nCheck logs for more information.");
                Debug.LogError(ex);
            }
        }

        /// <summary>
        /// Sends all files to the resources server, to be redirected to the blob storage
        /// </summary>
        /// <param name="files">List of files to upload</param>
        /// <param name="url">Url of the ressources server</param>
        /// <param name="token">Token sent by the factory</param>
        /// <param name="scenarioName"></param>
        /// <param name="versionName"></param>
        /// <param name="onSuccess"></param>
        /// <param name="onFailure"></param>
        /// <returns></returns>
        public async Task UploadToResourceServer(FileListToUpload files, ResourceServerInfos infos, Action<int, int> onSuccess, Action<string> onFailure)
        {
            List<string> allFiles = new();
            allFiles.AddRange(files.resourcesPaths);
            allFiles.AddRange(files.modsPaths);
            allFiles.AddRange(files.twinPaths);

            string url = infos.resourcesServer + infos.pathFromContainerToFolder + infos.fileName;

            //creates progress variables for progress display
            Progress dtmProgress = new(1000, "Uploading DTM file");
            MultiProgress allFilesProgress = new("Uploading all project files");
            MultiProgress allModsProgress = new("Uploading mods");

            MultiProgress progress = new("Uploading scenario");
            progress.AddRange(new List<Progress> { dtmProgress, allFilesProgress, allModsProgress });
            progress.OnCompleteUpdated += (f) => { PlayAPI.OnLoadingProgress(progress.currentState, progress.progressPercent); };

            float start = Time.time;

            //send Dtm
            if (!await SendDtm(url, files, this.token.token, dtmProgress, onFailure))
            {
                progress.SetAsFailed();
                return;
            }

            url += "/";

            //uploads all the files 
            if (!await SendAllFiles(url, allFiles, files, this.token.token, allFilesProgress, onFailure))
            {
                progress.SetAsFailed();
                return;
            }

            //unzips and uploads all mod files
            if (!await SendMods(url, files, this.token.token, allModsProgress, onFailure))
            {
                progress.SetAsFailed();
                return;
            }

            Debug.Log("UPLOAD TIME " + (Time.time - start));

            progress.SetAsCompleted();
            onSuccess.Invoke(infos.scenarioId, infos.scenarioVersionId);
        }

        /// <summary>
        /// Send Dtm file
        /// </summary>
        /// <param name="url"></param>
        /// <param name="files"></param>
        /// <param name="token"></param>
        /// <param name="progress"></param>
        /// <param name="onFailure"></param>
        /// <returns></returns>
        private async Task<bool> SendDtm(string url, FileListToUpload files, string token, Progress progress, Action<string> onFailure)
        {
            string dtmUrl = url + ".dtm" + UPLOAD_FILE_END_POINT;
            return await UploadFile(dtmUrl, token, files.bytes, progress, onFailure);
        }

        /// <summary>
        /// Send all files
        /// </summary>
        /// <param name="url"></param>
        /// <param name="allFiles"></param>
        /// <param name="files"></param>
        /// <param name="token"></param>
        /// <param name="progress"></param>
        /// <param name="onFailure"></param>
        /// <returns></returns>
        private async Task<bool> SendAllFiles(string url, List<string> allFiles, FileListToUpload files, string token, MultiProgress progress, Action<string> onFailure)
        {
            List<(string f, Progress)> fileProgress = allFiles.Select((f) => (f, new Progress(1000, "Uploading " + f.Split('\\', '/').Last()))).ToList();
            progress.AddRange(fileProgress.Select((c) => c.Item2));

            foreach ((string file, Progress p) in fileProgress)
            {
                byte[] data = File.ReadAllBytes(file);
                string localPath = file[files.baseFolder.Length..].Replace('\\', '/');

                string fullUrl = url + localPath + UPLOAD_FILE_END_POINT;
                if (!await UploadFile(fullUrl, token, data, p, onFailure))
                {
                    progress.SetAsFailed();
                    return false;
                }
            }

            progress.SetAsCompleted();

            return true;
        }

        /// <summary>
        /// Send Mods
        /// </summary>
        /// <param name="url"></param>
        /// <param name="files"></param>
        /// <param name="token"></param>
        /// <param name="progress"></param>
        /// <param name="onFailure"></param>
        /// <returns></returns>
        private async Task<bool> SendMods(string url, FileListToUpload files, string token, MultiProgress progress, Action<string> onFailure)
        {
            List<(string f, MultiProgress)> modProgress = files.modsPaths.Select((f) => (f, new MultiProgress("Uploading mod " + f.Split('\\', '/').Last()))).ToList();
            progress.AddRange(modProgress.Select((c) => c.Item2));

            foreach ((string f, MultiProgress) mod in modProgress)
            {
                bool shouldSendAsIs = false;

                FileInfo info = new(mod.f);
                using FileStream modStream = info.Open(FileMode.Open);

                if (mod.f.EndsWith(".dtmod"))
                {
                    string newFileName = "";
                    using ZipArchive modArchive = new(modStream);
                    foreach (ZipArchiveEntry entry in modArchive.Entries)
                    {

                        if (entry.Name.Length >= 6 && entry.Name[^6..] == ".addon")
                        {
                            Stream entryStream = entry.Open();
                            using StreamReader fileStream = new(entryStream);
                            string s = fileStream.ReadToEnd();
                            RessourceServerScenarioModel newFileNameObj = JsonConvert.DeserializeObject<RessourceServerScenarioModel>(s);
                            newFileName = newFileNameObj.addonId;

                            break;
                        }
                    }

                    if (newFileName != "")
                    {
                        List<(ZipArchiveEntry f, Progress)> entryProgress = modArchive.Entries.Select((f) => (f, new Progress(1000, "Uploading " + f.Name.Split('\\', '/').Last()))).ToList();
                        mod.Item2.AddRange(entryProgress.Select((c) => c.Item2));

                        foreach ((ZipArchiveEntry f, Progress) secondaryEntry in entryProgress)
                        {
                            using Stream secondaryStream = secondaryEntry.f.Open();
                            if (secondaryEntry.f.Name != "" && secondaryEntry.f.FullName.Contains("data/"))
                            {
                                using StreamReader secondaryReader = new(secondaryEntry.f.Open());
                                string root = secondaryEntry.f.FullName.Replace("data/", "").Replace("//", "/");
                                root = root == "" ? "" : "/" + root;

                                using MemoryStream ms = new();
                                secondaryStream.CopyTo(ms);
                                byte[] modBytes = ms.ToArray();

                                string fullUrl = url + "/data/private/" + newFileName + root + UPLOAD_FILE_END_POINT;

                                if (!await UploadFile(fullUrl, token, modBytes, secondaryEntry.Item2, onFailure))
                                {
                                    mod.Item2.SetAsFailed();
                                    progress.SetAsFailed();

                                    return false;
                                }
                            }
                        }
                    }
                    else
                        shouldSendAsIs = true;
                }

                if (shouldSendAsIs)
                {
                    using MemoryStream ms = new();
                    modStream.CopyTo(ms);
                    byte[] modBytes = ms.ToArray();

                    WWWForm form = new();
                    form.AddBinaryData("Data", modBytes);
                    form.AddField("Token", token);

                    string localName = info.FullName[files.baseFolder.Length..].Replace("//", "/");
                    string fullUrl = url + "/data/private/" + localName + "/upload";

                    Progress p = new(1000, "Uploading " + localName);
                    mod.Item2.Add(p);

                    if (!await UploadFile(fullUrl, token, modBytes, p, onFailure))
                    {
                        mod.Item2.SetAsFailed();
                        progress.SetAsFailed();

                        return false;
                    }
                }

                mod.Item2.SetAsCompleted();
            }

            progress.SetAsCompleted();
            return true;
        }

        private async Task<bool> UploadFile(string url, string token, byte[] file, Progress progress, Action<string> onFailure)
        {
            WWWForm form = new();
            form.AddField("Token", token);

            string requestData = null;

            using (UnityWebRequest webRequest = UnityWebRequest.Post(url, form))
            {
                this.currentWebRequest = webRequest;
                UnityWebRequestAsyncOperation op = webRequest.SendWebRequest();

                while (!op.isDone)
                {
                    await Task.Yield();
                }

                this.currentWebRequest = null;

                if (webRequest.result != UnityWebRequest.Result.Success)
                {
                    UploadFileHandleError(webRequest, progress, onFailure);

                    return false;
                }

                requestData = webRequest.downloadHandler.text;
            }

            GetFileUploadUrlResponseModel uploadUrlModel = null;

            try
            {
                uploadUrlModel = JsonConvert.DeserializeObject<GetFileUploadUrlResponseModel>(requestData);
            }
            catch
            {
                progress.SetAsFailed();

                onFailure?.Invoke($"Impossible to upload file {url}, impossible to read response from server {requestData}");
            }

            uploadUrlModel.Url = uploadUrlModel.Url.Replace(" ", "%20");
            using (UnityWebRequest webRequest = UnityWebRequest.Put(uploadUrlModel.Url, file))
            {
                foreach (GetFileUploadHeader header in uploadUrlModel.RequiredHeaders)
                    webRequest.SetRequestHeader(header.Name, header.Value);

                this.currentWebRequest = webRequest;
                UnityWebRequestAsyncOperation op = webRequest.SendWebRequest();

                while (!op.isDone)
                {
                    while (progress.progress < webRequest.uploadProgress * progress.total)
                    {
                        progress.AddComplete();
                    }

                    await Task.Yield();
                }

                this.currentWebRequest = null;

                if (webRequest.result != UnityWebRequest.Result.Success)
                {
                    UploadFileHandleError(webRequest, progress, onFailure);

                    return false;
                }
            }

            return true;
        }

        private void UploadFileHandleError(UnityWebRequest webRequest, Progress progress, Action<string> onFailure)
        {
            progress.SetAsFailed();

            if (webRequest.error == REQUEST_ABORTED_ERROR)
            {
                onFailure?.Invoke("Upload cancelled.\n"
                    + "Despite the cancellation, a project has been created on the portal, so don't forget to delete it.\n" +
                    "This will be done automatically in a future version of the software.");
            }
            else
            {
                onFailure?.Invoke($"Web request error {webRequest.responseCode}. {webRequest.error}.\n {webRequest.downloadHandler.text}");
            }
        }

        #endregion

        #region Download Scenario

        private bool downloadingScenario = false;

        public void DownloadScenario(Project project, Scenario scenario, int? versionId, Action<byte[]> onSuccess, Action<string> onFailure)
        {
            CheckAuthenticationBeforeAction(() => StartCoroutine(DownloadScenarioAfterCheck(project, scenario, versionId, onSuccess, onFailure)), onFailure);
        }

        private IEnumerator DownloadScenarioAfterCheck(Project project, Scenario scenario, int? versionId, Action<byte[]> onSuccess, Action<string> onFailure)
        {
            if (project == null || project.projectId == null || scenario == null || scenario.scenarioId == null || versionId == null)
            {
                string str = "Null : ";
                if (versionId == null) str += "Version ";
                if (scenario == null) str += "Scenario ";
                if (scenario.scenarioId == null) str += "ScenarioId ";
                if (project == null) str += "Project ";
                if (project.projectId == null) str += "Project ";

                onFailure?.Invoke(str);

                yield break;
            }

            using UnityWebRequest webRequest = new(this.url + DOWNLOAD_SCENARIO_END_POINT, UnityWebRequest.kHttpVerbPOST);
            webRequest.SetRequestHeader("Content-Type", "application/json");
            webRequest.SetRequestHeader("Accept", "*/*");

            webRequest.SetRequestHeader("Authorization", "Bearer " + this.token.token);

            JSONObject jobj = new();
            jobj.AddField("ProjectId", (int)project.projectId);
            jobj.AddField("ScenarioId", (int)scenario.scenarioId);
            jobj.AddField("ScenarioVersionId", (int)versionId);

            byte[] bodyRaw = System.Text.Encoding.UTF8.GetBytes(jobj.ToString());

            webRequest.uploadHandler = new UploadHandlerRaw(bodyRaw);
            webRequest.downloadHandler = new DownloadHandlerBuffer();

            this.downloadingScenario = true;

            StartCoroutine(DownloadProgress(webRequest));

            this.currentWebRequest = webRequest;
            yield return webRequest.SendWebRequest();
            this.currentWebRequest = null;

            this.downloadingScenario = false;

            if (webRequest.error != null)
                onFailure?.Invoke("Error : " + webRequest.error + " - " + webRequest.downloadHandler.text);
            else
            {
                if (webRequest.responseCode == 200)
                    onSuccess?.Invoke(webRequest.downloadHandler.data);
                else
                    onFailure?.Invoke(webRequest.downloadHandler.text);
            }
        }

        private IEnumerator DownloadProgress(UnityWebRequest webRequest)
        {
            while (this.downloadingScenario)
            {
                if (webRequest.downloadedBytes == 0)
                    PlayAPI.OnLoadingProgress("Waiting for server response to download the scenario.", -1);
                else
                    PlayAPI.OnLoadingProgress("Downloading Scenario (" + (webRequest.downloadedBytes / 1000000f).ToString("0.#") + " Mb)", webRequest.downloadProgress * 100);

                yield return new WaitForSeconds(TwinPlayer.timeStuckOnCoroutine);
            }
        }

        #endregion

        #region Get Infos

        public FactoryAccountInformations GetAccountInformations()
        {
            if (IsConnected())
                return new FactoryAccountInformations(this.id, this.username, this.email, this.token.token, this.token.expirationDate.ToString());
            else
            {
                string oldName = PlayerPrefs.GetString(LAST_USER_NAME_KEY);
                return new FactoryAccountInformations("", oldName, "", "", "");
            }
        }

        #endregion

        #region Connection related

        public void Disconnect()
        {
            StopAllCoroutines();

            this.waitingForLogin = null;
            this.waitingForLoginFail = null;
            this.coroutineRefreshTokenLaunched = false;

            this.url = "";
            this.id = "";
            this.username = "";
            this.email = "";
            this.token = null;
        }

        #endregion

        #region Web Request

        public void CancelLoading()
        {
            this.currentWebRequest?.Abort();
        }

        #endregion

        #region Remote Graph

        public void GetRemoteGraphList(Action<List<RemoteGraphDescription>> onSuccess, Action<string> onFailure)
        {
            CheckAuthenticationBeforeAction(() => StartCoroutine(GetRemoteGraphListAfterCheck(onSuccess, onFailure)), onFailure);
        }

        private IEnumerator GetRemoteGraphListAfterCheck(Action<List<RemoteGraphDescription>> onSuccess, Action<string> onFailure)
        {

            using UnityWebRequest webRequest = UnityWebRequest.Get(this.url + GET_REMOTE_GRAPHS);
            webRequest.SetRequestHeader("Content-Type", "application/json");
            webRequest.SetRequestHeader("Accept", "application/json");

            webRequest.SetRequestHeader("Authorization", "Bearer " + this.token.token);

            UnityWebRequestAsyncOperation op = webRequest.SendWebRequest();

            while (!op.isDone)
                yield return null;

            try
            {
                onSuccess?.Invoke(ConvertGraphBlobsToRemoteGraphDescriptions(webRequest.downloadHandler.text));
            }
            catch (Exception ex)
            {
                Debug.LogException(ex);
                onFailure?.Invoke("Error while parsing remote graph list: " + ex.Message);
            }
        }

        private List<RemoteGraphDescription> ConvertGraphBlobsToRemoteGraphDescriptions(string data)
        {
            List<GraphBlob> graphs = JsonConvert.DeserializeObject<List<GraphBlob>>(data);
            List<RemoteGraphDescription> remoteGraphs = new();

            foreach (GraphBlob graph in graphs.Where(g => g.State == GraphState.Enabled && g.Type == GraphType.Remote))
            {
                try
                {
                    remoteGraphs.Add(ConvertGraphBlobToRemoteGraphDescription(graph));
                }
                catch (Exception ex)
                {
                    Debug.LogException(ex);
                    Debug.LogError($"Impossible to deserialize graph {graph.Name}");
                }
            }

            return remoteGraphs;
        }

        private RemoteGraphDescription ConvertGraphBlobToRemoteGraphDescription(GraphBlob graph)
        {
            RemoteGraphInputAndOutputDescriptions ios = JsonConvert.DeserializeObject<RemoteGraphInputAndOutputDescriptions>(graph.InputsOutputsDescription);

            RemoteGraphDescription remoteGraph = new()
            {
                id = graph.GraphId,
                name = graph.Name,
                inputs = ios.inputs,
                outputs = ios.outputs,
            };

            return remoteGraph;
        }

        private const string UPLOAD_REMOTE_GRAPH_FORM_NAME = "Name";
        private const string UPLOAD_REMOTE_GRAPH_FORM_VERSION = "Version";
        private const string UPLOAD_REMOTE_GRAPH_FORM_DESCRIPTION = "Description";
        private const string UPLOAD_REMOTE_GRAPH_FORM_API_VERSION = "ApiVersion";
        private const string UPLOAD_REMOTE_GRAPH_FORM_STATE = "State";
        private const string UPLOAD_REMOTE_GRAPH_FORM_TYPE = "Type";
        private const string UPLOAD_REMOTE_GRAPH_FORM_INPUT_OUTPUT = "InputsOutputsDescription";
        private const string UPLOAD_REMOTE_GRAPH_FORM_FILE = "GraphFile";
        private const string UPDATE_REMOTE_GRAPH_FORM_ID = "GraphId";

        public async Task UploadGraph(string filePath, Graph graph)
        {
            if (!File.Exists(filePath))
            {
                Console.LogError($"Impossible to upload remote graph, not file found {filePath}", LOG_SEVERITY.High);
                return;
            }

            if (graph == null)
            {
                Console.LogError($"Impossible to upload remote graph, not graph provided", LOG_SEVERITY.High);
                return;
            }

            GraphType type = GraphType.Default;

            if (graph.Type != Graph.DEFAULT_GRAPH_TYPE)
            {
                if (Enum.TryParse(graph.Type, out GraphType res))
                {
                    type = res;
                }
            }

            WWWForm form = new();
            form.AddField(UPLOAD_REMOTE_GRAPH_FORM_NAME, graph.Name);
            form.AddField(UPLOAD_REMOTE_GRAPH_FORM_DESCRIPTION, "---");
            form.AddField(UPLOAD_REMOTE_GRAPH_FORM_VERSION, "0.0.1");
            form.AddField(UPLOAD_REMOTE_GRAPH_FORM_API_VERSION, Intraverse.GraphEditor.Common.GraphEditorVersion.Version);
            form.AddField(UPLOAD_REMOTE_GRAPH_FORM_STATE, (int)GraphState.Enabled);
            form.AddField(UPLOAD_REMOTE_GRAPH_FORM_TYPE, (int)type);
            form.AddField(UPLOAD_REMOTE_GRAPH_FORM_INPUT_OUTPUT, JsonConvert.SerializeObject(GetIOGraphDescription(graph)));
            form.AddBinaryData(UPLOAD_REMOTE_GRAPH_FORM_FILE, File.ReadAllBytes(filePath));

            string url = this.url + UPLOAD_REMOTE_GRAPH;

            if (!string.IsNullOrEmpty(graph.Data))
            {
                form.AddField(UPDATE_REMOTE_GRAPH_FORM_ID, graph.Data);
                url = this.url + UPDATE_REMOTE_GRAPH;
            }

            using UnityWebRequest request = UnityWebRequest.Post(url, form);
            request.SetRequestHeader("Authorization", "Bearer " + this.token.token);

            UnityWebRequestAsyncOperation op = request.SendWebRequest();

            while (!op.isDone)
                await UMI3DAsyncManager.Yield();

            if (request.result != UnityWebRequest.Result.Success)
            {
                Console.LogError($"Error while uploading remote graph: {request.error} - {request.downloadHandler.text}", LOG_SEVERITY.High);
            }
            else
            {
                graph.Data = request.downloadHandler.text;
            }
        }

        private RemoteGraphInputAndOutputDescriptions GetIOGraphDescription(Graph graph)
        {
            RemoteGraphInputAndOutputDescriptions ios = new();
            foreach (GraphVariable variable in graph.Variables)
            {
                if (Type.GetType(variable.Type) == typeof(TriggerType))
                {
                    continue;
                }

                if (variable.GraphVariableType == GraphEditor.Common.Interface.GraphVariableType.Input)
                {
                    ios.inputs.Add(new RemoteVariableDescription { id = variable.Id, name = variable.Name, type = variable.Type });
                }
                else if (variable.GraphVariableType == GraphEditor.Common.Interface.GraphVariableType.Output)
                {
                    ios.outputs.Add(new RemoteVariableDescription { id = variable.Id, name = variable.Name, type = variable.Type });
                }
            }

            return ios;
        }

        private class GraphBlob
        {
            public string GraphId { get; set; }

            public string Name { get; set; }

            public int? OrganizationId { get; set; }

            public string BlobPath { get; set; }

            public string Description { get; set; }

            public string InputsOutputsDescription { get; set; }

            [JsonConverter(typeof(StringEnumConverter))]
            public GraphState State { get; set; }

            [JsonConverter(typeof(StringEnumConverter))]
            public GraphType Type { get; set; }

            public override string ToString() => $"[Graph {this.Name} | Id : {this.GraphId}\nOrganization : {this.OrganizationId},\nPath : {this.BlobPath},\nDescription {this.Description},\nIO : {this.InputsOutputsDescription},\nState : {this.State},\nType : {this.Type}\n]";
        }

        private class CreateGraphApiModel
        {
            public string GraphFile { get; set; }

            public string InputsOutputsDescription { get; set; }

            public string Name { get; set; }

            public string Version { get; set; }

            public string ApiVersion { get; set; }

            public GraphState State { get; set; }

            public GraphType Type { get; set; }
        }

        private enum GraphState
        {
            Enabled, Disabled
        }

        private enum GraphType
        {
            Default, Remote, Agent
        }

        #endregion Remote graph

        #endregion
    }
}

public struct FactoryAccountInformations
{
    public string id;
    public string username;
    public string email;
    public string token;
    public string tokenExpirationDate;

    public FactoryAccountInformations(string id, string username, string email, string token, string tokenExpirationDate)
    {
        this.id = id;
        this.username = username;
        this.email = email;
        this.token = token;
        this.tokenExpirationDate = tokenExpirationDate;
    }
}
