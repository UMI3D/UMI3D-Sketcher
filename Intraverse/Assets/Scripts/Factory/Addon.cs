using Gfi.Utils.Json;
using System;
using System.Collections.Generic;

namespace DigitalTwinMaker.Factory
{
    public class Addon : JsonEntity
    {
        public string name;
        public List<Version> versions;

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
                connector = addonConnector;
            }

            public AddonMemory(Dreamtime.Modding.Addon addondescritpion, string path, long size)
            {
                version = new Version() { version = addondescritpion.addonVersion, description = addondescritpion.addonDescription, size = size };
                addon = new Addon() { name = addondescritpion.addonName, versions = new List<Version>() { version } };
                local = true;
                localPath = path;
            }

            public bool Equals(AddonMemory other)
            {
                if (System.Object.ReferenceEquals(other, null)) return false;
                if (System.Object.ReferenceEquals(this, other)) return true;

                return addon?.name == other?.addon?.name && version?.version == other?.version?.version;
            }
            public override int GetHashCode()
            {
                int hashProductName = addon?.name?.GetHashCode() ?? 0;
                int hashProductVersion = version?.version?.GetHashCode() ?? 0;

                return hashProductName ^ hashProductVersion;
            }

        }
    }
}