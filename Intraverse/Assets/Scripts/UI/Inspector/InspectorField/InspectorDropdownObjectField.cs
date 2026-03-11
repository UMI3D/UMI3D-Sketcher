using System;
using UnityEngine.UIElements;

namespace DigitalTwinMaker.Inspector
{
    public class InspectorDropdownObjectField : AbstractInspectorDropdownField<object>
    {
        public new class UxmlFactory : UxmlFactory<InspectorDropdownObjectField, UxmlTraits> { }

        protected override object GetDefaultValue()
        {
            return null;
        }

        /// <summary>
        /// If is used for a enum type, auto set its options.
        /// </summary>
        /// <param name="enumType"></param>
        public void SetEnumType(Type enumType)
        {
            foreach (object value in Enum.GetValues(enumType))
            {
                AddOption(value, value.ToString());
            }
        }
    }
}