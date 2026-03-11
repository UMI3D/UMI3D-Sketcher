using DigitalTwinMaker.UI;
using System.Collections;
using UnityEngine.UIElements;

namespace DigitalTwinMaker.PopUp
{
    public class ServerSettingsPopUp : AbstractPopUp
    {

        //Server settings
        private TextField nameInput;
        private TextField httpPortInput;
        private Toggle openToLanInput;
        private TextField websocketPortInput;
        private TextField udpPortInput;
        private TextField domainInput;
        private TextField natPortInput;
        private TextField natUrlInput;
        private TextField masterPortInput;
        private TextField masterUrlInput;
        private TextField worldControllerUrlInput;

        private Toggle mumbleUseFactoryInput;
        private TextField mumbleUrlInput;
        private TextField mumbleHttpUrlInput;
        private VisualElement mumbleUrlsContainer;

        private Toggle proxyUseFactoryInput;
        private TextField proxyUrlInput;
        private VisualElement proxyUrlContainer;

        private VisualElement warningMessage;
        private Button showAdvancedSettings;
        private Button hideAdvancedSettings;
        private VisualElement advancedSettings;
        private Button serverSettingsPopUpClear;
        private Button serverSettingsPopUpSave;
        private bool displayWarningMessage = false;

        public ServerSettingsPopUp(VisualElement popUp) : base(popUp)
        {
            BindUI();
        }

