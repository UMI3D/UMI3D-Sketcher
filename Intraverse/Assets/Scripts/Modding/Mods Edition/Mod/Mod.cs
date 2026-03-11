using UnityEngine;
using System;
using System.Collections.Generic;
using System.Linq;
#if UNITY_EDITOR
using UnityEditor;
#endif

namespace Dreamtime.Modding.Edition
{
    public abstract class Mod : ScriptableObject
    {
        public Addon addon;

        public string Id => GetModInfo().modId;

        public string Serialize()
        {
            return GetModInfo().ToJson();
        }

        public virtual List<UnityEngine.Object> GetModAssets()
        {
            return new List<UnityEngine.Object>();
        }

        public abstract Modding.Mod GetModInfo();

        public abstract bool SetModInfo(Modding.Mod info);
    }

    [Serializable]
    public abstract class Mod<T> : Mod where T : Modding.Mod
    {
        public string id;

        [Space(5)]
        [Header("Mod documentation")]
        public string Name;
        [TextArea(15, 20)]
        public string description;
        public List<ModDependency> dependencies;

        public abstract T _GetTModInfo();
        public virtual void FillTModInfo(T info)
        {
            info.addonId = this.addon.addonId;
            info.modName = this.Name;
            info.modId = this.id;
            info.modDescription = this.description;
            info.modDependencies = this.dependencies;
        }

        public T GetTModInfo()
        {
            T info = _GetTModInfo();
            FillTModInfo(info);
            return info;
        }
        public virtual void SetTModInfo(T info)
        {
#if UNITY_EDITOR
            this.addon = AssetDatabase.FindAssets($"t:{typeof(Addon)}")
                .Select(guid => AssetDatabase.GUIDToAssetPath(guid))
                .Select(path => AssetDatabase.LoadAssetAtPath<Addon>(path))
                .FirstOrDefault(addon => addon.addonId == info.Id);
            this.id = info.modId;
            this.Name = info.modName;
            this.description = info.modDescription;
            this.dependencies = info.modDependencies;
#endif
        }

        public override Modding.Mod GetModInfo()
        {
            return GetTModInfo();
        }

        public override bool SetModInfo(Modding.Mod info)
        {
            if (info is T TInfo)
                SetTModInfo(TInfo);
            else
                return false;
            return true;
        }
    }
}
