using Gfi.Utils.Json;
using System;
using System.Collections.Generic;

namespace Dreamtime.Modding
{
    [Serializable]
    public class ModDependency : JsonEntity
    {
        [AddonId]
        public string addonId = "";
        [ModId]
        public List<string> modId = new List<string>();
    }
}