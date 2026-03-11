using Intraverse;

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
            name = settings.name;
            httpPort = settings.httpPort;
            openToLan = settings.openToLan;
            udpPort = settings.udpPort;
            websocketPort = settings.websocketPort;
            domain = settings.domain;
            natPort = settings.natPort;
            natUrl = settings.natUrl;
            masterPort = settings.masterPort;
            masterUrl = settings.masterUrl;
            worldControllerUrl = settings.worldControllerUrl;
            mumbleHttpIp = settings.mumbleHttpIp;
            mumbleIp = settings.mumbleIp;
            requestMumble = settings.requestMumble;
            proxyIp = settings.proxyIp;
            requestProxyIp = settings.requestProxy;
        }

        #endregion

        #region Undo/Redo

        IUMI3DManagementService.UMI3DServerSettings FromThis()
        {
            return new(name, httpPort, openToLan, udpPort, websocketPort, domain, natPort, natUrl, masterPort, masterUrl, worldControllerUrl, mumbleIp, mumbleHttpIp, requestMumble, proxyIp, requestProxyIp);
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