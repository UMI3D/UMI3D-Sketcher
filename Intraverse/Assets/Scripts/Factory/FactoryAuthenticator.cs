using DigitalTwinMaker.PopUp;
using Dreamtime.Security;
using Gfi.Utils.Json;
using Newtonsoft.Json;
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

namespace DigitalTwinMaker.Factory
{
    public class FactoryAuthenticator : MonoBehaviour
    {
        private static readonly string RegisterEndPoint = "";
        private static readonly string AuthenticateEndPoint = "";
        private static readonly string RefreshTokenEndPoint = "";
        private static readonly string ProjectAndScenarioListEndPoint = "";
        private static readonly string UploadScenarioEndPoint = "";
        private static readonly string UploadScenarioUnzippedEndPoint = "";
        private static readonly string DownloadScenarioEndPoint = "";
        private static readonly string AddonListEndPoint = "";
        private static readonly string DownloadAddonEndPoint = "";
        private static readonly string GetPublicKeyEndPoint = "";
        private static readonly string GetLicenseEndPoint = "";
        private static readonly string GetMumbleUrlsEndPoint = "";
        private static readonly string GetServiceTokenEndPoint = "";
        private static readonly string GetProxyUrlEndPoint = "";

        public static readonly string DefaultUrlName = "Empty Url";
        public static readonly string DefaultUrl = "";

        private const string lastUserNameKey = "lastUserNameKey";
        private const string lastloginKey = "factoryLoginKey";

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

            var form = new WWWForm();

            form.AddField("email", email ?? "");
            form.AddField("username", username ?? "");
            form.AddField("password", password ?? "");

            using var webRequest = UnityWebRequest.Post(url + RegisterEndPoint, form);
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
            {
                failureCallback.Invoke(null);
            }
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
                    this.username = PlayerPrefs.GetString(lastUserNameKey, null);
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
                PlayerPrefs.SetString(lastUserNameKey, this.username);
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

            //            using var webRequest = UnityWebRequest.Post(url + AuthenticateEndPoint, form);
            //            webRequest.SetRequestHeader("Accept", "application/json");

            //            webRequest.downloadHandler = new DownloadHandlerBuffer();

            //            this.currentWebRequest = webRequest;
            //            yield return webRequest.SendWebRequest();
            //            this.currentWebRequest = null;

            //            if (webRequest.error != null)
            //                failureCallback?.Invoke();
            //            else
            //            {
            //                if (webRequest.responseCode == 200)
            //                {

            //                    bool waitForSetToken = false;
            //                    try
            //                    {
            //                        var response = new JSONObject(webRequest.downloadHandler.text);

            //                        if (response.HasField("id")) this.id = response.GetField("id").str;
            //                        if (response.HasField("username"))
            //                        {
            //                            this.username = response.GetField("username").str;
            //                            PlayerPrefs.SetString(lastUserNameKey, this.username);
            //                            PlayerPrefs.Save();
            //                        }

            //                        if (response.HasField("email"))
            //                        {
            //                            this.email = response.GetField("email").str;
            //                            PlayerPrefs.SetString(lastloginKey, this.email);
            //                            PlayerPrefs.Save();
            //                        }


            //                        string token = null;
            //                        DateTime tokenExpiration = DateTime.UtcNow;

            //                        if (response.HasField("token")) token = response.GetField("token").str;
            //#if UNITY_EDITOR
            //                        Debug.Log("Factory Token : " + token);
            //#endif
            //                        if (response.HasField("tokenExpirationDate"))
            //                        {
            //                            string tokenExpirationDate = response.GetField("tokenExpirationDate").str;

            //                            try
            //                            {
            //                                tokenExpiration = DateTime.Parse(tokenExpirationDate);
            //                            }
            //                            catch (Exception e)
            //                            {
            //                                Console.LogError("Error while parsing token expiration from factory : \n<i>" + e.StackTrace + "</i>", LOG_SEVERITY.Medium);
            //                                tokenExpiration = DateTime.Now.AddMinutes(30);
            //                            }
            //                        }

