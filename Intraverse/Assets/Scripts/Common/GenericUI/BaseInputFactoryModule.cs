#if UNITY_REFERENCES
using Intraverse.Common.GenericUIElement.CustomElement;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;
using static Intraverse.Common.GenericUIElement.CustomElement.GenericObjectDropdownField;

namespace Intraverse.Common.GenericUIElement
{
    public class BaseInputFactoryModule : InputFieldFactoryModule
    {
        /// <inheritdoc/>
        public override bool CanHandle(Type type)
        {
            switch (type)
            {
                case Type _ when type == typeof(string):
                case Type _ when type == typeof(int):
                case Type _ when type == typeof(float):
                case Type _ when type == typeof(bool):
                case Type _ when type == typeof(Vector2):
                case Type _ when type == typeof(Vector3):
                case Type _ when type == typeof(Vector4):
                case Type _ when type == typeof(Quaternion):
                case Type _ when type == typeof(Color):
                case Type _ when type == typeof(Type):
                case Type _ when type.IsEnum:
                    return true;
                default:
                    return false;
            }
        }

        /// <inheritdoc/>
        public override VisualElement GenerateInput(Type type, Action<object> onValueChanged, string filter, object context)
        {
            VisualElement input = null;
            switch (type)
            {
                case Type when type == typeof(string):

                    input = GenerateStringInput(onValueChanged, filter);

                    break;
                case Type when type == typeof(int):
                    input = new GenericIntegerField();
                    input.RegisterCallback<FocusOutEvent>(e => onValueChanged?.Invoke((input as GenericIntegerField).Value));
                    break;
                case Type when type == typeof(float):
                    input = new GenericFloatField();
                    input.RegisterCallback<FocusOutEvent>(e => onValueChanged?.Invoke((input as GenericFloatField).Value));
                    break;
                case Type when type == typeof(bool):
                    input = new GenericToggleField();
                    (input as GenericToggleField).RegisterValueChangedCallback(e => onValueChanged?.Invoke(e.newValue));
                    break;
                case Type when type == typeof(Vector2):
                    input = new GenericVector2Field();
                    input.RegisterCallback<FocusOutEvent>(e =>
                    {
                        if (e.target is not TextElement)
                            return;

                        onValueChanged?.Invoke((input as GenericVector2Field).Value);
                    });
                    break;
                case Type when type == typeof(Vector3):
                    input = new GenericVector3Field();
                    input.RegisterCallback<FocusOutEvent>(e =>
                    {
                        if (e.target is not TextElement)
                            return;

                        onValueChanged?.Invoke((input as GenericVector3Field).Value);
                    });
                    break;
                case Type when type == typeof(Vector4):
                    input = new GenericVector4Field();
                    input.RegisterCallback<FocusOutEvent>(e =>
                    {
                        if (e.target is not TextElement)
                            return;

                        onValueChanged?.Invoke((input as GenericVector4Field).Value);
                    });
                    break;
                case Type when type == typeof(Quaternion):
                    input = new GenericVector3Field();
                    input.RegisterCallback<FocusOutEvent>(e =>
                        {
                            if (e.target is not TextElement)
                                return;

                            Vector3 eulerValue = (input as GenericVector3Field).Value;

                            if (eulerValue.x == IMultiValueField.UNKNOWN_VALUE_NUMBER_FIELD ||
                                eulerValue.y == IMultiValueField.UNKNOWN_VALUE_NUMBER_FIELD ||
                                eulerValue.z == IMultiValueField.UNKNOWN_VALUE_NUMBER_FIELD)
                            {
                                onValueChanged?.Invoke(eulerValue);
                            }
                            else
                            {
                                onValueChanged?.Invoke(Quaternion.Euler(eulerValue));
                            }
                        });
                    break;
                case Type when type == typeof(Color):
                    input = new GenericColorField();
                    (input as GenericColorField).OnValueChanged += c => onValueChanged?.Invoke(c);
                    break;
                case Type when type == typeof(Type):
                    input = new GenericObjectDropdownField();
                    Type choiceType = Type.GetType(filter);

                    if (choiceType is null)
                    {
                        Debug.LogError("An anchor of type System.Type must have a filter set a type not to display all types available. Choices will be all non abstract class which implements this filer type");
                    }
                    else
                    {
                        List<(string label, object type)> choices = new();

                        choices.Add(("---", null));

                        foreach (Type t in AppDomain.CurrentDomain.GetAssemblies()
                            .SelectMany(s => s.GetTypes())
                            .Where(type => type.IsClass && !type.IsAbstract && choiceType.IsAssignableFrom(type))
                            .OrderBy(type => type.Name))
                        {
                            choices.Add((t.Name.StartsWith("Component") ? t.Name[9..] : t.Name, t));
                        }

                        (input as GenericObjectDropdownField).SetChoices(choices);
                        (input as GenericObjectDropdownField).OnValueChanged += (v) =>
                        {
                            onValueChanged?.Invoke(v);
                        };
                    }

                    break;

                case Type when type.IsEnum:

                    Dictionary<object, string> mapping = LabelEnumMapper.GetMapping(type);

                    if (mapping is not null)
                    {
                        input = new GenericObjectDropdownField(new EnumDropdownUpdater(mapping));
                        (input as GenericObjectDropdownField).OnValueChanged += (newValue) => onValueChanged?.Invoke(newValue);
                    }
                    else
                    {
                        try
                        {
                            input = new GenericEnumField((Enum)Enum.GetValues(type).GetValue(0));
                            (input as GenericEnumField).RegisterValueChangedCallback(e =>
                            {
                                onValueChanged?.Invoke(e.newValue);
                            });
                        }
                        catch (Exception ex)
                        {
                            Debug.LogException(ex);
                        }
                    }

                    break;
                default:
                    break;
            }

            return input;
        }

