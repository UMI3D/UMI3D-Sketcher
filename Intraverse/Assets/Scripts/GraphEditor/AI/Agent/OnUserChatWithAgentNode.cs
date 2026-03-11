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
    [NodeLabel("Addon/Agent/On User Chat With Agent")]
    public class OnUserChatWithAgentNode : AbstractAgentNode
    {
        /// <summary>
        /// Current npc set.
        /// </summary>
        private IAgent currentAgent;

        private GraphAnchor triggerOutAnchor, liveTriggerOutAnchor, sentenceOutAnchor, userOutAnchor, attachedFilesOutAnchor;

        public OnUserChatWithAgentNode(IGraphController controller) : base(controller)
        {
            this.InternalInputs[0].Trigger(this.ServiceProvider.GetService(typeof(IAgent)) as IAgent);
        }

        protected override void DefineNode()
        {
            base.DefineNode();
            this.Node.Tooltip = "A node to get a users' sentences when they chat with an agent.\n" + GraphEditorName.nodeOnlyWorkWhenServerLaunched;
        }

        protected override void DefineInputsAndOutputs()
        {
            this.InternalInputs = new()
            {
                CreateValueInAnchor(AGENT_COMPONENT_NAME, typeof(IAgent))
                    .Tooltip(AGENT_COMPONENT_TOOLTIP)
                    .OnTrigger(SetAgent)
                    .ValueInteractable()
                    .Build()
            };

            this.InternalOutputs = new()
            {
                CreateTriggerOutAnchor("On User Chat")
                    .Build(out this.triggerOutAnchor),
                CreateTriggerOutAnchor("On User Chat (Live)")
                    .Build(out this.liveTriggerOutAnchor),
                CreateValueOutAnchor("Sentence", typeof(string))
                    .Tooltip("Sentence said by user")
                    .DefaultValue(string.Empty)
                    .Build(out this.sentenceOutAnchor),
                CreateValueOutAnchor("User", typeof(IConversationParticipant))
                    .Tooltip("User who spoke")
                    .Build(out this.userOutAnchor),
                CreateValueOutAnchor("Attached files", typeof(IEnumerable<IFile>))
                    .Tooltip("Files attached by user")
                    .DefaultValue(Enumerable.Empty<IFile>())
                    .Build(out this.attachedFilesOutAnchor),
            };
        }

        private void SetAgent(GraphAnchor anchor, object value)
        {
            IAgent agent = GraphObjectConverter.TryConvert<IAgent>(value) ?? this.ServiceProvider.GetService(typeof(IAgent)) as IAgent;
            anchor.Value = value;

            if (this.currentAgent != null)
            {
                this.currentAgent.OnDiscussWith -= OnUserSpeaks;
                this.currentAgent.OnLiveDiscussWith -= OnUserLiveSpeaks;
                this.currentAgent = null;
            }

            this.currentAgent = agent;

            if (agent == null)
                return;

            this.currentAgent.OnDiscussWith += OnUserSpeaks;
            this.currentAgent.OnLiveDiscussWith += OnUserLiveSpeaks;
        }

        private void OnUserSpeaks(ParticipantDiscussEventsArgs args)
        {
            if (this.GraphController.Context == null)
                return;

            this.userOutAnchor.Value = args.participant;
            this.sentenceOutAnchor.Value = args.sentence;
            this.attachedFilesOutAnchor.Value = args.attachedFiles?.Select(f => f.ToIFile()).ToList() ?? Enumerable.Empty<IFile>();

            this.triggerOutAnchor.TriggerObservers();
        }

        private void OnUserLiveSpeaks(ParticipantDiscussEventsArgs args)
        {
            if (this.GraphController.Context == null)
                return;

            this.userOutAnchor.Value = args.participant;
            this.sentenceOutAnchor.Value = args.sentence;

            this.liveTriggerOutAnchor.TriggerObservers();
        }

        public override void OnDelete()
        {
            if (this.currentAgent != null)
            {
                this.currentAgent.OnDiscussWith -= OnUserSpeaks;
                this.currentAgent.OnLiveDiscussWith -= OnUserLiveSpeaks;
            }
        }
    }
}