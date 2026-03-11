#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace Dreamtime.Modding.Edition
{
    [CustomEditor(typeof(Addon))]
    public class AddonEditor : Editor
    {
        private void OnEnable()
        {
            var addon = (Addon)target;
            ComputeAssemblyList(addon);
            ComputeModsList(addon);
            ComputeAssetsList(addon);
        }

        public override void OnInspectorGUI()
        {
            try
            {
                var addon = (Addon)target;
                SeekFolder(addon);
                // Starts a horizontal group
                GUILayout.BeginHorizontal("box");

                if (GUILayout.Button("Build", GUILayout.Width(100))) { Build(addon, false); }

                if (GUILayout.Button("Build (Debug)", GUILayout.Width(100)))
                {
                    Build(addon, true);

                    Debug.Log("This mod was build in debug mode. Only use it for development purposes, to release an addon use the default Build button.");
                }

                if (Directory.Exists(addon.outputdirectory))
                {
                    if (GUILayout.Button("Clean", GUILayout.Width(100))) { CleanBuild(addon); }
                }
                else
                {
                    GUI.enabled = false;
                    GUILayout.Button("Clean", GUILayout.Width(100));
                    GUI.enabled = true;
                }

                GUILayout.EndHorizontal();

                GUILayout.Space(20f);

                //Called whenever the inspector is drawn for this object.
                DrawDefaultInspector();

                GUILayout.Space(20f);

                GUILayout.BeginHorizontal("box");
                GUILayout.Label("ASSEMBLIES");
                if (GUILayout.Button("refresh", GUILayout.Width(100)))
                {
                    ComputeAssemblyList(addon);
                }
                GUILayout.EndHorizontal();
                GUILayout.Space(5f);

                string path = addon != null ? AssetDatabase.GetAssetPath(addon) : null;
                if (path != null && path != "")
                    path = Path.GetDirectoryName(path);

                foreach (AssemblyDescription asm in addon.assemblies)
                    if (GUILayout.Button(" - " + asm.pathInAddon, ButtonAsLable()))
                    {
                        if (path != null && path != "")
                        {
                            UnityEngine.Object obj = AssetDatabase.LoadAssetAtPath<UnityEngine.Object>(inetum.unityUtils.Path.Combine(path, asm.pathInAddon));
                            if (obj)
                                Selection.activeObject = obj;
                        }
                    }

                GUILayout.BeginHorizontal("box");
                GUILayout.Label("MODS");
                if (GUILayout.Button("detect mods", GUILayout.Width(100)))
                {
                    ComputeModsList(addon);
                }
                GUILayout.EndHorizontal();
                GUILayout.Space(5f);
                if (GUILayout.Button(" - " + addon.GetResources().modId, ButtonAsLable())) { Selection.activeObject = addon; }
                foreach (Mod mod in addon.mods)
                    if (GUILayout.Button(" - " + mod.Id, ButtonAsLable())) { Selection.activeObject = mod; }

                GUILayout.BeginHorizontal("box");
                GUILayout.Label("Assets");
                if (GUILayout.Button("detect Assets", GUILayout.Width(100)))
                {
                    ComputeAssetsList(addon);
                }
                GUILayout.EndHorizontal();
                GUILayout.Space(5f);
                foreach (UnityEngine.Object asset in addon.assets)
                    if (GUILayout.Button(" - " + Path.GetFileName(AssetDatabase.GetAssetPath(asset)), ButtonAsLable())) { Selection.activeObject = asset; }

            }
            catch (Exception e)
            {
                UnityEngine.Debug.Log($"An error occured {e}");
            }
        }

        public void CleanBuild(Addon addon)
        {
            addon.OnValidate();
            ComputeAssemblyList(addon);
            FilesUtils.ClearDir(addon.outputdirectory);
        }

        private GUIStyle ButtonAsLable()
        {
            var s = new GUIStyle();
            RectOffset b = s.border;
            b.left = 0;
            b.top = 0;
            b.right = 0;
            b.bottom = 0;
            s.normal.textColor = Color.white;
            s.hover.textColor = Color.cyan;
            return s;
        }

        public void SeekFolder(Addon addon)
        {
            string path = AssetDatabase.GetAssetPath(addon);
            if (path != null && path != "")
            {
                string dir = Path.GetDirectoryName(path) + "/Bundles";

                //Create if needed /Bundles
                if (!Directory.Exists(dir))
                {
                    Directory.CreateDirectory(dir);
                    AssetDatabase.Refresh();
                }
            }
        }

        public void Build(Addon addon, bool addSymbol)
        {
            addon.OnValidate();
            ComputeAssemblyList(addon);
            FilesUtils.ClearOrCreateDirectory(addon.outputdirectory);
            string rawPath = addon.outputdirectory + "/tmp";
            string zipPath = addon.outputdirectory + "/" + addon.name + AddonAndModConst.AddonZipExtension;
            string bundlePath = rawPath + "/" + AddonAndModConst.BundleEntry;
            string DataPath = addon.resourcesDirectory;
            string zipDataPath = AddonAndModConst.DataEntry;

            Directory.CreateDirectory(rawPath);

            ComputeModsList(addon);
            ComputeAssetsList(addon);
            //Compile bundles
            BuildBundles(addon, bundlePath);

            //Export DLLs
            AssemblyUtils.ExportAssembliesTo(addon.assemblies.Select(a => a.name).ToArray(), rawPath, addSymbol, false);

            //Add dependencies DLL
            ComputeDependenciesDLL(addon, rawPath);

            //Export Data
            bool ExportData = addon.resourcesDirectory != null && addon.resourcesDirectory != "";

            //TODO Copy UMI3D resources e.g. ./data/..../ 
            using (var fs = new FileStream(zipPath, FileMode.Create))
            using (var zip = new ZipArchive(fs, ZipArchiveMode.Create))
            {
                FilesUtils.WriteDirInZipArchive(zip, rawPath, "", new List<string>() { ".manifest" });
                if (ExportData)
                    FilesUtils.WriteDirInZipArchive(zip, DataPath, zipDataPath);
                ZipArchiveEntry addonEntry = zip.CreateEntry(addon.addonId + AddonAndModConst.AddonExtension);
                using (var writer = new StreamWriter(addonEntry.Open()))
                {
                    writer.Write(addon.Serialize());
                }
                ComputeMods(zip, addon.mods, addon.GetResources());
            }
            CleanBundles(addon);
            FilesUtils.ClearDir(rawPath);
            Debug.Log("Addon building finished");
            EditorUtility.RevealInFinder(addon.outputdirectory);
        }

        private void ComputeMods(ZipArchive zip, List<Mod> mods, Modding.ResourcesMod resourcesMod)
        {
            {
                ZipArchiveEntry modEntry = zip.CreateEntry(resourcesMod.modId + AddonAndModConst.modExtension);
                using (var writer = new StreamWriter(modEntry.Open()))
                {
                    writer.Write(resourcesMod.ToJson());
                }
            }
            foreach (Mod mod in mods)
            {
                ZipArchiveEntry modEntry = zip.CreateEntry(mod.Id + AddonAndModConst.modExtension);
                using (var writer = new StreamWriter(modEntry.Open()))
                {
                    writer.Write(mod.Serialize());
                }
            }
        }

        public void ComputeAssemblyList(Addon addon)
        {
            //Get addon path in project
            string path = AssetDatabase.GetAssetPath(addon);
            if (path != null && path != "")
            {
                string dir = Path.GetDirectoryName(path);

                //List AssemblyDefinition in that directory
                IEnumerable<string> assemblies = Directory.EnumerateFiles(dir, "*.asmdef", SearchOption.AllDirectories);

                //Convert it to an 
                addon.assemblies.Clear();
                foreach (string file in assemblies)
                {
                    string assemblyPath = FilesUtils.GetRelativePath(Path.GetFullPath(file), Path.GetFullPath(dir));

                    //var AssemblyInporter = AssetImporter.GetAtPath(file) as UnityEditorInternal.AssemblyDefinitionImporter;
                    addon.assemblies.Add(
                        new AssemblyDescription()
                        {
                            name = Path.GetFileNameWithoutExtension(assemblyPath),
                            pathInAddon = assemblyPath
                        });
                }
            }
        }

        public static void ComputeModsList(Addon addon)
        {
            //Get addon path in project
            string path = AssetDatabase.GetAssetPath(addon);
            if (path != null && path != "")
            {
                string dir = Path.GetDirectoryName(path);

                IEnumerable<string> modguids = AssetDatabase.FindAssets($"t:{typeof(Mod)}", new[] { dir });

                //Convert it to an 
                addon.mods.Clear();
                foreach (string guid in modguids)
                {
                    Mod mod = AssetDatabase.LoadAssetAtPath<Mod>(AssetDatabase.GUIDToAssetPath(guid));
                    addon.mods.Add(mod);
                    mod.addon = addon;
                }
            }
        }

        /// <summary>
        /// Copies all dlls required for the addon in the exported addon.
        /// </summary>
        /// <param name="addon"></param>
        /// <param name="rawPath"></param>
        public static void ComputeDependenciesDLL(Addon addon, string rawPath)
        {
            string path = AssetDatabase.GetAssetPath(addon);

            if (path != null && path != "")
            {
                string dir = Path.GetDirectoryName(path);
                CopyDLLRecursively(dir, rawPath);
            }
        }

        private static void CopyDLLRecursively(string directoryPath, string rawPath)
        {
            if (Directory.Exists(directoryPath))
            {
                foreach (var file in Directory.GetFiles(directoryPath))
                {
                    if (Path.GetExtension(file).ToString().ToLower() == ".dll")
                    {
                        try
                        {
                            File.Copy(file, rawPath + "/" + Path.GetFileName(file));
                        }
                        catch (Exception e)
                        {
                            Debug.LogError("Impossible to copy dll " + e);
                        }

                    }
                }

                foreach (var subDir in Directory.GetDirectories(directoryPath))
                {
                    CopyDLLRecursively(subDir, rawPath);
                }
            }
        }

        private static IEnumerable<T> GetField<T>(object obj)
        {
            if (obj == null) yield break;
            Type modType = obj.GetType();
            foreach (System.Reflection.FieldInfo field in modType.GetFields())
            {
                object cur = field.GetValue(obj);
                if (cur == obj) continue;
                if (field.FieldType == typeof(T))
                {
                    var bp = (T)cur;
                    if (bp != null)
                        yield return bp;
                }
                else if (cur != null)
                {
                    foreach (T child in GetField<T>(cur))
                    {
                        yield return child;
                    }
                }
            }
            yield break;
        }

        public static void ComputeAssetsList(Addon addon)
        {
            addon.assets.Clear();
            addon.assets.AddRange(addon.GetModAssets());

            foreach (Mod mod in addon.mods)
            {
                IEnumerable<UnityEngine.Object> l = mod.GetModAssets().Where(a => a != null);
                if (l.Count() > 0)
                    addon.assets.AddRange(l);
            }
        }

        public static void BuildBundles(Addon addon, string outputDir)
        {
            // Get asset bundle names from selection
            FilesUtils.ClearOrCreateDirectory(outputDir);
            AssetBundleBuild[] builds = GetAssetBundleBuilds(addon);
            if (builds != null)
            {
                BuildPipeline.BuildAssetBundles(outputDir, builds, BuildAssetBundleOptions.None, BuildTarget.StandaloneWindows);
            }
        }

        public static void CleanBundles(Addon addon)
        {
            foreach (string assetPath in addon.assets.Select(a => AssetDatabase.GetAssetPath(a)))
            {
                var importer = AssetImporter.GetAtPath(assetPath);

                if (importer == null)
                {
                    continue;
                }
                importer.assetBundleName = "a"; // variant can't be set if name is null.
                importer.assetBundleVariant = null;
                importer.assetBundleName = null;

            }
        }

        private struct BundleInfo
        {
            public string bundleName;
            public string bundleVariant;
            public string bundleFullName;

            public BundleInfo(string bundleName, string bundleVariant, string bundleFullName)
            {
                this.bundleName = bundleName;
                this.bundleVariant = bundleVariant;
                this.bundleFullName = bundleFullName;
            }
        }

        public static AssetBundleBuild[] GetAssetBundleBuilds(Addon addon)
        {
            //Get addon path in project
            string path = AssetDatabase.GetAssetPath(addon);
            if (path != null && path != "")
            {
                string dir = Path.GetDirectoryName(path);
                string bundleDir = dir + "/Bundles";
                int bundleDirCount = bundleDir.Replace('\\', '/').Split('/').Count();
                //Get all Assets' names in /Bundles
                string[] assets = Directory.GetFiles(bundleDir, "*", SearchOption.AllDirectories);

                //Convert Asset Bundles to AssetBundleBuilds
                var assetBundleBuilds = new List<AssetBundleBuild>();
                var processedBundles = new HashSet<string>();
                var infos = new List<BundleInfo>();
                foreach (string assetPath in addon.assets.Select(a => AssetDatabase.GetAssetPath(a)))
                {
                    var importer = AssetImporter.GetAtPath(assetPath);

                    if (importer == null)
                    {
                        continue;
                    }
                    string folder = Path.GetDirectoryName(assetPath).Replace('\\', '/');
                    string id = addon?.addonId?.Replace('.', '_');
                    int folderCount = folder.Split('/').Count();
                    if (folderCount <= bundleDirCount)
                        folder = id;
                    else
                        folder = folder.Split('/').Skip(bundleDirCount).Aggregate(id, (a, b) => $"{a}_{b}");
                    folder = folder.ToLower();
                    // Get asset bundle name & variant
                    string assetBundleName = folder;
                    importer.assetBundleName = assetBundleName;

                    string assetBundleVariant = importer.assetBundleVariant;
                    string assetBundleFullName = string.IsNullOrEmpty(assetBundleVariant) ? assetBundleName : assetBundleName + "." + assetBundleVariant;

                    // Only process assetBundleFullName once. No need to add it again.
                    if (processedBundles.Contains(assetBundleFullName))
                    {
                        continue;
                    }
                    processedBundles.Add(assetBundleFullName);
                    infos.Add(new BundleInfo(assetBundleName, assetBundleVariant, assetBundleFullName));
                }

                foreach (BundleInfo info in infos)
                {
                    //Create build
                    var build = new AssetBundleBuild
                    {
                        assetBundleName = info.bundleName,
                        assetBundleVariant = info.bundleVariant,
                        assetNames = AssetDatabase.GetAssetPathsFromAssetBundle(info.bundleName)
                    };
                    assetBundleBuilds.Add(build);

                }
                return assetBundleBuilds.ToArray();
            }
            return null;
        }
    }
}
#endif