        private void BindUI()
        {
            this.warningMessage = this.popUp.Q<VisualElement>("warningMessage");
            SketchAPI.OnReset += () => { this.displayWarningMessage = false; };

            //InputFields 
            this.nameInput = this.popUp.Q<TextField>("settingsDTMNameInput");
            this.httpPortInput = this.popUp.Q<TextField>("settingsDTMHttpPortInput");
            this.openToLanInput = this.popUp.Q<Toggle>("settingsDTMOpenToLanInput");
            this.websocketPortInput = this.popUp.Q<TextField>("settingsDTMWebsocketPortInput");
            this.udpPortInput = this.popUp.Q<TextField>("settingsDTMUdpPortInput");
            this.domainInput = this.popUp.Q<TextField>("settingsDTMDomainInput");
            this.natPortInput = this.popUp.Q<TextField>("settingsDTMNatPortInput");
            this.natUrlInput = this.popUp.Q<TextField>("settingsDTMNatUrlInput");
            this.masterPortInput = this.popUp.Q<TextField>("settingsDTMMasterPortInput");
            this.masterUrlInput = this.popUp.Q<TextField>("settingsDTMMasterUrlInput");
            this.worldControllerUrlInput = this.popUp.Q<TextField>("settingsDTMWorldControllerUrlInput");

            this.mumbleUrlInput = this.popUp.Q<TextField>("settingsDTMMumbleUrlInput");
            this.mumbleHttpUrlInput = this.popUp.Q<TextField>("settingsDTMMumbleHttpUrlInput");
            this.mumbleUseFactoryInput = this.popUp.Q<Toggle>("settingsDTMMumbleUseFactoryInput");
            if (!PlayAPI.IsConnected())
            {
                this.mumbleUseFactoryInput.SetEnabled(false);
                this.mumbleUseFactoryInput.AddToClassList("inputReadOnly");
            }

            this.mumbleUrlsContainer = this.popUp.Q<VisualElement>("settingsDTMMumbleUrls");

            this.mumbleUseFactoryInput.RegisterValueChangedCallback(value =>
            {
                if (value.newValue)
                {
                    this.mumbleUrlsContainer.Hide();
                }
                else
                {
                    this.mumbleUrlsContainer.Display();
                }
            });

            this.proxyUrlInput = this.popUp.Q<TextField>("settingsDTMProxyUrlInput");
            this.proxyUseFactoryInput = this.popUp.Q<Toggle>("settingsDTMProxyUseFactoryInput");
            if (!PlayAPI.IsConnected())
            {
                this.proxyUseFactoryInput.SetEnabled(false);
                this.proxyUseFactoryInput.AddToClassList("inputReadOnly");
            }

            this.proxyUrlContainer = this.popUp.Q<VisualElement>("settingsDTMProxyUrl");

            this.proxyUseFactoryInput.RegisterValueChangedCallback(value =>
            {
                if (value.newValue)
                {
                    this.proxyUrlContainer.Hide();
                }
                else
                {
                    this.proxyUrlContainer.Display();
                }
            });

            this.advancedSettings = this.popUp.Q<VisualElement>("settingsAdvancedSettings");
            this.advancedSettings.style.display = DisplayStyle.None;

            //Show Advanced Settings button
            this.showAdvancedSettings = this.popUp.Q<Button>("settingsShowAdvancedSettings");
            this.showAdvancedSettings.clickable.clicked += () =>
            {
                this.advancedSettings.style.display = DisplayStyle.Flex;
                this.hideAdvancedSettings.style.display = DisplayStyle.Flex;
                this.showAdvancedSettings.style.display = DisplayStyle.None;

                UIManager.StartCoroutine(CenterPopUpNextFrame());
            };

            //Hide Advanced Settings button
            this.hideAdvancedSettings = this.popUp.Q<Button>("settingsHideAdvancedSettings");
            this.hideAdvancedSettings.style.display = DisplayStyle.None;
            this.hideAdvancedSettings.clickable.clicked += () =>
            {
                this.advancedSettings.style.display = DisplayStyle.None;
                this.hideAdvancedSettings.style.display = DisplayStyle.None;
                this.showAdvancedSettings.style.display = DisplayStyle.Flex;

                UIManager.StartCoroutine(CenterPopUpNextFrame());
            };

            //Close button
            Button serverSettingsPopUpClose = this.popUp.Q<Button>("closeSettingsDTMPopUp");
            serverSettingsPopUpClose.clickable.clicked += () =>
            {
                ClosePopUp();
            };

            //Cancel button
            Button serverSettingsPopUpCancel = this.popUp.Q<Button>("settingsDTMCancel");
            serverSettingsPopUpCancel.clickable.clicked += () =>
            {
                ClosePopUp();
            };

            //Clear button
            this.serverSettingsPopUpClear = this.popUp.Q<Button>("settingsDTMClear");
            this.serverSettingsPopUpClear.clickable.clicked += () =>
            {
                if (SketchAPI.isUMI3DServerLaunched)
                    return;

                this.nameInput.value = "";
                this.httpPortInput.value = "";
                this.openToLanInput.value = true;
                this.websocketPortInput.value = "";
                this.udpPortInput.value = "";
                this.domainInput.value = "";
                this.natPortInput.value = "";
                this.natUrlInput.value = "";
                this.masterPortInput.value = "";
                this.masterUrlInput.value = "";
                this.worldControllerUrlInput.value = "";
                this.mumbleHttpUrlInput.value = "";
                this.mumbleUrlInput.value = "";
                this.mumbleUseFactoryInput.value = true;
                this.proxyUrlInput.value = "";
                this.proxyUseFactoryInput.value = true;

            };

            //Save button
            this.serverSettingsPopUpSave = this.popUp.Q<Button>("settingsDTMSave");
            this.serverSettingsPopUpSave.clickable.clicked += () =>
            {
                if (SketchAPI.isUMI3DServerLaunched)
                    return;

                ValidatePopUp();
            };
        }

        private IEnumerator CenterPopUpNextFrame()
        {
            yield return null;

            CenterPopUp();
        }

