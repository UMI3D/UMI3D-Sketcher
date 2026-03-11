#if UNITY_REFERENCES
using System.Collections.Generic;
using System.Linq;
using UnityEngine.UIElements;

namespace Intraverse.Common.GenericUIElement.CustomElement
{
    public class GenericTextField : VisualElement, IMultiValueField<string>, ILabelElement
    {
        public const string USS_CLASS_MULTINE_TEXTFIELD = "generic-input__text-field--multiline";

        public bool IsValueDefined { get; private set; } = true;

        public string Value => this.IsValueDefined ? this.textField.value : IMultiValueField<string>.UNKNOWN_VALUE_TEXT_FIELD;

        public VisualElement LabelElement { get; private set; }

        public string Label
        {
            get => (this.LabelElement as Label).text;
            set
            {
                if (string.IsNullOrEmpty(value))
                    this.LabelElement.RemoveFromHierarchy();
                else
                    Insert(0, this.LabelElement);

                (this.LabelElement as Label).text = value;
            }
        }

        private TextField textField;

        public TextField TextField => this.textField;

        private ScrollView scrollView;

        public GenericTextField()
        {
            AddToClassList(InputFieldFactory.USS_CLASS_NAME);
            AddToClassList(InputFieldFactory.USS_CLASS_NAME__MULTILINE);

            this.LabelElement = new Label();
            this.LabelElement.AddToClassList(InputFieldFactory.USS_LABEL_CLASS_NAME);
            Add(this.LabelElement);

            this.scrollView = new ScrollView();
            this.textField = new TextField() { multiline = true };
            this.textField.AddToClassList(USS_CLASS_MULTINE_TEXTFIELD);
            this.scrollView.Add(this.textField);
            this.scrollView.AddToClassList(InputFieldFactory.USS_INPUT_CLASS_NAME);
            Add(this.scrollView);
        }

        public void SetValueWithoutNotify(string newValue)
        {
            this.IsValueDefined = true;

            this.textField.SetValueWithoutNotify(newValue);
        }

        public void SetValueWithoutNotify(IEnumerable<string> values)
        {
            if (values is null)
                throw new NullValuesException();

            int n = values.Count();

            if (n == 1)
                SetValueWithoutNotify(values.First());
            else if (n > 1)
            {
                bool same = !values.Any(s => s != values.ElementAt(0));

                if (same)
                    SetValueWithoutNotify(values.First());
                else
                {
                    this.IsValueDefined = false;
                    this.textField.Q<TextElement>().text = IMultiValueField<string>.UNKNOWN_VALUE_LABEL;
                }
            }

            this.MarkDirtyRepaint();
        }
    }
}
#endif