using DigitalTwinMaker.UI;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace DigitalTwinMaker.Inspector
{
    public abstract class AbstractInspectorDropdownField<T> : AbstractInspectorField<T>
    {
        #region UI Builder

        public static readonly string ussClassName = "inspector-dropdown-field";
        public static readonly string ussContainerClassName = "inspector-dropdown-field__container";
        public static readonly string ussCurrentChoiceClassName = "inspector-dropdown-field__container_current-choice";
        public static readonly string ussCurrentChoiceButtonClassName = "inspector-dropdown-field__container_current-choice__button";
        public static readonly string ussOptionsClassName = "inspector-dropdown-field__options";
        public static readonly string ussOptionClassName = "inspector-dropdown-field__options__option";
        public static readonly string ussOptionSelectedClassName = "inspector-dropdown-field__options__option--selected";


        public new class UxmlTraits : AbstractInspectorField<string>.UxmlTraits
        {
            UxmlBoolAttributeDescription defaultValueBoolAttr =
                new UxmlBoolAttributeDescription { name = "useDefaultValue", defaultValue = false};

            public override IEnumerable<UxmlChildElementDescription> uxmlChildElementsDescription
            {
                get { yield break; }
            }

            public override void Init(VisualElement ve, IUxmlAttributes bag, CreationContext cc)
            {
                base.Init(ve, bag, cc);
                var ate = ve as AbstractInspectorDropdownField<T>;

                ate.UseDefaultValue = defaultValueBoolAttr.GetValueFromBag(bag, cc);
                ate.Label = labelStrAttr.GetValueFromBag(bag, cc);
            }
        }

        #endregion

        #region Fields

        private VisualElement optionsContainer, optionsPopUpContainer, valueContainer, defaultValueChoice;

        protected Label labelElt, currentChoiceLabel;

        public bool IsOpen { get; private set; } = false;

        /// <summary>
        /// Stores (choice, (label, button)).
        /// </summary>
        private Dictionary<object, (string, Button)> options = new Dictionary<object, (string, Button)>();

        private bool useDefaultValue = false;

        /// <summary>
        /// If true, dropdown will have a default value, only use it a initialization.
        /// </summary>
        public bool UseDefaultValue
        {
            get => useDefaultValue;
            set
            {
                if (value != useDefaultValue)
                {
                    useDefaultValue = value && !typeof(T).IsEnum;

                    if (useDefaultValue && defaultValueChoice == null)
                    {
                        defaultValueChoice = CreateOptionEntry(null, string.Empty);
                        optionsContainer.Add(defaultValueChoice);
                        SetValueWithoutNotify(GetDefaultValue());
                    }
                    else
                    {
                        defaultValueChoice.RemoveFromHierarchy();
                        defaultValueChoice = null;
                    }
                }
            }
        }

        /// <summary>
        /// Methods which can be defined to update choice when the dropdown opens.
        /// </summary>
        public System.Action UpdateChoiceCallback = null;

        #endregion

        #region Methods

        /// <summary>
        /// Default constructor.
        /// </summary>
        public AbstractInspectorDropdownField() : this(null, false)
        {

        }

        /// <summary>
        /// Constructor with label.
        /// </summary>
        /// <param name="label"></param>
        public AbstractInspectorDropdownField(string label, bool addDefaultValue, System.Action updateChoiceCallback = null) : base()
        {
            AddToClassList(ussClassName);

            labelElt = new Label(label);
            Add(labelElt);

            valueContainer = new VisualElement();
            valueContainer.AddToClassList(ussValueContainerClassName);
            valueContainer.AddToClassList(ussContainerClassName);
            Add(valueContainer);

            currentChoiceLabel = new Label();
            currentChoiceLabel.text = "Default";
            currentChoiceLabel.AddToClassList(ussCurrentChoiceClassName);
            valueContainer.Add(currentChoiceLabel);

            var button = new VisualElement();
            button.AddToClassList(ussCurrentChoiceButtonClassName);
            valueContainer.Add(button);

            UseDefaultValue = addDefaultValue;

            Label = label;

            UpdateChoiceCallback = updateChoiceCallback;

            InitDropdownContainer();
        }

        /// <summary>
        /// Inits UI.
        /// </summary>
        private void InitDropdownContainer()
        {
            optionsContainer = new ScrollView
            {
                name = Label + "options"
            };
            optionsContainer.AddToClassList(ussOptionsClassName);
            optionsContainer.RegisterCallback<GeometryChangedEvent>(SetChoicesXPosition);

            optionsPopUpContainer = new VisualElement
            {
                name = Label + "-dropdown-options-container"
            };

            optionsPopUpContainer.style.position = Position.Absolute;
            optionsPopUpContainer.style.flexGrow = 1;
            optionsPopUpContainer.style.width = new StyleLength(new Length(100, LengthUnit.Percent));
            optionsPopUpContainer.style.height = new StyleLength(new Length(100, LengthUnit.Percent));
            optionsPopUpContainer.Add(optionsContainer);
            optionsPopUpContainer.RegisterCallback<MouseDownEvent>(e =>
            {
                if (e.clickCount == 1)
                    CloseDropDown();
            });

            valueContainer.RegisterCallback<MouseDownEvent>((ev) =>
            {
                if (IsOpen)
                {
                    CloseDropDown();
                }
                else
                {
                    DisplayChoices();
                }
            });
        }

        /// <summary>
        /// Sets the position of the choice menu along y axis.
        /// </summary>
        private void SetChoicesYPosition()
        {
            optionsContainer.style.left = valueContainer.worldBound.x;

            //1. Check if the menu should be displayed under or above the valueContainer, depending on the screen space available
            float top = valueContainer.worldBound.y + valueContainer.worldBound.height;
            optionsContainer.style.top = top;

            float availableBottomHeight = Screen.height - top - 10;

            //1.1 Display the menu under the current choice label.
            if (availableBottomHeight > valueContainer.layout.height * 2)
            {
                optionsContainer.style.borderBottomWidth = 2;
                optionsContainer.style.borderTopWidth = 0;
                //2.1.1 Check if there is enough space or not to display all choices without a slider to navigate
                if (availableBottomHeight < valueContainer.layout.height * options.Count)
                {
                    optionsContainer.style.maxHeight = availableBottomHeight;
                }
                else
                {
                    optionsContainer.style.maxHeight = StyleKeyword.None;
                }
            }
            //1.2 Display the menu above the current choice label.
            else
            {
                optionsContainer.style.borderBottomWidth = 0;
                optionsContainer.style.borderTopWidth = 2;

                //1.2.1 Check if there is enough space or not to display all choices without a slider to navigate
                float availableTopHeight = top;
                if (availableTopHeight < valueContainer.layout.height * options.Count)
                {
                    optionsContainer.style.maxHeight = availableTopHeight;
                    optionsContainer.style.top = valueContainer.worldBound.y - valueContainer.worldBound.height;
                }
                else
                {
                    optionsContainer.style.maxHeight = StyleKeyword.None;
                    optionsContainer.style.top = valueContainer.worldBound.y - valueContainer.worldBound.height * options.Count;
                }
            }
        }

        /// <summary>
        /// Sets the position of the choice menu along x axis.
        /// </summary>
        private void SetChoicesXPosition(GeometryChangedEvent e)
        {
            float availableRightSpace = Screen.width - valueContainer.worldBound.x;

            if (optionsContainer.layout.width > availableRightSpace)
            {
                optionsContainer.style.left = valueContainer.worldBound.x + valueContainer.worldBound.width - optionsContainer.layout.width;
            }
        }

        /// <summary>
        /// Hides the different choices.
        /// </summary>
        public void CloseDropDown()
        {
            NotifyValueChanged(Value);

            optionsPopUpContainer.RemoveFromHierarchy();
            IsOpen = false;
        }

        /// <summary>
        /// Opens the dropdown menu to show the different choices.
        /// </summary>
        private void DisplayChoices()
        {
            UpdateChoiceCallback?.Invoke();

            IsOpen = true;
            currentChoiceLabel.text = "";

            UIManager.Instance.document.rootVisualElement[0].Add(optionsPopUpContainer);
            optionsPopUpContainer.BringToFront();
            optionsContainer.style.display = DisplayStyle.Flex;

            SetChoicesYPosition();
            optionsContainer.style.minWidth = valueContainer.layout.width;
            optionsContainer.style.width = valueContainer.layout.width;

            for (int i = 0; i < optionsContainer.childCount; i++)
            {
                if (AreValuesEqual((T)optionsContainer[i].userData, Value))
                {
                    if (!optionsContainer[i].ClassListContains(ussOptionSelectedClassName))
                        optionsContainer[i].AddToClassList(ussOptionSelectedClassName);
                }
                else
                    optionsContainer[i].RemoveFromClassList(ussOptionSelectedClassName);
            }
        }

        protected abstract T GetDefaultValue();

        #region Add/Clear options

        /// <summary>
        /// Add an option
        /// </summary>
        /// <param name="option"></param>
        public void AddOption(T option)
        {
            AddOption(option, option?.ToString() ?? string.Empty);
        }

        /// <summary>
        /// Add an option with a specific label.
        /// </summary>
        /// <param name="option"></param>
        /// <param name="optionLabel"></param>
        public void AddOption(T option, string optionLabel)
        {
            if (option == null)
            {
                Debug.LogError("Impossible to add a null value, use UseDefaultValue, if you need this");
                return;
            }

            if (!options.ContainsKey(option))
            {
                var btn = CreateOptionEntry(option, optionLabel);
                options.Add(option, (optionLabel, btn));

                if (optionsContainer.childCount == 0 || typeof(T).IsEnum)
                {
                    optionsContainer.Add(btn);
                } else
                {
                    bool isSet = false;

                    for (int i = 0; i < optionsContainer.childCount; i++)
                    {
                        if (optionsContainer[i].userData != null && optionLabel?.CompareTo(options[optionsContainer[i].userData].Item1) <= 0)
                        {
                            isSet = true;
                            optionsContainer.Insert(i, btn);
                            break;
                        }
                    }

                    if (!isSet)
                        optionsContainer.Add(btn);
                }
            }
            else
            {
                Debug.LogWarning("Warning " + option + " was already an option of this dropdown");
            }
        }

        /// <summary>
        /// Adds a list of options.
        /// </summary>
        /// <param name="options"></param>
        public void AddOptions(params T[] options)
        {
            foreach (var option in options)
                AddOption(option, option?.ToString() ?? string.Empty);
        }

        /// <summary>
        /// Add a list of options (Value, Label).
        /// </summary>
        /// <param name="options"></param>
        public void AddOptions(params (T, string)[] options)
        {
            foreach (var entry in options)
                AddOption(entry.Item1, entry.Item2);
        }

        public bool RemoveOption(T option)
        {
            if (options.ContainsKey(option))
            {
                options[option].Item2.RemoveFromHierarchy();
                options.Remove(option);

                return true;
                
            } else
            {
                return false;
            }
        }

        public void ClearOptions()
        {
            foreach (var option in options)
                option.Value.Item2.RemoveFromHierarchy();

            options.Clear();
        }

        private Button CreateOptionEntry(object option, string label)
        {
            var btn = new Button { text = label };
            btn.AddToClassList(ussOptionClassName);
            btn.userData = option;

            btn.clickable.clicked += () =>
            {
                if (!AreValuesEqual((T)btn.userData, Value))
                {
                    SetValue((T) btn.userData);
                }
                CloseDropDown();
            };

            return btn;
        }

        #endregion

        #region AbstarctInspectorField

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        protected override void NotifyValueUnkown()
        {
            currentChoiceLabel.text = defaultUnknownValue;
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        /// <param name="newValue"></param>
        protected override void NotifyValueChanged(T newValue)
        {

            if (newValue == null)
                currentChoiceLabel.text = defaultUnknownValue;
            else if (options.ContainsKey(newValue))
                currentChoiceLabel.text = options[newValue].Item1;
            else
                Debug.LogError("Internal Error : InspectorDropdow, value set but no label found for " + newValue); 
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        /// <param name="label"></param>
        protected override void NotifyLabelChanged(string label)
        {
            if (string.IsNullOrEmpty(label))
            {
                labelElt.RemoveFromHierarchy();

                if (valueContainer.ClassListContains(ussValueContainerClassName))
                    valueContainer.RemoveFromClassList(ussValueContainerClassName);
                if (!valueContainer.ClassListContains(ussValueNoLabelContainerClassName))
                    valueContainer.AddToClassList(ussValueNoLabelContainerClassName);
            } else
            {
                if (labelElt.parent == null)
                    Insert(0, labelElt);

                if (!valueContainer.ClassListContains(ussValueContainerClassName))
                    valueContainer.AddToClassList(ussValueContainerClassName);
                if (valueContainer.ClassListContains(ussValueNoLabelContainerClassName))
                    valueContainer.RemoveFromClassList(ussValueNoLabelContainerClassName);

                labelElt.text = label;
            }

        }

        protected override bool IsFirstModification()
        {
            return true;
        }

        #endregion

        #endregion
    }
}