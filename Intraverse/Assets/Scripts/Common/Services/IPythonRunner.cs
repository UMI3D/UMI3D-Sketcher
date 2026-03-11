using System;
using System.Collections.Generic;

namespace Intraverse.Common.Services
{
    public interface IPythonRunner
    {
        /// <summary>
        /// Run Python code.
        /// </summary>
        /// <param name="code"></param>
        /// <param name="args"></param>
        List<object> Run(string code, List<object> args = null);

        /// <summary>
        /// Returns the input and output parameters of a Python function defined in the given code.
        /// If several functions are defined, only the first one is considered.
        /// </summary>
        /// <param name="code"></param>
        /// <param name="inParams"></param>
        /// <param name="outParams"></param>
        void GetFunctionParameters(string code, List<(string, Type)> inParams, List<(string, Type)> outParams);
    }

    public class PythonRunnerException : System.Exception
    {
        public PythonRunnerException(string message) : base(message)
        {
        }
    }
}
