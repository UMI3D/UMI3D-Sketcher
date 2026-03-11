using DigitalTwinMaker.Scene;
using System;
using System.Collections.Generic;

namespace Intraverse.Back.Component
{

    public interface IComponentProvider
    {
        public interface IComponentConversionModule
        {

            /// <summary>
            /// Notifies the Sketcher that a component type has changed to help it load a save.
            /// </summary>
            /// <returns></returns>
            // Returns a collection of (oldComponentType, newComponentType)
            IReadOnlyDictionary<string, Type> ConvertComponentTypes();
        }

        AbstractComponent GetComponentFromTypeName(string typeName);

        void AddConversionModule(IComponentConversionModule module);

        void RemoveConversionModule(IComponentConversionModule module);

        void Clear();
    }
}

