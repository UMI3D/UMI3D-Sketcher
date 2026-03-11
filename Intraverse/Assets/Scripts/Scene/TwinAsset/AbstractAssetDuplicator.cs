using DigitalTwinMaker.Scene;
using DigitalTwinMaker.UI;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

public class AbstractAssetDuplicator
{
    public static async Task<AbstractAsset> DuplicateAsset(AbstractAsset original, AssetGraphPanel parent, int siblingIndex)
    {
        if (original is GenericProduct originalGenProduct)
        {
            AbstractAsset res = await AbstractAssetLoader.LoadProductAsync(originalGenProduct.productInformation, original.transform.localPosition, parent, siblingIndex, null, null, originalGenProduct);
            return res;
        }        
        else if (original is TwinAsset originalTwinAsset)
        {
            AbstractAsset res = await AbstractAssetLoader.LoadAssetAsync(originalTwinAsset.assetInformation, original.transform.localPosition, parent, siblingIndex, null, null, originalTwinAsset);
            return res;
        }
        else if (original is GenericPart originalGenPart)
        {
            //Duplication on generic parts should only be called recursively from duplicating a generic product. In which case, we simply skip them.
        }
        else
        {
            Debug.LogError("AbstractAsset is neither a TwinAsset, a GenericProduct, or a GenericPart. \nThis case didn't exist when this method was last updated.");
        }
        return null;
    }


    public static async Task<List<AbstractAsset>> DuplicateAssetsAsync(List<AssetGraphPanel> assetsToDuplicate, AssetGraphPanel overrideParent = null, int siblingIndex = -1)
    {
        List<AbstractAsset> newAssets = new List<AbstractAsset>();
        for (int i = 0; i < assetsToDuplicate.Count; i++)
        {
            AssetGraphPanel assetToDuplicate = assetsToDuplicate[i];
            AbstractAsset newAsset = await DuplicateAsset(assetToDuplicate.GetData(), overrideParent ?? assetToDuplicate.GetParent(), siblingIndex);
            

            if (newAsset != null)
            {
                newAssets.Add(newAsset);
            }

            List<AssetGraphPanel> childrenAssets = assetToDuplicate.GetChildren();
            if (childrenAssets.Count > 0)
            {
                AssetGraphPanel newOverrideParent = null;
                int newSiblingIndex = -1;
                if (newAsset != null)
                {
                    newOverrideParent = UIManager.Instance.inspectorPanel.FindPanel(newAsset.id);
                }
                else
                {
                    if (overrideParent != null)
                    {
                        newSiblingIndex = assetToDuplicate.GetPositionInParentList();
                        newOverrideParent = overrideParent.GetChildren()[newSiblingIndex];
                    }
                    else
                    {
                        //newAsset is null if it is a GenericPart, which means this is a recursive call, and there necessarily is an overrideParent
                        //EXCEPT if the user uses the shortcut for duplication with at least a GenericPart selected.
                        Debug.LogError("This should not be possible");
                    }
                }
                await DuplicateAssetsAsync(childrenAssets, newOverrideParent, newSiblingIndex);
            }
        }

        return newAssets;
    }
}
