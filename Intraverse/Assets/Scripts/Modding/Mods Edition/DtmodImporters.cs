#if UNITY_EDITOR
using inetum.unityUtils.editor;
using Newtonsoft.Json;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using UnityEditor;
using UnityEditor.AssetImporters;
using UnityEngine;
using Path = System.IO.Path;

namespace Dreamtime.Modding.Edition
{

    [CustomEditor(typeof(DtmodImporters))]
    [CanEditMultipleObjects]
    public class DtmodImporterEditor : ScriptedImporterEditor
    {
        // Stored SerializedProperty to draw in OnInspectorGUI.
        private SerializedProperty DtmodProperty;
        private SerializedProperty AddonProperty;
        private SerializedProperty ModsProperty;
        private SerializedProperty dllsProperty;

        public override void OnEnable()
        {
            base.OnEnable();
            // Once in OnEnable, retrieve the serializedObject property and store it.
            this.DtmodProperty = this.serializedObject.FindProperty("Dtmod");

            if (this.DtmodProperty != null)
            {
                var obj = this.DtmodProperty.objectReferenceValue as DtmodScriptable;
                var so = new SerializedObject(obj);

                this.AddonProperty = so.FindProperty("Addon");
                this.ModsProperty = so.FindProperty("Mods");
                this.dllsProperty = so.FindProperty("Dlls");
            }
        }

        public override void OnInspectorGUI()
        {
            // Update the serializedObject in case it has been changed outside the Inspector.
            this.serializedObject.Update();
            // Draw the boolean property.
            GUI.enabled = true;
            if (this.AddonProperty != null)
                ListReadOnlyDisplayer.Display(this.AddonProperty);
            if (this.ModsProperty != null)
                ListReadOnlyDisplayer.Display(this.ModsProperty);
            if (this.dllsProperty != null)
                ListReadOnlyDisplayer.Display(this.dllsProperty);

            // Apply the changes so Undo/Redo is working
            this.serializedObject.ApplyModifiedProperties();
            // Call ApplyRevertGUI to show Apply and Revert buttons.
            ApplyRevertGUI();
        }
    }

    [ScriptedImporter(1, AddonAndModConst.AddonZipExtension)]
    public class DtmodImporters : ScriptedImporter
    {

        public DtmodScriptable Dtmod;

        public override void OnImportAsset(AssetImportContext ctx)
        {
            this.Dtmod = ScriptableObject.CreateInstance<DtmodScriptable>();

            string path = inetum.unityUtils.systemIO.Path.Combine(Path.GetDirectoryName(ctx.assetPath), Path.GetFileNameWithoutExtension(ctx.assetPath)) + ".asset";

            Unity.EditorCoroutines.Editor.EditorCoroutineUtility.StartCoroutine(Import(ctx, ctx.assetPath, this.Dtmod, () =>
             {
                 /*Texture2D icon = AddonManagerWindow.getAddonTexture(); // Choose your icon here
                 ctx.AddObjectToAsset("scriptable", Dtmod, icon); // Pass your icon here
                 ctx.SetMainObject(Dtmod);*/

                 AssetDatabase.CreateAsset(this.Dtmod, path);
                 Selection.activeObject = this.Dtmod;
             }), this);
        }

        public static IEnumerator Import(AssetImportContext ctx, string path, DtmodScriptable asset, Action onSuccess)
        {
            asset.Mods.Clear();
            path = Path.GetFullPath(path);
            string folder = inetum.unityUtils.systemIO.Path.Combine(Path.GetDirectoryName(path), Path.GetFileNameWithoutExtension(path), "/");

            if (File.Exists(path))
            {
                if (path.EndsWith(AddonAndModConst.AddonZipExtension, StringComparison.Ordinal))
                {
                    var dlls = new List<ZipArchiveEntry>();

                    using (ZipArchive archive = ZipFile.OpenRead(path))
                    {
                        foreach (ZipArchiveEntry entry in archive.Entries)
                        {
                            if (entry.FullName.EndsWith(AddonAndModConst.AddonExtension, StringComparison.OrdinalIgnoreCase))
                            {
                                using (var reader = new StreamReader(entry.Open()))
                                {
                                    string s = reader.ReadToEnd();
                                    asset.Addon = JsonConvert.DeserializeObject<Dreamtime.Modding.Addon>(s);
                                }
                            }
                            else if (entry.FullName.EndsWith(AddonAndModConst.modExtension, StringComparison.OrdinalIgnoreCase))
                            {
                                using (var reader = new StreamReader(entry.Open()))
                                {
                                    string s = reader.ReadToEnd();
                                    Modding.Mod m = JsonConvert.DeserializeObject<Dreamtime.Modding.Mod>(s, new JsonSerializerSettings
                                    {
                                        TypeNameHandling = TypeNameHandling.All
                                    });

                                    asset.Mods.Add(m);
                                }
                            }
                            else if (entry.FullName.EndsWith(AddonAndModConst.dllExtension, StringComparison.OrdinalIgnoreCase))
                            {
                                dlls.Add(entry);
                            }
                        }

                        FilesUtils.ClearOrCreateDirectory(folder);

                        IProgress<long> dllProgress = new Progress<long>(count =>
                        {

                        });

                        asset.Dlls.Clear();

                        float nextTimeCheck = Time.realtimeSinceStartup + DigitalTwinMaker.TwinPlayer.timeStuckOnCoroutine;

                        yield return FilesUtils.UnzipEntries(dlls, path, folder, dllProgress, (lst) => asset.Dlls.AddRange(lst), null, nextTimeCheck, false);

                        onSuccess?.Invoke();
                    }
                }
            }
            else
                Debug.Log($"file do not exist {path}");
        }
    }
}
#endif