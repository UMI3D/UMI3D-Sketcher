using com.inetum.agent.conversation;
using Intraverse.GraphEditor.AI.Transcript;
using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Controller;
using Intraverse.GraphEditor.Controller.Node;

namespace Intraverse.GraphEditor.AI.Agent
{
    public abstract class AbstractAgentNode : AbstractNodeController
    {
        public const string AGENT_COMPONENT_NAME = "Agent";

        public const string AGENT_COMPONENT_TOOLTIP = "Agent Component";

        protected AbstractAgentNode(IGraphController controller) : base(controller)
        {
        }

#if UNITY_REFERENCES

        /// <summary>
        /// Default color to define npc nodes.
        /// </summary>
        public static readonly (UnityEngine.Color baseColor, UnityEngine.Color hoverColor) npcNodeColor =
            (new(216f / 255f, 0, 115f / 255f), new(128f / 255f, 0, 68f / 255f));

        /// <summary>
        /// Default color to define ai nodes.
        /// </summary>
        public static readonly (UnityEngine.Color baseColor, UnityEngine.Color hoverColor) aiNodeColor =
            (new(0, 115f / 255f, 216f / 255f), new(0, 68f / 255f, 128f / 255f));

        /// <summary>
        /// Defines color for transcription.
        /// </summary>
        public static readonly (UnityEngine.Color baseColor, UnityEngine.Color hoverColor) transcriptionColor =
            (new(115f / 255f, 216f / 255f, 0), new(68f / 255f, 128f / 255f, 0));

        protected override void DefineNode()
        {

            this.Node.Color = npcNodeColor;
            GraphEditorColor.AddColorForType(typeof(AgentPersona), npcNodeColor);
            GraphEditorColor.AddColorForType(typeof(Transcription), transcriptionColor);
            GraphEditorColor.AddColorForType(typeof(IConversationParticipant), GraphEditorColor.userColor);

        }
#endif

    }
}
