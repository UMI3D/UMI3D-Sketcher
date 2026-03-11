using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEditor.TestTools.TestRunner.Api;
using UnityEngine;

public class IntraverseTestRunner : MonoBehaviour
{
    /// <summary>
    /// Assembly to test (Editor mode)
    /// </summary>
    public string[] editorAssembliesToTest =
    {
        "Intraverse.GraphEditor.Tests",
        "Intraverse.Tests.EditorMode",
    };

    private TestRunnerApi testRunner;

    private TestRunnerCallback result;

    public IntraverseTestRunner()
    {
        this.testRunner = ScriptableObject.CreateInstance<TestRunnerApi>();
        this.result = new TestRunnerCallback();
        this.testRunner.RegisterCallbacks(this.result);
    }

    /// <summary>
    /// Run editor tests and returns if they all succeed or not and a summary.
    /// </summary>
    /// <param name="summary"></param>
    /// <returns></returns>
    public async Task<(bool success, string[] summary)> RunAsync()
    {
        this.testRunner.Execute(new ExecutionSettings(new Filter
        {
            testMode = TestMode.EditMode,
            assemblyNames = editorAssembliesToTest
        }));

        while (!this.result.IsFinished)
            await Task.Yield();

        return (result.Success, result.GenerateSummary());
    }

    private class TestRunnerCallback : ICallbacks
    {
        public bool Success { get; private set; } = true;

        public List<string> successSummary = new(), errorSummary = new();

        public bool IsFinished { get; private set; } = false;

        public void RunFinished(ITestResultAdaptor result)
        {
            this.IsFinished = true;
        }

        public void RunStarted(ITestAdaptor testsToRun)
        {
            this.IsFinished = false;
        }

        public void TestFinished(ITestResultAdaptor result)
        {
            if (result.ResultState != "Passed")
            {
                this.Success = false;
                errorSummary.Add($"{result.Test.Name} : {result.ResultState} ");
            }
            else
            {
                successSummary.Add($"{result.Test.Name} : {result.ResultState} ");
            }


        }

        public void TestStarted(ITestAdaptor test)
        {
        }

        public string[] GenerateSummary()
        {
            List<string> res = new();

            if (errorSummary.Count > 0)
                res.Add("Errors");
            res.AddRange(errorSummary);

            if (errorSummary.Count > 0)
                res.Add("-------------------");
            res.AddRange(successSummary);

            return res.ToArray();
        }
    }
}
