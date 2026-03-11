using DigitalTwinMaker.UI;
using DigitalTwinMaker.UI.Manipulators;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;

namespace DigitalTwinMaker.PopUp
{
    public class LoginFactoryPopUp : AbstractPopUp
    {
        private const string factoryLoginKey = "factoryLoginKey";

        /// <summary>
        /// To prevent using menu when screen locker is not displayed.
        /// </summary>
        private VisualElement background;

        private VisualElement urlInputChoiceContainer;
        private Button oneChoiceButton;
        private Button addChoiceButton;
        private Button resetButton;
        private Button removeChoiceButton;
        private DropdownField multipleChoiceDropdown;

        private TextField loginInputField;
        private TextField passwordInputField;

        private VisualElement factoryElement;
        private VisualElement localElement;
        private VisualElement ModeSwitchElement;
        private Button ModeSwitchButton;

        private Label authenticationFailure;
        private VisualElement authenticationFailureSpacing;

        private Label connectingFeedback;
        private Label message;
        private VisualElement connectingFeedbackSpacing;

        private Button connectButton;
        private Button closeButton;

        private bool opened = false;
        private bool failure = false;

        private bool completePath = true;

        private bool modeConnectionTOFactory;
        private bool switchModeEnable;
        private bool canClose;

        private LoginFactoryAddFactoryPopUp addFactoryPopUp;

        public LoginFactoryPopUp(VisualElement popUp, LoginFactoryAddFactoryPopUp addFactoryPopUp) : base(popUp)
        {
            BindUI();

            SketchAPI.onFactoryAuthenticationRequired.AddListener((m, s, c, msg) => { OpenPopUp(m, s, c, msg); });
            SketchAPI.onFactoryAuthenticationSuccess.AddListener(() => { if (this.opened) { this.canClose = true; ClosePopUp(); } });
            SketchAPI.onFactoryAuthenticationFailure.AddListener(() => { if (this.opened) OnFailure(); else OpenPopUp(true, false, true, null); });
            this.addFactoryPopUp = addFactoryPopUp;
        }

        private void BindUI()
        {
            BindUrl();

            this.background = this.popUp.parent.Q<VisualElement>("loginFactoryPopUpBackground");
            Debug.Assert(this.background != null);
            this.background.Hide();

            this.loginInputField = this.popUp.Q<TextField>("loginFactoryInputField");
            this.passwordInputField = this.popUp.Q<TextField>("passwordFactoryInputField");

            this.message = this.popUp.Q<Label>("message");

            this.authenticationFailure = this.popUp.Q<Label>("authenticationFailure");
            this.authenticationFailureSpacing = this.popUp.Q<VisualElement>("spacingAuthenticationFailure");

            this.connectingFeedback = this.popUp.Q<Label>("connectingFeedback");
            this.connectingFeedbackSpacing = this.popUp.Q<VisualElement>("spacingConnectingFeedback");
            Debug.Assert(this.connectingFeedbackSpacing != null);
            this.factoryElement = this.popUp.Q<VisualElement>("factoryConnectionElement");
            Debug.Assert(this.factoryElement != null);
            this.localElement = this.popUp.Q<VisualElement>("localConnectionElement");
            Debug.Assert(this.localElement != null);
            this.ModeSwitchElement = this.popUp.Q<VisualElement>("switchToConnection");
            Debug.Assert(this.ModeSwitchElement != null);
            this.ModeSwitchButton = this.popUp.Q<Button>("switchToConnectionButton");

            this.connectButton = this.popUp.Q<Button>("loginFactoryValidatePopUp");
            this.closeButton = this.popUp.Q<Button>("closeLoginFactoryPopUp");

            this.loginInputField.RegisterValueChangedCallback(e =>
            {
                if (this.failure)
                    StopFailure();
            });

            this.passwordInputField.RegisterValueChangedCallback(e =>
            {
                if (this.failure)
                    StopFailure();
            });

            this.connectButton.clickable.clicked += () =>
            {
                ValidatePopUp();
            };

            this.closeButton.clickable.clicked += () =>
            {
                ClosePopUp();
            };

            Debug.Assert(this.ModeSwitchButton != null);

            this.ModeSwitchButton.clickable.clicked += () =>
            {
                SwitchMode(!this.modeConnectionTOFactory, this.switchModeEnable);
            };

            this.ModeSwitchButton.Hide();
            SwitchMode(true, false);
        }

