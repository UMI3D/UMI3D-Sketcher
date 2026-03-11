#if UNITY_EDITOR

using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Dreamtime.Modding.Edition
{
    /// <summary>
    /// Scriptable to describe a mod imported as a dependency
    /// </summary>
    [CreateAssetMenu(menuName ="Test/new test")]
    [Serializable]
    public class DtmodScriptable : ScriptableObject
    {
        public Modding.Addon Addon;
        public List<Modding.Mod> Mods = new List<Modding.Mod>();
        public List<string> Dlls = new List<string>();
    }

    [CustomEditor(typeof(DtmodScriptable))]
    [CanEditMultipleObjects]
    public class DtmodScriptableEditor : Editor
    {
        public override void OnInspectorGUI()
        {
        }

        protected override void OnHeaderGUI()
        {
        }
    }
}

#endif