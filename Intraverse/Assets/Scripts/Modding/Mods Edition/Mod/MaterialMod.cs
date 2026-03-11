using System.Collections.Generic;
using umi3d.edk;
using UnityEngine;

namespace Dreamtime.Modding.Edition
{
    [CreateAssetMenu(menuName = "Modding/Material Mod")]
    public class MaterialMod : AssetMod<Modding.MaterialMod>
    {
        public MaterialSO material;

        public override List<Object> GetModAssets()
        {
            List<Object> l = base.GetModAssets();
            l.Add(material);
            return l;
        }

        public override void FillTModInfo(Modding.MaterialMod info)
        {
            base.FillTModInfo(info);
#if UNITY_EDITOR
            info.bundle = BundleAssetPath.FromObject(material);
#endif
        }

        public override void SetTModInfo(Modding.MaterialMod info)
        {
            base.SetTModInfo(info);
#if UNITY_EDITOR
            material = info.bundle?.ToObject() as MaterialSO;
#endif
        }

        public override Modding.MaterialMod _GetTModInfo()
        {
            return new Modding.MaterialMod();
        }
    }
}