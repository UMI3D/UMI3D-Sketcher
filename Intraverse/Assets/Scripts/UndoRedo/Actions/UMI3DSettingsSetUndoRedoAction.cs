namespace DigitalTwinMaker
{
    public class UMI3DSettingsSetUndoRedoAction : AbstractUndoRedoAction
    {
        #region Fields

        private string name;
        private int httpPort;
        private bool openToLan;
        private int udpPort;
        private int websocketPort;
        private string domain;
        private int natPort;
        private string natUrl;
        private int masterPort;
        private string masterUrl;
        private string worldControllerUrl;
        private string mumbleIp;
        private string mumbleHttpIp;
        private bool requestMumble;
        private string proxyIp;
        private bool requestProxyIp;
        #endregion

        #region Constructor

        public UMI3DSettingsSetUndoRedoAction()
        {
            TwinPlayer.Instance.GetUMI3DSettings(out IUMI3DManagementService.UMI3DServerSettings settings, true);
            SetFromUMI3DSettings(settings);
        }

        void SetFromUMI3DSettings(IUMI3DManagementService.UMI3DServerSettings settings)
        {
            this.name = settings.name;
            this.httpPort = settings.httpPort;
            this.openToLan = settings.openToLan;
            this.udpPort = settings.udpPort;
            this.websocketPort = settings.websocketPort;
            this.domain = settings.domain;
            this.natPort = settings.natPort;
            this.natUrl = settings.natUrl;
            this.masterPort = settings.masterPort;
            this.masterUrl = settings.masterUrl;
            this.worldControllerUrl = settings.worldControllerUrl;
            this.mumbleHttpIp = settings.mumbleHttpIp;
            this.mumbleIp = settings.mumbleIp;
            this.requestMumble = settings.requestMumble;
            this.proxyIp = settings.proxyIp;
            this.requestProxyIp = settings.requestProxy;
        }

        #endregion

        #region Undo/Redo

        IUMI3DManagementService.UMI3DServerSettings FromThis()
        {
            return new(this.name, this.httpPort, this.openToLan, this.udpPort, this.websocketPort, this.domain, this.natPort, this.natUrl, this.masterPort, this.masterUrl, this.worldControllerUrl, this.mumbleIp, this.mumbleHttpIp, this.requestMumble, this.proxyIp, this.requestProxyIp);
        }

        public override void Undo()
        {
            IUMI3DManagementService.UMI3DServerSettings settings = FromThis();

            TwinPlayer.Instance.GetUMI3DSettings(out IUMI3DManagementService.UMI3DServerSettings settings2, true);
            SetFromUMI3DSettings(settings2);

            PlayAPI.SetUMI3DServerSettings(settings);

            UndoRedoManager.CanUndoOrRedo = true;
        }

        public override void Redo()
        {
            IUMI3DManagementService.UMI3DServerSettings settings = FromThis();

            TwinPlayer.Instance.GetUMI3DSettings(out IUMI3DManagementService.UMI3DServerSettings settings1, true);
            SetFromUMI3DSettings(settings1);

            PlayAPI.SetUMI3DServerSettings(settings);

            UndoRedoManager.CanUndoOrRedo = true;
        }

        #endregion
    }
}