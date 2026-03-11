/*
Copyright 2019 - 2021 Inetum

Licensed under the Apache License, Version 2.0 (the "License");
you may not use this file except in compliance with the License.
You may obtain a copy of the License at

    http://www.apache.org/licenses/LICENSE-2.0

Unless required by applicable law or agreed to in writing, software
distributed under the License is distributed on an "AS IS" BASIS,
WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
See the License for the specific language governing permissions and
limitations under the License.
*/

using BeardedManStudios.Forge.Networking.Unity;
using DigitalTwinMaker;
using Gfi.Utils.Json;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using umi3d.common;
using umi3d.common.collaboration.dto.networking;
using umi3d.common.collaboration.dto.signaling;
using umi3d.edk;
using umi3d.edk.collaboration;
using umi3d.worldController;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Networking;
using WebSocketSharp.Net;
using WebSocketSharp.Server;

[CreateAssetMenu(fileName = "DTMWorldController", menuName = "UMI3D/DTM World Controller")]
public class DTMWorldController : StandAloneWorldControler
{
    #region Fields

    private const string REGISTER_END_POINT = "/register";
    private const string NOTIFY_USER_JOIN_END_POINT = "/notifyUserJoin";
    private const string NOTIFY_USER_LEAVE_END_POINT = "/notifyUserLeave";
    private const string NOTIFY_USER_JOIN_RESOURCES_SERVER_END_POINT = "/register";
    private const string NOTIFY_USER_LEAVE_RESOURCES_SERVER_END_POINT = "/unregister";
    private const string SET_AVATAR_END_POINT = "/setAvatar";
    private const string INVITE_USER_END_POINT = "/inviteUser";
    private const string SCORE_USER_END_POINT = "/scoreUser";
    private const string SEND_MAIL_END_POINT = "/sendMailV2";
    private const int NB_SEND_MAIL_TRIES = 3;
    private const string GET_USER_TOKEN = "/getUserJwtToken";

    /// <summary>
    /// State if the worldController is local or not. This value can not be updated if the worldcontroller is running.
    /// </summary>
    private static bool _local;
    public static bool local { get => _local; set { if (!running) _local = value; } }

    private static string _pin;
    public static string pin
    {
        get => _pin; set
        {
            _pin = value;
            OnPinUpdated.Invoke();
        }
    }

    private static string virtualPlaceInstanceGuid = null;
    public static string VirtualPlaceInstanceGuid
    {
        get => virtualPlaceInstanceGuid;
        set => virtualPlaceInstanceGuid = value;
    }

    private static int organizationId = -1;
    public static int OrganizationId
    {
        get => organizationId;
        set => organizationId = value;
    }

    public static int WorldId { get; set; } = -1;

    public static string worldControllerURL = null;

    private static bool running = false;

    public static UnityEvent OnPinUpdated = new();

    private static List<Action<Transaction>> beforeCallback = new();
    private static List<Action<Transaction>> afterCallback = new();

    #endregion

    #region Utils
    protected async Task OnUserRequestError(UnityWebRequest webRequest, UMI3DCollaborationAbstractUser user, int tries, Func<UMI3DCollaborationAbstractUser, int, Task> method)
    {
        if (webRequest.responseCode != 500)
        {
            await Task.Delay(1000);

            if (tries < 2)
                await method(user, ++tries);
        }
    }
    #endregion

    #region Setup & Stop

    public override void Setup()
    {
        if (local)
        {
            this.IAM = new WorldControllerIAM(UMI3DCollaborationServer.Instance);

            base.Setup();
        }
        else
        {
            if (UMI3DCollaborationServer.Exists)
                UMI3DCollaborationServer.Instance.OnUserRegistered.AddListener(OnUserRegistered);

            this.ip = UMI3DServer.GetHttpUrl();
        }

        UMI3DCollaborationServer.HttpServer.AddRoot(new WorldControllerHttp());

        running = true;
    }

    public override async void SetupAfterServerStart()
    {
        if (local)
            base.SetupAfterServerStart();

        else
        {
            await Register();
        }
    }

    public override void Stop()
    {
        base.Stop();

        if (UMI3DCollaborationServer.Exists)
            UMI3DCollaborationServer.Instance.OnUserRegistered.RemoveListener(OnUserRegistered);

        running = false;
    }

    #endregion

    #region Local Only

    public override async Task<UMI3DDto> Connect(ConnectionDto connectionDto)
    {
        if (local)
            return await base.Connect(connectionDto);
        throw new NotImplementedException();
    }

    public override async Task<PrivateIdentityDto> RenewCredential(PrivateIdentityDto identityDto)
    {
        if (local)
            return await base.RenewCredential(identityDto);
        throw new NotImplementedException();
    }

    #endregion

    #region Register

