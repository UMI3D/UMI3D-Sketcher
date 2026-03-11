using DigitalTwinMaker.Inspector;
using DigitalTwinMaker.UI;
using System;
using System.Collections.Generic;
using umi3d;
using UnityEngine;
using UnityEngine.UIElements;

namespace DigitalTwinMaker.PopUp
{
    public class SettingsPopUp : AbstractPopUp
    {
        // Settings
        private Button apply;
        private Button ok;
        private Button cancel;
        private Button reset;
        private readonly Dictionary<Button, (VisualElement, Action)> settingsMenuAndContainer = new();
        private Button selectedMenuButton = null;
        private readonly string selectedButtonClassName = "settingsMenuButtonSelected";

        public SettingsPopUp(VisualElement popUp) : base(popUp)
        {
            BindUI();

            LoadSettings(true);

            OnMenuButtonPressed(null);
        }

        private void BindUI()
        {
            BindGeneral();

            BindUMI3D();

            BindVersion();

            this.apply = this.popUp.Q<Button>("settingsApply");
            this.apply.clicked += () =>
            {
                SaveSettings();

                DisableApplyButton();
            };

            this.ok = this.popUp.Q<Button>("settingsOk");
            this.ok.clicked += () =>
            {
                SaveSettings();

                ClosePopUp();
            };

            this.cancel = this.popUp.Q<Button>("settingsCancel");
            this.cancel.clicked += () =>
            {
                ClosePopUp();
            };

            this.reset = this.popUp.Q<Button>("settingsReset");
            this.reset.clicked += () =>
            {
                if (this.selectedMenuButton != null)
                    UIManager.Instance.confirmationPopUp.OpenAndSetPopUp((b) =>
                    {
                        if (b && this.selectedMenuButton != null)
                            this.settingsMenuAndContainer[this.selectedMenuButton].Item2?.Invoke();
                    }, "Reset <b>" + this.selectedMenuButton.text + "</b> to default settings ?", "Yes", "No");
            };

            //Close button
            Button settingsPopUpClose = this.popUp.Q<Button>("closeSettingsPopUp");
            settingsPopUpClose.clickable.clicked += () =>
            {
                ClosePopUp();
            };
        }

        private void LoadSettings(bool atDreamtimeOpen = false)
        {
            LoadGeneralSettings(atDreamtimeOpen);
            LoadUMI3DSettings(atDreamtimeOpen);
        }

        private void SaveSettings()
        {
            SaveGeneralSettings();
            SaveUMI3DSettings();
        }

        private void ResetSettingsToDefault()
        {
            ResetGeneralSettingsToDefault();

            ResetUMI3DSettingsToDefault();
        }

        private void DisableApplyButton()
        {
            if (this.apply.ClassListContains("disablePopUpButton"))
                return;

            this.apply.AddToClassList("disablePopUpButton");
            this.apply.pickingMode = PickingMode.Ignore;
        }

        private void EnableApplyButton()
        {
            if (!this.apply.ClassListContains("disablePopUpButton"))
                return;

            this.apply.RemoveFromClassList("disablePopUpButton");
            this.apply.pickingMode = PickingMode.Position;
        }

        #region General

        private Button generalButton;
        private VisualElement generalContainer;
        private CustomColorField viewportBackgroundColorInput;
        private CustomColorField viewportGridXColorInput;
        private CustomColorField viewportGridZColorInput;
        private Color defaultViewportBackgroundColor;
        private Color viewportBackgroundColor;
        private Color viewportGridXColor;
        private Color viewportGridZColor;