        private void BindUrl()
        {
            this.urlInputChoiceContainer = this.popUp.Q<VisualElement>("urlFactoryInputChoices");

            this.oneChoiceButton = this.urlInputChoiceContainer.Q<Button>("onceElementChoice");
            this.addChoiceButton = this.urlInputChoiceContainer.Q<Button>("AddChoice");
            this.resetButton = this.urlInputChoiceContainer.Q<Button>("ResetChoice");
            this.removeChoiceButton = this.urlInputChoiceContainer.Q<Button>("RemoveChoice");
            this.multipleChoiceDropdown = this.urlInputChoiceContainer.Q<DropdownField>("dropdownChoice");

            UI.ToolTips.ToolTip tooltip = UIManager.Instance.toolTip;

            this.oneChoiceButton.AddManipulator(new ToolTipManipulator(tooltip, ToolTipPositionningHint.Bottom));
            this.addChoiceButton.AddManipulator(new ToolTipManipulator(tooltip, ToolTipPositionningHint.Bottom));
            this.resetButton.AddManipulator(new ToolTipManipulator(tooltip, ToolTipPositionningHint.Bottom));
            this.removeChoiceButton.AddManipulator(new ToolTipManipulator(tooltip, ToolTipPositionningHint.Bottom));
            this.multipleChoiceDropdown.AddManipulator(new ToolTipManipulator(tooltip, ToolTipPositionningHint.Bottom));

            this.oneChoiceButton.SetEnabled(false);

            this.addChoiceButton.clickable.clicked += () =>
            {
                this.addFactoryPopUp.OpenPopUp(this.names, AddFactory);
            };

            this.removeChoiceButton.clickable.clicked += () =>
            {
                RemoveCurrentFactory();
            };

            this.resetButton.clickable.clicked += () =>
            {
                (string name, string url) defaultUrls = SketchAPI.GetDefaultFactoryUrl();
                List<string> names = new() { defaultUrls.name };
                List<string> urls = new() { defaultUrls.url };

                FactoryUrl.SetSelectedUrl(names, urls, defaultUrls.name);
                SetUrlValueWithoutNotify(names, urls, defaultUrls.name);
            };

            this.multipleChoiceDropdown.RegisterValueChangedCallback(_ =>
            {
                this.multipleChoiceDropdown.tooltip = GetUrlValue().selectedUrl;
            });
        }

        private void AddFactory(string name, string url)
        {
            this.urls.Add(url);
            this.names.Add(name);

            SetUrlValueWithoutNotify(this.urls, this.names, name);
        }

        private void RemoveCurrentFactory()
        {
            (List<string> urls, List<string> names, string selectedName, string selectedUrl) val = GetUrlValue();

            if (val.selectedName != null && val.names.Count > 1)
            {
                int i = val.names.IndexOf(val.selectedName);
                if (i >= 0)
                {
                    val.names.RemoveAt(i);
                    val.urls.RemoveAt(i);
                }

                SetUrlValueWithoutNotify(val.urls, val.names, val.names.FirstOrDefault());
            }
        }

        private List<string> urls;
        private List<string> names;
        private bool? onlyOneChoice;

        private void SetUrlValueWithoutNotify(List<string> urls, List<string> names, string selectedName)
        {
            this.urls = urls;
            this.names = names;

            if (urls == null || names == null || urls.Count() != names.Count())
                this.onlyOneChoice = null;
            else if (urls.Count() == 1)
                this.onlyOneChoice = true;
            else
                this.onlyOneChoice = false;

            this.oneChoiceButton.style.display = this.onlyOneChoice.HasValue && this.onlyOneChoice.Value ? DisplayStyle.Flex : DisplayStyle.None;
            this.multipleChoiceDropdown.style.display = this.onlyOneChoice.HasValue && !this.onlyOneChoice.Value ? DisplayStyle.Flex : DisplayStyle.None;

            this.removeChoiceButton.SetEnabled(!this.onlyOneChoice.HasValue || !this.onlyOneChoice.Value);

            if (this.onlyOneChoice != null)
            {
                string url = urls[names.IndexOf(selectedName)];

                if (this.onlyOneChoice.Value)
                {
                    this.oneChoiceButton.text = selectedName ?? "";
                    this.oneChoiceButton.tooltip = url;
                }
                else
                {
                    this.multipleChoiceDropdown.choices.Clear();
                    this.multipleChoiceDropdown.choices.AddRange(names);
                    this.multipleChoiceDropdown.SetValueWithoutNotify(selectedName);
                    this.multipleChoiceDropdown.tooltip = url;
                }
            }
        }

        private (List<string> urls, List<string> names, string selectedName, string selectedUrl) GetUrlValue()
        {
            string selectedName = this.onlyOneChoice == null ? null : this.onlyOneChoice.Value ? this.names.First() : this.multipleChoiceDropdown.value;
            string selectedUrl = this.onlyOneChoice == null ? null : this.onlyOneChoice.Value ? this.urls.First() : this.urls[this.names.IndexOf(selectedName)];

            return (this.urls, this.names, selectedName, selectedUrl);
        }

