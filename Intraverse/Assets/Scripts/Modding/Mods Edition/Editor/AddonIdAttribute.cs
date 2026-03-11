using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class AddonIdAttribute : PropertyAttribute
{
    public string[] options;

    public AddonIdAttribute()
    {
#if UNITY_EDITOR
        AddonManagerWindow.ComputeAddons();
        this.options = AddonManagerWindow.Addons.Select(a => a.Addon.addonId).ToArray();
#endif
    }
}
public class ModIdAttribute : PropertyAttribute
{
    public List<string> options;
    public bool inited;
    public ModIdAttribute()
    {
        this.inited = false;
    }
}