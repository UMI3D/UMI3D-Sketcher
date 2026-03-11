using DigitalTwinMaker;
using DigitalTwinMaker.Scene;
using Intraverse.Common.Commands.Component;
#if UNITY_REFERENCES
using Intraverse.Common.GenericUIElement;
using Intraverse.Common.GenericUIElement.CustomElement;
#endif
using Intraverse.Common.Serialization;
using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

namespace Intraverse.Back.Component
{
    public abstract class AbstractGenericComponent : AbstractComponent, IMultiEditable
    {
        #region Fields

        protected readonly IIntraverseLogger logger;

        public AbstractAsset Asset { get; private set; } = null;

        private Dictionary<string, PropertyInfo> properties = new();

        private Dictionary<string, string> actions = new();

        private Dictionary<string, MethodInfo> actionsInfo = new();

        private Dictionary<string, GenericComponentProperty> serializedProperties;

        /// <summary>
        /// Return if the ui front foldout is open.
        /// </summary>
        protected bool isFrontFoldoutOpen = true;

        #endregion

        #region Methods

        public AbstractGenericComponent(IIntraverseLogger logger) : base()
        {
            this.logger = logger;

            InitProperties();

            InitActions();

            Invariant();
        }

        private void InitProperties()
        {
            this.serializedProperties = new();

            foreach (PropertyInfo info in GetType().GetProperties(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance))
            {
                if (!AcceptProperty(info))
                    continue;

                this.properties[info.Name] = info;

                PropertyLabelAttribute propertyAttribute = info.GetCustomAttribute<PropertyLabelAttribute>();

                string filter = info.GetCustomAttribute<PropertyFilterAttribute>()?.Filter ?? string.Empty;
#if UNITY_REFERENCES
                if (string.IsNullOrEmpty(filter) && typeof(AbstractComponent).IsAssignableFrom(info.PropertyType))
                    filter = InputFieldFactory.GetFilterForType(info.PropertyType);

                PropertyOptionsAttribute propertyOptions = info.GetCustomAttribute<PropertyOptionsAttribute>();
                if (propertyOptions is not null)
                    filter = InputFieldFactory.GetOptionsFilter(propertyOptions.Options);
#endif
                this.serializedProperties.Add(info.Name, new GenericComponentProperty()
                {
                    Name = info.Name,
                    Label = propertyAttribute is null ? info.Name : propertyAttribute.Name,
                    Type = info.PropertyType.AssemblyQualifiedName,
                    SerializedValue = ObjectSerializer.Serialize(info.GetValue(this)),
                    Metadata = new()
                    {
                        Filter = filter,
                        Header = info.GetCustomAttribute<PropertyHeaderAttribute>()?.Name,
                        Section = info.GetCustomAttribute<PropertySectionAttribute>()?.Name,
                        DisplayOnCondition = info.GetCustomAttribute<DisplayOnConditionAttribute>()?.Name,
                        ReadOnly = info.GetCustomAttribute<ReadOnlyPropertyAttribute>() is not null
                    }
                });
            }
        }

        /// <summary>
        /// A property is used by the component if it follows some rules :
        ///     - must have a getter and a setter (either private or public)
        ///     - must be public without <see cref="HidePropertyAttribute"/> or must be private with <see cref="DisplayPropertyAttribute"/>.
        /// </summary>
        /// <param name="info"></param>
        /// <returns></returns>
        private bool AcceptProperty(PropertyInfo info)
        {
            if ((info.GetGetMethod(true) is null && info.GetGetMethod(false) is null)
                || (info.GetSetMethod(true) is null && info.GetSetMethod(false) is null))
                return false;

            bool isPrivate = info.GetGetMethod(true)?.IsPrivate ?? info.GetGetMethod(false).IsPrivate;

            if (isPrivate && !Attribute.IsDefined(info, typeof(DisplayPropertyAttribute)))
                return false;
            else if (!isPrivate && Attribute.IsDefined(info, typeof(HidePropertyAttribute)))
                return false;

            return true;
        }

        private void InitActions()
        {
            this.actions.Clear();

            foreach (MethodInfo methodInfo in GetType().GetMethods(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic))
            {
                ComponentActionAttribute actionAttribute = methodInfo.GetCustomAttribute<ComponentActionAttribute>();

                if (actionAttribute == null)
                    continue;

                if (methodInfo.GetParameters().Length > 0)
                {
                    this.logger.LogError($"Impossible to use {GetType().Name}.{methodInfo.Name} as component action, the must must not have parameters.", true);
                    continue;
                }

                this.actions[methodInfo.Name] = actionAttribute.Label;
                this.actionsInfo[methodInfo.Name] = methodInfo;
            }
        }

        public override AbstractComponentMessage GetInformation()
        {
            Invariant();

            object value;

            foreach ((string name, GenericComponentProperty property) in this.serializedProperties)
            {
                if (this.properties.TryGetValue(name, out PropertyInfo info))
                {
                    value = info.GetValue(this);
                    property.SerializedValue = ObjectSerializer.Serialize(value);
                    property.Value = value;
                }
            }

            return new InformationGenericComponentMessage()
            {
                canBeDeleted = !Attribute.IsDefined(GetType(), typeof(NonDeletableAttribute)),
                properties = this.serializedProperties,
                isFrontFoldoutOpen = this.isFrontFoldoutOpen,
                actions = this.actions
            };
        }

