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
        public static List<Color> lastColors = new List<Color>();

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

        private bool IsPopOpened = false;

        #endregion

        public static CustomColorField currentPopOpOpen;

        public CustomColorField(VisualElement root, bool isAlphaChannelEnabled = false)
        {
            if (root == null)
                throw new System.ArgumentException("Input Field given to create a CustomColorField is null");

            this.root = root;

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
            defaultFoldout = root.Q<Foldout>();
            label = defaultFoldout.Q<Label>();
            label.style.flexGrow = 1;

            Toggle defaultToggle = defaultFoldout.Q<Toggle>();

            colorPreviewContainer = root.Q<VisualElement>("colorPreviewContainer");

            defaultFoldout.AddToHeader(colorPreviewContainer);

            #region Bind hexa input
            TextField hexaTextField = root.Q<TextField>("hexaInput");
            hexaInput = new CustomTextField(hexaTextField);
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
                string v = hexaInput.Value;
                if (v != "---")
                {
                    if (v[0] != '#')
                        v = '#' + v;

                    if (ColorUtility.TryParseHtmlString(v, out Color color))
                    {
                        redValue = (int)(color.r * 255);
                        blueValue = (int)(color.b * 255);
                        greenValue = (int)(color.g * 255);
                        alphaValue = (int)(color.a * 255);
                        ChangeColor(false);
                        StoreColor(color);
                    }
                }
            });
            #endregion

            // Color parameter
            colorPreview = root.Q<VisualElement>("colorPreview");
            colorPreview.RegisterCallback<MouseDownEvent>(e =>
            {
                e.StopPropagation();
                DisplayColorPickerPopUp(!IsPopOpened, true);
            });

            #region Sliders binding

            redSlider = root.Q<Slider>("redChanelSlider");
            greenSlider = root.Q<Slider>("greenChanelSlider");
            blueSlider = root.Q<Slider>("blueChanelSlider");
            alphaSlider = root.Q<Slider>("alphaChanelSlider");

            redInput = root.Q<TextField>("redInput");
            greenInput = root.Q<TextField>("greenInput");
            blueInput = root.Q<TextField>("blueInput");
            alphaInput = root.Q<TextField>("alphaInput");

            redFeedback = new VisualElement { name = "red-feeback" };
            redFeedback.style.backgroundColor = Color.red;
            redFeedback.style.height = new StyleLength(new Length(100, LengthUnit.Percent));
            redSlider.Q<VisualElement>("unity-tracker").Add(redFeedback);
            redSlider.RegisterCallback<FocusInEvent>((e) => { isRedFirstModification = true; });
            redSlider.RegisterValueChangedCallback(e =>
            {
                if (redValue != (int)e.newValue)
                {
                    redInput.SetValueWithoutNotify(((int)e.newValue).ToString());
                    redValue = (int)e.newValue;
                    ChangeColor(ColorChannel.Red);
                    redFeedback.style.width = new StyleLength(new Length(100 * (float)redValue / 255, LengthUnit.Percent));
                }
            });

            greenFeedback = new VisualElement { name = "green-feeback" };
            greenFeedback.style.backgroundColor = Color.green;
            greenFeedback.style.height = new StyleLength(new Length(100, LengthUnit.Percent));
            greenSlider.Q<VisualElement>("unity-tracker").Add(greenFeedback);
            greenSlider.RegisterCallback<FocusInEvent>((e) => { isGreenFirstModification = true; });
            greenSlider.RegisterValueChangedCallback(e =>
            {
                if (greenValue != (int)e.newValue)
                {
                    greenInput.SetValueWithoutNotify(((int)e.newValue).ToString());
                    greenValue = (int)e.newValue;
                    ChangeColor(ColorChannel.Green);
                    greenFeedback.style.width = new StyleLength(new Length(100 * (float)greenValue / 255, LengthUnit.Percent));
                }
            });

            blueFeedback = new VisualElement { name = "blue-feeback" };
            blueFeedback.style.backgroundColor = Color.blue;
            blueFeedback.style.height = new StyleLength(new Length(100, LengthUnit.Percent));
            blueSlider.Q<VisualElement>("unity-tracker").Add(blueFeedback);
            blueSlider.RegisterCallback<FocusInEvent>((e) => { isBlueFirstModification = true; });
            blueSlider.RegisterValueChangedCallback(e =>
            {
                if (blueValue != (int)e.newValue)
                {
                    blueValue = (int)e.newValue;
                    blueInput.SetValueWithoutNotify(((int)e.newValue).ToString());
                    ChangeColor(ColorChannel.Blue);
                    blueFeedback.style.width = new StyleLength(new Length(100 * (float)blueValue / 255, LengthUnit.Percent));
                }
            });

            if (isAlphaChannelEnabled)
            {
                alphaSlider.RegisterCallback<FocusInEvent>((e) => { isAlphaFirstModification = true; });
                alphaSlider.RegisterValueChangedCallback(e =>
                {
                    if (alphaValue != (int)e.newValue)
                    {
                        alphaValue = (int)e.newValue;
                        alphaInput.SetValueWithoutNotify(((int)e.newValue).ToString());
                        ChangeColor(ColorChannel.Alpha);
                    }
                });
            }
            else
            {
                alphaSlider.style.display = DisplayStyle.None;
            }
            #endregion

            #region Text input

            redInput.RegisterCallback<FocusInEvent>(e => { UIManager.Instance.inputBeingModified.Add(redInput); isRedFirstModification = true; });
            redInput.RegisterCallback<FocusOutEvent>(e => { UIManager.Instance.inputBeingModified.Remove(redInput); });
            redInput.RegisterValueChangedCallback(e =>
            {
                if (e.newValue == "---")
                    return;

                (bool valid, int res) = InputValidator.ValidateInt(e.newValue == "" ? "0" : e.newValue);
                if (valid && res != redValue)
                {
                    redSlider.SetValueWithoutNotify(res);
                    redValue = res;
                    ChangeColor(ColorChannel.Red);
                    redSlider.Q<VisualElement>("unity-dragger").style.display = DisplayStyle.Flex;
                }
            });

            greenInput.RegisterCallback<FocusInEvent>(e => { UIManager.Instance.inputBeingModified.Add(greenInput); isGreenFirstModification = true; });
            greenInput.RegisterCallback<FocusOutEvent>(e => { UIManager.Instance.inputBeingModified.Remove(greenInput); });
            greenInput.RegisterValueChangedCallback(e =>
            {
                if (e.newValue == "---")
                    return;

                (bool valid, int res) = InputValidator.ValidateInt(e.newValue == "" ? "0" : e.newValue);
                if (valid && res != greenValue)
                {
                    greenValue = res;
                    greenSlider.SetValueWithoutNotify(res);
                    ChangeColor(ColorChannel.Green);
                    greenSlider.Q<VisualElement>("unity-dragger").style.display = DisplayStyle.Flex;
                }
            });

            blueInput.RegisterCallback<FocusInEvent>(e => { UIManager.Instance.inputBeingModified.Add(blueInput); isBlueFirstModification = true; });
            blueInput.RegisterCallback<FocusOutEvent>(e => { UIManager.Instance.inputBeingModified.Remove(blueInput); });
            blueInput.RegisterValueChangedCallback(e =>
            {
                if (e.newValue == "---")
                    return;
                (bool valid, int res) = InputValidator.ValidateInt(e.newValue == "" ? "0" : e.newValue);
                if (valid && blueValue != res)
                {
                    blueValue = res;
                    blueSlider.SetValueWithoutNotify(res);
                    ChangeColor(ColorChannel.Blue);
                    blueSlider.Q<VisualElement>("unity-dragger").style.display = DisplayStyle.Flex;
                }
            });

            if (isAlphaChannelEnabled)
            {
                alphaInput.RegisterCallback<FocusInEvent>(e => { UIManager.Instance.inputBeingModified.Add(alphaInput); isAlphaFirstModification = true; });
                alphaInput.RegisterCallback<FocusOutEvent>(e => { UIManager.Instance.inputBeingModified.Remove(alphaInput); });
                alphaInput.RegisterValueChangedCallback(e =>
                {
                    if (e.newValue == "---")
                        return;
                    (bool valid, int res) = InputValidator.ValidateInt(e.newValue == "" ? "0" : e.newValue);
                    if (valid && alphaValue != res)
                    {
                        alphaValue = res;
                        alphaSlider.SetValueWithoutNotify(res);
                        ChangeColor(ColorChannel.Alpha);
                        alphaSlider.Q<VisualElement>("unity-dragger").style.display = DisplayStyle.Flex;
                    }
                });
            }
            else
            {
                alphaInput.style.display = DisplayStyle.None;
            }
            #endregion
        }

        /// <summary>
        /// Returns the current color stored by the field.
        /// </summary>
        /// <returns></returns>
        public Color GetCurrentColor()
        {
            return new Color((float)redValue / 255, (float)greenValue / 255, (float)blueValue / 255, (float)alphaValue / 255);
        }

        #region Color Picker Methods

        /// <summary>
        /// Displays or not the color picker pop up;
        /// </summary>
        /// <param name="val"></param>
        /// <param name="changeValue"></param>
        public void DisplayColorPickerPopUp(bool val, bool changeValue)
        {
            IsPopOpened = val;
            if (val)
            {
                currentPopOpOpen = this;
                UIManager.Instance.document.rootVisualElement.Add(colorPickerPopUpContainer);
                colorPickerPopUp.Focus();
                UIManager.StartCoroutine(SetPopUpHeight());
                colorPickerPopUp.style.left = colorPreview.worldBound.x - 253;

                SetColorPickerValue(GetCurrentColor());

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
                currentPopOpOpen = null;
                if (changeValue)
                {
                    Color c = GetCurrentColorPickerColor();
                    SetValue(new List<SerializableColor> { new SerializableColor(c.r, c.g, c.b, c.a) });
                    ChangeColor();
                    StoreColor(c);
                }
                colorPickerPopUpContainer.RemoveFromHierarchy();
            }
        }

        private IEnumerator SetPopUpHeight()
        {
            yield return null;

            if (colorPreview.worldBound.y > colorPickerPopUp.layout.height)
            {
                colorPickerPopUp.style.top = colorPreview.worldBound.y - 280;
            }
            else
            {
                colorPickerPopUp.style.top = colorPreview.worldBound.y + 22;
            }
        }

        private void BindColorPickerUI(VisualElement root, int colorPickerSize = 200)
        {
            colorPicker = root.Q<VisualElement>("colorPicker");
            hueSlider = root.Q<Slider>("hueSlider");
            hueSlider.RegisterValueChangedCallback(e =>
            {
                GenerateColorPickerTexture();
            });

            hueSlider.style.backgroundImage = GenerateHueSliderBackground(30, 200);

            colorPickerCircle = root.Q<VisualElement>("colorPickerCircle");
            colorPicker.AddManipulator(new CirclePickerManipulator(this, colorPickerCircle));

            colorPickedPreview = root.Q<VisualElement>("colorPickedPreview");

            colorPickerTexture = new Texture2D(colorPickerSize, colorPickerSize);

            GenerateColorPickerTexture();

            colorPickerPopUp = root.Q<VisualElement>("colorPickerPopUp");
            colorPickerPopUp.RegisterCallback<MouseDownEvent>(e =>
            {
                e.StopPropagation();
            });
            colorPickerPopUpContainer = root.Q<VisualElement>("colorPickerPopUpContainer");
            colorPickerPopUpContainer.RegisterCallback<MouseDownEvent>(e =>
            {
                DisplayColorPickerPopUp(false, false);
            });

            root.Q<Button>("closeColorPickerPopUp").clickable.clicked += () => DisplayColorPickerPopUp(false, false);
            root.Q<Button>("colorPickerValidate").clickable.clicked += () => DisplayColorPickerPopUp(false, true);

            lastColorsContainer = root.Q<VisualElement>("lastColors");
        }

        public void OnColorPickerColorChanged()
        {
            colorPickedPreview.style.backgroundColor = GetCurrentColorPickerColor();
        }

        /// <summary>
        /// Returns the current color selected within the color picker (different from GetCurrentColor).
        /// </summary>
        /// <returns></returns>
        private Color GetCurrentColorPickerColor()
        {
            float h, s, v;
            h = hueSlider.value / 100;
            s = (float)(colorPickerCircle.resolvedStyle.left + 5) / (float)colorPicker.resolvedStyle.width;
            v = 1 - ((float)colorPickerCircle.resolvedStyle.top + 5) / (float)colorPicker.resolvedStyle.height;
            return Color.HSVToRGB(h, s, v);
        }

        /// <summary>
        /// Generates the color picker background, depending on the hue value.
        /// </summary>
        private void GenerateColorPickerTexture()
        {
            for (int i = 0; i < colorPickerTexture.height; i++)
            {
                for (int j = 0; j < colorPickerTexture.width; j++)
                {
                    colorPickerTexture.SetPixel(i, j, Color.HSVToRGB(hueSlider.value / 100, (float)i / colorPickerTexture.height, (float)j / colorPickerTexture.width));
                }
            }
            colorPickerTexture.Apply();

            colorPicker.style.backgroundImage = colorPickerTexture;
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
            hueSlider.SetValueWithoutNotify(h * 100);
            colorPickerCircle.style.left = s * colorPickerTexture.width;
            colorPickerCircle.style.top = colorPickerTexture.height * (1 - v);
            colorPickedPreview.style.backgroundColor = color;

            GenerateColorPickerTexture();

            colorPickedPreview.style.backgroundColor = color;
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
            if (redValue != -1 && blueValue != -1 && greenValue != -1)
            {
                var color = new Color((float)redValue / 255, (float)greenValue / 255, (float)blueValue / 255, (float)alphaValue / 255);
                colorPreview.style.backgroundColor = new StyleColor(color);

                if (updateHex)
                {
                    if (isAlphaChannelEnabled)
                        hexaInput.SetValue(new List<string> { '#' + ColorUtility.ToHtmlStringRGBA(color) });
                    else
                        hexaInput.SetValue(new List<string> { '#' + ColorUtility.ToHtmlStringRGB(color) });
                }
            }

            float r = (float)redValue / 255;
            float g = (float)greenValue / 255;
            float b = (float)blueValue / 255;
            float a = 1;

            OnValueChanged?.Invoke(new SerializableColor(r, g, b, a), true);
        }

        /// <summary>
        /// Calls OnValueChanged.
        /// </summary>
        private void ChangeColor(ColorChannel channel)
        {
            float r = (float)redValue / 255;
            float g = (float)greenValue / 255;
            float b = (float)blueValue / 255;
            float a = (float)alphaValue / 255;

            if (redValue != -1 && blueValue != -1 && greenValue != -1)
            {
                var color = new Color(r, g, b, a);
                colorPreview.style.backgroundColor = new StyleColor(color);

                if (isAlphaChannelEnabled)
                    hexaInput.SetValue(new List<string> { '#' + ColorUtility.ToHtmlStringRGBA(color) });
                else
                    hexaInput.SetValue(new List<string> { '#' + ColorUtility.ToHtmlStringRGB(color) });
            }



            switch (channel)
            {
                case ColorChannel.Red:
                    OnRedChannelChanged?.Invoke(r, isRedFirstModification);
                    isRedFirstModification = false;
                    break;
                case ColorChannel.Green:
                    OnGreenChannelChanged?.Invoke(g, isGreenFirstModification);
                    isGreenFirstModification = false;
                    break;
                case ColorChannel.Blue:
                    OnBlueChannelChanged?.Invoke(b, isBlueFirstModification);
                    isBlueFirstModification = false;
                    break;
                case ColorChannel.Alpha:
                    OnAlphaChannelChanged?.Invoke(a, isAlphaFirstModification);
                    isAlphaFirstModification = false;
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
                redValue = -1;
                redSlider.Q<VisualElement>("unity-dragger").style.display = DisplayStyle.None;
                redInput.SetValueWithoutNotify("---");
                redFeedback.style.width = 0;
            }
            else
            {
                redValue = (int)(colors[0].R * 255);
                redSlider.Q<VisualElement>("unity-dragger").style.display = DisplayStyle.Flex;
                redSlider.SetValueWithoutNotify(redValue);
                redInput.SetValueWithoutNotify(redValue.ToString());
                redFeedback.style.width = new StyleLength(new Length(100 * (float)redValue / 255, LengthUnit.Percent));
            }

            if (!areGreenSimilar)
            {
                greenValue = -1;
                greenSlider.Q<VisualElement>("unity-dragger").style.display = DisplayStyle.None;
                greenInput.SetValueWithoutNotify("---");
                greenFeedback.style.width = 0;
            }
            else
            {
                greenValue = (int)(colors[0].G * 255);
                greenSlider.Q<VisualElement>("unity-dragger").style.display = DisplayStyle.Flex;
                greenSlider.SetValueWithoutNotify(greenValue);
                greenInput.SetValueWithoutNotify(greenValue.ToString());
                greenFeedback.style.width = new StyleLength(new Length(100 * (float)greenValue / 255, LengthUnit.Percent));
            }

            if (!areBlueSimilar)
            {
                blueValue = -1;
                blueSlider.Q<VisualElement>("unity-dragger").style.display = DisplayStyle.None;
                blueSlider.SetValueWithoutNotify(blueValue);
                blueInput.SetValueWithoutNotify("---");
                blueFeedback.style.width = 0;
            }
            else
            {
                blueValue = (int)(colors[0].B * 255);
                blueSlider.Q<VisualElement>("unity-dragger").style.display = DisplayStyle.Flex;
                blueSlider.SetValueWithoutNotify(blueValue);
                blueInput.SetValueWithoutNotify(blueValue.ToString());
                blueFeedback.style.width = new StyleLength(new Length(100 * (float)blueValue / 255, LengthUnit.Percent));
            }

            if (!areAlphaSimilar)
            {
                alphaValue = -1;
                alphaSlider.Q<VisualElement>("unity-dragger").style.display = DisplayStyle.None;
                alphaSlider.SetValueWithoutNotify(alphaValue);
                alphaInput.SetValueWithoutNotify("---");
            }
            else
            {
                alphaValue = (int)(colors[0].A * 255);
                alphaSlider.Q<VisualElement>("unity-dragger").style.display = DisplayStyle.Flex;
                alphaSlider.SetValueWithoutNotify(alphaValue);
                alphaInput.SetValueWithoutNotify(alphaValue.ToString());
            }

            if (areBlueSimilar && areGreenSimilar && areRedSimilar && areAlphaSimilar)
            {
                var color = new Color((float)redValue / 255, (float)greenValue / 255, (float)blueValue / 255, (float)alphaValue / 255);
                colorPreview.style.backgroundColor = new StyleColor(color);
                if (isAlphaChannelEnabled)
                    hexaInput.SetValue(new List<string> { '#' + ColorUtility.ToHtmlStringRGBA(color) });
                else
                    hexaInput.SetValue(new List<string> { '#' + ColorUtility.ToHtmlStringRGB(color) });

                SetColorPickerValue(color);
            }
            else
            {
                hexaInput.SetValue(new List<string> { "---" });
                colorPreview.style.backgroundColor = new StyleColor(Color.black);
                SetColorPickerValue(Color.black);
            }
        }

        /// <summary>
        /// Sets the color stored by the input field.
        /// </summary>
        /// <param name="color"></param>
        public void SetValue(SerializableColor color)
        {
            redValue = (int)(color.R * 255);
            redSlider.Q<VisualElement>("unity-dragger").style.display = DisplayStyle.Flex;
            redSlider.SetValueWithoutNotify(redValue);
            redInput.SetValueWithoutNotify(redValue.ToString());
            redFeedback.style.width = new StyleLength(new Length(100 * (float)redValue / 255, LengthUnit.Percent));

            greenValue = (int)(color.G * 255);
            greenSlider.Q<VisualElement>("unity-dragger").style.display = DisplayStyle.Flex;
            greenSlider.SetValueWithoutNotify(greenValue);
            greenInput.SetValueWithoutNotify(greenValue.ToString());
            greenFeedback.style.width = new StyleLength(new Length(100 * (float)greenValue / 255, LengthUnit.Percent));

            blueValue = (int)(color.B * 255);
            blueSlider.Q<VisualElement>("unity-dragger").style.display = DisplayStyle.Flex;
            blueSlider.SetValueWithoutNotify(blueValue);
            blueInput.SetValueWithoutNotify(blueValue.ToString());
            blueFeedback.style.width = new StyleLength(new Length(100 * (float)blueValue / 255, LengthUnit.Percent));

            alphaValue = (int)(color.A * 255);
            alphaSlider.Q<VisualElement>("unity-dragger").style.display = DisplayStyle.Flex;
            alphaSlider.SetValueWithoutNotify(alphaValue);
            alphaInput.SetValueWithoutNotify(alphaValue.ToString());

            var c = new Color((float)redValue / 255, (float)greenValue / 255, (float)blueValue / 255, (float)alphaValue / 255);
            colorPreview.style.backgroundColor = new StyleColor(c);
            if (isAlphaChannelEnabled)
                hexaInput.SetValue(new List<string> { '#' + ColorUtility.ToHtmlStringRGBA(c) });
            else
                hexaInput.SetValue(new List<string> { '#' + ColorUtility.ToHtmlStringRGB(c) });

            SetColorPickerValue(c);

        }

        public override string ToString()
        {
            return "ColorInput : R " + redValue + " G : " + greenValue + " B : " + blueValue;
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
            activators.Add(new ManipulatorActivationFilter { button = MouseButton.LeftMouse });
            m_Active = false;
            this.circle = circle;
            this.colorPicker = colorPicker;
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
            if (m_Active)
            {
                e.StopImmediatePropagation();
                return;
            }

            if (CanStartManipulation(e))
            {
                m_Active = true;
                target.CaptureMouse();
                e.StopPropagation();

                float offset = circle.resolvedStyle.width / 2;
                circle.style.top = e.localMousePosition.y + offset;
                circle.style.left = e.localMousePosition.x + offset;
                colorPicker.OnColorPickerColorChanged();
            }
        }

        protected void OnMouseMove(MouseMoveEvent e)
        {
            if (!m_Active || !target.HasMouseCapture())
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

            colorPicker.OnColorPickerColorChanged();

            e.StopPropagation();
        }

        protected void OnMouseUp(MouseUpEvent e)
        {
            if (!m_Active || !target.HasMouseCapture() || !CanStopManipulation(e))
                return;

            m_Active = false;
            target.ReleaseMouse();
            e.StopPropagation();
        }
    }

}