    private async Task Register(int tries = 0)
    {
        if (local || string.IsNullOrEmpty(virtualPlaceInstanceGuid))
            return;

        using (var webRequest = new UnityWebRequest(worldControllerURL + REGISTER_END_POINT, UnityWebRequest.kHttpVerbPOST))
        {
            webRequest.SetRequestHeader("Content-Type", "application/json");

            //webRequest.SetRequestHeader("Authorization", "Bearer " + token);

            var jobj = new JSONObject();
            EnvironmentConnectionDto serverDto = UMI3DServer.Instance.ToDto();

            jobj.AddField("VirtualPlaceInstanceGuid", virtualPlaceInstanceGuid);
            jobj.AddField("ForgeConnectionDto", serverDto.ToJson(Newtonsoft.Json.TypeNameHandling.None).Replace("\n", "").Replace("\r", "").Replace("\t", "").Replace("\\", "\\\\").Replace("\"", "\\\""));
            jobj.AddField("Url", serverDto.httpUrl);

            byte[] bodyRaw = System.Text.Encoding.UTF8.GetBytes(jobj.ToString());

            webRequest.uploadHandler = new UploadHandlerRaw(bodyRaw);
            webRequest.downloadHandler = new DownloadHandlerBuffer();

            UnityWebRequestAsyncOperation op = webRequest.SendWebRequest();

            while (!op.isDone)
                await UMI3DAsyncManager.Yield();

            if (webRequest.error != null)
                await OnRegisterError(webRequest, tries);
            else
            {
                if (webRequest.responseCode == 200)
                {

                }
                else
                    await OnRegisterError(webRequest, tries);
            }
        }
    }

    protected async Task OnRegisterError(UnityWebRequest webRequest, int tries)
    {
        if (webRequest.responseCode == 400)
        {
            try
            {
                JSONObject json = new(webRequest.downloadHandler.text);
            }
            catch
            {

            }
        }

        await Task.Delay(1000);

        if (tries < 2)
            await Register(++tries);
    }

    #endregion

    #region User Join

    public override async Task NotifyUserJoin(UMI3DCollaborationAbstractContentUser user)
    {
        if (local)
            await base.NotifyUserJoin(user);
        else
        {
            await UserJoin(user);
        }
    }

    protected async Task UserRegisteredResources(UMI3DCollaborationAbstractUser user, int tries = 0)
    {
        using (var webRequest = new UnityWebRequest(TwinPlayer.ResourcesTokenServer ?? UMI3DServer.GetResourcesUrl() + NOTIFY_USER_JOIN_RESOURCES_SERVER_END_POINT + $"?userId={user.token}", UnityWebRequest.kHttpVerbPOST))
        {
            webRequest.SetRequestHeader("Content-Type", "application/json");
            webRequest.SetRequestHeader("Authorization", "Bearer " + TwinPlayer.PortalServicesToken);

            webRequest.uploadHandler = new UploadHandlerRaw(null);
            webRequest.downloadHandler = new DownloadHandlerBuffer();

            UnityWebRequestAsyncOperation op = webRequest.SendWebRequest();

            while (!op.isDone)
                await UMI3DAsyncManager.Yield();

            if (webRequest.error != null)
                await OnUserRequestError(webRequest, user, tries, UserRegisteredResources);
            else
            {
                if (webRequest.responseCode == 200)
                {

                }
                else
                    await OnUserRequestError(webRequest, user, tries, UserRegisteredResources);
            }
        }
    }

    protected async Task UserJoin(UMI3DCollaborationAbstractUser user, int tries = 0)
    {
        using (var webRequest = new UnityWebRequest(worldControllerURL + NOTIFY_USER_JOIN_END_POINT, UnityWebRequest.kHttpVerbPOST))
        {
            webRequest.SetRequestHeader("Content-Type", "application/json");

            //webRequest.SetRequestHeader("Authorization", "Bearer " + token);

            var jobj = new JSONObject();

            jobj.AddField("UserGuid", user.guid);
            jobj.AddField("VirtualPlaceInstanceGuid", virtualPlaceInstanceGuid);

            byte[] bodyRaw = System.Text.Encoding.UTF8.GetBytes(jobj.ToString());

            webRequest.uploadHandler = new UploadHandlerRaw(bodyRaw);
            webRequest.downloadHandler = new DownloadHandlerBuffer();

            UnityWebRequestAsyncOperation op = webRequest.SendWebRequest();

            while (!op.isDone)
                await UMI3DAsyncManager.Yield();

            if (webRequest.error != null)
                await OnUserRequestError(webRequest, user, tries, UserJoin);
            else
            {
                if (webRequest.responseCode == 200)
                {

                }
                else
                    await OnUserRequestError(webRequest, user, tries, UserJoin);
            }
        }
    }
    #endregion

    #region User Leave

    public override async Task NotifyUserUnregister(UMI3DCollaborationAbstractContentUser user)
    {
        if (local)
            await base.NotifyUserUnregister(user);
        else
            await UserUnregisteredResourcesServer(user);
    }

    public override async Task NotifyUserLeave(UMI3DCollaborationAbstractContentUser user)
    {
        if (local)
            await base.NotifyUserLeave(user);
        else
            await UserUnregistered(user);
    }

