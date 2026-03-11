using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace DigitalTwinMaker
{

    internal class ResourcesToSave : MonoBehaviour
    {
        #region Static Fields

        private static readonly List<ResourcesToSave> resources = new List<ResourcesToSave>();

        #endregion

        #region Fields

        [SerializeField]
        private List<string> resourcesToSave = new List<string>();

        private bool activated = true;

        #endregion

        #region Static Methods

        public static List<FileInfo> GetResourcesToSave()
        {
            string appRoot = Path.GetFullPath(UnityEngine.Application.dataPath + "/../");
            string resourcesfullPath = inetum.unityUtils.Path.Combine(appRoot, TwinPlayer.resourcesPath);

            var alreadyAddedResources = new HashSet<string>();
            var files = new List<FileInfo>();

            foreach (ResourcesToSave resourcesToSave in resources)
            {
                foreach (string fileName in resourcesToSave.resourcesToSave)
                {
                    var fileInfo = new FileInfo(inetum.unityUtils.Path.Combine(resourcesfullPath, fileName));

                    if (!alreadyAddedResources.Contains(fileInfo.FullName))
                    {
                        alreadyAddedResources.Add(fileInfo.FullName);

                        files.Add(fileInfo);
                    }
                }
            }

            return files;
        }

        #endregion

        #region Unity Methods

        private void Awake()
        {
            if (activated)
                resources.Add(this);
        }

        private void OnDestroy()
        {
            if (activated)
                resources.Remove(this);
        }

        #endregion

        #region Public Methods

        public void SetupResourcesToSave(List<string> lst)
        {
            resourcesToSave = new List<string>(lst);
        }

        public void Activate()
        {
            if (!activated)
            {
                activated = true;

                resources.Add(this);
            }
        }

        public void Deactivate()
        {
            if (activated)
            {
                activated = false;

                resources.Remove(this);
            }
        }

        #endregion
    }
}
