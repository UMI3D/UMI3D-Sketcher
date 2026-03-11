using Dreamtime.Modding;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
#if UNITY_EDITOR
public class PackagesExporter
{
    private const string folder = "../Packages/";
    private const string dllFolder = "../Dll/";
    private const string pathMod = folder + "dtmod.unitypackage";
    private const string assetMod = "Assets/Scripts/Modding";
    private const string assetrsp = "Assets/csc.rsp";


    //[MenuItem("DTM/Export Mod")]
    //static void ExportPackages()
    //{
    //    if (!Directory.Exists(Application.dataPath + "/../" + folder))
    //    {
    //        Directory.CreateDirectory(Application.dataPath + "/../" + folder);
    //    }
    //    AssetDatabase.ExportPackage(new string[] { assetMod, assetrsp }, pathMod, ExportPackageOptions.Recurse | ExportPackageOptions.Interactive);

    //}

    [MenuItem("Sketcher/Export Dll")]
    public static void BuildDll()
    {


        Dreamtime.Modding.FilesUtils.ClearOrCreateDirectory(dllFolder);
        IEnumerable<string> assemblies = Directory.EnumerateFiles("./Assets/", "*.asmdef", SearchOption.AllDirectories).Select(s => Path.GetFileNameWithoutExtension(s));
        IEnumerable<string> dlls = GetFiles("./Assets/", new string[] { "*.dll", "*.pdb", "*.dll.meta" }, SearchOption.AllDirectories);
        foreach (string dll in dlls)
        {
            string path = $"{dllFolder}{dll.Split(new string[] { "/Assets/" }, System.StringSplitOptions.RemoveEmptyEntries)[1]}";

            string dir = Path.GetDirectoryName(path);
            if (!Directory.Exists(dir))
            {
                Directory.CreateDirectory(dir);
            }

            System.IO.File.Copy(dll, $"{dllFolder}{path}");
        }

        AssemblyUtils.ExportAssembliesTo(assemblies.ToArray(), dllFolder, false, true);
    }

    public static IEnumerable<string> GetFiles(string path,
                    string[] searchPatterns,
                    SearchOption searchOption = SearchOption.TopDirectoryOnly)
    {
        return searchPatterns.AsParallel()
               .SelectMany(searchPattern =>
                      Directory.EnumerateFiles(path, searchPattern, searchOption));
    }

    public static string GetDLLFolder() => dllFolder;

}
#endif