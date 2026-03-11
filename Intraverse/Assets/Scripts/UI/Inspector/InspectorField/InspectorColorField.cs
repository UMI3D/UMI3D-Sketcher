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
                new()
                { name = "open", defaultValue = true };

            UxmlBoolAttributeDescription useAlphaBoolAttr =
                new()
                { name = "useAlpha", defaultValue = true };

            UxmlColorAttributeDescription valueColorAttr =
                new()
                { name = "value", defaultValue = Color.white };

            public override IEnumerable<UxmlChildElementDescription> uxmlChildElementsDescription
            {
                get { yield break; }
            }

            public override void Init(VisualElement ve, IUxmlAttributes bag, CreationContext cc)
            {
                base.Init(ve, bag, cc);
                var ate = ve as InspectorColorField;

                ate.Open = this.openStrAttr.GetValueFromBag(bag, cc);
                ate.UseAlpha = this.useAlphaBoolAttr.GetValueFromBag(bag, cc);
                ate.SetValue(this.valueColorAttr.GetValueFromBag(bag, cc));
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

        public static List<Color> lastColors = new();
        private const int maxLastColors = 8;

        #endregion

        #region Data

        private bool open = true;

        /// <summary>
        /// Is base foldout open ?
        /// </summary>
        private bool Open
        {
            get => this.open;

            set
            {
                this.open = value;
                this.baseContainerFoldout.value = this.open;
            }
        }

        private bool useAlpha = true;

        /// <summary>
        /// Is the field should display an alpha channel ?
        /// </summary>
        private bool UseAlpha
        {
            get => this.useAlpha;
            set
            {
                this.useAlpha = value;

                if (this.useAlpha)
                    this.alphaSlider.Display();
                else
                {
                    this.alphaSlider.Hide();
                    SetValue(new Color(this.Value.r, this.Value.g, this.Value.b, 255));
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
            this.baseContainerFoldout = new Foldout { name = "color-field__container", value = this.open };
            Add(this.baseContainerFoldout);

            Toggle defaultToggle = this.baseContainerFoldout.Q<Toggle>();

            this.defaultLabel = new Label { text = label };
            this.defaultLabel.AddToClassList(ussDefaultLabelClassName);
            defaultToggle[0].Add(this.defaultLabel);

            this.colorPreviewContainer = new VisualElement { name = "color-preview" };
            this.colorPreviewContainer.AddToClassList(ussColorPreviewContainerClassName);
            defaultToggle[0].Add(this.colorPreviewContainer);

            this.colorPreview = new VisualElement();
            this.colorPreview.AddToClassList(ussColorPreviewClassName);
            this.colorPreview.RegisterCallback<MouseDownEvent>(e => { DisplayColorPickerPopUp(true, false); e.StopPropagation(); });
            this.colorPreviewContainer.Add(this.colorPreview);

            this.hexaInput = new InspectorTextField(string.Empty);
            this.hexaInput.RemoveFromClassList(InspectorTextField.ussClassName);
            this.hexaInput.AddToClassList(ussHexaInputClassName);
            this.hexaInput.Q<TextField>().RegisterCallback<NavigationSubmitEvent>(e =>
            {
                e.StopPropagation();
            });

            this.hexaInput.RegisterCallback<FocusOutEvent>(e =>
            {
                string v = this.hexaInput.Value;
                if (!this.hexaInput.ValueUnknown)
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
            defaultToggle[0].Add(this.hexaInput);

            this.redSlider = new InspectorSliderField("R", 0, 255) { name = "red-slider" };
            this.redSlider.DisplayFeedback = true;
            this.redSlider.feedback.style.backgroundColor = Color.red;
            this.redSlider.OnValueChanged += (r, addUndo) => { SetValue(new Color(r / 255f, this.Value.g, this.Value.b, this.Value.a)); OnRedChannelChanged?.Invoke(this.Value.r, addUndo); };
            this.baseContainerFoldout.Add(this.redSlider);

            this.greenSlider = new InspectorSliderField("G", 0, 255) { name = "green-slider" };
            this.greenSlider.Label = "G";
            this.greenSlider.feedback.style.backgroundColor = Color.green;
            this.greenSlider.DisplayFeedback = true;
            this.greenSlider.OnValueChanged += (g, addUndo) => { SetValue(new Color(this.Value.r, g / 255f, this.Value.b, this.Value.a)); OnGreenChannelChanged?.Invoke(this.Value.g, addUndo); };
            this.baseContainerFoldout.Add(this.greenSlider);

            this.blueSlider = new InspectorSliderField("B", 0, 255) { name = "blue-slider" };
            this.blueSlider.Label = "B";
            this.blueSlider.DisplayFeedback = true;
            this.blueSlider.feedback.style.backgroundColor = Color.blue;
            this.blueSlider.OnValueChanged += (b, addUndo) => { SetValue(new Color(this.Value.r, this.Value.g, b / 255f, this.Value.a)); OnBlueChannelChanged?.Invoke(this.Value.b, addUndo); };
            this.baseContainerFoldout.Add(this.blueSlider);

            this.alphaSlider = new InspectorSliderField("A", 0, 255) { name = "alpha-slider" };
            this.alphaSlider.Label = "A";
            this.alphaSlider.DisplayFeedback = true;
            this.alphaSlider.OnValueChanged += (a, addUndo) => { SetValue(new Color(this.Value.r, this.Value.g, this.Value.b, a / 255f)); OnAlphaChannelChanged?.Invoke(this.Value.a, addUndo); };
            this.baseContainerFoldout.Add(this.alphaSlider);
        }

        private void InitColorPicker()
        {
            this.colorPickerTexture = new Texture2D(200, 200);

            this.colorPickerPopupContainer = new VisualElement { name = "color-picker-pop-up-container" };
            this.colorPickerPopupContainer.style.position = Position.Absolute;

            this.colorPicker = new VisualElement { name = "color-picker" };
            this.colorPicker.AddToClassList(ussColorPickerClassName);
            this.colorPickerPopupContainer.Add(this.colorPicker);

            Button closeColorPicker = new();
            closeColorPicker.AddToClassList(ussColorPickerCloseClassName);
            closeColorPicker.clickable.clicked += () => DisplayColorPickerPopUp(false, false);
            this.colorPicker.Add(closeColorPicker);

            VisualElement colorPickerContainer = new();
            colorPickerContainer.AddToClassList(ussColorPickerContainerClassName);
            this.colorPicker.Add(colorPickerContainer);

            this.colorPickerPalette = new VisualElement();
            this.colorPickerPalette.AddToClassList(ussColorPickerPaletteClassName);
            colorPickerContainer.Add(this.colorPickerPalette);

            this.circleSelector = new VisualElement();
            this.circleSelector.AddToClassList(ussColorPickerPaletteSelectorClassName);
            this.colorPickerPalette.AddManipulator(new CirclePickerManipulator(this, this.circleSelector));
            this.colorPickerPalette.Add(this.circleSelector);

            this.hueSlider = new Slider(0, 100, SliderDirection.Vertical);
            this.hueSlider.AddToClassList(ussColorPickerHueSliderClassName);
            this.hueSlider.RegisterValueChangedCallback(e =>
            {
                GenerateColorPickerPaletteTexture();
                OnColorPickerColorChanged();
            });
            this.hueSlider.style.backgroundImage = GenerateHueSliderBackground(30, 200);
            colorPickerContainer.Add(this.hueSlider);

            VisualElement toolContainer = new();
            toolContainer.AddToClassList(ussColorPickerToolClassName);
            this.colorPicker.Add(toolContainer);

            this.colorPreviewColorPicker = new VisualElement();
            this.colorPreviewColorPicker.AddToClassList(ussColorPickerPreviewClassName);
            toolContainer.Add(this.colorPreviewColorPicker);

            this.lastColorsContainer = new VisualElement();
            this.lastColorsContainer.AddToClassList(ussColorPickerLastColorClassName);
            toolContainer.Add(this.lastColorsContainer);

            Button validateButton = new() { text = "OK" };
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
                UIManager.Instance.document.rootVisualElement[0].Add(this.colorPickerPopupContainer);
                this.colorPicker.Focus();
                UIManager.StartCoroutine(SetPopUpHeight());
                this.colorPicker.style.left = this.colorPreviewContainer.worldBound.x - 253;

                SetColorPickerValue(this.Value);

                this.lastColorsContainer.Clear();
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
                    this.lastColorsContainer.Add(element);
                }
            }
            else
            {
                if (changeValue)
                {
                    SetValue(GetCurrentColorPickerColor());
                    StoreColor(this.Value);
                }

                this.colorPickerPopupContainer.RemoveFromHierarchy();
            }
        }

        private IEnumerator SetPopUpHeight()
        {
            yield return null;

            if (this.colorPreviewContainer.worldBound.y > this.colorPicker.layout.height)
            {
                this.colorPicker.style.top = this.colorPreviewContainer.worldBound.y - 280;
            }
            else
            {
                this.colorPicker.style.top = this.colorPreviewContainer.worldBound.y + 22;
            }
        }

        /// <summary>
        /// Sets the color selected by the pop up.
        /// </summary>
        /// <param name="color"></param>
        private void SetColorPickerValue(Color color)
        {
            Color.RGBToHSV(color, out float h, out float s, out float v);
            this.hueSlider.SetValueWithoutNotify(h * 100);
            this.circleSelector.style.left = s * this.colorPickerTexture.width;
            this.circleSelector.style.top = this.colorPickerTexture.height * (1 - v);
            this.colorPreviewColorPicker.style.backgroundColor = color;

            GenerateColorPickerPaletteTexture();
        }

        /// <summary>
        /// Returns the current color selected within the color picker (different from GetCurrentColor).
        /// </summary>
        /// <returns></returns>
        private Color GetCurrentColorPickerColor()
        {
            float h, s, v;
            h = this.hueSlider.value / 100;
            s = (float)(this.circleSelector.resolvedStyle.left + 5) / (float)this.colorPickerPalette.resolvedStyle.width;
            v = 1 - ((float)this.circleSelector.resolvedStyle.top + 5) / (float)this.colorPickerPalette.resolvedStyle.height;
            return Color.HSVToRGB(h, s, v);
        }

        /// <summary>
        /// Generates the color picker background, depending on the hue value.
        /// </summary>
        private void GenerateColorPickerPaletteTexture()
        {
            for (int i = 0; i < this.colorPickerTexture.height; i++)
            {
                for (int j = 0; j < this.colorPickerTexture.width; j++)
                {
                    this.colorPickerTexture.SetPixel(i, j, Color.HSVToRGB(this.hueSlider.value / 100, (float)i / this.colorPickerTexture.height, (float)j / this.colorPickerTexture.width));
                }
            }

            this.colorPickerTexture.Apply();

            this.colorPickerPalette.style.backgroundImage = this.colorPickerTexture;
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

            if (previousEntry != default)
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
            this.colorPreviewColorPicker.style.backgroundColor = GetCurrentColorPickerColor();
        }

        #region AbstractInspectorField

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public override bool SetValue(Color value)
        {
            if (!this.useAlpha)
                value = new Color(value.r, value.g, value.b, 255);

            return base.SetValue(value);
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        /// <param name="label"></param>
        protected override void NotifyLabelChanged(string label)
        {
            this.defaultLabel.text = label;
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        /// <param name="newValue"></param>
        protected override void NotifyValueChanged(Color newValue)
        {
            this.redSlider.SetValueWithoutNotify((int)(newValue.r * 255));
            this.greenSlider.SetValueWithoutNotify((int)(newValue.g * 255));
            this.blueSlider.SetValueWithoutNotify((int)(newValue.b * 255));
            this.alphaSlider.SetValueWithoutNotify((int)(newValue.a * 255));

            this.colorPreview.style.backgroundColor = newValue;
            this.colorPreview.style.opacity = newValue.a;

            if (this.UseAlpha)
                this.hexaInput.SetValue(new List<string> { '#' + ColorUtility.ToHtmlStringRGBA(newValue) });
            else
                this.hexaInput.SetValue(new List<string> { '#' + ColorUtility.ToHtmlStringRGB(newValue) });
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        protected override void NotifyValueUnkown()
        {
            this.redSlider.SetValueUnknown();
            this.greenSlider.SetValueUnknown();
            this.blueSlider.SetValueUnknown();
            this.alphaSlider.SetValueUnknown();

            this.hexaInput.SetValueWithoutNotify(defaultUnknownValue);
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
                this.activators.Add(new ManipulatorActivationFilter { button = MouseButton.LeftMouse });
                this.active = false;
                this.circle = circle;
                this.colorField = colorField;
            }

            protected override void RegisterCallbacksOnTarget()
            {
                this.target.RegisterCallback<MouseDownEvent>(OnMouseDown);
                this.target.RegisterCallback<MouseMoveEvent>(OnMouseMove);
                this.target.RegisterCallback<MouseUpEvent>(OnMouseUp);
            }

            protected override void UnregisterCallbacksFromTarget()
            {
                this.target.UnregisterCallback<MouseDownEvent>(OnMouseDown);
                this.target.UnregisterCallback<MouseMoveEvent>(OnMouseMove);
                this.target.UnregisterCallback<MouseUpEvent>(OnMouseUp);
            }

            protected void OnMouseDown(MouseDownEvent e)
            {
                if (this.active)
                {
                    e.StopImmediatePropagation();
                    return;
                }

                if (CanStartManipulation(e))
                {
                    this.active = true;
                    this.target.CaptureMouse();
                    e.StopPropagation();

                    float offset = this.circle.resolvedStyle.width / 2;
                    this.circle.style.top = e.localMousePosition.y + offset;
                    this.circle.style.left = e.localMousePosition.x + offset;
                    this.colorField.OnColorPickerColorChanged();
                }
            }

            protected void OnMouseMove(MouseMoveEvent e)
            {
                if (!this.active || !this.target.HasMouseCapture())
                    return;

                int offset = 0;

                float newY = e.localMousePosition.y + offset;
                float newX = e.localMousePosition.x + offset;

                if (newY > this.target.resolvedStyle.height)
                    this.circle.style.top = this.target.resolvedStyle.height;

                else if (newY < 0)
                    this.circle.style.top = 0;
                else
                    this.circle.style.top = newY;

                if (newX > this.target.resolvedStyle.width)
                    this.circle.style.left = this.target.resolvedStyle.width;
                else if (newX < 0)
                    this.circle.style.left = 0;
                else
                    this.circle.style.left = newX;

                this.colorField.OnColorPickerColorChanged();

                e.StopPropagation();
            }

            protected void OnMouseUp(MouseUpEvent e)
            {
                if (!this.active || !this.target.HasMouseCapture() || !CanStopManipulation(e))
                    return;

                this.active = false;
                this.target.ReleaseMouse();
                e.StopPropagation();
            }
        }

        #endregion
    }
}