    protected async Task UserUnregisteredResourcesServer(UMI3DCollaborationAbstractUser user, int tries = 0)
    {
        using (var webRequest = new UnityWebRequest(TwinPlayer.ResourcesTokenServer ?? UMI3DServer.GetResourcesUrl() + NOTIFY_USER_LEAVE_RESOURCES_SERVER_END_POINT + $"?userId={user.token}&blobName={UMI3DServer.GetResourcesUrl()}", UnityWebRequest.kHttpVerbPOST))
        {
            webRequest.SetRequestHeader("Content-Type", "application/json");
            webRequest.SetRequestHeader("Authorization", "Bearer " + TwinPlayer.PortalServicesToken);

            webRequest.uploadHandler = new UploadHandlerRaw(null);
            webRequest.downloadHandler = new DownloadHandlerBuffer();

            UnityWebRequestAsyncOperation op = webRequest.SendWebRequest();

            while (!op.isDone)
                await UMI3DAsyncManager.Yield();

            if (webRequest.error != null)
                await OnUserRequestError(webRequest, user, tries, UserUnregisteredResourcesServer);
            else
            {
                if (webRequest.responseCode == 200)
                {

                }
                else
                    await OnUserRequestError(webRequest, user, tries, UserUnregisteredResourcesServer);
            }
        }
    }

    protected async Task UserUnregistered(UMI3DCollaborationAbstractUser user, int tries = 0)
    {
        using (var webRequest = new UnityWebRequest(worldControllerURL + NOTIFY_USER_LEAVE_END_POINT, UnityWebRequest.kHttpVerbPOST))
        {
            webRequest.SetRequestHeader("Content-Type", "application/json");

            //webRequest.SetRequestHeader("Authorization", "Bearer " + token);

            var jobj = new JSONObject();

            jobj.AddField("UserGuid", user.guid);
            jobj.AddField("VirtualPlaceInstanceGuid", virtualPlaceInstanceGuid);

            byte[] bodyRaw = System.Text.Encoding.UTF8.GetBytes(jobj.ToString());

            webRequest.uploadHandler = new UploadHandlerRaw(bodyRaw);
            webRequest.downloadHandler = new DownloadHandlerBuffer();

            UnityWebRequestAsyncOperation op = webRequest.SendWebRequest();

            while (!op.isDone)
                await UMI3DAsyncManager.Yield();

            if (webRequest.error != null)
                await OnUserRequestError(webRequest, user, tries, UserUnregistered);
            else
            {
                if (webRequest.responseCode == 200)
                {

                }
                else
                    await OnUserRequestError(webRequest, user, tries, UserUnregistered);
            }
        }
    }

    #endregion

    #region On User Registered

    private async void OnUserRegistered(UMI3DUser _user)
    {
        if (local)
            return;
        _user.IsReadyToGetResources = true;

        if (_user is UMI3DCollaborationAbstractUser user)
        {
            if (_user is UMI3DCollaborationAbstractContentUser dUser)
                MainThreadManager.Run(() =>
                {
                    if (user.metadata == null)
                        return;

                    JSONObject json = new(Encoding.UTF8.GetString(user.metadata));

                    string gateSketcherId = json.HasField("Gate") ? json.GetField("Gate").str :
                                    (json.HasField("gate") ? json.GetField("gate").str : null);

                    if (gateSketcherId == null)
                        return;

                    IGateDefinition gate = ComponentGate.GetGate(gateSketcherId);

                    if (gate == null)
                    {
                        DigitalTwinMaker.Console.Log($"Couldn't find any gate with Sketcher Id <b>{gateSketcherId}</b>.", DigitalTwinMaker.LOG_SEVERITY.Medium);
                        return;
                    }

                    UMI3DEnvironment.objectStartPosition.SetValue(user, gate.GetOneSpawnPoint());
                    UMI3DEnvironment.objectStartOrientation.SetValue(user, Quaternion.Euler(0, gate.GetSpawnPointOrientation(), 0));

                });

            await UserRegisteredResources(user);
        }

        _user.IsReadyToGetResources = true;
    }

    #endregion

    #region SetAvatar

    public static void SetAvatar(UMI3DCollaborationUser user)
    {
        if (!local)
            DigitalTwinMaker.TwinPlayer.StartCoroutine(SetAvatarCoroutine(user));
    }

    protected static IEnumerator SetAvatarCoroutine(UMI3DCollaborationUser user, int tries = 0)
    {
        using (var webRequest = new UnityWebRequest(worldControllerURL + SET_AVATAR_END_POINT, UnityWebRequest.kHttpVerbPOST))
        {
            webRequest.SetRequestHeader("Content-Type", "application/json");

            //webRequest.SetRequestHeader("Authorization", "Bearer " + token);

            var jobj = new JSONObject();

            jobj.AddField("UserGuid", user.guid);

            byte[] bodyRaw = System.Text.Encoding.UTF8.GetBytes(jobj.ToString());

            webRequest.uploadHandler = new UploadHandlerRaw(bodyRaw);
            webRequest.downloadHandler = new DownloadHandlerBuffer();

            yield return webRequest.SendWebRequest();

            if (webRequest.error != null)
                yield return SetAvatarError(webRequest, user, tries);
            else
            {
                if (webRequest.responseCode == 200)
                {

                }
                else
                    yield return SetAvatarError(webRequest, user, tries);
            }
        }
    }