        private void BindGeneral()
        {
            this.generalButton = this.popUp.Q<Button>("settings_menuButton_General");
            this.generalButton.clicked += () => OnMenuButtonPressed(this.generalButton);
            this.generalContainer = this.popUp.Q<VisualElement>("settings_container_General");
            this.settingsMenuAndContainer.Add(this.generalButton, (this.generalContainer, ResetGeneralSettingsToDefault));

            this.viewportBackgroundColorInput = new CustomColorField(this.popUp.Q<VisualElement>("settings_property_General_viewportBackgroundColor"));
            this.viewportBackgroundColorInput.defaultFoldout.text = "Viewport Background Color";
            this.viewportBackgroundColorInput.OnRedChannelChanged += (red, b) =>
            {
                OnColorRedPropertyValueChanged(this.viewportBackgroundColorInput, red, ref this.viewportBackgroundColor);
            };
            this.viewportBackgroundColorInput.OnGreenChannelChanged += (green, b) =>
            {
                OnColorGreenPropertyValueChanged(this.viewportBackgroundColorInput, green, ref this.viewportBackgroundColor);
            };
            this.viewportBackgroundColorInput.OnBlueChannelChanged += (blue, b) =>
            {
                OnColorBluePropertyValueChanged(this.viewportBackgroundColorInput, blue, ref this.viewportBackgroundColor);
            };
            this.viewportBackgroundColorInput.OnValueChanged += (newColor, b) =>
            {
                OnColorPropertyValueChanged(this.viewportBackgroundColorInput, newColor, ref this.viewportBackgroundColor);
            };

            this.viewportGridXColorInput = new CustomColorField(this.popUp.Q<VisualElement>("settings_property_General_viewportGridXColor"));
            this.viewportGridXColorInput.defaultFoldout.text = "Viewport Grid X Axis";
            this.viewportGridXColorInput.OnRedChannelChanged += (red, b) =>
            {
                OnColorRedPropertyValueChanged(this.viewportGridXColorInput, red, ref this.viewportGridXColor);
            };
            this.viewportGridXColorInput.OnGreenChannelChanged += (green, b) =>
            {
                OnColorGreenPropertyValueChanged(this.viewportGridXColorInput, green, ref this.viewportGridXColor);
            };
            this.viewportGridXColorInput.OnBlueChannelChanged += (blue, b) =>
            {
                OnColorBluePropertyValueChanged(this.viewportGridXColorInput, blue, ref this.viewportGridXColor);
            };
            this.viewportGridXColorInput.OnValueChanged += (newColor, b) =>
            {
                OnColorPropertyValueChanged(this.viewportGridXColorInput, newColor, ref this.viewportGridXColor);
            };

            this.viewportGridZColorInput = new CustomColorField(this.popUp.Q<VisualElement>("settings_property_General_viewportGridZColor"));
            this.viewportGridZColorInput.defaultFoldout.text = "Viewport Grid Z Axis";
            this.viewportGridZColorInput.OnRedChannelChanged += (red, b) =>
            {
                OnColorRedPropertyValueChanged(this.viewportGridZColorInput, red, ref this.viewportGridZColor);
            };
            this.viewportGridZColorInput.OnGreenChannelChanged += (green, b) =>
            {
                OnColorGreenPropertyValueChanged(this.viewportGridZColorInput, green, ref this.viewportGridZColor);
            };
            this.viewportGridZColorInput.OnBlueChannelChanged += (blue, b) =>
            {
                OnColorBluePropertyValueChanged(this.viewportGridZColorInput, blue, ref this.viewportGridZColor);
            };
            this.viewportGridZColorInput.OnValueChanged += (newColor, b) =>
            {
                OnColorPropertyValueChanged(this.viewportGridZColorInput, newColor, ref this.viewportGridZColor);
            };
        }

