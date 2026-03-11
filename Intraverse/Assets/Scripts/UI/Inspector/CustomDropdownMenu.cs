using DigitalTwinMaker.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;

[System.Obsolete("Use InspectorDropdownStringField or Use InspectorDropdownObjectField")]
public class CustomDropdownMenu<T> where T : IComparable
{
    #region Fields

    /// <summary>
    /// Label
    /// </summary>
    public string Label
    {
        get => this._label;
        set
        {
            this._label = value;
            if (this.labelElement != null)
                this.labelElement.text = value;
            else
                Debug.LogWarning(value + " was not set to the UI because labelElement is null");
        }
    }

    private string _label;

    public Label labelElement;

    /// <summary>
    /// Number of currentChoiceAvailable. Do not contained the current choice.
    /// </summary>
    private int nbChoicesAvailable;

    /// <summary>
    /// Current value.
    /// </summary>
    private T currentChoice = default;

    /// <summary>
    /// Current value.
    /// </summary>
    public T Value { get => this.currentChoice; private set => this.currentChoice = value; }
    public string ValueLabel
    {
        get
        {
            if (this.choiceLabels != null && this.choiceLabels.ContainsKey(this.currentChoice))
                return this.choiceLabels[this.currentChoice];
            return null;
        }
    }

    /// <summary>
    /// Struture to link choices and their labels.
    /// </summary>
    private readonly Dictionary<T, string> choiceLabels = new();

    private readonly VisualElement root;

    private readonly Button openMenuBtn;
    private ScrollView dropdownChoices;
    private VisualElement dropDownChoicesContainer;
    private readonly Label currentChoiceLabel;
    public VisualElement uiElement;

    private bool hasADefaultNullValue;

    /// <summary>
    /// Sttaus of the dropdown menu.
    /// </summary>
    private bool isOpen = false;

    /// <summary>
    /// //To prevent OnMouseDownEvent to be fired twice...
    /// </summary>
    private bool isLabelClicked = false;

    public delegate void OnValueChangedDelegate(T value);
    /// <summary>
    /// Event triggered when this.Value changes.
    /// </summary>
    public event OnValueChangedDelegate OnValueChanged;

    /// <summary>
    /// If set, defines a method which updates dropdown options.
    /// </summary>
    private readonly Action updateChoiceCallback;

    #endregion

    #region Methods

    /// <summary>
    /// Constructor
    /// </summary>
    /// <param name="choiceLabel">UIElements.Label used to display the current choice</param>
    /// <param name="openBtn">UIElements.Button used to open the menu</param>
    /// <param name="hasADefaultNullValue">Has the dropdown a default value ?</param>
    /// <param name="updateChoiceCallback">Defines a method which will updates automatically dropdown choices before opening choice menu</param>
    public CustomDropdownMenu(Label choiceLabel, Button openBtn, bool hasADefaultNullValue = false, Action updateChoiceCallback = null)
    {
        this.root = openBtn.parent;

        this.openMenuBtn = openBtn;
        this.currentChoiceLabel = choiceLabel;

        this.updateChoiceCallback = updateChoiceCallback;

        InitDropdown(hasADefaultNullValue);
    }

    /// <summary>
    /// Uses this constructor if you use dropdownMenu.uxml
    /// </summary>
    /// <param name="label"></param>
    /// <param name="elt"></param>
    /// <param name="hasADefaultNullValue"></param>
    /// <param name="updateChoiceCallback">Defines a method which will updates automatically dropdown choices before opening choice menu</param>
    public CustomDropdownMenu(string label, VisualElement elt, bool hasADefaultNullValue = false, Action updateChoiceCallback = null)
    {
        Debug.Assert(elt != null, "CustomDropdownMenu initiated with null VisualElement");
        this.root = elt;

        this.labelElement = elt.Q<Label>("customDropdownLabel");
        this.Label = label;

        this.openMenuBtn = elt.Q<Button>("customDropdownOpenBtn");
        this.currentChoiceLabel = elt.Q<Label>("dropdownLabel");

        this.updateChoiceCallback = updateChoiceCallback;

        InitDropdown(hasADefaultNullValue);
    }

