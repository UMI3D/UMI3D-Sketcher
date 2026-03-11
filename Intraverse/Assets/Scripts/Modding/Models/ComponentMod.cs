using Newtonsoft.Json;
using System;
using UnityEngine;

namespace Dreamtime.Modding
{
    /// <summary>
    /// Describes a Component mod.
    /// The name of an inherited C# class of AbstractComponent should be the same as the modId.
    /// </summary>
    [Serializable]
    public class ComponentMod : Mod
    {
        [Space(5)]
        [Header("Mod documentation")]

        /// <summary>
        /// The path of the default icon's bundle.for any AssetComponent based on the component.
        /// Used for any AssetComponent using the Component without defining its own icon.
        /// </summary>
        [JsonRequired]
        public BundleAssetPath iconBundle;


        /// <summary>
        /// The name of an inherited C# class of AbstractModifierInspector
        /// </summary>
        [JsonRequired]
        public string InspectorClass;

        /// <summary>
        /// The path of the containning asset bundle for the inspector (UXML UI).
        /// </summary>
        [JsonRequired]
        public BundleAssetPath inspectorBundle;
    }
}