        private void LoadGeneralSettings(bool atDreamtimeOpen = false)
        {
            if (atDreamtimeOpen)
                this.defaultViewportBackgroundColor = UIManager.Instance.cam.backgroundColor;

            this.viewportBackgroundColor = Color.magenta;
            this.viewportBackgroundColor.r = PlayerPrefs.GetFloat("settings_property_General_viewportBackgroundColor_R", this.defaultViewportBackgroundColor.r);
            this.viewportBackgroundColor.g = PlayerPrefs.GetFloat("settings_property_General_viewportBackgroundColor_G", this.defaultViewportBackgroundColor.g);
            this.viewportBackgroundColor.b = PlayerPrefs.GetFloat("settings_property_General_viewportBackgroundColor_B", this.defaultViewportBackgroundColor.b);

            this.viewportGridXColor = Color.magenta;
            this.viewportGridXColor.r = PlayerPrefs.GetFloat("settings_property_General_viewportGridXColor_R", UIManager.Instance.grid.xAxisMat.GetColor("_GridColour").r);
            this.viewportGridXColor.g = PlayerPrefs.GetFloat("settings_property_General_viewportGridXColor_G", UIManager.Instance.grid.xAxisMat.GetColor("_GridColour").g);
            this.viewportGridXColor.b = PlayerPrefs.GetFloat("settings_property_General_viewportGridXColor_B", UIManager.Instance.grid.xAxisMat.GetColor("_GridColour").b);

            this.viewportGridZColor = Color.magenta;
            this.viewportGridZColor.r = PlayerPrefs.GetFloat("settings_property_General_viewportGridZColor_R", UIManager.Instance.grid.zAxisMat.GetColor("_GridColour").r);
            this.viewportGridZColor.g = PlayerPrefs.GetFloat("settings_property_General_viewportGridZColor_G", UIManager.Instance.grid.zAxisMat.GetColor("_GridColour").g);
            this.viewportGridZColor.b = PlayerPrefs.GetFloat("settings_property_General_viewportGridZColor_B", UIManager.Instance.grid.zAxisMat.GetColor("_GridColour").b);

            this.viewportBackgroundColorInput.SetValue(this.viewportBackgroundColor);
            this.viewportGridXColorInput.SetValue(this.viewportGridXColor);
            this.viewportGridZColorInput.SetValue(this.viewportGridZColor);

            ApplyGeneralSettings();
        }

        private void SaveGeneralSettings()
        {
            PlayerPrefs.SetFloat("settings_property_General_viewportBackgroundColor_R", this.viewportBackgroundColor.r);
            PlayerPrefs.SetFloat("settings_property_General_viewportBackgroundColor_G", this.viewportBackgroundColor.g);
            PlayerPrefs.SetFloat("settings_property_General_viewportBackgroundColor_B", this.viewportBackgroundColor.b);

            PlayerPrefs.SetFloat("settings_property_General_viewportGridXColor_R", this.viewportGridXColor.r);
            PlayerPrefs.SetFloat("settings_property_General_viewportGridXColor_G", this.viewportGridXColor.g);
            PlayerPrefs.SetFloat("settings_property_General_viewportGridXColor_B", this.viewportGridXColor.b);

            PlayerPrefs.SetFloat("settings_property_General_viewportGridZColor_R", this.viewportGridZColor.r);
            PlayerPrefs.SetFloat("settings_property_General_viewportGridZColor_G", this.viewportGridZColor.g);
            PlayerPrefs.SetFloat("settings_property_General_viewportGridZColor_B", this.viewportGridZColor.b);

            ApplyGeneralSettings();
        }

        private void ResetGeneralSettingsToDefault()
        {
            PlayerPrefs.DeleteKey("settings_property_General_viewportBackgroundColor_R");
            PlayerPrefs.DeleteKey("settings_property_General_viewportBackgroundColor_G");
            PlayerPrefs.DeleteKey("settings_property_General_viewportBackgroundColor_B");

            PlayerPrefs.DeleteKey("settings_property_General_viewportGridXColor_R");
            PlayerPrefs.DeleteKey("settings_property_General_viewportGridXColor_G");
            PlayerPrefs.DeleteKey("settings_property_General_viewportGridXColor_B");

            PlayerPrefs.DeleteKey("settings_property_General_viewportGridZColor_R");
            PlayerPrefs.DeleteKey("settings_property_General_viewportGridZColor_G");
            PlayerPrefs.DeleteKey("settings_property_General_viewportGridZColor_B");

            LoadGeneralSettings();
        }

        private void ApplyGeneralSettings()
        {
            UIManager.Instance.cam.backgroundColor = this.viewportBackgroundColor;

            UIManager.Instance.grid.SetupAxisMaterials();
            UIManager.Instance.grid.CurrentXAxisMat.SetColor("_GridColour", this.viewportGridXColor);
            UIManager.Instance.grid.CurrentZAxisMat.SetColor("_GridColour", this.viewportGridZColor);
        }