            //                        if (token != null)
            //                        {
            //                            waitForSetToken = true;
            //                            this.token = new(this.url, token, this.username, tokenExpiration);
            //                            SetToken(() => waitForSetToken = false);

            //                        }



            //                    }
            //                    catch (Exception e)
            //                    {
            //                        Console.Log("Error while trying to authenticate to the factory. The file received did not match the awaited format.\n<i>" + e.StackTrace + "</i>", LOG_SEVERITY.Medium, true);
            //                        failureCallback?.Invoke();
            //                    }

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
            //}
            //else
            //{
            //    failureCallback?.Invoke();
            //}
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
            {
                yield return new WaitForSecondsRealtime(seconds);
            }

            using (var webRequest = new UnityWebRequest(this.url + RefreshTokenEndPoint, UnityWebRequest.kHttpVerbGET))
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
                            var response = new JSONObject(webRequest.downloadHandler.text);

                            if (response.HasField("id")) this.id = response.GetField("id").str;
                            if (response.HasField("username"))
                            {
                                this.username = response.GetField("username").str;
                                PlayerPrefs.SetString(lastUserNameKey, this.username);
                                PlayerPrefs.Save();
                            }

                            if (response.HasField("email"))
                            {
                                this.email = response.GetField("email").str;
                                PlayerPrefs.SetString(lastloginKey, this.email);
                                PlayerPrefs.Save();
                            }

                            string token = null;
                            DateTime tokenExpiration = DateTime.UtcNow;
                            if (response.HasField("token")) token = response.GetField("token").str;



#if UNITY_EDITOR
                            Debug.Log("Renewed Factory Token : " + token);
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
            return this.token != null && (((float)this.token.expirationDate.Subtract(DateTime.Now).TotalSeconds - 3) > 0) && this.token.isValid;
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
            using var webRequest = new UnityWebRequest(this.url + GetMumbleUrlsEndPoint, UnityWebRequest.kHttpVerbGET);
            webRequest.SetRequestHeader("Content-Type", "application/json");
            webRequest.SetRequestHeader("Accept", "application/json");

            webRequest.SetRequestHeader("Authorization", "Bearer " + this.token.token);

            webRequest.downloadHandler = new DownloadHandlerBuffer();

            this.currentWebRequest = webRequest;
            yield return webRequest.SendWebRequest();
            this.currentWebRequest = null;

