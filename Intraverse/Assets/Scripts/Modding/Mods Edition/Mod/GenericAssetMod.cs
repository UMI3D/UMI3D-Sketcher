using System.Collections.Generic;
using UnityEngine;

namespace Dreamtime.Modding.Edition
{
    [CreateAssetMenu(menuName = "Modding/Generic Asset Mod")]
    public class GenericAssetMod : AssetMod<Modding.GenericAssetMod>
    {

        public GameObject prefab;

        public override List<Object> GetModAssets()
        {
            List<Object> l = base.GetModAssets();
            l.Add(this.prefab);
            return l;
        }

        public override void FillTModInfo(Modding.GenericAssetMod info)
        {
            base.FillTModInfo(info);
#if UNITY_EDITOR
            info.bundle = BundleAssetPath.FromObject(this.prefab);
#endif
            info.isAssembly = this.prefab.GetComponent<DigitalTwinMaker.AbstractHierarchicalAssetPrefab>() != null;
        }

        public override void SetTModInfo(Modding.GenericAssetMod info)
        {
            base.SetTModInfo(info);
#if UNITY_EDITOR
            this.prefab = info.bundle?.ToObject() as GameObject;
#endif
        }

        public override Modding.GenericAssetMod _GetTModInfo()
        {
            return new Modding.GenericAssetMod();
        }
    }
}