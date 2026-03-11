using Intraverse.Common.Services;
using Python.Runtime;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using UnityEngine;
using static Intraverse.GraphEditor.Controller.PythonRunner;

namespace Intraverse.GraphEditor.Controller
{
    public class PythonRunner : IPythonRunner, IDisposable, IPythonRunnerSubModule
    {
        private List<IPythonRunnerSubModule> subModules = new();

        public PythonRunner()
        {
            if (!PythonEngine.IsInitialized)
            {
                string pythonDll = Path.Combine(Application.streamingAssetsPath, "Python", "python311.dll");
                Environment.SetEnvironmentVariable("PYTHONNET_PYDLL", pythonDll);

                string pythonHome = Path.Combine(Application.streamingAssetsPath, "Python");
                Environment.SetEnvironmentVariable("PYTHONHOME", pythonHome);
                Environment.SetEnvironmentVariable("PYTHONPATH", Path.Combine(pythonHome, "Lib"));

                PythonEngine.Initialize();

                string pythonLib = Path.Combine(pythonHome, "Lib");

                string code = $@"
import sys
if r'{pythonLib}' not in sys.path:
    sys.path.insert(0, r'{pythonLib}')
";
                List<object> _ = Run(code);

                PythonEngine.BeginAllowThreads();
            }

            this.subModules = new()
            {
                new TupleSubModule(this),
                new ListSubModule(this),
                new BaseSubModule()
            };
        }

        public List<object> Run(string code, List<object> args = null)
        {
            List<object> returnValues = new();
            args = args ?? new();

            try
            {
                using (Py.GIL())
                {
                    using PyModule scope = Py.CreateScope();
                    scope.Exec(code);

                    dynamic inspect = Py.Import("inspect");
                    List<string> functionNames = GetFunctionsNames(scope);

                    if (functionNames.Count > 0)
                    {
                        string funcName = functionNames[0];
                        PyObject pyFunc = scope.Get(funcName);
                        dynamic signature = inspect.signature(pyFunc);
                        string returnType = signature.return_annotation.ToString();

                        PyObject[] pyArgs = args.Select(x => x.ToPython()).ToArray();
                        PyObject result = pyFunc.Invoke(pyArgs);

                        if (!result.IsNone())
                            GetResult(returnType, result, ref returnValues);
                    }
                }
            }
            catch (Exception ex)
            {
                throw new PythonRunnerException(ex.Message);
            }

            return returnValues;
        }

        public void GetFunctionParameters(string code, List<(string, Type)> inParams, List<(string, Type)> outParams)
        {
            try
            {
                using (Py.GIL())
                {
                    using PyModule scope = Py.CreateScope();
                    scope.Exec(code);

                    dynamic inspect = Py.Import("inspect");
                    List<string> functionNames = GetFunctionsNames(scope);

                    if (functionNames.Count == 0)
                        return;

                    string funcName = functionNames[0]; // Take only first function
                    dynamic func = scope.Get(funcName);
                    dynamic sig = inspect.signature(func);

                    // Get parameters types
                    foreach (PyObject param in sig.parameters)
                    {
                        string pname = param.ToString();
                        dynamic p = sig.parameters[param];
                        string annotation = p.annotation.ToString();
                        GetParameters(annotation, ref inParams, pname);
                    }

                    // Get returns types
                    string returnType = sig.return_annotation.ToString();
                    GetParameters(returnType, ref outParams, "Result");
                }
            }
            catch (Exception ex)
            {
                throw new PythonRunnerException(ex.Message);
            }
        }

        private static List<string> GetFunctionsNames(PyModule scope)
        {
            List<string> names = new();
            foreach (string name in scope.GetDynamicMemberNames())
            {
                dynamic obj = scope.Get(name);
                if (obj.GetPythonType().ToString() == "<class 'function'>")
                    names.Add(name);
            }

            return names;
        }

        public void Dispose()
        {
            if (PythonEngine.IsInitialized)
            {
                PythonEngine.Shutdown();
            }
        }

        public bool GetParameters(string annotation, ref List<(string, Type)> param, string name)
        {
            if (annotation == "<class \'inspect._empty\'>")
                return true;

            foreach (IPythonRunnerSubModule subModule in this.subModules)
                if (subModule.GetParameters(annotation, ref param, name))
                    return true;

            param.Add((name, typeof(object)));
            return true;
        }

        public bool GetResult(string annotation, PyObject result, ref List<object> results)
        {
            if (annotation == "<class \'inspect._empty\'>")
                return true;

            foreach (IPythonRunnerSubModule subModule in this.subModules)
                if (subModule.GetResult(annotation, result, ref results))
                    return true;

            results.Add(result.AsManagedObject(typeof(object)));
            return true;
        }

        internal interface IPythonRunnerSubModule
        {
            bool GetParameters(string annotation, ref List<(string, Type)> param, string name);
            bool GetResult(string annotation, PyObject result, ref List<object> results);
        }

