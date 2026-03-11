using Gfi.Utils.Json;
using System;
using System.Collections.Generic;

namespace Dreamtime.Modding
{
    /// <summary>
    /// Describes a Resources mod.
    /// </summary>
    [Serializable]
    public class ResourcesMod : Mod
    {
        public List<Resource> Resources;
    }

    [Serializable]
    public class Resource : JsonEntity
    {
        public string id;
        public BundleAssetPath resource;
    }
}