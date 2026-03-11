using Intraverse.GraphEditor.Implementation.Editor;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

public static class IntraverseDocumentationGenerator
{
    private const string DEVELOPER_DOCUMENTATION_FOLDER = "../../Documentation/DeveloperManual";
    private const string USER_DOCUMENTATION_FOLDER = "../../Documentation/UserManual";

    private const string BUILD_FOLDER = "site/";
    private const string INDEX_FILE = "index.html";
    private const string INSTALLATION_FILE = "installation/installation.html";
    private const string NODES_FILE = "docs/reference/graph-editor/graph-nodes.md";

    private const string BUILD_COMMAND = "mkdocs build";

    private const string SKETCHER_VERSION_TAG = "{{SKETCHER_VERSION}}";
    private const string UNITY_VERSION_TAG = "{{UNITY_VERSION}}";

    public static async Task GenerateAsync(string sketcherVersion, string outputDirectory)
    {
        await BuildMkDocsDocumentation(DEVELOPER_DOCUMENTATION_FOLDER, "AddonDeveloperManual", outputDirectory, sketcherVersion, true);

        string nodesDocMarkdown = GraphEditorDocumentationGenerator.GenerateMarkdown();
        string nodesDocPath = Path.Combine(Application.dataPath, USER_DOCUMENTATION_FOLDER, NODES_FILE);

        await File.WriteAllTextAsync(nodesDocPath, nodesDocMarkdown);
        await BuildMkDocsDocumentation(USER_DOCUMENTATION_FOLDER, "UserManual", outputDirectory, sketcherVersion, false);
        await File.WriteAllTextAsync(nodesDocPath, string.Empty);
    }

    private static async Task BuildMkDocsDocumentation(string projectDirectory,
        string projectName,
        string outputDirectory,
        string sketcherVersion,
        bool hasInstallation)
    {
        projectDirectory = Path.Combine(Application.dataPath, projectDirectory);

        if (!Directory.Exists(projectDirectory))
        {
            UnityEngine.Debug.LogError("Impossible to generate documentation, folder not found " + projectDirectory);
            return;
        }

        await Task.Run(() =>
        {
            BuildDocumentation(projectDirectory);
        });

        UnityEngine.Debug.Log("Documentation built for " + projectName);

        string projectDirectoryBuild = Path.Combine(Application.dataPath, projectDirectory, BUILD_FOLDER);
        if (!Directory.Exists(projectDirectoryBuild))
        {
            UnityEngine.Debug.LogError("Documentation generated not found at " + projectDirectoryBuild);
            return;
        }

        string output = Path.Combine(outputDirectory, projectName);

        if (!Directory.Exists(output))
            Directory.CreateDirectory(output);

        string indexPath = Path.Combine(projectDirectoryBuild, INDEX_FILE);
        if (!File.Exists(indexPath))
        {
            UnityEngine.Debug.LogError("Impossible to edit Sketcher version, file not found " + indexPath);
        }
        else
        {
            string index = await File.ReadAllTextAsync(indexPath);
            index = index.Replace(SKETCHER_VERSION_TAG, sketcherVersion);
            await File.WriteAllTextAsync(indexPath, index);
        }

        if (hasInstallation)
        {
            string installationPath = Path.Combine(projectDirectoryBuild, INSTALLATION_FILE);
            if (!File.Exists(installationPath))
            {
                UnityEngine.Debug.LogError("Impossible to edit Unity version, file not found " + installationPath);
            }
            else
            {
                string installation = await File.ReadAllTextAsync(installationPath);
                installation = installation.Replace(UNITY_VERSION_TAG, Application.unityVersion);
                await File.WriteAllTextAsync(installationPath, installation);
            }
        }

        UnityEngine.Debug.Log("Copy " + projectName + " documentation to " + output);
        CopyDirectory(projectDirectoryBuild, output, true);
    }

    private static void BuildDocumentation(string buildDirectory)
    {
        ProcessStartInfo startInfo = new ProcessStartInfo();
        startInfo.WorkingDirectory = buildDirectory;
        startInfo.FileName = "cmd.exe";
        startInfo.RedirectStandardInput = true;
        startInfo.RedirectStandardOutput = true;
        startInfo.RedirectStandardError = true;
        startInfo.UseShellExecute = false;
        startInfo.CreateNoWindow = true;

        Process process = new Process();
        process.StartInfo = startInfo;
        process.Start();

        using (StreamWriter streamWriter = process.StandardInput)
        {
            if (streamWriter.BaseStream.CanWrite)
            {
                streamWriter.WriteLine(BUILD_COMMAND);
            }
        }

        StringBuilder builder = new();

        while (!process.StandardOutput.EndOfStream)
        {
            var line = process.StandardOutput.ReadLine();

        }

        while (!process.StandardError.EndOfStream)
        {
            var line = process.StandardError.ReadLine();
            if (!line.ToLower().Contains("info"))
                builder.AppendLine(line);
        }

        process.WaitForExit();

        string error = builder.ToString();
        if (!string.IsNullOrEmpty(error))
        {
            UnityEngine.Debug.LogError("Error while building documentation. More information :\n" + error);
        }
    }

    private static void CopyDirectory(string sourceDir, string destinationDir, bool recursive)
    {
        // Get information about the source directory
        var dir = new DirectoryInfo(sourceDir);

        // Check if the source directory exists
        if (!dir.Exists)
            throw new DirectoryNotFoundException($"Source directory not found: {dir.FullName}");

        // Cache directories before we start copying
        DirectoryInfo[] dirs = dir.GetDirectories();

        // Create the destination directory
        Directory.CreateDirectory(destinationDir);

        // Get the files in the source directory and copy to the destination directory
        foreach (FileInfo file in dir.GetFiles())
        {
            string targetFilePath = Path.Combine(destinationDir, file.Name);
            file.CopyTo(targetFilePath, true);
        }

        // If recursive and copying subdirectories, recursively call this method
        if (recursive)
        {
            foreach (DirectoryInfo subDir in dirs)
            {
                string newDestinationDir = Path.Combine(destinationDir, subDir.Name);
                CopyDirectory(subDir.FullName, newDestinationDir, true);
            }
        }
    }
}
