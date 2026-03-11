using System;
using System.Collections.Generic;
using System.Linq;
using umi3d.edk;
using UnityEditor;

namespace Dreamtime.Utils.AsyncAnimator
{
    /// <summary>
    /// Animator state machine for a particular user.
    /// </summary>
    public class AsyncAnimator
    {
        /// <summary>
        /// User owning the animator
        /// </summary>
        protected UMI3DUser user;

        /// <summary>
        /// Current state of the machine for the owning user.
        /// </summary>
        public AbstractState CurrentState { get; protected set; }

        /// <summary>
        /// Included states in the state machine.
        /// </summary>
        public List<AbstractState> States = new();

        /// <summary>
        /// Ways to go from one state to another.
        /// </summary>
        public List<Transition> Transitions = new();

        /// <summary>
        /// Values that could be modified and affect transitions.
        /// </summary>
        public List<Parameter> Parameters = new();

        public AsyncAnimator(UMI3DUser user, AbstractState startState)
        {
            this.user = user;
            this.CurrentState = startState;
        }

        /// <summary>
        /// Start the state machine.
        /// </summary>
        /// <returns>Operations to dispatch to init the state machine.</returns>
        public virtual IEnumerable<Operation> Start()
        {
            return this.CurrentState.Activate(this.user);
        }

        /// <summary>
        /// Set a parameter value. Will trigger transitions.
        /// </summary>
        /// <param name="parameterName"></param>
        /// <param name="value"></param>
        /// <returns>Operations to dispatch to go to that new state.</returns>
        public virtual IEnumerable<Operation> SetParameter(string parameterName, object value)
        {
            Parameter parameter = this.Parameters.Find(x => x.Name == parameterName);
            if (parameter == null)
                return null;

            return SetParameter(parameter, value);
        }

        /// <summary>
        /// Set a parameter value. Will trigger transitions.
        /// </summary>
        /// <param name="success">If the transition lead to a new state.</param>
        /// <returns>Operations to dispatch to go to that new state.</returns>
        public IEnumerable<Operation> SetParameter(Parameter parameter, object value)
        {
            parameter.Value = value;
            return TryTransite(out _);
        }

        /// <summary>
        /// Try to go from the current state to another based on the parameters values and transitions.
        /// </summary>
        /// <param name="success">If the transition lead to a new state.</param>
        /// <returns>Operations to dispatch to go to that new state.</returns>
        protected IEnumerable<Operation> TryTransite(out bool success)
        {
            success = false;
            List<Operation> operations = new();
            AbstractState nextState = FindNextState(this.CurrentState);

            if (nextState == this.CurrentState)
                return null;

            UnityEngine.Debug.Log($"Transiting form state {this.CurrentState.stateName} to state {nextState.stateName}");
            operations.AddRange(this.CurrentState.Deactivate(this.user));
            operations.AddRange(nextState.Activate(this.user));

            this.CurrentState = nextState;
            success = true;
            return operations;
        }

        /// <summary>
        /// Look for the next available state based on parameters values.
        /// </summary>
        /// <param name="stateFrom"></param>
        /// <param name="visitedStates"></param>
        /// <returns></returns>
        protected AbstractState FindNextState(AbstractState stateFrom, List<AbstractState> visitedStates = null)
        {
            visitedStates ??= new();
            var availableTransitions = (from transition in this.Transitions
                                        where transition.StateFrom == stateFrom
                                        select transition).ToList();

            foreach (Transition transition in availableTransitions)
            {
                if (transition.conditions.All(x => x.Check(this.Parameters))
                    && !visitedStates.Contains(transition.StateTo))
                {
                    visitedStates.Add(transition.StateFrom);
                    return FindNextState(transition.StateTo, visitedStates);
                }
            }

            return stateFrom;
        }

        /// <summary>
        /// State in the animator, can be activated or deactivated.
        /// </summary>
        public abstract class AbstractState
        {
            public string stateName;

            protected AbstractState(string stateName)
            {
                this.stateName = stateName;
            }

            /// <summary>
            /// Apply the state.
            /// </summary>
            /// <param name="user"></param>
            /// <returns></returns>
            public abstract IEnumerable<Operation> Activate(UMI3DUser user);

            /// <summary>
            /// Unapply the state.
            /// </summary>
            /// <param name="user"></param>
            /// <returns></returns>
            public abstract IEnumerable<Operation> Deactivate(UMI3DUser user);
        }

        /// <summary>
        /// Default state that does nothing.
        /// </summary>
        public class EmptyState : AbstractState
        {
            public EmptyState(string stateName) : base(stateName)
            {
            }

            public override IEnumerable<Operation> Activate(UMI3DUser user)
            {
                return new List<Operation>();
            }

            public override IEnumerable<Operation> Deactivate(UMI3DUser user)
            {
                return new List<Operation>();
            }
        }

        /// <summary>
        /// Condition for a transition
        /// </summary>
        public class Condition
        {
            private System.Func<List<Parameter>, bool> checkAction;

            public Condition(Func<List<Parameter>, bool> checkAction)
            {
                this.checkAction = checkAction;
            }

            public bool Check(List<Parameter> parameters)
            {
                return this.checkAction.Invoke(parameters);
            }
        }

        /// <summary>
        /// Transition from one state to another state of the machine when conditions are true.
        /// </summary>
        public class Transition
        {
            public AbstractState StateFrom;
            public AbstractState StateTo;

            public List<Condition> conditions;

            public Transition(AbstractState stateFrom, AbstractState stateTo, List<Condition> conditions)
            {
                this.StateFrom = stateFrom;
                this.StateTo = stateTo;
                this.conditions = conditions;
            }
        }

        /// <summary>
        /// State machine parameter
        /// </summary>
        public class Parameter
        {
            public string Name => this.name;
            protected string name;

            public Parameter(string name, object value)
            {
                this.name = name;
                this.Value = value;
            }

            public virtual object Value { get; set; }
        }

        /// <summary>
        /// State machine parameter
        /// </summary>
        public class Parameter<T> : Parameter
        {
            public Parameter(string name, object value) : base(name, value)
            {
            }

            public new T Value => (T)base.Value;
        }
    }
}