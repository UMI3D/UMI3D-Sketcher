using DigitalTwinMaker.Connector;
using DigitalTwinMaker.Factory;
using DigitalTwinMaker.Scene;
using Gfi.Utils.Json;
using System;
using System.Collections;
using System.Collections.Generic;
using umi3d.edk;

namespace DigitalTwinMaker
{
    public interface IProjectSaveManagementService
    {
        bool NeedDeleteDiff { get; set; }
        JSONObject CurrentState { get; }

        /// <summary>
        /// Close the project.
        /// </summary>
        void Close();

        /// <summary>
        /// Close Dreamtime.
        /// </summary>
        void CloseDreamtime();

        /// <summary>
        /// Save the project.
        /// </summary>
        /// <param name="UISave">The save of the UI.</param>
        void Save(JsonEntity UISave, Action onSuccess, Action<string> onFailure);

        /// <summary>
        /// Save the project.
        /// </summary>
        /// <param name="fileName">The file to save as.</param>
        /// <param name="UISave">The save of the UI.</param>
        void SaveAs(string fileName, JsonEntity UISave, Action onSuccess, Action<string> onFailure);


        void SaveDiff(string folderPath, Action onSuccess, Action<string> onFailure);

        IEnumerator SaveLocalDiffEvery();

        IEnumerator SaveCommandDiffEvery();

        void DeactivateDiffs();

        /// <summary>
        /// Load a project.
        /// </summary>
        /// <param name="fileName">The file to load.</param>
        void Load(string fileName, ProjectType type = ProjectType.VR, Project project = null, Scenario scenario = null, Action onSuccess = null);

        /// <summary>
        /// Restore the unsaved local file
        /// </summary>
        void RestoreUnsavedLocalFile();

        /// <summary>
        /// Delete the unsaved local file
        /// </summary>
        void DeleteUnsavedLocalFile();

        /// <summary>
        /// Return if there are changes to the save file that haven't been saved.
        /// </summary>
        /// <returns></returns>
        bool HasUnsavedChanges();

        /// <summary>
        /// Setup the Scene Node.
        /// </summary>
        /// <param name="sceneNode"></param>
        void SetupSceneNode(SceneNode sceneNode);

        /// <summary>
        /// Instantiate a bsic hand pose preview 
        /// to be used for editing handpose scripatable objects
        /// </summary>
        void SetUpHandPosePreviewInNewScene(List<ProductInformation> lst, Action onSuccess);

        /// <summary>
        /// Get the path of a project template.
        /// </summary>
        /// <param name="templateId">Id of the template.</param>
        /// <returns>Path of the project template.</returns>
        string GetTemplatePath(string templateId);

        IEnumerator CopyFile(string path, string copyPath, bool overwrite, IProgress<long> progress, Action onSuccess, Action<string> onFailure, float nextTimeCheck = -1f);

        void GetCurrentDTMSaveFile(string loadingMessage, JsonEntity uiSave, Action<byte[]> onSuccess, Action<string> onError);

        void GetCurrentDTMSaveFile(string loadingMessage, JsonEntity uiSave, Action<FileListToUpload> onSuccess, Action<string> onError);

        /// <summary>
        /// Behaviour to take when finishing the loading of the save after "Open with..."
        /// </summary>
        void OnLoadFinishedAfterOpenWith(ProjectType type);
        void ResetTwin();
        void SetCurrentStateToEveryDiff();
        void SetCurrentState();
        List<Operation> ReceiveDiff(JSONObject diff);
        JSONObject GetDiffDelete();
        JSONObject GetDiffSave();
    }
}
