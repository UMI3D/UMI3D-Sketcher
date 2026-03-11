using Newtonsoft.Json;
using System;
using UnityEngine;

namespace Dreamtime.Modding
{
    /// <summary>
    /// Describes an AssetComponent mod.
    /// </summary>
    [Serializable]
    public class AssetComponentMod : AbstractAssetMod
    {
        [Space(5)]
        [Header("Component documentation")]
        /// <summary>
        /// The unique identifier of the associated AbstractComponent 
        /// </summary>
        [JsonRequired]
        public string configuredComponent;

        /// <summary>
        /// The unique identifier of the associated AbstractComponent 
        /// </summary>
        [JsonRequired]
        public string componentReadOnly;

        /// <summary>
        /// The unique identifier of the associated AbstractComponent 
        /// </summary>
        public object componentMemory;
    }
}