    /// <summary>
    /// Inits UI.
    /// </summary>
    /// <param name="hasADefaultNullValue"></param>
    private void InitDropdown(bool hasADefaultNullValue)
    {
        this.dropdownChoices = new ScrollView
        {
            name = this.Label + "-dropdown-choices"
        };
        this.dropdownChoices.AddToClassList("dropdownMenu");
        this.dropdownChoices.RegisterCallback<GeometryChangedEvent>(SetChoicesXPosition);

        this.dropDownChoicesContainer = new VisualElement
        {
            name = this.Label + "-dropdown-choices-container"
        };
        this.dropDownChoicesContainer.style.position = Position.Absolute;
        this.dropDownChoicesContainer.style.flexGrow = 1;
        this.dropDownChoicesContainer.style.width = new StyleLength(new Length(100, LengthUnit.Percent));
        this.dropDownChoicesContainer.style.height = new StyleLength(new Length(100, LengthUnit.Percent));
        this.dropDownChoicesContainer.Add(this.dropdownChoices);
        this.dropDownChoicesContainer.RegisterCallback<MouseDownEvent>(e =>
        {
            if (e.clickCount == 1)
                CloseDropDown();
        });

        this.openMenuBtn.clickable.clicked += () =>
        {
            if (this.isOpen)
            {
                CloseDropDown();
            }
            else
            {
                DisplayChoices();
            }
        };

        this.currentChoiceLabel.RegisterCallback<MouseDownEvent>(e =>
        {
            if (e.button != 0)
                return;

            if (this.isLabelClicked)
                return;
            else
                this.isLabelClicked = true;

            if (this.isOpen)
            {
                CloseDropDown();
            }
            else
            {
                DisplayChoices();
            }
        });
        this.currentChoiceLabel.RegisterCallback<MouseUpEvent>(e => this.isLabelClicked = false);

        if (typeof(T).IsEnum)
        {
            AddEnumChoices();
        }

        this.hasADefaultNullValue = hasADefaultNullValue;
        if (hasADefaultNullValue)
        {
            this.currentChoice = default;
            this.currentChoiceLabel.text = "---";
        }
    }

    /// <summary>
    /// Hides the different choices.
    /// </summary>
    public void CloseDropDown()
    {
        if (this.currentChoice != null)
        {
            if (this.choiceLabels.ContainsKey(this.currentChoice))
            {
                this.currentChoiceLabel.text = this.choiceLabels[this.currentChoice];
            }
            else
            {
                this.currentChoiceLabel.text = "---";
            }
        }
        else
            this.currentChoiceLabel.text = "---";

        this.dropDownChoicesContainer.RemoveFromHierarchy();
        this.isOpen = false;
        this.isLabelClicked = false;
    }

    /// <summary>
    /// Opens the dropdown menu to show the different choices.
    /// </summary>
    private void DisplayChoices()
    {
        this.updateChoiceCallback?.Invoke();

        this.isOpen = true;
        this.currentChoiceLabel.text = "";

        UIManager.Instance.document.rootVisualElement.Q<VisualElement>("root").Add(this.dropDownChoicesContainer);
        this.dropDownChoicesContainer.BringToFront();
        this.dropdownChoices.style.display = DisplayStyle.Flex;

        SetChoicesYPosition();
        this.dropdownChoices.style.minWidth = this.currentChoiceLabel.layout.width;
        this.dropdownChoices.style.width = StyleKeyword.Auto;
    }