            if (webRequest.error != null)
            {
                onFailure?.Invoke("Error " + webRequest.responseCode + " : " + webRequest.error);
            }
            else
            {
                if (webRequest.responseCode == 200)
                {
                    var response = new JSONObject(webRequest.downloadHandler.text);

                    string mumbleApiUrl = string.Empty;
                    string mumbleCommUrl = string.Empty;

                    if (response.HasField("mumbleApiUrl")) mumbleApiUrl = response.GetField("mumbleApiUrl").str;
                    if (response.HasField("mumbleCommUrl")) mumbleCommUrl = response.GetField("mumbleCommUrl").str;

#if UNITY_EDITOR
                    UnityEngine.Debug.Log($"api:{mumbleApiUrl} com:{mumbleCommUrl}");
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
            using var webRequest = new UnityWebRequest(this.url + GetServiceTokenEndPoint, UnityWebRequest.kHttpVerbGET);
            webRequest.SetRequestHeader("Content-Type", "application/json");

            webRequest.SetRequestHeader("Authorization", "Bearer " + this.token.token);

            webRequest.downloadHandler = new DownloadHandlerBuffer();

            this.currentWebRequest = webRequest;
            yield return webRequest.SendWebRequest();
            this.currentWebRequest = null;

            if (webRequest.error != null)
            {
                onFailure?.Invoke("Error " + webRequest.responseCode + " : " + webRequest.error);
            }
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
            using var webRequest = new UnityWebRequest(this.url + GetProxyUrlEndPoint, UnityWebRequest.kHttpVerbGET);
            webRequest.SetRequestHeader("Content-Type", "application/json");

            webRequest.SetRequestHeader("Authorization", "Bearer " + this.token.token);

            webRequest.downloadHandler = new DownloadHandlerBuffer();

            this.currentWebRequest = webRequest;
            yield return webRequest.SendWebRequest();
            this.currentWebRequest = null;

            if (webRequest.error != null)
            {
                onFailure?.Invoke("Error " + webRequest.responseCode + " : " + webRequest.error);
            }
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
            var start = new DateTime(startYear, startMonth, startDay);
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
            using var webRequest = new UnityWebRequest(this.url + ProjectAndScenarioListEndPoint, UnityWebRequest.kHttpVerbGET);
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
                    var lst = new List<Project>();

                    try
                    {
                        var response = new JSONObject(webRequest.downloadHandler.text);

                        foreach (JSONObject project in response.list)
                        {
                            var p = new Project("", null, DateTime.MinValue);
                            lst.Add(p);
                            if (project.HasField("projectName")) p.name = project.GetField("projectName").str;
                            if (project.HasField("projectId")) p.projectId = (int)project.GetField("projectId").i;
                            if (project.HasField("scenarios"))
                            {
                                foreach (JSONObject scenario in project.GetField("scenarios").list)
                                {
                                    var s = new Scenario(p, "", null, DateTime.MinValue, DateTime.MaxValue, null);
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
            using var webRequest = new UnityWebRequest(this.url + AddonListEndPoint, UnityWebRequest.kHttpVerbGET);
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
                    var lst = new List<Addon>();

                    try
                    {
                        var response = new JSONObject(webRequest.downloadHandler.text);

                        foreach (JSONObject addon in response.list)
                        {
                            var a = new Addon();
                            if (addon.HasField("name"))
                                a.name = addon.GetField("name").str;
                            a.versions = new List<Addon.Version>();
                            if (addon.HasField("versions"))
                                foreach (JSONObject version in addon.GetField("versions").list)
                                {
                                    var v = new Addon.Version();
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
            using var webRequest = new UnityWebRequest(this.url + DownloadAddonEndPoint, UnityWebRequest.kHttpVerbPOST);
            webRequest.SetRequestHeader("Content-Type", "application/json");
            webRequest.SetRequestHeader("Accept", "application/json");

            webRequest.SetRequestHeader("Authorization", "Bearer " + this.token.token);

            var jobj = new JSONObject();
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

            using var webRequest = new UnityWebRequest(this.url + GetPublicKeyEndPoint, UnityWebRequest.kHttpVerbPOST);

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

                    var response = new JSONObject(text);
                    if (response.HasField("data"))
                    {
                        onSuccess?.Invoke(response.GetField("data").str);
                    }
                    else
                        onFailure?.Invoke($"Get public do not contain data field");
                }
                else
                    onFailure?.Invoke($"[{webRequest.responseCode}] {webRequest.downloadHandler.text}");
            }
        }

        private IEnumerator GetLicenseAfterCheck(Action<string> onSuccess, Action<string> onFailure)
        {

            var form = new WWWForm();
            form.AddField("deviceId", "");

            using var webRequest = UnityWebRequest.Post(this.url + GetLicenseEndPoint, form);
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
                {
                    onSuccess?.Invoke(webRequest.downloadHandler.text);
                }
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

            yield return GetProjectListAfterCheck((List<Project> projects) =>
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
        /// Set of infos necessary to communicate with the ressources server and 
        /// </summary>
        public class ResourceServerInfos
        {
            public string resourcesServer;
            public string pathFromContainerToFolder;
            public string fileName;
            public int projectId;
            public int ScenarioId;
            public int ScenarioVersionId;
            public string token;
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
                var form = new WWWForm();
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

                using var webRequest = UnityWebRequest.Post(this.url + UploadScenarioUnzippedEndPoint, form);
                webRequest.SetRequestHeader("Authorization", "Bearer " + this.token);

                webRequest.downloadHandler = new DownloadHandlerBuffer();

                this.currentWebRequest = webRequest;

                webRequest.SendWebRequest();
                while (!webRequest.isDone)
                    await Task.Yield();

                this.currentWebRequest = null;

                if (webRequest.error != null)
                {
                    onFailure?.Invoke("Error : " + webRequest.error + " " + webRequest.downloadHandler.text);
                }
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
        /// Json class containing the addon name
        /// </summary>
        public class RessourceServerScenarioModel
        {
            public string addonId { get; set; }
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
            bool globalSuccess = true;

            var allFiles = new List<string>();
            allFiles.AddRange(files.resourcesPaths);
            allFiles.AddRange(files.modsPaths);
            allFiles.AddRange(files.twinPaths);

            string url = infos.resourcesServer + infos.pathFromContainerToFolder + infos.fileName;

            //creates progress variables for progress display
            var dtmProgress = new Progress(1000, "Uploading DTM file");
            var allFilesProgress = new MultiProgress("Uploading all project files");
            var allModsProgress = new MultiProgress("Uploading mods");

            var progress = new MultiProgress("Uploading scenario");
            progress.AddRange(new List<Progress> { dtmProgress, allFilesProgress, allModsProgress });
            progress.OnCompleteUpdated += (f) => { PlayAPI.OnLoadingProgress(progress.currentState, progress.progressPercent); };

            //send Dtm
            globalSuccess &= await SendDtm(url, files, this.token.token, dtmProgress, onFailure);

            url += "/";

            //uploads all the files 
            globalSuccess &= await SendAllFiles(url, allFiles, files, this.token.token, allFilesProgress, onFailure);

            //unzips and uploads all mod files
            globalSuccess &= await SendMods(url, files, this.token.token, allModsProgress, onFailure);

            progress.SetAsCompleted();

            if (globalSuccess)
                onSuccess.Invoke(infos.ScenarioId, infos.ScenarioVersionId);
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
            string dtmUrl = url + ".dtm/upload";

            var form = new WWWForm();
            form.AddBinaryData("Data", files.bytes);
            form.AddField("Token", token);

            return await Post(dtmUrl, form, progress, onFailure);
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
            bool globalSuccess = true;
            var fileProgress = allFiles.Select((f) => (f, new Progress(1000, "Uploading " + f.Split('\\', '/').Last()))).ToList();
            progress.AddRange(fileProgress.Select((c) => c.Item2));
            foreach ((string f, Progress) file in fileProgress)
            {
                byte[] data = File.ReadAllBytes(file.Item1);
                string localPath = file.Item1.Substring(files.baseFolder.Length).Replace('\\', '/');

                string fullUrl = url + localPath + "/upload";

                var form = new WWWForm();
                form.AddBinaryData("Data", data);
                form.AddField("Token", token);

                globalSuccess &= await Post(fullUrl, form, file.Item2, onFailure);
            }

            progress.SetAsCompleted();
            return globalSuccess;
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
            bool globalSuccess = true;
            var modProgress = files.modsPaths.Select((f) => (f, new MultiProgress("Uploading mod " + f.Split('\\', '/').Last()))).ToList();
            progress.AddRange(modProgress.Select((c) => c.Item2));
            foreach ((string f, MultiProgress) mod in modProgress)
            {
                bool shouldSendAsIs = false;

                var info = new FileInfo(mod.Item1);
                FileStream modStream = info.Open(FileMode.Open);

                if (mod.f.EndsWith(".dtmod"))
                {
                    string newFileName = "";
                    using var modArchive = new ZipArchive(modStream);
                    foreach (ZipArchiveEntry entry in modArchive.Entries)
                    {

                        if (entry.Name.Length >= 6 && entry.Name.Substring(entry.Name.Length - 6) == ".addon")
                        {
                            Stream entryStream = entry.Open();
                            using var fileStream = new StreamReader(entryStream);
                            string s = fileStream.ReadToEnd();
                            RessourceServerScenarioModel newFileNameObj = JsonConvert.DeserializeObject<RessourceServerScenarioModel>(s);
                            newFileName = newFileNameObj.addonId;

                            break;
                        }
                    }

                    if (newFileName != "")
                    {
                        var entryProgress = modArchive.Entries.Select((f) => (f, new Progress(1000, "Uploading " + f.Name.Split('\\', '/').Last()))).ToList();
                        mod.Item2.AddRange(entryProgress.Select((c) => c.Item2));

                        foreach ((ZipArchiveEntry f, Progress) secondaryEntry in entryProgress)
                        {
                            Stream secondaryStream = secondaryEntry.Item1.Open();
                            if (secondaryEntry.Item1.Name != "" && secondaryEntry.Item1.FullName.Contains("data/"))
                            {
                                using var secondaryReader = new StreamReader(secondaryEntry.Item1.Open());
                                string root = secondaryEntry.Item1.FullName.Replace("data/", "").Replace("//", "/");
                                root = root == "" ? "" : "/" + root;

                                var ms = new MemoryStream();
                                secondaryStream.CopyTo(ms);
                                byte[] modBytes = ms.ToArray();

                                var form = new WWWForm();
                                form.AddBinaryData("Data", modBytes);
                                form.AddField("Token", token);

                                string fullUrl = url + "/data/private/" + newFileName + root + "/upload";

                                globalSuccess &= await Post(fullUrl, form, secondaryEntry.Item2, onFailure);
                            }
                        }
                    }
                    else
                        shouldSendAsIs = true;
                }

                if (shouldSendAsIs)
                {
                    var ms = new MemoryStream();
                    modStream.CopyTo(ms);
                    byte[] modBytes = ms.ToArray();

                    var form = new WWWForm();
                    form.AddBinaryData("Data", modBytes);
                    form.AddField("Token", token);

                    string localName = info.FullName.Substring(files.baseFolder.Length).Replace("//", "/");
                    string fullUrl = url + "/data/private/" + localName + "/upload";

                    var p = new Progress(1000, "Uploading " + localName);
                    mod.Item2.Add(p);

                    globalSuccess &= await Post(fullUrl, form, p, onFailure);
                }

                mod.Item2.SetAsCompleted();
            }

            progress.SetAsCompleted();
            return globalSuccess;
        }

        /// <summary>
        /// Send a form to a url and update progress to upload progress.
        /// </summary>
        /// <param name="url"></param>
        /// <param name="form"></param>
        /// <param name="progress"></param>
        /// <param name="onFailure"></param>
        /// <returns></returns>
        private async Task<bool> Post(string url, WWWForm form, Progress progress, Action<string> onFailure)
        {
            using var webRequest = UnityWebRequest.Post(url, form);
            webRequest.downloadHandler = new DownloadHandlerBuffer();

            webRequest.SendWebRequest();
            while (!webRequest.isDone)
            {
                while (progress.progress < webRequest.uploadProgress * progress.total)
                {
                    progress.AddComplete();
                }

                await Task.Yield();
            }

            if (webRequest.responseCode == 200)
            {
                await Task.Yield();
                progress.SetAsCompleted();
                return true;
            }
            else
            {
                progress.SetAsFailed();
                if (webRequest.error != null)
                    Debug.Log("Error : " + webRequest.error + " " + webRequest.downloadHandler.text);
                onFailure?.Invoke(webRequest.downloadHandler.text);
                return false;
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

            using var webRequest = new UnityWebRequest(this.url + DownloadScenarioEndPoint, UnityWebRequest.kHttpVerbPOST);
            webRequest.SetRequestHeader("Content-Type", "application/json");
            webRequest.SetRequestHeader("Accept", "*/*");

            webRequest.SetRequestHeader("Authorization", "Bearer " + this.token.token);

            var jobj = new JSONObject();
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
                {
                    onSuccess?.Invoke(webRequest.downloadHandler.data);
                }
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
                    PlayAPI.OnLoadingProgress("Downloading Scenario (" + ((float)webRequest.downloadedBytes / 1000000f).ToString("0.#") + " Mb)", webRequest.downloadProgress * 100);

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
                string oldName = PlayerPrefs.GetString(lastUserNameKey);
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