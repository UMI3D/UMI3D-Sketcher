using Gfi.Utils.Json;
using System;
using System.Collections.Generic;

namespace DigitalTwinMaker.Factory
{
    public class Addon : JsonEntity
    {
        public string name = string.Empty;
        public string addonId = string.Empty;
        public List<Version> versions = new();

        public class Version
        {
            public string version;
            public long size = 0;
            public string description = "";
            public string creationDate;
        }

        public Addon()
        {

        }

        public Addon(string name, string addonId, IEnumerable<Version> versions)
        {
            this.name = name;
            this.addonId = addonId;
            this.versions = new(versions);
        }

        public class AddonMemory : IEquatable<AddonMemory>
        {
            public Addon addon;
            public Version version;
            public Dreamtime.Modding.Import.Addon connector;
            public bool local;
            public bool locked;
            public bool selected;
            public bool alreadyInScene;
            public string localPath;

            public AddonMemory()
            {
            }

            public AddonMemory(Dreamtime.Modding.Import.Addon addonConnector) : this(addonConnector.addonInfo, addonConnector.localPath, addonConnector.size)
            {
                this.connector = addonConnector;
            }

            public AddonMemory(Dreamtime.Modding.Addon addonDescription, string path, long size)
            {
                this.version = new Version() { version = addonDescription.addonVersion, description = addonDescription.addonDescription, size = size };
                this.addon = new Addon(addonDescription.addonName, addonDescription.addonId, new List<Version>() { this.version });
                this.local = true;
                this.localPath = path;
            }

            public bool Equals(AddonMemory other)
            {
                if (other is null) return false;
                if (System.Object.ReferenceEquals(this, other)) return true;

                return this.addon?.name == other?.addon?.name && this.version?.version == other?.version?.version;
            }
            public override int GetHashCode()
            {
                int hashProductName = this.addon?.name?.GetHashCode() ?? 0;
                int hashProductVersion = this.version?.version?.GetHashCode() ?? 0;

                return hashProductName ^ hashProductVersion;
            }
        }
    }
}