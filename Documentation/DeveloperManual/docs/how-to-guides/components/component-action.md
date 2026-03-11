# Component Action

It can be useful to add buttons in the component inspector so that the user can perform actions. To do this, simply add the `Intraverse.Back.Component.ComponentActionAttribute` to a public or private method of the component. Note that the method must not take any parameters as input.

Example :

```cs
using DigitalTwinMaker;
using DigitalTwinMaker.Scene;
using Intraverse.Back.Component;

namespace com.inetum.samples
{
    [AssetPath("Components")]
    [ComponentLabel("Component With Action")]
    public class ComponentWithAction : AbstractGenericComponent
    {
        public ComponentWithAction(IIntraverseLogger logger) : base(logger)
        {
        }

        [ComponentAction("Boum !")]
        public void Action() => this.logger.LogError("Boum !", true);
    }
}
```

![Result](img/component-action.png)