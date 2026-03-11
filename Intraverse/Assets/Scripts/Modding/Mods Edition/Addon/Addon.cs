using inetum.unityUtils;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using umi3d;
using UnityEngine;

namespace Dreamtime.Modding.Edition
{
    [CreateAssetMenu(menuName = "Modding/Addon")]
    [Serializable]
    public class Addon : ScriptableObject
    {
        private readonly Modding.Addon Info = new();

        [inetum.unityUtils.ReadOnly]
        public string packageManagerVersion;
        public string addonId;
        public string addonVersion;
        public string addonName;
        [TextArea(15, 20)]
        public string addonDescription;
        [SerializeField, ReadOnly, TextArea(2, 2)]
        public string additionalDescription;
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
        public List<AssemblyDescription> assemblies = new();

        [NonSerialized]
        public List<Mod> mods = new();

        [NonSerialized]
        public List<string> genericComponents = new();

        [NonSerialized]
        public List<UnityEngine.Object> assets = new();

        [JsonIgnore]
        public string outputdirectory = "./Mods/MyMod";
        public string resourcesDirectory = "./data";

        [Space]
        public List<Resource> Resources = new();

        public virtual string Serialize()
        {
            OnValidate();
            return GetInfo().ToJson();
        }

        public virtual Modding.Addon GetInfo()
        {
            this.Info.packageManagerVersion = this.packageManagerVersion;
            this.Info.addonId = this.addonId;
            this.Info.addonVersion = this.addonVersion;
            this.Info.addonName = this.addonName;
            this.Info.addonDescription = this.addonDescription;
            string version = $"\nCompatible with Intraverse SDK {Intraverse.Common.SketcherVersion.VERSION}.\n"
                + $"Compatible with UMI3D SDK {UMI3DVersion.version}.";
            this.Info.addonDescription += version;

            this.Info.dependencies = this.dependencies.Select(
                d => new Modding.AddonDependency()
                {
                    addonId = d.addonId,
                    addonMaxVersion = d.addonMaxVersion,
                    addonMinVersion = d.addonMinVersion
                }).ToList();
            return this.Info;
        }

#if UNITY_EDITOR
        public virtual Modding.ResourcesMod GetResources()
        {
            var Info = new Modding.ResourcesMod
            {
                addonId = this.addonId,
                Id = this.addonId + ".resources",
                modId = this.addonId + ".resources",
                modName = "Resources",
                modDescription = "Non mod resources in this addon",
                Resources = this.Resources.Select(m => new Modding.Resource() { id = m.ResourceId, resource = BundleAssetPath.FromObject(m.ResourceObject) }).ToList()
            };
            return Info;
        }
#endif

        public List<UnityEngine.Object> GetModAssets()
        {
            return this.Resources.Select(r => r.ResourceObject).ToList();
        }

        public void OnValidate()
        {
            string version = $"Compatible with Intraverse SDK {Intraverse.Common.SketcherVersion.VERSION}.\n"
                + $"Compatible with UMI3D SDK {UMI3DVersion.version}.";

            this.additionalDescription = version;

            if (this.outputdirectory.StartsWith("./"))
            {
                //No problem
            }
            else if (this.outputdirectory.StartsWith("/"))
            {
                this.outputdirectory = "." + this.outputdirectory;
            }
            else
            {
                this.outputdirectory = "./" + this.outputdirectory;
            }

            if (this.resourcesDirectory.StartsWith("./"))
            {
                //No problem
            }
            else if (this.resourcesDirectory.StartsWith("/"))
            {
                this.resourcesDirectory = "." + this.resourcesDirectory;
            }
            else
            {
                this.resourcesDirectory = "./" + this.resourcesDirectory;
            }

            this.packageManagerVersion = PackageManagerVersion.version;
        }
    }
}