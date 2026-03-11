using DigitalTwinMaker.Connector;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace DigitalTwinMaker.Scene
{
    public class GenericProduct : TwinAsset
    {
        public ProductInformation productInformation;

        public HashSet<GenericPart> parts = new HashSet<GenericPart>();

        public override void CopyValuesFrom(AbstractAsset original)
        {
            base.CopyValuesFrom(original);

            if (original is GenericProduct originalProduct)
            {
                foreach(GenericPart part in this.parts)
                {
                    GenericPart partToCopy = originalProduct.parts.FirstOrDefault(x => x.Name == part.Name);
                    if (partToCopy != null)
                    {
                        part.CopyValuesFrom(partToCopy);
                    }
                    else
                    {
                        Debug.LogError("Original and copy do not have similar parts. This should not happen.");
                    }
                }
            }
            else
            {
                Debug.LogError("Trying to copy an asset that is not a genericProduct into a GenericProduct.");
            }
        }
    }
}