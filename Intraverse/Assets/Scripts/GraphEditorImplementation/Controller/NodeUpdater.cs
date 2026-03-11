using com.inetum.agent.nodes.action;
using Intraverse.GraphEditor.AI.Agent;
using Intraverse.GraphEditor.AI.Transcript;
using Intraverse.GraphEditor.Common.Model;
using Intraverse.GraphEditor.Controller;
using System;
using System.Collections.Generic;

namespace Intraverse.GraphEditor.Implementation.Controller
{
    public class NodeUpdater : IGraphUpdaterModule
    {
        public IReadOnlyDictionary<Type, Action<IEnumerable<GraphAnchor>, IEnumerable<GraphAnchor>>> ConvertNodeData()
        {
            return new Dictionary<Type, Action<IEnumerable<GraphAnchor>, IEnumerable<GraphAnchor>>>()
            {
                {typeof(GetAgentPropertiesNode), NPCPersonaToAgentPersona },
            };
        }

        public IReadOnlyDictionary<string, Type> ConvertNodeTypes()
        {
            return new Dictionary<string, Type>()
            {
                { "com.inetum.npc.nodes.ncp.SetNPCModeNode, AddonNPC, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null", typeof(SetAgentModeNode) },
                { "com.inetum.agent.nodes.SetAgentModeNode, com.inetum.agent.nodes, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null", typeof(SetAgentModeNode) },
                { "com.inetum.npc.nodes.ncp.RestartNPCNode, AddonNPC, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null", typeof(RestartAgentNode) },
                { "com.inetum.agent.nodes.RestartAgentNode, com.inetum.agent.nodes, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null", typeof(RestartAgentNode) },
                { "com.inetum.npc.nodes.ncp.PlayPauseNPCNode, AddonNPC, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null", typeof(PlayPauseAgentNode) },
                { "com.inetum.agent.nodes.PlayPauseAgentNode, com.inetum.agent.nodes, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null", typeof(PlayPauseAgentNode) },
                { "com.inetum.npc.nodes.ncp.SendMessageToNPCNode, AddonNPC, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null", typeof(SendMessageToAgentNode) },
                { "com.inetum.agent.nodes.SendMessageToAgentNode, com.inetum.agent.nodes, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null", typeof(SendMessageToAgentNode) },
                { "com.inetum.npc.nodes.ncp.OnNPCStatusChanged, AddonNPC, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null", typeof(OnAgentStatusChangedNode) },
                { "com.inetum.agent.nodes.OnAgentStatusChangedNode, com.inetum.agent.nodes, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null", typeof(OnAgentStatusChangedNode) },
                { "com.inetum.npc.nodes.ncp.OnUserChatWithNPCNode, AddonNPC, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null", typeof(OnUserChatWithAgentNode) },
                { "com.inetum.agent.nodes.OnUserChatWithAgentNode, com.inetum.agent.nodes, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null", typeof(OnUserChatWithAgentNode) },
                { "com.inetum.npc.nodes.ncp.OnNPCChatNode, AddonNPC, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null", typeof(OnAgentChatNode) },
                { "com.inetum.agent.nodes.OnAgentChatNode, com.inetum.agent.nodes, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null", typeof(OnAgentChatNode) },
                { "com.inetum.npc.nodes.ncp.ForceNPCTalkNode, AddonNPC, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null", typeof(ForceAgentTalkNode) },
                { "com.inetum.npc.nodes.ncp.ForceAgentTalkNode, com.inetum.agent.nodes, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null", typeof(ForceAgentTalkNode) },
                { "com.inetum.agent.nodes.InterruptAgentChatNode, com.inetum.agent.nodes, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null", typeof(InterruptAgentChatNode) },

                { "com.inetum.npc.nodes.ncp.AddActionToNPCNode, AddonNPC, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null", typeof(AddActionToAgentNode) },
                { "com.inetum.agent.nodes.action.AddActionToAgentNode, com.inetum.agent.nodes, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null", typeof(AddActionToAgentNode) },
                { "com.inetum.npc.nodes.ncp.ClearAllNPCActionsNode, AddonNPC, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null", typeof(ClearAllAgentActionsNode) },
                { "com.inetum.agent.nodes.action.ClearAllAgentActionsNode, com.inetum.agent.nodes, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null", typeof(ClearAllAgentActionsNode) },
                { "com.inetum.npc.nodes.ncp.CreateNPCActionFlowNode, AddonNPC, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null", typeof(CreateAgentActionFlowNode) },
                { "com.inetum.agent.nodes.action.CreateAgentActionFlowNode, com.inetum.agent.nodes, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null", typeof(CreateAgentActionFlowNode) },
                { "com.inetum.npc.nodes.ncp.CreateNPCActionNode, AddonNPC, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null", typeof(CreateAgentActionNode) },
                { "com.inetum.agent.nodes.action.CreateAgentActionNode, com.inetum.agent.nodes, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null", typeof(CreateAgentActionNode) },
                { "com.inetum.npc.nodes.ncp.GetNPCActionDataNode, AddonNPC, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null", typeof(GetAgentActionDataNode) },
                { "com.inetum.agent.nodes.action.GetAgentActionDataNode, com.inetum.agent.nodes, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null", typeof(GetAgentActionDataNode) },
                { "com.inetum.npc.nodes.ncp.OnConversationEndNode, AddonNPC, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null", typeof(OnConversationEndNode) },
                { "com.inetum.agent.nodes.action.OnConversationEndNode, com.inetum.agent.nodes, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null", typeof(OnConversationEndNode) },
                { "com.inetum.npc.nodes.ncp.RemoveActionFromNCPNode, AddonNPC, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null", typeof(RemoveActionFromAgentNode) },
                { "com.inetum.agent.nodes.action.RemoveActionFromAgentNode, com.inetum.agent.nodes, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null", typeof(RemoveActionFromAgentNode) },
                { "com.inetum.npc.nodes.ncp.SetNPCActionDescriptionNode, AddonNPC, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null", typeof(SetAgentActionDescriptionNode) },
                { "com.inetum.agent.nodes.action.SetAgentActionDescriptionNode, com.inetum.agent.nodes, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null", typeof(SetAgentActionDescriptionNode) },
                { "com.inetum.npc.nodes.ncp.TriggerNPCActionNode, AddonNPC, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null", typeof(TriggerAgentActionNode) },
                { "com.inetum.agent.nodes.action.TriggerAgentActionNode, com.inetum.agent.nodes, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null", typeof(TriggerAgentActionNode) },
                { "com.inetum.agent.nodes.action.EndAgentActionNode, com.inetum.agent.nodes, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null", typeof(EndAgentActionNode) },

                { "com.inetum.npc.nodes.transcription.AddTranscriptionEntryNode, AddonNPC, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null", typeof(AddTranscriptionEntryNode) },
                { "com.inetum.agent.nodes.transcription.AddTranscriptionEntryNode, com.inetum.agent.nodes, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null", typeof(AddTranscriptionEntryNode) },
                { "com.inetum.npc.nodes.transcription.CreateTranscriptionNode, AddonNPC, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null", typeof(CreateTranscriptionNode) },
                { "com.inetum.agent.nodes.transcription.CreateTranscriptionNode, com.inetum.agent.nodes, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null", typeof(CreateTranscriptionNode) },
                { "com.inetum.npc.nodes.transcription.GenerateTranscriptionNode, AddonNPC, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null", typeof(GenerateTranscriptionNode) },
                { "com.inetum.agent.nodes.transcription.GenerateTranscriptionNode, com.inetum.agent.nodes, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null", typeof(GenerateTranscriptionNode) },
                { "com.inetum.npc.nodes.transcription.ResetTranscriptionNode, AddonNPC, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null", typeof(ResetTranscriptionNode) },
                { "com.inetum.agent.nodes.transcription.ResetTranscriptionNode, com.inetum.agent.nodes, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null", typeof(ResetTranscriptionNode) },

                { "com.inetum.npc.nodes.ncp.SetNPCPersonaBehaviorNode, AddonNPC, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null", typeof(SetAgentBehaviorNode) },
                { "com.inetum.agent.nodes.persona.SetAgentBehaviorNode, com.inetum.agent.nodes, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null", typeof(SetAgentBehaviorNode) },
                { "com.inetum.npc.nodes.ncp.SetNPCPersonaDescriptionNode, AddonNPC, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null", typeof(SetAgentDescriptionNode) },
                { "com.inetum.agent.nodes.persona.SetAgentDescriptionNode, com.inetum.agent.nodes, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null", typeof(SetAgentDescriptionNode) },
                { "com.inetum.npc.nodes.ncp.SetNPCPersonaNode, AddonNPC, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null", typeof(SetAgentPersonaNode) },
                { "com.inetum.agent.nodes.persona.SetAgentPersonaNode, com.inetum.agent.nodes, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null", typeof(SetAgentPersonaNode) },
                { "com.inetum.npc.nodes.ncp.SetNPCPostPromptNode, AddonNPC, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null", typeof(SetAgentPostPromptNode) },
                { "com.inetum.agent.nodes.persona.SetAgentPostPromptNode, com.inetum.agent.nodes, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null", typeof(SetAgentPostPromptNode) },
                { "com.inetum.npc.nodes.ncp.SetNPCSituationNode, AddonNPC, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null", typeof(SetAgentSituationNode) },
                { "com.inetum.agent.nodes.persona.SetAgentSituationNode, com.inetum.agent.nodes, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null", typeof(SetAgentSituationNode) },
                { "com.inetum.agent.nodes.persona.GetAgentPropertiesNode, com.inetum.agent.nodes, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null", typeof(GetAgentPropertiesNode) },

                { "com.inetum.npc.nodes.ncp.AIGPTRequestNode, AddonNPC, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null",
                    typeof(Intraverse.GraphEditor.AI.AIGPTRequestNode) }
            };
        }

