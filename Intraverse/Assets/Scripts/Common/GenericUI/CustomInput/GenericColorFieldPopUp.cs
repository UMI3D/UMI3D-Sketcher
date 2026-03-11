#if UNITY_REFERENCES
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.UIElements;

namespace Intraverse.Common.GenericUIElement.CustomElement
{
    public class GenericColorFieldPopUp : VisualElement
    {
        private GenericColorField colorField;

        private Texture2D colorPickerTexture;

        private Slider hueSlider;

        private IntegerField redField, greenField, blueField, alphaField;

        private VisualElement picker, circle, preview, popup;

        private TextField hexafield;

        private Color currentColor;

        private float hue = -1f;

        public GenericColorFieldPopUp(GenericColorField colorField)
        {
            this.colorField = colorField;

            this.style.position = Position.Absolute;
            this.style.width = new Length(100, LengthUnit.Percent);
            this.style.height = new Length(100, LengthUnit.Percent);
            this.RegisterCallback<MouseDownEvent>(e =>
            {
                if (e.button == (int)MouseButton.LeftMouse && e.target == this)
                    Close();
            });

            this.popup = new();
            this.popup.AddToClassList("color-field-popup");
            this.Add(this.popup);

            Button closeButton = new();
            closeButton.AddToClassList("color-field-popup__close-button");
            closeButton.clickable.clicked += Close;
            this.popup.Add(closeButton);

            VisualElement pickerContainer = new();
            pickerContainer.AddToClassList("color-field-popup__picker-container");
            this.popup.Add(pickerContainer);

            this.picker = new();

            this.circle = new();
            this.circle.AddToClassList("color-field-popup__picker__circle");
            this.picker.Add(this.circle);
            VisualElement subCircle = new();
            subCircle.AddToClassList("color-field-popup__picker__circle__sub");
            this.circle.Add(subCircle);

            this.picker.AddToClassList("color-field-popup__picker");
            this.picker.AddManipulator(new CirclePickerManipulator(this, this.circle));
            pickerContainer.Add(this.picker);

            this.hueSlider = new(0f, 100f, SliderDirection.Vertical);
            this.hueSlider.AddToClassList("color-field-popup__hue-slider");
            this.hueSlider.style.backgroundImage = GenerateHueSliderBackground(20, 100);
            this.hueSlider.RegisterValueChangedCallback(e =>
            {
                OnColorHueSliderChanged(e.newValue / 100f);
            });

            pickerContainer.Add(this.hueSlider);

            VisualElement bottomContainer = new();
            bottomContainer.AddToClassList("color-field-popup__bottom");
            this.popup.Add(bottomContainer);

            this.redField = new("R");
            this.redField.AddToClassList("color-field-popup__bottom__color-field");
            this.redField.RegisterCallback<FocusOutEvent>(e =>
            {
                SetCurrentColor(new Color(Mathf.Clamp(this.redField.value, 0f, 255f) / 255, this.currentColor.g, this.currentColor.b, this.currentColor.a));
            });

            this.greenField = new("G");
            this.greenField.AddToClassList("color-field-popup__bottom__color-field");
            this.greenField.RegisterCallback<FocusOutEvent>(e =>
            {
                SetCurrentColor(new Color(this.currentColor.r, Mathf.Clamp(this.greenField.value, 0f, 255f) / 255, this.currentColor.b, this.currentColor.a));
            });

            this.blueField = new("B");
            this.blueField.AddToClassList("color-field-popup__bottom__color-field");
            this.blueField.RegisterCallback<FocusOutEvent>(e =>
            {
                SetCurrentColor(new Color(this.currentColor.r, this.currentColor.g, Mathf.Clamp(this.blueField.value, 0f, 255f) / 255, this.currentColor.a));
            });

            VisualElement rgbContainer = new();
            rgbContainer.AddToClassList("color-field-popup__bottom__rbg-container");
            bottomContainer.Add(rgbContainer);
            rgbContainer.Add(this.redField);
            rgbContainer.Add(this.greenField);
            rgbContainer.Add(this.blueField);

            this.alphaField = new("A");
            this.alphaField.AddToClassList("color-field-popup__bottom__color-field");
            this.alphaField.RegisterCallback<FocusOutEvent>(e =>
            {
                SetCurrentColor(new Color(this.currentColor.r, this.currentColor.g, this.currentColor.b, Mathf.Clamp(this.alphaField.value, 0f, 255f) / 255));
            });
            bottomContainer.Add(this.alphaField);

            this.hexafield = new("Hexa");
            this.hexafield.AddToClassList("color-field-popup__bottom__color-field");
            this.hexafield.RegisterCallback<FocusOutEvent>(e =>
            {
                string val = this.hexafield.value;

                if (!val.StartsWith("#"))
                    val = "#" + val;

                if (ColorUtility.TryParseHtmlString(val, out Color c))
                    SetCurrentColor(c);
            });
            bottomContainer.Add(this.hexafield);

            VisualElement previewContainer = new();
            previewContainer.AddToClassList("color-field-popup__bottom__preview-container");
            bottomContainer.Add(previewContainer);

            this.preview = new();
            this.preview.AddToClassList("color-field-popup__bottom__preview");
            previewContainer.Add(this.preview);

            Button validateButton = new() { text = "OK" };
            validateButton.AddToClassList("simple-button");
            validateButton.AddToClassList("color-field-popup__validate-button");
            validateButton.clickable.clicked += () =>
            {
                colorField.SetValue(this.currentColor);
                Close();
            };
            previewContainer.Add(validateButton);

            this.colorPickerTexture = new Texture2D(150, 150);

            GenerateColorPickerPaletteTexture();
        }

