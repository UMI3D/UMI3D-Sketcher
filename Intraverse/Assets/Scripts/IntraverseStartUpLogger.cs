using DigitalTwinMaker;
using DigitalTwinMaker.UI;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using umi3d.common;
using umi3d.edk.collaboration;
using UnityEngine;

namespace Intraverse
{
    /// <summary>
    /// A class to load startup time in batchmode.
    /// </summary>
    public class IntraverseStartUpLogger : MonoBehaviour
    {
        public const string STARTUP_LOGGER_PREFIX = "[Sketcher Start Up Logger]";

        private float startLoadingTime = 0;

        private void Start()
        {
            if (!ShouldLog())
                return;

            if (UIManager.Exists)
                Log("Launch " + Application.productName + " " + Common.SketcherVersion.VERSION);

            Log($"{STARTUP_LOGGER_PREFIX} Startup {Time.realtimeSinceStartup} (s)");

            PlayAPI.onProjectLoadStarted.AddListener(LoadingStart);
            PlayAPI.onProjectLoadFinished.AddListener(LoadingStop);
            PlayAPI.onUMI3DLaunched.AddListener(ServerStart);
        }

        private void OnDestroy()
        {
            if (!ShouldLog())
                return;

            PlayAPI.onProjectLoadStarted.RemoveListener(LoadingStart);
            PlayAPI.onProjectLoadFinished.RemoveListener(LoadingStop);
            PlayAPI.onUMI3DLaunched.RemoveListener(ServerStart);
        }

        private void LoadingStart()
        {
            this.startLoadingTime = Time.realtimeSinceStartup;

            Log($"{STARTUP_LOGGER_PREFIX} Loading starts at {Time.realtimeSinceStartup} (s)");
        }

        private async void LoadingStop(DigitalTwinMaker.ProjectType _)
        {
            float loadingTime = Time.realtimeSinceStartup - this.startLoadingTime;

            Log($"{STARTUP_LOGGER_PREFIX} Loading finished at {Time.realtimeSinceStartup} (s). Duration {loadingTime}s.");

            StringBuilder builder = new("Save loaded with these addons : \n");

            System.Collections.Generic.IEnumerable<DigitalTwinMaker.Factory.Addon.AddonMemory> addons = SketchAPI.GetAddonsInScene();

            if (addons.Count() > 0)
            {
                foreach (DigitalTwinMaker.Factory.Addon.AddonMemory addon in addons)
                {
                    builder.Append($"\t- {addon.connector.addonInfo.addonName} : {addon.connector.addonInfo.addonVersion}\n");
                }

                Log(builder.ToString());
            }

            try
            {
                await Task.Yield();

                builder = new("Save loaded with these parameters : \n");
                builder.AppendLine($"\t{UMI3DLauncher.nameParam} : {UMI3DCollaborationEnvironment.Instance.environmentName}");
                builder.AppendLine($"\t{UMI3DLauncher.ipParam} private");
                builder.AppendLine($"\t{UMI3DLauncher.authParam} private ");
                builder.AppendLine($"\t{UMI3DLauncher.tokenLifeParam} : {UMI3DCollaborationServer.Instance.tokenLifeTime}");
                builder.AppendLine($"\t{UMI3DLauncher.httpPortParam} : {UMI3DCollaborationServer.Instance.httpPort}");
                builder.AppendLine($"\t{UMI3DLauncher.wchttpPortParam} : {UMI3DCollaborationServer.Instance.httpPortForWorldController}");
                builder.AppendLine($"\t{UMI3DLauncher.wchttpPortParam2} : {UMI3DCollaborationServer.Instance.httpPortForWorldController}");
                builder.AppendLine($"\t{UMI3DLauncher.resourcesDefaultUrlParam} : {UMI3DCollaborationServer.Instance.resourcesUrl}");
                builder.AppendLine($"\t{UMI3DLauncher.forgePortParam} : {UMI3DCollaborationServer.Instance.forgePort}");
                builder.AppendLine($"\t{UMI3DLauncher.masterIpParam} : {UMI3DCollaborationServer.Instance.forgeMasterServerHost}");
                builder.AppendLine($"\t{UMI3DLauncher.masterPortParam} : {UMI3DCollaborationServer.Instance.forgeMasterServerPort}");
                builder.AppendLine($"\t{UMI3DLauncher.natIpParam} : {UMI3DCollaborationServer.Instance.forgeNatServerHost}");
                builder.AppendLine($"\t{UMI3DLauncher.natPortParam} : {UMI3DCollaborationServer.Instance.forgeNatServerPort}");
                builder.AppendLine($"\t{UMI3DLauncher.maxNbPlayerParam} : {UMI3DCollaborationServer.Instance.forgeMaxNbPlayer}");
                builder.AppendLine($"\t{UMI3DLauncher.sessionIdParam} : {UMI3DCollaborationServer.Instance.sessionId}");
                builder.AppendLine($"\t{UMI3DLauncher.sessionCommentParam} : {UMI3DCollaborationServer.Instance.descriptionComment}");
                builder.AppendLine($"\t{UMI3DLauncher.iconParam} {UMI3DCollaborationServer.Instance.iconServerUrl}");
                builder.AppendLine($"\t{UMI3DLauncher.loggingScopeParam} : {UMI3DLogger.LogScope}");
                builder.AppendLine($"\t{UMI3DLauncher.loggingLevelParam} : {UMI3DLogger.LogLevel}");
                builder.AppendLine($"\t{UMI3DLauncher.loginfoOutputPathParam} : {UMI3DLogger.LogInfoPath}");
                builder.AppendLine($"\t{UMI3DLauncher.loginfoFrequencyParam} : {UMI3DLogger.LogInfoDelta}");
                builder.AppendLine($"\t{UMI3DLauncher.logOutputPathParam} : {UMI3DLogger.LogPath}");
                builder.AppendLine($"\t{UMI3DLauncher.murmurServerParam} : {UMI3DCollaborationServer.Instance.mumbleIp}");
                builder.AppendLine($"\t{UMI3DLauncher.httpMurmurServerParam} : {UMI3DCollaborationServer.Instance.mumbleHttpIp}");

                TwinPlayer.Instance.LogCmdParameters(builder);

                Log(builder.ToString());
            }
            catch (System.Exception ex)
            {
                Debug.LogException(ex);
            }
        }

        private void ServerStart()
        {
            Log($"{STARTUP_LOGGER_PREFIX} Server starts after {Time.realtimeSinceStartup} (s).");
        }

        private static void Log(string message)
        {
            Debug.Log("");
            Debug.Log("----------------------------------------------------------------------");
            Debug.Log(message);
            Debug.Log("----------------------------------------------------------------------");
            Debug.Log("");
        }

        private static float openingSaveTime;

        public static void StartOpeningSave()
        {
            openingSaveTime = Time.realtimeSinceStartup;
        }

        public static void StopOpeningSave()
        {
            if (ShouldLog())
                Log($"{STARTUP_LOGGER_PREFIX} Reading save file duration {Time.realtimeSinceStartup - openingSaveTime} (s)");
        }

        private static bool ShouldLog() => Application.isBatchMode;

    }
}