        #endregion

        #region UMI3D

        private Button umi3dButton;
        private VisualElement umi3dContainer;
        private TextField nameInput;
        private TextField httpPortInput;
        private TextField websocketPortInput;
        private TextField udpPortInput;
        private TextField domainInput;
        private TextField natPortInput;
        private TextField natUrlInput;
        private TextField masterPortInput;
        private TextField masterUrlInput;
        private TextField worldControllerUrlInput;
        private TextField mumbleUrlInput;
        private TextField mumbleHttpUrlInput;
        private TextField proxyIpInput;

        private string name;
        private int httpPort;
        private bool openToLan = true;
        private int websocketPort;
        private int udpPort;
        private string domain;
        private int natPort;
        private string natUrl;
        private int masterPort;
        private string masterUrl;
        private string worldControllerUrl;
        private string mumbleUrl;
        private string mumbleHttpUrl;
        private bool requestMumble;
        private string proxyIp;
        private bool requestProxyIp;

        private void BindUMI3D()
        {
            this.umi3dButton = this.popUp.Q<Button>("settings_menuButton_UMI3D");
            this.umi3dButton.clicked += () => OnMenuButtonPressed(this.umi3dButton);
            this.umi3dContainer = this.popUp.Q<VisualElement>("settings_container_UMI3D");
            this.settingsMenuAndContainer.Add(this.umi3dButton, (this.umi3dContainer, ResetUMI3DSettingsToDefault));

            this.nameInput = this.popUp.Q<TextField>("settings_property_UMI3D_name");
            this.nameInput.RegisterValueChangedCallback(str => { OnStringPropertyValueChanged(this.nameInput, str, ref this.name); });

            this.httpPortInput = this.popUp.Q<TextField>("settings_property_UMI3D_httpPort");
            this.httpPortInput.RegisterValueChangedCallback(str => { OnPortPropertyValueChanged(this.httpPortInput, str, ref this.httpPort); });

            this.websocketPortInput = this.popUp.Q<TextField>("settings_property_UMI3D_websocketPort");
            this.websocketPortInput.RegisterValueChangedCallback(str => { OnPortPropertyValueChanged(this.websocketPortInput, str, ref this.websocketPort); });

            this.udpPortInput = this.popUp.Q<TextField>("settings_property_UMI3D_udpPort");
            this.udpPortInput.RegisterValueChangedCallback(str => { OnPortPropertyValueChanged(this.udpPortInput, str, ref this.udpPort); });

            this.domainInput = this.popUp.Q<TextField>("settings_property_UMI3D_domain");
            this.domainInput.RegisterValueChangedCallback(str => { OnStringPropertyValueChanged(this.domainInput, str, ref this.domain); });

            this.natPortInput = this.popUp.Q<TextField>("settings_property_UMI3D_natPort");
            this.natPortInput.RegisterValueChangedCallback(str => { OnPortPropertyValueChanged(this.natPortInput, str, ref this.natPort); });

            this.natUrlInput = this.popUp.Q<TextField>("settings_property_UMI3D_natUrl");
            this.natUrlInput.RegisterValueChangedCallback(str => { OnStringPropertyValueChanged(this.natUrlInput, str, ref this.natUrl); });

            this.masterPortInput = this.popUp.Q<TextField>("settings_property_UMI3D_masterPort");
            this.masterPortInput.RegisterValueChangedCallback(str => { OnPortPropertyValueChanged(this.masterPortInput, str, ref this.masterPort); });

            this.masterUrlInput = this.popUp.Q<TextField>("settings_property_UMI3D_masterUrl");
            this.masterUrlInput.RegisterValueChangedCallback(str => { OnStringPropertyValueChanged(this.masterUrlInput, str, ref this.masterUrl); });

            this.worldControllerUrlInput = this.popUp.Q<TextField>("settings_property_UMI3D_worldControllerUrl");
            this.worldControllerUrlInput.RegisterValueChangedCallback(str => { OnStringPropertyValueChanged(this.worldControllerUrlInput, str, ref this.worldControllerUrl); });

            this.mumbleUrlInput = this.popUp.Q<TextField>("settings_property_UMI3D_mumbleUrl");
            this.mumbleUrlInput.RegisterValueChangedCallback(str => { OnStringPropertyValueChanged(this.mumbleUrlInput, str, ref this.mumbleUrl); });

            this.mumbleHttpUrlInput = this.popUp.Q<TextField>("settings_property_UMI3D_mumbleHttpUrl");
            this.mumbleHttpUrlInput.RegisterValueChangedCallback(str => { OnStringPropertyValueChanged(this.mumbleHttpUrlInput, str, ref this.mumbleHttpUrl); });

            this.proxyIpInput = this.popUp.Q<TextField>("settings_property_Intraverse_Proxy");
            this.proxyIpInput.RegisterValueChangedCallback(str => { OnStringPropertyValueChanged(this.proxyIpInput, str, ref this.proxyIp); });

        }

