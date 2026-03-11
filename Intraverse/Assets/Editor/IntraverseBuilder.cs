using inetum.unityUtils;
using inetum.unityUtils.editor;
using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using umi3d;
using UnityEditor;
using UnityEngine;

public class IntraverseBuilder : InitedWindow<IntraverseBuilder>
{
    private const string filename = "IntraverseBuilderData";
    private ScriptableLoader<IntraverseBuilderData> data;

    private IntraverseVersionGui buildVersion;
    private IntraverseVersionGui loaderVersion;

    Regex versionReg;
    const string versionData = "VersionData";
    const string sketcherVersionFile = @"Scripts\Common\SketcherVersion.cs";
    const string versionPattern = "public const string VERSION = \"(.*?)\"";
    Regex LoaderReg;

    private const string LoaderData = "LoaderVersionData";
    private const string loaderVersionFile = @"\Scripts\Memory\DTMInOutCreator.cs";
    private const string loaderPattern = "public string currentInOutVersion = \"(.*)?\";";

    private string ChangeLogsTitle => $"<b>Sketcher {this.buildVersion.version} -  <i>{DateTime.Now.ToString("dd/MM/yyyy HH:mm")}</i></b>";
    private string ChangeLogs = "";
    private string ChangeLogsLoaderVersion => $"Compatible with Loader {this.loaderVersion.version}";
    private string ChangeLogsUmi3dVersion = $"Compatible with UMI3D SDK {UMI3DVersion.version}";

    private LogScrollView info;
    private bool isBuilding = false;
    private Vector2 scrollPosition;

    #region Run options;

    private bool generateDlls = true;
    private bool generateAddonProjectTemplate = true;
    private bool generateDocumentation = true;
    private bool updateStandardAssets = true;
    private bool cleanAll = true;
    private bool commit = true;
    private bool build = true;

    #endregion

    // Add menu named "My Window" to the Window menu
    [MenuItem("Sketcher/Build")]
    private static void Open()
    {
        OpenWindow();
    }

    protected override void Init()
    {
        versionReg = new Regex(versionPattern);

        string versionFilePath = System.IO.Path.Combine(Application.dataPath, sketcherVersionFile);
        string versionFileData = string.Empty;

        if (!File.Exists(versionFilePath))
            Debug.LogError($"Impossible to find file version {versionFilePath}.");
        else
            versionFileData = File.ReadAllText(versionFilePath);

        buildVersion = new IntraverseVersionGui(
            versionData,
            versionFilePath,
            "I.I.I.yyMMdd.HHmm",
            (text) =>
            {
                Match m = this.versionReg.Match(text);
                var old = m.Groups[1].Captures[0].Value;
                return old;
            },
            versionPattern,
            version => $"public const string VERSION = \"{version}\"",
            ("major", (old) => ResetVersion(old).major),
            ("minor", (old) => ResetVersion(old).minor),
            ("count", (old) => ResetVersion(old).count),
            ("date", (old) => ResetVersion(old).date),
            ("hour", (old) => ResetVersion(old).hour)
        );

        this.LoaderReg = new Regex(loaderPattern);

        this.loaderVersion = new IntraverseVersionGui(
            LoaderData,
            Application.dataPath + loaderVersionFile,
            "s",
                        (text) =>
                        {
                            Match m = LoaderReg.Match(text);
                            var old = m.Groups[1].Captures[0].Value;
                            return old;
                        },
                        loaderPattern,
                        version => "public string currentInOutVersion = \"" + version + "\";",
                        ("Version", old => old)
            );

        this.data = new ScriptableLoader<IntraverseBuilderData>(filename);
        this.info = new LogScrollView(this.data.data);

        RefreshBranch();
    }

