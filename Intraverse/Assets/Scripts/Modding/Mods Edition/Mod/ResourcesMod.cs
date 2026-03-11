using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Object = UnityEngine.Object;
#if UNITY_EDITOR

namespace Dreamtime.Modding.Edition
{
    [Serializable]
    public class Resource
    {
        public string id;
        public Object resource;
    }

    [CreateAssetMenu(menuName = "Modding/Resources Mod")]
    public class ResourcesMod : Mod<Modding.ResourcesMod>
    {
        [Space(5)]
        public List<Resource> Resources;

        public override List<Object> GetModAssets()
        {
            List<Object> l = base.GetModAssets();
            l.AddRange(this.Resources.Select(r => r.resource));
            return l;
        }

        public override void FillTModInfo(Modding.ResourcesMod info)
        {
            base.FillTModInfo(info);
            info.Resources = this.Resources.Select(r => new Modding.Resource() { id = r.id, resource = BundleAssetPath.FromObject(r.resource) }).ToList();
        }

        public override void SetTModInfo(Modding.ResourcesMod info)
        {
            base.SetTModInfo(info);
            this.Resources = info.Resources.Select(r => new Resource() { id = r.id, resource = r.resource.ToObject() }).ToList();
        }

        public override Modding.ResourcesMod _GetTModInfo()
        {
            return new Modding.ResourcesMod();
        }
    }
}
#endif