namespace Intraverse.GraphEditor.AI.Agent
{
    /// <summary>
    /// A class which stores <see cref="ComponentNPC"/> properties (description, situation, behaviors and pots prompt)
    /// </summary>
    [System.Serializable]
    public class AgentPersona
    {
        public const string label = "Agent Persona";

        public string description = string.Empty;

        public string situation = string.Empty;

        public string behavior = string.Empty;

        public override string ToString() => $"[Agent Persona]\n<b>Description</b> {this.description}.\n<b>Situation</b> {this.situation}.\n<b>Behavior</b> {this.behavior}.";
    }
}