        /// <inheritdoc/>
        public override void SetValueForInput(Type type, VisualElement input, object value)
        {
            switch (type)
            {
                case Type _ when type == typeof(string):
                    SetValueForStringInput(input, value as string);
                    break;
                case Type _ when type == typeof(int):
                    (input as GenericIntegerField)?.SetValueWithoutNotify((int)value);
                    break;
                case Type _ when type == typeof(float):
                    (input as GenericFloatField)?.SetValueWithoutNotify((float)value);
                    break;
                case Type _ when type == typeof(bool):
                    (input as GenericToggleField)?.SetValueWithoutNotify((bool)value);
                    break;
                case Type _ when type == typeof(Vector2):
                    (input as GenericVector2Field)?.SetValueWithoutNotify((Vector2)value);
                    break;
                case Type _ when type == typeof(Vector3):
                    (input as GenericVector3Field)?.SetValueWithoutNotify((Vector3)value);
                    break;
                case Type _ when type == typeof(Vector4):
                    (input as GenericVector4Field)?.SetValueWithoutNotify((Vector4)value);
                    break;
                case Type _ when type == typeof(Quaternion):
                    Vector3 euler = ((Quaternion)value).eulerAngles;
                    (input as GenericVector3Field)?.SetValueWithoutNotify(euler);
                    break;
                case Type _ when type == typeof(Color):
                    (input as GenericColorField)?.SetValueWithoutNotify((Color)value);
                    break;
                case Type _ when type == typeof(Type):
                    (input as GenericObjectDropdownField)?.SetValueWithoutNotify((Type)value);
                    break;
                case Type _ when type.IsEnum:

                    Dictionary<object, string> mapping = LabelEnumMapper.GetMapping(type);

                    if (mapping is not null)
                    {
                        (input as GenericObjectDropdownField)?.SetValueWithoutNotify(value);
                    }
                    else
                    {
                        (input as GenericEnumField)?.SetValueWithoutNotify(value as Enum);
                    }

                    break;
                default:
                    break;
            }
        }

        private VisualElement GenerateStringInput(Action<object> onValueChanged, string filter)
        {
            VisualElement input;

            if (filter.Contains(InputFieldFactory.OPTIONS_FILTER))
            {
                input = new GenericObjectDropdownField();
                string[] options = filter[InputFieldFactory.OPTIONS_FILTER.Length..].Split(";");
                IEnumerable<(string label, object choice)> optionsWithLabels = options.Select(o => (o, o as object));

                (input as GenericObjectDropdownField).SetChoices(optionsWithLabels);
                (input as GenericObjectDropdownField).OnValueChanged += value => onValueChanged?.Invoke(value);
            }
            else
            {
                input = new GenericTextField();
                (input as GenericTextField).TextField.RegisterCallback<FocusOutEvent>(e => onValueChanged?.Invoke((input as GenericTextField).Value));
            }

            return input;
        }

