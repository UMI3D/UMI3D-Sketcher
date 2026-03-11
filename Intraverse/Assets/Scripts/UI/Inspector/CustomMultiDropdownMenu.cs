using DigitalTwinMaker.UI;
using inetum.unityUtils;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;

public class CustomMultiDropdownMenu<T> where T : IComparable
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
    private List<T> currentChoices = default;

    /// <summary>
    /// Current value.
    /// </summary>
    public List<T> Value { get => currentChoices; private set => currentChoices = value; }
    public string ValueLabel
    {
        get
        {
            if (currentChoices == null || currentChoices.Count == 0)
                return "None";
            if (currentChoices.Count > 1)
            {
                if (currentChoices.Count == nbChoicesAvailable)
                    return "All";
                return $"Mixed [{currentChoices.Count}]";
            }
            if (choiceLabels != null && choiceLabels.ContainsKey(currentChoices[0]))
                return choiceLabels[currentChoices[0]].Item1;
            return null;
        }
    }

    /// <summary>
    /// Struture to link choices and their labels.
    /// </summary>
    private readonly Dictionary<T, (string, Button)> choiceLabels = new Dictionary<T, (string, Button)>();

    private readonly VisualElement root;

    private readonly Button openMenuBtn;
    private ScrollView dropdownChoices;
    private VisualElement dropDownChoicesContainer;
    private readonly Label currentChoicesLabel;
    public VisualElement uiElement;

    /// <summary>
    /// Sttaus of the dropdown menu.
    /// </summary>
    private bool isOpen = false;

    /// <summary>
    /// //To prevent OnMouseDownEvent to be fired twice...
    /// </summary>
    private bool isLabelClicked = false;


    public delegate void OnValueChangedDelegate(List<T> value);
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
    public CustomMultiDropdownMenu(Label choiceLabel, Button openBtn, Action updateChoiceCallback = null)
    {
        root = openBtn.parent;

        openMenuBtn = openBtn;
        currentChoicesLabel = choiceLabel;

        this.updateChoiceCallback = updateChoiceCallback;

        InitDropdown();
    }

    /// <summary>
    /// Uses this constructor if you use dropdownMenu.uxml
    /// </summary>
    /// <param name="label"></param>
    /// <param name="elt"></param>
    /// <param name="hasADefaultNullValue"></param>
    /// <param name="updateChoiceCallback">Defines a method which will updates automatically dropdown choices before opening choice menu</param>
    public CustomMultiDropdownMenu(string label, VisualElement elt, Action updateChoiceCallback = null)
    {
        Debug.Assert(elt != null, "CustomDropdownMenu initiated with null VisualElement");
        root = elt;

        labelElement = elt.Q<Label>("customDropdownLabel");
        Label = label;

        openMenuBtn = elt.Q<Button>("customDropdownOpenBtn");
        currentChoicesLabel = elt.Q<Label>("dropdownLabel");

        this.updateChoiceCallback = updateChoiceCallback;

        InitDropdown();
    }

    private enum DefaultOption { All, None }

    /// <summary>
    /// Inits UI.
    /// </summary>
    /// <param name="hasADefaultNullValue"></param>
    private void InitDropdown()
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

        currentChoicesLabel.RegisterCallback<MouseDownEvent>(e =>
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
        currentChoicesLabel.RegisterCallback<MouseUpEvent>(e => isLabelClicked = false);

        if (typeof(T).IsEnum)
        {
            AddEnumChoices();
        }

        currentChoices = new List<T>();
        currentChoicesLabel.text = ValueLabel;
    }

    /// <summary>
    /// Hides the different choices.
    /// </summary>
    public void CloseDropDown()
    {
        currentChoicesLabel.text = ValueLabel;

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
        currentChoicesLabel.text = "";

        UIManager.Instance.document.rootVisualElement.Q<VisualElement>("root").Add(dropDownChoicesContainer);
        dropDownChoicesContainer.BringToFront();
        dropdownChoices.style.display = DisplayStyle.Flex;

        SetChoicesYPosition();
        dropdownChoices.style.minWidth = currentChoicesLabel.layout.width;
        dropdownChoices.style.width = StyleKeyword.Auto;

        RefreshSelected();
    }


    /// <summary>
    /// Sets the position of the choice menu along y axis.
    /// </summary>
    private void SetChoicesYPosition()
    {
        dropdownChoices.style.left = currentChoicesLabel.worldBound.x;

        //1. Check if the menu should be displayed under or above the currentChoiceLabel, depending on the screen space available
        float top = currentChoicesLabel.worldBound.y + currentChoicesLabel.worldBound.height;
        dropdownChoices.style.top = top;

        float availableBottomHeight = Screen.height - top - 10;

        //1.1 Display the menu under the current choice label.
        if (availableBottomHeight > currentChoicesLabel.layout.height * 2)
        {
            dropdownChoices.style.borderBottomWidth = 2;
            dropdownChoices.style.borderTopWidth = 0;
            //2.1.1 Check if there is enough space or not to display all choices without a slider to navigate
            if (availableBottomHeight < currentChoicesLabel.layout.height * nbChoicesAvailable)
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
            if (availableTopHeight < currentChoicesLabel.layout.height * nbChoicesAvailable)
            {
                dropdownChoices.style.maxHeight = availableTopHeight;
                dropdownChoices.style.top = currentChoicesLabel.worldBound.y - currentChoicesLabel.worldBound.height;
            }
            else
            {
                dropdownChoices.style.maxHeight = StyleKeyword.None;
                dropdownChoices.style.top = currentChoicesLabel.worldBound.y - currentChoicesLabel.worldBound.height * nbChoicesAvailable;
            }
        }
    }

    /// <summary>
    /// Sets the position of the choice menu along x axis.
    /// </summary>
    private void SetChoicesXPosition(GeometryChangedEvent e)
    {
        float availableRightSpace = Screen.width - currentChoicesLabel.worldBound.x;

        if (dropdownChoices.layout.width > availableRightSpace)
        {
            dropdownChoices.style.left = currentChoicesLabel.worldBound.x + currentChoicesLabel.worldBound.width - dropdownChoices.layout.width;
        }
    }

    private List<Button> defaultButtonOption;
    private void AddDefaultChoices()
    {
        if (defaultButtonOption == null)
        {
            defaultButtonOption = new List<Button>();
            foreach (DefaultOption type in System.Enum.GetValues(typeof(DefaultOption)))
            {
                defaultButtonOption.Add(CreateButton(type.ToString(), type));
            }
        }
        defaultButtonOption.ForEach(b => dropdownChoices.Add(b));

    }

    /// <summary>
    /// Sets the different choices of the input if T is an enum.
    /// </summary>
    private void AddEnumChoices()
    {
        currentChoices = new List<T>();
        currentChoicesLabel.text = ValueLabel;

        foreach (T type in System.Enum.GetValues(typeof(T)))
        {
            AddChoice(type.ToString(), type);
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

        if (currentChoices == null)
        {
            currentChoices = new List<T>();
            currentChoicesLabel.text = ValueLabel;
        }
        if (dropdownChoices.childCount == 0)
        {
            AddDefaultChoices();
        }

        nbChoicesAvailable++;
        Button btn = CreateButton(choiceName, choice);

        dropdownChoices.Add(btn);
        choiceLabels.Add(choice, (choiceName, btn));
    }

    private Button CreateButton(string choiceName, object choice)
    {
        var btn = new Button { text = choiceName };
        btn.userData = choice;

        btn.clickable.clicked += () =>
        {
            if (btn.userData is T t)
            {
                if (currentChoices.Contains(t))
                {
                    currentChoices.Remove(t);
                    btn.RemoveFromClassList("dropdownItemSelected");
                }
                else
                {
                    currentChoices.Add(t);
                    btn.AddToClassList("dropdownItemSelected");
                }
            }
            else if (btn.userData is DefaultOption option)
            {
                switch (option)
                {
                    case DefaultOption.All:
                        currentChoices.Clear();
                        currentChoices.AddRange(choiceLabels.Keys);
                        break;
                    case DefaultOption.None:
                        currentChoices.Clear();

                        break;
                    default:
                        throw new Exception("Unknown default option");
                }
            }
            RefreshSelected();
            currentChoicesLabel.text = ValueLabel;
            OnValueChanged?.Invoke(currentChoices);
            //CloseDropDown();
        };
        return btn;
    }

    private void RefreshSelected()
    {
        if (currentChoices == null || currentChoices.Count == 0)
        {
            choiceLabels.Values.Select(c => c.Item2).ForEach(btn => btn.RemoveFromClassList("dropdownItemSelected"));
            return;
        }

        if (currentChoices.Count == nbChoicesAvailable)
        {
            choiceLabels.Values.Select(c => c.Item2).ForEach(btn => btn.AddToClassList("dropdownItemSelected"));
            return;
        }
        foreach (KeyValuePair<T, (string, Button)> k in choiceLabels)
        {
            if (currentChoices.Contains(k.Key))
                k.Value.Item2.AddToClassList("dropdownItemSelected");
            else
                k.Value.Item2.RemoveFromClassList("dropdownItemSelected");
        }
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

        if (currentChoices == null)
        {
            currentChoices = new List<T>();
            currentChoicesLabel.text = ValueLabel;
        }

        for (int i = 0; i < choices.Length; i++)
        {
            AddChoice(choices[i].ToString(), choices[i]);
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
        {
            currentChoices = new List<T>();
            currentChoicesLabel.text = ValueLabel;
        }
        dropdownChoices.Clear();
    }


    /// <summary>
    /// Sets the input value. value must be contained in the different choices.
    /// </summary>
    /// <param name="value"></param>
    /// <param name="notifyValueChanged">raise OnValueChanged ?</param>
    public void SetValue(List<T> value, bool notifyValueChanged = false)
    {
        if (value != null && !TwoListEqual(value, currentChoices))
        {

            currentChoices = value;
            currentChoicesLabel.text = ValueLabel;

            if (notifyValueChanged)
                OnValueChanged?.Invoke(currentChoices);
        }
    }

    /// <summary>
    /// Sets the input value from different values. If all vales are not the same "---" will be displayed within the current choice label.
    /// </summary>
    /// <param name="values"></param>
    public void SetValues(List<List<T>> values)
    {
        if (values == null || values.Count == 0)
        {
            SetNullValue();
            return;
        }

        List<T> firstValue = values[0];

        for (int i = 1; i < values.Count; i++)
        {
            if (!TwoListEqual(values[i], firstValue))
            {
                SetNullValue();
                return;
            }
        }
        SetValue(firstValue);
    }

    private bool TwoListEqual(List<T> A, List<T> B)
    {
        if (A == B)
            return true;
        if (A == null || B == null || A.Count != B.Count)
            return false;
        return A.Zip(B, (a, b) => a.Equals(b)).Any(b => !b);
    }



    /// <summary>
    /// Sets a null value. "---" will be displayed within the current choice label.
    /// </summary>
    public void SetNullValue()
    {
        currentChoices = default;
        currentChoicesLabel.text = "---";
    }

    public void SetDisabledForMultiSelection()
    {
        root.AddToClassList("disabledForMultiSelection");

        openMenuBtn.pickingMode = PickingMode.Ignore;
        currentChoicesLabel.pickingMode = PickingMode.Ignore;
    }

    #endregion
}
