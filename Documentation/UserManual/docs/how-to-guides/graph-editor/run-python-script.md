# How to Run Python Script

The **Python Script Node** is a custom node for the Graph Editor that allows users to execute Python code dynamically within a graph workflow. This node can process simple scripts or scripts containing functions, adapting its interface based on the script's contents.

For more details, see the [reference](../../reference/graph-editor/run-python-node.md).

## Run a Script

1. **Add a Python Script Node** to your graph.
2. In the `Script` input, enter your Python code (not inside a function).
3. The script runs directly when the node is executed.

_Example:_
```python
a = 1
r = a * 2
```

![Simple python script](img/simple-python-script.jpg)


## Run a Function

1. **Add a Python Script Node** to your graph.
2. In the `script` input, define a function.  
   Only the **first function** will be used.
3. The node automatically creates input anchors for the function's parameters and output anchors for its return values.

_Example (single return value):_
```python
def add(a, b):
    return a + b
```
- Connect values to `a` and `b`.
- The result is available on the `Result` output port.

![Function python script](img/function-python-script.jpg)

_Example (multiple return values):_
```python
from typing import Tuple

def get(a: int, b: int) -> Tuple[int, int]:
    return a, b
```
- Outputs will be named `Result 1`, `Result 2`, etc.

![Function python script with multiple returns](img/function-python-script1.jpg)

*Tip:*  
If your function returns multiple values, the node adds one output per returned value.

_Example (List\<T> return values):_
```python
from typing import List

def f() -> List[int]:
    return [5, 3]
```
- The result is available on the `Result` output port as a IEnumerable\<T>.

_Example (bytes and bytearray return values):_
```python
def reverse_bytes(data: bytes) -> bytes:
    data = bytes(data)
    return data[::-1]
```

```python
def reverse_bytes(data: bytearray) -> bytearray:
    data = bytearray(data)
    return data[::-1]
```

- The result is available on the `Result` output port as a IEnumerable\<byte>.

## Special argument name

Some arguments name will be automaticly filled and the associated anchor migth not be displayed.

### Tokens 

- api_key: No anchor is displayed and the field is set to the api key.
- service_token: No anchor is displayed and the field is set to the service token.
- user_token: An IUser anchor is displayed. The user_token field will be filled with the IUser one.

### urls

- metadata_url: No anchor is displayed and the field is set to the metadata url.
- proxy_url: No anchor is displayed and the field is set to the proxy url.
