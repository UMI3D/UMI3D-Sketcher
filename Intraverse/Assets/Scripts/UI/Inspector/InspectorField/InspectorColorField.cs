using DigitalTwinMaker.UI;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace DigitalTwinMaker.Inspector
{
    public class InspectorColorField : AbstractInspectorField<Color>
    {
        #region UI Builder

        public static readonly string ussClassName = "inspector-color-field";
        public static readonly string ussDefaultLabelClassName = "inspector-color-field__base-container-foldout__default-label";
        public static readonly string ussHexaInputClassName = "inspector-color-field__base-container-foldout__hexa-input";
        public static readonly string ussColorPreviewContainerClassName = "inspector-color-field__base-container-foldout__color-preview-container";
        public static readonly string ussColorPreviewClassName = "inspector-color-field__base-container-foldout__color-preview";

        public static readonly string ussColorPickerClassName = "inspector-color-field__color-picker";
        public static readonly string ussColorPickerCloseClassName = "inspector-color-field__color-picker__close-button";
        public static readonly string ussColorPickerContainerClassName = "inspector-color-field__color-picker__container";
        public static readonly string ussColorPickerPaletteClassName = "inspector-color-field__color-picker__container__palette";
        public static readonly string ussColorPickerPaletteSelectorClassName = "inspector-color-field__color-picker__container__palette__selector";
        public static readonly string ussColorPickerHueSliderClassName = "inspector-color-field__color-picker__container__hue-slider";
        public static readonly string ussColorPickerToolClassName = "inspector-color-field__color-picker__tool";
        public static readonly string ussColorPickerPreviewClassName = "inspector-color-field__color-picker__tool__preview";
        public static readonly string ussColorPickerLastColorClassName = "inspector-color-field__color-picker__tool__last-color";
        public static readonly string ussColorPickerValidateClassName = "inspector-color-field__color-picker__tool__validate";

        public new class UxmlFactory : UxmlFactory<InspectorColorField, UxmlTraits> { }


        public new class UxmlTraits : AbstractInspectorField<Color>.UxmlTraits
        {
            UxmlBoolAttributeDescription openStrAttr =
                new UxmlBoolAttributeDescription { name = "open", defaultValue = true };

            UxmlBoolAttributeDescription useAlphaBoolAttr =
                new UxmlBoolAttributeDescription { name = "useAlpha", defaultValue = true };

            UxmlColorAttributeDescription valueColorAttr =
                new UxmlColorAttributeDescription { name = "value", defaultValue = Color.white };

            public override IEnumerable<UxmlChildElementDescription> uxmlChildElementsDescription
            {
                get { yield break; }
            }

            public override void Init(VisualElement ve, IUxmlAttributes bag, CreationContext cc)
            {
                base.Init(ve, bag, cc);
                var ate = ve as InspectorColorField;

                ate.Open = openStrAttr.GetValueFromBag(bag, cc);
                ate.UseAlpha = useAlphaBoolAttr.GetValueFromBag(bag, cc);
                ate.SetValue(valueColorAttr.GetValueFromBag(bag, cc));
            }
        }

        #endregion

        #region Fields

        public delegate void OnSingleValueChangedDelegate(float newValue, bool firstModification);

        public event OnSingleValueChangedDelegate OnRedChannelChanged, OnGreenChannelChanged, OnBlueChannelChanged, OnAlphaChannelChanged;

        #region UI

        Foldout baseContainerFoldout;

        private Label defaultLabel;

        private InspectorTextField hexaInput;

        private VisualElement colorPreviewContainer, colorPreview;

        private InspectorSliderField redSlider, greenSlider, blueSlider, alphaSlider;

        // Color picker fields

        VisualElement colorPickerPopupContainer, colorPicker, colorPickerPalette, circleSelector, lastColorsContainer, colorPreviewColorPicker;
        Slider hueSlider;

        Texture2D colorPickerTexture;

        public static List<Color> lastColors = new List<Color>();
        private const int maxLastColors = 8;

        #endregion

        #region Data

        private bool open = true;

        /// <summary>
        /// Is base foldout open ?
        /// </summary>
        private bool Open
        {
            get => open;

            set
            {
                open = value;
                baseContainerFoldout.value = open;
            }
        }

        private bool useAlpha = true;

        /// <summary>
        /// Is the field should display an alpha channel ?
        /// </summary>
        private bool UseAlpha
        {
            get => useAlpha;
            set
            {
                useAlpha = value;

                if (useAlpha)
                    alphaSlider.Display();
                else
                {
                    alphaSlider.Hide();
                    SetValue(new Color(Value.r, Value.g, Value.b, 255));
                }
            }
        }

        #endregion

        #endregion

        #region Methods

        /// <summary>
        /// Default constructor.
        /// </summary>
        public InspectorColorField() : this(string.Empty)
        {

        }

        /// <summary>
        /// Constructor with label.
        /// </summary>
        /// <param name="label"></param>
        public InspectorColorField(string label) : base()
        {
            AddToClassList(ussClassName);

            InitSlidersAndFoldout(label);

            InitColorPicker();
        }

        private void InitSlidersAndFoldout(string label)
        {
            baseContainerFoldout = new Foldout { name = "color-field__container", value = open };
            Add(baseContainerFoldout);

            Toggle defaultToggle = baseContainerFoldout.Q<Toggle>();

            defaultLabel = new Label { text = label };
            defaultLabel.AddToClassList(ussDefaultLabelClassName);
            defaultToggle[0].Add(defaultLabel);

            colorPreviewContainer = new VisualElement { name = "color-preview" };
            colorPreviewContainer.AddToClassList(ussColorPreviewContainerClassName);
            defaultToggle[0].Add(colorPreviewContainer);

            colorPreview = new VisualElement ();
            colorPreview.AddToClassList(ussColorPreviewClassName);
            colorPreview.RegisterCallback<MouseDownEvent>(e => { DisplayColorPickerPopUp(true, false); e.StopPropagation(); });
            colorPreviewContainer.Add(colorPreview);

            hexaInput = new InspectorTextField(string.Empty);
            hexaInput.RemoveFromClassList(InspectorTextField.ussClassName);
            hexaInput.AddToClassList(ussHexaInputClassName);
            hexaInput.Q<TextField>().RegisterCallback<NavigationSubmitEvent>(e =>
            {
                e.StopPropagation();
            });
   
            hexaInput.RegisterCallback<FocusOutEvent>(e =>
            {
                string v = hexaInput.Value;
                if (!hexaInput.ValueUnknown)
                {
                    if (v[0] != '#')
                        v = '#' + v;

                    if (ColorUtility.TryParseHtmlString(v, out Color color))
                    {
                        SetValue(color);
                    }
                }
                e.StopPropagation();
            });
            defaultToggle[0].Add(hexaInput);

            redSlider = new InspectorSliderField("R", 0, 255) { name = "red-slider" };
            redSlider.DisplayFeedback = true;
            redSlider.feedback.style.backgroundColor = Color.red;
            redSlider.OnValueChanged += (r, addUndo) => { SetValue(new Color(r / 255f, Value.g, Value.b, Value.a)); OnRedChannelChanged?.Invoke(Value.r, addUndo); };
            baseContainerFoldout.Add(redSlider);

            greenSlider = new InspectorSliderField("G", 0, 255) { name = "green-slider" };
            greenSlider.Label = "G";
            greenSlider.feedback.style.backgroundColor = Color.green;
            greenSlider.DisplayFeedback = true;
            greenSlider.OnValueChanged += (g, addUndo) => { SetValue(new Color(Value.r, g / 255f, Value.b, Value.a)); OnGreenChannelChanged?.Invoke(Value.g, addUndo); };
            baseContainerFoldout.Add(greenSlider);

            blueSlider = new InspectorSliderField("B", 0, 255) { name = "blue-slider" };
            blueSlider.Label = "B";
            blueSlider.DisplayFeedback = true;
            blueSlider.feedback.style.backgroundColor = Color.blue;
            blueSlider.OnValueChanged += (b, addUndo) => { SetValue(new Color(Value.r, Value.g, b / 255f, Value.a)); OnBlueChannelChanged?.Invoke(Value.b, addUndo); };
            baseContainerFoldout.Add(blueSlider);

            alphaSlider = new InspectorSliderField("A", 0, 255) { name = "alpha-slider" };
            alphaSlider.Label = "A";
            alphaSlider.DisplayFeedback = true;
            alphaSlider.OnValueChanged += (a, addUndo) => { SetValue(new Color(Value.r, Value.g, Value.b, a / 255f)); OnAlphaChannelChanged?.Invoke(Value.a, addUndo); };
            baseContainerFoldout.Add(alphaSlider);
        }

        private void InitColorPicker()
        {
            colorPickerTexture = new Texture2D(200, 200);

            colorPickerPopupContainer = new VisualElement { name = "color-picker-pop-up-container" };
            colorPickerPopupContainer.style.position = Position.Absolute;

            colorPicker = new VisualElement { name = "color-picker" };
            colorPicker.AddToClassList(ussColorPickerClassName);
            colorPickerPopupContainer.Add(colorPicker);

            Button closeColorPicker = new Button();
            closeColorPicker.AddToClassList(ussColorPickerCloseClassName);
            closeColorPicker.clickable.clicked += () => DisplayColorPickerPopUp(false, false);
            colorPicker.Add(closeColorPicker);

            VisualElement colorPickerContainer = new VisualElement();
            colorPickerContainer.AddToClassList(ussColorPickerContainerClassName);
            colorPicker.Add(colorPickerContainer);

            colorPickerPalette = new VisualElement();
            colorPickerPalette.AddToClassList(ussColorPickerPaletteClassName);
            colorPickerContainer.Add(colorPickerPalette);

            circleSelector = new VisualElement();
            circleSelector.AddToClassList(ussColorPickerPaletteSelectorClassName);
            colorPickerPalette.AddManipulator(new CirclePickerManipulator(this, circleSelector));
            colorPickerPalette.Add(circleSelector);

            hueSlider = new Slider(0, 100, SliderDirection.Vertical);
            hueSlider.AddToClassList(ussColorPickerHueSliderClassName);
            hueSlider.RegisterValueChangedCallback(e =>
            {
                GenerateColorPickerPaletteTexture();
                OnColorPickerColorChanged();
            });
            hueSlider.style.backgroundImage = GenerateHueSliderBackground(30, 200);
            colorPickerContainer.Add(hueSlider);

            VisualElement toolContainer = new VisualElement();
            toolContainer.AddToClassList(ussColorPickerToolClassName);
            colorPicker.Add(toolContainer);

            colorPreviewColorPicker = new VisualElement();
            colorPreviewColorPicker.AddToClassList(ussColorPickerPreviewClassName);
            toolContainer.Add(colorPreviewColorPicker);

            lastColorsContainer = new VisualElement();
            lastColorsContainer.AddToClassList(ussColorPickerLastColorClassName);
            toolContainer.Add(lastColorsContainer);

            Button validateButton = new Button { text = "OK" };
            validateButton.AddToClassList(ussColorPickerValidateClassName);
            validateButton.clickable.clicked += () => DisplayColorPickerPopUp(false, true);
            toolContainer.Add(validateButton);
        }

        /// <summary>
        /// Displays or not the color picker pop up;
        /// </summary>
        /// <param name="val"></param>
        /// <param name="changeValue"></param>
        public void DisplayColorPickerPopUp(bool val, bool changeValue)
        {
            if (val)
            {
                UIManager.Instance.document.rootVisualElement[0].Add(colorPickerPopupContainer);
                colorPicker.Focus();
                UIManager.StartCoroutine(SetPopUpHeight());
                colorPicker.style.left = colorPreviewContainer.worldBound.x - 253;

                SetColorPickerValue(Value);

                lastColorsContainer.Clear();
                foreach (Color c in lastColors)
                {
                    var element = new VisualElement();
                    element.style.width = 12;
                    element.style.height = 12;
                    element.style.backgroundColor = c;
                    element.userData = c;
                    element.RegisterCallback<MouseDownEvent>(e =>
                    {
                        SetColorPickerValue((Color)element.userData);
                    });
                    lastColorsContainer.Add(element);
                }
            }
            else
            {
                if (changeValue)
                {
                    SetValue(GetCurrentColorPickerColor());
                    StoreColor(Value);
                }
                colorPickerPopupContainer.RemoveFromHierarchy();
            }
        }

        private IEnumerator SetPopUpHeight()
        {
            yield return null;

            if (colorPreviewContainer.worldBound.y > colorPicker.layout.height)
            {
                colorPicker.style.top = colorPreviewContainer.worldBound.y - 280;
            }
            else
            {
                colorPicker.style.top = colorPreviewContainer.worldBound.y + 22;
            }
        }

        /// <summary>
        /// Sets the color selected by the pop up.
        /// </summary>
        /// <param name="color"></param>
        private void SetColorPickerValue(Color color)
        {
            Color.RGBToHSV(color, out float h, out float s, out float v);
            hueSlider.SetValueWithoutNotify(h * 100);
            circleSelector.style.left = s * colorPickerTexture.width;
            circleSelector.style.top = colorPickerTexture.height * (1 - v);
            colorPreviewColorPicker.style.backgroundColor = color;

            GenerateColorPickerPaletteTexture();
        }

        /// <summary>
        /// Returns the current color selected within the color picker (different from GetCurrentColor).
        /// </summary>
        /// <returns></returns>
        private Color GetCurrentColorPickerColor()
        {
            float h, s, v;
            h = hueSlider.value / 100;
            s = (float)(circleSelector.resolvedStyle.left + 5) / (float)colorPickerPalette.resolvedStyle.width;
            v = 1 - ((float)circleSelector.resolvedStyle.top + 5) / (float)colorPickerPalette.resolvedStyle.height;
            return Color.HSVToRGB(h, s, v);
        }

        /// <summary>
        /// Generates the color picker background, depending on the hue value.
        /// </summary>
        private void GenerateColorPickerPaletteTexture()
        {
            for (int i = 0; i < colorPickerTexture.height; i++)
            {
                for (int j = 0; j < colorPickerTexture.width; j++)
                {
                    colorPickerTexture.SetPixel(i, j, Color.HSVToRGB(hueSlider.value / 100, (float)i / colorPickerTexture.height, (float)j / colorPickerTexture.width));
                }
            }
            colorPickerTexture.Apply();

            colorPickerPalette.style.backgroundImage = colorPickerTexture;
        }

        /// <summary>
        /// Generates the hue slider background.
        /// </summary>
        private Texture2D GenerateHueSliderBackground(int width, int height)
        {
            var bck = new Texture2D(width, height);

            for (int i = 0; i < height; i++)
            {
                var lineColor = Color.HSVToRGB((float)i / height, 1, 1);
                for (int j = 0; j < width; j++)
                {
                    bck.SetPixel(j, i, lineColor);
                }
            }

            bck.Apply();
            return bck;
        }

        private static void StoreColor(Color c)
        {
            Color previousEntry = lastColors.Find(color => color == c);

            if (previousEntry != default(Color))
            {
                lastColors.Remove(previousEntry);
                lastColors.Insert(0, c);
            }
            else
            {
                if (lastColors.Count >= maxLastColors)
                {
                    lastColors.RemoveAt(lastColors.Count - 1);
                }
                lastColors.Insert(0, c);
            }
        }

        public void OnColorPickerColorChanged()
        {
            colorPreviewColorPicker.style.backgroundColor = GetCurrentColorPickerColor();
        }

        #region AbstractInspectorField

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public override bool SetValue(Color value)
        {
            if (!useAlpha)
                value = new Color(value.r, value.g, value.b, 255);

            return base.SetValue(value);
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        /// <param name="label"></param>
        protected override void NotifyLabelChanged(string label)
        {
            defaultLabel.text = label;
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        /// <param name="newValue"></param>
        protected override void NotifyValueChanged(Color newValue)
        {
            redSlider.SetValueWithoutNotify((int)(newValue.r * 255));
            greenSlider.SetValueWithoutNotify((int)(newValue.g * 255));
            blueSlider.SetValueWithoutNotify((int)(newValue.b * 255));
            alphaSlider.SetValueWithoutNotify((int)(newValue.a * 255));

            colorPreview.style.backgroundColor = newValue;
            colorPreview.style.opacity = newValue.a;

            if (UseAlpha)
                hexaInput.SetValue(new List<string> { '#' + ColorUtility.ToHtmlStringRGBA(newValue) });
            else
                hexaInput.SetValue(new List<string> { '#' + ColorUtility.ToHtmlStringRGB(newValue) });
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        protected override void NotifyValueUnkown()
        {
            redSlider.SetValueUnknown();
            greenSlider.SetValueUnknown();
            blueSlider.SetValueUnknown();
            alphaSlider.SetValueUnknown();

            hexaInput.SetValueWithoutNotify(defaultUnknownValue);
        }

        #endregion

        #endregion

        #region Manipulator 

        /// <summary>
        /// Manipulator to enable the control of the circle within the color picker.
        /// </summary>
        internal class CirclePickerManipulator : MouseManipulator
        {

            protected bool active;
            private readonly VisualElement circle;
            private readonly InspectorColorField colorField;

            public CirclePickerManipulator(InspectorColorField colorField, VisualElement circle)
            {
                activators.Add(new ManipulatorActivationFilter { button = MouseButton.LeftMouse });
                active = false;
                this.circle = circle;
                this.colorField = colorField;
            }

            protected override void RegisterCallbacksOnTarget()
            {
                target.RegisterCallback<MouseDownEvent>(OnMouseDown);
                target.RegisterCallback<MouseMoveEvent>(OnMouseMove);
                target.RegisterCallback<MouseUpEvent>(OnMouseUp);
            }

            protected override void UnregisterCallbacksFromTarget()
            {
                target.UnregisterCallback<MouseDownEvent>(OnMouseDown);
                target.UnregisterCallback<MouseMoveEvent>(OnMouseMove);
                target.UnregisterCallback<MouseUpEvent>(OnMouseUp);
            }

            protected void OnMouseDown(MouseDownEvent e)
            {
                if (active)
                {
                    e.StopImmediatePropagation();
                    return;
                }

                if (CanStartManipulation(e))
                {
                    active = true;
                    target.CaptureMouse();
                    e.StopPropagation();

                    float offset = circle.resolvedStyle.width / 2;
                    circle.style.top = e.localMousePosition.y + offset;
                    circle.style.left = e.localMousePosition.x + offset;
                    colorField.OnColorPickerColorChanged();
                }
            }

            protected void OnMouseMove(MouseMoveEvent e)
            {
                if (!active || !target.HasMouseCapture())
                    return;


                int offset = 0;

                float newY = e.localMousePosition.y + offset;
                float newX = e.localMousePosition.x + offset;


                if (newY > target.resolvedStyle.height)
                    circle.style.top = target.resolvedStyle.height;

                else if (newY < 0)
                    circle.style.top = 0;
                else
                    circle.style.top = newY;

                if (newX > target.resolvedStyle.width)
                    circle.style.left = target.resolvedStyle.width;
                else if (newX < 0)
                    circle.style.left = 0;
                else
                    circle.style.left = newX;

                colorField.OnColorPickerColorChanged();

                e.StopPropagation();
            }

            protected void OnMouseUp(MouseUpEvent e)
            {
                if (!active || !target.HasMouseCapture() || !CanStopManipulation(e))
                    return;

                active = false;
                target.ReleaseMouse();
                e.StopPropagation();
            }
        }

        #endregion
    }
}