        private void SetValueForStringInput(VisualElement input, string str)
        {
            if (input is GenericObjectDropdownField dropdown)
                dropdown.SetValueWithoutNotify(str);
            else
                (input as GenericTextField).SetValueWithoutNotify(str);
        }

        private void SetValuesForStringInput(VisualElement input, IEnumerable<string> str)
        {
            if (input is GenericObjectDropdownField dropdown)
                dropdown.SetValueWithoutNotify(str);
            else
                input.Q<GenericTextField>()?.SetValueWithoutNotify(str);
        }

        List<Vector3> tmpAngles = new();

        /// <inheritdoc/>
        public override void SetValuesForInput(Type type, VisualElement input, IEnumerable<object> values)
        {
            switch (type)
            {
                case Type _ when type == typeof(string):
                    SetValuesForStringInput(input, values.Select(o => (string)o));
                    break;
                case Type _ when type == typeof(int):
                    (input as GenericIntegerField)?.SetValueWithoutNotify(values.Select(o => (int)o));
                    break;
                case Type _ when type == typeof(float):
                    (input as GenericFloatField)?.SetValueWithoutNotify(values.Select(o => (float)o));
                    break;
                case Type _ when type == typeof(bool):
                    (input as GenericToggleField)?.SetValueWithoutNotify(values.Select(o => (bool)o));
                    break;
                case Type _ when type == typeof(Vector2):
                    (input as GenericVector2Field)?.SetValueWithoutNotify(values.Select(o => (Vector2)o));
                    break;
                case Type _ when type == typeof(Vector3):
                    (input as GenericVector3Field)?.SetValueWithoutNotify(values.Select(o => (Vector3)o));
                    break;
                case Type _ when type == typeof(Vector4):
                    (input as GenericVector4Field)?.SetValueWithoutNotify(values.Select(o => (Vector4)o));
                    break;
                case Type _ when type == typeof(Quaternion):

                    this.tmpAngles.Clear();

                    foreach (Quaternion quaternion in values)
                        this.tmpAngles.Add(new Vector3(
                            (float)Math.Round(quaternion.eulerAngles.x, 3),
                            (float)(Math.Round(quaternion.eulerAngles.y, 3)),
                            (float)(Math.Round(quaternion.eulerAngles.z, 3))
                            ));

                    (input as GenericVector3Field)?.SetValueWithoutNotify(this.tmpAngles);
                    break;
                case Type _ when type == typeof(Color):
                    (input as GenericColorField)?.SetValueWithoutNotify(values.Select(o => (Color)o));
                    break;
                case Type _ when type == typeof(Type):
                    (input as GenericObjectDropdownField)?.SetValueWithoutNotify(values.Select(o => (Type)o));
                    break;
                case Type _ when type.IsEnum:

                    Dictionary<object, string> mapping = LabelEnumMapper.GetMapping(type);

                    if (mapping is not null)
                    {
                        List<string> names = new();

                        foreach (object obj in values)
                            names.Add(mapping[obj]);

                        (input as GenericObjectDropdownField)?.SetValueWithoutNotify(names);
                    }
                    else
                    {
                        (input as GenericEnumField)?.SetValueWithoutNotify(values.Select(o => (Enum)o));
                    }

                    break;
                default:
                    break;
            }
        }

        private class EnumDropdownUpdater : AbstractDropDownUpdaterStrategy
        {
            private Dictionary<object, string> mapping;

            public EnumDropdownUpdater(Dictionary<object, string> mapping) => this.mapping = mapping;

            public override void Register() { }

            public override void Unregister() { }

            public override void UpdateChoices(List<object> values, List<string> labels)
            {
                foreach ((object value, string label) in this.mapping)
                {
                    labels.Add(label);
                    values.Add(value);
                }
            }
        }
    }
}
#endif