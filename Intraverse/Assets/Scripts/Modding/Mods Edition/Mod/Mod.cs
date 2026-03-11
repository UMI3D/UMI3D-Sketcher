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
            info.addonId = addon.addonId;
            info.modName = Name;
            info.modId = id;
            info.modDescription = description;
            info.modDependencies = dependencies;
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
            addon = AssetDatabase.FindAssets($"t:{typeof(Addon)}")
                .Select(guid => AssetDatabase.GUIDToAssetPath(guid))
                .Select(path => AssetDatabase.LoadAssetAtPath<Addon>(path))
                .FirstOrDefault(addon => addon.addonId == info.Id);
            id = info.modId;
            Name = info.modName;
            description = info.modDescription;
            dependencies = info.modDependencies;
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
