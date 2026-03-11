using System.Collections.Generic;
using UnityEngine;

public class AssetExplorerResource : inetum.unityUtils.SingleBehaviour<AssetExplorerResource>
{
    [System.Serializable]
    public struct AssetExplorerIcon
    {
        public string name;
        public Texture2D icon;
    }

    public List<AssetExplorerIcon> icons;

    public static Texture2D FindIcon(string name)
    {
        AssetExplorerIcon asset = Instance.icons.Find(i => i.name == name);
        return asset.icon;
    }
}