        private void LoadUMI3DSettings(bool atDreamtimeOpen = false)
        {
            this.name = PlayerPrefs.GetString("settings_property_UMI3D_name", "Sketcher");
            this.httpPort = PlayerPrefs.GetInt("settings_property_UMI3D_httpPort", -1);
            this.websocketPort = PlayerPrefs.GetInt("settings_property_UMI3D_websocketPort", -1);
            this.udpPort = PlayerPrefs.GetInt("settings_property_UMI3D_udpPort", -1);
            this.domain = PlayerPrefs.GetString("settings_property_UMI3D_domain", "");
            this.natPort = PlayerPrefs.GetInt("settings_property_UMI3D_natPort", -1);
            this.natUrl = PlayerPrefs.GetString("settings_property_UMI3D_natUrl", "");
            this.masterPort = PlayerPrefs.GetInt("settings_property_UMI3D_masterPort", -1);
            this.masterUrl = PlayerPrefs.GetString("settings_property_UMI3D_masterUrl", "");
            this.worldControllerUrl = PlayerPrefs.GetString("settings_property_UMI3D_worldControllerUrl", "");
            this.mumbleUrl = PlayerPrefs.GetString("settings_property_UMI3D_mumbleUrl", "");
            this.mumbleHttpUrl = PlayerPrefs.GetString("settings_property_UMI3D_mumbleHttpUrl", "");
            this.requestMumble = false;
            this.proxyIp = PlayerPrefs.GetString("settings_property_Intraverse_Proxy", "");
            this.requestProxyIp = false;

            this.nameInput.SetValueWithoutNotify((string.IsNullOrEmpty(this.name)) ? "Sketcher" : this.name);
            this.httpPortInput.SetValueWithoutNotify((this.httpPort < 0) ? "" : this.httpPort.ToString());
            this.websocketPortInput.SetValueWithoutNotify((this.websocketPort < 0) ? "" : this.websocketPort.ToString());
            this.udpPortInput.SetValueWithoutNotify((this.udpPort < 0) ? "" : this.udpPort.ToString());
            this.domainInput.SetValueWithoutNotify((string.IsNullOrEmpty(this.domain)) ? "" : this.domain);
            this.natPortInput.SetValueWithoutNotify((this.natPort < 0) ? "" : this.natPort.ToString());
            this.natUrlInput.SetValueWithoutNotify((string.IsNullOrEmpty(this.natUrl)) ? "" : this.natUrl);
            this.masterPortInput.SetValueWithoutNotify((this.masterPort < 0) ? "" : this.masterPort.ToString());
            this.masterUrlInput.SetValueWithoutNotify((string.IsNullOrEmpty(this.masterUrl)) ? "" : this.masterUrl);
            this.worldControllerUrlInput.SetValueWithoutNotify((string.IsNullOrEmpty(this.worldControllerUrl)) ? "" : this.worldControllerUrl);
            this.mumbleUrlInput.SetValueWithoutNotify((string.IsNullOrEmpty(this.mumbleUrl)) ? "" : this.mumbleUrl);
            this.mumbleHttpUrlInput.SetValueWithoutNotify((string.IsNullOrEmpty(this.mumbleHttpUrl)) ? "" : this.mumbleHttpUrl);
            this.proxyIpInput.SetValueWithoutNotify((string.IsNullOrEmpty(this.proxyIp)) ? "" : this.proxyIp);

            ApplyUMI3DSettings(atDreamtimeOpen);
        }

