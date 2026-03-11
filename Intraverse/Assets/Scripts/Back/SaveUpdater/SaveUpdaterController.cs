using DigitalTwinMaker;
using DigitalTwinMaker.UI;
using Dreamtime.Modding;
using Intraverse.Common;
using Intraverse.Front.Home.CustomElement;
using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using UnityEngine.UIElements;

namespace Intraverse.Back.SaveUpdater
{
    public class SaveUpdaterController
    {
        public const string ADDONS_LIST_NAME = "addons-list";
        public const string SAVES_LIST_NAME = "saves-list";
        public const string UPDATE_VERSION_TOGGLE_NAME = "update-version-toggle";
        public const string CREATE_BACKUP_TOGGLE_NAME = "create-back-up-toggle";
        public const string UPDATE_SAVE_BUTTON_NAME = "update-save-btn";
        public const string LOG_LABEL_NAME = "log-label";
        public const string PROGRESS_BAR_NAME = "save-updater__progress-bar";

        public const string BACKUP_SAVE_SUFFIX = "-Backup-";

        #region Fields

        private VisualElement root;

        private FileListElement addonsList, savesList;

        private Toggle updateVersion, createBackup;

        private Button updateSaveBtn;

        private Label logLabel;

        private ProgressBar progress;

        private bool isWorking = false;

        private List<string> logs = new();

        #endregion

        #region Methods

        public SaveUpdaterController(VisualElement root)
        {
            this.root = root;

            this.addonsList = root.Q<FileListElement>(ADDONS_LIST_NAME);
            this.savesList = root.Q<FileListElement>(SAVES_LIST_NAME);

            this.updateVersion = root.Q<Toggle>(UPDATE_VERSION_TOGGLE_NAME);
            this.updateSaveBtn = root.Q<Button>(UPDATE_SAVE_BUTTON_NAME);
            this.createBackup = root.Q<Toggle>(CREATE_BACKUP_TOGGLE_NAME);
            this.logLabel = root.Q<Label>(LOG_LABEL_NAME);

            this.progress = root.Q<ProgressBar>(PROGRESS_BAR_NAME);

            UnityEngine.Debug.Assert(this.addonsList != null);
            UnityEngine.Debug.Assert(this.savesList != null);
            UnityEngine.Debug.Assert(this.updateVersion != null);
            UnityEngine.Debug.Assert(this.createBackup != null);
            UnityEngine.Debug.Assert(this.updateSaveBtn != null);
            UnityEngine.Debug.Assert(this.logLabel != null);
            UnityEngine.Debug.Assert(this.progress != null);

            this.logLabel.text = string.Empty;
            this.updateVersion.SetValueWithoutNotify(true);
            this.updateSaveBtn.clickable.clicked += UpdateSaves;
            this.progress.value = 0;
            this.progress.title = string.Empty;

            if (UnityEngine.Application.isPlaying)
                this.updateVersion.label = $"Update saves version to current version ({SketcherVersion.VERSION} - {TwinPlayer.Instance.dTMInOutCreator.currentInOutVersion})";
        }

        public void Display() => this.root.Display();

        public void Hide() => this.root.Hide();

        private async void UpdateSaves()
        {
            if (this.isWorking)
                return;

            this.isWorking = true;

            this.logLabel.text = string.Empty;
            ProgressUpdate(0, "Creating backup starts");
            this.addonsList.SetEnabled(false);
            this.savesList.SetEnabled(false);
            this.updateSaveBtn.SetEnabled(false);
            this.logs.Clear();

            try
            {
                if (this.createBackup.value)
                {
                    await CreateBackupAsync(this.savesList.Files);
                }

                ProgressUpdate(33f, "Update starts");

                await UpdateSavesAsync(this.addonsList.Files, this.savesList.Files);

                if (this.updateVersion.value)
                {
                    await UpdateSavesVersionAsync(this.savesList.Files.Select(s => s.FullName).ToList());
                }
            }
            catch (Exception ex)
            {
                LogError("Impossible to update save");
                LogError("\t" + ex.Message);
            }

            foreach (string log in this.logs)
            {
                this.logLabel.text += log;
            }

            this.logs.Clear();

            ProgressUpdate(100, "Update completed");
            this.addonsList.SetEnabled(true);
            this.savesList.SetEnabled(true);
            this.updateSaveBtn.SetEnabled(true);
            this.isWorking = false;
        }

        /// <summary>
        /// Creates of backup of every save.
        /// </summary>
        /// <param name="saves"></param>
        /// <returns></returns>
        private async Task CreateBackupAsync(IReadOnlyList<FileInfo> saves)
        {
            int i = 0;
            int count = saves.Count;

            foreach (FileInfo file in saves)
            {
                try
                {
                    string backup = GetUniqueNameFileName(file.FullName);
                    await Task.Run(() => File.Copy(file.FullName, backup));

                    ProgressUpdate((i * 33f / count), " Backup created " + Path.GetFileName(backup));

                    LogSuccess("Backup created " + backup);
                    i++;
                }
                catch (Exception ex)
                {
                    LogError("Impossible to create backup for " + file.FullName);
                    UnityEngine.Debug.LogException(ex);
                }
            }
        }

