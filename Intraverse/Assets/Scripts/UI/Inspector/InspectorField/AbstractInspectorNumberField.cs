using UnityEngine;
using UnityEngine.UIElements;

namespace DigitalTwinMaker.Inspector
{
    public abstract class AbstractInspectorNumberField<T> : AbstractInspectorField<T>
    {
        #region Fields

        public static readonly string ussClassName = "inspector-float-field";

        TextField textField;

        #endregion

        /// <summary>
        /// Default constructor.
        /// </summary>
        public AbstractInspectorNumberField() : this(string.Empty)
        {

        }

        /// <summary>
        /// Constructor with label.
        /// </summary>
        /// <param name="label"></param>
        public AbstractInspectorNumberField(string label)
        {
            AddToClassList(ussClassName);

            textField = new TextField(label);
            textField.value = "0";

            textField.RegisterValueChangedCallback(ev => {

                if (Application.isPlaying)
                    OnTextFieldValueChanged(ev);
            });

            textField.RegisterCallback<FocusEvent>(e => {
                if (!ValueUnknown)
                    textField.SetValueWithoutNotify(Value.ToString());
            });

            Add(textField);

            Label = label;
        }

        protected abstract void OnTextFieldValueChanged(ChangeEvent<string> ev);

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        /// <param name="newValue"></param>
        protected override void NotifyValueChanged(T newValue)
        {
            textField.SetValueWithoutNotify(newValue.ToString());
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        protected override void NotifyValueUnkown()
        {
            textField.SetValueWithoutNotify(defaultUnknownValue);
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        /// <param name="label"></param>
        /// <exception cref="System.NotImplementedException"></exception>
        protected override void NotifyLabelChanged(string label)
        {
            textField.label = label;
        }
    }
}