using com.inetum.agent.gpt;
using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Common.Model;
using Intraverse.GraphEditor.Controller;
using Intraverse.GraphEditor.Controller.Node;
using System;
using System.Threading.Tasks;

namespace Intraverse.GraphEditor.AI
{
    [NodeFilters(NodeFilters.CORE)]
    [NodeLabel("AI/AI LLM Request")]
    public class AIGPTRequestNode : AbstractNodeController
    {
        private GraphAnchor promptIntAnchor, modelInAnchor, shouldWaitInAnchor, responseOutAnchor;

        private GPTContext gptContext;

        public AIGPTRequestNode(IGraphController controller) : base(controller)
        {
            this.gptContext = new(string.Empty, this.ServiceProvider.GetService(typeof(com.inetum.agent.utils.logging.ILogger)) as com.inetum.agent.utils.logging.ILogger);
        }

        protected override void DefineNode()
        {
            this.Node.Tooltip = "Performs a LLM Request.";
            this.Node.Color = GraphEditorColor.aiNodeColor;
        }

        protected override void DefineInputsAndOutputs()
        {
            this.InternalInputs = new()
            {
                CreateTriggerInAnchor("")
                    .OnTrigger(OnTrigger)
                    .Build(),
                CreateValueInAnchor("System Message", typeof(string))
                    .Tooltip("The system message is used to communicate instructions or provide context to the model at the beginning of a conversation.\n"
                    + "The system message typically guides the model's behavior, sets the tone, or specifies desired output from the model.\n" +
                    ".\nYou can start with a generic behavior such as \"You are a conversational AI assistant designed to help people find relevant information\".")
                    .ValueInteractable()
                    .DefaultValue(string.Empty)
                    .OnTrigger(SetSystemMessage)
                    .Build(),
                CreateValueInAnchor("Prompt", typeof(string))
                    .ValueInteractable()
                    .DefaultValue(string.Empty)
                    .Tooltip("User prompt")
                    .Build(out this.promptIntAnchor),
                CreateValueInAnchor("User History", typeof(int))
                    .Tooltip("History kept for the next request. An history entry contains user prompt and its gpt response.")
                    .OnTrigger(SetHistory)
                    .ValueInteractable()
                    .DefaultValue(0)
                    .Build(),
                CreateValueInAnchor(LLMNames.LLM_MODEL_NAME, typeof(string))
                    .Tooltip(LLMNames.LLM_MODEL_TOOLTIP)
                    .ValueInteractable()
                    .DefaultValue("gpt-4o")
                    .OnTrigger(SetLLMModel)
                    .Build(out this.modelInAnchor),
                CreateValueInAnchor("Force Wait", typeof(bool))
                    .Tooltip("If true, this node will block the execution while waiting for an answer. \nDon't activate this option if not required.")
                    .ValueInteractable()
                    .DefaultValue(false)
                    .Build(out this.shouldWaitInAnchor)
            };

            this.InternalOutputs = new()
            {
                CreateTriggerOutAnchor("On Request Started")
                    .Tooltip("Trigger when the gpt request starts")
                    .Build(),
                CreateTriggerOutAnchor("On Request Finished")
                    .Tooltip("Trigger when the gpt request is finished, response output can be read")
                    .Build(),
                CreateValueOutAnchor("Response", typeof(string))
                    .Tooltip("GPT Response")
                    .Build(out this.responseOutAnchor)
            };
        }

        private void SetSystemMessage(GraphAnchor anchor, object newValue)
        {
            string systemMessage = GraphObjectConverter.TryConvert<string>(newValue);
            anchor.Value = systemMessage;
            this.gptContext.SystemMessageContent = systemMessage;
        }

        private void SetHistory(GraphAnchor anchor, object newValue)
        {
            int history = GraphObjectConverter.TryConvert<int>(newValue);
            history = System.Math.Clamp(history, 0, int.MaxValue);
            anchor.Value = history;
            this.gptContext.HistoryMaxSize = history;
        }

        private void SetLLMModel(GraphAnchor anchor, object newValue)
        {
            string model = newValue?.ToString() ?? string.Empty;

            // Handle deprecated model enum input
            if (int.TryParse(model, out int indexModel) && Enum.IsDefined(typeof(LLMNames.LLM_Model), indexModel))
            {
                this.GraphController.Logger.LogWarning($"[AIGPTRequestNode] The model name '{model}' seems to be an index. Model indexes are deprecated, please use model names instead.");
                model = ((LLMNames.LLM_Model)indexModel).ToString();
            }

            anchor.Value = model;
        }

        private void OnTrigger(GraphAnchor anchor, object _ )
        {
            bool shouldWait = this.shouldWaitInAnchor.TryConvertValue<bool>();

            if (shouldWait)
            {
                Request().Wait();
            }
            else
            {
                _ = Request();
            }
        }

        private async Task Request()
        {
            this.Outputs[0].TriggerObservers();

            try
            {
                //string prompt = this.promptIntAnchor.TryConvertValue<string>();
                string prompt = this.promptIntAnchor.Value as string ?? "";

                if (!string.IsNullOrWhiteSpace(prompt))
                {
                    IGPTRequestService gptRequestService = this.ServiceProvider.GetService(typeof(IGPTRequestService)) as IGPTRequestService;

                    (bool _, string result) = await gptRequestService.RequestAsync(this.gptContext,
                        prompt,
                        new IGPTRequestService.RequestParameters()
                        {
                            Model = this.modelInAnchor.TryConvertValue<string>()
                        });

                    this.responseOutAnchor.Value = result;
                }
                else
                {
                    this.responseOutAnchor.Value = string.Empty;
                }
            }
            catch (System.Exception e)
            {
                this.GraphController.Logger.LogError($"[AIGPTRequestNode] LLM Request failed.");
                this.GraphController.Logger.LogException(e);
                this.responseOutAnchor.Value = string.Empty;
            }
            finally
            {

                this.Outputs[1].TriggerObservers();
            }
        }
    }
}