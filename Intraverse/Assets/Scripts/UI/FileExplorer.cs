using SFB;
using System;
using System.IO;
using System.Linq;
using UnityEngine;

namespace Intraverse.UI
{
    /// <summary>
    /// A class top manage a file explorer popup.
    /// </summary>
    public static class FileExplorer
    {
        public static readonly string[] SAVE_EXTENSION = new string[] { "dtm", "xrs" };

        public const string SAVE_FOLDER_KEY = "Sketcher.FileExplorer.SaveFolder";

        public const string RESOURCE_FOLDER_KEY = "Sketcher.AssetsPanel.ImportResource";

        public const string GRAPH_FOLDER_KEY = "Sketcher.AssetsPanel.ImportExportGraph";
        /// <summary>
        /// Represents a type of file.
        /// Example { fileTypeName = "Image Files", extensions = { "png", "jpg", "jpeg" }
        /// </summary>
        public class FileExtension
        {
            /// <summary>
            /// Ex : "Image Files"
            /// </summary>
            public string fileTypeName;

            /// <summary>
            /// Ex : { "png", "jpg", "jpeg" }
            /// </summary>
            public string[] extensions;
        }

        public static void OpenSaveFileAsync(string title, Action<string[]> callback)
        {
            OpenFileAsync(title, SAVE_FOLDER_KEY, false, callback, new FileExtension[]
            {
                new() { fileTypeName = "Sketcher scenario", extensions = SAVE_EXTENSION }
            });
        }

        /// <summary>
        /// Open a file explorer to select some files
        /// </summary>
        /// <param name="title">Popup title</param>
        /// <param name="key">File explorer with same key will open in the same directory</param>
        /// <param name="multiSelection"></param>
        /// <param name="callback"></param>
        /// <param name="extensionFilters"></param>
        public static void OpenFileAsync(string title, string key, bool multiSelection, Action<string[]> callback, FileExtension[] extensionFilters = null)
        {
            string folder = "";

            if (PlayerPrefs.HasKey(key) && Directory.Exists(PlayerPrefs.GetString(key)))
            {
                folder = PlayerPrefs.GetString(key);
            }

            if (extensionFilters is null || extensionFilters.Length == 0)
            {
                StandaloneFileBrowser.OpenFilePanelAsync(title, folder, "", multiSelection, (string[] paths) =>
                {
                    OnOpenFileSuccess(paths, callback, key);
                });
            }
            else
            {
                ExtensionFilter[] exts = extensionFilters.Select(ex => new ExtensionFilter(ex.fileTypeName, ex.extensions)).ToArray();

                StandaloneFileBrowser.OpenFilePanelAsync(title, folder, exts, multiSelection, (string[] paths) =>
                {
                    OnOpenFileSuccess(paths, callback, key);
                });
            }
        }

        private static void OnOpenFileSuccess(string[] paths, Action<string[]> callback, string key)
        {
            if (paths.Length > 0 && File.Exists(paths[0]))
            {
                PlayerPrefs.SetString(key, new FileInfo(paths[0]).Directory.FullName);
                PlayerPrefs.Save();
            }

            callback?.Invoke(paths);
        }

        public static void SaveFileAsync(string title, string key, string extension, Action<string> callback)
        {
            string folder = "";

            if (PlayerPrefs.HasKey(key) && Directory.Exists(PlayerPrefs.GetString(key)))
            {
                folder = PlayerPrefs.GetString(key);
            }

            StandaloneFileBrowser.SaveFilePanelAsync(title, folder, "", extension, (path) =>
            {
                if (!string.IsNullOrWhiteSpace(path))
                {
                    PlayerPrefs.SetString(key, new FileInfo(path).Directory.FullName);
                    PlayerPrefs.Save();
                }

                callback?.Invoke(path);
            });
        }
    }
}
