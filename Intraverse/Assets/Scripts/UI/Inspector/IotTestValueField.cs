using DigitalTwinMaker.UI;
using UnityEngine.UIElements;

namespace DigitalTwinMaker.Inspector
{
    public class IotTestValueField
    {
        #region Fields

        private readonly Label valueComparedTest;
        private readonly TextField firstValueToCompareTo;
        private readonly MathComparatorField firstComparatorField;
        private readonly TextField secondValueToCompareTo;
        private readonly MathComparatorField secondComparatorField;

        public delegate void OnValueChangedDelegate(float firstVal, IOTTestComparator firstComparator, float secondVal, IOTTestComparator secondComparator);
        public event OnValueChangedDelegate OnValueChanged;

        public (float firstVal, IOTTestComparator firstComparator, float secondVal, IOTTestComparator secondComparator) Value
        {
            get
            {
                (bool isValid1, float firstValue) = InputValidator.ValidateFloat(this.firstValueToCompareTo.value);
                if (!isValid1)
                {
                    this.firstValueToCompareTo.value = 0.ToString();
                    firstValue = 0;
                }

                (bool isValid2, float secondValue) = InputValidator.ValidateFloat(this.secondValueToCompareTo.value);
                if (!isValid2)
                {
                    this.secondValueToCompareTo.value = 0.ToString();
                    secondValue = 0;
                }

                return (firstValue, this.firstComparatorField.Value, secondValue, this.secondComparatorField.Value);
            }
            set
            {
                this.firstValueToCompareTo.value = value.firstVal.ToString();
                this.secondValueToCompareTo.value = value.secondVal.ToString();
                this.firstComparatorField.Value = value.firstComparator;
                this.secondComparatorField.Value = value.secondComparator;
            }
        }

        #endregion

        #region Methods

        public void SetValueComparedLabel(string label)
        {
            this.valueComparedTest.text = label;
        }

        public IotTestValueField(VisualElement root)
        {
            this.firstValueToCompareTo = root.Q<TextField>("firstValueToCompareTo");
            this.firstValueToCompareTo.RegisterCallback<FocusOutEvent>(e =>
            {
                if (this.firstComparatorField.Value != IOTTestComparator.None)
                {
                    (bool isValid, float value) = InputValidator.ValidateFloat(this.firstValueToCompareTo.value);
                    if (isValid)
                    {
                        this.firstValueToCompareTo.value = value.ToString();
                        OnValueChanged?.Invoke(this.Value.firstVal, this.Value.firstComparator, this.Value.secondVal, this.Value.secondComparator);
                    }
                }
            });

            this.secondValueToCompareTo = root.Q<TextField>("secondValueToCompareTo");
            this.secondValueToCompareTo.RegisterCallback<FocusOutEvent>(e =>
            {
                if (this.secondComparatorField.Value != IOTTestComparator.None)
                {
                    (bool isValid, float value) = InputValidator.ValidateFloat(this.secondValueToCompareTo.value);
                    if (isValid)
                    {
                        this.secondValueToCompareTo.value = value.ToString();
                        OnValueChanged?.Invoke(this.Value.firstVal, this.Value.firstComparator, this.Value.secondVal, this.Value.secondComparator);
                    }
                }
            });

            this.firstComparatorField = new MathComparatorField(root.Q<VisualElement>("firstComparatorField"));
            this.firstComparatorField.OnValueChanged += (c) =>
            {
                if (c == IOTTestComparator.None)
                {
                    DisableTextField(this.firstValueToCompareTo);
                }
                else
                {
                    EnableTextField(this.firstValueToCompareTo);
                }

                OnValueChanged?.Invoke(this.Value.firstVal, this.Value.firstComparator, this.Value.secondVal, this.Value.secondComparator);
            };

            this.secondComparatorField = new MathComparatorField(root.Q<VisualElement>("secondComparatorField"));
            this.secondComparatorField.OnValueChanged += (c) =>
            {
                if (c == IOTTestComparator.None)
                {
                    DisableTextField(this.secondValueToCompareTo);
                }
                else
                {
                    EnableTextField(this.secondValueToCompareTo);
                }

                OnValueChanged?.Invoke(this.Value.firstVal, this.Value.firstComparator, this.Value.secondVal, this.Value.secondComparator);
            };
        }

        private void DisableTextField(TextField field)
        {
            field.AddToClassList("operation-maker-disable-textfield");
            field.SetValueWithoutNotify(string.Empty);
            field.isReadOnly = true;
        }

