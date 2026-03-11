// See https://aka.ms/new-console-template for more information
using System.Text;

static class Utils
{
    internal struct ProjectPaths
    {
        public string From;
        public string To;
        public string ProjectPath;

        public ProjectPaths(string from, string to, string projectPath)
        {
            From = from;
            To = to;
            ProjectPath = projectPath;
        }
    }

    internal static void CopyAndBuild(ProjectPaths paths, string executionDirectory, string outputDirectory, BuildUtils.BuildConfiguration configuration, StringBuilder result)
    {
        CopyUtils.Copy(executionDirectory, paths.From, paths.To);
        BuildUtils.BuildProject(executionDirectory, paths.ProjectPath, outputDirectory, configuration, result);
    }
}