    protected static IEnumerator SetAvatarError(UnityWebRequest webRequest, UMI3DCollaborationUser user, int tries)
    {
        if (webRequest.responseCode == 400)
        {
            try
            {
                JSONObject json = new(webRequest.downloadHandler.text);
            }
            catch
            {

            }
        }

        yield return new WaitForSeconds(1);

        if (tries < 2)
            yield return SetAvatarCoroutine(user, ++tries);
    }

    #endregion

    #region Invite User

    public static void InviteUser(string userLogin, string title, string message, string acceptButton, string refuseButton)
    {
        if (!local)
            DigitalTwinMaker.TwinPlayer.StartCoroutine(InviteUserCoroutine(userLogin, title, message, acceptButton, refuseButton));
    }

    protected static IEnumerator InviteUserCoroutine(string userLogin, string title, string message, string acceptButton, string refuseButton, int tries = 0)
    {
        using (var webRequest = new UnityWebRequest(worldControllerURL + INVITE_USER_END_POINT, UnityWebRequest.kHttpVerbPOST))
        {
            webRequest.SetRequestHeader("Content-Type", "application/json");

            //webRequest.SetRequestHeader("Authorization", "Bearer " + token);

            var jobj = new JSONObject();

            jobj.AddField("UserLogin", userLogin);
            jobj.AddField("VirtualPlaceInstanceGuid", VirtualPlaceInstanceGuid);
            jobj.AddField("Title", title);
            jobj.AddField("Message", message);
            jobj.AddField("AcceptButton", acceptButton);
            jobj.AddField("RefuseButton", refuseButton);

            byte[] bodyRaw = System.Text.Encoding.UTF8.GetBytes(jobj.ToString());

            webRequest.uploadHandler = new UploadHandlerRaw(bodyRaw);
            webRequest.downloadHandler = new DownloadHandlerBuffer();

            yield return webRequest.SendWebRequest();

            if (webRequest.error != null)
                yield return InviteUserError(webRequest, userLogin, title, message, acceptButton, refuseButton, tries);
            else
            {
                if (webRequest.responseCode == 200)
                {

                }
                else
                    yield return InviteUserError(webRequest, userLogin, title, message, acceptButton, refuseButton, tries);
            }
        }
    }

    protected static IEnumerator InviteUserError(UnityWebRequest webRequest, string userLogin, string title, string message, string acceptButton, string refuseButton, int tries)
    {
        if (webRequest.responseCode == 400)
        {
            try
            {
                JSONObject json = new(webRequest.downloadHandler.text);
            }
            catch
            {

            }
        }

        yield return new WaitForSeconds(1);

        if (tries < 2)
            yield return InviteUserCoroutine(userLogin, title, message, acceptButton, refuseButton, ++tries);
    }

    #endregion

    #region Score User

    public static void ScoreUser(UMI3DCollaborationAbstractUser user, float score)
    {
        if (!local)
            DigitalTwinMaker.TwinPlayer.StartCoroutine(ScoreUserCoroutine(user, score));
    }

    protected static IEnumerator ScoreUserCoroutine(UMI3DCollaborationAbstractUser user, float score, int tries = 0)
    {
        using (var webRequest = new UnityWebRequest(worldControllerURL + SCORE_USER_END_POINT, UnityWebRequest.kHttpVerbPOST))
        {
            webRequest.SetRequestHeader("Content-Type", "application/json");

            //webRequest.SetRequestHeader("Authorization", "Bearer " + token);

            var jobj = new JSONObject();

            jobj.AddField("UserGuid", user.guid);
            jobj.AddField("VirtualPlaceInstanceGuid", virtualPlaceInstanceGuid);
            jobj.AddField("Score", score);

            byte[] bodyRaw = System.Text.Encoding.UTF8.GetBytes(jobj.ToString());

            webRequest.uploadHandler = new UploadHandlerRaw(bodyRaw);
            webRequest.downloadHandler = new DownloadHandlerBuffer();

            yield return webRequest.SendWebRequest();

            if (webRequest.error != null)
                yield return ScoreUserError(webRequest, user, score, tries);
            else
            {
                if (webRequest.responseCode == 200)
                {

                }
                else
                    yield return ScoreUserError(webRequest, user, score, tries);
            }
        }
    }

    protected static IEnumerator ScoreUserError(UnityWebRequest webRequest, UMI3DCollaborationAbstractUser user, float score, int tries)
    {
        if (webRequest.responseCode == 400)
        {
            try
            {
                JSONObject json = new(webRequest.downloadHandler.text);
            }
            catch
            {

            }
        }

        yield return new WaitForSeconds(1);

        if (tries < 2)
            yield return ScoreUserCoroutine(user, score, ++tries);
    }

    #endregion

    #region Send Mail

    protected static float timeSinceLastMail = -100;

    protected static float mailSent = 0;

    [Obsolete("Deprecated feature : will be removed in 2.11. Use SendMailAsync instead")]
    public static void SendMail(List<string> emails, string subject, string body, List<(byte[] file, string name)> files = null)
    {
        if (local)
            return;

        if (emails is null)
            throw new ArgumentNullException(nameof(emails));

        if (Time.realtimeSinceStartup > timeSinceLastMail + 60)
        {
            mailSent = 0;
            timeSinceLastMail = -100;
        }

        if (timeSinceLastMail < 0)
            timeSinceLastMail = Time.realtimeSinceStartup;

        if (mailSent < 20)
        {
            mailSent++;
            Task.Run(async () => await SendMailAsync(emails, subject, body, files));
        }
    }

