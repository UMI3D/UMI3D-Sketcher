# Support custom types

To be able to display custom serializable types, you must implement a ui element for this type and register to the
[Input Field Factory](../../reference/input-field-factory.md).

*For this section, you must be familiar with [UI Toolkit/UI Elements](https://docs.unity3d.com/Manual/UIElements.html).*

First, ensure your type is serializable, if not create a [serialization module](serialize-custom-types-ui.md).
Then, to support new types, you need to create a factory module by defining a class that inherits from `Intraverse.Common.GenericUIElement.InputFieldFactoryModule`.
Here's an example of a module that display an integer : 

```cs
public class CustomFactoryModule : InputFieldFactoryModule
{
    public override bool CanHandle(Type type)
    {
        return type == typeof(int);
    }

    public override VisualElement GenerateInput(Type type, Action<object> onValueChanged, string filter, object context)
    {
        if (type == typeof(int))
        {
            IntegerField field = new();
            field.RegisterCallback<FocusOutEvent>(e =>
            {
                onValueChanged?.Invoke(field.value);
            });

            return field;
        }

        return null;
    }

    public override void SetValueForInput(Type type, VisualElement input, object value)
    {
        if (value is int i && input is IntegerField integerField)
        {
            integerField.SetValueWithoutNotify(i);
        }
    }

    public override void SetValuesForInput(Type type, VisualElement input, IEnumerable<object> values)
    {
        if (values is IEnumerable<int> integerValues && input is IntegerField integerField)
        {
            // Default Unity IntegerField do not support multi edition so fo this example we only use the first value
            integerField.SetValueWithoutNotify(integerValues.FirstOrDefault());
        }
    }
}
```
Then, the module has to registered (and can be be unregistered) like this :

```cs
InputFieldFactoryModule module = new CustomFactoryModule();

InputFieldFactory.AddModule(module);
InputFieldFactory.RemoveModule(module);
```