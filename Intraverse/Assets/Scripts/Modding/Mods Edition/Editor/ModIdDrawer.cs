#if UNITY_EDITOR
using Dreamtime.Modding;
using inetum.unityUtils.editor;
using System.Linq;
using UnityEditor;
using UnityEngine;

[CustomPropertyDrawer(typeof(ModIdAttribute))]
public class ModIdDrawer : PropertyDrawer
{
    public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
    {
        var cseAttribute = this.attribute as ModIdAttribute;
        if (!cseAttribute.inited)
        {
            var parent = property.GetParent() as ModDependency;
            AddonManagerWindow.ComputeAddons();
            AddonManagerWindow.AddonInfo addon = AddonManagerWindow.Addons.FirstOrDefault(a => a.Addon.addonId == parent.addonId);

            addon.Refresh();
            cseAttribute.options = addon.Mods.Select(a => a.modId).ToList();
            cseAttribute.inited = true;
        }

        int index = 0;
        string value = property.stringValue;
        if (value != null)
        {
            index = cseAttribute.options.IndexOf(value);
            if (index == -1)
            {
                index = 0;
                cseAttribute.options.Insert(0, value);
            }
        }

        if (cseAttribute.options.Count > 0)
            index = EditorGUI.Popup(position, label, index, cseAttribute.options.Select(o => new GUIContent(o)).ToArray(), EditorStyles.popup);

        if (index >= cseAttribute.options.Count || index < 0)
            property.stringValue = null;
        else
            property.stringValue = cseAttribute.options[index];
    }
}
#endif