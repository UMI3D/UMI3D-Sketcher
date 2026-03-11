
using Gfi.Utils.Json;
using System;
using UnityEngine.Events;

namespace dtm.process.variable
{
    public interface IAbstractProcessVariable
    {
        public ulong Id { get; }

        public string Name { get; }

        ProcessVariableInformation GetInformation();

        void SetDataFromInformation(ProcessVariableInformation information);

        void ReceiveMessage(ProcessVariableMessage message);

        void Delete();
    }

    public abstract class AbstractProcessVariable<T> : IAbstractProcessVariable
    {
        #region Fields

        /// <summary>
        /// Unique id for AbstractProcessVariable
        /// </summary>
        public ulong Id { get; private set; }

        /// <summary>
        /// Name of the variable
        /// </summary>
        public string Name { get; set; }

        private T _value = default(T);

        /// <summary>
        /// Value stored by the variable;
        /// </summary>
        protected T value
        {
            get => _value;
            set
            {
                if (!ValueEquals(value))
                {
                    _value = value;
                    OnValueChanged?.Invoke();
                }
            }
        }

        /// <summary>
        /// Event triggered each time the value of this variable changes.
        /// </summary>
        private readonly ProcessVariableChanged<T> OnValueChanged = new ProcessVariableChanged<T>();

        #endregion

        #region Methods

        /// <summary>
        /// Creates a new <see cref="AbstractProcessVariable"/> and registers it.
        /// </summary>
        public AbstractProcessVariable(string name)
        {
            Id = ProcessVariablesManager.GenerateProcessVariableID();
            Init();

            Name = name;

            PlayAPI.onProcessVariableCreated.Invoke(GetInformation());
        }

        /// <summary>
        /// Creates a new <see cref="AbstractProcessVariable"/> with a default value.
        /// </summary>
        /// <param name="value"></param>
        public AbstractProcessVariable(string name, T value) : this(name)
        {
            this.value = value;
        }

        /// <summary>
        /// Creates a variable from a save.
        /// </summary>
        /// <param name="information"></param>
        public AbstractProcessVariable(ProcessVariableInformation information)
        {
            Id = Convert.ToUInt64(information.id);
            Init();

            Name = information.name;
            SetDataFromInformation(information);

            PlayAPI.onProcessVariableCreated.Invoke(GetInformation());
        }

        private void Init()
        {
            ProcessVariablesManager.RegisterProcessVariable(this);
            PlayAPI.onUMI3DLaunched.AddListener(ResetValue);
        }

        /// <summary>
        /// Deletes the variable : clears data and unregister it.
        /// </summary>
        public virtual void Delete()
        {
            PlayAPI.onUMI3DLaunched.RemoveListener(ResetValue);
            ProcessVariablesManager.Variables.Remove(Id);
            PlayAPI.onProcessVariableDeleted.Invoke(GetInformation());
        }

        /// <summary>
        /// Returns a description of the variable.
        /// </summary>
        /// <returns></returns>
        public abstract ProcessVariableInformation GetInformation();

        /// <summary>
        /// Sets the fields of the class according to values stored in <paramref name="information"/>.
        /// </summary>
        /// <param name="information"></param>
        public abstract void SetDataFromInformation(ProcessVariableInformation information);

        /// <summary>
        /// Fills the fields of <see cref="ProcessVariableInformation"/> which be filled by based class.
        /// </summary>
        public virtual void FillInformationData(ProcessVariableInformation info)
        {
            info.id = Id.ToString();
            info.name = Name;
            info.variableType = GetType().ToString();
        }

        public virtual void ReceiveMessage(ProcessVariableMessage message)
        {
            switch (message)
            {
                case SetProcessVariableName setNameMessage:
                    Name = setNameMessage.name;
                    PlayAPI.onProcessVariableModified.Invoke(GetInformation());
                    break;
                default:
                    break;
            }
        }

        /// <summary>
        /// Checks if <paramref name="v"/> is equals to current value.
        /// </summary>
        /// <param name="v"></param>
        /// <returns></returns>
        public abstract bool ValueEquals(T v);

        /// <summary>
        /// Gets current value;
        /// </summary>
        /// <returns></returns>
        public T GetValue()
        {
            return _value;
        }

        /// <summary>
        /// Sets value of the variable.
        /// </summary>
        /// <param name="v"></param>
        public virtual void SetValue(T v)
        {
            value = v;
        }

        /// <summary>
        /// Resets the value to a default. Override this methde to custom this default value.
        /// </summary>
        public virtual void ResetValue()
        {
            value = default(T);
        }

        #endregion
    }

    public class ProcessVariableChanged<T> : UnityEvent
    {

    }

    #region Message

    public class ProcessVariableInformation : JsonEntity
    {
        public string id;
        public string name;

        public string variableType;
    }

    public class ProcessVariableMessage : JsonEntity
    {
    }

    public class SetProcessVariableName : ProcessVariableMessage
    {
        public string name;
    }

    #endregion
}

