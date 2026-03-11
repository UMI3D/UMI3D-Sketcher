using System.Collections.Generic;
using UnityEngine;
using System.Linq;
#if UNITY_EDITOR
using UnityEditor;

namespace Dreamtime.Modding.Edition
{
    [CreateAssetMenu(menuName = "Modding/Component Mod")]
    public class ComponentMod : Mod<Modding.ComponentMod>
    {
        [Space(5)]
        [Header("Mod documentation")]
        public Texture2D icon;
        public UnityEditor.MonoScript ComponentClass;
        public UnityEditor.MonoScript inspectorClass;
        public UnityEngine.UIElements.VisualTreeAsset inspector;

        public override List<Object> GetModAssets()
        {
            List<Object> l = base.GetModAssets();
            l.Add(this.icon);
            l.Add(this.inspector);
            return l;
        }

        public override void FillTModInfo(Modding.ComponentMod info)
        {
            base.FillTModInfo(info);
            info.iconBundle = BundleAssetPath.FromObject(this.icon);
            info.InspectorClass = this.inspectorClass?.GetClass().FullName ?? string.Empty;
            info.inspectorBundle = BundleAssetPath.FromObject(this.inspector);
        }

        public override void SetTModInfo(Modding.ComponentMod info)
        {
            base.SetTModInfo(info);
            this.icon = info.iconBundle?.ToObject() as Texture2D;
            this.inspectorClass = AssetDatabase.FindAssets($"t:{typeof(MonoScript)}")
                .Select(guid => AssetDatabase.GUIDToAssetPath(guid))
                .Select(path => AssetDatabase.LoadAssetAtPath<MonoScript>(path))
                .FirstOrDefault(mono => mono.GetClass().FullName == info.InspectorClass);
            this.inspector = info.inspectorBundle?.ToObject() as UnityEngine.UIElements.VisualTreeAsset;
        }

        public override Modding.ComponentMod _GetTModInfo()
        {
            return new Modding.ComponentMod();
        }
    }
}
#endif