    protected override void Draw()
    {
        GUI.enabled = !isBuilding && !Application.isPlaying;
        data.editor?.OnInspectorGUI();

        EditorGUILayout.BeginHorizontal();

        EditorGUILayout.LabelField("Current Branch");
        EditorGUILayout.LabelField(this.data.data.branch);
        if (GUILayout.Button("Refresh Branch"))
            RefreshBranch();

        EditorGUILayout.EndHorizontal();

        GUILayout.Label("Build Version", EditorStyles.boldLabel);
        this.buildVersion.Draw();

        GUILayout.Label("Loader Version", EditorStyles.boldLabel);
        this.loaderVersion.Draw();

        EditorGUILayout.Space();
        GUILayout.Label("Change logs", EditorStyles.boldLabel);
        EditorGUILayout.Space();

        EditorGUILayout.Separator();

        EditorGUILayout.LabelField(ChangeLogsTitle);
        EditorGUILayout.Space();
        if (GUILayout.Button("Generate ChangeLog"))
            GenerateChangelog();
        scrollPosition = EditorGUILayout.BeginScrollView(scrollPosition, GUILayout.MaxHeight(500));
        ChangeLogs = EditorGUILayout.TextArea(ChangeLogs, GUILayout.ExpandHeight(true));
        EditorGUILayout.EndScrollView();
        EditorGUILayout.LabelField(ChangeLogsLoaderVersion);
        EditorGUILayout.LabelField(this.ChangeLogsUmi3dVersion);
        EditorGUILayout.Separator();

        GUILayout.Label("Run options", EditorStyles.boldLabel);
        EditorGUILayout.Space();
        this.generateDlls = GUILayout.Toggle(this.generateDlls, "Generate DLLs");
        this.generateAddonProjectTemplate = GUILayout.Toggle(this.generateAddonProjectTemplate, "Generate Addon Project Template");
        this.generateDocumentation = GUILayout.Toggle(this.generateDocumentation, "Generate Documentation (User & Developer Manuals)");
        this.cleanAll = GUILayout.Toggle(this.cleanAll, $"Clean all");
        this.updateStandardAssets = GUILayout.Toggle(this.updateStandardAssets, "Update StandardAsset");
        this.commit = GUILayout.Toggle(this.commit, $"Commit on {data.data.branch}");
        this.build = GUILayout.Toggle(this.build, $"Build");

        EditorGUILayout.Space();
        if (GUILayout.Button("Run"))
        {
            Run();
        }

        GUI.enabled = true;
        this.info.Draw();
    }

    private async void Run()
    {
        this.isBuilding = true;
        this.info.Clear();

        try
        {
            string folderPath = "";
            if (this.generateDlls || this.generateAddonProjectTemplate || this.generateDocumentation)
            {
                folderPath = System.IO.Path.Combine(new FileInfo(data.data.InstallerFilePath).Directory.FullName, "Sketcher_" + buildVersion.version);

                if (!Directory.Exists(folderPath))
                    Directory.CreateDirectory(folderPath);
            }

            // 1. Run tests

            // 2. Generate DLLS 
            if (this.generateDlls)
                await GenerateDllsAsync(folderPath);

            // 3. Generate Addon Project Template
            if (this.generateAddonProjectTemplate)
                await GenerateAddonProjectTemplate(folderPath);

            // 4. Generate Addon Project Template
            if (this.generateDocumentation)
                await GenerateDocumentation(folderPath);

            // 6. Build
            if (this.build)
            {
                CleanComputeBuild(this.cleanAll, this.commit, true);
            }
            else if (this.updateStandardAssets)
            {
                CleanComputeBuild(false, false, false);
            }

            if (this.generateDocumentation || this.generateDlls)
            {
                Command.OpenFile(folderPath);
            }
        }
        catch (Exception e)
        {
            UnityEngine.Debug.LogException(e);
        }
        finally
        {

            isBuilding = false;
        }
    }