    public readonly struct MailContent
    {
        public readonly string subject;

        public readonly string body;

        public readonly List<string> emails;

        public readonly List<string> userLogins;

        public readonly List<(byte[] file, string name)> files;

        public readonly string fromUserLogin;

        public MailContent(string subject, string body,
            IEnumerable<string> emails = null,
            IEnumerable<string> userLogins = null,
            string fromUserLogin = null,
            IEnumerable<(byte[] file, string name)> files = null)
        {
            this.subject = subject;
            this.body = body;
            this.emails = (emails != null) ? new(emails) : new();
            this.userLogins = (userLogins != null) ? new(userLogins) : new();
            this.fromUserLogin = fromUserLogin;
            this.files = (files != null) ? new(files) : new();
        }

        public MailContent(Intraverse.Common.Services.MailContent content)
        {
            this.subject = content.subject;
            this.body = content.body;
            this.emails = (content.emails != null) ? new(content.emails) : new();
            this.userLogins = (content.userLogins != null) ? new(content.userLogins) : new();
            this.fromUserLogin = content.fromUserLogin;
            this.files = (content.files != null) ? new(content.files) : new();
        }
    }

    private const string MAIL_FORM_PLACE_GUID_PARAM_NAME = "VirtualPlaceInstanceGuid";
    private const string MAIL_SUBJECT_PARAM_NAME = "Subject";
    private const string MAIL_BODY_PARAM_NAME = "Body";
    private const string MAIL_EMAILS_PARAM_NAME = "Emails";
    private const string MAIL_FROM_USER_PARAM_NAME = "FromUserLogin";
    private const string MAIL_USER_LOGINS_PARAM_NAME = "UserLogins";
    private const string MAIL_FILES_PARAM_NAME = "Files";

    public static async Task SendMailAsync(List<string> emails, string subject, string body, List<(byte[] file, string name)> files)
    {
        await SendMailAsync(new MailContent(subject, body, emails, null, null, files));
    }

    public static async Task SendMailAsync(Intraverse.Common.Services.MailContent mailContent)
    {
        await SendMailAsync(new MailContent(mailContent));
    }

    public static async Task SendMailAsync(MailContent mailContent)
    {
        if (local)
            throw new NotDeployedOnPortal();

        Debug.Log("[DTMWorldController/SendMail] Start sending email");

        var form = new MultipartFormDataContent
            {
                { new StringContent(virtualPlaceInstanceGuid), MAIL_FORM_PLACE_GUID_PARAM_NAME },
                { new StringContent(mailContent.subject ?? string.Empty), MAIL_SUBJECT_PARAM_NAME },
                { new StringContent(mailContent.body ?? string.Empty), MAIL_BODY_PARAM_NAME }
            };

        if (mailContent.emails != null)
        {
            foreach (string email in mailContent.emails)
                form.Add(new StringContent(email), MAIL_EMAILS_PARAM_NAME);
        }

        if (mailContent.fromUserLogin != null)
        {
            form.Add(new StringContent(mailContent.fromUserLogin), MAIL_FROM_USER_PARAM_NAME);
        }

        if (mailContent.userLogins != null)
        {
            foreach (string userLogin in mailContent.userLogins)
                form.Add(new StringContent(userLogin), MAIL_USER_LOGINS_PARAM_NAME);
        }

        if (mailContent.files != null)
        {
            foreach ((byte[] file, string name) file in mailContent.files)
                form.Add(new ByteArrayContent(file.file), MAIL_FILES_PARAM_NAME, file.name);
        }

        int tries = 0;
        bool done = false;

        using System.Net.Http.HttpClient httpClient = new();

        while (tries <= NB_SEND_MAIL_TRIES && !done)
        {
            tries++;

            try
            {
                HttpResponseMessage response = await httpClient.PostAsync(worldControllerURL + SEND_MAIL_END_POINT, form);

                if (response.IsSuccessStatusCode)
                {
                    done = true;
                    DigitalTwinMaker.Console.Log($"[DTMWorldController/SendMail] Email sent successfully", LOG_SEVERITY.Comment);
                }
                else
                {
                    string requestBody = await response.Content.ReadAsStringAsync();
                    DigitalTwinMaker.Console.Log("[DTMWorldController/SendMail] Send Mail Failed (try n°" + tries + ")" + response.StatusCode.ToString() + " | " + response.ReasonPhrase + " | " + mailContent.body, LOG_SEVERITY.Medium);
                }
            }
            catch (Exception e)
            {
                DigitalTwinMaker.Console.Log($"[DTMWorldController/SendMail] Error while sending email.", LOG_SEVERITY.High);
                Debug.LogException(e);
            }
        }
    }