        /// <summary>
        /// Updates addons of every save.
        /// </summary>
        /// <param name="newAddonPaths"></param>
        /// <param name="savePaths"></param>
        /// <returns></returns>
        public async Task UpdateSavesAsync(IReadOnlyList<FileInfo> newAddonPaths, IReadOnlyList<FileInfo> savePaths)
        {
            this.logLabel.text = string.Empty;

            if ((newAddonPaths.Count == 0 || savePaths.Count == 0))
                return;

            Dictionary<string, Addon> addons = new();

            float count = newAddonPaths.Count + savePaths.Count;
            int i = 0;

            // 1. Get all addon descriptions
            foreach (FileInfo addonFile in newAddonPaths)
            {
                if (!File.Exists(addonFile.FullName))
                {
                    LogError("File no longer exist " + addonFile.FullName);
                    continue;
                }

                Addon addon = await GetAddonDescriptionAsync(addonFile.FullName);
                addons.Add(addonFile.FullName, addon);

                i++;
                ProgressUpdate(33f + (i * 33f / count), " Analyze " + addon.addonName);
            }

            // 2. Update all saves
            foreach (FileInfo saveFile in savePaths)
            {
                ProgressUpdate(33f + (i * 33f / count), " Updating addons in save " + saveFile.Name);
                try
                {
                    await Task.Run(() => UpdateSave(saveFile.FullName, addons));
                }
                catch (Exception ex)
                {
                    UnityEngine.Debug.LogError("Impossible to update save " + saveFile.FullName);
                    UnityEngine.Debug.LogException(ex);
                }

                i++;
            }

            ProgressUpdate(66f, "Saves updated with new addons");
        }

        /// <summary>
        /// Update a save file with new <paramref name="addons"/> if the save has these addons.
        /// </summary>
        /// <param name="savePath"></param>
        /// <param name="addons"></param>
        private void UpdateSave(string savePath, Dictionary<string, Addon> addons)
        {
            if (addons == null)
                return;

            if (!File.Exists(savePath))
                return;

            try
            {
                using ZipArchive saveArchive = ZipFile.Open(savePath, ZipArchiveMode.Update);

                HashSet<(string addonFile, string entryName)> entriesToUpdate = new();

                foreach ((string newAddonPath, Addon addon) in addons)
                {
                    // Check if the save has the addon
                    string addonEntryPath = "mod\\" + addon.addonId + AddonAndModConst.AddonZipExtension;
                    ZipArchiveEntry addonEntry = saveArchive.GetEntry(addonEntryPath);
                    addonEntry ??= saveArchive.GetEntry(addonEntryPath.Replace("\\", "/"));

                    // If true delete current version
                    if (addonEntry != null)
                    {
                        addonEntry.Delete();
                        entriesToUpdate.Add((newAddonPath, addonEntryPath));
                    }
                }

                // Replace all addons deleted by new version
                foreach ((string addonFile, string entryName) in entriesToUpdate)
                {
                    LogSuccess("Update " + addonFile + " -> " + savePath);
                    saveArchive.CreateEntryFromFile(addonFile, entryName);
                }
            }
            catch (Exception e)
            {
                LogError("Impossible to update save " + savePath + "\n\t" + e.Message);
                LogError("\t" + e.Message);
            }
        }

        /// <summary>
        /// Return addon description of an addon located at <paramref name="addonPath"/>.
        /// If the file don't exist or if there is an error, return a default Addon object.
        /// </summary>
        /// <param name="addonPath"></param>
        /// <returns></returns>
        private async Task<Addon> GetAddonDescriptionAsync(string addonPath)
        {
            if (!File.Exists(addonPath))
            {
                return new Addon();
            }

            Addon addon = null;
            string tmpData = Path.GetTempFileName();

            try
            {
                using ZipArchive addonArchive = ZipFile.Open(addonPath, ZipArchiveMode.Read);

                foreach (ZipArchiveEntry entry in addonArchive.Entries)
                {
                    if (entry.Name.EndsWith(".addon"))
                    {
                        entry.ExtractToFile(tmpData, true);

                        string data = await File.ReadAllTextAsync(tmpData);
                        addon = Newtonsoft.Json.JsonConvert.DeserializeObject<Addon>(data);

                        break;
                    }
                }
            }
            catch (Exception ex)
            {
                UnityEngine.Debug.LogError("Impossible to get addon description from " + addonPath);
                UnityEngine.Debug.LogException(ex);
            }

            try
            {
                if (File.Exists(tmpData))
                    File.Delete(tmpData);
            }
            catch (Exception ex)
            {
                UnityEngine.Debug.LogError("Impossible to delete temp file " + tmpData);
                UnityEngine.Debug.LogException(ex);
            }

            if (addon == null)
                addon = new();

            return addon;
        }

