using Newtonsoft.Json;
using System;
using UnityEngine;

namespace Dreamtime.Modding
{
    /// <summary>
    /// The generic class any mod should extends
    /// </summary>
    [Serializable]
    public abstract class AbstractAssetMod : Mod
    {
        [Space(5)]
        [Header("Asset documentation")]
        /// <summary>
        /// The label of the asset in the Asset View.
        /// </summary>
        [JsonRequired]
        public string assetLabel;

        /// <summary>
        /// The description of the asset in the Asset View.
        /// </summary>
        [TextArea(15, 20)]
        public string assetDescription;

        /// <summary>
        /// The path of the icon's bundle.
        /// The icon should be a 128x128 image.
        /// </summary>
        public BundleAssetPath iconBundle;

        /// <summary>
        /// The path of the preview's bundle.
        /// /// The preview should be a 256x256 image.
        /// </summary>
        public BundleAssetPath previewBundlePath;

        /// <summary>
        /// The path of the asset in the Asset View.
        /// ex: [Asset/]  "/Learning/Manipulation"
        /// </summary>
        [JsonRequired]
        public string assetPath;
    }
}
