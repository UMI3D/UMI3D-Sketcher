using DigitalTwinMaker.Scene;
using System;
using umi3d.edk;
using static Intraverse.GraphEditor.Common.GraphObjectConverter;

namespace Intraverse.GraphEditor.Implementation
{
    public class UMI3DNodeObjectConverter : GraphObjectConverterModule
    {
        public override bool CanHandle(Type from, Type to)
        {
            if (!typeof(UMI3DNode).IsAssignableFrom(to)) return false;

            return typeof(AbstractAsset).IsAssignableFrom(from);
        }

        public override object TryConvert(object value)
        {
            if (value is AbstractAsset asset)
                return asset.object3D;

            return null;
        }
    }
}