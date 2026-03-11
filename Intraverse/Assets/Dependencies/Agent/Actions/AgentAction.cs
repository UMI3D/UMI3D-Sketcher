using com.inetum.agent.conversation;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace com.inetum.agent.actions
{
    public class AgentAction
    {
        /// <summary>
        /// Occurs when an agent action is detected and provides details about the action.
        /// </summary>
        /// <remarks>Subscribe to this event to receive notifications whenever an agent performs an action.
        /// The <see cref="AgentActionEventArgs"/> parameter contains information about the detected action.
        /// </remarks>
        public event Action<AgentActionEventArgs> OnActionDetected;

        /// <summary>
        /// Represents a method that handles the detection of an agent action and returns a task that yields an <see
        /// cref="IAgentActionResult"/>.
        /// </summary>
        /// <param name="args">The event data associated with the detected agent action. Cannot be <c>null</c>.</param>
        /// <param name="cancellationToken">An optional cancellation token that can be used to cancel the asynchronous operation.</param>
        /// <returns>A task that represents the asynchronous operation. The task result contains the outcome of the agent action.</returns>
        public delegate Task<IAgentActionResult> ActionTaskHandler(AgentActionEventArgs args, CancellationToken? cancellationToken = null);

        /// <summary>
        /// This <see cref="ActionTaskHandler"> is awaited when an agent action is detected.
        /// </summary>
        /// <remarks>The <see cref="AgentActionEventArgs"/> parameter contains information about the detected action.
        /// </remarks>
        public ActionTaskHandler ActionTask { get; set; }

        /// <summary>
        /// Occurs when an action has completed, providing the results of the action as a string.
        /// </summary>
        /// <remarks>Subscribers can use this event to perform follow-up operations or cleanup after a
        /// specific action finishes. The event is raised with the result as a string.</remarks>
        public event Action<string> OnActionEnded;

        public AgentAction()
        {
            this.Key = Guid.NewGuid().ToString();
        }

        /// <summary>
        /// Unique key for a NPC Action.
        /// </summary>
        public string Key { get; private set; }

        /// <summary>
        /// Action name.
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Action description.
        /// </summary>
        public string Description { get; set; }

        public bool IsAwaitable => this.ActionTask != null;

        public Dictionary<string, AgentActionParameter> Parameters { get; set; } = new();

        /// <summary>
        /// Notifies this action is detected
        /// </summary>
        /// <param name="user">User who triggers the action</param>
        /// <param name="message">Message which triggers the action</param>
        public Task<IAgentActionResult> Trigger(IConversationParticipant participant)
        {
            return Trigger(participant, participant, new AgentActionParameter[0]);
        }

        /// <summary>
        /// Notifies this action is detected
        /// </summary>
        /// <param name="user">User who triggers the action</param>
        /// <param name="message">Message which triggers the action</param>
        public Task<IAgentActionResult> Trigger(IConversationParticipant participant, IConversationParticipant caller, IEnumerable<AgentActionParameter> parameters)
        {
            return Trigger(participant, caller, parameters.ToDictionary(x => x.Name));
        }

        public async Task<IAgentActionResult> Trigger(IConversationParticipant participant, IConversationParticipant caller, Dictionary<string, AgentActionParameter> parameters)
        {
            AgentActionEventArgs arg = new() { action = this, participant = participant, parameters = parameters };

            try
            {
                OnActionDetected?.Invoke(arg);
            }
            catch (Exception ex)
            {
                return ActionResult.Failed(ex);
            }

            if (!this.IsAwaitable)
                return ActionResult.Success();

            try
            {
                return await this.ActionTask(arg, null) ?? ActionResult.Success();
            }
            catch (Exception e)
            {
                return ActionResult.Failed(e);
            }
        }

        public Task<IAgentActionResult> Trigger(IConversationParticipant participant, IConversationParticipant caller, JToken parametersToken)
            => Trigger(participant, caller, ConvertParameters(parametersToken));

        private Dictionary<string, AgentActionParameter> ConvertParameters(JToken parametersToken)
        {
            Dictionary<string, AgentActionParameter> parameters = new();

            string value = parametersToken.ToString();
            Dictionary<string, object> values = JsonConvert.DeserializeObject<Dictionary<string, object>>(value);

            foreach (KeyValuePair<string, object> argument in values)
            {
                if (this.Parameters.TryGetValue(argument.Key, out AgentActionParameter parameter))
                {
                    parameters.Add(
                        parameter.Name,
                        new AgentActionParameter(
                            parameter.Name,
                            parameter.Type,
                            argument.Value
                            )
                        );

                }
            }

            return parameters;
        }

        /// <summary>
        /// Declare that the action has ended to all listeners.
        /// </summary>
        /// <param name="result"></param>
        public void End(string result) => OnActionEnded?.Invoke(result);

        public override string ToString() => $"{nameof(AgentAction)} {this.Key}. Name : {this.Name}. Description {this.Description}";

        public class AgentActionEventArgs
        {
            /// <summary>
            /// Action that was triggered
            /// </summary>
            public AgentAction action;

            /// <summary>
            /// User who triggers this action.
            /// </summary>
            public IConversationParticipant participant;

            public Dictionary<string, AgentActionParameter> parameters = new();
        }
    }

    public interface IAgentActionResult
    {
        bool IsSuccess { get; }
        string Message { get; }
    }

    public class ActionResult : IAgentActionResult
    {
        public bool IsSuccess { get; }

        public string Message { get; }

        public ActionResult(bool isSuccess, string message)
        {
            this.IsSuccess = isSuccess;
            this.Message = message;
        }

        public static ActionResult Success(string message = "Action have been performed.")
            => new(true, message);

        public static ActionResult Failed(Exception exception)
            => Failed("Action has failed with exception: " + exception.Message);

        public static ActionResult Failed(string message = "Action has failed.")
            => new(false, message);
    }

    public class AgentActionParameter
    {
        public string Name { get; set; }
        public Type Type { get; set; }
        public object Value { get; set; }
        public bool Required { get; set; }

        public AgentActionParameter(string name, Type type, object value)
        {
            this.Name = name;
            this.Type = type;
            this.Value = value;
        }

        public AgentActionParameter(string name, Type type, object value, bool required)
        {
            this.Name = name;
            this.Type = type;
            this.Value = value;
            this.Required = required;
        }
    }
}