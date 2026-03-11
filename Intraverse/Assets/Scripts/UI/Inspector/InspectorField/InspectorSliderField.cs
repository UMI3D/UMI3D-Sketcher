using DigitalTwinMaker.UI;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace DigitalTwinMaker.Inspector
{
    public class InspectorSliderField : AbstractInspectorField<float>
    {
        #region UI Builder

        public new class UxmlFactory : UxmlFactory<InspectorSliderField, UxmlTraits> { }

        public new class UxmlTraits : AbstractInspectorField<float>.UxmlTraits
        {
            UxmlFloatAttributeDescription valueFloatAttr =
                new()
                { name = "value", defaultValue = 0 };

            UxmlFloatAttributeDescription minValueAttr =
                new()
                { name = "minValue", defaultValue = 0 };

            UxmlFloatAttributeDescription maxValueAttr =
                new()
                { name = "maxValue", defaultValue = 1 };

            UxmlBoolAttributeDescription displayFeedbackAttr =
                new()
                { name = "displayFeedback", defaultValue = false };

            public override IEnumerable<UxmlChildElementDescription> uxmlChildElementsDescription
            {
                get { yield break; }
            }

            public override void Init(VisualElement ve, IUxmlAttributes bag, CreationContext cc)
            {
                base.Init(ve, bag, cc);
                var ate = ve as InspectorSliderField;

                ate.MinValue = this.minValueAttr.GetValueFromBag(bag, cc);
                ate.MaxValue = this.maxValueAttr.GetValueFromBag(bag, cc);
                ate.DisplayFeedback = this.displayFeedbackAttr.GetValueFromBag(bag, cc);

                ate.SetValue(Mathf.Clamp(this.valueFloatAttr.GetValueFromBag(bag, cc), ate.MinValue, ate.MaxValue));
            }
        }

        public static readonly string ussClassName = "inspector-slider-field";
        public static readonly string ussSliderClassName = "inspector-slider-field__slider";
        public static readonly string ussFieldClassName = "inspector-slider-field__field";
        public static readonly string ussFeedbackClassName = "inspector-slider-field__feedback";

        #endregion

        #region Fields

        private Label labelElt;

        private Slider slider;

        /// <summary>
        /// Progression slider bar.
        /// </summary>
        public VisualElement feedback { get; private set; }

        private InspectorFloatField floatField;

        /// <summary>
        /// Minimum value of the slider.
        /// </summary>
        private float minValue = 0;

        /// <summary>
        /// Max value of the slider.
        /// </summary>
        private float maxValue = 1;

        /// <summary>
        /// Minimum value of the slider.
        /// </summary>
        public float MinValue
        {
            get => this.minValue;
            set
            {
                if (value <= this.maxValue)
                {
                    this.minValue = value;
                    this.slider.lowValue = this.minValue;

                    if (this.Value < this.minValue && Application.isPlaying)
                    {
                        SetValue(this.minValue);
                    }
                }
            }
        }

        /// <summary>
        /// Max value of the slider.
        /// </summary>
        public float MaxValue
        {
            get => this.maxValue;
            set
            {
                if (value >= this.maxValue)
                {
                    this.maxValue = value;
                    this.slider.highValue = this.maxValue;

                    if (this.Value > this.maxValue && Application.isPlaying)
                    {
                        SetValue(this.maxValue);
                    }
                }
            }
        }

        /// <summary>
        /// Display a slider feedback (slider progression bar) ?
        /// </summary>
        public bool displayFeedback = false;

        /// <summary>
        /// Display a slider feedback (slider progression bar) ?
        /// </summary>
        public bool DisplayFeedback
        {
            get => this.displayFeedback;
            set
            {
                this.displayFeedback = value;

                if (this.displayFeedback)
                    this.feedback.Display();
                else
                    this.feedback.Hide();
            }
        }

        #endregion

        #region Methods

        public InspectorSliderField() : this(string.Empty, 0, 1)
        {

        }

        public InspectorSliderField(string label, float minValue, float maxValue) : base()
        {
            AddToClassList(ussClassName);

            this.labelElt = new Label { text = label };
            Add(this.labelElt);

            VisualElement container = new() { name = "container" };
            container.AddToClassList(ussValueContainerClassName);
            Add(container);

            this.slider = new Slider { lowValue = minValue, highValue = maxValue };
            this.slider.RegisterValueChangedCallback(ev => SetValue(ev.newValue));
            this.slider.AddToClassList(ussSliderClassName);
            container.Add(this.slider);

            this.MinValue = minValue;
            this.MaxValue = maxValue;

            this.feedback = new VisualElement { name = "slider-feedback" };
            this.feedback.AddToClassList(ussFeedbackClassName);
            this.feedback.style.width = new StyleLength(new Length(100 * (float)this.slider.value / (this.MaxValue - this.MinValue), LengthUnit.Percent));
            this.slider.Q<VisualElement>("unity-tracker").Add(this.feedback);
            this.slider.RegisterCallback<MouseCaptureOutEvent>(ev => this.isFirstModification = true);
            this.feedback.Hide();

            this.floatField = new InspectorFloatField(string.Empty);
            this.floatField.AddToClassList(ussFieldClassName);
            this.floatField.RemoveFromClassList(InspectorFloatField.ussClassName);
            this.floatField.OnValueChanged += (val, addUndo) =>
            {
                if (this.MinValue <= val && this.MaxValue >= val)
                {
                    SetValue(val);
                }
            };
            container.Add(this.floatField);

            this.Label = label;

            SetValue(16);
        }

        #region AbstractInspectorField

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        /// <param name="label"></param>
        protected override void NotifyLabelChanged(string label)
        {
            this.labelElt.text = label;
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        /// <param name="newValue"></param>
        protected override void NotifyValueChanged(float newValue)
        {

            this.slider.Q<VisualElement>("unity-dragger").Display();

            if (this.DisplayFeedback)
                this.feedback.Display();

            this.slider.SetValueWithoutNotify(newValue);
            this.floatField.SetValueWithoutNotify(newValue);

            this.feedback.style.width = new StyleLength(new Length(100 * (float)newValue / (this.MaxValue - this.MinValue), LengthUnit.Percent));
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        protected override void NotifyValueUnkown()
        {
            this.slider.Q<VisualElement>("unity-dragger").Hide();
            this.feedback.Hide();
            this.floatField.SetValueUnknown();
        }

        #endregion

        #endregion
    }
}