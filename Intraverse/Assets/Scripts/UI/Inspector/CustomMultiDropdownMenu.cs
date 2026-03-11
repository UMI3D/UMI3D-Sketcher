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
    private List<T> currentChoices = default;

    /// <summary>
    /// Current value.
    /// </summary>
    public List<T> Value { get => this.currentChoices; private set => this.currentChoices = value; }
    public string ValueLabel
    {
        get
        {
            if (this.currentChoices == null || this.currentChoices.Count == 0)
                return "None";
            if (this.currentChoices.Count > 1)
            {
                if (this.currentChoices.Count == this.nbChoicesAvailable)
                    return "All";
                return $"Mixed [{this.currentChoices.Count}]";
            }

            if (this.choiceLabels != null && this.choiceLabels.ContainsKey(this.currentChoices[0]))
                return this.choiceLabels[this.currentChoices[0]].Item1;
            return null;
        }
    }

    /// <summary>
    /// Struture to link choices and their labels.
    /// </summary>
    private readonly Dictionary<T, (string, Button)> choiceLabels = new();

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
        this.root = openBtn.parent;

        this.openMenuBtn = openBtn;
        this.currentChoicesLabel = choiceLabel;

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
        this.root = elt;

        this.labelElement = elt.Q<Label>("customDropdownLabel");
        this.Label = label;

        this.openMenuBtn = elt.Q<Button>("customDropdownOpenBtn");
        this.currentChoicesLabel = elt.Q<Label>("dropdownLabel");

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

        this.currentChoicesLabel.RegisterCallback<MouseDownEvent>(e =>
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
        this.currentChoicesLabel.RegisterCallback<MouseUpEvent>(e => this.isLabelClicked = false);

        if (typeof(T).IsEnum)
        {
            AddEnumChoices();
        }

        this.currentChoices = new List<T>();
        this.currentChoicesLabel.text = this.ValueLabel;
    }

    /// <summary>
    /// Hides the different choices.
    /// </summary>
    public void CloseDropDown()
    {
        this.currentChoicesLabel.text = this.ValueLabel;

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
        this.currentChoicesLabel.text = "";

        UIManager.Instance.document.rootVisualElement.Q<VisualElement>("root").Add(this.dropDownChoicesContainer);
        this.dropDownChoicesContainer.BringToFront();
        this.dropdownChoices.style.display = DisplayStyle.Flex;

        SetChoicesYPosition();
        this.dropdownChoices.style.minWidth = this.currentChoicesLabel.layout.width;
        this.dropdownChoices.style.width = StyleKeyword.Auto;

        RefreshSelected();
    }

    /// <summary>
    /// Sets the position of the choice menu along y axis.
    /// </summary>
    private void SetChoicesYPosition()
    {
        this.dropdownChoices.style.left = this.currentChoicesLabel.worldBound.x;

        //1. Check if the menu should be displayed under or above the currentChoiceLabel, depending on the screen space available
        float top = this.currentChoicesLabel.worldBound.y + this.currentChoicesLabel.worldBound.height;
        this.dropdownChoices.style.top = top;

        float availableBottomHeight = Screen.height - top - 10;

        //1.1 Display the menu under the current choice label.
        if (availableBottomHeight > this.currentChoicesLabel.layout.height * 2)
        {
            this.dropdownChoices.style.borderBottomWidth = 2;
            this.dropdownChoices.style.borderTopWidth = 0;
            //2.1.1 Check if there is enough space or not to display all choices without a slider to navigate
            if (availableBottomHeight < this.currentChoicesLabel.layout.height * this.nbChoicesAvailable)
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
            if (availableTopHeight < this.currentChoicesLabel.layout.height * this.nbChoicesAvailable)
            {
                this.dropdownChoices.style.maxHeight = availableTopHeight;
                this.dropdownChoices.style.top = this.currentChoicesLabel.worldBound.y - this.currentChoicesLabel.worldBound.height;
            }
            else
            {
                this.dropdownChoices.style.maxHeight = StyleKeyword.None;
                this.dropdownChoices.style.top = this.currentChoicesLabel.worldBound.y - this.currentChoicesLabel.worldBound.height * this.nbChoicesAvailable;
            }
        }
    }

    /// <summary>
    /// Sets the position of the choice menu along x axis.
    /// </summary>
    private void SetChoicesXPosition(GeometryChangedEvent e)
    {
        float availableRightSpace = Screen.width - this.currentChoicesLabel.worldBound.x;

        if (this.dropdownChoices.layout.width > availableRightSpace)
        {
            this.dropdownChoices.style.left = this.currentChoicesLabel.worldBound.x + this.currentChoicesLabel.worldBound.width - this.dropdownChoices.layout.width;
        }
    }

    private List<Button> defaultButtonOption;
    private void AddDefaultChoices()
    {
        if (this.defaultButtonOption == null)
        {
            this.defaultButtonOption = new List<Button>();
            foreach (DefaultOption type in System.Enum.GetValues(typeof(DefaultOption)))
            {
                this.defaultButtonOption.Add(CreateButton(type.ToString(), type));
            }
        }

        this.defaultButtonOption.ForEach(b => this.dropdownChoices.Add(b));

    }

    /// <summary>
    /// Sets the different choices of the input if T is an enum.
    /// </summary>
    private void AddEnumChoices()
    {
        this.currentChoices = new List<T>();
        this.currentChoicesLabel.text = this.ValueLabel;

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

        if (this.currentChoices == null)
        {
            this.currentChoices = new List<T>();
            this.currentChoicesLabel.text = this.ValueLabel;
        }

        if (this.dropdownChoices.childCount == 0)
        {
            AddDefaultChoices();
        }

        this.nbChoicesAvailable++;
        Button btn = CreateButton(choiceName, choice);

        this.dropdownChoices.Add(btn);
        this.choiceLabels.Add(choice, (choiceName, btn));
    }

    private Button CreateButton(string choiceName, object choice)
    {
        var btn = new Button { text = choiceName };
        btn.userData = choice;

        btn.clickable.clicked += () =>
        {
            if (btn.userData is T t)
            {
                if (this.currentChoices.Contains(t))
                {
                    this.currentChoices.Remove(t);
                    btn.RemoveFromClassList("dropdownItemSelected");
                }
                else
                {
                    this.currentChoices.Add(t);
                    btn.AddToClassList("dropdownItemSelected");
                }
            }
            else if (btn.userData is DefaultOption option)
            {
                switch (option)
                {
                    case DefaultOption.All:
                        this.currentChoices.Clear();
                        this.currentChoices.AddRange(this.choiceLabels.Keys);
                        break;
                    case DefaultOption.None:
                        this.currentChoices.Clear();

                        break;
                    default:
                        throw new Exception("Unknown default option");
                }
            }

            RefreshSelected();
            this.currentChoicesLabel.text = this.ValueLabel;
            OnValueChanged?.Invoke(this.currentChoices);
            //CloseDropDown();
        };
        return btn;
    }

    private void RefreshSelected()
    {
        if (this.currentChoices == null || this.currentChoices.Count == 0)
        {
            this.choiceLabels.Values.Select(c => c.Item2).ForEach(btn => btn.RemoveFromClassList("dropdownItemSelected"));
            return;
        }

        if (this.currentChoices.Count == this.nbChoicesAvailable)
        {
            this.choiceLabels.Values.Select(c => c.Item2).ForEach(btn => btn.AddToClassList("dropdownItemSelected"));
            return;
        }

        foreach (KeyValuePair<T, (string, Button)> k in this.choiceLabels)
        {
            if (this.currentChoices.Contains(k.Key))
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

        if (this.currentChoices == null)
        {
            this.currentChoices = new List<T>();
            this.currentChoicesLabel.text = this.ValueLabel;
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
        this.nbChoicesAvailable = 0;
        this.choiceLabels.Clear();
        if (resetCurrentChoice)
        {
            this.currentChoices = new List<T>();
            this.currentChoicesLabel.text = this.ValueLabel;
        }

        this.dropdownChoices.Clear();
    }

    /// <summary>
    /// Sets the input value. value must be contained in the different choices.
    /// </summary>
    /// <param name="value"></param>
    /// <param name="notifyValueChanged">raise OnValueChanged ?</param>
    public void SetValue(List<T> value, bool notifyValueChanged = false)
    {
        if (value != null && !TwoListEqual(value, this.currentChoices))
        {

            this.currentChoices = value;
            this.currentChoicesLabel.text = this.ValueLabel;

            if (notifyValueChanged)
                OnValueChanged?.Invoke(this.currentChoices);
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
        this.currentChoices = default;
        this.currentChoicesLabel.text = "---";
    }

    public void SetDisabledForMultiSelection()
    {
        this.root.AddToClassList("disabledForMultiSelection");

        this.openMenuBtn.pickingMode = PickingMode.Ignore;
        this.currentChoicesLabel.pickingMode = PickingMode.Ignore;
    }

    #endregion
}
