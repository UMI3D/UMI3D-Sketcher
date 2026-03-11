using System.Collections.Generic;
using UnityEngine;

namespace Dreamtime.Modding.Edition
{

    public abstract class AssetMod<T> : Mod<T> where T : Modding.AbstractAssetMod
    {

        [Space(5)]
        [Header("Asset documentation")]
        public string assetLabel;
        [TextArea(15, 20)]
        public string assetDescription;
        public Texture2D icon;
        public Texture2D preview;
        public string assetPath;

        public override void FillTModInfo(T info)
        {
            base.FillTModInfo(info);
            info.assetLabel = assetLabel;
            info.assetDescription = assetDescription;
            info.assetPath = assetPath;
#if UNITY_EDITOR
            info.iconBundle = BundleAssetPath.FromObject(icon);
            info.previewBundlePath = BundleAssetPath.FromObject(preview);
#endif
        }

        public override List<Object> GetModAssets()
        {
            List<Object> l = base.GetModAssets();
            l.Add(icon);
            l.Add(preview);
            return l;
        }

        public override void SetTModInfo(T info)
        {
            base.SetTModInfo(info);
            assetLabel = info.assetLabel;
            assetDescription = info.assetDescription;
            assetPath = info.assetPath;
#if UNITY_EDITOR
            icon = info.iconBundle?.ToObject() as Texture2D;
            preview = info.previewBundlePath?.ToObject() as Texture2D;
#endif
        }
    }
}