        public IReadOnlyDictionary<string, Type> ConvertVariableTypes()
        {
            return new Dictionary<string, Type>()
            {
                { "com.inetum.npc.nodes.ncp.NPCPersona, AddonNPC, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null", typeof(AgentPersona) },
                { "com.inetum.agent.nodes.persona.AgentPersona, AddonNPC, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null", typeof(AgentPersona) },
                { "com.inetum.npc.nodes.transcription.Transcription, AddonNPC, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null", typeof(Transcription) },
                { "com.inetum.agent.nodes.transcription.Transcription, com.inetum.agent.nodes, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null", typeof(Transcription) }
            };
        }

        #region Agent nodes

        private static void NPCPersonaToAgentPersona(IEnumerable<GraphAnchor> inputs, IEnumerable<GraphAnchor> outputs)
        {
            foreach (GraphAnchor i in inputs)
            {
                if (i.Type.Contains("com.inetum.npc.nodes.ncp.NPCPersona") || i.Type.Contains("com.inetum.agent.nodes.persona.AgentPersona"))
                    i.Type = typeof(AgentPersona).AssemblyQualifiedName;
            }

            foreach (GraphAnchor o in outputs)
            {
                if (o.Type.Contains("com.inetum.npc.nodes.ncp.NPCPersona") || o.Type.Contains("com.inetum.agent.nodes.persona.AgentPersona"))
                    o.Type = typeof(AgentPersona).AssemblyQualifiedName;
            }
        }

        #endregion
    }
}
