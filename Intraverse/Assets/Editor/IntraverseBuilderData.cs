#if UNITY_EDITOR
using inetum.unityUtils;
using inetum.unityUtils.editor;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;

//[CreateAssetMenu(fileName = "IntraverseBuilderData", menuName = "Build Helper/Build Helper Data", order = 1)]
public class IntraverseBuilderData : ScriptableObject, ILogScrollViewData
{
    public string BuildFolderPath;
    public string InstallerFilePath;
    public string LicenseFilePath;
    public bool display;
    public string branch;

    public string _text;
    public string text { get => _text; set => _text = value; }
}

[CustomEditor(typeof(IntraverseBuilderData))]
public class BuildHelperDataEditor : Editor
{

    IntraverseBuilderData data;
    static bool showTileEditor = false;

    public void OnEnable()
    {
        data = (IntraverseBuilderData)target;
    }

    public override void OnInspectorGUI()
    {
        data.display = EditorGUILayout.BeginFoldoutHeaderGroup(data.display,"Paths");
        if (data.display)
        {
            bool changed = false;
            EditorGUILayout.LabelField("Build Folder");
            EditorGUILayout.BeginHorizontal();
            data.BuildFolderPath = TextField(data.BuildFolderPath, ref changed);
            if (GUILayout.Button("Browse"))
            {
                data.BuildFolderPath = EditorUtility.OpenFolderPanel("Build folder", data.BuildFolderPath, "");
                changed = true;
            }
            EditorGUILayout.EndHorizontal();

            EditorGUILayout.Space();

            EditorGUILayout.LabelField("Installer");
            EditorGUILayout.BeginHorizontal();
            data.InstallerFilePath = TextField(data.InstallerFilePath, ref changed);
            if (GUILayout.Button("Browse"))
            {
                var dir = string.IsNullOrEmpty(data.InstallerFilePath) ? "" : System.IO.Path.GetDirectoryName(data.InstallerFilePath);
                data.InstallerFilePath = EditorUtility.OpenFilePanel("Installer", dir, "iss");
                changed = true;
            }
            EditorGUILayout.EndHorizontal();

            EditorGUILayout.Space();

            EditorGUILayout.LabelField("License");
            EditorGUILayout.BeginHorizontal();
            data.LicenseFilePath = TextField(data.LicenseFilePath, ref changed);
            if (GUILayout.Button("Browse"))
            {
                var dir = string.IsNullOrEmpty(data.LicenseFilePath) ? "" : System.IO.Path.GetDirectoryName(data.LicenseFilePath);
                data.LicenseFilePath = EditorUtility.OpenFilePanel("License", dir, "txt");
                changed = true;
            }
            EditorGUILayout.EndHorizontal();
            if (changed)
                EditorUtility.SetDirty(data);
        }
        EditorGUILayout.EndFoldoutHeaderGroup();
    }

    string TextField(string text,ref bool changed) {
        var _text = EditorGUILayout.TextField(text);
        if(text != _text)
            changed = true;
        return _text;
    }

}

#endif