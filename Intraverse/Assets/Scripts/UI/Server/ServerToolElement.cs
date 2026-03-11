using DigitalTwinMaker.PopUp;
using DigitalTwinMaker.UI.Manipulators;
using UnityEngine.UIElements;

namespace DigitalTwinMaker.UI
{
    public class ServerToolElement : VisualElement
    {
        public new class UxmlFactory : UxmlFactory<ServerToolElement, UxmlTraits> { }

        private bool canLaunchServer = false;

        private readonly Button serverPlayNotPossible, serverPlayBtn, serverStopBtn, serverSettingsBtn;
        private ServerSettingsPopUp settingsPopUp;

        public ServerToolElement()
        {
            AddToClassList("server-tool");

            Label label = new() { name = "server-tool__label", text = "Server" };
            label.AddToClassList(label.name);
            Add(label);

            serverPlayNotPossible = new Button() { name = "server-tool__server-play-not-possible-btn" };
            serverPlayNotPossible.AddToClassList(serverPlayNotPossible.name);
            serverPlayNotPossible.AddToClassList("server-tool__play-btn");
            serverPlayNotPossible.clickable.clicked += PlayNotPossible;
            Add(serverPlayNotPossible);

            serverPlayBtn = new Button() { name = "server-tool__server-play-btn", tooltip = "Play UMI3D Server" };
            serverPlayBtn.AddToClassList(serverPlayBtn.name);
            serverPlayBtn.AddToClassList("server-tool__play-btn");
            serverPlayBtn.Hide();
            serverPlayBtn.clickable.clicked += Play;
            Add(serverPlayBtn);

            serverStopBtn = new Button() { name = "server-tool__server-stop-btn", tooltip = "Stop UMI3D Server" };
            serverStopBtn.AddToClassList(serverStopBtn.name);
            serverStopBtn.AddToClassList("server-tool__play-btn");
            serverStopBtn.Hide();
            serverStopBtn.clickable.clicked += Stop;
            Add(serverStopBtn);

            serverSettingsBtn = new Button() { name = "server-tool__server-settings-btn", tooltip = "UMI3D Server settings" };
            serverSettingsBtn.AddToClassList(serverSettingsBtn.name);
            serverSettingsBtn.AddToClassList("server-tool__play-btn");
            serverSettingsBtn.clickable.clicked += ToggleServerSettings;
            Add(serverSettingsBtn);
        }

        public void Init(ToolTips.ToolTip tooltip, ServerSettingsPopUp settingsPopUp)
        {
            serverPlayBtn.AddManipulator(new ToolTipManipulator(tooltip, ToolTipPositionningHint.Bottom));
            serverStopBtn.AddManipulator(new ToolTipManipulator(tooltip, ToolTipPositionningHint.Bottom));
            serverSettingsBtn.AddManipulator(new ToolTipManipulator(tooltip, ToolTipPositionningHint.Bottom));

            this.settingsPopUp = settingsPopUp;

            SketchAPI.OnReset += OnReset;
            SketchAPI.OnLoadFinished += OnLaunchedFinished;
            SketchAPI.onIUMI3DSettingsEventChanged.AddListener(OnServerSettingsChanged);
            SketchAPI.onUMI3DLaunched.AddListener(OnServerLaunched);
            SketchAPI.onUMI3DStopped.AddListener(OnServerStopped);
        }

        private void Play()
        {
            if (canLaunchServer)
                SketchAPI.LaunchUMI3D();
        }

        private void Stop() => SketchAPI.StopUMI3D();

        private void ToggleServerSettings()
        {
            if (settingsPopUp is null)
                return;

            if (settingsPopUp.IsDisplayed())
                settingsPopUp.ClosePopUp();
            else
                settingsPopUp.OpenPopUp();
        }

        private void PlayNotPossible()
        {
            settingsPopUp.SetWarningMessage();
            if (!settingsPopUp.IsDisplayed())
                settingsPopUp.OpenPopUp();
        }

        private void OnReset()
        {
            canLaunchServer = false;
            serverPlayBtn.Hide();
            serverStopBtn.Hide();
            serverPlayNotPossible.Display();
        }

        private void OnLaunchedFinished(ProjectType _)
        {
            canLaunchServer = true;
            SketchAPI.GetUMI3DSettings(out IUMI3DManagementService.UMI3DServerSettings settings);

            OnServerSettingsChanged(settings);
        }

        private void OnServerSettingsChanged(IUMI3DManagementService.UMI3DServerSettings settings)
        {
            if (string.IsNullOrEmpty(settings.name))
            {
                serverPlayBtn.Hide();
                serverPlayNotPossible.Display();
            }
            else if (serverPlayNotPossible.style.display == DisplayStyle.Flex)
            {
                serverPlayBtn.Display();
                serverPlayNotPossible.Hide();
            }
        }

        private void OnServerLaunched()
        {
            this.serverPlayBtn.Hide();
            this.serverStopBtn.Display();

            // can be optimized, only one instance of this element needs to update the popup
            settingsPopUp.UpdateServerLaunchedState();
        }

        private void OnServerStopped()
        {
            this.serverPlayBtn.Display();
            this.serverStopBtn.Hide();

            // can be optimized, only one instance of this element needs to update the popup
            settingsPopUp.UpdateServerLaunchedState();
        }
    }

}