        public override bool IsCompatibleWith(AbstractComponent otherComponent) => true;

        public override void ReceiveMessage(AbstractComponentMessage message)
        {
            switch (message)
            {
                case InformationGenericComponentMessage infoMessage:

                    this.isFrontFoldoutOpen = infoMessage.isFrontFoldoutOpen;

                    foreach (GenericComponentProperty property in infoMessage.properties.Values)
                    {
                        try
                        {
                            SetPropertyValue(property.Name, ObjectSerializer.Deserialize(property.Type, property.SerializedValue));
                        }
                        catch (Exception e)
                        {
                            Debug.LogError($"Impossible to set component property {property.Name}");
                            Debug.LogException(e);
                        }
                    }

                    try
                    {
                        OnParametersSet();
                    }
                    catch (Exception e)
                    {
                        Debug.LogError($"{GetType().Name}.OnParametersSet() error");
                        Debug.LogException(e);
                    }

                    if (this.collection is not null)
                        PlayAPI.OnComponentModified(this);

                    break;
                case SetGenericComponentPropertyMessage setProperty:

                    try
                    {
                        if (SetPropertyValue(setProperty.PropertyName, setProperty.NewValue))
                            PlayAPI.OnComponentModified(this);
                    }
                    catch (Exception e)
                    {
                        Debug.LogError($"Impossible to set component property {setProperty.PropertyName}");
                        Debug.LogException(e);
                    }

                    break;

                case SetGenericComponentFoldoutStateMessage setFoldoutState:

                    this.isFrontFoldoutOpen = setFoldoutState.open; // Not need to raise an event to update the ui.
                    break;

                case ExecuteGenericComponentActionMessage executeGenericComponentAction:
                    ExecuteAction(executeGenericComponentAction.actionName);
                    break;
                default:
                    break;
            }

            Invariant();
        }

        /// <summary>
        /// Called when all parameters for the component are set (after a save loading or an undo/redo for instance)
        /// </summary>
        protected virtual void OnParametersSet()
        {

        }

        private bool SetPropertyValue(string propertyName, object newValue)
        {
            if (this.serializedProperties.TryGetValue(propertyName, out _))
            {
                PropertyInfo property = this.properties[propertyName];

                object oldValue = property.GetValue(this);

                newValue = GetValueFromMultiSelection(property.PropertyType, oldValue, newValue);

                if (!oldValue?.Equals(newValue) ?? (oldValue == null && propertyName != null))
                {
                    property.SetValue(this, newValue);

                    return true;
                }
            }
            else
            {
                this.logger.Log($"Impossible to set component {GetType().Name}.{propertyName} property, not property found.", LOG_SEVERITY.High);
            }

            return false;
        }

        private object GetValueFromMultiSelection(Type type, object oldValue, object newValue)
        {
#if UNITY_REFERENCES
            if (type == typeof(Quaternion)) // Special case for Quaternion because in multi selection a Vector3 is returned.
            {
                if (newValue is Vector3)
                    newValue = IMultiValueField.GetVectorValue(typeof(Quaternion), newValue, oldValue);
            }
            else
            {
                newValue = IMultiValueField.GetVectorValue(type, newValue, oldValue);
            }
#endif

            return newValue;
        }

        protected override AbstractComponent Clone_CreateEmptyComponent()
        {
            Invariant();

            return Activator.CreateInstance(GetType(), new object[] { this.logger }) as AbstractComponent;
        }

        public override void Setup(IComponentCollection collection)
        {
            base.Setup(collection);

            this.Asset = collection as AbstractAsset;

            try
            {
                OnSetup(this.Asset);

                Invariant();
            }
            catch (Exception ex)
            {
                this.logger.Log($"{GetType().Name} throw an error during setup", LOG_SEVERITY.High);
                UnityEngine.Debug.LogError(ex);
            }
        }

        /// <summary>
        /// Called when component is init with <see cref="AbstractAsset"/>.
        /// <see cref="Asset"/> field is set.
        /// </summary>
        /// <param name="asset"></param>
        protected virtual void OnSetup(AbstractAsset asset) { }

        protected void Invariant()
        {
            if (this.properties.Count != this.serializedProperties.Count)
                throw new Exception($"Component properties error {this.properties.Count} {this.serializedProperties.Count}");
        }

        private void ExecuteAction(string actionName)
        {
            if (this.actionsInfo.TryGetValue(actionName, out MethodInfo method))
            {
                try
                {
                    method.Invoke(this, new object[0]);
                }
                catch (Exception ex)
                {
                    this.logger.LogError($"Impossible to execute action {actionName}. Exception {ex.Message}", true);
                }
            }
            else
            {
                this.logger.LogError($"Impossible to execute action {actionName}; no method found with this name", true);
            }
        }

        #endregion
    }
}