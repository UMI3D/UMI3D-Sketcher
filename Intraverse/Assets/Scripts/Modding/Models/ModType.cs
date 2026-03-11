namespace Dreamtime.Modding
{
    /// <summary>
    /// The different types of mods
    /// </summary>
    public enum ModType
    {

        /// <summary>
        /// Constant for a 3D asset in the Asset View.
        /// </summary>
        Asset,

        /// <summary>
        /// Constant for a Dreamtime component instance in the Asset View.
        /// </summary>
        AssetComponent,

        /// <summary>
        /// Constant for a generic Dreamtime component.
        /// </summary>
        Component,

        /// <summary>
        /// Constant for a connector providing assets for the Asset View.
        /// </summary>
        AssetConnector,

        /// <summary>
        /// Constant for a connector providing data.
        /// </summary>
        DataConnector,

        /// <summary>
        /// Constant for a PBRMaterial in the Asset View.
        /// </summary>
        Material
    }
}
