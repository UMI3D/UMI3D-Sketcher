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
                (bool isValid1, float firstValue) = InputValidator.ValidateFloat(firstValueToCompareTo.value);
                if (!isValid1)
                {
                    firstValueToCompareTo.value = 0.ToString();
                    firstValue = 0;
                }
                (bool isValid2, float secondValue) = InputValidator.ValidateFloat(secondValueToCompareTo.value);
                if (!isValid2)
                {
                    secondValueToCompareTo.value = 0.ToString();
                    secondValue = 0;
                }

                return (firstValue, firstComparatorField.Value, secondValue, secondComparatorField.Value);
            }
            set
            {
                firstValueToCompareTo.value = value.firstVal.ToString();
                secondValueToCompareTo.value = value.secondVal.ToString();
                firstComparatorField.Value = value.firstComparator;
                secondComparatorField.Value = value.secondComparator;
            }
        }

        #endregion

        #region Methods

        public void SetValueComparedLabel(string label)
        {
            valueComparedTest.text = label;
        }

        public IotTestValueField(VisualElement root)
        {
            firstValueToCompareTo = root.Q<TextField>("firstValueToCompareTo");
            firstValueToCompareTo.RegisterCallback<FocusOutEvent>(e =>
            {
                if (firstComparatorField.Value != IOTTestComparator.None)
                {
                    (bool isValid, float value) = InputValidator.ValidateFloat(firstValueToCompareTo.value);
                    if (isValid)
                    {
                        firstValueToCompareTo.value = value.ToString();
                        OnValueChanged?.Invoke(Value.firstVal, Value.firstComparator, Value.secondVal, Value.secondComparator);
                    }
                }
            });

            secondValueToCompareTo = root.Q<TextField>("secondValueToCompareTo");
            secondValueToCompareTo.RegisterCallback<FocusOutEvent>(e =>
            {
                if (secondComparatorField.Value != IOTTestComparator.None)
                {
                    (bool isValid, float value) = InputValidator.ValidateFloat(secondValueToCompareTo.value);
                    if (isValid)
                    {
                        secondValueToCompareTo.value = value.ToString();
                        OnValueChanged?.Invoke(Value.firstVal, Value.firstComparator, Value.secondVal, Value.secondComparator);
                    }
                }
            });

            firstComparatorField = new MathComparatorField(root.Q<VisualElement>("firstComparatorField"));
            firstComparatorField.OnValueChanged += (c) =>
            {
                if (c == IOTTestComparator.None)
                {
                    DisableTextField(firstValueToCompareTo);
                }
                else
                {
                    EnableTextField(firstValueToCompareTo);
                }
                OnValueChanged?.Invoke(Value.firstVal, Value.firstComparator, Value.secondVal, Value.secondComparator);
            };

            secondComparatorField = new MathComparatorField(root.Q<VisualElement>("secondComparatorField"));
            secondComparatorField.OnValueChanged += (c) =>
            {
                if (c == IOTTestComparator.None)
                {
                    DisableTextField(secondValueToCompareTo);
                }
                else
                {
                    EnableTextField(secondValueToCompareTo);
                }
                OnValueChanged?.Invoke(Value.firstVal, Value.firstComparator, Value.secondVal, Value.secondComparator);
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
            get => val;
            set
            {
                if (val != value)
                {
                    SetValueWithoutNotify(value);
                    OnValueChanged?.Invoke(val);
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
            selectionMenu = element.Q<VisualElement>("selectionMenu");
            selectionMenuContainer = element.Q<VisualElement>("selectionMenuContainer");

            selectionMenuContainer.RegisterCallback<MouseDownEvent>(e =>
            {
                if (e.clickCount == 1 && e.button == 0)
                    HideSelectionMenu();
            });

            selectionMenuContainer.style.display = DisplayStyle.None;

            changeComparatorButton = element.Q<Button>("changeComparatorButton");
            changeComparatorButton.clickable.clicked += () =>
            {
                UIManager.Instance.document.rootVisualElement.Add(selectionMenuContainer);
                selectionMenu.style.top = changeComparatorButton.worldBound.y;
                selectionMenu.style.left = changeComparatorButton.worldBound.x;
                selectionMenuContainer.style.display = DisplayStyle.Flex;
            };

            Button equalBtn = element.Q<Button>("equalBtn");
            equalBtn.clickable.clicked += () =>
            {
                HideSelectionMenu();
                Value = IOTTestComparator.Equal;
            };

            Button differentBtn = element.Q<Button>("differentBtn");
            differentBtn.clickable.clicked += () =>
            {
                HideSelectionMenu();
                Value = IOTTestComparator.Different;
            };

            Button greaterBtn = element.Q<Button>("greaterBtn");
            greaterBtn.clickable.clicked += () =>
            {
                HideSelectionMenu();
                Value = IOTTestComparator.Greater;
            };

            Button greaterOrEqualBtn = element.Q<Button>("greaterOrEqualBtn");
            greaterOrEqualBtn.clickable.clicked += () =>
            {
                HideSelectionMenu();
                Value = IOTTestComparator.GreaterOrEqual;
            };

            Button lessBtn = element.Q<Button>("lessBtn");
            lessBtn.clickable.clicked += () =>
            {
                HideSelectionMenu();
                Value = IOTTestComparator.Less;
            };

            Button lessOrEqualBtn = element.Q<Button>("lessOrEqualBtn");
            lessOrEqualBtn.clickable.clicked += () =>
            {
                HideSelectionMenu();
                Value = IOTTestComparator.LessOrEqual;
            };

            Button noneBtn = element.Q<Button>("noneBtn");
            noneBtn.clickable.clicked += () =>
            {
                HideSelectionMenu();
                Value = IOTTestComparator.None;
            };

            Value = IOTTestComparator.None;
        }

        public void SetValueWithoutNotify(IOTTestComparator comparator)
        {
            val = comparator;
            ValueChanged();
        }

        private void HideSelectionMenu()
        {
            selectionMenuContainer.style.display = DisplayStyle.None;
            changeComparatorButton.Add(selectionMenuContainer);
        }

        private void ValueChanged()
        {
            switch (Value)
            {
                case IOTTestComparator.Equal:
                    changeComparatorButton.text = "\u003D".ToString();
                    break;
                case IOTTestComparator.Greater:
                    changeComparatorButton.text = "\u003E".ToString();
                    break;
                case IOTTestComparator.Less:
                    changeComparatorButton.text = "\u003C".ToString();
                    break;
                case IOTTestComparator.GreaterOrEqual:
                    changeComparatorButton.text = "\u2265".ToString();
                    break;
                case IOTTestComparator.LessOrEqual:
                    changeComparatorButton.text = "\u2264".ToString();
                    break;
                case IOTTestComparator.Different:
                    changeComparatorButton.text = "\u2260".ToString();
                    break;
                case IOTTestComparator.None:
                    changeComparatorButton.text = string.Empty;
                    break;
                default:
                    break;
            }
        }
    }
}