    private async Task GenerateDllsAsync(string targetDirectory)
    {
        this.info.NewTitle("Generate DLLs");

        try
        {
            await PackagesExporter.BuildDll();
            string dllFolder = System.IO.Path.Combine(Application.dataPath, "../", PackagesExporter.GetDLLFolder());

            string copyFolder = System.IO.Path.Combine(targetDirectory, "Dll/");
            if (!Directory.Exists(copyFolder))
                Directory.CreateDirectory(copyFolder);

            await Task.Run(() => CopyFilesRecursively(dllFolder, copyFolder));
        }
        catch (Exception ex)
        {
            this.info.NewError("Impossible to generate DLLs " + ex.Message);
        }
    }

    private const string LOCAL_PROJECT_TEMPLATE = "../../Addon Project Template";

    private const string LOCAL_PROJECT_TEMPLATE_DLL_FOLDER = LOCAL_PROJECT_TEMPLATE + "/Assets/Dependencies/Dll/";
    private const string LOCAL_PROJECT_TEMPLATE_UI_FOLDER = LOCAL_PROJECT_TEMPLATE + "/Assets/Dependencies/UI/";

    private async Task GenerateAddonProjectTemplate(string targetDirectory)
    {
        info.NewTitle("Generate Addon Project Template");

        try
        {
            string fullLocalProjectTemplateDLLFolder = System.IO.Path.Combine(Application.dataPath, LOCAL_PROJECT_TEMPLATE_DLL_FOLDER);
            string fullLocalProjectTemplateUIFolder = System.IO.Path.Combine(Application.dataPath, LOCAL_PROJECT_TEMPLATE_UI_FOLDER);

            if (!Directory.Exists(fullLocalProjectTemplateDLLFolder))
                Directory.CreateDirectory(fullLocalProjectTemplateDLLFolder);

            if (!Directory.Exists(fullLocalProjectTemplateUIFolder))
                Directory.CreateDirectory(fullLocalProjectTemplateUIFolder);

            // 1. Copy Dlls
            await PackagesExporter.BuildDll();

            string dllFolder = System.IO.Path.Combine(Application.dataPath, "../", PackagesExporter.GetDLLFolder());

            await Task.Run(() => CopyFilesRecursively(dllFolder, fullLocalProjectTemplateDLLFolder));

            // 2. Copy UI Resource

            string basePath = Directory.GetParent(Application.dataPath).FullName;
            string componentPreLoaderBaseUIPath = System.IO.Path.Combine(basePath, ComponentPreLoaderEditor.COMPONENT_PRELOADER_UI_ASSET_PATH);
            string componentPreLoaderTargetUIPath = System.IO.Path.Combine(Application.dataPath, LOCAL_PROJECT_TEMPLATE, ComponentPreLoaderEditor.COMPONENT_PRELOADER_UI_ADDON_PATH);

            string componentPreLoaderBaseStylePath = System.IO.Path.Combine(basePath, ComponentPreLoaderEditor.COMPONENT_PRELOADER_STYLE_ASSET_PATH);
            string componentPreLoaderTargetStylePath = System.IO.Path.Combine(Application.dataPath, LOCAL_PROJECT_TEMPLATE, ComponentPreLoaderEditor.COMPONENT_PRELOADER_STYLE_ADDON_PATH);

            try
            {
                File.Copy(componentPreLoaderBaseUIPath, componentPreLoaderTargetUIPath, true);
                File.Copy(componentPreLoaderBaseStylePath, componentPreLoaderTargetStylePath, true);
            }
            catch (Exception ex)
            {
                Debug.LogException(ex);
            }

            // 3. Generate zip file
            string fullLocalProjectTemplateFolder = System.IO.Path.Combine(Application.dataPath, LOCAL_PROJECT_TEMPLATE);
            string destinationFolder = System.IO.Path.Combine(targetDirectory, "Addon Project Template.zip");

            info.NewTitle("Generating Addon Project Template to " + destinationFolder);

            if (File.Exists(destinationFolder))
                File.Delete(destinationFolder);

            await Task.Run(() => ZipFile.CreateFromDirectory(fullLocalProjectTemplateFolder, destinationFolder, System.IO.Compression.CompressionLevel.Optimal, true));
        }
        catch (Exception ex)
        {
            info.NewError("Impossible to generate Project Addon Template " + ex.Message);
        }
    }

