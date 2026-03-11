using Microsoft.Build.Locator;
using System.Text;

MSBuildLocator.RegisterDefaults();

Console.WriteLine("*****");
Console.WriteLine("Starting Execute:");

BuildUtils.BuildConfiguration buildConfiguration = BuildUtils.BuildConfiguration.Release;

string executionDirectory = Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "../../../.."));
string outputDirectory = Path.Combine(executionDirectory, "Dll");

Console.WriteLine("Root directory: " + executionDirectory);
Console.WriteLine("Output directory: " + outputDirectory);
Console.WriteLine("Build configuration: ");
Console.WriteLine(" - " + buildConfiguration);
Console.WriteLine(" - net8.0");
Console.WriteLine("*****");
Console.WriteLine(" ");

List<Utils.ProjectPaths> projectPaths = new()
{ 
    new(
        "../Intraverse/Assets/Scripts/Common",
        "Intraverse Code/Intraverse.Common/Common",
        "Intraverse Code/Intraverse.Common/Intraverse.Common.csproj"
    ),
    new(
        "../Intraverse/Assets/Scripts/EventManager",
        "Intraverse Code/Intraverse.EventModule/EventManager",
        "Intraverse Code/Intraverse.EventModule/Intraverse.EventModule.csproj"
    ),
    new(
        "../Intraverse/Assets/Scripts/GraphEditor/Common",
        "Intraverse Code/Intraverse.GraphEditor.Common/Common",
        "Intraverse Code/Intraverse.GraphEditor.Common/Intraverse.GraphEditor.Common.csproj"
    ),
    new(
        "../Intraverse/Assets/Scripts/GraphEditor/Controller",
        "Intraverse Code/Intraverse.GraphEditor.Controller/Controller",
        "Intraverse Code/Intraverse.GraphEditor.Controller/Intraverse.GraphEditor.Controller.csproj"
    ),
    new(
        "../Intraverse/Assets/Dependencies/Agent",
        "Intraverse Code/com.inetum.agent/Agent",
        "Intraverse Code/com.inetum.agent/com.inetum.agent.csproj"
    ),
    new(
        "../Intraverse/Assets/Scripts/GraphEditor/AI",
        "Intraverse Code/Intraverse.GraphEditor.AI/AI",
        "Intraverse Code/Intraverse.GraphEditor.AI/Intraverse.GraphEditor.AI.csproj"
    ),
};

CopyUtils.CleanFolder(outputDirectory);

StringBuilder result = new();

foreach (var path in projectPaths)
    Utils.CopyAndBuild(path, executionDirectory, outputDirectory, buildConfiguration, result);

Console.WriteLine("*****");
Console.WriteLine(result.ToString());
Console.WriteLine("*****");

System.Diagnostics.Process.Start("explorer.exe", outputDirectory);
