using Microsoft.Build.Evaluation;
using Microsoft.Build.Execution;
using Microsoft.Build.Framework;
using System.Text;

static class BuildUtils
{
    internal enum BuildConfiguration
    {
        Debug,
        Release
    }

    internal static void BuildProject(string executionDirectory, string projectPath, string outputDirectory, BuildConfiguration configuration, StringBuilder result)
    {
        string buildConfig = configuration switch
        {
            BuildConfiguration.Debug => "Debug",
            BuildConfiguration.Release => "Release",
            _ => throw new ArgumentOutOfRangeException(nameof(configuration), configuration, null)
        };

        projectPath = Path.Combine(executionDirectory, projectPath);

        var projectCollection = new ProjectCollection();

        var buildParameters = new BuildParameters(projectCollection)
        {
            Loggers = new List<ILogger> { new ConsoleLogger() }
        };

        var buildRequest = new BuildRequestData(
            projectPath,
            new Dictionary<string, string?>
                {
                { "Configuration", buildConfig }
                },
            null,
            new[] { "Build" },
            null);

        var buildResult = BuildManager.DefaultBuildManager.Build(buildParameters, buildRequest);
        string projectDirectoryName = Path.GetFileNameWithoutExtension(projectPath);

        if (buildResult.OverallResult == BuildResultCode.Success)
        {
            Console.WriteLine("Build succeeded!");

            string projectDirectory = Path.GetDirectoryName(projectPath) ?? "";

            result.AppendLine(projectDirectoryName + " -> succeeded");

            Console.WriteLine($"projectPath: {projectPath}");

            string outputDll = Path.Combine(
                projectDirectory,
                "bin",
                buildConfig,
                "net8.0",
                $"{projectDirectoryName}.dll"
            );

            string outputXml = Path.Combine(
                projectDirectory,
                "bin",
                buildConfig,
                "net8.0",
                $"{projectDirectoryName}.xml"
            );

            if (File.Exists(outputDll))
            {
                Console.WriteLine($"Build output located at: {outputDll}");
                if (!Directory.Exists(outputDirectory))
                    Directory.CreateDirectory(outputDirectory);

                string fileName = Path.GetFileName(outputDll);
                string destPath = Path.Combine(outputDirectory, fileName);
                File.Copy(outputDll, destPath);

                if (File.Exists(outputXml))
                {
                    string xmlFileName = Path.GetFileName(outputXml);
                    string xmlDestPath = Path.Combine(outputDirectory, xmlFileName);
                    File.Copy(outputXml, xmlDestPath);
                }
            }
            else
            {
                Console.WriteLine($"Build output not found at {outputDll}");

                result.AppendLine(projectDirectoryName + " -> failed to copy dll. dll not found at "+outputDll);

            }
        }
        else
        {
            Console.WriteLine("Build failed.");
            result.AppendLine(projectDirectoryName + " -> build failed");
        }
    }
}