        private void EnableTextField(TextField field)
        {
            field.RemoveFromClassList("operation-maker-disable-textfield");
            field.isReadOnly = false;
            if (string.IsNullOrEmpty(field.value))
                field.value = 0.ToString();
        }

        #endregion
    }

    public class MathComparatorField
    {
        private IOTTestComparator val;
        public IOTTestComparator Value
        {
            get => this.val;
            set
            {
                if (this.val != value)
                {
                    SetValueWithoutNotify(value);
                    OnValueChanged?.Invoke(this.val);
                }
            }
        }

        public delegate void OnValueChangedDelegate(IOTTestComparator comparator);
        public event OnValueChangedDelegate OnValueChanged;

        private readonly Button changeComparatorButton;
        private readonly VisualElement selectionMenu;
        private readonly VisualElement selectionMenuContainer;

        public MathComparatorField(VisualElement element)
        {
            this.selectionMenu = element.Q<VisualElement>("selectionMenu");
            this.selectionMenuContainer = element.Q<VisualElement>("selectionMenuContainer");

            this.selectionMenuContainer.RegisterCallback<MouseDownEvent>(e =>
            {
                if (e.clickCount == 1 && e.button == 0)
                    HideSelectionMenu();
            });

            this.selectionMenuContainer.style.display = DisplayStyle.None;

            this.changeComparatorButton = element.Q<Button>("changeComparatorButton");
            this.changeComparatorButton.clickable.clicked += () =>
            {
                UIManager.Instance.document.rootVisualElement.Add(this.selectionMenuContainer);
                this.selectionMenu.style.top = this.changeComparatorButton.worldBound.y;
                this.selectionMenu.style.left = this.changeComparatorButton.worldBound.x;
                this.selectionMenuContainer.style.display = DisplayStyle.Flex;
            };

            Button equalBtn = element.Q<Button>("equalBtn");
            equalBtn.clickable.clicked += () =>
            {
                HideSelectionMenu();
                this.Value = IOTTestComparator.Equal;
            };

            Button differentBtn = element.Q<Button>("differentBtn");
            differentBtn.clickable.clicked += () =>
            {
                HideSelectionMenu();
                this.Value = IOTTestComparator.Different;
            };

            Button greaterBtn = element.Q<Button>("greaterBtn");
            greaterBtn.clickable.clicked += () =>
            {
                HideSelectionMenu();
                this.Value = IOTTestComparator.Greater;
            };

            Button greaterOrEqualBtn = element.Q<Button>("greaterOrEqualBtn");
            greaterOrEqualBtn.clickable.clicked += () =>
            {
                HideSelectionMenu();
                this.Value = IOTTestComparator.GreaterOrEqual;
            };

            Button lessBtn = element.Q<Button>("lessBtn");
            lessBtn.clickable.clicked += () =>
            {
                HideSelectionMenu();
                this.Value = IOTTestComparator.Less;
            };

            Button lessOrEqualBtn = element.Q<Button>("lessOrEqualBtn");
            lessOrEqualBtn.clickable.clicked += () =>
            {
                HideSelectionMenu();
                this.Value = IOTTestComparator.LessOrEqual;
            };

            Button noneBtn = element.Q<Button>("noneBtn");
            noneBtn.clickable.clicked += () =>
            {
                HideSelectionMenu();
                this.Value = IOTTestComparator.None;
            };

            this.Value = IOTTestComparator.None;
        }

        public void SetValueWithoutNotify(IOTTestComparator comparator)
        {
            this.val = comparator;
            ValueChanged();
        }

        private void HideSelectionMenu()
        {
            this.selectionMenuContainer.style.display = DisplayStyle.None;
            this.changeComparatorButton.Add(this.selectionMenuContainer);
        }

        private void ValueChanged()
        {
            switch (this.Value)
            {
                case IOTTestComparator.Equal:
                    this.changeComparatorButton.text = "\u003D".ToString();
                    break;
                case IOTTestComparator.Greater:
                    this.changeComparatorButton.text = "\u003E".ToString();
                    break;
                case IOTTestComparator.Less:
                    this.changeComparatorButton.text = "\u003C".ToString();
                    break;
                case IOTTestComparator.GreaterOrEqual:
                    this.changeComparatorButton.text = "\u2265".ToString();
                    break;
                case IOTTestComparator.LessOrEqual:
                    this.changeComparatorButton.text = "\u2264".ToString();
                    break;
                case IOTTestComparator.Different:
                    this.changeComparatorButton.text = "\u2260".ToString();
                    break;
                case IOTTestComparator.None:
                    this.changeComparatorButton.text = string.Empty;
                    break;
                default:
                    break;
            }
        }
    }
}