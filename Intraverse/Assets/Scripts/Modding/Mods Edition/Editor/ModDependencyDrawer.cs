//#if UNITY_EDITOR

//using UnityEditor;
//using UnityEditor.UIElements;
//using UnityEngine;
//using UnityEngine.UIElements;
//using Dreamtime.Modding;

//[CustomPropertyDrawer(typeof(Dreamtime.Modding.ModDependency))]
//public class ModDependencyDrawer : PropertyDrawer
//{
//    public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
//    {
//        Mod targetMod =  as Mod;
//        Debug.Log($"yo");
//        ////Find the number of fields and the space it will take (including the number of items in the list)
//        //ModDependency dep = fieldInfo.GetValue(property.serializedObject.targetObject) as ModDependency;
//        //int count = /*property.FindPropertyRelative("modId").isExpanded ?*/ dep.modId.Count /*: 0*/;
//        //int spaceBetweenLines = 2;

//        //return (EditorGUIUtility.singleLineHeight + spaceBetweenLines) * (count + 2);
//        var obj = property.serializedObject.targetObject;
//        Debug.Log($"yo0 {obj} {fieldInfo?.Name}");
//        ModDependency thisCasualityClass = fieldInfo.GetValue(obj) as ModDependency;
//        Debug.Log($"yoa {thisCasualityClass}");
//        int numberOfEventsListRaw = thisCasualityClass?.modId?.Count ?? 0;
//        Debug.Log($"yob");
//        int spaceBetweenLines = 2;
//        Debug.Log($"yoc");
//        float ret = (EditorGUIUtility.singleLineHeight + spaceBetweenLines) * (4 + numberOfEventsListRaw + 1);
//        Debug.Log($"yod");
//        return ret;
//    }



//    public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
//    {
//        Debug.Log($"draw");
//        //    Dreamtime.Modding.ModDependency dep = fieldInfo.GetValue(property.serializedObject.targetObject) as Dreamtime.Modding.ModDependency;
//        //    int count = dep.modId.Count;

//        //    EditorGUI.BeginProperty(position, label, property);
//        //    var newPosition = EditorGUI.PrefixLabel(position, GUIUtility.GetControlID(FocusType.Passive), new GUIContent("Addon ID"));
//        //    var indent = EditorGUI.indentLevel;
//        //    EditorGUI.indentLevel = 0;
//        //    var AddonRect = new Rect(newPosition.x, newPosition.y, position.width - newPosition.width, newPosition.height);
//        //    var modRec = new Rect(newPosition.x + 35, newPosition.y + EditorGUIUtility.singleLineHeight, AddonRect.width - 35, newPosition.height);

//        //    EditorGUI.PropertyField(AddonRect, property.FindPropertyRelative("addonId"), GUIContent.none);
//        //    EditorGUI.PropertyField(modRec, property.FindPropertyRelative("modId"), GUIContent.none);

//        //    EditorGUI.indentLevel = indent;
//        //    EditorGUI.EndProperty();


//        //Find the number of fields and the space it will take (including the number of items in the list)
//        ModDependency thisCasualityClass = fieldInfo.GetValue(property.serializedObject.targetObject) as ModDependency;
//        int numberOfEventsListRaw = thisCasualityClass?.modId?.Count ?? 0;

//        EditorGUI.BeginProperty(position, label, property);

//        EditorGUI.LabelField(position, label);

//        //Set the position of the different fields
//        float eventListYPosition = position.y + 18;
//        var eventsListRect = new Rect(position.x, position.y + 18, position.width, 16);
//        float conditionYPosition = eventListYPosition + 18 + (numberOfEventsListRaw + 1) * 18;
//        var conditionRect = new Rect(position.x, conditionYPosition, position.width, 16);
//        float responseYPosition = conditionYPosition + 18;
//        var responseRect = new Rect(position.x, responseYPosition, position.width, 16);

//        EditorGUI.indentLevel++;

//        Debug.Log($"{property.FindPropertyRelative("modId")} --");
//        Debug.Log($"{property.FindPropertyRelative("addonId")} --");

//        EditorGUI.PropertyField(eventsListRect, property.FindPropertyRelative("modId"), true);
//        EditorGUI.PropertyField(conditionRect, property.FindPropertyRelative("addonId"));

//        EditorGUI.indentLevel--;

//        EditorGUI.EndProperty();

//    }


//}
//#endif