using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Dreamtime.Modding.Edition
{
    [CreateAssetMenu(menuName = "Modding/Addon")]
    [Serializable]
    public class Addon : ScriptableObject
    {
        private readonly Modding.Addon Info = new Modding.Addon();

        [inetum.unityUtils.ReadOnly]
        public string packageManagerVersion;
        public string addonId;
        public string addonVersion;
        public string addonName;
        [TextArea(15, 20)]
        public string addonDescription;
        public List<AddonDependency> dependencies;


        [Serializable]
        public class AddonDependency
        {
            [AddonId]
            public string addonId;
            public string addonMinVersion;
            public string addonMaxVersion;
        }

        [Serializable]
        public class Resource
        {
            public string ResourceId;
            public UnityEngine.Object ResourceObject;
        }



        [NonSerialized]
        public List<AssemblyDescription> assemblies = new List<AssemblyDescription>();

        [NonSerialized]
        public List<Mod> mods = new List<Mod>();

        [NonSerialized]
        public List<UnityEngine.Object> assets = new List<UnityEngine.Object>();

        [JsonIgnore]
        public string outputdirectory = "./Mods/MyMod";
        public string resourcesDirectory = "./data";

        [Space]
        public List<Resource> Resources;

        public virtual string Serialize()
        {
            OnValidate();
            return GetInfo().ToJson();
        }

        public virtual Modding.Addon GetInfo()
        {
            Info.packageManagerVersion = packageManagerVersion;
            Info.addonId = addonId;
            Info.addonVersion = addonVersion;
            Info.addonName = addonName;
            Info.addonDescription = addonDescription;
            Info.dependencies = dependencies.Select(
                d => new Modding.AddonDependency()
                {
                    addonId = d.addonId,
                    addonMaxVersion = d.addonMaxVersion,
                    addonMinVersion = d.addonMinVersion
                }).ToList();
            return Info;
        }

#if UNITY_EDITOR
        public virtual Modding.ResourcesMod GetResources()
        {
            var Info = new Modding.ResourcesMod
            {
                addonId = addonId,
                Id = addonId + ".resources",
                modId = addonId + ".resources",
                modName = "Resources",
                modDescription = "Non mod resources in this addon",
                Resources = Resources.Select(m => new Modding.Resource() { id = m.ResourceId, resource = BundleAssetPath.FromObject(m.ResourceObject) }).ToList()
            };
            return Info;
        }
#endif

        public List<UnityEngine.Object> GetModAssets()
        {
            return Resources.Select(r => r.ResourceObject).ToList();
        }

        public void OnValidate()
        {
            if (outputdirectory.StartsWith("./"))
            {
                //No problem
            }
            else if (outputdirectory.StartsWith("/"))
            {
                outputdirectory = "." + outputdirectory;
            }
            else
            {
                outputdirectory = "./" + outputdirectory;
            }

            if (resourcesDirectory.StartsWith("./"))
            {
                //No problem
            }
            else if (resourcesDirectory.StartsWith("/"))
            {
                resourcesDirectory = "." + resourcesDirectory;
            }
            else
            {
                resourcesDirectory = "./" + resourcesDirectory;
            }

            packageManagerVersion = PackageManagerVersion.version;
        }
    }
}