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
    [NodeLabel("Addon/Agent/Send Message to Agent")]
    public class SendMessageToAgentNode : AbstractAgentNode
    {
        private GraphAnchor agentInAnchor, messageInAnchor, userInAnchor, shouldSendOnUserChatEventAnchor, triggerOutAnchor, filesToAttachInAnchor;

        public SendMessageToAgentNode(IGraphController controller) : base(controller)
        {
        }

        protected override void DefineNode()
        {
            base.DefineNode();
            this.Node.Tooltip = "A node to send a message to an agent and force it to reply.\n" + GraphEditorName.nodeOnlyWorkWhenServerLaunched;
        }

        protected override void DefineInputsAndOutputs()
        {
            this.InternalInputs = new()
            {
                CreateTriggerInAnchor("")
                    .OnTrigger(Trigger)
                    .Build(),
                CreateValueInAnchor(AGENT_COMPONENT_NAME, typeof(IAgent))
                    .Tooltip(AGENT_COMPONENT_TOOLTIP)
                    .ValueInteractable()
                    .Build(out this.agentInAnchor),
                CreateValueInAnchor("Message", typeof(string))
                    .Tooltip("Message to send to the virtual human. Can be multiple sentences long.")
                    .ValueInteractable()
                    .Build(out this.messageInAnchor),
                CreateValueInAnchor("User", typeof(IConversationParticipant))
                    .Tooltip("User to answer to. Cannot be left empty.")
                    .ValueInteractable()
                    .Build(out this.userInAnchor),
                CreateValueInAnchor("Trigger chat event", typeof(bool))
                    .Tooltip("Whether to trigger the 'On user chat' event when to send a message.")
                    .ValueInteractable()
                    .DefaultValue(false)
                    .Build(out this.shouldSendOnUserChatEventAnchor),
                 CreateValueInAnchor("Files to attach", typeof(IEnumerable<IFile>))
                    .DefaultValue(Enumerable.Empty<IFile>())
                    .Build(out this.filesToAttachInAnchor)
            };

            this.InternalOutputs = new()
            {
                CreateTriggerOutAnchor("Send Message")
                    .Build(out this.triggerOutAnchor)
            };
        }

        private class UnnownConversationParticipant : IUserConversationParticipant
        {
            public string Id => "Unknown User";

            public string Description => "Unknown User";

            public string Name => "Unknown User";
        }

        /// <summary>
        /// This participant is used when no user is provided to avoid null references.
        /// </summary>
        /// Right now some apps have no user management, so we provide a default unknown user.
        private static readonly UnnownConversationParticipant UnknownParticipant = new();

        private void Trigger(GraphAnchor anchor, object value)
        {
            IAgent agent = this.agentInAnchor.TryConvertValue<IAgent>() ?? this.ServiceProvider.GetService(typeof(IAgent)) as IAgent;

            if (agent != null)
            {
                string messageToSend = this.messageInAnchor.TryConvertValue<string>();
                IConversationParticipant participant = this.userInAnchor.TryConvertValue<IConversationParticipant>() ?? UnknownParticipant;
                bool shouldSendOnUserChatEvent = this.shouldSendOnUserChatEventAnchor.TryConvertValue<bool>();
                IEnumerable<IFile> filesToAttach = this.filesToAttachInAnchor.TryConvertValue<IEnumerable<IFile>>() ?? Enumerable.Empty<IFile>();
                IEnumerable<IConversationFile> conversationFiles = filesToAttach?.Select(f => f.ToConversationFile()).ToList();

                if (shouldSendOnUserChatEvent)
                {
                    agent.DiscussWith(participant, messageToSend, conversationFiles);
                }
                else
                {
                    _ = agent.ReplyAsync(participant, messageToSend, conversationFiles);
                }
            }
            else
            {
                this.GraphController.Logger.LogWarning("[SendMessageToAgentNode] No agent provided, cannot send message.");
            }

            this.triggerOutAnchor.TriggerObservers();
        }
    }
}