    public static async Task<string> GetUserTokenAsync(UMI3DCollaborationUser user)
    {
        if (local || string.IsNullOrEmpty(virtualPlaceInstanceGuid))
            return null;

        if (user is null)
            return null;

        using (var webRequest = new UnityWebRequest(worldControllerURL + GET_USER_TOKEN, UnityWebRequest.kHttpVerbPOST))
        {
            webRequest.SetRequestHeader("Content-Type", "application/json");

            //webRequest.SetRequestHeader("Authorization", "Bearer " + token);

            var jobj = new JSONObject();

            jobj.AddField("VirtualPlaceInstanceGuid", virtualPlaceInstanceGuid);
            jobj.AddField("UserGuid", user.guid);

            byte[] bodyRaw = System.Text.Encoding.UTF8.GetBytes(jobj.ToString());

            webRequest.uploadHandler = new UploadHandlerRaw(bodyRaw);
            webRequest.downloadHandler = new DownloadHandlerBuffer();

            UnityWebRequestAsyncOperation op = webRequest.SendWebRequest();

            while (!op.isDone)
                await UMI3DAsyncManager.Yield();

            UnityEngine.Debug.Log(webRequest.error);

            if (webRequest.error != null)
                throw GetUploadUrlAsyncFail(webRequest);
            else
            {
                if (webRequest.responseCode == 200)
                {

                    UnityEngine.Debug.Log(webRequest.downloadHandler.text);

                    JSONObject json = new(webRequest.downloadHandler.text);
                    if (json.HasField("userToken"))
                    {
                        return json.GetField("userToken").str;
                    }
                }

                throw GetUploadUrlAsyncFail(webRequest);
            }
        }
    }

    private static Exception GetUploadUrlAsyncFail(UnityWebRequest webRequest)
    {
        if (webRequest.responseCode == 400)
        {
            try
            {
                new Exception($"Get User Token request failed with error 400 {webRequest.downloadHandler.text}");
            }
            catch
            { }
        }

        return new Exception($"Get User Token request failed with {webRequest.error}");
    }

    #endregion

    private class WorldControllerIAM : IIAM
    {
        protected readonly IEnvironment environment;
        protected bool usePin;
        protected string pin;
        public WorldControllerIAM(IEnvironment environment)
        {
            this.environment = environment;

            DTMWorldController.OnPinUpdated.AddListener(UpdatePin);
            UpdatePin();
        }

        private void UpdatePin()
        {
            this.pin = DTMWorldController.pin;
            this.usePin = !string.IsNullOrEmpty(this.pin);
        }

        private readonly List<string> tokens = new();

        public virtual async Task<umi3d.common.interaction.ConnectionFormDto> GenerateForm(User user)
        {
            if (this.usePin)
            {
                var form = new umi3d.common.interaction.ConnectionFormDto()
                {
                    globalToken = user.globalToken,
                    name = "Connection",
                    description = null,
                    fields = new List<umi3d.common.interaction.AbstractParameterDto>()
                };

                form.fields.Add(
                    new umi3d.common.interaction.StringParameterDto()
                    {
                        id = 1,
                        name = "Pin",
                        value = "",
                        privateParameter = true
                    });

                return await Task.FromResult(form);
            }

            return await Task.FromResult<umi3d.common.interaction.ConnectionFormDto>(null);
        }

        public virtual async Task<umi3d.common.interaction.form.ConnectionFormDto> GenerateDivForm(User user)
        {
            if (this.usePin)
            {
                var form = new umi3d.common.interaction.form.ConnectionFormDto()
                {
                    globalToken = user.globalToken,
                    name = "Connection",
                    description = null,
                    FirstChildren = new List<umi3d.common.interaction.form.DivDto>()
                };

                form.FirstChildren.Add(
                    new umi3d.common.interaction.form.InputDto<string>()
                    {
                        guid = "1",
                        Name = "Pin",
                        label = "Pin",
                        Value = "",
                        isInteractable = true,
                        TextType = umi3d.common.interaction.form.TextType.Password
                    });

                return await Task.FromResult(form);
            }

            return await Task.FromResult<umi3d.common.interaction.form.ConnectionFormDto>(null);
        }

        public virtual async Task<IEnvironment> GetEnvironment(User user)
        {
            return await Task.FromResult(this.environment);
        }

        public virtual async Task<List<AssetLibraryDto>> GetLibraries(User user)
        {
            return await Task.FromResult<List<AssetLibraryDto>>(null);
        }

        public virtual async Task<bool> isFormValid(User user, umi3d.common.interaction.FormAnswerDto formAnswer)
        {
            SetToken(user);

            if (this.usePin)
            {
                if (formAnswer != null && formAnswer.answers.FirstOrDefault(a => a.id == 1 && (string)a.parameter == this.pin) != null)
                    return await Task.FromResult(true);

                return await Task.FromResult(false);
            }

            return await Task.FromResult(true);
        }

        public virtual async Task<bool> isDivFormValid(User user, umi3d.common.interaction.form.FormAnswerDto formAnswer)
        {
            SetToken(user);

            if (this.usePin)
            {
                if (formAnswer != null && formAnswer.inputs.FirstOrDefault(a => a.inputId == "1" && (string)a.value == this.pin) != null)
                    return await Task.FromResult(true);

                return await Task.FromResult(false);
            }

            return await Task.FromResult(true);
        }

