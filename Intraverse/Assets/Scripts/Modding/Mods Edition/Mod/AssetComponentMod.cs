using UnityEngine;
using System.Linq;
#if UNITY_EDITOR
using UnityEditor;

namespace Dreamtime.Modding.Edition
{
    [CreateAssetMenu(menuName = "Modding/Asset Component Mod")]
    public class AssetComponentMod : AssetMod<Modding.AssetComponentMod>
    {

        [Space(5)]
        [Header("Component documentation")]
        public ComponentMod baseComponent;
        public string componentReadOnly;
        public object componentMemory;

        public override void FillTModInfo(Modding.AssetComponentMod info)
        {
            base.FillTModInfo(info);
            info.configuredComponent = baseComponent.id;
            info.componentMemory = componentMemory;
            info.componentReadOnly = componentReadOnly;
        }

        public override void SetTModInfo(Modding.AssetComponentMod info)
        {
            base.SetTModInfo(info);
            componentMemory = info.componentMemory;
            componentReadOnly = info.componentReadOnly;
            baseComponent = AssetDatabase.FindAssets($"t:{typeof(ComponentMod)}")
                .Select(guid => AssetDatabase.GUIDToAssetPath(guid))
                .Select(path => AssetDatabase.LoadAssetAtPath<ComponentMod>(path))
                .FirstOrDefault(mod => mod.id == info.configuredComponent);
        }

        //[SerializeField]
        //Modding.AssetComponentMod _info;
        //public override Modding.AssetComponentMod info => _info;
        public override Modding.AssetComponentMod _GetTModInfo()
        {
            return new Modding.AssetComponentMod();
        }
    }
}
#endif