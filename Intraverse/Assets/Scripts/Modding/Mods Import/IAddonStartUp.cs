using Intraverse.Back.Component;
using Intraverse.GraphEditor.Controller;

namespace Intraverse.Addons
{
    public interface IAddonStartUp : IGraphUpdaterModule, IComponentProvider.IComponentConversionModule
    {
        /// <summary>
        /// Called when an addon is loaded
        /// </summary>
        void Start();

        /// <summary>
        /// Called when an addon is unloaded
        /// </summary>
        void Clean();
    }
}