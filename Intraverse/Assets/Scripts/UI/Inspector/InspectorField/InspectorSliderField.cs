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
                new UxmlFloatAttributeDescription { name = "value", defaultValue = 0 };

            UxmlFloatAttributeDescription minValueAttr =
                new UxmlFloatAttributeDescription { name = "minValue", defaultValue = 0 };

            UxmlFloatAttributeDescription maxValueAttr =
                new UxmlFloatAttributeDescription { name = "maxValue", defaultValue = 1 };

            UxmlBoolAttributeDescription displayFeedbackAttr =
                new UxmlBoolAttributeDescription { name = "displayFeedback", defaultValue = false };

            public override IEnumerable<UxmlChildElementDescription> uxmlChildElementsDescription
            {
                get { yield break; }
            }

            public override void Init(VisualElement ve, IUxmlAttributes bag, CreationContext cc)
            {
                base.Init(ve, bag, cc);
                var ate = ve as InspectorSliderField;

                ate.MinValue = minValueAttr.GetValueFromBag(bag, cc);
                ate.MaxValue = maxValueAttr.GetValueFromBag(bag, cc);
                ate.DisplayFeedback = displayFeedbackAttr.GetValueFromBag(bag, cc);

                ate.SetValue(Mathf.Clamp(valueFloatAttr.GetValueFromBag(bag, cc), ate.MinValue, ate.MaxValue));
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
            get => minValue;
             set
            {
                if (value <= maxValue)
                {
                    minValue = value;
                    slider.lowValue = minValue;

                    if (Value < minValue && Application.isPlaying)
                    {
                        SetValue(minValue);
                    }
                }
            }
        }

        /// <summary>
        /// Max value of the slider.
        /// </summary>
        public float MaxValue
        {
            get => maxValue;
            set
            {
                if (value >= maxValue)
                {
                    maxValue = value;
                    slider.highValue = maxValue;

                    if (Value > maxValue && Application.isPlaying)
                    {
                        SetValue(maxValue);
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
            get => displayFeedback;
            set
            {
                displayFeedback = value;

                if (displayFeedback)
                    feedback.Display();
                else
                    feedback.Hide();
            }
        }

        #endregion

        #region Methods

        public InspectorSliderField() : this (string.Empty, 0, 1)
        {

        }

        public InspectorSliderField(string label, float minValue, float maxValue) : base()
        {
            AddToClassList(ussClassName);

            labelElt = new Label { text = label };
            Add(labelElt);

            VisualElement container = new VisualElement { name = "container" };
            container.AddToClassList(ussValueContainerClassName);
            Add(container);

            slider = new Slider { lowValue = minValue, highValue = maxValue };
            slider.RegisterValueChangedCallback(ev => SetValue(ev.newValue));
            slider.AddToClassList(ussSliderClassName);
            container.Add(slider);

            MinValue = minValue;
            MaxValue = maxValue;

            feedback = new VisualElement { name = "slider-feedback" };
            feedback.AddToClassList(ussFeedbackClassName);
            feedback.style.width = new StyleLength(new Length( 100 * (float)slider.value / (MaxValue - MinValue), LengthUnit.Percent)); 
            slider.Q<VisualElement>("unity-tracker").Add(feedback);
            slider.RegisterCallback<MouseCaptureOutEvent>(ev => isFirstModification = true);
            feedback.Hide();

            floatField = new InspectorFloatField(string.Empty);
            floatField.AddToClassList(ussFieldClassName);
            floatField.RemoveFromClassList(InspectorFloatField.ussClassName);
            floatField.OnValueChanged += (val, addUndo) =>
            {
                if (MinValue <= val && MaxValue >= val)
                {
                    SetValue(val);
                }
            };
            container.Add(floatField);

            Label = label;

            SetValue(16);
        }

        #region AbstractInspectorField

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        /// <param name="label"></param>
        protected override void NotifyLabelChanged(string label)
        {
            labelElt.text = label;
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        /// <param name="newValue"></param>
        protected override void NotifyValueChanged(float newValue)
        {
            
            slider.Q<VisualElement>("unity-dragger").Display();

            if(DisplayFeedback)
                feedback.Display();

            slider.SetValueWithoutNotify(newValue);
            floatField.SetValueWithoutNotify(newValue);

            feedback.style.width = new StyleLength(new Length (100 * (float)newValue / (MaxValue - MinValue), LengthUnit.Percent));
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        protected override void NotifyValueUnkown()
        {
            slider.Q<VisualElement>("unity-dragger").Hide();
            feedback.Hide();
            floatField.SetValueUnknown();
        }

        #endregion

        #endregion
    }
}