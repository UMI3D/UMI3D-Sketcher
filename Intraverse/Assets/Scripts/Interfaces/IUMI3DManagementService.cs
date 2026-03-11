//using Dreamtime.AvatarManagement;
using UnityEngine;

namespace DigitalTwinMaker
{
    public interface IUMI3DManagementService
    {
        /// <summary>
        /// Root of the main UMI3D scene.
        /// </summary>
        Transform Umi3dRoot { get; }

        IAvatarManager AvatarManager { get; }

        /// <summary>
        /// Get the settings of the UMI3D server.
        /// </summary>
        void GetUMI3DSettings(out UMI3DServerSettings serverSettings, bool forSave);

        /// <summary>
        /// Set the settings for the UMI3D server
        /// </summary>
        void SetUMI3DSettings(UMI3DServerSettings serverSettings);

        /// <summary>
        /// Set the default settings for the UMI3D server
        /// </summary>
        void SetDefaultUMI3DSettings(UMI3DServerSettings serverSettings);

        public struct UMI3DServerSettings
        {
            public string name;
            public int httpPort;
            public bool openToLan;
            public int udpPort;
            public int websocketPort;
            public string domain;
            public int natPort;
            public string natUrl;
            public int masterPort;
            public string masterUrl;
            public string worldControllerUrl;
            public string mumbleIp;
            public string mumbleHttpIp;
            public bool requestMumble;
            public string proxyIp;
            public bool requestProxy;

            public UMI3DServerSettings(string name, int httpPort, bool openToLan, int udpPort, int websocketPort, string domain, int natPort, string natUrl, int masterPort, string masterUrl, string worldControllerUrl, string mumbleIp, string mumbleHttpIp, bool requestMumble, string proxyIp, bool requestProxy)
            {
                this.name = name;
                this.httpPort = httpPort;
                this.openToLan = openToLan;
                this.udpPort = udpPort;
                this.websocketPort = websocketPort;
                this.domain = domain;
                this.natPort = natPort;
                this.natUrl = natUrl;
                this.masterPort = masterPort;
                this.masterUrl = masterUrl;
                this.worldControllerUrl = worldControllerUrl;
                this.mumbleIp = mumbleIp;
                this.mumbleHttpIp = mumbleHttpIp;
                this.requestMumble = requestMumble;
                this.proxyIp = proxyIp;
                this.requestProxy = requestProxy;
            }
        }

        /// <summary>
        /// Launch the UMI3D server.
        /// </summary>
        void LaunchUMI3D();

        /// <summary>
        /// Stop the UMI3D server.
        /// </summary>
        /// <param name="sendError">Send an error if the UMI3D server is not launched.</param>
        bool StopUMI3D(bool sendError = true);
    }
}
