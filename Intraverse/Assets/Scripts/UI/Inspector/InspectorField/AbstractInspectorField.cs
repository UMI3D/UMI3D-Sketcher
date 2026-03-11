using DigitalTwinMaker.UI;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;

namespace DigitalTwinMaker.Inspector
{
    /// <summary>
    /// Base class for all inspector fields.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public abstract class AbstractInspectorField<T> : VisualElement
    {
        #region Static Fields

        public static readonly string ussBaseInspectorFieldClassName = "base-inspector-field";

        public static readonly string ussBaseInspectorForDisabledClassName = "base-inspector-field--disabled";

        public static readonly string ussValueContainerClassName = "base-inspector__value-container";
        public static readonly string ussValueNoLabelContainerClassName = "base-inspector__value-container--no-label";

        public static readonly string defaultUnknownValue = "---";

        #endregion

        #region UIBuilder

        public new class UxmlTraits : VisualElement.UxmlTraits
        {
            protected UxmlStringAttributeDescription labelStrAttr =
                new UxmlStringAttributeDescription { name = "label"};

            public override IEnumerable<UxmlChildElementDescription> uxmlChildElementsDescription
            {
                get { yield break; }
            }

            public override void Init(VisualElement ve, IUxmlAttributes bag, CreationContext cc)
            {
                base.Init(ve, bag, cc);
                var ate = ve as AbstractInspectorField<T>;

                if (ate != null)
                    ate.Label = labelStrAttr.GetValueFromBag(bag, cc);
            }
        }

        #endregion

        #region Fields

        public delegate void OnValueChangedDelegate(T newValue, bool firstModification);

        /// <summary>
        /// Event triggered when <see cref="Value"/> changed.
        /// </summary>
        public event OnValueChangedDelegate OnValueChanged;

        /// <summary>
        /// Current field's value.
        /// </summary>
        public T Value { get; protected set; }

        /// <summary>
        /// is currently field's value unknown, because its value has never been set or because <see cref="SetValue(IEnumerable{T})"/>
        /// </summary>
        public bool ValueUnknown { get; private set; } = true;

        /// <summary>
        /// Is this element focused.
        /// </summary>
        protected bool isFocused = false;

        protected bool isFirstModification = true;

        private string label = string.Empty;

        /// <summary>
        /// Textfield of <see cref="textfield"/>.
        /// </summary>
        public string Label
        {
            get => label;
            set
            {
                if (label != value)
                {
                    label = value;
                    NotifyLabelChanged(label);
                }
            }
        }

        #endregion

        #region Methods

        /// <summary>
        /// Default constructor
        /// </summary>
        public AbstractInspectorField()
        {
            AddToClassList(ussBaseInspectorFieldClassName);

            RegisterCallback<FocusInEvent>(e => { isFocused = true; UIManager.Instance.inputBeingModified.Add(this); isFirstModification = true; });
            RegisterCallback<FocusOutEvent>(e => { isFocused = false; UIManager.Instance.inputBeingModified.Remove(this); });
        }

        /// <summary>
        /// Sets <see cref="Value"/> and raises an event if <see cref="Value"/> has changed.
        /// </summary>
        /// <param name="value"></param>
        /// <returns>Returns true if value has changed</returns>
        public virtual bool SetValue(T value)
        {
            var hasChanged = SetValueWithoutNotify(value);
            if (hasChanged)
                OnValueChanged?.Invoke(value, IsFirstModification());

            return hasChanged;
        }

        /// <summary>
        /// Sets <see cref="Value"/> without raising an event.
        /// </summary>
        /// <param name="value"></param>
        /// <returns>Returns true if value has changed</returns>
        public virtual bool SetValueWithoutNotify(T value)
        {
            if (!ValueUnknown && AreValuesEqual(Value, value))
            {
                return false;
            }

            this.Value = value;
            ValueUnknown = false;
            NotifyValueChanged(this.Value);

            return true;
        }

        /// <summary>
        /// Sets <see cref="Value"/> if all <paramref name="values"/> are the same, raises an event if <see cref="Value"/> has changed.
        /// </summary>
        /// <param name="value"></param>
        /// <returns>Returns true if value has changed</returns>
        public virtual bool SetValue(IEnumerable<T> values)
        {
            var hasChanged = SetValueWithoutNotify(values);
            if (hasChanged && isFocused)
            {
                OnValueChanged?.Invoke(Value, IsFirstModification());
            }

            return hasChanged;
        }

        /// <summary>
        /// Sets <see cref="Value"/> if all <paramref name="values"/> are the same without raising an event.
        /// </summary>
        /// <param name="value"></param>
        /// <returns>Returns true if value has changed</returns>
        public virtual bool SetValueWithoutNotify(IEnumerable<T> values)
        {
            int count = values.Count();

            if (count == 0)
            {
                Debug.LogError("Impossible to set value from an empty list");
                return false;
            }

            bool areValuesEqual = true;
            T first = values.First();

            for (int i = 1; i < count; i++)
            {
                if (!AreValuesEqual(first, values.ElementAt(i)))
                {
                    areValuesEqual = false;
                    break;
                }
            }

            if (areValuesEqual)
            {
                return SetValueWithoutNotify(first);
            }
            else
            {
                SetValueUnknown();

                return false;
            }
        }

        /// <summary>
        /// Can <paramref name="valA"/> and <paramref name="valB"/> be considered as equals (or similar) ?
        /// Used by <see cref="SetValue(T)"/>, <see cref="SetValueWithoutNotify(T)"/>, <see cref="SetValue(IEnumerable{T})"/> and <see cref="SetValueWithoutNotify(IEnumerable{T})"/>.
        /// </summary>
        /// <param name="valA"></param>
        /// <param name="valB"></param>
        /// <returns></returns>
        protected virtual bool AreValuesEqual(T valA, T valB)
        {
            return EqualityComparer<T>.Default.Equals(valA, valB);
        }

        /// <summary>
        /// Sets that currently field's value is unknown, because its value has never been set or because <see cref="SetValue(IEnumerable{T})"/>
        /// or <see cref="SetValueWithoutNotify(IEnumerable{T})"/> was used with different values
        /// </summary>
        public virtual void SetValueUnknown()
        {
            Value = default;
            ValueUnknown = true;
            NotifyValueUnkown();
        }

        /// <summary>
        /// Notifies UI that value is currently unknown;
        /// </summary>
        protected abstract void NotifyValueUnkown();

        /// <summary>
        /// Notifies UI that value has changed;
        /// </summary>
        protected abstract void NotifyValueChanged(T newValue);

        /// <summary>
        /// Returns true if this field was modified for the first time.
        /// </summary>
        /// <returns></returns>
        protected virtual bool IsFirstModification()
        {
            var res = isFirstModification;

            isFirstModification = false;

            return res;
        }

        /// <summary>
        /// Enables or disables the element to make it usable or not by users.
        /// </summary>
        /// <param name="active"></param>
        public virtual void SetActive(bool active)
        {
            SetEnabled(active);

            if (active)
                RemoveFromClassList(ussBaseInspectorForDisabledClassName);
            else if (!ClassListContains(ussBaseInspectorForDisabledClassName))
                AddToClassList(ussBaseInspectorForDisabledClassName);
        }

        /// <summary>
        /// Notifies <see cref="Label"/> changed.
        /// </summary>
        /// <param name="label"></param>
        protected abstract void NotifyLabelChanged(string label);

        #endregion
    }
}