        private void SaveUMI3DSettings()
        {
            PlayerPrefs.SetString("settings_property_UMI3D_name", this.name);
            PlayerPrefs.SetInt("settings_property_UMI3D_httpPort", this.httpPort);
            PlayerPrefs.SetInt("settings_property_UMI3D_websocketPort", this.websocketPort);
            PlayerPrefs.SetInt("settings_property_UMI3D_udpPort", this.udpPort);
            PlayerPrefs.SetString("settings_property_UMI3D_domain", this.domain);
            PlayerPrefs.SetInt("settings_property_UMI3D_natPort", this.natPort);
            PlayerPrefs.SetString("settings_property_UMI3D_natUrl", this.natUrl);
            PlayerPrefs.SetInt("settings_property_UMI3D_masterPort", this.masterPort);
            PlayerPrefs.SetString("settings_property_UMI3D_masterUrl", this.masterUrl);
            PlayerPrefs.SetString("settings_property_UMI3D_worldControllerUrl", this.worldControllerUrl);
            PlayerPrefs.SetString("settings_property_UMI3D_mumbleUrl", this.mumbleUrl);
            PlayerPrefs.SetString("settings_property_UMI3D_mumbleHttpUrl", this.mumbleHttpUrl);
            PlayerPrefs.SetString("settings_property_Intraverse_Proxy", this.proxyIp);

            ApplyUMI3DSettings();
        }

        private void ResetUMI3DSettingsToDefault()
        {
            PlayerPrefs.DeleteKey("settings_property_UMI3D_name");
            PlayerPrefs.DeleteKey("settings_property_UMI3D_httpPort");
            PlayerPrefs.DeleteKey("settings_property_UMI3D_websocketPort");
            PlayerPrefs.DeleteKey("settings_property_UMI3D_udpPort");
            PlayerPrefs.DeleteKey("settings_property_UMI3D_domain");
            PlayerPrefs.DeleteKey("settings_property_UMI3D_natPort");
            PlayerPrefs.DeleteKey("settings_property_UMI3D_natUrl");
            PlayerPrefs.DeleteKey("settings_property_UMI3D_masterPort");
            PlayerPrefs.DeleteKey("settings_property_UMI3D_masterUrl");
            PlayerPrefs.DeleteKey("settings_property_UMI3D_worldControllerUrl");
            PlayerPrefs.DeleteKey("settings_property_UMI3D_mumbleUrl");
            PlayerPrefs.DeleteKey("settings_property_UMI3D_mumbleHttpUrl");
            PlayerPrefs.DeleteKey("settings_property_Intraverse_Proxy");

            LoadUMI3DSettings();
        }

        private void ApplyUMI3DSettings(bool atDreamtimeOpen = false)
        {

            IUMI3DManagementService.UMI3DServerSettings settings = new(this.name, this.httpPort, this.openToLan, this.udpPort, this.websocketPort, this.domain, this.natPort, this.natUrl, this.masterPort, this.masterUrl, this.worldControllerUrl, this.mumbleUrl, this.mumbleHttpUrl, this.requestMumble, this.proxyIp, this.requestProxyIp);
            SketchAPI.SetDefaultUMI3DSettings(settings);

            if (!atDreamtimeOpen)
                SketchAPI.SetUMI3DSettings(settings);
        }

        #endregion

        #region Version

        private void BindVersion()
        {
            Button versionButton = this.popUp.Q<Button>("settings_menuButton_Version");
            versionButton.clicked += () => OnMenuButtonPressed(versionButton);
            VisualElement versionContainer = this.popUp.Q<VisualElement>("settings_container_Version");
            this.settingsMenuAndContainer.Add(versionButton, (versionContainer, null));

            versionContainer.Q<Label>("sketcher-version").text = "Sketcher version : " + Intraverse.Common.SketcherVersion.VERSION;
            versionContainer.Q<Label>("umi3d-version").text = "UMI3D version : " + UMI3DVersion.version;
        }

