#if UNITY_REFERENCES
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.UIElements;

namespace Intraverse.Common.GenericUIElement.CustomElement
{
    /// <summary>
    /// An object dropdown with a search field.
    /// </summary>
    public class GenericObjectDropdownField : VisualElement, IMultiValueField<object>, ILabelElement
    {
        private const string CURRENT_CHOICE_LABEL_CLASSNAME = "search-object-dropdown__current-choice-label";

        private const string POPUP_CONTAINER_CLASSNAME = "search-object-dropdown__popup-container";

        private const string POPUP_CLASSNAME = "search-object-dropdown__popup";

        private const string SEARCH_FIELD_CLASSNAME = "search-object-dropdown__search-field";

        private const string LISTVIEW_CLASSNAME = "search-object-dropdown__listview";

        private const string LISTVIEW_ITEM_CLASSNAME = "search-object-dropdown__listview__item";

        private const int MAX_LABEL_WIDTH = 250;

        private const int LIST_VIEW_FONT_SIZE_DEFAULT = 10;

        private const int LIST_VIEW_FONT_SIZE_MIN = 3;

        private const int LIST_VIEW_FONT_SIZE_MAX = 13;

        #region UI BUILDER

        public new class UxmlFactory : UxmlFactory<GenericObjectDropdownField, UxmlTraits> { }

        public new class UxmlTraits : VisualElement.UxmlTraits
        {
            UxmlStringAttributeDescription labelAttr =
                new()
                { name = "label-attribute", defaultValue = "Object" };

            public override void Init(VisualElement ve, IUxmlAttributes bag, CreationContext cc)
            {
                base.Init(ve, bag, cc);
                var ate = ve as GenericObjectDropdownField;

                ate.labelAttribute = this.labelAttr.GetValueFromBag(bag, cc);
            }
        }

        private string labelAttributeValue;

#pragma warning disable IDE1006 // Naming Styles : this naming style is required for UI Toolkit, waiting for Unity 6 for easiest way to create custom visual element :/
        public string labelAttribute
#pragma warning restore IDE1006 // Naming Styles
        {
            get => this.labelAttributeValue;

            set
            {
                this.labelAttributeValue = this.label.text = value;

                if (!string.IsNullOrWhiteSpace(value))
                    Insert(0, this.label);
            }
        }

        #endregion

        /// <summary>
        /// Event raised when a new value is set from <see cref="Value"/>.
        /// </summary>
        public event Action<object> OnValueChanged;

        /// <summary>
        /// Get and set current field value.
        /// </summary>
        public object Value
        {
            get => this.value;

            set
            {
                bool hasChanged = value != this.value;

                SetValueWithoutNotify(value);

                if (hasChanged)
                    this.OnValueChanged?.Invoke(this.value);
            }
        }

        public bool IsValueDefined { get; private set; }

        public VisualElement LabelElement => this.label;

        public string Label
        {
            get => this.label.text;
            set
            {
                this.label.text = value;

                if (string.IsNullOrEmpty(value))
                    this.label.RemoveFromHierarchy();
                else
                    Insert(0, this.label);
            }
        }

        #region Internal Fields

        private object value;

        private bool isValueInit = false;

        private Label label;
        private TextElement currentChoiceLabel;

        private VisualElement input, arrowButton;

        private VisualElement popup, popupContainer, root;
        private TextField searchField;
        private ListView listView;

        /// <summary>
        /// List of all labels associated to <see cref="choices"/>.
        /// </summary>
        private List<string> labels = new();

        /// <summary>
        /// List of all possible values.
        /// </summary>
        private List<object> choices = new();

        /// <summary>
        /// List of all possible values.
        /// </summary>
        public IReadOnlyList<object> Choices => this.choices;

        /// <summary>
        /// Current <see cref="choices"/> available in UI.
        /// </summary>
        private List<object> availableChoices = new();

        private AbstractDropDownUpdaterStrategy updater;

        private bool focus = false;

        private const int START_FRAME = 0;

