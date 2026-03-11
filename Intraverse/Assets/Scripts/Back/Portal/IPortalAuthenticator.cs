using DigitalTwinMaker;
using DigitalTwinMaker.Factory;
using Dreamtime.Security;
using Intraverse.GraphEditor.Common.Model;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using Version = DigitalTwinMaker.Factory.Version;

namespace Intraverse.Back.Portal
{
    public interface IPortalAuthenticator
    {
        string Id { get; }
        string Url { get; }
        string UrlAsFolder { get; }

        string UserToken { get; }

        void Authenticate(string username);
        IEnumerator Authenticate(string url, string username, string password, Action successCallback, Action failureCallback);
        void AuthenticateWithToken(string url, Action successCallback, Action<string> failureCallback);
        void Awake();
        void CancelLoading();
        void CheckAuthenticationBeforeAction(Action callback, Action<string> failback);
        void Disconnect();
        void DownloadScenario(Project project, Scenario scenario, int? versionId, Action<byte[]> onSuccess, Action<string> onFailure);
        void ExecuteDecrypt(Action<LicenseReason> action, Action<string> failed, bool renew, bool first = true);
        FactoryAccountInformations GetAccountInformations();
        void GetAddon(Addon.AddonMemory addon, Action<byte[]> onSuccess, Action<string> onFailure);
        void GetAddonList(Action<List<Addon>> onSuccess, Action<string> onFailure);
        void GetLicense(Action<string> onSuccess, Action<string> onFailure);
        void GetMumbleUrls(Action<(string apiUrl, string commUrl)> onSuccess, Action<string> onFailure);
        void GetProjectList(Action<List<Project>> onSuccess, Action<string> onFailure);
        void GetProxyUrl(Action<string> onSuccess, Action<string> onFailure);
        void GetPublicKey(Action<string> onSuccess, Action<string> onFailure);
        void GetRemoteGraphList(Action<List<RemoteGraphDescription>> onSuccess, Action<string> onFailure);
        void GetScenarioList(Project project, Action<List<Scenario>> onSuccess, Action<string> onFailure);
        void GetServiceToken(Action<string> onSuccess, Action<string> onFailure);
        bool IsConnected();
        IEnumerator Register(string url, string email, string username, string password, Action successCallback, Action failureCallback);
        void SetUrl(string url, string name);
        void UploadScenario(Project project, Scenario scenario, Version version, FileListToUpload files, Action<int, int> onSuccess, Action<string> onFailure);
        void UploadScenario(Project project, Scenario scenario, Version version, string dtmFilePath, Action<int, int> onSuccess, Action<string> onFailure);
        Task UploadToFactory(Project project, Scenario scenario, Version version, FileListToUpload files, Action<int, int> onSuccess, Action<string> onFailure);
        Task UploadToResourceServer(FileListToUpload files, ResourceServerInfos infos, Action<int, int> onSuccess, Action<string> onFailure);
        Task UploadGraph(string filePath, Intraverse.GraphEditor.Common.Model.Graph graph);
    }
}

#region TESTS

/********************** Get List Project **********************/

/*
List<Project> lst = new List<Project>();

lst.Add(new Project("Project A", RandomDay(500)));
lst.Add(new Project("Project B", RandomDay(500)));
lst.Add(new Project("Project C", RandomDay(500)));
lst.Add(new Project("Project D", RandomDay(500)));
lst.Add(new Project("Project E", RandomDay(500)));
lst.Add(new Project("Project F", RandomDay(500)));
lst.Add(new Project("Project G", RandomDay(500)));
lst.Add(new Project("Project H", RandomDay(500)));
lst.Add(new Project("Project I", RandomDay(500)));
lst.Add(new Project("Project J", RandomDay(500)));
lst.Add(new Project("Project K", RandomDay(500)));
lst.Add(new Project("Project L", RandomDay(500)));
lst.Add(new Project("Project M", RandomDay(500)));
lst.Add(new Project("Project N", RandomDay(500)));
lst.Add(new Project("Project O", RandomDay(500)));
lst.Add(new Project("Project P", RandomDay(500)));

foreach (Project project in lst)
{
    char c = project.name[8];
    int i = UnityEngine.Random.Range(1, 20);

    DateTime d = RandomDay(500);
    project.scenarios.Add(new Scenario(project, "Scenario " + c + "_A", RandomDay(d.Year, d.Month, d.Day), d));
    d = RandomDay(500);
    project.scenarios.Add(new Scenario(project, "Scenario " + c + "_B", RandomDay(d.Year, d.Month, d.Day), d));
    d = RandomDay(500);
    if (i >= 2) project.scenarios.Add(new Scenario(project, "Scenario " + c + "_C", RandomDay(d.Year, d.Month, d.Day), d));
    d = RandomDay(500);
    if (i >= 3) project.scenarios.Add(new Scenario(project, "Scenario " + c + "_D", RandomDay(d.Year, d.Month, d.Day), d));
    d = RandomDay(500);
    if (i >= 4) project.scenarios.Add(new Scenario(project, "Scenario " + c + "_E", RandomDay(d.Year, d.Month, d.Day), d));
    d = RandomDay(500);
    if (i >= 5) project.scenarios.Add(new Scenario(project, "Scenario " + c + "_F", RandomDay(d.Year, d.Month, d.Day), d));
    d = RandomDay(500);
    if (i >= 6) project.scenarios.Add(new Scenario(project, "Scenario " + c + "_G", RandomDay(d.Year, d.Month, d.Day), d));
    d = RandomDay(500);
    if (i >= 7) project.scenarios.Add(new Scenario(project, "Scenario " + c + "_H", RandomDay(d.Year, d.Month, d.Day), d));
    d = RandomDay(500);
    if (i >= 8) project.scenarios.Add(new Scenario(project, "Scenario " + c + "_I", RandomDay(d.Year, d.Month, d.Day), d));
    d = RandomDay(500);
    if (i >= 9) project.scenarios.Add(new Scenario(project, "Scenario " + c + "_J", RandomDay(d.Year, d.Month, d.Day), d));
    d = RandomDay(500);
    if (i >= 10) project.scenarios.Add(new Scenario(project, "Scenario " + c + "_K", RandomDay(d.Year, d.Month, d.Day), d));
    d = RandomDay(500);
    if (i >= 11) project.scenarios.Add(new Scenario(project, "Scenario " + c + "_L", RandomDay(d.Year, d.Month, d.Day), d));
    d = RandomDay(500);
    if (i >= 12) project.scenarios.Add(new Scenario(project, "Scenario " + c + "_M", RandomDay(d.Year, d.Month, d.Day), d));
    d = RandomDay(500);
    if (i >= 13) project.scenarios.Add(new Scenario(project, "Scenario " + c + "_N", RandomDay(d.Year, d.Month, d.Day), d));
    d = RandomDay(500);
    if (i >= 14) project.scenarios.Add(new Scenario(project, "Scenario " + c + "_O", RandomDay(d.Year, d.Month, d.Day), d));
    d = RandomDay(500);
    if (i >= 15) project.scenarios.Add(new Scenario(project, "Scenario " + c + "_P", RandomDay(d.Year, d.Month, d.Day), d));
}

Debug.Log("Returning " + lst.Count + " Projects");
onSuccess?.Invoke(lst);
*/

/********************** Get List Scenarios **********************/

/*
Debug.Log("Returning " + project.scenarios.Count + " Scenarios from " + project.name);

onSuccess?.Invoke(project.scenarios);
*/

#endregion

