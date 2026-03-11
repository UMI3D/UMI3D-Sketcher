using DigitalTwinMaker.ComponentInspector;
using DigitalTwinMaker.Scene;
using DigitalTwinMaker.UI;
using Intraverse.Common.Commands.Component;
#if !UNITY_REFERENCES
using Vector2 = Intraverse.Common.Common.Vector2;
#else
using Intraverse.Common.GenericUIElement;
using Intraverse.Common.GenericUIElement.CustomElement;
#endif
using Intraverse.Common.Serialization;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine.UIElements;

namespace Intraverse.Front.Component
{
    public class GenericComponentInspector : AbstractModifierInspector
    {
        #region CLASS NAME

        private const string USS_CLASS_NAME = "generic-component";

        private const string USS_CLASS_NAME_SECTION = "generic-component__section";

        private const string USS_CLASS_NAME_PROPERTY = USS_CLASS_NAME + "__property";

        private const string USS_CLASS_NAME_DELETE__CONTAINER = USS_CLASS_NAME + "__delete-container";

        private const string USS_CLASS_NAME_ACTION_BUTTON = USS_CLASS_NAME + "__actions__button";

        private const string USS_CLASS_NAME_DELETE__CONTAINER__BUTTON = USS_CLASS_NAME_DELETE__CONTAINER + "__button";

        #endregion

        #region Fields

        private struct PropertyInput
        {
            public VisualElement container;

            public VisualElement input;

            public Type type;

            public VisualElement header;

            public string sectionName;

            public string conditionOn;
        }

        private Dictionary<string, PropertyInput> propertyInputs = new();

        private Dictionary<string, List<object>> propertyValues = new();

        private List<bool> foldoutsOpen = new();

        private Dictionary<string, string> propertyDisplayedOnCondition = new();

        private bool isInit = false;

        private VisualElement propertiesContainer, actionsContainer;

        private Dictionary<string, Foldout> sections = new();

        /// <summary>
        /// Contains all property names of a section.
        /// </summary>
        private Dictionary<string, HashSet<string>> sectionProperties = new();

        #endregion

        #region Methods

        public GenericComponentInspector(string componentLabel, string type, List<AbstractComponent> components) : base(components)
        {
            this.inspectorUi = new Foldout();
            (this.inspectorUi as Foldout).text = componentLabel;
            (this.inspectorUi as Foldout).RegisterValueChangedCallback(e =>
            {
                SetGenericComponentFoldoutStateMessage setFoldout = new() { open = e.newValue };
                SketchAPI.SendMessageToComponents(setFoldout, this.Components, false);
            });
            this.inspectorUi.AddToClassList("white-foldout");
            this.inspectorUi.AddToClassList("inspectorSpaceWithVector3");

            this.propertiesContainer = new VisualElement() { name = "generic-component__properties" };
            this.inspectorUi.Add(this.propertiesContainer);
            this.actionsContainer = new VisualElement() { name = "generic-component__actions" };
            this.inspectorUi.Add(this.actionsContainer);

            CreateActions();
        }

        private void CreateActions()
        {
            var message = this.Components[0].GetInformation() as InformationGenericComponentMessage;

            foreach ((string actionName, string actionLabel) in message.actions)
            {
                Button actionBtn = new()
                {
                    name = "action__" + actionName.ToLower(),
                    userData = actionName,
                    text = actionLabel
                };

                actionBtn.AddToClassList(USS_CLASS_NAME_ACTION_BUTTON);
                actionBtn.clickable.clicked += () =>
                {
                    ExecuteGenericComponentActionMessage executeActionMsg = new() { actionName = actionName };
                    SketchAPI.SendMessageToComponents(executeActionMsg, this.Components, false);
                };
                this.actionsContainer.Add(actionBtn);
            }
        }

        public override void Display(VisualElement parent)
        {
            BindUI();
            UpdateUI();
            parent.Add(this.inspectorUi);
        }

