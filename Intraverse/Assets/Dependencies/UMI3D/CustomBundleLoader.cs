using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

public class CustomBundleLoader : umi3d.cdk.BundleDtoLoader
{
    public override async Task<object> ObjectFromCache(object o, string pathIfObjectInBundle)
    {
        if (pathIfObjectInBundle != null && pathIfObjectInBundle != "")
        {

            if (Array.Exists(((AssetBundle)o).GetAllAssetNames(), element => { return element == pathIfObjectInBundle; }))
                return ((AssetBundle)o).LoadAsset(pathIfObjectInBundle);
            else if (Array.Exists(((AssetBundle)o).GetAllScenePaths(), element => { return element == pathIfObjectInBundle; }))
                return (pathIfObjectInBundle);
            else
            {
                Debug.LogWarning("Scene path not found : " + pathIfObjectInBundle);
                return (o);
            }
        }
        else
            return (o);
    }
}