        public override void ValidatePopUp()
        {
            if (!int.TryParse(this.httpPortInput.value, out int httpPort)) httpPort = -1;
            if (!int.TryParse(this.udpPortInput.value, out int udpPort)) udpPort = -1;
            if (!int.TryParse(this.websocketPortInput.value, out int websocketPort)) websocketPort = -1;
            if (!int.TryParse(this.natPortInput.value, out int natPort)) natPort = -1;
            if (!int.TryParse(this.masterPortInput.value, out int masterPort)) masterPort = -1;

            SketchAPI.SetUMI3DSettings(
                new(this.nameInput.value, httpPort,
                this.openToLanInput.value, udpPort,
                websocketPort, this.domainInput.value,
                natPort, this.natUrlInput.value,
                masterPort, this.masterUrlInput.value,
                this.worldControllerUrlInput.value, this.mumbleUrlInput.value,
                this.mumbleHttpUrlInput.value, this.mumbleUseFactoryInput.value,
                this.proxyUrlInput.value, this.proxyUseFactoryInput.value
                ));

            ClosePopUp();
        }

        public override void OpenPopUp()
        {
            this.advancedSettings.style.display = DisplayStyle.None;
            this.hideAdvancedSettings.style.display = DisplayStyle.None;
            this.showAdvancedSettings.style.display = DisplayStyle.Flex;

            base.OpenPopUp();

            SketchAPI.GetUMI3DSettings(out IUMI3DManagementService.UMI3DServerSettings settings);

            this.nameInput.value = settings.name;
            this.openToLanInput.value = settings.openToLan;
            this.domainInput.value = settings.domain;
            this.natUrlInput.value = settings.natUrl;
            this.masterUrlInput.value = settings.masterUrl;
            this.worldControllerUrlInput.value = settings.worldControllerUrl;
            this.mumbleHttpUrlInput.value = settings.mumbleHttpIp;
            this.mumbleUrlInput.value = settings.mumbleIp;
            this.mumbleUseFactoryInput.value = settings.requestMumble;
            this.proxyUrlInput.value = settings.proxyIp;
            this.proxyUseFactoryInput.value = settings.requestProxy;

            if (settings.requestMumble)
                this.mumbleUrlsContainer.Hide();
            else
                this.mumbleUrlsContainer.Display();

            if (settings.requestProxy)
                this.proxyUrlContainer.Hide();
            else
                this.proxyUrlContainer.Display();

            UpdateServerLaunchedState();

            this.httpPortInput.value = (settings.httpPort != -1) ? settings.httpPort.ToString() : "";
            this.udpPortInput.value = (settings.udpPort != -1) ? settings.udpPort.ToString() : "";
            this.websocketPortInput.value = (settings.websocketPort != -1) ? settings.websocketPort.ToString() : "";
            this.natPortInput.value = (settings.natPort != -1) ? settings.natPort.ToString() : "";
            this.masterPortInput.value = (settings.masterPort != -1) ? settings.masterPort.ToString() : "";

            if (this.displayWarningMessage)
            {
                this.warningMessage.style.display = DisplayStyle.Flex;
            }
            else
            {
                this.warningMessage.style.display = DisplayStyle.None;
            }
        }