        public override void Hide()
        {
            base.Hide();

            this.propertyInputs.Clear();
            this.propertyInputs = null;

            this.propertyValues.Clear();
            this.propertyValues = null;

            this.sections.Clear();
            this.sections = null;

            this.sectionProperties.Clear();
            this.sectionProperties = null;

            this.propertyDisplayedOnCondition.Clear();
            this.propertyDisplayedOnCondition = null;
        }

        public override void BindUI()
        {
        }

        public override void UpdateUI()
        {
            if (!this.isInit)
                Init();

            this.foldoutsOpen.Clear();

            foreach (List<object> values in this.propertyValues.Values)
            {
                values.Clear();
            }

            // 1. Pull data and create ui element if not existing.
            foreach (AbstractComponent component in this.Components)
            {
                var message = component.GetInformation() as InformationGenericComponentMessage;

                this.foldoutsOpen.Add(message.isFrontFoldoutOpen);

                foreach (GenericComponentProperty property in message.properties.Values)
                {
                    if (this.propertyValues.TryGetValue(property.Name, out List<object> values))
                    {
                        values.Add(ObjectSerializer.Deserialize(Type.GetType(property.Type), property.SerializedValue));
                    }
                    else
                    {
                        UnityEngine.Debug.LogError("TODO");
                    }
                }
            }

            // 2. Update ui inputs with pulled data
            foreach ((string propertyName, PropertyInput propertyInput) in this.propertyInputs)
            {
                if (!this.propertyValues.TryGetValue(propertyName, out List<object> values))
                {
                    UnityEngine.Debug.LogError($"No value found for generic component property {propertyName}");
                    continue;
                }

                if (propertyInput.input is null)
                    continue;
#if UNITY_REFERENCES
                InputFieldFactory.SetDataInputFromMultipleValues(propertyInput.type, propertyInput.input, values);
#endif
            }

            // 3. Check for display on condition element
            foreach ((string propertyName, PropertyInput propertyInput) in this.propertyInputs)
            {
                if (!this.propertyDisplayedOnCondition.TryGetValue(propertyName, out string conditionProperty))
                    continue;

                if (!this.propertyInputs.TryGetValue(conditionProperty, out PropertyInput otherInput))
                {
                    UnityEngine.Debug.LogError($"Impossible to use display on condition {conditionProperty} because there is no property named {conditionProperty}");
                    continue;
                }

                if (otherInput.type != typeof(bool))
                {
                    UnityEngine.Debug.LogError($"Impossible to use display on condition {conditionProperty} because property named {conditionProperty} is not a boolean ({otherInput.type?.Name})");
                    continue;
                }

                if (this.propertyValues.TryGetValue(conditionProperty, out List<object> values))
                {
                    if (values.Any(v => v is bool b && !b))
                    {
                        HideContainerIfNecessary(propertyName, propertyInput, conditionProperty);
                        propertyInput.input.Hide();
                        propertyInput.header?.Hide();
                    }
                    else
                    {
                        propertyInput.container.Display();
                        propertyInput.input.Display();
                        propertyInput.header?.Display();
                    }
                }
                else
                {
                    UnityEngine.Debug.LogError($"Impossible to use display on condition {conditionProperty} because property named {conditionProperty} do not have values)");
                    continue;
                }
            }

            (this.inspectorUi as Foldout).SetValueWithoutNotify(this.foldoutsOpen.Any(v => v));
        }

        /// <summary>
        /// Only hides the container if all properties of the section are also hidden by a condition
        /// 
        /// Warning : Only works for now if all properties depends on the same condition.
        /// </summary>
        /// <param name="propertyName"></param>
        /// <param name="propertyInput"></param>
        /// <param name="propertyCondition"></param>
        private void HideContainerIfNecessary(string propertyName, PropertyInput propertyInput, string propertyCondition)
        {
            if (string.IsNullOrEmpty(propertyInput.sectionName))
                return;

            if (string.IsNullOrEmpty(propertyInput.conditionOn))
                return;

            if (this.sectionProperties.TryGetValue(propertyInput.sectionName, out HashSet<string> properties))
            {
                bool hide = properties.All(p => this.propertyDisplayedOnCondition.ContainsKey(p) && this.propertyDisplayedOnCondition[p] == propertyCondition);

                if (hide)
                    propertyInput.container.Hide();
            }
        }

