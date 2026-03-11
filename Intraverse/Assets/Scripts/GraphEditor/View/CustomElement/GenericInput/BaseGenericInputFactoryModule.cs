using Intraverse.EventModule.Common;
using Intraverse.GraphEditor.Common.Converter;
using Intraverse.GraphEditor.Common.Model;
using Intraverse.GraphEditor.Common.Serializer;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;

namespace Intraverse.GraphEditor.View.CustomElement.GenericInput
{

    public class BaseGenericInputFactoryModule : GenericInputModuleFactory
    {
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
                case Type _ when type == typeof(GraphVariable):
                case Type _ when type == typeof(Graph):
                case Type _ when type == typeof(EventModule.Common.IntraverseEvent):
                case Type _ when type.IsEnum:
                case Type _ when type == typeof(TriggerType):
                    return true;
                default:
                    return false;
            }
        }

        public override VisualElement GenerateInputElement(Type type, Action<object> onValueChanged, ulong graphId, string filter)
        {
            VisualElement input = null;
            switch (type)
            {
                case Type when type == typeof(string):
                    input = new TextField() { multiline = true };
                    input.style.height = StyleKeyword.Auto;
                    input.RegisterCallback<FocusOutEvent>(e => onValueChanged?.Invoke(GraphObjectSerializer.TrySerialize((input as TextField).value)));
                    break;
                case Type when type == typeof(int):
                    input = new IntegerField();
                    input.RegisterCallback<FocusOutEvent>(e => onValueChanged?.Invoke(GraphObjectSerializer.TrySerialize((input as IntegerField).value)));
                    break;
                case Type when type == typeof(float):
                    input = new FloatField();
                    input.RegisterCallback<FocusOutEvent>(e => onValueChanged?.Invoke(GraphObjectSerializer.TrySerialize((input as FloatField).value)));
                    break;
                case Type when type == typeof(bool):
                    input = new Toggle();
                    (input as Toggle).RegisterValueChangedCallback(e => onValueChanged?.Invoke(GraphObjectSerializer.TrySerialize(e.newValue)));
                    break;
                case Type when type == typeof(Vector2):
                    input = new Vector2Field();
                    input.RegisterCallback<FocusOutEvent>(e => onValueChanged?.Invoke(GraphObjectSerializer.TrySerialize((input as Vector2Field).value)));
                    break;
                case Type when type == typeof(Vector3):
                    input = new Vector3Field();
                    input.RegisterCallback<FocusOutEvent>(e => onValueChanged?.Invoke(GraphObjectSerializer.TrySerialize((input as Vector3Field).value)));
                    break;
                case Type when type == typeof(Vector4):
                    input = new Vector4Field();
                    input.RegisterCallback<FocusOutEvent>(e => onValueChanged?.Invoke(GraphObjectSerializer.TrySerialize((input as Vector4Field).value)));
                    break;
                case Type when type == typeof(Quaternion):
                    input = new Vector3Field();
                    input.RegisterCallback<FocusOutEvent>(e => onValueChanged?.Invoke(GraphObjectSerializer.TrySerialize(Quaternion.Euler((input as Vector3Field).value))));
                    break;
                case Type when type == typeof(Color):
                    input = new RuntimeColorField();
                    (input as RuntimeColorField).OnValueChanged += c => onValueChanged?.Invoke(GraphObjectSerializer.TrySerialize(c));
                    break;
                case Type when type == typeof(Type):
                    input = new DropdownField();
                    Type choiceType = Type.GetType(filter);

                    if (choiceType is null)
                        Debug.LogError("An anchor of type System.Type must have a filter set a type not to display all types available. Choices will be all non abstract class which implements this filer type");
                    else
                    {
                        List<Type> types = new();
                        List<string> names = new();

                        foreach (Type t in AppDomain.CurrentDomain.GetAssemblies()
                            .SelectMany(s => s.GetTypes())
                            .Where(myType => myType.IsClass && !myType.IsAbstract && myType.IsSubclassOf(choiceType))
                            .OrderBy(choiceType => choiceType.Name))
                        {
                            types.Add(t);
                            names.Add(t.Name.StartsWith("Component") ? t.Name[9..] : t.Name);
                        }

                        (input as DropdownField).choices = names;

                        input.RegisterCallback<FocusOutEvent>(e =>
                        {
                            string val = (input as DropdownField).value;

                            if (names.Contains(val))
                                onValueChanged?.Invoke(GraphObjectSerializer.TrySerialize(types[names.IndexOf(val)]));
                        });
                    }

                    break;
                case Type when type == typeof(GraphVariable):

                    Func<(ulong id, GraphVariable variable), string> func = (c) =>
                    {
                        if (c.id == 0)
                            return " (global)";
                        return c.variable.GraphVariableType switch
                        {
                            Common.Interface.GraphVariableType.Input => " (input)",
                            Common.Interface.GraphVariableType.Output => " (output)",
                            _ => "",
                        };
                    };

                    List<Common.Interface.GraphVariableType> TypeFilters = new();

                    if (!string.IsNullOrEmpty(filter))
                        foreach (string f in filter.Split(';'))
                            if (Enum.TryParse(f, out Common.Interface.GraphVariableType _type))
                                TypeFilters.Add(_type);

                    input = new ObjectDropdownField((values, labels, _) =>
                        {
                            foreach ((ulong id, GraphVariable variable) in Common.GraphEditor.controller.GetAllVariables(graphId))
                            {
                                if (TypeFilters.Count > 0 && !TypeFilters.Contains(variable.GraphVariableType))
                                    continue;

                                values.Add((id, variable.Id));
                                labels.Add(variable.Name + func((id, variable)));
                            }
                        },
                        new() { (callBack) => (Common.GraphEditor.view as GraphWindow).OnVariableChanged += callBack },
                        new() { (callBack) => (Common.GraphEditor.view as GraphWindow).OnVariableChanged -= callBack }
                    );

                    (input as ObjectDropdownField).RegisterValueChangedCallback(e =>
                    {
                        int index = (input as ObjectDropdownField).index;
                        onValueChanged?.Invoke(GraphObjectSerializer.TrySerialize((input as ObjectDropdownField).GetValue(index)));
                    });

                    break;
                case Type when type == typeof(Graph):

                    input = new ObjectDropdownField((values, labels, _) =>
                    {
                        foreach (Graph graph in Common.GraphEditor.controller.GetAllSubGraphsAvailabeFor(graphId))
                        {
                            values.Add(graph.Id);
                            labels.Add(graph.Name);
                        }
                    },
                        new() { (callBack) => (Common.GraphEditor.view as GraphWindow).OnGraphChanged += callBack },
                        new() { (callBack) => (Common.GraphEditor.view as GraphWindow).OnGraphChanged -= callBack }
                    );

                    (input as ObjectDropdownField).RegisterValueChangedCallback(e =>
                    {
                        int index = (input as ObjectDropdownField).index;
                        onValueChanged?.Invoke(GraphObjectSerializer.TrySerialize((input as ObjectDropdownField).GetValue(index)));
                    });

                    break;
                case Type when type == typeof(IntraverseEvent):

                    input = new ObjectDropdownField((values, labels, _) =>
                    {
                        labels.Add("---");
                        values.Add(null);
                        foreach (EventModule.Common.IntraverseEvent ev in EventModuleController.GetEvents())
                        {
                            values.Add(ev);
                            labels.Add(ev.Name);
                        }
                    }, new() { c => EventModuleController.OnCollectionChanged += c },
                       new() { c => EventModuleController.OnCollectionChanged -= c });

                    (input as ObjectDropdownField).RegisterValueChangedCallback(e =>
                    {
                        int index = (input as ObjectDropdownField).index;
                        onValueChanged?.Invoke(GraphObjectSerializer.TrySerialize((input as ObjectDropdownField).GetValue(index)));
                    });

                    break;
                case Type when type.IsEnum:

                    Dictionary<object, string> mapping = LabelEnumMapper.GetMapping(type);

                    if (mapping is not null)
                    {
                        input = new ObjectDropdownField((values, labels, _) =>
                        {
                            foreach ((object value, string label) in mapping)
                            {
                                labels.Add(label);
                                values.Add(value);
                            }
                        }, null, null);

                        (input as ObjectDropdownField).RegisterValueChangedCallback(e =>
                        {
                            int index = (input as ObjectDropdownField).index;
                            onValueChanged?.Invoke(GraphObjectSerializer.TrySerialize((input as ObjectDropdownField).GetValue(index)));
                        });
                    }
                    else
                    {
                        try
                        {
                            input = new EnumField((Enum)Enum.GetValues(type).GetValue(0));
                            (input as EnumField).RegisterValueChangedCallback(e =>
                            {
                                onValueChanged?.Invoke(GraphObjectSerializer.TrySerialize(e.newValue));
                            });
                        }
                        catch (Exception ex)
                        {
                            Debug.LogException(ex);
                        }
                    }

                    break;
                case Type _ when type == typeof(TriggerType):
                    input = null;
                    break;
                default:
                    break;
            }

            return input;
        }

        public override void SetValueForInputElement(Type type, VisualElement input, string serializedValue)
        {
            switch (type)
            {
                case Type _ when type == typeof(string):
                    (input as TextField)?.SetValueWithoutNotify(GraphObjectSerializer.TryDeserialize<string>(type, serializedValue));
                    break;
                case Type _ when type == typeof(int):
                    (input as IntegerField)?.SetValueWithoutNotify(GraphObjectSerializer.TryDeserialize<int>(type, serializedValue));
                    break;
                case Type _ when type == typeof(float):
                    (input as FloatField)?.SetValueWithoutNotify(GraphObjectSerializer.TryDeserialize<float>(type, serializedValue));
                    break;
                case Type _ when type == typeof(bool):
                    (input as Toggle)?.SetValueWithoutNotify(GraphObjectSerializer.TryDeserialize<bool>(type, serializedValue));
                    break;
                case Type _ when type == typeof(Vector2):
                    (input as Vector2Field)?.SetValueWithoutNotify(GraphObjectSerializer.TryDeserialize<Vector2>(type, serializedValue));
                    break;
                case Type _ when type == typeof(Vector3):
                    (input as Vector3Field)?.SetValueWithoutNotify(GraphObjectSerializer.TryDeserialize<Vector3>(type, serializedValue));
                    break;
                case Type _ when type == typeof(Vector4):
                    (input as Vector4Field)?.SetValueWithoutNotify(GraphObjectSerializer.TryDeserialize<Vector4>(type, serializedValue));
                    break;
                case Type _ when type == typeof(Quaternion):
                    Quaternion quat = GraphObjectSerializer.TryDeserialize<Quaternion>(type, serializedValue);
                    Vector3 euler = quat.eulerAngles;
                    (input as Vector3Field)?.SetValueWithoutNotify(euler);
                    break;
                case Type _ when type == typeof(Color):
                    (input as RuntimeColorField)?.SetValueWithoutNotify(GraphObjectSerializer.TryDeserialize<Color>(type, serializedValue));
                    break;
                case Type _ when type == typeof(Type):
                    Type t = GraphObjectSerializer.TryDeserialize<Type>(type, serializedValue);
                    if (t is not null)
                        (input as DropdownField)?.SetValueWithoutNotify(t.Name.StartsWith("Component") ? t.Name[9..] : t.Name);
                    break;
                case Type _ when type == typeof(GraphVariable):
                    (input as ObjectDropdownField)?.SetValueWithoutNotifyFromObject(GraphObjectSerializer.TryDeserialize<(ulong, ulong)>(type, serializedValue));
                    break;
                case Type _ when type == typeof(Graph):
                    (input as ObjectDropdownField)?.SetValueWithoutNotifyFromObject(GraphObjectSerializer.TryDeserialize<ulong>(type, serializedValue));
                    break;
                case Type _ when type == typeof(EventModule.Common.IntraverseEvent):
                    (input as ObjectDropdownField)?.SetValueWithoutNotifyFromObject(GraphObjectSerializer.TryDeserialize<EventModule.Common.IntraverseEvent>(type, serializedValue));
                    break;
                case Type _ when type.IsEnum:

                    Dictionary<object, string> mapping = LabelEnumMapper.GetMapping(type);

                    if (mapping is not null)
                    {
                        (input as ObjectDropdownField)?.SetValueWithoutNotify(mapping[GraphObjectSerializer.TryDeserialize<Enum>(type, serializedValue)]);
                    }
                    else
                    {
                        (input as EnumField)?.SetValueWithoutNotify(GraphObjectSerializer.TryDeserialize<Enum>(type, serializedValue));
                    }

                    break;
                case Type _ when type == typeof(TriggerType):
                    break;
                default:
                    break;
            }
        }
    }
}