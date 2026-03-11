# Serialize custom types

Serialization module and its default supported types are described [here](../../reference/serialization.md).

To support new types, you need to create a serialization module by defining a class that inherits from `Intraverse.Common.Serialization.ObjectSerializerModule`.
Here's an example of a module that serializes an integer:

```cs
public class CustomModule : ObjectSerializerModule
{
    public override bool CanHandle(Type type)
    {
        return type == typeof(int);
    }

    public override object Deserialize(Type type, string serializedData)
    {
        if (int.TryParse(serializedData, out int value))
            return value;
        else
            return 0;
    }

    public override void Serialize(object obj, out string res)
    {
        if (obj is int i)
            res = i.ToString();
        else
            res = "0";
    }
}
```

Then, the module has to registered (and can be be unregistered) like this :

```cs
ObjectSerializerModule module = new CustomModule();

ObjectSerializer.AddModule(module);
ObjectSerializer.RemoveModule(module);
```

To used a type for a component property or a node anchor, serialization is not enough, you also need to provide an [VisualElement](https://docs.unity3d.com/ScriptReference/UIElements.VisualElement.html) to display it.
More information [here](serialize-custom-types-ui.md).