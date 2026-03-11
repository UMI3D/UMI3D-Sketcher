using com.inetum.agent;
using com.inetum.agent.conversation;
using Intraverse.Common.Services;
using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Common.Model;
using Intraverse.GraphEditor.Controller;
using System.Collections.Generic;
using System.Linq;

namespace Intraverse.GraphEditor.AI.Agent
{
    [NodeFilters(AgentConstants.AGENT_NODE_FILTER)]
    [NodeLabel("Addon/Agent/On Agent Chat")]
    public class OnAgentChatNode : AbstractAgentNode
    {
        /// <summary>
        /// Current agent set.
        /// </summary>
        private IAgent currentAgent;

        private GraphAnchor agentChatTriggerOutAnchor, sentenceOutAnchor, attachedFilesOutAnchor;

        private GraphAnchor agentChatStartTriggerOutAnchor, agentChatEndTriggerOutAnchor, agentChatEndAnswerTriggerOutAnchor, agentChatInterruptTriggerOutAnchor;

        public OnAgentChatNode(IGraphController controller) : base(controller)
        {
        }

        protected override void DefineNode()
        {
            base.DefineNode();

            this.Node.Tooltip = "A node to get npc sentences when they chat with users.\n" + GraphEditorName.nodeOnlyWorkWhenServerLaunched;
        }

        protected override void DefineInputsAndOutputs()
        {
            this.InternalInputs = new()
            {
                CreateValueInAnchor(AGENT_COMPONENT_NAME, typeof(IAgent))
                    .Tooltip(AGENT_COMPONENT_TOOLTIP)
                    .OnTrigger(SetAgent)
                    .ValueInteractable()
                    .DefaultValue(this.ServiceProvider.GetService(typeof(IAgent)))
                    .Build()
            };

            this.Inputs[0].Trigger(this.ServiceProvider.GetService(typeof(IAgent)));

            this.InternalOutputs = new()
            {
                CreateTriggerOutAnchor("On Agent Start Talking")
                    .Tooltip("Works on force talk")
                    .Build(out this.agentChatTriggerOutAnchor),
                CreateTriggerOutAnchor("On Agent Start Answering")
                    .Tooltip("Doesn't work on force talk")
                    .Build(out this.agentChatStartTriggerOutAnchor),
                CreateTriggerOutAnchor("On Agent Stop Talking")
                    .Tooltip("Works on force talk")
                    .Build(out this.agentChatEndTriggerOutAnchor),
                CreateTriggerOutAnchor("On Agent Stop Answering")
                    .Tooltip("Doesn't work on force talk")
                    .Build(out this.agentChatEndAnswerTriggerOutAnchor),
                CreateTriggerOutAnchor("On Agent Interrupted")
                    .Build(out this.agentChatInterruptTriggerOutAnchor),
                CreateValueOutAnchor("Sentence", typeof(string))
                    .Tooltip("Sentence said by agent")
                    .DefaultValue(string.Empty)
                    .Build(out this.sentenceOutAnchor),
                CreateValueOutAnchor("Attached files", typeof(IEnumerable<IFile>))
                    .Tooltip("Files attached by agent")
                    .DefaultValue(Enumerable.Empty<IFile>())
                    .Build(out this.attachedFilesOutAnchor),
            };
        }

        private void SetAgent(GraphAnchor anchor, object value)
        {
            IAgent agent = GraphObjectConverter.TryConvert<IAgent>(value) ?? this.ServiceProvider.GetService(typeof(IAgent)) as IAgent;
            anchor.Value = value;

            if (this.currentAgent != null) // change agent
            {
                UnsubscribeToEvents(this.currentAgent);
                this.currentAgent = null;
            }

            this.currentAgent = agent;

            if (agent == null)
                return;

            SubscribeToEvents(this.currentAgent);
        }

        private void SubscribeToEvents(IAgent agent)
        {
            agent.OnStartTelling += OnNPCChat; // was on OnStartSentence but we need to trigger that on force talk
            agent.OnStartAnswering += OnNPCChatStart;
            agent.OnStopTelling += OnNPCChatEnd;
            agent.OnStopAnswering += OnNPCChatEndAnswer;
            agent.OnInterrupt += OnNPCChatInterrupt;
        }

        private void UnsubscribeToEvents(IAgent agent)
        {
            agent.OnStartTelling -= OnNPCChat;
            agent.OnStartAnswering -= OnNPCChatStart;
            agent.OnStopTelling -= OnNPCChatEnd;
            agent.OnStopAnswering -= OnNPCChatEndAnswer;
            agent.OnInterrupt -= OnNPCChatInterrupt;
        }

        private void OnNPCChat(string answer)
        {
            if (this.GraphController.Context == null)
                return;

            this.sentenceOutAnchor.Value = answer;

            this.agentChatTriggerOutAnchor.TriggerObservers();
        }

        private void OnNPCChatStart(AgentAnswer answer)
        {
            if (this.GraphController.Context == null)
                return;

            this.attachedFilesOutAnchor.Value = answer.AttachedFiles?.Select(f => f.ToIFile()).ToList() ?? Enumerable.Empty<IFile>();
            this.agentChatStartTriggerOutAnchor.TriggerObservers();
        }

        private void OnNPCChatEnd(string answer)
        {
            if (this.GraphController.Context == null)
                return;

            this.agentChatEndTriggerOutAnchor.TriggerObservers();
        }

        private void OnNPCChatEndAnswer(AgentAnswer answer)
        {
            if (this.GraphController.Context is null)
                return;

            this.agentChatEndAnswerTriggerOutAnchor.TriggerObservers();
        }

        private void OnNPCChatInterrupt()
        {
            if (this.GraphController.Context is null)
                return;

            this.agentChatInterruptTriggerOutAnchor.TriggerObservers();
        }

        public override void OnDelete()
        {
            if (this.currentAgent != null)
            {
                UnsubscribeToEvents(this.currentAgent);
            }
        }
    }
}