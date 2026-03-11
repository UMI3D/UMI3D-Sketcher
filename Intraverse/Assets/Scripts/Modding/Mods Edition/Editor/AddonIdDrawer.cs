#if UNITY_EDITOR
using System;
using System.Linq;
using UnityEditor;
using UnityEngine;

[CustomPropertyDrawer(typeof(AddonIdAttribute))]
public class AddonIdDrawer : PropertyDrawer
{
    public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
    {
        var cseAttribute = this.attribute as AddonIdAttribute;

        int index = 0;

        string value = property.stringValue;
        if (value != null)
        {
            index = Array.IndexOf(cseAttribute.options, value);
            if (index == -1)
            {
                index = 0;
            }
        }

        index = EditorGUI.Popup(position, label, index, cseAttribute.options.Select(o => new GUIContent(o)).ToArray(), EditorStyles.popup);
        if (index >= cseAttribute.options.Length)
            property.stringValue = null;
        else
            property.stringValue = cseAttribute.options[index];
    }
}
#endif