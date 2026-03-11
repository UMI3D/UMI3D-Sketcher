using Intraverse.Common.Services;
using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Common.Model;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Intraverse.GraphEditor.Controller.Node.Utility
{
    [NodeLabel("Utility/Run Python"), NodeFilters(NodeFilters.CORE)]
    public class RunPythonNode : AbstractNodeController
    {
        private GraphAnchor scriptAnchorIn, triggerAnchorOut;

        public const string SCRIPT_ANCHOR_LABEL = "Script";
        public const string PYTHON_SERVICE_NOT_AVAILABLE = "Run Python node error : PythonRunner service not found.";

        private ProceduralAnchorGenerator<int> inputGenerator;
        private ProceduralAnchorGenerator<int> outputGenerator;

        private IProxyConfiguration serviceConfigurationService;
        private IUserTokenService userTokenService;
        private IApiKeyService apiKeyService;
        private IMetaDataService metaDataService;

        private Dictionary<string, AnchorTraitement> variableFields;

        private class AnchorTraitement
        {
            public AnchorTraitement(Action<GraphAnchor> onCreation, Func<GraphAnchor, Task<object>> getValue)
            {
                this.OnCreation = onCreation;
                this.GetValue = getValue;
            }

            public Action<GraphAnchor> OnCreation { get; set; }
            public Func<GraphAnchor, Task<object>> GetValue { get; set; }
        }

        private void HideAnchor(GraphAnchor anchor)
        {
            anchor.Tags.Add(Tags.HIDDEN);
        }

        private object DefaultGetValue(GraphAnchor anchor)
        {
            return
                anchor.Value
                ?? Activator.CreateInstance(Type.GetType(anchor.Type));
        }

        public RunPythonNode(IGraphController controller) : base(controller)
        {
            this.serviceConfigurationService = this.ServiceProvider.GetRequiredService(typeof(IProxyConfiguration)) as IProxyConfiguration;
            this.userTokenService = this.ServiceProvider.GetRequiredService(typeof(IUserTokenService)) as IUserTokenService;
            this.apiKeyService = this.ServiceProvider.GetService(typeof(IApiKeyService)) as IApiKeyService;

            this.variableFields = new Dictionary<string, AnchorTraitement>
            {
                ["user_token"] = new AnchorTraitement((g) =>
                {
                    g.Type = typeof(IUser).AssemblyQualifiedName;
                    g.Tooltip = "IUser used to get the user_token from";
                }, async (g) => { return await this.userTokenService.GetUserTokenAsync(g.Value); }),
                ["service_token"] = new AnchorTraitement(HideAnchor, (g) => { return Task.FromResult<object>(this.serviceConfigurationService.ProxyToken); }),
                ["proxy_url"] = new AnchorTraitement(HideAnchor, (g) => { return Task.FromResult<object>(this.serviceConfigurationService.ProxyUrl); }),
                ["api_key"] = new AnchorTraitement(HideAnchor, (g) => { return Task.FromResult<object>(this.apiKeyService.ApiKey); }),
                ["metadata_url"] = new AnchorTraitement(HideAnchor, (g) => { return Task.FromResult<object>(this.metaDataService.Url); }),
            };
        }

        protected override void DefineInputsAndOutputs()
        {
            this.InternalInputs = new List<GraphAnchor>() {
                CreateTriggerInAnchor(string.Empty)
                .OnTrigger(OnTrigger)
                .Build(),
            CreateValueInAnchor(SCRIPT_ANCHOR_LABEL, typeof(string))
                .Tooltip("Python script to execute.\nIf there is functions, only the first one is executed and it's parameters and return values will be added as input and ouput of this node.")
                .ValueInteractable()
                .OnTrigger(OnScriptChanged)
                .Build(out this.scriptAnchorIn)
            };
            this.InternalOutputs = new List<GraphAnchor>() {
                CreateTriggerOutAnchor(string.Empty)
                    .Build(out this.triggerAnchorOut)
            };

            this.inputGenerator = CreateInputGenerator<int>();
            this.outputGenerator = CreateOutputGenerator<int>();
        }

        private void OnScriptChanged(GraphAnchor anchor, object newValue)
        {
            string script = GraphObjectConverter.TryConvert<string>(newValue);

            this.GraphController.Logger.Log($"Script updated: \n{script}");

            if (script != null && script != string.Empty)
            {
                List<AnchorDescription<int>> inAnchors = new();
                List<AnchorDescription<int>> outAnchors = new();

                try
                {
                    GetAnchors(script, inAnchors, outAnchors);

                    this.inputGenerator.Update(inAnchors);
                    this.outputGenerator.Update(outAnchors);

                    CreationTraitement();

                    NotifyViewSetEntity(this.Node);
                }
                catch (PythonRunnerException pyEx)
                {
                    this.GraphController.Logger.LogError($"Python error: {pyEx.Message}");
                }
                catch (Exception ex)
                {
                    this.GraphController.Logger.LogException(ex);
                }
            }

            anchor.Value = newValue;
        }

        private void CreationTraitement()
        {
            foreach (GraphAnchor input in this.inputGenerator.MapsVariableId.Values)
                if (input.Name != null && this.variableFields.TryGetValue(input.Name, out AnchorTraitement anchorTraitement))
                    anchorTraitement.OnCreation(input);
        }

        private void GetAnchors(string script, List<AnchorDescription<int>> inAnchors, List<AnchorDescription<int>> outAnchors)
        {
            // This prevent script with code outside of functions to be executed
            // To get the parameters and return values of the first function in the script, the script must be executed.
            // So to avoid executing script with code outside of functions, we check if the script is only composed of function definitions before executing it.
            if (!IsOnlyFunctions(script))
                return;

            if (this.ServiceProvider.GetService(typeof(IPythonRunner)) is not IPythonRunner pythonRunner)
            {
                this.GraphController.Logger.LogError(PYTHON_SERVICE_NOT_AVAILABLE);
                return;
            }

            List<(string, Type)> inParams = new();
            List<(string, Type)> outParams = new();

            pythonRunner.GetFunctionParameters(script, inParams, outParams);
            inAnchors.AddRange(inParams.Select((p, i) => new AnchorDescription<int>() { id = i, name = p.Item1, type = p.Item2 }));
            outAnchors.AddRange(outParams.Select((p, i) => new AnchorDescription<int>() { id = i, name = p.Item1, type = p.Item2 }));
        }

        private async void OnTrigger(GraphAnchor anchor, object newValue)
        {
            string script = this.scriptAnchorIn.TryConvertValue<string>();

            try
            {
                await ExecuteScript(script);
                this.triggerAnchorOut.TriggerObservers();
            }
            catch (PythonRunnerException pyEx)
            {
                this.GraphController.Logger.LogError($"Python error: {pyEx.Message}");
            }
            catch (Exception ex)
            {
                this.GraphController.Logger.LogException(ex);
            }
        }

        private async Task ExecuteScript(string script)
        {
            if (this.ServiceProvider.GetService(typeof(IPythonRunner)) is not IPythonRunner pythonRunner)
            {
                this.GraphController.Logger.LogError(PYTHON_SERVICE_NOT_AVAILABLE);
                this.triggerAnchorOut.TriggerObservers();
                return;
            }

            List<Task<object>> argsTasks = this.inputGenerator.MapsVariableId
                .OrderBy(kp => kp.Key)
                .Select(async kp =>
                this.variableFields.TryGetValue(kp.Value.Name, out AnchorTraitement func)
                    ? await func.GetValue(kp.Value)
                    : DefaultGetValue(kp.Value))
                .ToList();

            await Task.WhenAll(argsTasks);

            List<object> args = argsTasks.Select(t => t.Result).ToList();

            List<object> returnValues = pythonRunner.Run(script, args);
            foreach (KeyValuePair<int, GraphAnchor> kp in this.outputGenerator.MapsVariableId)
                if (kp.Key < returnValues.Count)
                    kp.Value.Value = returnValues[kp.Key];
        }

        public bool IsOnlyFunctions(string code)
        {
            if (string.IsNullOrWhiteSpace(code))
                return false;

            string[] lines = code.Split(new[] { "\r\n", "\r", "\n" }, StringSplitOptions.None);
            int? functionIndent = null;
            bool insideMultilineComment = false;
            string multilineCommentDelimiter = null;
            bool inMultilineDef = false;
            int parenBalance = 0;

            for (int i = 0; i < lines.Length; i++)
            {
                string rawLine = lines[i];
                string line = rawLine.TrimEnd();

                if (string.IsNullOrWhiteSpace(line))
                    continue;

                // Multiline comment handling
                if (insideMultilineComment)
                {
                    if (line.Contains(multilineCommentDelimiter))
                    {
                        insideMultilineComment = false;
                        multilineCommentDelimiter = null;
                    }

                    continue;
                }

                if (line.Contains("'''") || line.Contains("\"\"\""))
                {
                    string delimiter = line.Contains("'''") ? "'''" : "\"\"\"";
                    int first = line.IndexOf(delimiter);
                    int second = line.IndexOf(delimiter, first + 3);
                    if (second < 0)
                    {
                        insideMultilineComment = true;
                        multilineCommentDelimiter = delimiter;
                        continue;
                    }
                    else
                    {
                        // Comment starts and ends on the same line
                        continue;
                    }
                }

                if (line.StartsWith("#"))
                    continue;
                if (line.StartsWith("from ") || line.StartsWith("import "))
                    continue;

                int indent = rawLine.TakeWhile(Char.IsWhiteSpace).Count();

                // Multiline function definition
                if (inMultilineDef)
                {
                    parenBalance += line.Count(c => c == '(') - line.Count(c => c == ')');
                    if (parenBalance <= 0 && line.EndsWith(":"))
                    {
                        inMultilineDef = false;
                        functionIndent = indent;
                    }

                    continue;
                }

                if (line.StartsWith("def ") || line.StartsWith("async def"))
                {
                    int openParen = line.IndexOf('(');
                    bool hasColon = line.TrimEnd().EndsWith(":");
                    parenBalance = 0;
                    if (openParen >= 0)
                    {
                        parenBalance += line.Skip(openParen).Count(c => c == '(') - line.Skip(openParen).Count(c => c == ')');
                    }

                    if (!hasColon || parenBalance > 0)
                    {
                        // One-line function with code after colon
                        int colonIndex = line.IndexOf(':');
                        if (colonIndex >= 0 && colonIndex < line.Length - 1)
                        {
                            string afterColon = line[(colonIndex + 1)..].Trim();
                            if (!string.IsNullOrEmpty(afterColon))
                                continue;
                        }

                        inMultilineDef = true;
                        continue;
                    }

                    functionIndent = indent;
                    continue;
                }

                // Only allow code inside function bodies
                if (functionIndent.HasValue && indent > functionIndent.Value)
                    continue;

                // New function at same level
                if (functionIndent.HasValue && indent == functionIndent.Value &&
                    (line.StartsWith("def ") || line.StartsWith("async def")))
                {
                    continue;
                }

                // Any other code is not allowed
                return false;
            }

            if (inMultilineDef)
                return false;

            return true;
        }
    }
}