        private int lastFrameUpdateWasAsked = START_FRAME;

        #endregion

        public GenericObjectDropdownField()
        {
            AddToClassList(InputFieldFactory.USS_CLASS_NAME);
            AddToClassList(BaseField<object>.ussClassName);
            AddToClassList(BasePopupField<object, object>.ussClassName);
            AddToClassList(PopupField<object>.ussClassName);

            this.label = new() { text = this.labelAttributeValue };
            this.label.AddToClassList(TextElement.ussClassName);
            this.label.AddToClassList(UnityEngine.UIElements.Label.ussClassName);
            this.label.AddToClassList(BaseField<object>.labelUssClassName);
            this.label.AddToClassList(BasePopupField<object, object>.labelUssClassName);
            this.label.AddToClassList(PopupField<object>.labelUssClassName);
            this.label.style.minWidth = 0;
            this.LabelElement.AddToClassList(InputFieldFactory.USS_LABEL_CLASS_NAME);

            this.input = new();
            this.input.AddToClassList(BaseField<object>.inputUssClassName);
            this.input.AddToClassList(BasePopupField<object, object>.inputUssClassName);
            this.input.AddToClassList(PopupField<object>.inputUssClassName);
            this.input.AddToClassList(InputFieldFactory.USS_INPUT_CLASS_NAME);
            this.input.RegisterCallback<MouseDownEvent>(OpenPopup);
            Add(this.input);

            this.currentChoiceLabel = new TextElement();
            this.currentChoiceLabel.AddToClassList(TextElement.ussClassName);
            this.currentChoiceLabel.AddToClassList(BasePopupField<object, object>.textUssClassName);
            this.currentChoiceLabel.AddToClassList(CURRENT_CHOICE_LABEL_CLASSNAME);
            this.input.Add(this.currentChoiceLabel);

            this.arrowButton = new();
            this.arrowButton.AddToClassList(BasePopupField<object, object>.arrowUssClassName);
            this.input.Add(this.arrowButton);

            this.popupContainer = new();
            this.popupContainer.AddToClassList(POPUP_CONTAINER_CLASSNAME);
            this.popupContainer.RegisterCallback<MouseDownEvent>(e =>
            {
                if (e.target == this.popupContainer)
                    ClosePopup();
            });

            this.popup = new();
            this.popup.AddToClassList(POPUP_CLASSNAME);
            this.popup.AddToClassList(ContextualMenuElement.MENU_CONTAINER_CLASSNAME);
            this.popupContainer.Add(this.popup);

            this.searchField = new() { selectAllOnFocus = true };
            this.searchField.AddToClassList(SEARCH_FIELD_CLASSNAME);
            this.searchField.RegisterValueChangedCallback((e => SearchAsync(e.newValue)));
            this.searchField.RegisterCallback<KeyDownEvent>(e =>
            {
                if (e.keyCode == KeyCode.Return && this.availableChoices.Count > 0)
                {
                    this.focus = true;
                    this.Value = this.availableChoices[0];
                    ClosePopup();
                }
            });
            this.popup.Add(this.searchField);

            this.listView = new() { focusable = false };
            this.listView.makeItem += MakeItem;
            this.listView.bindItem += BindItem;
            this.listView.itemsSource = this.availableChoices;
            this.listView.AddToClassList(LISTVIEW_CLASSNAME);
            this.popup.Add(this.listView);

            Invariant();
        }

        public GenericObjectDropdownField(AbstractDropDownUpdaterStrategy updater) : this()
        {
            this.AddToClassList("object-dropdown");

            this.updater = updater;

            if (!Application.isBatchMode)
            {
                this.RegisterCallback<AttachToPanelEvent>(e =>
                {
                    if (this.updater is not null)
                    {
                        updater.Register();
                        updater.OnChoicesChanged += UpdateChoices;
                        UpdateChoices();
                    }
                });

                this.RegisterCallback<DetachFromPanelEvent>(e =>
                {
                    if (this.updater is not null)
                    {
                        updater.Unregister();
                        updater.OnChoicesChanged -= UpdateChoices;
                    }
                });
            }

            UpdateChoices();
        }

