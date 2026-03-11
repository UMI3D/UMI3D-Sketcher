using com.inetum.agent.actions;
using com.inetum.agent.conversation;
using com.inetum.agent.gpt;
using com.inetum.agent.persona;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace com.inetum.agent
{
    /// <summary>
    /// Interface representing an AI agent capable of conversation, answering, and action triggering.
    /// </summary>
    public interface IAgent : IDiscussible, INameable
    {
        /// <summary>
        /// Gets a value indicating whether the agent is available for interaction.
        /// </summary>
        bool Available { get; }

        /// <summary>
        /// Gets a value indicating whether the agent is enabled.
        /// </summary>
        bool IsEnabled { get; }

        /// <summary>
        /// Enables the agent.
        /// </summary>
        void Enable();

        /// <summary>
        /// Disables the agent.
        /// </summary>
        void Disable();

        /// <summary>
        /// Gets a value indicating whether the agent is initialized.
        /// </summary>
        bool IsInitialized { get; }

        /// <summary>
        /// Gets or sets a value indicating whether the agent can be interrupted during its answer and react accordingly.
        /// </summary>
        bool CanBeInterrupted { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the agent should answer incoming inputs with sentences.
        /// </summary>
        bool ShouldAnswer { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the agent should trigger actions when answering.
        /// </summary>
        bool ShouldTriggerActions { get; set; }

        string PostPromptInstruction { get; set; }

        /// <summary>
        /// Agent persona.
        /// </summary>
        IPersona Persona { get; set; }

        /// <summary>
        /// Event triggered when the conversation history with the agent is reset.
        /// </summary>
        event Action OnConversationReset;

        /// <summary>
        /// Event triggered when the agent fails to answer due to an exception.
        /// </summary>
        event Action<Exception> OnFailedAnswering;

        /// <summary>
        /// Event triggered when the agent is interrupted during answering.
        /// </summary>
        event Action OnInterrupt;

        /// <summary>
        /// Event triggered when the agent starts answering a participant.
        /// </summary>
        event Action<AgentAnswer> OnStartAnswering;

        /// <summary>
        /// Event triggered when the agent starts a sentence.
        /// </summary>
        event Action<GeneratedAgentSentence> OnStartSentence;

        /// <summary>
        /// Pronounced sentenced.
        /// </summary>
        event Action<string> OnStartTelling;

        /// <summary>
        /// Event triggered when the agent stops answering a participant.
        /// </summary>
        event Action<AgentAnswer> OnStopAnswering;

        /// <summary>
        /// Expected pronounced sentence, estimated pronounced sentence.
        /// </summary>
        event Action<string> OnStopTelling;

        /// <summary>
        /// Event triggered when the agent is disabled.
        /// </summary>
        event Action OnDisabled;

        /// <summary>
        /// Event triggered when the agent is enabled.
        /// </summary>
        event Action OnEnabled;

        /// <summary>
        /// Event triggered when the agent is initialized.
        /// </summary>
        event Action OnInit;

        /// <summary>
        /// Context information for agent replies.
        /// </summary>
        public struct Context
        {
            /// <summary>
            /// The participant to whom the agent is answering.
            /// </summary>
            public IConversationParticipant ParticipantAnsweringTo;

            /// <summary>
            /// The input string to answer to.
            /// </summary>
            public string InputToAnswerTo;

            /// <summary>
            /// The attached files in the input.
            /// </summary>
            public IEnumerable<IConversationFile> InputAttachedFiles;
        }

        /// <summary>
        /// Asynchronously replies to a participant with the given input.
        /// </summary>
        /// <param name="participant">The participant to reply to.</param>
        /// <param name="input">The input string to answer.</param>
        /// <param name="cancellationToken">Optional cancellation token.</param>
        /// <returns>A task representing the asynchronous operation.</returns>
        Task ReplyAsync(IConversationParticipant participant, string input, IEnumerable<IConversationFile> attachedFiles = null, CancellationToken cancellationToken = default);

        /// <summary>
        /// Asynchronously replies using the provided context.
        /// </summary>
        /// <param name="reply">The reply context.</param>
        /// <param name="cancellationToken">Optional cancellation token.</param>
        /// <returns>A task representing the asynchronous operation.</returns>
        Task ReplyAsync(Context reply, CancellationToken cancellationToken = default);

        /// <summary>
        /// Asynchronously answers with a generated answer using the provided context.
        /// </summary>
        /// <param name="context">The context for the answer.</param>
        /// <param name="answer">The generated agent answer.</param>
        /// <param name="cancellationToken">Optional cancellation token.</param>
        /// <returns>A task representing the asynchronous operation.</returns>
        Task Answer(Context context, GeneratedAgentAnswer answer, IEnumerable<IConversationFile> attachedFiles = null, CancellationToken cancellationToken = default);

        /// <summary>
        /// Interrupts the agent during its answer.
        /// </summary>
        void Interrupt(bool force = false);

        /// <summary>
        /// Resets the conversation history of the agent.
        /// </summary>
        void ResetHistory();

        IReadOnlyList<GPTMessage> GetHistory(bool ignoreTools = false, bool ignoreUnendedExchanges = false);

        void AddToHistory(GPTMessage message);

        /// <summary>
        /// Message to say and action to perform after
        /// </summary>
        /// <param name="message"></param>
        /// <param name="callback"></param>
        void AddMessageToQueue(string message, Action callback);

        /// <summary>
        /// Message to say, files to attach and action to perform after
        /// </summary>
        /// <param name="message"></param>
        /// <param name="attachedFiles"></param>
        /// <param name="callback"></param>
        void AddMessageToQueue(string message, IEnumerable<IConversationFile> attachedFiles, Action callback);

        /// <summary>
        /// Adds an action to the agent's list of available actions.
        /// </summary>
        /// <param name="action"></param>
        void AddAction(AgentAction action);

        /// <summary>
        /// Removes an action from the agent's list of available actions.
        /// </summary>
        /// <param name="action"></param>
        void RemoveAction(AgentAction action);

        /// <summary>
        /// Clears all actions to detect.
        /// </summary>
        void ClearActions();

        /// <summary>
        /// If exists, returns the action triggered when the discussion is considered as concluded.
        /// </summary>
        /// <returns></returns>
        AgentAction GetConclusionAction();

        /// <summary>
        /// Get all current agent actions.
        /// </summary>
        /// <returns></returns>
        IReadOnlyList<AgentAction> GetActions();
    }
}