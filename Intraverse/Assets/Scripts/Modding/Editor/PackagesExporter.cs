using Dreamtime.Modding;
using inetum.unityUtils;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using UnityEditor;
using Path = System.IO.Path;

#if UNITY_EDITOR
public class PackagesExporter
{
    private const string FOLDER = "../Packages/";
    private const string DLL_FOLDER = "../Dll/";
    private const string PATH_MOD = FOLDER + "dtmod.unitypackage";
    private const string ASSET_MOD = "Assets/Scripts/Modding";
    private const string ASSETRSP = "Assets/csc.rsp";
    private const string TEST_ASSEMBLIES = "test";

    private static readonly string[] assembliesToIgnore = new string[]
    {
        "Intraverse.Editor"
    };

    [MenuItem("Sketcher/Export Addon Dll")]
    public static async Task BuildDll()
    {
        Dreamtime.Modding.FilesUtils.ClearOrCreateDirectory(DLL_FOLDER);
        IEnumerable<string> assemblies = Directory.EnumerateFiles("./Assets/", "*.asmdef", SearchOption.AllDirectories)
            .Where(s => !Path.GetFileName(s).ToLower().Contains(TEST_ASSEMBLIES))
            .Where(s => !assembliesToIgnore.Contains(Path.GetFileNameWithoutExtension(s)))
            .Select(s => Path.GetFileNameWithoutExtension(s));

        IEnumerable<string> dlls = GetFiles("./Assets/", new string[] { "*.dll", "*.pdb", "*.dll.meta" }, SearchOption.AllDirectories);
        foreach (string dll in dlls)
        {
            string path = $"{DLL_FOLDER}{dll.Split(new string[] { "/Assets/" }, System.StringSplitOptions.RemoveEmptyEntries)[1]}";

            string dir = Path.GetDirectoryName(path);
            if (!Directory.Exists(dir))
            {
                Directory.CreateDirectory(dir);
            }

            System.IO.File.Copy(dll, $"{DLL_FOLDER}{path}");
        }

        await AssemblyUtils.ExportAssembliesTo(assemblies.ToArray(), DLL_FOLDER, false, true);
        Command.OpenFile(UnityEngine.Application.dataPath + "\\..\\" + DLL_FOLDER);
    }

    public static IEnumerable<string> GetFiles(string path,
                    string[] searchPatterns,
                    SearchOption searchOption = SearchOption.TopDirectoryOnly)
    {
        return searchPatterns.AsParallel()
               .SelectMany(searchPattern =>
                      Directory.EnumerateFiles(path, searchPattern, searchOption));
    }

    public static string GetDLLFolder() => DLL_FOLDER;

}
#endif