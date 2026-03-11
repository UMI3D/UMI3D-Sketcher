using DigitalTwinMaker.Factory;
using Gfi.Utils.Json;
using System;
using System.Collections;
using System.Collections.Generic;

namespace DigitalTwinMaker
{
    public interface IFactoryManagementService
    {

        public bool IsFactory();

        public bool IsConnected();

        public void Register(string url, string email, string username, string password, Action success, Action failure);

        public void Authenticate(string url, string username, string password, Action success, Action failure);

        public void Authenticate(string username);

        public void GetPublicKey(Action<string> onSuccess, Action<string> onFailure);

        public void GetLicense(Action<string> onSuccess, Action<string> onFailure);

        public void GetProjectList(Action<List<Project>> success, Action<string> failure);

        public void GetScenarioList(Project project, Action<List<Scenario>> success, Action<string> failure);

        public void GetAddonList(Action<List<Addon.AddonMemory>> success, Action<string> failure);

        public void GetAddon(Addon.AddonMemory addon, Action success, Action<string> failure);

        public void LoadScenario(Project project, Scenario scenario, Action<string> onFailure);

        public void NewScenario(Project project, string scenarioName, ProjectType type, List<Addon.AddonMemory> addonsToAdd, Action onSuccess, Action<string> onFailure);

        public void SaveScenario(Action onSuccess, Action<string> onFailure);

        public void ExportToFactory(/*string version, */JsonEntity UISave, Action onSuccess, Action<string> onFailure);

        public void SaveAsScenario(string scenarioName, /*string version, */JsonEntity UISave, Action onSuccess, Action<string> onFailure);

        public void ImportScenario(Project project, string scenarioName, /*string version,*/ string path, Action onSuccess, Action<string> onFailure);

        public bool HasNotExportedDiffs(out ProjectType diffType);

        public bool HasNotExportedDiffs(Project project, Scenario scenario, out ProjectType diffType);

        public void DeleteAllDiffsForCurrentSave();

        public void DeleteAllDiffs(Project project = null, Scenario scenario = null);

        public void LoadAllDiffs(Action callback, Action onFailure);

        public IEnumerator LoadAllDiffs(List<string> diffs, Action callback, Action onFailure);
    }
}