        /// <summary>
        /// Set value without raised <see cref="OnValueChanged"/>.
        /// </summary>
        /// <param name="newValue"></param>
        public async void SetValueWithoutNotify(object newValue)
        {
            try // Update choice is called only at the end of the frame so we need to delay this
            {
                if (this.lastFrameUpdateWasAsked == Time.frameCount)
                    await Task.Yield();

                if (!this.choices.Contains(newValue))
                {
                    Debug.LogError($"{nameof(GenericObjectDropdownField)}.{nameof(SetValueWithoutNotify)} : impossible to set {newValue} as new value because is not an available choice.");
                }
                else
                {
                    this.IsValueDefined = true;
                    this.isValueInit = true;
                    this.value = newValue;
                    this.currentChoiceLabel.text = this.labels[this.choices.IndexOf(newValue)];
                }

                Invariant();
            }
            catch (Exception ex)
            {
                Debug.LogError($"{nameof(GenericObjectDropdownField)}.{nameof(SetValueWithoutNotify)} : impossible to set {newValue}");
                Debug.LogException(ex);
            }
        }

        public void SetValueWithoutNotify(IEnumerable<object> values)
        {
            if (values is null)
                throw new NullValuesException();

            int n = values.Count();
            object first = values.FirstOrDefault();

            if (n == 1 || !values.Any(v => !v?.Equals(first) ?? !(v == null && first == null)))
            {
                SetValueWithoutNotify(values.First());
            }
            else
            {
                this.IsValueDefined = false;
                this.currentChoiceLabel.text = IMultiValueField<object>.UNKNOWN_VALUE_TEXT_FIELD;
            }
        }

        /// <summary>
        /// Set all dropdown available choices.
        /// </summary>
        /// <param name="choices"></param>
        public void SetChoices(IEnumerable<(string label, object choice)> choices)
        {
            this.choices.Clear();
            this.labels.Clear();
            this.availableChoices.Clear();

            float maxLabelWith = 0;

            foreach ((string label, object choice) in choices)
            {
                float requiredWith = this.currentChoiceLabel.MeasureTextSize(label, MAX_LABEL_WIDTH, MeasureMode.AtMost, this.currentChoiceLabel.layout.height, MeasureMode.Exactly).x;
                if (!float.IsNaN(requiredWith) && requiredWith > maxLabelWith)
                {
                    maxLabelWith = requiredWith;
                }

                this.labels.Add(label);
                this.choices.Add(choice);
                this.availableChoices.Add(choice);
            }

            if (!this.choices.Contains(this.value) && this.isValueInit)
            {
                Debug.Log($"SearchObjectDropdownField.SetChoices reset field value because old value {this.value} no longer exist in new choices");
                SetValueWithoutNotify((object)null);
            }
            else if (this.isValueInit)
                SetValueWithoutNotify(this.value);

            if (maxLabelWith > 0)
                this.currentChoiceLabel.style.width = maxLabelWith;

            Invariant();
        }

        /// <summary>
        /// Make a new entry for <see cref="listView"/>.
        /// </summary>
        /// <returns></returns>
        private VisualElement MakeItem()
        {
            Button choiceLabel = new();

            choiceLabel.AddToClassList(ContextualMenuElement.MENU_ITEM_CLASSNAME);
            choiceLabel.AddToClassList(LISTVIEW_ITEM_CLASSNAME);
            choiceLabel.clickable.clicked += () =>
            {
                this.Value = choiceLabel.userData;
                ClosePopup();
            };

            return choiceLabel;
        }

        /// <summary>
        /// Bind data for <see cref="listView"/>
        /// </summary>
        /// <param name="item"></param>
        /// <param name="index"></param>
        private void BindItem(VisualElement item, int index)
        {
            object choice = this.availableChoices[index];
            item.userData = choice;

            (item as Button).text = this.labels[this.choices.IndexOf(choice)];

            float zoom = this.worldTransform.lossyScale.x;

            item.style.fontSize = Mathf.Clamp(zoom * LIST_VIEW_FONT_SIZE_DEFAULT, LIST_VIEW_FONT_SIZE_MIN, LIST_VIEW_FONT_SIZE_MAX);
        }

