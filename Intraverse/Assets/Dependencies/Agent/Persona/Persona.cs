using com.inetum.agent.actions;

using System.Collections.Generic;

namespace com.inetum.agent.persona
{
    public class Persona : IPersona
    {
        public int Id { get; set; } = IPersona.INVALID_ID;
        public string Name { get; set; } = string.Empty;
        public string Behaviour { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Situation { get; set; } = string.Empty;
        public List<string> Emotions { get; set; } = new List<string>();
        public List<AgentAction> action = new List<AgentAction>();
        public IReadOnlyList<AgentAction> Actions => action.AsReadOnly();

        public void AddAction(AgentAction action)
        {
            this.action.Add(action);
        }

        public void RemoveAction(AgentAction action)
        {
            this.action.Remove(action);
        }

        public void ClearActions()
        {
            this.action.Clear();
        }
    }
}