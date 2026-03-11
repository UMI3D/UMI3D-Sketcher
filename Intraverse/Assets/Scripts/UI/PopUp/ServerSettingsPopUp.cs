using DigitalTwinMaker.UI;
using Intraverse;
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
            warningMessage = popUp.Q<VisualElement>("warningMessage");
            SketchAPI.OnReset += () => { displayWarningMessage = false; };

            //InputFields 
            nameInput = popUp.Q<TextField>("settingsDTMNameInput");
            httpPortInput = popUp.Q<TextField>("settingsDTMHttpPortInput");
            openToLanInput = popUp.Q<Toggle>("settingsDTMOpenToLanInput");
            websocketPortInput = popUp.Q<TextField>("settingsDTMWebsocketPortInput");
            udpPortInput = popUp.Q<TextField>("settingsDTMUdpPortInput");
            domainInput = popUp.Q<TextField>("settingsDTMDomainInput");
            natPortInput = popUp.Q<TextField>("settingsDTMNatPortInput");
            natUrlInput = popUp.Q<TextField>("settingsDTMNatUrlInput");
            masterPortInput = popUp.Q<TextField>("settingsDTMMasterPortInput");
            masterUrlInput = popUp.Q<TextField>("settingsDTMMasterUrlInput");
            worldControllerUrlInput = popUp.Q<TextField>("settingsDTMWorldControllerUrlInput");

            mumbleUrlInput = popUp.Q<TextField>("settingsDTMMumbleUrlInput");
            mumbleHttpUrlInput = popUp.Q<TextField>("settingsDTMMumbleHttpUrlInput");
            mumbleUseFactoryInput = popUp.Q<Toggle>("settingsDTMMumbleUseFactoryInput");
            if (!PlayAPI.IsConnected())
            {
                mumbleUseFactoryInput.SetEnabled(false);
                mumbleUseFactoryInput.AddToClassList("inputReadOnly");
            }

            mumbleUrlsContainer = popUp.Q<VisualElement>("settingsDTMMumbleUrls");

            mumbleUseFactoryInput.RegisterValueChangedCallback(value =>
            {
                if (value.newValue)
                {
                    mumbleUrlsContainer.Hide();
                }
                else
                {
                    mumbleUrlsContainer.Display();
                }
            });

            proxyUrlInput = popUp.Q<TextField>("settingsDTMProxyUrlInput");
            proxyUseFactoryInput = popUp.Q<Toggle>("settingsDTMProxyUseFactoryInput");
            if (!PlayAPI.IsConnected())
            {
                proxyUseFactoryInput.SetEnabled(false);
                proxyUseFactoryInput.AddToClassList("inputReadOnly");
            }

            proxyUrlContainer = popUp.Q<VisualElement>("settingsDTMProxyUrl");

            proxyUseFactoryInput.RegisterValueChangedCallback(value =>
            {
                if (value.newValue)
                {
                    proxyUrlContainer.Hide();
                }
                else
                {
                    proxyUrlContainer.Display();
                }
            });

            advancedSettings = popUp.Q<VisualElement>("settingsAdvancedSettings");
            advancedSettings.style.display = DisplayStyle.None;

            //Show Advanced Settings button
            showAdvancedSettings = popUp.Q<Button>("settingsShowAdvancedSettings");
            showAdvancedSettings.clickable.clicked += () =>
            {
                advancedSettings.style.display = DisplayStyle.Flex;
                hideAdvancedSettings.style.display = DisplayStyle.Flex;
                showAdvancedSettings.style.display = DisplayStyle.None;

                UIManager.StartCoroutine(CenterPopUpNextFrame());
            };

            //Hide Advanced Settings button
            hideAdvancedSettings = popUp.Q<Button>("settingsHideAdvancedSettings");
            hideAdvancedSettings.style.display = DisplayStyle.None;
            hideAdvancedSettings.clickable.clicked += () =>
            {
                advancedSettings.style.display = DisplayStyle.None;
                hideAdvancedSettings.style.display = DisplayStyle.None;
                showAdvancedSettings.style.display = DisplayStyle.Flex;

                UIManager.StartCoroutine(CenterPopUpNextFrame());
            };

            //Close button
            Button serverSettingsPopUpClose = popUp.Q<Button>("closeSettingsDTMPopUp");
            serverSettingsPopUpClose.clickable.clicked += () =>
            {
                ClosePopUp();
            };

            //Cancel button
            Button serverSettingsPopUpCancel = popUp.Q<Button>("settingsDTMCancel");
            serverSettingsPopUpCancel.clickable.clicked += () =>
            {
                ClosePopUp();
            };

            //Clear button
            serverSettingsPopUpClear = popUp.Q<Button>("settingsDTMClear");
            serverSettingsPopUpClear.clickable.clicked += () =>
            {
                if (SketchAPI.isUMI3DServerLaunched)
                    return;

                nameInput.value = "";
                httpPortInput.value = "";
                openToLanInput.value = true;
                websocketPortInput.value = "";
                udpPortInput.value = "";
                domainInput.value = "";
                natPortInput.value = "";
                natUrlInput.value = "";
                masterPortInput.value = "";
                masterUrlInput.value = "";
                worldControllerUrlInput.value = "";
                mumbleHttpUrlInput.value = "";
                mumbleUrlInput.value = "";
                mumbleUseFactoryInput.value = true;
                proxyUrlInput.value = "";
                proxyUseFactoryInput.value = true;

            };

            //Save button
            serverSettingsPopUpSave = popUp.Q<Button>("settingsDTMSave");
            serverSettingsPopUpSave.clickable.clicked += () =>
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
            if (!int.TryParse(httpPortInput.value, out int httpPort)) httpPort = -1;
            if (!int.TryParse(udpPortInput.value, out int udpPort)) udpPort = -1;
            if (!int.TryParse(websocketPortInput.value, out int websocketPort)) websocketPort = -1;
            if (!int.TryParse(natPortInput.value, out int natPort)) natPort = -1;
            if (!int.TryParse(masterPortInput.value, out int masterPort)) masterPort = -1;

            SketchAPI.SetUMI3DSettings(
                new(nameInput.value, httpPort,
                openToLanInput.value, udpPort,
                websocketPort, domainInput.value,
                natPort,natUrlInput.value,
                masterPort, masterUrlInput.value,
                worldControllerUrlInput.value, mumbleUrlInput.value,
                mumbleHttpUrlInput.value, mumbleUseFactoryInput.value,
                proxyUrlInput.value, proxyUseFactoryInput.value
                ));

            ClosePopUp();
        }

        public override void OpenPopUp()
        {
            advancedSettings.style.display = DisplayStyle.None;
            hideAdvancedSettings.style.display = DisplayStyle.None;
            showAdvancedSettings.style.display = DisplayStyle.Flex;

            base.OpenPopUp();

            SketchAPI.GetUMI3DSettings(out IUMI3DManagementService.UMI3DServerSettings settings);

            nameInput.value = settings.name;
            openToLanInput.value = settings.openToLan;
            domainInput.value = settings.domain;
            natUrlInput.value = settings.natUrl;
            masterUrlInput.value = settings.masterUrl;
            worldControllerUrlInput.value = settings.worldControllerUrl;
            mumbleHttpUrlInput.value = settings.mumbleHttpIp;
            mumbleUrlInput.value = settings.mumbleIp;
            mumbleUseFactoryInput.value = settings.requestMumble;
            proxyUrlInput.value = settings.proxyIp;
            proxyUseFactoryInput.value = settings.requestProxy;


            if (settings.requestMumble)
                mumbleUrlsContainer.Hide();
            else
                mumbleUrlsContainer.Display();

            if (settings.requestProxy)
                proxyUrlContainer.Hide();
            else
                proxyUrlContainer.Display();

            UpdateServerLaunchedState();

            httpPortInput.value = (settings.httpPort != -1) ? settings.httpPort.ToString() : "";
            udpPortInput.value = (settings.udpPort != -1) ? settings.udpPort.ToString() : "";
            websocketPortInput.value = (settings.websocketPort != -1) ? settings.websocketPort.ToString() : "";
            natPortInput.value = (settings.natPort != -1) ? settings.natPort.ToString(): "";
            masterPortInput.value = (settings.masterPort != -1) ? settings.masterPort.ToString() : "";

            if (displayWarningMessage)
            {
                warningMessage.style.display = DisplayStyle.Flex;
            }
            else
            {
                warningMessage.style.display = DisplayStyle.None;
            }
        }

        public void UpdateServerLaunchedState()
        {
            if (SketchAPI.isUMI3DServerLaunched)
            {
                nameInput.isReadOnly = true;
                httpPortInput.isReadOnly = true;
                openToLanInput.SetEnabled(false);
                udpPortInput.isReadOnly = true;
                websocketPortInput.isReadOnly = true;
                domainInput.isReadOnly = true;
                natPortInput.isReadOnly = true;
                natUrlInput.isReadOnly = true;
                masterPortInput.isReadOnly = true;
                masterUrlInput.isReadOnly = true;
                worldControllerUrlInput.isReadOnly = true;
                mumbleHttpUrlInput.isReadOnly = true;
                mumbleUrlInput.isReadOnly = true;
                mumbleUseFactoryInput.SetEnabled(false);
                proxyUrlInput.isReadOnly = true;
                proxyUseFactoryInput.SetEnabled(false);

                nameInput.AddToClassList("inputReadOnly");
                httpPortInput.AddToClassList("inputReadOnly");
                openToLanInput.AddToClassList("inputReadOnly");
                udpPortInput.AddToClassList("inputReadOnly");
                websocketPortInput.AddToClassList("inputReadOnly");
                domainInput.AddToClassList("inputReadOnly");
                natPortInput.AddToClassList("inputReadOnly");
                natUrlInput.AddToClassList("inputReadOnly");
                masterPortInput.AddToClassList("inputReadOnly");
                masterUrlInput.AddToClassList("inputReadOnly");
                worldControllerUrlInput.AddToClassList("inputReadOnly");
                mumbleUrlInput.AddToClassList("inputReadOnly");
                mumbleHttpUrlInput.AddToClassList("inputReadOnly");
                mumbleUseFactoryInput.AddToClassList("inputReadOnly");
                proxyUrlInput.AddToClassList("inputReadOnly");
                proxyUseFactoryInput.AddToClassList("inputReadOnly");

                serverSettingsPopUpSave.AddToClassList("disablePopUpButton");
                serverSettingsPopUpClear.AddToClassList("disablePopUpButton");

            }
            else
            {
                nameInput.isReadOnly = false;
                httpPortInput.isReadOnly = false;
                openToLanInput.SetEnabled(true);
                udpPortInput.isReadOnly = false;
                websocketPortInput.isReadOnly = false;
                domainInput.isReadOnly = false;
                natPortInput.isReadOnly = false;
                natUrlInput.isReadOnly = false;
                masterPortInput.isReadOnly = false;
                masterUrlInput.isReadOnly = false;
                worldControllerUrlInput.isReadOnly = false;
                mumbleHttpUrlInput.isReadOnly = false;
                mumbleUrlInput.isReadOnly = false;
                proxyUrlInput.isReadOnly = false;

                nameInput.RemoveFromClassList("inputReadOnly");
                httpPortInput.RemoveFromClassList("inputReadOnly");
                openToLanInput.RemoveFromClassList("inputReadOnly");
                udpPortInput.RemoveFromClassList("inputReadOnly");
                websocketPortInput.RemoveFromClassList("inputReadOnly");
                domainInput.RemoveFromClassList("inputReadOnly");
                natPortInput.RemoveFromClassList("inputReadOnly");
                natUrlInput.RemoveFromClassList("inputReadOnly");
                masterPortInput.RemoveFromClassList("inputReadOnly");
                masterUrlInput.RemoveFromClassList("inputReadOnly");
                worldControllerUrlInput.RemoveFromClassList("inputReadOnly");
                mumbleUrlInput.RemoveFromClassList("inputReadOnly");
                mumbleHttpUrlInput.RemoveFromClassList("inputReadOnly");
                proxyUrlInput.RemoveFromClassList("inputReadOnly");

                serverSettingsPopUpSave.RemoveFromClassList("disablePopUpButton");
                serverSettingsPopUpClear.RemoveFromClassList("disablePopUpButton");

                if (!PlayAPI.IsConnected())
                {
                    mumbleUseFactoryInput.SetEnabled(false);
                    mumbleUseFactoryInput.AddToClassList("inputReadOnly");

                    proxyUseFactoryInput.SetEnabled(false);
                    proxyUseFactoryInput.AddToClassList("inputReadOnly");
                }
                else
                {
                    mumbleUseFactoryInput.SetEnabled(true);
                    mumbleUseFactoryInput.RemoveFromClassList("inputReadOnly");

                    proxyUseFactoryInput.SetEnabled(true);
                    proxyUseFactoryInput.RemoveFromClassList("inputReadOnly");
                }
            }
        }

        public override void ClosePopUp()
        {
            base.ClosePopUp();
            displayWarningMessage = false;
        }

        public void SetWarningMessage()
        {
            displayWarningMessage = true;
        }
    }
}