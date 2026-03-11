using System;

namespace DigitalTwinMaker.Scene
{
    /// <summary>
    /// Use to set the path of components or twin asset in Sketcher explorer.
    /// </summary>
    public class AssetPathAttribute : Attribute
    {
        /// <summary>
        /// Path of the component in the explorer
        /// </summary>
        private string path;

        public AssetPathAttribute(string path)
        {
            this.path = path;
        }

        public virtual string Path
        {
            get => this.path;

            set => this.path = value;
        }
    }
}