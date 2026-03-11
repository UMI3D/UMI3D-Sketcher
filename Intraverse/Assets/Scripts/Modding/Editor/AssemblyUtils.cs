#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor.Compilation;
using UnityEngine;

namespace Dreamtime.Modding
{
    public static class AssemblyUtils
    {


        public static void ExportAssembliesTo(string[] assemblyNames, string ouputDirectory, bool addSymbol, bool log)
        {

            string message = $"Exporting Assemblies to <{ouputDirectory}>";
            message += $"{System.Environment.NewLine} Addon SDK : {PackageManagerVersion.version}";
            message += $"{System.Environment.NewLine} UMI3D SDK : {umi3d.UMI3DVersion.version}";
            var MissingList = assemblyNames.ToList();
            var FoundList = new List<string>();
            var IgnoredList = new List<string>();
            var NotFoundList = new List<string>();
            try
            {
                Assembly[] playerAssemblies = CompilationPipeline.GetAssemblies(AssembliesType.Editor);

                //TODO: Check if any requested assembly exists

                foreach (Assembly assembly in playerAssemblies)
                {
                    if (assemblyNames.Contains(assembly.name))
                    {
                        if (File.Exists(assembly.outputPath))
                        {
                            FoundList.Add(assembly.name);

                            string filename = Path.GetFileName(assembly.outputPath);
                            string outputfile = Path.Combine(ouputDirectory, filename);
                            if (File.Exists(outputfile))
                                File.Delete(outputfile);
                            File.Copy(assembly.outputPath, outputfile);
                        }
                        else
                        {
                            NotFoundList.Add(assembly.name);
                        }

                        if (addSymbol)
                        {
                            string pdbPath = assembly.outputPath.Replace(AddonAndModConst.dllExtension, AddonAndModConst.pdbExtension);
                            if (File.Exists(pdbPath))
                            {
                                string filename = Path.GetFileName(pdbPath);
                                string outputfile = Path.Combine(ouputDirectory, filename);
                                if (File.Exists(outputfile))
                                    File.Delete(outputfile);
                                File.Copy(pdbPath, outputfile);
                            }
                        }

                        MissingList.Remove(assembly.name);
                    }
                    else
                    {
                        IgnoredList.Add(assembly.name);
                    }
                }
                WriteMessage(ref message, FoundList, IgnoredList, MissingList, NotFoundList, 1);
                message += System.Environment.NewLine;
                message += "====== Done ======";
            }
            catch (Exception e)
            {
                WriteMessage(ref message, FoundList, IgnoredList, MissingList, NotFoundList, 1);
                message += System.Environment.NewLine;
                message += "====== Error ======";
                message += System.Environment.NewLine;
                message += $"<color=red>{e.Message}</color>";
                message += System.Environment.NewLine;
                message += e.StackTrace;

                if (!log)
                {
                    message += System.Environment.NewLine;
                    Debug.Log(message);
                }

            }
            message += System.Environment.NewLine;
            if (log)
                Debug.Log(message);
        }

        private static void WriteMessage(ref string message, List<string> Found, List<string> Ignored, List<string> Missing, List<string> NotFound, uint tab)
        {
            message += System.Environment.NewLine;
            message += $"{Tab(tab)}====== Found ======";
            message += System.Environment.NewLine;
            message += ListToMessage(Found, "green", tab + 1);
            message += System.Environment.NewLine;
            message += $"{Tab(tab)}====== Not Found ======";
            message += System.Environment.NewLine;
            message += ListToMessage(NotFound, "red", tab + 1);
            message += System.Environment.NewLine;
            message += $"{Tab(tab)}====== Ignored ======";
            message += System.Environment.NewLine;
            message += ListToMessage(Ignored, "lightblue", tab + 1);
            message += System.Environment.NewLine;
            message += $"{Tab(tab)}====== Missing ======";
            message += System.Environment.NewLine;
            message += ListToMessage(Missing, "red", tab + 1);
        }

        private static string ListToMessage(List<string> list, string color, uint tab)
        {
            if (list == null || list.Count == 0) return $"{System.Environment.NewLine}{Tab(tab)}None{System.Environment.NewLine}";
            return $"<color={color}>{list.OrderBy(s => s).Aggregate("", (a, b) => $"{a}{System.Environment.NewLine}{Tab(tab)}{b}")}</color>{System.Environment.NewLine}";
        }

        private static string Tab(uint i)
        {
            string s = "";
            for (uint j = 0; j < i; j++)
                s += "    ";
            return s;
        }
    }
}
#endif