        internal void SetCurrentColor(Color color, bool force = false)
        {
            bool equal = this.currentColor == color;
            if (equal && !force)
                return;

            this.currentColor = color;

            Color.RGBToHSV(this.currentColor, out float h, out float s, out float v);

            this.circle.transform.position = new Vector2((s * this.picker.localBound.width) - (this.circle.localBound.width / 2), ((1 - v) * this.picker.localBound.height) - (this.circle.localBound.height / 2));

            if (!(equal && force))
                this.hueSlider.SetValueWithoutNotify(h * 100);

            this.redField.SetValueWithoutNotify((int)(this.currentColor.r * 255));
            this.greenField.SetValueWithoutNotify((int)(this.currentColor.g * 255));
            this.blueField.SetValueWithoutNotify((int)(this.currentColor.b * 255));
            this.alphaField.SetValueWithoutNotify((int)(this.currentColor.a * 255));

            this.hexafield.SetValueWithoutNotify("#" + ColorUtility.ToHtmlStringRGB(this.currentColor));

            this.preview.style.backgroundColor = this.currentColor;

            GenerateColorPickerPaletteTexture();
        }

        public async void Open(Vector2 worldPos)
        {
            this.colorField.panel.visualTree.Children().ToList().FirstOrDefault()?.Add(this);

            this.popup.transform.position = (worldPos.y > Screen.height / 2) ? (worldPos - (Vector2.up * 300)) : worldPos;
            if (worldPos.x < 250)
                this.popup.transform.position += Vector3.right * 250;

            await Task.Yield();

            if (this.colorField.IsValueDefined)
                SetCurrentColor(this.colorField.Value, true);
            else
                SetCurrentColor(new Color(0, 0, 0, 0), true);
        }

        public void Close() => this.RemoveFromHierarchy();

        /// <summary>
        /// Generates the color picker background, depending on the hue value.
        /// </summary>
        private void GenerateColorPickerPaletteTexture()
        {
            float currentHue = this.hueSlider.value / 100f;

            if (this.hue != currentHue)
            {
                this.hue = currentHue;

                for (int i = 0; i < this.colorPickerTexture.height; i++)
                {
                    for (int j = 0; j < this.colorPickerTexture.width; j++)
                    {
                        this.colorPickerTexture.SetPixel(i, j, Color.HSVToRGB(this.hueSlider.value / 100f, (float)i / this.colorPickerTexture.height, (float)j / this.colorPickerTexture.width));
                    }
                }

                this.colorPickerTexture.Apply();

                this.picker.style.backgroundImage = this.colorPickerTexture;
            }
        }

        private void OnColorPickerColorChanged(float saturation, float lightness) => SetCurrentColor(Color.HSVToRGB(this.hueSlider.value / 100f, saturation, lightness));

        private void OnColorHueSliderChanged(float hue)
        {
            Color.RGBToHSV(this.currentColor, out float _, out float s, out float v);

            SetCurrentColor(Color.HSVToRGB(hue, s, v), true);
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

        #region Manipulator 

        /// <summary>
        /// Manipulator to enable the control of the circle within the color picker.
        /// </summary>
        private class CirclePickerManipulator : MouseManipulator
        {

            protected bool active;
            private readonly VisualElement circle;
            private readonly GenericColorFieldPopUp colorFieldPopUp;

            public CirclePickerManipulator(GenericColorFieldPopUp colorFieldPopUp, VisualElement circle)
            {
                this.activators.Add(new ManipulatorActivationFilter { button = MouseButton.LeftMouse });
                this.active = false;
                this.circle = circle;
                this.colorFieldPopUp = colorFieldPopUp;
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

                    SetCirclePosition(e.localMousePosition.x, e.localMousePosition.y);
                }
            }

            protected void OnMouseMove(MouseMoveEvent e)
            {
                if (!this.active || !this.target.HasMouseCapture())
                    return;

                SetCirclePosition(e.localMousePosition.x, e.localMousePosition.y);

                e.StopPropagation();
            }

            private void SetCirclePosition(float localMouseX, float localMouseY)
            {
                float newX = Mathf.Clamp(localMouseX, 0f, this.target.localBound.width);
                float newY = Mathf.Clamp(localMouseY, 0f, this.target.localBound.height);
                this.circle.transform.position = new Vector2(newX, newY) - (this.circle.localBound.size / 2f);

                this.colorFieldPopUp.OnColorPickerColorChanged(newX / this.target.localBound.width, 1 - (newY / this.target.localBound.height));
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
#endif