        public virtual async Task<bool> IsUserValid(User user)
        {
            if (!this.usePin || (user.Token != null && this.tokens.Contains(user.Token)))
            {
                SetToken(user);

                return await Task.FromResult(true);
            }

            return await Task.FromResult(false);
        }

        public virtual async Task RenewCredential(User user)
        {
            SetToken(user);

            await Task.CompletedTask;
        }

        public void SetToken(User user)
        {
            if (user.Token == null || !this.tokens.Contains(user.Token))
            {
                string token = System.Guid.NewGuid().ToString();

                this.tokens.Add(token);
                user.Set(token);
            }
        }
    }

    private class WorldControllerHttp : IHttpApi
    {
        #region Interface Implementation

        public bool isAuthenticated(HttpListenerRequest request, bool allowOldToken, bool allowResourceOnly)
        {
            return true;
        }

        #endregion

        #region New Endpoints

        /// <summary>
        /// POST "/invite"
        /// Invite a user.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e">Represents the event data for the HTTP request event</param>
        [HttpPost("/invite", WebServiceMethodAttribute.Security.Public, WebServiceMethodAttribute.Type.Method)]
        public void InviteUser(object sender, HttpRequestEventArgs e, Dictionary<string, string> uriparam)
        {
            HttpListenerResponse res = e.Response;

            byte[] bytes = ReadObject(e.Request);

            MainThreadManager.Run(() =>
            {
                JSONObject json = new(System.Text.Encoding.UTF8.GetString(bytes));

                string guid = json.HasField("UserGuid") ? json.GetField("UserGuid").str :
                                (json.HasField("userGuid") ? json.GetField("userGuid").str :
                                (json.HasField("userguid") ? json.GetField("userguid").str : null));

                string redirection = json.HasField("Redirection") ? json.GetField("Redirection").str :
                                        (json.HasField("redirection") ? json.GetField("redirection").str : null);

                string title = json.HasField("Title") ? json.GetField("Title").str :
                                    (json.HasField("title") ? json.GetField("title").str : null);

                string message = json.HasField("Message") ? json.GetField("Message").str :
                                    (json.HasField("message") ? json.GetField("message").str : null);

                string acceptButton = json.HasField("AcceptButton") ? json.GetField("AcceptButton").str :
                                (json.HasField("acceptButton") ? json.GetField("acceptButton").str :
                                (json.HasField("acceptbutton") ? json.GetField("acceptbutton").str : null));

                string refuseButton = json.HasField("RefuseButton") ? json.GetField("RefuseButton").str :
                                (json.HasField("refuseButton") ? json.GetField("refuseButton").str :
                                (json.HasField("refusebutton") ? json.GetField("refusebutton").str : null));

                if (guid != null && redirection != null)
                {
                    IEnumerable<UMI3DUser> users = UMI3DServer.Instance.Users();
                    if (users.Count() == 0)
                        return;

                    UMI3DUser user = users.SingleOrDefault(u => (u as UMI3DCollaborationUser)?.guid == guid);

                    if (user == null)
                        return;

                    if (string.IsNullOrEmpty(title))
                        title = "Invitation";

                    if (string.IsNullOrEmpty(message))
                        message = "You've been invited to join another session. Do you accept ?";

                    if (string.IsNullOrEmpty(acceptButton))
                        acceptButton = "Yes";

                    if (string.IsNullOrEmpty(refuseButton))
                        refuseButton = "No";

                    Transaction transaction = TransactionHelper.Create(true);
                    var notif = new UMI3DNotification(NotificationPriority.High, title, message, new string[] { acceptButton, refuseButton }, null, null);

                    notif.CallbackTrigger.AddListener((b) =>
                    {
                        if (b)
                        {
                            var gate = new GateDto()
                            {
                                gateId = redirection,
                                metaData = System.Text.Encoding.UTF8.GetBytes(redirection)
                            };

                            var redirect = new RedirectionDto()
                            {
                                gate = gate,
                                media = new MediaDto()
                                {
                                    name = "World Controller",
                                    url = TwinPlayer.Instance.worldControllerBrowserUrl
                                }
                            };

                            Transaction transaction2 = TransactionHelper.Create(true);
                            try
                            {
                                beforeCallback.ForEach(a => a(transaction2));
                            }
                            catch (Exception e)
                            {
                                UnityEngine.Debug.LogException(e);
                            }

                            RedirectionRequest redirectionOp = new(redirect) { users = new HashSet<UMI3DUser> { user } };
                            transaction2.AddIfNotNull(redirectionOp);
                            try
                            {
                                afterCallback.ForEach(a => a(transaction));
                            }
                            catch (Exception e)
                            {
                                UnityEngine.Debug.LogException(e);
                            }

                            TransactionHelper.Dispatch(transaction2);
                        }
                    });

                    transaction.AddIfNotNull(notif.GetLoadEntity(new HashSet<UMI3DUser>() { user }));

                    TransactionHelper.Dispatch(transaction);
                }
            });
        }

