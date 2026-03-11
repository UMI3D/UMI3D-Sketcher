using DigitalTwinMaker.UI;
using System.Collections.Generic;
using System.Linq;
using System.Text;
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
                Log("Launch " + Application.productName + " " + UIManager.Instance.SketcherVersion);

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

        private void LoadingStop(DigitalTwinMaker.ProjectType _)
        {
            float loadingTime = Time.realtimeSinceStartup - this.startLoadingTime;

            Log($"{STARTUP_LOGGER_PREFIX} Loading finished at {Time.realtimeSinceStartup} (s). Duration {loadingTime}s.");

            StringBuilder builder = new("Save loaded with these addons : \n");

            IEnumerable<DigitalTwinMaker.Factory.Addon.AddonMemory> addons = SketchAPI.GetAddonsInScene();

            if (addons.Count() > 0)
            {
                foreach (DigitalTwinMaker.Factory.Addon.AddonMemory addon in addons)
                {
                    builder.Append($"   - {addon.connector.addonInfo.addonName} : {addon.connector.addonInfo.addonVersion}\n");
                }

                Log(builder.ToString());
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


