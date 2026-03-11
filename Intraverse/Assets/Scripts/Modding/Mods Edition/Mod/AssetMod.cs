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
            info.assetLabel = this.assetLabel;
            info.assetDescription = this.assetDescription;
            info.assetPath = this.assetPath;
#if UNITY_EDITOR
            info.iconBundle = BundleAssetPath.FromObject(this.icon);
            info.previewBundlePath = BundleAssetPath.FromObject(this.preview);
#endif
        }

        public override List<Object> GetModAssets()
        {
            List<Object> l = base.GetModAssets();
            l.Add(this.icon);
            l.Add(this.preview);
            return l;
        }

        public override void SetTModInfo(T info)
        {
            base.SetTModInfo(info);
            this.assetLabel = info.assetLabel;
            this.assetDescription = info.assetDescription;
            this.assetPath = info.assetPath;
#if UNITY_EDITOR
            this.icon = info.iconBundle?.ToObject() as Texture2D;
            this.preview = info.previewBundlePath?.ToObject() as Texture2D;
#endif
        }
    }
}