        [HttpPost("/kick-user", WebServiceMethodAttribute.Security.Public, WebServiceMethodAttribute.Type.Method)]
        public void KickUser(object sender, HttpRequestEventArgs e, Dictionary<string, string> uriparam)
        {
            HttpListenerResponse res = e.Response;

            byte[] bytes = ReadObject(e.Request);

            MainThreadManager.Run(async () =>
            {
                JSONObject json = new(System.Text.Encoding.UTF8.GetString(bytes));

                string guid = json.HasField("UserGuid") ? json.GetField("UserGuid").str :
                                (json.HasField("userGuid") ? json.GetField("userGuid").str :
                                (json.HasField("userguid") ? json.GetField("userguid").str : null));

                string login = json.HasField("UserLogin") ? json.GetField("UserLogin").str :
                                (json.HasField("userLogin") ? json.GetField("userLogin").str :
                                (json.HasField("userlogin") ? json.GetField("userlogin").str : null));

                string message = json.HasField("Message") ? json.GetField("Message").str :
                        (json.HasField("message") ? json.GetField("message").str : null);

                Transaction transaction = TransactionHelper.Create(true);

                IEnumerable<UMI3DUser> users = UMI3DServer.Instance.Users();
                if (users.Count() == 0)
                    return;

                if (guid != null)
                {
                    if (users
                        .SingleOrDefault(u => (u as UMI3DCollaborationUser)?.guid == guid) is UMI3DCollaborationUser user)
                    {
                        var forceLogOutOp = new ForceLogoutRequest(message ?? "") { users = new HashSet<UMI3DUser> { user } };
                        transaction.AddIfNotNull(forceLogOutOp);
                        transaction.Dispatch();

                        await UMI3DAsyncManager.Delay(1000);

                        UMI3DCollaborationServer.Logout(user);
                    }
                }
                else if (login != null)
                {
                    if (users
                        .SingleOrDefault(u => (u as UMI3DCollaborationUser)?.login == login) is UMI3DCollaborationUser user)
                    {
                        var forceLogOutOp = new ForceLogoutRequest(message ?? "") { users = new HashSet<UMI3DUser> { user } };
                        transaction.AddIfNotNull(forceLogOutOp);
                        transaction.Dispatch();

                        await UMI3DAsyncManager.Delay(1000);

                        UMI3DCollaborationServer.Logout(user);
                    }
                }
            });
        }

        public const string Distant = "Distant";

        [HttpPost("/updateParameters", WebServiceMethodAttribute.Security.Public, WebServiceMethodAttribute.Type.Method)]
        public void UpdateParameters(object sender, HttpRequestEventArgs e, Dictionary<string, string> uriparam)
        {
            HttpListenerResponse res = e.Response;

            byte[] bytes = ReadObject(e.Request);

            MainThreadManager.Run(() =>
            {
                JSONObject json = new(System.Text.Encoding.UTF8.GetString(bytes));

                if (!json.IsArray)
                {
                    UnityEngine.Debug.LogError("[DTM-WORLD-CONTROLLER/updateParameters] Json received is not a list.");
                    return;
                }

                foreach (JSONObject obj in json.list)
                {
                    string parameter = json.HasField("Parameter") ? json.GetField("Parameter").str :
                    (json.HasField("parameter") ? json.GetField("parameter").str : null);

                    string value = json.HasField("Value") ? json.GetField("Value").str :
                    (json.HasField("value") ? json.GetField("value").str : null);

                    if (parameter is null || value is null)
                    {
                        UnityEngine.Debug.LogError($"[DTM-WORLD-CONTROLLER/updateParameters] Parameter [{parameter}] or Value [{value}] is null");
                        continue;
                    }

                    switch (parameter)
                    {
                        case Distant:
                            TwinPlayer.SetDistantGUID(value);
                            break;
                        default:
                            if (ParametersManager.Exists && ParametersManager.Instance.UpdateParameter(obj))
                                break;

                            UnityEngine.Debug.LogError($"[DTM-WORLD-CONTROLLER/updateParameters] Parameter [{parameter}] not supported yet.");
                            break;
                    }
                }
            });
        }

        #endregion

        #region Private Utility

        private byte[] ReadObject(HttpListenerRequest request)
        {
            using (var memstream = new MemoryStream())
            {
                byte[] buffer = new byte[512];
                int bytesRead = default;

                while ((bytesRead = request.InputStream.Read(buffer, 0, buffer.Length)) > 0)
                    memstream.Write(buffer, 0, bytesRead);

                byte[] bytes = memstream.ToArray();
                return bytes;
            }
        }

        #endregion

        #region Public Utility

        public static void AddBeforeRedirectionCallback(Action<Transaction> action)
        {
            beforeCallback.Add(action);
        }

        public static void RemoveBeforeRedirectionCallback(Action<Transaction> action)
        {
            beforeCallback.Remove(action);
        }

        public static void AddAfterRedirectionCallback(Action<Transaction> action)
        {
            afterCallback.Add(action);
        }

        public static void RemoveAfterRedirectionCallback(Action<Transaction> action)
        {
            afterCallback.Remove(action);
        }

        #endregion
    }

    public class NotDeployedOnPortal : Exception
    {
        public NotDeployedOnPortal() : base("This feature only works when the Sketcher is deployed on the portal")
        {

        }
    }
}