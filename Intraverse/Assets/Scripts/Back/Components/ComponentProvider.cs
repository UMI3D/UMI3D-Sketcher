using DigitalTwinMaker;
using DigitalTwinMaker.Scene;
using System;
using System.Collections.Generic;

namespace Intraverse.Back.Component
{
    public class ComponentProvider : IComponentProvider
    {
        private readonly IIntraverseLogger logger;

        private readonly Dictionary<string, Type> dtmComponents = new();

        private readonly Dictionary<string, Type> oldToNewComponentsTypes = new();

        public ComponentProvider(IIntraverseLogger logger)
        {
            this.logger = logger;
        }

        /// <summary>
        /// Create a component by its name.
        /// </summary>
        /// <param name="typeName">Name of the component.</param>
        /// <returns>The created component.</returns>
        public AbstractComponent GetComponentFromTypeName(string typeName)
        {

            if (this.oldToNewComponentsTypes.TryGetValue(typeName, out Type newType))
            {
                this.logger.Log($"Component type {typeName} is converted to {newType.Name}");
                typeName = newType.ToString();
            }

            if (this.dtmComponents.TryGetValue(typeName, out Type t))
            {
                if (typeof(AbstractGenericComponent).IsAssignableFrom(t))
                    return (AbstractComponent)Activator.CreateInstance(t, new object[] { this.logger });
                else
                    return (AbstractComponent)Activator.CreateInstance(t);
            }
            else
            {
                List<Type> types = TwinPlayer.GetEnumerableOfType<AbstractComponent>();
                foreach (Type type in types)
                {
                    if (!this.dtmComponents.ContainsKey(type.ToString()))
                    {
                        this.dtmComponents.Add(type.ToString(), type);
                    }
                }

                if (this.dtmComponents.TryGetValue(typeName, out t))
                {
                    if (typeof(AbstractGenericComponent).IsAssignableFrom(t))
                        return (AbstractComponent)Activator.CreateInstance(t, new object[] { this.logger });
                    else
                        return (AbstractComponent)Activator.CreateInstance(t);
                }
            }

            return null;
        }

        public void RemoveConversionModule(IComponentProvider.IComponentConversionModule module)
        {
            foreach ((string oldType, Type _) in module.ConvertComponentTypes())
            {
                if (this.oldToNewComponentsTypes.ContainsKey(oldType))
                {
                    this.oldToNewComponentsTypes.Remove(oldType);
                }
            }
        }

        public void AddConversionModule(IComponentProvider.IComponentConversionModule module)
        {
            foreach ((string oldType, Type newType) in module.ConvertComponentTypes())
            {
                if (!this.oldToNewComponentsTypes.ContainsKey(oldType))
                {
                    this.oldToNewComponentsTypes.Add(oldType, newType);
                }
                else
                {
                    this.logger.LogError($"[ComponentProvider] Impossible to add a component type conversion, there is already one for component type {oldType} already exists.");
                }
            }
        }

        public void Clear() => this.oldToNewComponentsTypes.Clear();
    }
}