    /// <summary>
    /// Sets the position of the choice menu along y axis.
    /// </summary>
    private void SetChoicesYPosition()
    {
        this.dropdownChoices.style.left = this.currentChoiceLabel.worldBound.x;

        //1. Check if the menu should be displayed under or above the currentChoiceLabel, depending on the screen space available
        float top = this.currentChoiceLabel.worldBound.y + this.currentChoiceLabel.worldBound.height;
        this.dropdownChoices.style.top = top;

        float availableBottomHeight = Screen.height - top - 10;

        //1.1 Display the menu under the current choice label.
        if (availableBottomHeight > this.currentChoiceLabel.layout.height * 2)
        {
            this.dropdownChoices.style.borderBottomWidth = 2;
            this.dropdownChoices.style.borderTopWidth = 0;
            //2.1.1 Check if there is enough space or not to display all choices without a slider to navigate
            if (availableBottomHeight < this.currentChoiceLabel.layout.height * this.nbChoicesAvailable)
            {
                this.dropdownChoices.style.maxHeight = availableBottomHeight;
            }
            else
            {
                this.dropdownChoices.style.maxHeight = StyleKeyword.None;
            }
        }
        //1.2 Display the menu above the current choice label.
        else
        {
            this.dropdownChoices.style.borderBottomWidth = 0;
            this.dropdownChoices.style.borderTopWidth = 2;

            //1.2.1 Check if there is enough space or not to display all choices without a slider to navigate
            float availableTopHeight = top;
            if (availableTopHeight < this.currentChoiceLabel.layout.height * this.nbChoicesAvailable)
            {
                this.dropdownChoices.style.maxHeight = availableTopHeight;
                this.dropdownChoices.style.top = this.currentChoiceLabel.worldBound.y - this.currentChoiceLabel.worldBound.height;
            }
            else
            {
                this.dropdownChoices.style.maxHeight = StyleKeyword.None;
                this.dropdownChoices.style.top = this.currentChoiceLabel.worldBound.y - this.currentChoiceLabel.worldBound.height * this.nbChoicesAvailable;
            }
        }
    }

    /// <summary>
    /// Sets the position of the choice menu along x axis.
    /// </summary>
    private void SetChoicesXPosition(GeometryChangedEvent e)
    {
        float availableRightSpace = Screen.width - this.currentChoiceLabel.worldBound.x;

        if (this.dropdownChoices.layout.width > availableRightSpace)
        {
            this.dropdownChoices.style.left = this.currentChoiceLabel.worldBound.x + this.currentChoiceLabel.worldBound.width - this.dropdownChoices.layout.width;
        }
    }

    /// <summary>
    /// Sets the different choices of the input if T is an enum.
    /// </summary>
    private void AddEnumChoices()
    {
        int i = 0;
        foreach (T type in System.Enum.GetValues(typeof(T)))
        {
            if (i == 0)
            {
                this.currentChoice = type;
                this.currentChoiceLabel.text = this.currentChoice.ToString();
            }

            this.nbChoicesAvailable++;
            var btn = new Button { text = type.ToString(), style = { height = 18 } };
            this.choiceLabels.Add(type, type.ToString());
            btn.userData = type;

            btn.clickable.clicked += () =>
            {
                this.currentChoiceLabel.text = btn.userData.ToString();
                if (!((T)btn.userData).Equals(this.currentChoice))
                {
                    this.currentChoice = (T)btn.userData;
                    OnValueChanged?.Invoke(this.currentChoice);
                }

                CloseDropDown();
            };

            this.dropdownChoices.Add(btn);
            i++;
        }
    }

    /// <summary>
    /// Adds one choice for the menu.
    /// Precondition :
    ///     - <paramref name="choice"/> must not be null.
    /// </summary>
    /// <param name="choiceName">Label which will be displayed for this menu</param>
    /// <param name="choice">Choice value</param>
    public void AddChoice(string choiceName, T choice)
    {
        if (choice == null)
        {
            Debug.LogWarning("Impossible to add a null choice to a CustomDropdownMenu");
            return;
        }

        if (this.choiceLabels.ContainsKey(choice))
        {
            Debug.LogError($"This choice was already added {choice}  ignored.");
            return;
        }

        if (this.nbChoicesAvailable == 0 && !this.hasADefaultNullValue)
        {
            this.currentChoice = choice;
            this.currentChoiceLabel.text = choiceName;
        }

        this.nbChoicesAvailable++;
        var btn = new Button { text = choiceName };
        btn.userData = choice;

        btn.clickable.clicked += () =>
        {
            if (!((T)btn.userData).Equals(this.currentChoice))
            {
                this.currentChoice = (T)btn.userData;
                OnValueChanged?.Invoke(this.currentChoice);
            }

            this.currentChoiceLabel.text = choiceName;

            CloseDropDown();
        };

        this.dropdownChoices.Add(btn);
        this.choiceLabels.Add(choice, choiceName);
    }