        public async Task UpdateSavesVersionAsync(IReadOnlyList<string> savePaths)
        {
            if (savePaths == null)
                return;

            ProgressUpdate(66f, "Start updating save version");

            int i = 0;
            string loaderVersion = new ConfigManagerZip().currentInOutVersion;

            foreach (string savePath in savePaths)
            {
                try
                {
                    ProgressUpdate(66f + (i * 33f / savePaths.Count), "Updating version of " + Path.GetFileName(savePath));

                    await Task.Run(() => UpdateSaveVersion(savePath, loaderVersion));

                    i++;
                }
                catch (Exception e)
                {
                    LogError("Impossible to update save version for " + savePath + " : ");
                    LogError("\t" + e.Message);
                }
            }
        }

        private void UpdateSaveVersion(string path, string loaderVersion)
        {
            if (!File.Exists(path))
                return;

            // Find main data file (depending on if the save was made before 2.10 or not)
            using ZipArchive saveArchive = ZipFile.Open(path, ZipArchiveMode.Update);
            string entryPath = "twins\\" + MemoryField.TWIN_NAME;
            string oldEntryPath = "twins\\" + MemoryField.OLD_TWIN_NAME;

            bool oldSystem = false;
            ZipArchiveEntry twinDataEntry = saveArchive.GetEntry(entryPath);
            twinDataEntry ??= saveArchive.GetEntry(entryPath.Replace("\\", "/"));

            if (twinDataEntry == null)
            {
                twinDataEntry = saveArchive.GetEntry(oldEntryPath);
                twinDataEntry ??= saveArchive.GetEntry(oldEntryPath.Replace("\\", "/"));
                oldSystem = true;
            }

            if (twinDataEntry == null)
                throw new Exception("Impossible to find scene description file in save " + path);

            string tempFilePath = Path.GetTempFileName();
            twinDataEntry.ExtractToFile(tempFilePath, true);
            string tempFile = File.ReadAllText(tempFilePath);
            string currentLoader = loaderVersion;

            // Write a new main data file (depending on if the save was made before 2.10 or not)
            if (!oldSystem)
            {
                string sketcherPattern = $"\"{nameof(TwinData.SceneData.SketcherVersion)}\": \"([^\"\"]*)\"";
                Match sketcherMatch = Regex.Match(tempFile, sketcherPattern);

                if (sketcherMatch.Success)
                    tempFile = tempFile.Replace(sketcherMatch.Value, $"\"{nameof(TwinData.SceneData.SketcherVersion)}\": \"" + SketcherVersion.VERSION + "\"");

                string loaderPattern = $"\"{nameof(TwinData.SceneData.Version)}\": \"([^\"\"]*)\"";
                Match loaderMatch = Regex.Match(tempFile, loaderPattern);

                if (loaderMatch.Success)
                    tempFile = tempFile.Replace(loaderMatch.Value, $"\"{nameof(TwinData.SceneData.Version)}\": \"" + currentLoader + "\"");
            }
            else
            {
                string loaderPattern = $"\"VERSION\":\"([^\"\"]*)\"";
                Match loaderMatch = Regex.Match(tempFile, loaderPattern);

                if (loaderMatch.Success)
                    tempFile = tempFile.Replace(loaderMatch.Value, $"\"VERSION\":\"" + currentLoader + "\"");
            }

            twinDataEntry.Delete();

            // Update save
            File.WriteAllText(tempFilePath, tempFile);

            saveArchive.CreateEntryFromFile(tempFilePath, !oldSystem ? entryPath : oldEntryPath);

            File.Delete(tempFilePath);
        }

        private void LogError(string message)
        {
            UnityEngine.Debug.LogError(message);
            this.logs.Add($"<color=red>>> {message}</color>\n");
        }

        private void LogSuccess(string message)
        {
            UnityEngine.Debug.Log(message);
            this.logs.Add($"<color=green>>> {message}</color>\n");
        }

        private void ProgressUpdate(float progressValue, string information)
        {
            this.progress.value = progressValue;
            this.progress.title = information;
        }

        private static string GetUniqueNameFileName(string path)
        {
            if (!File.Exists(path))
                return path;

            int count = 0;

            string extension = Path.GetExtension(path);
            string template = Path.Combine(Path.GetDirectoryName(path), Path.GetFileNameWithoutExtension(path));
            string tmp = template + BACKUP_SAVE_SUFFIX + extension;

            while (File.Exists(tmp))
            {
                tmp = template + BACKUP_SAVE_SUFFIX + count.ToString() + extension;
                ++count;
            }

            return tmp;
        }

        #endregion
    }
}