        private void Init()
        {
            AbstractComponent component = this.Components.FirstOrDefault();

            if (component is null)
                return;

            this.isInit = true;

            var message = component.GetInformation() as InformationGenericComponentMessage;

            foreach (GenericComponentProperty property in message.properties.Values)
            {
                this.propertyValues.Add(property.Name, new List<object>());

                PropertyInput propertyInput = DrawProperty(property);

                this.propertyInputs.Add(property.Name, propertyInput);
                if (propertyInput.header?.parent is null)
                    this.propertiesContainer.Add(propertyInput.header);
                if (propertyInput.container.parent is null)
                    this.propertiesContainer.Add(propertyInput.container);
            }

            if (message.canBeDeleted)
            {
                VisualElement deleteContainer = new() { name = USS_CLASS_NAME_DELETE__CONTAINER };
                deleteContainer.AddToClassList(USS_CLASS_NAME_DELETE__CONTAINER);

                Button button = new() { name = USS_CLASS_NAME_DELETE__CONTAINER__BUTTON };
                button.AddToClassList(USS_CLASS_NAME_DELETE__CONTAINER__BUTTON);
                button.clickable.clicked += () =>
                {
                    UIManager.Instance.OpenDeleteComponentPopUp(this.Components[0], this.label);
                };

                deleteContainer.Add(button);
                this.inspectorUi.Add(deleteContainer);
            }
        }

        private PropertyInput DrawProperty(GenericComponentProperty property)
        {
            PropertyInput propertyInput = new();

            Type type = Type.GetType(property.Type);
            VisualElement container = new() { name = USS_CLASS_NAME_PROPERTY }, input = null;

            Label header = null;

            if (!string.IsNullOrEmpty(property.Metadata.Header))
            {
                header = new Label() { text = property.Metadata.Header };
                header.style.whiteSpace = WhiteSpace.Normal;
            }

            if (!string.IsNullOrEmpty(property.Metadata.DisplayOnCondition))
            {
                this.propertyDisplayedOnCondition[property.Name] = property.Metadata.DisplayOnCondition;
                propertyInput.conditionOn = property.Metadata.DisplayOnCondition;
            }

            container.AddToClassList(USS_CLASS_NAME_PROPERTY);

#if UNITY_REFERENCES
            input = InputFieldFactory.GetInputForType(type, (newValue) =>
            {
                OnValueChanged(newValue, input, property.Name);
            }, property.Metadata.Filter, null, property.Label);
#endif

            if (property.Metadata.ReadOnly)
                input?.SetEnabled(false);

            container.Add(input);

            string sectionName = property.Metadata.Section;
            if (!string.IsNullOrEmpty(sectionName))
            {
                if (!this.sections.TryGetValue(sectionName, out Foldout sectionFoldout))
                {
                    sectionFoldout = new Foldout() { text = sectionName, value = false };
                    sectionFoldout.AddToClassList(USS_CLASS_NAME_SECTION);
                    this.sections.Add(sectionName, sectionFoldout);

                    if (!this.sectionProperties.ContainsKey(sectionName))
                        this.sectionProperties.Add(sectionName, new());
                    this.sectionProperties[sectionName].Add(property.Name);
                }

                sectionFoldout.Add(header);
                sectionFoldout.Add(container);
                container = sectionFoldout;
            }

            propertyInput.container = container;
            propertyInput.input = input;
            propertyInput.type = type;
            propertyInput.header = header;
            propertyInput.sectionName = sectionName;

            return propertyInput;
        }

        private void OnValueChanged(object newValue, VisualElement input, string propertyName)
        {
#if UNITY_REFERENCES
            if (input is IMultiValueField multiValueField
                && !multiValueField.IsValueDefined)
                return;
#endif
            SetGenericComponentPropertyMessage setProperty = new() { PropertyName = propertyName, NewValue = newValue };
            SketchAPI.SendMessageToComponents(setProperty, this.Components, true);
        }

        #endregion
    }
}