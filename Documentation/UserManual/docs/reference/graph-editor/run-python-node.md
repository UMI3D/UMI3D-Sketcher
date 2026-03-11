# Run python node

The **Python Script Node** is a custom node for the Graph Editor that allows users to execute Python code dynamically within a graph workflow. This node can process simple scripts or scripts containing functions, adapting its interface based on the script's contents.

# Node inputs

| Name | Type | Description |
| - | - | - |
| Script | String | The Python script to execute. |

## Simple Script Mode

If the script contains simple executable statements (not wrapped in a function):

- The script is executed directly.
- No additional inputs or outputs are created.

_Example:_

![Simple python script](img/simple-python-script.jpg)

## Function Script Mode

If the script contains one or more function definitions:

- **Only the first function** in the script is used.
- The function's parameters become the node's input anchorss.
- The function's return value(s) become the node's output anchors(s).
    - If the function returns multiple values (like a tuple), outputs are named `Result 1`, `Result 2`, etc.
    - If the function returns a single value, the output is named `Result`.
    
_Example (single return value):_

![Simple python script](img/function-python-script.jpg)

_Example (multiple return values):_

![Simple python script](img/function-python-script1.jpg)

## Notes and Limitations

- Only the **first function** in the script is executed; other functions are ignored.
- The script must contain valid Python code.
- Only Python's standard library modules are installed.
- Adding a type annotation to function parameters or the return value allows the node to assign a type to the corresponding anchor. If no type is provided, the anchor is assigned the type `Any`.
- **Warning:** Running arbitrary Python scripts can be unsafe. Only use trusted code.