using System;
using System.Collections.Generic;
using UnityEngine;

namespace Dreamtime.Modding
{

    /// <summary>
    /// The generic class any mod should extends
    /// </summary>
    [Serializable]
    public class Mod : Serializable
    {
        /// <summary>
        /// Unique identifier of the containing Addon.
        /// </summary>
        [HideInInspector]
        public string addonId;

        [Header("Mod identification")]
        /// <summary>
        /// Unique identifier for this mod.
        /// </summary>
        public string modId;

        [Space(5)]
        [Header("Mod documentation")]
        /// <summary>
        /// The technical name of the mod.
        /// </summary>
        public string modName;

        /// <summary>
        /// The technical description  of the mod.
        /// </summary>
        [TextArea(15, 20)]
        public string modDescription;
        /// <summary>
        /// The list of dependencies with other mods
        /// Key: "addonId" value for the required mod.
        /// Value: "modId" value for the required mod.
        /// </summary>
        public List<ModDependency> modDependencies;
    }
}
