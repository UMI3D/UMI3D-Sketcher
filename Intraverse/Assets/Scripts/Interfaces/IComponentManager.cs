using DigitalTwinMaker.Scene;
using Intraverse.Back.Component;

namespace DigitalTwinMaker
{
    public interface IComponentManager
    {
        AbstractComponent GetDTMComponent(string typeName);

        void AddComponentConversionModule(IComponentProvider.IComponentConversionModule module);

        void RemoveComponentConversionModule(IComponentProvider.IComponentConversionModule module);
    }
}