        public void UpdateServerLaunchedState()
        {
            if (SketchAPI.isUMI3DServerLaunched)
            {
                this.nameInput.isReadOnly = true;
                this.httpPortInput.isReadOnly = true;
                this.openToLanInput.SetEnabled(false);
                this.udpPortInput.isReadOnly = true;
                this.websocketPortInput.isReadOnly = true;
                this.domainInput.isReadOnly = true;
                this.natPortInput.isReadOnly = true;
                this.natUrlInput.isReadOnly = true;
                this.masterPortInput.isReadOnly = true;
                this.masterUrlInput.isReadOnly = true;
                this.worldControllerUrlInput.isReadOnly = true;
                this.mumbleHttpUrlInput.isReadOnly = true;
                this.mumbleUrlInput.isReadOnly = true;
                this.mumbleUseFactoryInput.SetEnabled(false);
                this.proxyUrlInput.isReadOnly = true;
                this.proxyUseFactoryInput.SetEnabled(false);

                this.nameInput.AddToClassList("inputReadOnly");
                this.httpPortInput.AddToClassList("inputReadOnly");
                this.openToLanInput.AddToClassList("inputReadOnly");
                this.udpPortInput.AddToClassList("inputReadOnly");
                this.websocketPortInput.AddToClassList("inputReadOnly");
                this.domainInput.AddToClassList("inputReadOnly");
                this.natPortInput.AddToClassList("inputReadOnly");
                this.natUrlInput.AddToClassList("inputReadOnly");
                this.masterPortInput.AddToClassList("inputReadOnly");
                this.masterUrlInput.AddToClassList("inputReadOnly");
                this.worldControllerUrlInput.AddToClassList("inputReadOnly");
                this.mumbleUrlInput.AddToClassList("inputReadOnly");
                this.mumbleHttpUrlInput.AddToClassList("inputReadOnly");
                this.mumbleUseFactoryInput.AddToClassList("inputReadOnly");
                this.proxyUrlInput.AddToClassList("inputReadOnly");
                this.proxyUseFactoryInput.AddToClassList("inputReadOnly");

                this.serverSettingsPopUpSave.AddToClassList("disablePopUpButton");
                this.serverSettingsPopUpClear.AddToClassList("disablePopUpButton");

            }
            else
            {
                this.nameInput.isReadOnly = false;
                this.httpPortInput.isReadOnly = false;
                this.openToLanInput.SetEnabled(true);
                this.udpPortInput.isReadOnly = false;
                this.websocketPortInput.isReadOnly = false;
                this.domainInput.isReadOnly = false;
                this.natPortInput.isReadOnly = false;
                this.natUrlInput.isReadOnly = false;
                this.masterPortInput.isReadOnly = false;
                this.masterUrlInput.isReadOnly = false;
                this.worldControllerUrlInput.isReadOnly = false;
                this.mumbleHttpUrlInput.isReadOnly = false;
                this.mumbleUrlInput.isReadOnly = false;
                this.proxyUrlInput.isReadOnly = false;

                this.nameInput.RemoveFromClassList("inputReadOnly");
                this.httpPortInput.RemoveFromClassList("inputReadOnly");
                this.openToLanInput.RemoveFromClassList("inputReadOnly");
                this.udpPortInput.RemoveFromClassList("inputReadOnly");
                this.websocketPortInput.RemoveFromClassList("inputReadOnly");
                this.domainInput.RemoveFromClassList("inputReadOnly");
                this.natPortInput.RemoveFromClassList("inputReadOnly");
                this.natUrlInput.RemoveFromClassList("inputReadOnly");
                this.masterPortInput.RemoveFromClassList("inputReadOnly");
                this.masterUrlInput.RemoveFromClassList("inputReadOnly");
                this.worldControllerUrlInput.RemoveFromClassList("inputReadOnly");
                this.mumbleUrlInput.RemoveFromClassList("inputReadOnly");
                this.mumbleHttpUrlInput.RemoveFromClassList("inputReadOnly");
                this.proxyUrlInput.RemoveFromClassList("inputReadOnly");

                this.serverSettingsPopUpSave.RemoveFromClassList("disablePopUpButton");
                this.serverSettingsPopUpClear.RemoveFromClassList("disablePopUpButton");

                if (!PlayAPI.IsConnected())
                {
                    this.mumbleUseFactoryInput.SetEnabled(false);
                    this.mumbleUseFactoryInput.AddToClassList("inputReadOnly");

                    this.proxyUseFactoryInput.SetEnabled(false);
                    this.proxyUseFactoryInput.AddToClassList("inputReadOnly");
                }
                else
                {
                    this.mumbleUseFactoryInput.SetEnabled(true);
                    this.mumbleUseFactoryInput.RemoveFromClassList("inputReadOnly");

                    this.proxyUseFactoryInput.SetEnabled(true);
                    this.proxyUseFactoryInput.RemoveFromClassList("inputReadOnly");
                }
            }
        }

        public override void ClosePopUp()
        {
            base.ClosePopUp();
            this.displayWarningMessage = false;
        }

        public void SetWarningMessage()
        {
            this.displayWarningMessage = true;
        }
    }
}