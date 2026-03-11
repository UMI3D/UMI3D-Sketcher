using com.inetum.agent.actions;

using System.Collections.Generic;

namespace com.inetum.agent.persona
{
    /// <summary>
    /// Represents the persona of an agent, including its actions, behaviour, description, emotions, and situation.
    /// </summary>
    public interface IPersona
    {
        public const int INVALID_ID = -1;

        /// <summary>
        /// Unique persona identifier.
        /// </summary>
        int Id { get; set; }

        /// <summary>
        /// Gets or sets the name of the persona.
        /// </summary>
        string Name { get; set; }

        /// <summary>
        /// Gets or sets the list of actions available to the persona.
        /// </summary>
        IReadOnlyList<AgentAction> Actions { get; }

        /// <summary>
        /// Gets or sets the typical behaviour of this persona.
        /// </summary>
        string Behaviour { get; set; }

        /// <summary>
        /// Gets or sets the description of the identity of the persona.
        /// </summary>
        string Description { get; set; }

        /// <summary>
        /// Gets or sets the list of emotions associated with the persona.
        /// </summary>
        List<string> Emotions { get; set; }

        /// <summary>
        /// Gets or sets the current situation in which the persona is.
        /// </summary>
        string Situation { get; set; }

        /// <summary>
        /// Only use this method if you know what you are doing.
        /// </summary>
        /// <param name="action"></param>
        void AddAction(AgentAction action);

        /// <summary>
        /// Only use this method if you know what you are doing.
        /// </summary>
        void RemoveAction(AgentAction action);

        /// <summary>
        /// Only use this method if you know what you are doing.
        /// </summary>
        void ClearActions();
    }
}