        /// <summary>
        /// Search all choices matching <paramref name="input"/>.
        /// </summary>
        /// <param name="input"></param>
        private async void SearchAsync(string input)
        {
            Invariant();

            this.availableChoices.Clear();

            input = input.ToLower().Trim();

            await Task.Run(() =>
            {
                if (string.IsNullOrWhiteSpace(input))
                {
                    foreach (object choice in this.choices)
                    {
                        this.availableChoices.Add(choice);
                    }
                }
                else
                {
                    int count = this.labels.Count;

                    for (int i = 0; i < count; i++)
                    {
                        if (this.labels[i].ToLower().Contains(input))
                        {
                            this.availableChoices.Add(this.choices[i]);
                        }
                    }
                }
            });

            this.listView.Rebuild();
        }

        private List<string> tempLabels = new();
        private List<object> tempChoices = new();
        private List<(string, object)> tempValues = new();

        /// <summary>
        /// If <see cref="updateChoicesCallback"/> is not null, choices can be updated automatically.
        /// </summary>
        private async void UpdateChoices()
        {
            if (this.updater is null)
                return;

            if (Time.frameCount == this.lastFrameUpdateWasAsked && this.lastFrameUpdateWasAsked != START_FRAME)
                return;

            try
            {
                this.lastFrameUpdateWasAsked = Time.frameCount;

                await Task.Yield();

                this.tempChoices.Clear();
                this.tempLabels.Clear();
                this.tempValues.Clear();

                this.updater.UpdateChoices(this.tempChoices, this.tempLabels);
                Debug.Assert(this.tempLabels.Count == this.tempChoices.Count, "SearchObjectDropdownField.UpdateChoices error : values and labels must have the same length.");

                for (int i = 0; i < this.tempChoices.Count; i++)
                {
                    this.tempValues.Add((this.tempLabels[i], this.tempChoices[i]));
                }

                SetChoices(this.tempValues);
            }
            catch (Exception ex)
            {
                Debug.LogException(ex);
            }
        }

        private void Invariant()
        {
            if (this.choices.Count != this.labels.Count)
            {
                throw new Exception("SearchObjectDropdownField : internal error labels and choices must have same length");
            }
        }

        private async void OpenPopup(MouseDownEvent ev)
        {
            if (ev.button != (int)MouseButton.LeftMouse)
                return;

            if (this.root == null)
                this.root = this.panel.visualTree.Q<VisualElement>("root");

            this.root.Add(this.popupContainer);
            this.popup.transform.position = this.input.worldTransform.GetPosition() + Vector3.up * this.input.worldBound.height;
            this.popup.style.width = this.input.worldBound.width;
            this.popup.style.maxHeight = Mathf.Clamp(Screen.height - this.popup.transform.position.y - 5, 0, Screen.height);

            this.searchField.SetValueWithoutNotify(string.Empty);
            this.searchField.Focus();

            SearchAsync(string.Empty);

            if (this.focus)
            {
                this.focus = false;
                this.searchField.Blur();
                await Task.Yield();
                this.searchField.Focus();
            }
        }

        private void ClosePopup()
        {
            this.popupContainer.RemoveFromHierarchy();
        }

        public abstract class AbstractDropDownUpdaterStrategy
        {
            public event Action OnChoicesChanged;

            /// <summary>
            /// Fills <paramref name="values"/> and <paramref name="labels"/> with new dropdown choices.
            /// </summary>
            /// <param name="values"></param>
            /// <param name="labels"></param>
            public abstract void UpdateChoices(List<object> values, List<string> labels);

            public abstract void Register();

            public abstract void Unregister();

            protected void NotifyChoicesChanged() => OnChoicesChanged?.Invoke();
        }
    }
}
#endif