    /// <summary>
    /// Adds one or several choice(s) for the input.
    /// T.ToString() will be used to set the label of this/these choice(s).
    /// Choices will be sorted alphabetically before being added. 
    /// </summary>
    /// <param name="choices"></param>
    public void AddChoices(params T[] choices)
    {
        choices = choices.OrderBy(c => c.ToString()).ToArray();

        for (int i = 0; i < choices.Length; i++)
        {
            if (choices[i] == null)
            {
                Debug.LogWarning("Impossible to add a null choice to a CustomDropdownMenu");
                continue;
            }

            if (this.choiceLabels.ContainsKey(choices[i]))
            {
                Debug.LogError($"This choice was already added {choices[i]}  ignored.");
                return;
            }

            if (this.nbChoicesAvailable == 0 && !this.hasADefaultNullValue)
            {
                this.currentChoice = choices[i];
                this.currentChoiceLabel.text = this.currentChoice.ToString();
            }

            this.nbChoicesAvailable++;
            var btn = new Button { text = choices[i].ToString() };
            btn.userData = choices[i];

            btn.clickable.clicked += () =>
            {
                if (!((T)btn.userData).Equals(this.currentChoice))
                {
                    this.currentChoice = (T)btn.userData;
                    OnValueChanged?.Invoke(this.currentChoice);
                }

                this.currentChoiceLabel.text = btn.userData.ToString();

                CloseDropDown();
            };

            this.dropdownChoices.Add(btn);
            this.choiceLabels.Add(choices[i], choices[i].ToString());
        }
    }

    /// <summary>
    /// Clear all choices.
    /// <param name="resetCurrentChoice">If false, keeps current choice value</param>
    /// </summary>
    public void ClearChoices(bool resetCurrentChoice = true)
    {
        this.nbChoicesAvailable = 0;
        this.choiceLabels.Clear();
        if (resetCurrentChoice)
            this.currentChoice = default;
        this.dropdownChoices.Clear();
    }

    /// <summary>
    /// Sets the input value. value must be contained in the different choices.
    /// </summary>
    /// <param name="value"></param>
    /// <param name="notifyValueChanged">raise OnValueChanged ?</param>
    public void SetValue(T value, bool notifyValueChanged = false)
    {
        if (this.choiceLabels.ContainsKey(value))
        {
            if (!value.Equals(this.currentChoice))
            {
                this.currentChoice = value;
                this.currentChoiceLabel.text = this.choiceLabels[value];
            }

            if (notifyValueChanged)
                OnValueChanged?.Invoke(this.currentChoice);
        }
        else
        {
            Debug.LogError("CustomDropdownMenu : no option found for " + value + ". Not an error if triggered when a projet closes.");
        }
    }

    /// <summary>
    /// Sets the input value from different values. If all vales are not the same "---" will be displayed within the current choice label.
    /// </summary>
    /// <param name="values"></param>
    public void SetValues(List<T> values)
    {
        if (values == null || values.Count == 0)
        {
            SetNullValue();
            return;
        }

        T firstValue = values[0];

        for (int i = 1; i < values.Count; i++)
        {
            if (values[i].CompareTo(firstValue) != 0)
            {
                SetNullValue();
                return;
            }
        }

        SetValue(firstValue);
    }

    /// <summary>
    /// Sets a null value. "---" will be displayed within the current choice label.
    /// </summary>
    public void SetNullValue()
    {
        this.currentChoice = default;
        this.currentChoiceLabel.text = "---";
    }

    public void SetDisabledForMultiSelection()
    {
        this.root.AddToClassList("disabledForMultiSelection");

        this.openMenuBtn.pickingMode = PickingMode.Ignore;
        this.currentChoiceLabel.pickingMode = PickingMode.Ignore;
    }

    #endregion
}