    private async Task GenerateDocumentation(string targetDirectory)
    {
        info.NewTitle("Generate Documentation : start");

        try
        {
            await IntraverseDocumentationGenerator.GenerateAsync(buildVersion.version, System.IO.Path.Combine(targetDirectory));
        }
        catch (Exception ex)
        {
            info.NewError("Impossible to generate documentation : " + ex.Message);
        }

        info.NewTitle("Generate Documentation : end");
    }

    private async void CleanComputeBuild(bool cleanAll, bool commit, bool build)
    {
        this.isBuilding = true;
        try
        {
            this.info.Clear();

            this.info.NewTitle("Change log and Assets");
            this.info.NewLine("Write Change Log");

            WriteChangeLog();

            this.info.NewLine("Update Standard Asset");
            CleanAndCopyStandardAsset(cleanAll, this.data.data.BuildFolderPath);
            this.info.NewTitle("Update Installer");
            //update Setup
            (string path, string name) outputFile = Iscc.UpdateInstaller(data.data.InstallerFilePath, buildVersion.version, "Setup_Intraverse_(.*)?", $"Setup_Intraverse_{buildVersion.version}_{loaderVersion.version}");

            if (build)
            {
                string docFolder = System.IO.Path.Combine(data.data.BuildFolderPath, "Documentation");

                if (!Directory.Exists(docFolder))
                    Directory.CreateDirectory(docFolder);

                this.info.NewTitle("Build Sketcher");
                string text = this.info.text;
                // Build player.
                await Build(this.data.data.BuildFolderPath);
                ReInit();
                this.info.text = text;
                this.info.NewLine("Cleaning build");
                DeleteDoNotShipFolder(this.data.data.BuildFolderPath);
            }

            this.info.NewTitle("Creating Installer");
            //await Iscc.ExecuteISCC("C:/Program Files (x86)/Inno Setup 6/ISCC.exe", data.data.InstallerFilePath, info.NewLine, info.NewError);
            this.info.NewTitle("Skipped, you need to build the installer manually");

            if (commit)
            {
                this.info.NewTitle("Commit changes");
                await Git.CommitAllWithTag($"Build Sketcher v{this.buildVersion.version} {ChangeLogsLoaderVersion} {this.ChangeLogsUmi3dVersion}", this.buildVersion.version, $"{ChangeLogsLoaderVersion} {this.ChangeLogsUmi3dVersion}", this.info.NewLine, this.info.NewError);
            }
            //Open folder
            //Command.OpenFile(outputFile.path);
            Command.OpenFile(this.data.data.InstallerFilePath);
        }
        catch (Exception e)
        {
            UnityEngine.Debug.LogException(e);
        }

        isBuilding = false;
    }

    private async void RefreshBranch()
    {
        this.data.data.branch = await Git.GetBranchName();
    }

