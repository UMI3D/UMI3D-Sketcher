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

            this.serverPlayNotPossible = new Button() { name = "server-tool__server-play-not-possible-btn" };
            this.serverPlayNotPossible.AddToClassList(this.serverPlayNotPossible.name);
            this.serverPlayNotPossible.AddToClassList("server-tool__play-btn");
            this.serverPlayNotPossible.clickable.clicked += PlayNotPossible;
            Add(this.serverPlayNotPossible);

            this.serverPlayBtn = new Button() { name = "server-tool__server-play-btn", tooltip = "Play UMI3D Server" };
            this.serverPlayBtn.AddToClassList(this.serverPlayBtn.name);
            this.serverPlayBtn.AddToClassList("server-tool__play-btn");
            this.serverPlayBtn.Hide();
            this.serverPlayBtn.clickable.clicked += Play;
            Add(this.serverPlayBtn);

            this.serverStopBtn = new Button() { name = "server-tool__server-stop-btn", tooltip = "Stop UMI3D Server" };
            this.serverStopBtn.AddToClassList(this.serverStopBtn.name);
            this.serverStopBtn.AddToClassList("server-tool__play-btn");
            this.serverStopBtn.Hide();
            this.serverStopBtn.clickable.clicked += Stop;
            Add(this.serverStopBtn);

            this.serverSettingsBtn = new Button() { name = "server-tool__server-settings-btn", tooltip = "UMI3D Server settings" };
            this.serverSettingsBtn.AddToClassList(this.serverSettingsBtn.name);
            this.serverSettingsBtn.AddToClassList("server-tool__play-btn");
            this.serverSettingsBtn.clickable.clicked += ToggleServerSettings;
            Add(this.serverSettingsBtn);
        }

        public void Init(ToolTips.ToolTip tooltip, ServerSettingsPopUp settingsPopUp)
        {
            this.serverPlayBtn.AddManipulator(new ToolTipManipulator(tooltip, ToolTipPositionningHint.Bottom));
            this.serverStopBtn.AddManipulator(new ToolTipManipulator(tooltip, ToolTipPositionningHint.Bottom));
            this.serverSettingsBtn.AddManipulator(new ToolTipManipulator(tooltip, ToolTipPositionningHint.Bottom));

            this.settingsPopUp = settingsPopUp;

            SketchAPI.OnReset += OnReset;
            SketchAPI.OnLoadFinished += OnLaunchedFinished;
            SketchAPI.onIUMI3DSettingsEventChanged.AddListener(OnServerSettingsChanged);
            SketchAPI.onUMI3DLaunched.AddListener(OnServerLaunched);
            SketchAPI.onUMI3DStopped.AddListener(OnServerStopped);
        }

        private void Play()
        {
            if (this.canLaunchServer)
                SketchAPI.LaunchUMI3D();
        }

        private void Stop() => SketchAPI.StopUMI3D();

        private void ToggleServerSettings()
        {
            if (this.settingsPopUp is null)
                return;

            if (this.settingsPopUp.IsDisplayed())
                this.settingsPopUp.ClosePopUp();
            else
                this.settingsPopUp.OpenPopUp();
        }

        private void PlayNotPossible()
        {
            this.settingsPopUp.SetWarningMessage();
            if (!this.settingsPopUp.IsDisplayed())
                this.settingsPopUp.OpenPopUp();
        }

        private void OnReset()
        {
            this.canLaunchServer = false;
            this.serverPlayBtn.Hide();
            this.serverStopBtn.Hide();
            this.serverPlayNotPossible.Display();
        }

        private void OnLaunchedFinished(ProjectType _)
        {
            this.canLaunchServer = true;
            SketchAPI.GetUMI3DSettings(out IUMI3DManagementService.UMI3DServerSettings settings);

            OnServerSettingsChanged(settings);
        }

        private void OnServerSettingsChanged(IUMI3DManagementService.UMI3DServerSettings settings)
        {
            if (string.IsNullOrEmpty(settings.name))
            {
                this.serverPlayBtn.Hide();
                this.serverPlayNotPossible.Display();
            }
            else if (this.serverPlayNotPossible.style.display == DisplayStyle.Flex)
            {
                this.serverPlayBtn.Display();
                this.serverPlayNotPossible.Hide();
            }
        }

        private void OnServerLaunched()
        {
            this.serverPlayBtn.Hide();
            this.serverStopBtn.Display();

            // can be optimized, only one instance of this element needs to update the popup
            this.settingsPopUp.UpdateServerLaunchedState();
        }

        private void OnServerStopped()
        {
            this.serverPlayBtn.Display();
            this.serverStopBtn.Hide();

            // can be optimized, only one instance of this element needs to update the popup
            this.settingsPopUp.UpdateServerLaunchedState();
        }
    }
}