        private void SwitchMode(bool factory, bool canSwitch)
        {
            this.modeConnectionTOFactory = factory;
            this.switchModeEnable = canSwitch;

            if (factory)
            {
                this.factoryElement.Display();
                this.localElement.Hide();

                this.ModeSwitchButton.text = "Switch To Local Connection Mode";
            }
            else
            {
                this.factoryElement.Hide();
                this.localElement.Display();

                this.ModeSwitchButton.text = "Switch To Factory Connection Mode";
            }

            if (canSwitch)
                this.ModeSwitchElement.Display();
            else
                this.ModeSwitchElement.Hide();

        }

        private void OnFailure()
        {
            this.completePath = false;
            this.failure = true;

            StopConnectingFeedback();

            this.authenticationFailure.style.display = DisplayStyle.Flex;
            this.authenticationFailureSpacing.style.display = DisplayStyle.Flex;
        }

        private void StopFailure()
        {
            this.failure = false;

            this.authenticationFailure.style.display = DisplayStyle.None;
            this.authenticationFailureSpacing.style.display = DisplayStyle.None;
        }

        private void OnConnectingFeedback()
        {
            this.connectingFeedback.style.display = DisplayStyle.Flex;
            this.connectingFeedbackSpacing.style.display = DisplayStyle.Flex;
        }

        private void StopConnectingFeedback()
        {
            this.connectingFeedback.style.display = DisplayStyle.None;
            this.connectingFeedbackSpacing.style.display = DisplayStyle.None;
        }


        public void OpenPopUp(bool FactoryMode, bool CanSwitch, bool canClose, string msg)
        {
            this.background.Display();

            StopConnectingFeedback();
            CanSwitch = false;
            bool firstConnection = PlayerPrefs.GetInt("loginFactoryPopUp_Connected_Once", 0) == 0;

            if (firstConnection)
                msg = msg ?? "Your license has not been validated yet, please connect to your license server at least once to begin using this program.";

            this.canClose = canClose && !firstConnection;

            if (this.canClose)
                this.closeButton.Display();
            else
                this.closeButton.Hide();

            SwitchMode(FactoryMode, CanSwitch && !firstConnection);

            if (msg != null)
            {
                this.message.text = msg;
                this.message.Display();
            }
            else
                this.message.Hide();

            if (!this.opened) OpenPopUp();
        }

        public override void OpenPopUp()
        {
            this.background.Display();

            this.completePath = false;
            base.OpenPopUp();

            this.opened = true;

            StopFailure();

            StopConnectingFeedback();

            (List<string> names, List<string> urls, string selectedName, string _) = FactoryUrl.GetURLsAndSelected();

            SetUrlValueWithoutNotify(urls, names, selectedName);

            this.loginInputField.SetValueWithoutNotify(PlayerPrefs.GetString(factoryLoginKey, ""));
            this.passwordInputField.SetValueWithoutNotify("");

            //To close the pop up while the authentication is disabled.
            ValidatePopUp();
        }

        public override void ClosePopUp()
        {
            if (!this.canClose)
            {
                this.message.text = "You can not skip this authentification";
                this.message.Display();
                return;
            }

            base.ClosePopUp();

            this.addFactoryPopUp.ClosePopUp();

            if (!this.opened)
                return;

            PlayerPrefs.SetInt("loginFactoryPopUp_Connected_Once", 1);

            UIManager.Instance.LoginPopUpClosed();

            this.opened = false;

            StopFailure();

            StopConnectingFeedback();

            SetUrlValueWithoutNotify(null, null, null);
            this.loginInputField.SetValueWithoutNotify("");
            this.passwordInputField.SetValueWithoutNotify("");

            if (!this.completePath)
                SketchAPI.Authenticate();

            this.background.Hide();
        }

        public override void ValidatePopUp()
        {
            this.completePath = true;

            if (this.modeConnectionTOFactory)
            {
                (List<string> urls, List<string> names, string selectedName, string selectedUrl) Choicesurls = GetUrlValue();

                List<string> urls = Choicesurls.urls == null || Choicesurls.urls.Count() == 0 ? new() : Choicesurls.urls;
                List<string> names = Choicesurls.names == null || Choicesurls.names.Count() == 0 ? new() : Choicesurls.names;

                FactoryUrl.SetSelectedUrl(names, urls, Choicesurls.selectedName);

                PlayerPrefs.SetString(factoryLoginKey, this.loginInputField.value);
                PlayerPrefs.Save();

                OnConnectingFeedback();

                SketchAPI.Authenticate(Choicesurls.selectedUrl, this.loginInputField.value, this.passwordInputField.value);
            }
            else
            {
                PlayerPrefs.Save();

                SketchAPI.Authenticate(PlayerPrefs.GetString(factoryLoginKey, ""));
                ClosePopUp();
            }
        }
    }
}