        #endregion

        #region PopUp Related

        public override void ValidatePopUp()
        {

        }

        public override void OpenPopUp()
        {
            if (IsDisplayed())
                return;

            base.OpenPopUp();

            LoadSettings();

            OnMenuButtonPressed(null);

            DisableApplyButton();
        }

        public override void ClosePopUp()
        {
            base.ClosePopUp();

            OnMenuButtonPressed(null);

            DisableApplyButton();
        }

        #endregion

        private void OnMenuButtonPressed(Button button)
        {
            this.selectedMenuButton = button;

            foreach (KeyValuePair<Button, (VisualElement, Action)> pair in this.settingsMenuAndContainer)
            {
                if (pair.Key == button)
                {
                    if (!pair.Key.ClassListContains(this.selectedButtonClassName))
                        pair.Key.AddToClassList(this.selectedButtonClassName);

                    pair.Value.Item1.style.display = DisplayStyle.Flex;
                }
                else
                {
                    if (pair.Key.ClassListContains(this.selectedButtonClassName))
                        pair.Key.RemoveFromClassList(this.selectedButtonClassName);

                    pair.Value.Item1.style.display = DisplayStyle.None;
                }
            }

            if (button == null)
            {
                if (this.reset.pickingMode == PickingMode.Position)
                {
                    this.reset.pickingMode = PickingMode.Ignore;
                    this.reset.AddToClassList("disablePopUpButton");
                }
            }
            else
            {
                if (this.reset.pickingMode == PickingMode.Ignore)
                {
                    this.reset.pickingMode = PickingMode.Position;
                    this.reset.RemoveFromClassList("disablePopUpButton");
                }
            }
        }

        private void OnStringPropertyValueChanged(TextField input, ChangeEvent<string> valueChange, ref string value)
        {
            value = valueChange.newValue;

            //PlayerPrefs.SetString(input.name, value);

            EnableApplyButton();
        }

        private void OnIntPropertyValueChanged(TextField input, ChangeEvent<string> valueChange, ref int value)
        {
            if (int.TryParse(valueChange.newValue, out int v))
            {
                value = v;

                //PlayerPrefs.SetInt(input.name, v);
            }
            else
                input.SetValueWithoutNotify(valueChange.previousValue);

            EnableApplyButton();
        }

        private void OnPortPropertyValueChanged(TextField input, ChangeEvent<string> valueChange, ref int value, int defaultPort = -1)
        {
            if (string.IsNullOrEmpty(valueChange.newValue))
            {
                value = defaultPort;

                //PlayerPrefs.SetInt(input.name, value);
            }
            else if (int.TryParse(valueChange.newValue, out int v) && v >= 0)
            {
                value = v;

                //PlayerPrefs.SetInt(input.name, v);
            }
            else
                input.SetValueWithoutNotify(valueChange.previousValue);

            EnableApplyButton();
        }

        private void OnColorRedPropertyValueChanged(CustomColorField input, float newValue, ref Color value)
        {
            value.r = newValue;

            //PlayerPrefs.SetFloat(input.root.name + "_R", newValue);

            EnableApplyButton();
        }

        private void OnColorGreenPropertyValueChanged(CustomColorField input, float newValue, ref Color value)
        {
            value.g = newValue;

            //PlayerPrefs.SetFloat(input.root.name + "_G", newValue);

            EnableApplyButton();
        }

        private void OnColorBluePropertyValueChanged(CustomColorField input, float newValue, ref Color value)
        {
            value.b = newValue;

            //PlayerPrefs.SetFloat(input.root.name + "_B", newValue);

            EnableApplyButton();
        }

        private void OnColorPropertyValueChanged(CustomColorField input, Color newValue, ref Color value)
        {
            value = newValue;

            //PlayerPrefs.SetFloat(input.root.name + "_R", newValue.r);
            //PlayerPrefs.SetFloat(input.root.name + "_G", newValue.g);
            //PlayerPrefs.SetFloat(input.root.name + "_B", newValue.b);

            EnableApplyButton();
        }
    }
}