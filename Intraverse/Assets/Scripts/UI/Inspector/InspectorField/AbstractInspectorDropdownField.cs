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
                new()
                { name = "useDefaultValue", defaultValue = false };

            public override IEnumerable<UxmlChildElementDescription> uxmlChildElementsDescription
            {
                get { yield break; }
            }

            public override void Init(VisualElement ve, IUxmlAttributes bag, CreationContext cc)
            {
                base.Init(ve, bag, cc);
                var ate = ve as AbstractInspectorDropdownField<T>;

                ate.UseDefaultValue = this.defaultValueBoolAttr.GetValueFromBag(bag, cc);
                ate.Label = this.labelStrAttr.GetValueFromBag(bag, cc);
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
        private Dictionary<object, (string, Button)> options = new();

        private bool useDefaultValue = false;

        /// <summary>
        /// If true, dropdown will have a default value, only use it a initialization.
        /// </summary>
        public bool UseDefaultValue
        {
            get => this.useDefaultValue;
            set
            {
                if (value != this.useDefaultValue)
                {
                    this.useDefaultValue = value && !typeof(T).IsEnum;

                    if (this.useDefaultValue && this.defaultValueChoice == null)
                    {
                        this.defaultValueChoice = CreateOptionEntry(null, string.Empty);
                        this.optionsContainer.Add(this.defaultValueChoice);
                        SetValueWithoutNotify(GetDefaultValue());
                    }
                    else
                    {
                        this.defaultValueChoice.RemoveFromHierarchy();
                        this.defaultValueChoice = null;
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

            this.labelElt = new Label(label);
            Add(this.labelElt);

            this.valueContainer = new VisualElement();
            this.valueContainer.AddToClassList(ussValueContainerClassName);
            this.valueContainer.AddToClassList(ussContainerClassName);
            Add(this.valueContainer);

            this.currentChoiceLabel = new Label();
            this.currentChoiceLabel.text = "Default";
            this.currentChoiceLabel.AddToClassList(ussCurrentChoiceClassName);
            this.valueContainer.Add(this.currentChoiceLabel);

            var button = new VisualElement();
            button.AddToClassList(ussCurrentChoiceButtonClassName);
            this.valueContainer.Add(button);

            this.UseDefaultValue = addDefaultValue;

            this.Label = label;

            this.UpdateChoiceCallback = updateChoiceCallback;

            InitDropdownContainer();
        }

        /// <summary>
        /// Inits UI.
        /// </summary>
        private void InitDropdownContainer()
        {
            this.optionsContainer = new ScrollView
            {
                name = this.Label + "options"
            };
            this.optionsContainer.AddToClassList(ussOptionsClassName);
            this.optionsContainer.RegisterCallback<GeometryChangedEvent>(SetChoicesXPosition);

            this.optionsPopUpContainer = new VisualElement
            {
                name = this.Label + "-dropdown-options-container"
            };

            this.optionsPopUpContainer.style.position = Position.Absolute;
            this.optionsPopUpContainer.style.flexGrow = 1;
            this.optionsPopUpContainer.style.width = new StyleLength(new Length(100, LengthUnit.Percent));
            this.optionsPopUpContainer.style.height = new StyleLength(new Length(100, LengthUnit.Percent));
            this.optionsPopUpContainer.Add(this.optionsContainer);
            this.optionsPopUpContainer.RegisterCallback<MouseDownEvent>(e =>
            {
                if (e.clickCount == 1)
                    CloseDropDown();
            });

            this.valueContainer.RegisterCallback<MouseDownEvent>((ev) =>
            {
                if (this.IsOpen)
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
            this.optionsContainer.style.left = this.valueContainer.worldBound.x;

            //1. Check if the menu should be displayed under or above the valueContainer, depending on the screen space available
            float top = this.valueContainer.worldBound.y + this.valueContainer.worldBound.height;
            this.optionsContainer.style.top = top;

            float availableBottomHeight = Screen.height - top - 10;

            //1.1 Display the menu under the current choice label.
            if (availableBottomHeight > this.valueContainer.layout.height * 2)
            {
                this.optionsContainer.style.borderBottomWidth = 2;
                this.optionsContainer.style.borderTopWidth = 0;
                //2.1.1 Check if there is enough space or not to display all choices without a slider to navigate
                if (availableBottomHeight < this.valueContainer.layout.height * this.options.Count)
                {
                    this.optionsContainer.style.maxHeight = availableBottomHeight;
                }
                else
                {
                    this.optionsContainer.style.maxHeight = StyleKeyword.None;
                }
            }
            //1.2 Display the menu above the current choice label.
            else
            {
                this.optionsContainer.style.borderBottomWidth = 0;
                this.optionsContainer.style.borderTopWidth = 2;

                //1.2.1 Check if there is enough space or not to display all choices without a slider to navigate
                float availableTopHeight = top;
                if (availableTopHeight < this.valueContainer.layout.height * this.options.Count)
                {
                    this.optionsContainer.style.maxHeight = availableTopHeight;
                    this.optionsContainer.style.top = this.valueContainer.worldBound.y - this.valueContainer.worldBound.height;
                }
                else
                {
                    this.optionsContainer.style.maxHeight = StyleKeyword.None;
                    this.optionsContainer.style.top = this.valueContainer.worldBound.y - this.valueContainer.worldBound.height * this.options.Count;
                }
            }
        }

        /// <summary>
        /// Sets the position of the choice menu along x axis.
        /// </summary>
        private void SetChoicesXPosition(GeometryChangedEvent e)
        {
            float availableRightSpace = Screen.width - this.valueContainer.worldBound.x;

            if (this.optionsContainer.layout.width > availableRightSpace)
            {
                this.optionsContainer.style.left = this.valueContainer.worldBound.x + this.valueContainer.worldBound.width - this.optionsContainer.layout.width;
            }
        }

        /// <summary>
        /// Hides the different choices.
        /// </summary>
        public void CloseDropDown()
        {
            NotifyValueChanged(this.Value);

            this.optionsPopUpContainer.RemoveFromHierarchy();
            this.IsOpen = false;
        }

        /// <summary>
        /// Opens the dropdown menu to show the different choices.
        /// </summary>
        private void DisplayChoices()
        {
            this.UpdateChoiceCallback?.Invoke();

            this.IsOpen = true;
            this.currentChoiceLabel.text = "";

            UIManager.Instance.document.rootVisualElement[0].Add(this.optionsPopUpContainer);
            this.optionsPopUpContainer.BringToFront();
            this.optionsContainer.style.display = DisplayStyle.Flex;

            SetChoicesYPosition();
            this.optionsContainer.style.minWidth = this.valueContainer.layout.width;
            this.optionsContainer.style.width = this.valueContainer.layout.width;

            for (int i = 0; i < this.optionsContainer.childCount; i++)
            {
                if (AreValuesEqual((T)this.optionsContainer[i].userData, this.Value))
                {
                    if (!this.optionsContainer[i].ClassListContains(ussOptionSelectedClassName))
                        this.optionsContainer[i].AddToClassList(ussOptionSelectedClassName);
                }
                else
                    this.optionsContainer[i].RemoveFromClassList(ussOptionSelectedClassName);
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

            if (!this.options.ContainsKey(option))
            {
                Button btn = CreateOptionEntry(option, optionLabel);
                this.options.Add(option, (optionLabel, btn));

                if (this.optionsContainer.childCount == 0 || typeof(T).IsEnum)
                {
                    this.optionsContainer.Add(btn);
                }
                else
                {
                    bool isSet = false;

                    for (int i = 0; i < this.optionsContainer.childCount; i++)
                    {
                        if (this.optionsContainer[i].userData != null && optionLabel?.CompareTo(this.options[this.optionsContainer[i].userData].Item1) <= 0)
                        {
                            isSet = true;
                            this.optionsContainer.Insert(i, btn);
                            break;
                        }
                    }

                    if (!isSet)
                        this.optionsContainer.Add(btn);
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
            foreach (T option in options)
                AddOption(option, option?.ToString() ?? string.Empty);
        }

        /// <summary>
        /// Add a list of options (Value, Label).
        /// </summary>
        /// <param name="options"></param>
        public void AddOptions(params (T, string)[] options)
        {
            foreach ((T, string) entry in options)
                AddOption(entry.Item1, entry.Item2);
        }

        public bool RemoveOption(T option)
        {
            if (this.options.ContainsKey(option))
            {
                this.options[option].Item2.RemoveFromHierarchy();
                this.options.Remove(option);

                return true;

            }
            else
            {
                return false;
            }
        }

        public void ClearOptions()
        {
            foreach (KeyValuePair<object, (string, Button)> option in this.options)
                option.Value.Item2.RemoveFromHierarchy();

            this.options.Clear();
        }

        private Button CreateOptionEntry(object option, string label)
        {
            var btn = new Button { text = label };
            btn.AddToClassList(ussOptionClassName);
            btn.userData = option;

            btn.clickable.clicked += () =>
            {
                if (!AreValuesEqual((T)btn.userData, this.Value))
                {
                    SetValue((T)btn.userData);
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
            this.currentChoiceLabel.text = defaultUnknownValue;
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        /// <param name="newValue"></param>
        protected override void NotifyValueChanged(T newValue)
        {

            if (newValue == null)
                this.currentChoiceLabel.text = defaultUnknownValue;
            else if (this.options.ContainsKey(newValue))
                this.currentChoiceLabel.text = this.options[newValue].Item1;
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
                this.labelElt.RemoveFromHierarchy();

                if (this.valueContainer.ClassListContains(ussValueContainerClassName))
                    this.valueContainer.RemoveFromClassList(ussValueContainerClassName);
                if (!this.valueContainer.ClassListContains(ussValueNoLabelContainerClassName))
                    this.valueContainer.AddToClassList(ussValueNoLabelContainerClassName);
            }
            else
            {
                if (this.labelElt.parent == null)
                    Insert(0, this.labelElt);

                if (!this.valueContainer.ClassListContains(ussValueContainerClassName))
                    this.valueContainer.AddToClassList(ussValueContainerClassName);
                if (this.valueContainer.ClassListContains(ussValueNoLabelContainerClassName))
                    this.valueContainer.RemoveFromClassList(ussValueNoLabelContainerClassName);

                this.labelElt.text = label;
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