        public class BaseSubModule : IPythonRunnerSubModule
        {
            public bool GetParameters(string annotation, ref List<(string, Type)> param, string name)
            {
                if (!GetClrTypeFromPythonAnnotation(annotation, out Type type))
                    return false;

                param.Add((name, type));
                return true;
            }

            public bool GetResult(string annotation, PyObject result, ref List<object> results)
            {
                if (!GetClrTypeFromPythonAnnotation(annotation, out Type type))
                    return false;

                results.Add(result.AsManagedObject(type));
                return true;
            }

            private bool GetClrTypeFromPythonAnnotation(string annotation, out Type type)
            {
                if (annotation.StartsWith("<class '") && annotation.EndsWith("'>"))
                    annotation = annotation[8..^2];

                switch (annotation)
                {
                    case "int":
                        type = typeof(int);
                        break;
                    case "float":
                        type = typeof(float);
                        break;
                    case "str":
                        type = typeof(string);
                        break;
                    case "bool":
                        type = typeof(bool);
                        break;
                    case "bytes":
                        type = typeof(byte[]);
                        break;
                    case "bytearray":
                        type = typeof(byte[]);
                        break;
                    default:
                        type = null;
                        return false;
                }

                return true;
            }
        }

        private class TupleSubModule : IPythonRunnerSubModule
        {
            private readonly IPythonRunnerSubModule other;

            public TupleSubModule(IPythonRunnerSubModule other)
            {
                this.other = other;
            }

            public bool GetParameters(string annotation, ref List<(string, Type)> param, string name)
            {
                if (!annotation.StartsWith("typing.Tuple") && !annotation.StartsWith("Tuple"))
                    return false;

                Match match = Regex.Match(annotation, @"Tuple\[(.*)\]");
                if (!match.Success)
                    return true;

                string content = match.Groups[1].Value;
                string[] typeNames = content.Split(',', StringSplitOptions.RemoveEmptyEntries);

                int index = 1;
                foreach (string tn in typeNames)
                {
                    if (!this.other.GetParameters(tn.Trim(), ref param, $"{name} {index}"))
                        return false;
                    index++;
                }

                return true;
            }

            public bool GetResult(string annotation, PyObject result, ref List<object> results)
            {
                if (!annotation.StartsWith("typing.Tuple") && !annotation.StartsWith("Tuple"))
                    return false;

                PyTuple pyTuple = new(result);

                Match match = Regex.Match(annotation, @"Tuple\[(.*)\]");
                if (!match.Success)
                    return true;

                string content = match.Groups[1].Value;
                string[] typeNames = content.Split(',', StringSplitOptions.RemoveEmptyEntries);

                IEnumerable<(PyObject a, string b)> zipped = pyTuple.Zip(typeNames, (a, b) => (a, b));
                foreach ((PyObject to, string tn) in zipped)
                {
                    if (!this.other.GetResult(tn.Trim(), to, ref results))
                        return false;
                }

                return true;
            }
        }

        private class ListSubModule : IPythonRunnerSubModule
        {
            private readonly IPythonRunnerSubModule other;

            public ListSubModule(IPythonRunnerSubModule other)
            {
                this.other = other;
            }

            public bool GetParameters(string annotation, ref List<(string, Type)> param, string name)
            {
                if (!annotation.StartsWith("typing.List") && !annotation.StartsWith("List"))
                    return false;

                Match match = Regex.Match(annotation, @"List\[(.*)\]");
                if (!match.Success)
                    return true;

                string content = match.Groups[1].Value;
                List<(string, Type)> subParam = new();
                if (!this.other.GetParameters(content.Trim(), ref subParam, name))
                    return false;

                if (subParam.Count == 0)
                    return true;

                Type t = typeof(List<>).MakeGenericType(subParam[0].Item2);
                param.Add((name, t));

                return true;
            }

            public bool GetResult(string annotation, PyObject result, ref List<object> results)
            {
                if (!annotation.StartsWith("typing.List") && !annotation.StartsWith("List"))
                    return false;

                PyList pyList = new(result);

                Match match = Regex.Match(annotation, @"List\[(.*)\]");
                if (!match.Success)
                    return true;

                string content = match.Groups[1].Value.Trim();
                List<object> subResults = new();
                foreach (PyObject to in pyList)
                {
                    if (!this.other.GetResult(content, to, ref subResults))
                        return false;
                }

                if (subResults.Count == 0)
                {
                    results.Add(subResults);
                    return true;
                }

                Type t = typeof(List<>).MakeGenericType(subResults[0].GetType());
                object listInstance = Activator.CreateInstance(t);
                System.Reflection.MethodInfo addMethod = t.GetMethod("Add");
                foreach (object obj in subResults)
                    addMethod.Invoke(listInstance, new object[] { obj });
                results.Add(listInstance);

                return true;
            }
        }
    }
}

