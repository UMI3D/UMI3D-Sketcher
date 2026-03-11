# Graph Object Converter

A class to help you convert an object to a desired type with automatic rules.

## Example

```csharp
// false;
bool test = GraphObjectConverter.TryConvert<bool>("dedeffrfgr");

// 5;
int i = GraphObjectConverter.TryConvert<int>(5.7f); 

// (1; 1; 0)
Vector3 vec3 = GraphObjectConverter.TryConvert<Vector3>(Vector2.one); 

//  { "test" }
IEnumerable<string> str = GraphObjectConverter.TryConvert<IEnumerable<string>>("test"); 

// a
string s = GraphObjectConverter.TryConvert<string>(new List<string> { "a", "b", "c" }); 

// null;
GameObject go = GraphObjectConverter.TryConvert<GameObject>(6.7f); 
```

## Conversion rules

`GraphObjectConverter.TryConvert<ExpectedType>(object value)` uses the following rules :

- if `value` is null return `default(ExpectedType)`,
- if `value` is `ExpectedType` return `value`,
- if `ExpectedType` is an `IEnumerable<typeof(value)>` returns a new `List` filled with `value`,
- if `value` is `IEnumerable<ExpectedType>` returns first element of `value`.
- otherwise `GraphObjectConverter` has `GraphObjectConverterModule` which can convert 
    - `IntConverterModule` : converts a float, double or bool to an integer,
    - `FloatConverterModule` : converts an int, double or bool to a float,
    - `Vector2ConverterModule` : converts `Vector3`, `Vector4`, `Quaternion`, `Color`  vectors into `Vector2`,
    - `Vector3ConverterModule` : converts `Vector2`, `Vector4`, `Quaternion`, `Color` vectors into `Vector3`,
    - `Vector4ConverterModule` :  converts `Vector2`, `Vector3`, `Quaternion`, `Color` into `Vector4`,
    - `QuaternionConverterModule` : converts `Vector2` and `Vector3` to Quaternion considering them as euler angles, `Vector4` and `Color` to a `Quaternion`,
    - `BoolConverterModule` : converts an int, float or double to an bool : true if equals to 1, false otherwise,
    - `ColorConverterModule` : converts `Vector2`, `Vector3`, `Vector4`, `Quaternion`, vectors into `Color`,