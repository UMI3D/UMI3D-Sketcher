using UnityEngine.UIElements;

namespace DigitalTwinMaker.Inspector
{
    public class InspectorDropdownStringField : AbstractInspectorDropdownField<string>
    {
        public new class UxmlFactory : UxmlFactory<InspectorDropdownStringField, UxmlTraits> { }

        protected override string GetDefaultValue()
        {
            return string.Empty;
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        /// <param name="newValue"></param>
        protected override void NotifyValueChanged(string newValue)
        {
            if (string.IsNullOrEmpty(newValue))
                this.currentChoiceLabel.text = defaultUnknownValue;
            else
                base.NotifyValueChanged(newValue);
        }
    }
}