    async void GenerateChangelog()
    {
        ChangeLogs = "";

        string tag = await Git.GetLastTag();
        List<Git.Commit> commits = await Git.GetAllCommitSinceAndCast(tag);

        string para = @"##(?:\s*(?<title>[^\n]*)\s*(?<message>[^#]*))";
        Regex regex = new(para);

        List<PRMessage> pRMessages = new();
        foreach (var c in commits.Where(c => c.Title.StartsWith("Merged PR")))
        {
            PRMessage msg = new();
            var paragrafM = regex.Matches(c.Message);
            msg.Title = c.Title;
            foreach (Match paragraph in paragrafM)
            {
                if (!paragraph.Success)
                    continue;

                var title = paragraph.Groups["title"].Value;
                var content = paragraph.Groups["message"].Value;

                if (title == "Type of modifications")
                {
                    static PRMessage.MessageType MessageType(string content)
                    {
                        string[] lines = content.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);

                        PRMessage.MessageType type = PRMessage.MessageType.None;

                        foreach (string line in lines)
                        {
                            if (line.Contains("[x]") || line.Contains("[X]"))
                            {
                                if (line.Contains("Feature"))
                                {
                                    type |= PRMessage.MessageType.Feature;
                                }
                                else if (line.Contains("Bug fix"))
                                {
                                    type |= PRMessage.MessageType.Bug_fix;
                                }
                                else if (line.Contains("Documentation"))
                                {
                                    type |= PRMessage.MessageType.Documentation;
                                }
                            }
                        }
                        return type;
                    }

                    msg.Type = MessageType(content);

                }
                else if (title == "Sketcher modifications")
                {
                    msg.SketcherModifications.AddRange(
                        content.Split(new[] { "\r\n", "\r", "\n" }, StringSplitOptions.None)
                        .Select(l => l?.Trim())
                        .Where(l => !string.IsNullOrEmpty(l))
                        .Select(l => "  - " + l.TrimStart(' ').TrimStart('-').TrimStart(' ')));
                }
                else if (title == "Sketcher API modifications")
                {
                    msg.APIModifications.AddRange(
                        content.Split(new[] { "\r\n", "\r", "\n" }, StringSplitOptions.None)
                        .Select(l => l?.Trim())
                        .Where(l => !string.IsNullOrEmpty(l))
                        .Select(l => "  - " + l.TrimStart(' ').TrimStart('-').TrimStart(' ')));
                }
                else if (title == "Other information")
                {

                }

            }
            pRMessages.Add(msg);
        }


        static string MessageTypeToString(PRMessage.MessageType messageType)
        {
            if (messageType == PRMessage.MessageType.None)
            {
                return "None";
            }

            var parts = new System.Collections.Generic.List<string>();

            if (messageType.HasFlag(PRMessage.MessageType.Feature))
            {
                parts.Add(nameof(PRMessage.MessageType.Feature));
            }
            if (messageType.HasFlag(PRMessage.MessageType.Bug_fix))
            {
                parts.Add(nameof(PRMessage.MessageType.Bug_fix));
            }
            if (messageType.HasFlag(PRMessage.MessageType.Documentation))
            {
                parts.Add(nameof(PRMessage.MessageType.Documentation));
            }

            return "[" + string.Join("|", parts) + "]";
        }
        //ChangeLogs = commits.Where(c => c.Title.StartsWith("Merged PR")).Select(c => c.Message).Aggregate("", (a, b) => a + "\n" + b);

        string sketch = "";
        string bug = "";
        string doc = "";
        string none = "";
        string api = "";

        foreach (var m in pRMessages)
        {
            if (m.Type == PRMessage.MessageType.Feature)
                foreach (var sm in m.SketcherModifications)
                    sketch += "\n " + sm;
            else if (m.Type == PRMessage.MessageType.Bug_fix)
                foreach (var sm in m.SketcherModifications)
                    bug += "\n " + sm;
            else if (m.Type == PRMessage.MessageType.Documentation)
                foreach (var sm in m.SketcherModifications)
                    bug += "\n " + sm;
            else
                foreach (var sm in m.SketcherModifications)
                    none += "\n " + MessageTypeToString(m.Type) + sm + $" [{m.Title}]";
            foreach (var sm in m.APIModifications)
                api += "\n " + sm;
        }

        ChangeLogs += $"Features\n{sketch}\n\n" +
            $"Bug\n{bug}\n\n" +
            $"API\n{api}\n\n" +
            $"Documentation\n{doc}\n\n";

