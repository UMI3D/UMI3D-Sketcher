using Newtonsoft.Json;
using System;

namespace Dreamtime.Modding
{
    /// <summary>
    /// Describes an Asset mod.
    /// It could be loaded as a single 3D asset or as an assembly depending on "isAssembly" value.
    /// </summary>
    [Serializable]
    public class GenericAssetMod : AbstractAssetMod
    {

        /// <summary>
        /// The path of the containning asset bundle.
        /// </summary>
        [JsonRequired]
        public BundleAssetPath bundle;

        /// <summary>
        /// Tells if the asset should be imported with sub objects
        /// </summary>
        public bool isAssembly = false;

        ///// <summary>
        ///// Tells if the asset contains pre-instanciated Asset Components.
        ///// required components must be provided in the mod's dependencies.
        ///// If some components comes from other addons they must be part of the containing addon dependencies.
        ///// </summary>
        //public bool detectComponents = false;
    }
}
