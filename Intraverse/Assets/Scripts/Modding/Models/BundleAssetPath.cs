using Gfi.Utils.Json;

namespace Dreamtime.Modding
{
    [System.Serializable]
    public class BundleAssetPath : JsonEntity
    {
        public string bundlePath;
        /// <summary>
        /// 
        /// </summary>
        public string assetName;
        public string assetExtension;

        public string ToPath()
        {
            return $"{bundlePath}\\{assetName}{assetExtension}";
        }

#if UNITY_EDITOR
        public UnityEngine.Object ToObject()
        {
            UnityEngine.Object obj;
            if ((assetName == null || assetName == ""))
            {
                obj = null;
                bundlePath = null;
                assetName = null;
            }
            else
            {

                obj = UnityEditor.AssetDatabase.LoadMainAssetAtPath(ToPath());
                if (obj == null)
                {
                    bundlePath = null;
                    assetName = null;
                }

            }
            return obj;
        }

        public static BundleAssetPath FromObject(UnityEngine.Object uObject)
        {
            var bundleAsset = new BundleAssetPath();
            if (uObject == null)
            {
                bundleAsset.bundlePath = null;
                bundleAsset.assetName = null;
            }
            else
            {
                string fullPath = UnityEditor.AssetDatabase.GetAssetPath(uObject);
                string assetDir = System.IO.Path.GetDirectoryName(fullPath);
                bundleAsset.bundlePath = assetDir;
                bundleAsset.assetName = System.IO.Path.GetFileNameWithoutExtension(fullPath);
                bundleAsset.assetExtension = System.IO.Path.GetExtension(fullPath);
            }
            return bundleAsset;
        }
#endif

    }
}