        if (!string.IsNullOrEmpty(none))
            ChangeLogs += $"None\n{none}\n\n";
    }

    class PRMessage
    {
        [Flags]
        public enum MessageType
        {
            None = 0,
            Feature = 1,
            Bug_fix = 2,
            Documentation = 4
        }
        public string Title { get; set; }
        public MessageType Type { get; set; }
        public List<string> SketcherModifications { get; set; } = new();
        public List<string> APIModifications { get; set; } = new();

    }

    void DeleteDoNotShipFolder(string path)
    {
        var folders = Directory.GetDirectories(path, "*", SearchOption.TopDirectoryOnly);
        foreach (var f in folders)
        {
            if (f.Split('\\').Last().Contains("DoNotShip"))
                Directory.Delete(f, true);
        }
    }

    #region OnGUI Utils

    private (int major, int minor, int count, string date, string hour) ResetVersion(string old)
    {
        string[] v = old.Split('.');
        int major = 0, minor = 0, count = 0;
        string date = string.Empty;
        string hour = string.Empty;

        if (v.Length >= 5)
        {
            int.TryParse(v[0], out major);
            int.TryParse(v[1], out minor);
            int.TryParse(v[2], out count);

            date = v[3];
            hour = v[4];
        }

        return (major, minor, count, date, hour);
    }

    #endregion

    #region BuildUtils

    private static void CopyFilesRecursively(string sourcePath, string targetPath)
    {
        //Now Create all of the directories
        foreach (string dirPath in Directory.GetDirectories(sourcePath, "*", SearchOption.AllDirectories))
        {
            Directory.CreateDirectory(dirPath.Replace(sourcePath, targetPath));
        }

        //Copy all the files & Replaces any files with the same name
        foreach (string newPath in Directory.GetFiles(sourcePath, "*.*", SearchOption.AllDirectories))
        {
            File.Copy(newPath, newPath.Replace(sourcePath, targetPath), true);
        }
    }

    private void WriteChangeLog()
    {
        this.buildVersion.UpdateVersion();
        this.loaderVersion.UpdateVersion();

        File.WriteAllText(Application.dataPath + "/../StandardAssets/Changelog/" + this.buildVersion.version + ".txt", $"{ChangeLogsTitle}\n \n{this.ChangeLogs} \n{ChangeLogsLoaderVersion} \n{this.ChangeLogsUmi3dVersion}");
    }

    private void CleanAndCopyStandardAsset(bool cleanAll, string buildFolder)
    {
        string stdPAth = buildFolder + "/StandardAssets";
        //clean folder
        if (cleanAll)
        {
            if (Directory.Exists(buildFolder))
                Directory.Delete(buildFolder, true);
            Directory.CreateDirectory(buildFolder);
        }
        else
        {
            if (Directory.Exists(stdPAth))
                Directory.Delete(stdPAth, true);
        }

        //create folder and copy StandardAssets
        Directory.CreateDirectory(stdPAth);
        CopyFilesRecursively(Application.dataPath + "/../StandardAssets", stdPAth);

        //copy license
        File.Copy(this.data.data.LicenseFilePath, buildFolder + "/license.txt", true);
    }

    private async Task Build(string buildFolder)
    {
        string[] levels = new string[] { "Assets/Scenes/MainScene.unity" };
        BuildPipeline.BuildPlayer(levels, buildFolder + "/Sketcher.exe", BuildTarget.StandaloneWindows64, BuildOptions.None);

        while (BuildPipeline.isBuildingPlayer)
            await Task.Yield();
    }
    #endregion
}

internal class IntraverseVersionGui : inetum.unityUtils.editor.VersionGUI
{
    public IntraverseVersionGui(string data, string filePath, string format, Func<string, string> oldVersion, string pattern, Func<string, string> replacement, params (string name, Func<string, object> resetValue)[] datas)
        : base(data, filePath, format, oldVersion,
        (text, version) =>
            {

                text = Regex.Replace(text, pattern, replacement(version));
                return text;
            }
        , datas)
    {
    }
}