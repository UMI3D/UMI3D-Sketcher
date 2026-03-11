# Logging

To display useful information to Sketcher users, you can log information :

- in nodes with `AbstractNodeController.GraphController.Logger` : the logger is an `IGenericLogger` which has three methods :
    - `public void Log(string message, bool popUp = false)`,
    - `public void LogWarning(string message, bool popUp = false)`,
    - `public void LogError(string message, bool popUp = false)`,
- in components with `AbstractGenericComponent.Logger` : the logger is an `IIntraverseLogger` (which implements also `IGenericLogger`) 

These loggers are meant to display end user logs. For technical logs, use [Unity logger](https://docs.unity3d.com/6000.0/Documentation/ScriptReference/Debug.html).