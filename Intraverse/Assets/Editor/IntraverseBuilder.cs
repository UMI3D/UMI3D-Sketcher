using inetum.unityUtils;
using inetum.unityUtils.editor;
using Intraverse.GraphEditor.Implementation.Editor;
using System;
using System.IO;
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

    private Regex XMLreg;

    private const string XMLData = "VersionData";
    private const string UI_MainMenuXMLFile = @"\Scripts\UI\UXML\UI_MainMenu.uxml";
    private const string XMLpattern = "<ui:Label text=\\\"(.*)?\\\" display-tooltip-when-elided=\\\"true\\\" name=\\\"version-number\\\"";

    private Regex LoaderReg;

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

    private bool runTests = false;
    private bool generateDlls = true;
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
        this.XMLreg = new Regex(XMLpattern);

        this.buildVersion = new IntraverseVersionGui(
            XMLData,
            Application.dataPath + UI_MainMenuXMLFile,
            "I.I.I.yyMMdd.HHmm",
            (text) =>
            {
                Match m = this.XMLreg.Match(text);
                string old = m.Groups[1].Captures[0].Value;
                return old;
            },
            XMLpattern,
            version => "<ui:Label text=\"" + version + "\" display-tooltip-when-elided=\"true\" name=\"version-number\"",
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
                            Match m = this.LoaderReg.Match(text);
                            string old = m.Groups[1].Captures[0].Value;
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
        GUI.enabled = !this.isBuilding;
        this.data.editor?.OnInspectorGUI();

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
        this.scrollPosition = EditorGUILayout.BeginScrollView(this.scrollPosition, GUILayout.MaxHeight(500));
        this.ChangeLogs = EditorGUILayout.TextArea(this.ChangeLogs, GUILayout.ExpandHeight(true));
        EditorGUILayout.EndScrollView();
        EditorGUILayout.LabelField(ChangeLogsLoaderVersion);
        EditorGUILayout.LabelField(this.ChangeLogsUmi3dVersion);
        EditorGUILayout.Separator();

        GUILayout.Label("Run options", EditorStyles.boldLabel);
        EditorGUILayout.Space();
        /*this.runTests =*/
        GUILayout.Toggle(false, "Run Tests (if they fail, process stops). Not implemented yet but you can run them via Window General Test Runner");
        this.generateDlls = GUILayout.Toggle(this.generateDlls, "Generate DLLs");
        this.generateDocumentation = GUILayout.Toggle(this.generateDocumentation, "Generate Node Documentation");
        this.cleanAll = GUILayout.Toggle(this.cleanAll, $"Clean all");
        this.updateStandardAssets = GUILayout.Toggle(this.updateStandardAssets, "Update StandardAsset");
        this.commit = GUILayout.Toggle(this.commit, $"Commit on {this.data.data.branch}");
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

        string folderPath = "";
        if (this.generateDocumentation || this.generateDlls)
        {
            folderPath = System.IO.Path.Combine(new FileInfo(this.data.data.InstallerFilePath).Directory.FullName, "Intraverse_" + this.buildVersion.version);

            if (!Directory.Exists(folderPath))
                Directory.CreateDirectory(folderPath);
        }

        // 1. Run tests
        if (this.runTests)
        {
            bool success = await RunUnitTests();

            if (!success)
            {
                this.isBuilding = false;
                return;
            }
        }

        // 2. Generate DLLS 
        if (this.generateDlls)
            GenerateDllsAsync(folderPath);

        // 3. Generate Documentation
        if (this.generateDocumentation)
            GenerateDocumentation(folderPath);

        // 4. Build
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

        this.isBuilding = false;
    }

    private async Task<bool> RunUnitTests()
    {
        this.info.NewTitle("Run Tests");

        IntraverseTestRunner runner = new();
        (bool success, string[] summary) = await runner.RunAsync();

        foreach (string test in summary)
            this.info.NewLine(test);

        return success;
    }

    private async void GenerateDllsAsync(string targetDirectory)
    {
        this.info.NewTitle("Generate DLLs");

        try
        {
            PackagesExporter.BuildDll();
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

    private void GenerateDocumentation(string targetDirectory)
    {
        this.info.NewTitle("Generate Documentation");
        try
        {
            GraphEditorDocumentationGenerator.Generate(this.buildVersion.version, System.IO.Path.Combine(targetDirectory, GraphEditorDocumentationGenerator.MANUAL_FILE_NAME));
        }
        catch (Exception ex)
        {
            this.info.NewError("Impossible to generate documentation : " + ex.Message);
        }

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
            (string path, string name) outputFile = Iscc.UpdateInstaller(this.data.data.InstallerFilePath, this.buildVersion.version, "Setup_Intraverse_(.*)?", $"Setup_Intraverse_{this.buildVersion.version}_{this.loaderVersion.version}");

            if (build)
            {
                string docFolder = System.IO.Path.Combine(this.data.data.BuildFolderPath, "Documentation");
                if (!Directory.Exists(docFolder))
                    Directory.CreateDirectory(docFolder);
                GenerateDocumentation(docFolder);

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

        this.isBuilding = false;
    }

    private async void RefreshBranch()
    {
        this.data.data.branch = await Git.GetBranchName();
    }

    private void DeleteDoNotShipFolder(string path)
    {
        string[] folders = Directory.GetDirectories(path, "*", SearchOption.TopDirectoryOnly);
        foreach (string f in folders)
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