using System.Collections.Generic;
using umi3d.edk;
using umi3d.edk.collaboration;
using UnityEngine;

namespace Intraverse.Back.Modding.Utils
{
    public class AddonLibraryManager : MonoBehaviour
    {
        public List<AssetLibrary> globalLibraries;

        private static int instances = 0;

        private void Start()
        {
            foreach (AssetLibrary library in this.globalLibraries)
            {
                if (!UMI3DCollaborationEnvironment.Instance.globalLibraries.Contains(library))
                    UMI3DCollaborationEnvironment.Instance.globalLibraries.Add(library);
            }

            instances++;
        }

        private void OnDestroy()
        {
            instances--;

            if (instances == 0)
            {
                foreach (AssetLibrary library in this.globalLibraries)
                    UMI3DCollaborationEnvironment.Instance.globalLibraries.Remove(library);
            }
        }
    }
}