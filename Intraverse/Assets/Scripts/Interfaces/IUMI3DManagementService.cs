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

        [System.Serializable]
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

            public static bool operator ==(UMI3DServerSettings a, UMI3DServerSettings b)
            {
                if (a.name != b.name)
                    return false;
                if (a.httpPort != b.httpPort)
                    return false;
                if (a.openToLan != b.openToLan)
                    return false;
                if (a.udpPort != b.udpPort)
                    return false;
                if (a.websocketPort != b.websocketPort)
                    return false;
                if (a.domain != b.domain)
                    return false;
                if (a.natPort != b.natPort)
                    return false;
                if (a.masterPort != b.masterPort)
                    return false;
                if (a.masterUrl != b.masterUrl)
                    return false;
                if (a.worldControllerUrl != b.worldControllerUrl)
                    return false;
                if (a.mumbleIp != b.mumbleIp)
                    return false;
                if (a.mumbleHttpIp != b.mumbleHttpIp)
                    return false;
                if (a.requestMumble != b.requestMumble)
                    return false;
                if (a.proxyIp != b.proxyIp)
                    return false;
                if (a.requestProxy != b.requestProxy)
                    return false;

                return true;
            }

            public static bool operator !=(UMI3DServerSettings a, UMI3DServerSettings b)
            {
                return !(a == b);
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
