using DigitalTwinMaker.UI;
using Gfi.Utils.Json;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace DigitalTwinMaker.Inspector
{
    [System.Obsolete("use Inspector color field instead")]
    public class CustomColorField
    {
        private enum ColorChannel { Red, Green, Blue, Alpha }

        public int redValue;
        public int blueValue;
        public int greenValue;
        public int alphaValue = 255;
        private readonly bool isAlphaChannelEnabled;

        public delegate void OnValueChangedDelegate(SerializableColor c, bool firstModification);
        public delegate void OnChanelChangedDelegate(float v, bool firstModification);
        public event OnChanelChangedDelegate OnRedChannelChanged;
        public event OnChanelChangedDelegate OnGreenChannelChanged;
        public event OnChanelChangedDelegate OnBlueChannelChanged;
        public event OnChanelChangedDelegate OnAlphaChannelChanged;
        public event OnValueChangedDelegate OnValueChanged;

        // Booleans to know that it is the first modification of an input.
        private bool isRedFirstModification = false;
        private bool isGreenFirstModification = false;
        private bool isBlueFirstModification = false;
        private bool isAlphaFirstModification = false;
        private readonly bool isValueFirstModification = false;

        #region Components Fields

        public VisualElement root;
        public Foldout defaultFoldout;
        private Label label;
        private VisualElement colorPreviewContainer;
        private VisualElement colorPreview;
        private Slider redSlider;
        private Slider greenSlider;
        private Slider blueSlider;
        private Slider alphaSlider;
        private TextField redInput;
        private TextField blueInput;
        private TextField greenInput;
        private TextField alphaInput;
        private VisualElement redFeedback;
        private VisualElement greenFeedback;
        private VisualElement blueFeedback;
        private CustomTextField hexaInput;

        #endregion

        #region ColorPicker Fields  

        private VisualElement colorPickerPopUp;
        private VisualElement colorPickerPopUpContainer;
        private VisualElement colorPicker;
        private Slider hueSlider;
        private VisualElement colorPickerCircle;
        private VisualElement colorPickedPreview;
        private Texture2D colorPickerTexture;
        private VisualElement lastColorsContainer;
        private const int maxLastColors = 8;
        public static List<Color> lastColors = new();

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

        private bool IsPopOpened = false;

        #endregion

        public static CustomColorField currentPopOpOpen;

        public CustomColorField(VisualElement root, bool isAlphaChannelEnabled = false)
        {
            this.root = root ?? throw new System.ArgumentException("Input Field given to create a CustomColorField is null");

            this.isAlphaChannelEnabled = isAlphaChannelEnabled;

            BindComponentUI(root);

            BindColorPickerUI(root);

            DisplayColorPickerPopUp(false, false);
        }

        public void SetLabel(string label)
        {
            this.label.text = label;
        }

        private void BindComponentUI(VisualElement root)
        {
            //Reorganization
            this.defaultFoldout = root.Q<Foldout>();
            this.label = this.defaultFoldout.Q<Label>();
            this.label.style.flexGrow = 1;

            Toggle defaultToggle = this.defaultFoldout.Q<Toggle>();

            this.colorPreviewContainer = root.Q<VisualElement>("colorPreviewContainer");

            this.defaultFoldout.AddToHeader(this.colorPreviewContainer);

            #region Bind hexa input
            TextField hexaTextField = root.Q<TextField>("hexaInput");
            this.hexaInput = new CustomTextField(hexaTextField);
            defaultToggle[0].Add(hexaTextField);
            hexaTextField.RegisterCallback<MouseDownEvent>(e =>
            {
                e.StopPropagation();
            });
            hexaTextField.RegisterCallback<MouseUpEvent>(e =>
            {
                e.StopPropagation();
            });
            hexaTextField.RegisterCallback<NavigationSubmitEvent>(e =>
            {
                e.StopPropagation();
            });
            hexaTextField.RegisterCallback<FocusOutEvent>(e =>
            {
                string v = this.hexaInput.Value;
                if (v != "---")
                {
                    if (v[0] != '#')
                        v = '#' + v;

                    if (ColorUtility.TryParseHtmlString(v, out Color color))
                    {
                        this.redValue = (int)(color.r * 255);
                        this.blueValue = (int)(color.b * 255);
                        this.greenValue = (int)(color.g * 255);
                        this.alphaValue = (int)(color.a * 255);
                        ChangeColor(false);
                        StoreColor(color);
                    }
                }
            });
            #endregion

            // Color parameter
            this.colorPreview = root.Q<VisualElement>("colorPreview");
            this.colorPreview.RegisterCallback<MouseDownEvent>(e =>
            {
                e.StopPropagation();
                DisplayColorPickerPopUp(!this.IsPopOpened, true);
            });

            #region Sliders binding

            this.redSlider = root.Q<Slider>("redChanelSlider");
            this.greenSlider = root.Q<Slider>("greenChanelSlider");
            this.blueSlider = root.Q<Slider>("blueChanelSlider");
            this.alphaSlider = root.Q<Slider>("alphaChanelSlider");

            this.redInput = root.Q<TextField>("redInput");
            this.greenInput = root.Q<TextField>("greenInput");
            this.blueInput = root.Q<TextField>("blueInput");
            this.alphaInput = root.Q<TextField>("alphaInput");

            this.redFeedback = new VisualElement { name = "red-feeback" };
            this.redFeedback.style.backgroundColor = Color.red;
            this.redFeedback.style.height = new StyleLength(new Length(100, LengthUnit.Percent));
            this.redSlider.Q<VisualElement>("unity-tracker").Add(this.redFeedback);
            this.redSlider.RegisterCallback<FocusInEvent>((e) => { this.isRedFirstModification = true; });
            this.redSlider.RegisterValueChangedCallback(e =>
            {
                if (this.redValue != (int)e.newValue)
                {
                    this.redInput.SetValueWithoutNotify(((int)e.newValue).ToString());
                    this.redValue = (int)e.newValue;
                    ChangeColor(ColorChannel.Red);
                    this.redFeedback.style.width = new StyleLength(new Length(100 * (float)this.redValue / 255, LengthUnit.Percent));
                }
            });

            this.greenFeedback = new VisualElement { name = "green-feeback" };
            this.greenFeedback.style.backgroundColor = Color.green;
            this.greenFeedback.style.height = new StyleLength(new Length(100, LengthUnit.Percent));
            this.greenSlider.Q<VisualElement>("unity-tracker").Add(this.greenFeedback);
            this.greenSlider.RegisterCallback<FocusInEvent>((e) => { this.isGreenFirstModification = true; });
            this.greenSlider.RegisterValueChangedCallback(e =>
            {
                if (this.greenValue != (int)e.newValue)
                {
                    this.greenInput.SetValueWithoutNotify(((int)e.newValue).ToString());
                    this.greenValue = (int)e.newValue;
                    ChangeColor(ColorChannel.Green);
                    this.greenFeedback.style.width = new StyleLength(new Length(100 * (float)this.greenValue / 255, LengthUnit.Percent));
                }
            });

            this.blueFeedback = new VisualElement { name = "blue-feeback" };
            this.blueFeedback.style.backgroundColor = Color.blue;
            this.blueFeedback.style.height = new StyleLength(new Length(100, LengthUnit.Percent));
            this.blueSlider.Q<VisualElement>("unity-tracker").Add(this.blueFeedback);
            this.blueSlider.RegisterCallback<FocusInEvent>((e) => { this.isBlueFirstModification = true; });
            this.blueSlider.RegisterValueChangedCallback(e =>
            {
                if (this.blueValue != (int)e.newValue)
                {
                    this.blueValue = (int)e.newValue;
                    this.blueInput.SetValueWithoutNotify(((int)e.newValue).ToString());
                    ChangeColor(ColorChannel.Blue);
                    this.blueFeedback.style.width = new StyleLength(new Length(100 * (float)this.blueValue / 255, LengthUnit.Percent));
                }
            });

            if (this.isAlphaChannelEnabled)
            {
                this.alphaSlider.RegisterCallback<FocusInEvent>((e) => { this.isAlphaFirstModification = true; });
                this.alphaSlider.RegisterValueChangedCallback(e =>
                {
                    if (this.alphaValue != (int)e.newValue)
                    {
                        this.alphaValue = (int)e.newValue;
                        this.alphaInput.SetValueWithoutNotify(((int)e.newValue).ToString());
                        ChangeColor(ColorChannel.Alpha);
                    }
                });
            }
            else
            {
                this.alphaSlider.style.display = DisplayStyle.None;
            }
            #endregion

            #region Text input

            this.redInput.RegisterCallback<FocusInEvent>(e => { UIManager.Instance.AddVisualElementModified(this.redInput); this.isRedFirstModification = true; });
            this.redInput.RegisterCallback<FocusOutEvent>(e => { UIManager.Instance.RemoveVisualElementModified(this.redInput); });
            this.redInput.RegisterValueChangedCallback(e =>
            {
                if (e.newValue == "---")
                    return;

                (bool valid, int res) = InputValidator.ValidateInt(e.newValue == "" ? "0" : e.newValue);
                if (valid && res != this.redValue)
                {
                    this.redSlider.SetValueWithoutNotify(res);
                    this.redValue = res;
                    ChangeColor(ColorChannel.Red);
                    this.redSlider.Q<VisualElement>("unity-dragger").style.display = DisplayStyle.Flex;
                }
            });

            this.greenInput.RegisterCallback<FocusInEvent>(e => { UIManager.Instance.AddVisualElementModified(this.greenInput); this.isGreenFirstModification = true; });
            this.greenInput.RegisterCallback<FocusOutEvent>(e => { UIManager.Instance.RemoveVisualElementModified(this.greenInput); });
            this.greenInput.RegisterValueChangedCallback(e =>
            {
                if (e.newValue == "---")
                    return;

                (bool valid, int res) = InputValidator.ValidateInt(e.newValue == "" ? "0" : e.newValue);
                if (valid && res != this.greenValue)
                {
                    this.greenValue = res;
                    this.greenSlider.SetValueWithoutNotify(res);
                    ChangeColor(ColorChannel.Green);
                    this.greenSlider.Q<VisualElement>("unity-dragger").style.display = DisplayStyle.Flex;
                }
            });

            this.blueInput.RegisterCallback<FocusInEvent>(e => { UIManager.Instance.AddVisualElementModified(this.blueInput); this.isBlueFirstModification = true; });
            this.blueInput.RegisterCallback<FocusOutEvent>(e => { UIManager.Instance.RemoveVisualElementModified(this.blueInput); });
            this.blueInput.RegisterValueChangedCallback(e =>
            {
                if (e.newValue == "---")
                    return;
                (bool valid, int res) = InputValidator.ValidateInt(e.newValue == "" ? "0" : e.newValue);
                if (valid && this.blueValue != res)
                {
                    this.blueValue = res;
                    this.blueSlider.SetValueWithoutNotify(res);
                    ChangeColor(ColorChannel.Blue);
                    this.blueSlider.Q<VisualElement>("unity-dragger").style.display = DisplayStyle.Flex;
                }
            });

            if (this.isAlphaChannelEnabled)
            {
                this.alphaInput.RegisterCallback<FocusInEvent>(e => { UIManager.Instance.AddVisualElementModified(this.alphaInput); this.isAlphaFirstModification = true; });
                this.alphaInput.RegisterCallback<FocusOutEvent>(e => { UIManager.Instance.RemoveVisualElementModified(this.alphaInput); });
                this.alphaInput.RegisterValueChangedCallback(e =>
                {
                    if (e.newValue == "---")
                        return;
                    (bool valid, int res) = InputValidator.ValidateInt(e.newValue == "" ? "0" : e.newValue);
                    if (valid && this.alphaValue != res)
                    {
                        this.alphaValue = res;
                        this.alphaSlider.SetValueWithoutNotify(res);
                        ChangeColor(ColorChannel.Alpha);
                        this.alphaSlider.Q<VisualElement>("unity-dragger").style.display = DisplayStyle.Flex;
                    }
                });
            }
            else
            {
                this.alphaInput.style.display = DisplayStyle.None;
            }
            #endregion
        }

        /// <summary>
        /// Returns the current color stored by the field.
        /// </summary>
        /// <returns></returns>
        public Color GetCurrentColor()
        {
            return new Color((float)this.redValue / 255, (float)this.greenValue / 255, (float)this.blueValue / 255, (float)this.alphaValue / 255);
        }

        #region Color Picker Methods

        /// <summary>
        /// Displays or not the color picker pop up;
        /// </summary>
        /// <param name="val"></param>
        /// <param name="changeValue"></param>
        public void DisplayColorPickerPopUp(bool val, bool changeValue)
        {
            this.IsPopOpened = val;
            if (val)
            {
                currentPopOpOpen = this;
                UIManager.Instance.document.rootVisualElement.Add(this.colorPickerPopUpContainer);
                this.colorPickerPopUp.Focus();
                UIManager.StartCoroutine(SetPopUpHeight());
                this.colorPickerPopUp.style.left = this.colorPreview.worldBound.x - 253;

                SetColorPickerValue(GetCurrentColor());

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
                currentPopOpOpen = null;
                if (changeValue)
                {
                    Color c = GetCurrentColorPickerColor();
                    SetValue(new List<SerializableColor> { new(c.r, c.g, c.b, c.a) });
                    ChangeColor();
                    StoreColor(c);
                }

                this.colorPickerPopUpContainer.RemoveFromHierarchy();
            }
        }

        private IEnumerator SetPopUpHeight()
        {
            yield return null;

            if (this.colorPreview.worldBound.y > this.colorPickerPopUp.layout.height)
            {
                this.colorPickerPopUp.style.top = this.colorPreview.worldBound.y - 280;
            }
            else
            {
                this.colorPickerPopUp.style.top = this.colorPreview.worldBound.y + 22;
            }
        }

        private void BindColorPickerUI(VisualElement root, int colorPickerSize = 200)
        {
            this.colorPicker = root.Q<VisualElement>("colorPicker");
            this.hueSlider = root.Q<Slider>("hueSlider");
            this.hueSlider.RegisterValueChangedCallback(e =>
            {
                GenerateColorPickerTexture();
            });

            this.hueSlider.style.backgroundImage = GenerateHueSliderBackground(30, 200);

            this.colorPickerCircle = root.Q<VisualElement>("colorPickerCircle");
            this.colorPicker.AddManipulator(new CirclePickerManipulator(this, this.colorPickerCircle));

            this.colorPickedPreview = root.Q<VisualElement>("colorPickedPreview");

            this.colorPickerTexture = new Texture2D(colorPickerSize, colorPickerSize);

            GenerateColorPickerTexture();

            this.colorPickerPopUp = root.Q<VisualElement>("colorPickerPopUp");
            this.colorPickerPopUp.RegisterCallback<MouseDownEvent>(e =>
            {
                e.StopPropagation();
            });
            this.colorPickerPopUpContainer = root.Q<VisualElement>("colorPickerPopUpContainer");
            this.colorPickerPopUpContainer.RegisterCallback<MouseDownEvent>(e =>
            {
                DisplayColorPickerPopUp(false, false);
            });

            root.Q<Button>("closeColorPickerPopUp").clickable.clicked += () => DisplayColorPickerPopUp(false, false);
            root.Q<Button>("colorPickerValidate").clickable.clicked += () => DisplayColorPickerPopUp(false, true);

            this.lastColorsContainer = root.Q<VisualElement>("lastColors");
        }

        public void OnColorPickerColorChanged()
        {
            this.colorPickedPreview.style.backgroundColor = GetCurrentColorPickerColor();
        }

        /// <summary>
        /// Returns the current color selected within the color picker (different from GetCurrentColor).
        /// </summary>
        /// <returns></returns>
        private Color GetCurrentColorPickerColor()
        {
            float h, s, v;
            h = this.hueSlider.value / 100;
            s = (float)(this.colorPickerCircle.resolvedStyle.left + 5) / (float)this.colorPicker.resolvedStyle.width;
            v = 1 - ((float)this.colorPickerCircle.resolvedStyle.top + 5) / (float)this.colorPicker.resolvedStyle.height;
            return Color.HSVToRGB(h, s, v);
        }

        /// <summary>
        /// Generates the color picker background, depending on the hue value.
        /// </summary>
        private void GenerateColorPickerTexture()
        {
            for (int i = 0; i < this.colorPickerTexture.height; i++)
            {
                for (int j = 0; j < this.colorPickerTexture.width; j++)
                {
                    this.colorPickerTexture.SetPixel(i, j, Color.HSVToRGB(this.hueSlider.value / 100, (float)i / this.colorPickerTexture.height, (float)j / this.colorPickerTexture.width));
                }
            }

            this.colorPickerTexture.Apply();

            this.colorPicker.style.backgroundImage = this.colorPickerTexture;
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

        /// <summary>
        /// Sets the color selected by the pop up.
        /// </summary>
        /// <param name="color"></param>
        private void SetColorPickerValue(Color color)
        {
            Color.RGBToHSV(color, out float h, out float s, out float v);
            this.hueSlider.SetValueWithoutNotify(h * 100);
            this.colorPickerCircle.style.left = s * this.colorPickerTexture.width;
            this.colorPickerCircle.style.top = this.colorPickerTexture.height * (1 - v);
            this.colorPickedPreview.style.backgroundColor = color;

            GenerateColorPickerTexture();

            this.colorPickedPreview.style.backgroundColor = color;
        }

        #endregion

        /// <summary>
        /// Prevents a value changement for a Foldout.
        /// </summary>
        /// <param name="f"></param>
        /// <param name="v"></param>
        /// <returns></returns>
        private IEnumerator PreventDefaultFromChangement(Foldout f, bool v)
        {
            yield return null;
            f.value = v;
        }

        /// <summary>
        /// Calls OnValueChanged.
        /// </summary>
        private void ChangeColor(bool updateHex = true)
        {
            if (this.redValue != -1 && this.blueValue != -1 && this.greenValue != -1)
            {
                var color = new Color((float)this.redValue / 255, (float)this.greenValue / 255, (float)this.blueValue / 255, (float)this.alphaValue / 255);
                this.colorPreview.style.backgroundColor = new StyleColor(color);

                if (updateHex)
                {
                    if (this.isAlphaChannelEnabled)
                        this.hexaInput.SetValue(new List<string> { '#' + ColorUtility.ToHtmlStringRGBA(color) });
                    else
                        this.hexaInput.SetValue(new List<string> { '#' + ColorUtility.ToHtmlStringRGB(color) });
                }
            }

            float r = (float)this.redValue / 255;
            float g = (float)this.greenValue / 255;
            float b = (float)this.blueValue / 255;
            float a = 1;

            OnValueChanged?.Invoke(new SerializableColor(r, g, b, a), true);
        }

        /// <summary>
        /// Calls OnValueChanged.
        /// </summary>
        private void ChangeColor(ColorChannel channel)
        {
            float r = (float)this.redValue / 255;
            float g = (float)this.greenValue / 255;
            float b = (float)this.blueValue / 255;
            float a = (float)this.alphaValue / 255;

            if (this.redValue != -1 && this.blueValue != -1 && this.greenValue != -1)
            {
                var color = new Color(r, g, b, a);
                this.colorPreview.style.backgroundColor = new StyleColor(color);

                if (this.isAlphaChannelEnabled)
                    this.hexaInput.SetValue(new List<string> { '#' + ColorUtility.ToHtmlStringRGBA(color) });
                else
                    this.hexaInput.SetValue(new List<string> { '#' + ColorUtility.ToHtmlStringRGB(color) });
            }

            switch (channel)
            {
                case ColorChannel.Red:
                    OnRedChannelChanged?.Invoke(r, this.isRedFirstModification);
                    this.isRedFirstModification = false;
                    break;
                case ColorChannel.Green:
                    OnGreenChannelChanged?.Invoke(g, this.isGreenFirstModification);
                    this.isGreenFirstModification = false;
                    break;
                case ColorChannel.Blue:
                    OnBlueChannelChanged?.Invoke(b, this.isBlueFirstModification);
                    this.isBlueFirstModification = false;
                    break;
                case ColorChannel.Alpha:
                    OnAlphaChannelChanged?.Invoke(a, this.isAlphaFirstModification);
                    this.isAlphaFirstModification = false;
                    break;
                default:
                    break;
            }
        }

        /// <summary>
        /// Sets the color stored by the input field.
        /// </summary>
        /// <param name="colors"></param>
        public void SetValue(List<SerializableColor> colors)
        {
            bool areRedSimilar = true;
            bool areBlueSimilar = true;
            bool areGreenSimilar = true;
            bool areAlphaSimilar = true;

            for (int i = 1; i < colors.Count; i++)
            {
                if (!areRedSimilar && !areGreenSimilar && !areBlueSimilar && !areAlphaSimilar)
                {
                    break;
                }

                if (areRedSimilar)
                    if (colors[i - 1].R != colors[i].R)
                        areRedSimilar = false;

                if (areGreenSimilar)
                    if (colors[i - 1].G != colors[i].G)
                        areGreenSimilar = false;

                if (areBlueSimilar)
                    if (colors[i - 1].B != colors[i].B)
                        areBlueSimilar = false;

                if (areAlphaSimilar)
                    if (colors[i - 1].A != colors[i].A)
                        areAlphaSimilar = false;
            }

            if (!areRedSimilar)
            {
                this.redValue = -1;
                this.redSlider.Q<VisualElement>("unity-dragger").style.display = DisplayStyle.None;
                this.redInput.SetValueWithoutNotify("---");
                this.redFeedback.style.width = 0;
            }
            else
            {
                this.redValue = (int)(colors[0].R * 255);
                this.redSlider.Q<VisualElement>("unity-dragger").style.display = DisplayStyle.Flex;
                this.redSlider.SetValueWithoutNotify(this.redValue);
                this.redInput.SetValueWithoutNotify(this.redValue.ToString());
                this.redFeedback.style.width = new StyleLength(new Length(100 * (float)this.redValue / 255, LengthUnit.Percent));
            }

            if (!areGreenSimilar)
            {
                this.greenValue = -1;
                this.greenSlider.Q<VisualElement>("unity-dragger").style.display = DisplayStyle.None;
                this.greenInput.SetValueWithoutNotify("---");
                this.greenFeedback.style.width = 0;
            }
            else
            {
                this.greenValue = (int)(colors[0].G * 255);
                this.greenSlider.Q<VisualElement>("unity-dragger").style.display = DisplayStyle.Flex;
                this.greenSlider.SetValueWithoutNotify(this.greenValue);
                this.greenInput.SetValueWithoutNotify(this.greenValue.ToString());
                this.greenFeedback.style.width = new StyleLength(new Length(100 * (float)this.greenValue / 255, LengthUnit.Percent));
            }

            if (!areBlueSimilar)
            {
                this.blueValue = -1;
                this.blueSlider.Q<VisualElement>("unity-dragger").style.display = DisplayStyle.None;
                this.blueSlider.SetValueWithoutNotify(this.blueValue);
                this.blueInput.SetValueWithoutNotify("---");
                this.blueFeedback.style.width = 0;
            }
            else
            {
                this.blueValue = (int)(colors[0].B * 255);
                this.blueSlider.Q<VisualElement>("unity-dragger").style.display = DisplayStyle.Flex;
                this.blueSlider.SetValueWithoutNotify(this.blueValue);
                this.blueInput.SetValueWithoutNotify(this.blueValue.ToString());
                this.blueFeedback.style.width = new StyleLength(new Length(100 * (float)this.blueValue / 255, LengthUnit.Percent));
            }

            if (!areAlphaSimilar)
            {
                this.alphaValue = -1;
                this.alphaSlider.Q<VisualElement>("unity-dragger").style.display = DisplayStyle.None;
                this.alphaSlider.SetValueWithoutNotify(this.alphaValue);
                this.alphaInput.SetValueWithoutNotify("---");
            }
            else
            {
                this.alphaValue = (int)(colors[0].A * 255);
                this.alphaSlider.Q<VisualElement>("unity-dragger").style.display = DisplayStyle.Flex;
                this.alphaSlider.SetValueWithoutNotify(this.alphaValue);
                this.alphaInput.SetValueWithoutNotify(this.alphaValue.ToString());
            }

            if (areBlueSimilar && areGreenSimilar && areRedSimilar && areAlphaSimilar)
            {
                var color = new Color((float)this.redValue / 255, (float)this.greenValue / 255, (float)this.blueValue / 255, (float)this.alphaValue / 255);
                this.colorPreview.style.backgroundColor = new StyleColor(color);
                if (this.isAlphaChannelEnabled)
                    this.hexaInput.SetValue(new List<string> { '#' + ColorUtility.ToHtmlStringRGBA(color) });
                else
                    this.hexaInput.SetValue(new List<string> { '#' + ColorUtility.ToHtmlStringRGB(color) });

                SetColorPickerValue(color);
            }
            else
            {
                this.hexaInput.SetValue(new List<string> { "---" });
                this.colorPreview.style.backgroundColor = new StyleColor(Color.black);
                SetColorPickerValue(Color.black);
            }
        }

        /// <summary>
        /// Sets the color stored by the input field.
        /// </summary>
        /// <param name="color"></param>
        public void SetValue(SerializableColor color)
        {
            this.redValue = (int)(color.R * 255);
            this.redSlider.Q<VisualElement>("unity-dragger").style.display = DisplayStyle.Flex;
            this.redSlider.SetValueWithoutNotify(this.redValue);
            this.redInput.SetValueWithoutNotify(this.redValue.ToString());
            this.redFeedback.style.width = new StyleLength(new Length(100 * (float)this.redValue / 255, LengthUnit.Percent));

            this.greenValue = (int)(color.G * 255);
            this.greenSlider.Q<VisualElement>("unity-dragger").style.display = DisplayStyle.Flex;
            this.greenSlider.SetValueWithoutNotify(this.greenValue);
            this.greenInput.SetValueWithoutNotify(this.greenValue.ToString());
            this.greenFeedback.style.width = new StyleLength(new Length(100 * (float)this.greenValue / 255, LengthUnit.Percent));

            this.blueValue = (int)(color.B * 255);
            this.blueSlider.Q<VisualElement>("unity-dragger").style.display = DisplayStyle.Flex;
            this.blueSlider.SetValueWithoutNotify(this.blueValue);
            this.blueInput.SetValueWithoutNotify(this.blueValue.ToString());
            this.blueFeedback.style.width = new StyleLength(new Length(100 * (float)this.blueValue / 255, LengthUnit.Percent));

            this.alphaValue = (int)(color.A * 255);
            this.alphaSlider.Q<VisualElement>("unity-dragger").style.display = DisplayStyle.Flex;
            this.alphaSlider.SetValueWithoutNotify(this.alphaValue);
            this.alphaInput.SetValueWithoutNotify(this.alphaValue.ToString());

            var c = new Color((float)this.redValue / 255, (float)this.greenValue / 255, (float)this.blueValue / 255, (float)this.alphaValue / 255);
            this.colorPreview.style.backgroundColor = new StyleColor(c);
            if (this.isAlphaChannelEnabled)
                this.hexaInput.SetValue(new List<string> { '#' + ColorUtility.ToHtmlStringRGBA(c) });
            else
                this.hexaInput.SetValue(new List<string> { '#' + ColorUtility.ToHtmlStringRGB(c) });

            SetColorPickerValue(c);

        }

        public override string ToString()
        {
            return "ColorInput : R " + this.redValue + " G : " + this.greenValue + " B : " + this.blueValue;
        }
    }

    /// <summary>
    /// Manipulator to enable the control of the circle within the color picker.
    /// </summary>
    internal class CirclePickerManipulator : MouseManipulator
    {

        protected bool m_Active;
        private readonly CustomColorField colorPicker;
        private readonly VisualElement circle;

        public CirclePickerManipulator(CustomColorField colorPicker, VisualElement circle)
        {
            this.activators.Add(new ManipulatorActivationFilter { button = MouseButton.LeftMouse });
            this.m_Active = false;
            this.circle = circle;
            this.colorPicker = colorPicker;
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
            if (this.m_Active)
            {
                e.StopImmediatePropagation();
                return;
            }

            if (CanStartManipulation(e))
            {
                this.m_Active = true;
                this.target.CaptureMouse();
                e.StopPropagation();

                float offset = this.circle.resolvedStyle.width / 2;
                this.circle.style.top = e.localMousePosition.y + offset;
                this.circle.style.left = e.localMousePosition.x + offset;
                this.colorPicker.OnColorPickerColorChanged();
            }
        }

        protected void OnMouseMove(MouseMoveEvent e)
        {
            if (!this.m_Active || !this.target.HasMouseCapture())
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

            this.colorPicker.OnColorPickerColorChanged();

            e.StopPropagation();
        }

        protected void OnMouseUp(MouseUpEvent e)
        {
            if (!this.m_Active || !this.target.HasMouseCapture() || !CanStopManipulation(e))
                return;

            this.m_Active = false;
            this.target.ReleaseMouse();
            e.StopPropagation();
        }
    }
}
