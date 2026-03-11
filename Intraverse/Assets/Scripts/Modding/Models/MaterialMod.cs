using Newtonsoft.Json;
using System;

namespace Dreamtime.Modding
{
    /// <summary>
    /// Describes a Material mod.
    /// </summary>
    [Serializable]
    public class MaterialMod : AbstractAssetMod
    {

        /// <summary>
        /// The path of the containning asset bundle.
        /// </summary>
        [JsonRequired]
        public BundleAssetPath bundle;

    }
}
