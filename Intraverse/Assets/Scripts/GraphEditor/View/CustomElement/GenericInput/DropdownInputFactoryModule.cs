using Intraverse.GraphEditor.Common.Serializer;
using System;
using UnityEngine.UIElements;

namespace Intraverse.GraphEditor.View.CustomElement.GenericInput
{
    /// <summary>
    /// Input Generator for DropdownType
    /// </summary>
    public class DropdownInputFactoryModule : GenericInputModuleFactory
    {
        public override bool CanHandle(Type type) => type is not null && type == typeof(DropdownType);

        public override VisualElement GenerateInputElement(Type type, Action<object> onValueChanged, ulong graphId, string filter)
        {
            DropdownTypeField input = new();

            input.RegisterValueChangedCallback(e =>
            {
                DropdownType dropdownType = new()
                {
                    Index = input.index,
                    Choices = input.choices
                };

                onValueChanged?.Invoke(GraphObjectSerializer.TrySerialize(dropdownType));
            });
            return input;
        }

        public override void SetValueForInputElement(Type type, VisualElement input, string serializedValue)
        {
            DropdownType dd = GraphObjectSerializer.TryDeserialize<DropdownType>(type, serializedValue);
            (input as DropdownTypeField)?.UpdateChoices(dd.Choices, dd.Index);
        }
    }
}