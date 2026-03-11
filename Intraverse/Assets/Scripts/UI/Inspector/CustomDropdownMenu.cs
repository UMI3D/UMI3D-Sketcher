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
        get => _label;
        set
        {
            _label = value;
            if (labelElement != null)
                labelElement.text = value;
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
    public T Value { get => currentChoice; private set => currentChoice = value; }
    public string ValueLabel
    {
        get
        {
            if (choiceLabels != null && choiceLabels.ContainsKey(currentChoice))
                return choiceLabels[currentChoice];
            return null;
        }
    }

    /// <summary>
    /// Struture to link choices and their labels.
    /// </summary>
    private readonly Dictionary<T, string> choiceLabels = new Dictionary<T, string>();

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
        root = openBtn.parent;

        openMenuBtn = openBtn;
        currentChoiceLabel = choiceLabel;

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
        root = elt;

        labelElement = elt.Q<Label>("customDropdownLabel");
        Label = label;

        openMenuBtn = elt.Q<Button>("customDropdownOpenBtn");
        currentChoiceLabel = elt.Q<Label>("dropdownLabel");

        this.updateChoiceCallback = updateChoiceCallback;

        InitDropdown(hasADefaultNullValue);
    }

    /// <summary>
    /// Inits UI.
    /// </summary>
    /// <param name="hasADefaultNullValue"></param>
    private void InitDropdown(bool hasADefaultNullValue)
    {
        dropdownChoices = new ScrollView
        {
            name = Label + "-dropdown-choices"
        };
        dropdownChoices.AddToClassList("dropdownMenu");
        dropdownChoices.RegisterCallback<GeometryChangedEvent>(SetChoicesXPosition);

        dropDownChoicesContainer = new VisualElement
        {
            name = Label + "-dropdown-choices-container"
        };
        dropDownChoicesContainer.style.position = Position.Absolute;
        dropDownChoicesContainer.style.flexGrow = 1;
        dropDownChoicesContainer.style.width = new StyleLength(new Length(100, LengthUnit.Percent));
        dropDownChoicesContainer.style.height = new StyleLength(new Length(100, LengthUnit.Percent));
        dropDownChoicesContainer.Add(dropdownChoices);
        dropDownChoicesContainer.RegisterCallback<MouseDownEvent>(e =>
        {
            if (e.clickCount == 1)
                CloseDropDown();
        });

        openMenuBtn.clickable.clicked += () =>
        {
            if (isOpen)
            {
                CloseDropDown();
            }
            else
            {
                DisplayChoices();
            }
        };

        currentChoiceLabel.RegisterCallback<MouseDownEvent>(e =>
        {
            if (e.button != 0)
                return;

            if (isLabelClicked)
                return;
            else
                isLabelClicked = true;

            if (isOpen)
            {
                CloseDropDown();
            }
            else
            {
                DisplayChoices();
            }
        });
        currentChoiceLabel.RegisterCallback<MouseUpEvent>(e => isLabelClicked = false);

        if (typeof(T).IsEnum)
        {
            AddEnumChoices();
        }

        this.hasADefaultNullValue = hasADefaultNullValue;
        if (hasADefaultNullValue)
        {
            currentChoice = default;
            currentChoiceLabel.text = "---";
        }
    }

    /// <summary>
    /// Hides the different choices.
    /// </summary>
    public void CloseDropDown()
    {
        if (currentChoice != null)
        {
            if (choiceLabels.ContainsKey(currentChoice))
            {
                currentChoiceLabel.text = choiceLabels[currentChoice];
            }
            else
            {
                currentChoiceLabel.text = "---";
            }
        }
        else
            currentChoiceLabel.text = "---";

        dropDownChoicesContainer.RemoveFromHierarchy();
        isOpen = false;
        isLabelClicked = false;
    }

    /// <summary>
    /// Opens the dropdown menu to show the different choices.
    /// </summary>
    private void DisplayChoices()
    {
        if (updateChoiceCallback != null)
            updateChoiceCallback.Invoke();

        isOpen = true;
        currentChoiceLabel.text = "";

        UIManager.Instance.document.rootVisualElement.Q<VisualElement>("root").Add(dropDownChoicesContainer);
        dropDownChoicesContainer.BringToFront();
        dropdownChoices.style.display = DisplayStyle.Flex;

        SetChoicesYPosition();
        dropdownChoices.style.minWidth = currentChoiceLabel.layout.width;
        dropdownChoices.style.width = StyleKeyword.Auto;
    }


    /// <summary>
    /// Sets the position of the choice menu along y axis.
    /// </summary>
    private void SetChoicesYPosition()
    {
        dropdownChoices.style.left = currentChoiceLabel.worldBound.x;

        //1. Check if the menu should be displayed under or above the currentChoiceLabel, depending on the screen space available
        float top = currentChoiceLabel.worldBound.y + currentChoiceLabel.worldBound.height;
        dropdownChoices.style.top = top;

        float availableBottomHeight = Screen.height - top - 10;

        //1.1 Display the menu under the current choice label.
        if (availableBottomHeight > currentChoiceLabel.layout.height * 2)
        {
            dropdownChoices.style.borderBottomWidth = 2;
            dropdownChoices.style.borderTopWidth = 0;
            //2.1.1 Check if there is enough space or not to display all choices without a slider to navigate
            if (availableBottomHeight < currentChoiceLabel.layout.height * nbChoicesAvailable)
            {
                dropdownChoices.style.maxHeight = availableBottomHeight;
            }
            else
            {
                dropdownChoices.style.maxHeight = StyleKeyword.None;
            }
        }
        //1.2 Display the menu above the current choice label.
        else
        {
            dropdownChoices.style.borderBottomWidth = 0;
            dropdownChoices.style.borderTopWidth = 2;

            //1.2.1 Check if there is enough space or not to display all choices without a slider to navigate
            float availableTopHeight = top;
            if (availableTopHeight < currentChoiceLabel.layout.height * nbChoicesAvailable)
            {
                dropdownChoices.style.maxHeight = availableTopHeight;
                dropdownChoices.style.top = currentChoiceLabel.worldBound.y - currentChoiceLabel.worldBound.height;
            }
            else
            {
                dropdownChoices.style.maxHeight = StyleKeyword.None;
                dropdownChoices.style.top = currentChoiceLabel.worldBound.y - currentChoiceLabel.worldBound.height * nbChoicesAvailable;
            }
        }
    }

    /// <summary>
    /// Sets the position of the choice menu along x axis.
    /// </summary>
    private void SetChoicesXPosition(GeometryChangedEvent e)
    {
        float availableRightSpace = Screen.width - currentChoiceLabel.worldBound.x;

        if (dropdownChoices.layout.width > availableRightSpace)
        {
            dropdownChoices.style.left = currentChoiceLabel.worldBound.x + currentChoiceLabel.worldBound.width - dropdownChoices.layout.width;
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
                currentChoice = type;
                currentChoiceLabel.text = currentChoice.ToString();
            }
            nbChoicesAvailable++;
            var btn = new Button { text = type.ToString(), style = { height = 18 } };
            choiceLabels.Add(type, type.ToString());
            btn.userData = type;

            btn.clickable.clicked += () =>
            {
                currentChoiceLabel.text = btn.userData.ToString();
                if (!((T)btn.userData).Equals(currentChoice))
                {
                    currentChoice = (T)btn.userData;
                    OnValueChanged?.Invoke(currentChoice);
                }
                CloseDropDown();
            };

            dropdownChoices.Add(btn);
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

        if (choiceLabels.ContainsKey(choice))
        {
            Debug.LogError($"This choice was already added {choice}  ignored.");
            return;
        }

        if (nbChoicesAvailable == 0 && !hasADefaultNullValue)
        {
            currentChoice = choice;
            currentChoiceLabel.text = choiceName;
        }

        nbChoicesAvailable++;
        var btn = new Button { text = choiceName };
        btn.userData = choice;

        btn.clickable.clicked += () =>
        {
            if (!((T)btn.userData).Equals(currentChoice))
            {
                currentChoice = (T)btn.userData;
                OnValueChanged?.Invoke(currentChoice);
            }

            currentChoiceLabel.text = choiceName;

            CloseDropDown();
        };

        dropdownChoices.Add(btn);
        choiceLabels.Add(choice, choiceName);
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

            if (choiceLabels.ContainsKey(choices[i]))
            {
                Debug.LogError($"This choice was already added {choices[i]}  ignored.");
                return;
            }

            if (nbChoicesAvailable == 0 && !hasADefaultNullValue)
            {
                currentChoice = choices[i];
                currentChoiceLabel.text = currentChoice.ToString();
            }
            nbChoicesAvailable++;
            var btn = new Button { text = choices[i].ToString() };
            btn.userData = choices[i];

            btn.clickable.clicked += () =>
            {
                if (!((T)btn.userData).Equals(currentChoice))
                {
                    currentChoice = (T)btn.userData;
                    OnValueChanged?.Invoke(currentChoice);
                }
                currentChoiceLabel.text = btn.userData.ToString();

                CloseDropDown();
            };

            dropdownChoices.Add(btn);
            choiceLabels.Add(choices[i], choices[i].ToString());
        }
    }

    /// <summary>
    /// Clear all choices.
    /// <param name="resetCurrentChoice">If false, keeps current choice value</param>
    /// </summary>
    public void ClearChoices(bool resetCurrentChoice = true)
    {
        nbChoicesAvailable = 0;
        choiceLabels.Clear();
        if (resetCurrentChoice)
            currentChoice = default(T);
        dropdownChoices.Clear();
    }


    /// <summary>
    /// Sets the input value. value must be contained in the different choices.
    /// </summary>
    /// <param name="value"></param>
    /// <param name="notifyValueChanged">raise OnValueChanged ?</param>
    public void SetValue(T value, bool notifyValueChanged = false)
    {
        if (choiceLabels.ContainsKey(value))
        {
            if (!value.Equals(currentChoice))
            {
                currentChoice = value;
                currentChoiceLabel.text = choiceLabels[value];
            }
            if (notifyValueChanged)
                OnValueChanged?.Invoke(currentChoice);
        } else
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
        currentChoice = default;
        currentChoiceLabel.text = "---";
    }

    public void SetDisabledForMultiSelection()
    {
        root.AddToClassList("disabledForMultiSelection");

        openMenuBtn.pickingMode = PickingMode.Ignore;
        currentChoiceLabel.pickingMode = PickingMode.Ignore;
    }

    #endregion
}
