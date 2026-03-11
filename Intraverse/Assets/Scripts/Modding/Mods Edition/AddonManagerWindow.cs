

using UnityEngine;
using UnityEngine.UIElements;
using System.Collections.Generic;
using System.Linq;
using Dreamtime.Modding.Edition;
using inetum.unityUtils;
using DigitalTwinMaker;
using System.IO;
using System.Text;
using System;
#if UNITY_EDITOR
using UnityEditor;

public class AddonManagerWindow : EditorWindow
{
    public class AddonInfo
    {
        public Dreamtime.Modding.Addon Addon;
        public List<Dreamtime.Modding.Mod> Mods;
        private readonly System.Action<List<Dreamtime.Modding.Mod>> _Refresh;

        public AddonInfo(Dreamtime.Modding.Addon addon, System.Action<List<Dreamtime.Modding.Mod>> refresh)
        {
            this.Addon = addon;
            this.Mods = new List<Dreamtime.Modding.Mod>();
            this._Refresh = refresh;
        }

        public AddonInfo(Dreamtime.Modding.Addon addon, List<Dreamtime.Modding.Mod> mods, System.Action<List<Dreamtime.Modding.Mod>> refresh)
        {
            this.Addon = addon;
            this.Mods = mods;
            this._Refresh = refresh;
        }

        public void Refresh()
        {
            this._Refresh(this.Mods);
        }
    }

    public static List<AddonInfo> localAddons { get; private set; } = new List<AddonInfo>();
    public static List<AddonInfo> importedAddons { get { if (_importedAddons == null) _importedAddons = new List<AddonInfo>(); return _importedAddons; } }
    public static List<AddonInfo> Addons => localAddons.Concat(importedAddons).ToList();

    //static AddonManagerScriptable managerScriptable;

    private string AddonManagerWindowPath = "";
    private string AddonElementTreePath = "";
    private string ModElementTreePath = "";
    private string ModIconPath = "";

    [MenuItem("Sketcher/Addon Manager")]
    public static void OpenManager()
    {
        AddonManagerWindow wnd = GetWindow<AddonManagerWindow>();
        wnd.titleContent = new GUIContent("Addon Manager");
        wnd.minSize.Set(250, 250);
    }

    public static Texture2D getAddonTexture()
    {
        string path = AssetDatabase.FindAssets($"t:texture2d Addon Icon").Select(guid => AssetDatabase.GUIDToAssetPath(guid)).FirstOrDefault();
        return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
    }

    private void OnEnable()
    {
        // Each editor window contains a root VisualElement object
        VisualElement root = rootVisualElement;


        this.AddonManagerWindowPath = AssetDatabase.FindAssets($"t:{typeof(VisualTreeAsset)} AddonManagerWindow").Select(guid => AssetDatabase.GUIDToAssetPath(guid)).FirstOrDefault();
        this.AddonElementTreePath = AssetDatabase.FindAssets($"t:{typeof(VisualTreeAsset)} AddonElement").Select(guid => AssetDatabase.GUIDToAssetPath(guid)).FirstOrDefault();
        this.ModElementTreePath = AssetDatabase.FindAssets($"t:{typeof(VisualTreeAsset)} ModElement").Select(guid => AssetDatabase.GUIDToAssetPath(guid)).FirstOrDefault();



        //AssetDatabase.FindAssets("",new string[] { "Assets/Imported" }).Select(guid => AssetDatabase.GUIDToAssetPath(guid)).Select(p => AssetDatabase.LoadAssetAtPath<Object>(p)).Debug();

        this.ModIconPath = AssetDatabase.FindAssets($"t:texture2d Mod Icon").Select(guid => AssetDatabase.GUIDToAssetPath(guid)).FirstOrDefault();
        // Import UXML
        VisualTreeAsset visualTree = AssetDatabase.LoadAssetAtPath<VisualTreeAsset>(this.AddonManagerWindowPath);

        VisualElement managerUXML = visualTree.Instantiate();
        root.Add(managerUXML);
        ComputeAddons();
        PopulateList(importedAddons, managerUXML, "AddonList2");
        PopulateList(localAddons, managerUXML, "AddonList1");
    }

    private void PopulateList(List<AddonInfo> list, VisualElement element, string id)
    {
        VisualTreeAsset AddonElementTree = AssetDatabase.LoadAssetAtPath<VisualTreeAsset>(this.AddonElementTreePath);
        VisualTreeAsset ModElementTree = AssetDatabase.LoadAssetAtPath<VisualTreeAsset>(this.ModElementTreePath);
        Texture2D iconTexture = AssetDatabase.LoadAssetAtPath<Texture2D>(this.ModIconPath);
        ScrollView AddonList = element.Q<ScrollView>(id);
        foreach (AddonInfo addon in list)
        {
            VisualElement AddonElement = AddonElementTree.Instantiate();
            Foldout Foldout = AddonElement.Q<Foldout>("AddonElementFoldout");
            Button button = AddonElement.Q<Button>("AddonElementRefresh");
            Foldout.text = AddonToTitle(addon.Addon);
            AddonList.Add(AddonElement);
            foreach (Dreamtime.Modding.Mod mod in addon.Mods)
            {
                VisualElement ModElement = ModElementTree.Instantiate();
                VisualElement icon = ModElement.Q<VisualElement>("ModIcon");
                icon.style.backgroundImage = iconTexture;
                Label label = ModElement.Q<Label>("ModName");
                label.text = ModToTitle(mod);
                Foldout.Add(ModElement);
            }

            button.clicked += () =>
            {
                Foldout.Clear();
                addon.Refresh();
                foreach (Dreamtime.Modding.Mod mod in addon.Mods)
                {
                    VisualElement ModElement = ModElementTree.Instantiate();
                    VisualElement icon = ModElement.Q<VisualElement>("ModIcon");
                    icon.style.backgroundImage = iconTexture;
                    Label label = ModElement.Q<Label>("ModName");
                    label.text = ModToTitle(mod);
                    Foldout.Add(ModElement);
                }
            };
        }
    }

    public static void ComputeAddons() { ComputeLocalAddons(); GetImportedAddons(); }

    public static void ComputeLocalAddons()
    {
        localAddons = AssetDatabase.FindAssets($"t:{typeof(Addon)}")
            .Select(guid => AssetDatabase.GUIDToAssetPath(guid))
            .Select(path => AssetDatabase.LoadAssetAtPath<Addon>(path))
            .Select(Addon =>
            {
                AddonEditor.ComputeModsList(Addon); return new AddonInfo(Addon.GetInfo(), Addon.mods.Select(m => m.GetModInfo()).ToList(),
 (mods) =>
 {
     AddonEditor.ComputeModsList(Addon);
     mods.Clear();
     mods.AddRange(Addon.mods.Select(m => m.GetModInfo()).ToList());
 });
            })
            .ToList();
    }

    public static void GetImportedAddons()
    {
        _importedAddons = AssetDatabase.FindAssets($"t:{typeof(DtmodScriptable).FullName}")
            .Select(guid => AssetDatabase.GUIDToAssetPath(guid))
            .Select(path => AssetDatabase.LoadAssetAtPath<DtmodScriptable>(path))
            .Select(DtmodImporters => { return new AddonInfo(DtmodImporters.Addon, DtmodImporters.Mods, (mods) => { }); })
            .ToList();
    }

    private string AddonToTitle(Dreamtime.Modding.Addon addon) { return $"{addon.addonName} - {addon.addonId} - {addon.addonVersion}"; }

    private string ModToTitle(Dreamtime.Modding.Mod mod) { return $"{mod.modName} - {mod.modId}"; }

    private static List<AddonManagerWindow.AddonInfo> _importedAddons;

}


public class ModCreationWindow : EditorWindow
{
    [MenuItem("Assets/Create Mod Description", false, 0)]
    private static void CreateModDescription()
    {
        ModCreationWindow.Create(Selection.activeObject);
    }

    // Note that we pass the same path, and also pass "true" to the second argument.
    [MenuItem("Assets/Create Mod Description", true, 0)]
    private static bool CreateModDescriptionValidation()
    {
        switch (Selection.activeObject)
        {
            case GameObject game:
                return true;
            case MonoScript script:
                Type comp = script.GetClass();
                if (comp == null) break;
                if (typeof(DigitalTwinMaker.Scene.AbstractComponent).IsAssignableFrom(comp))
                    return true;
                if (typeof(DigitalTwinMaker.Connector.AbstractConnector).IsAssignableFrom(comp))
                    return true;
                if (typeof(DigitalTwinMaker.Connector.ConnectorCreateFieldInspector).IsAssignableFrom(comp))
                    return true;
                break;
            case ComponentMod compMod:
                return true;
        }

        return false;
    }

    public Mod Mod;
    public bool focus = false;
    public UnityEngine.Object Asset { get; set; }

    private Vector2 scrollPosition = Vector2.zero;

    private void OnGUI()
    {
        if (this.inited)
        {
            this.Mod.addon = EditorGUILayout.ObjectField("Addon", this.Mod.addon, typeof(Addon), false) as Addon;

            this.scrollPosition = EditorGUILayout.BeginScrollView(this.scrollPosition);
            var obj = new SerializedObject(this.Mod);
            SerializedProperty property = obj.GetIterator();

            bool enterChildren = true;
            while (property.NextVisible(enterChildren))
            {
                if (enterChildren || property.name == "addon")
                {
                    enterChildren = false;
                    continue;
                }

                EditorGUILayout.PropertyField(property, true);
            }

            //EditorGUILayout.PropertyField(property, true);
            obj.ApplyModifiedProperties();
            EditorGUILayout.EndScrollView();

            EditorGUILayout.BeginHorizontal();
            this.focus = EditorGUILayout.ToggleLeft("Focus on the scriptable", this.focus);
            bool ok = ValidateMod(this.Mod.addon, this.Mod, Asset);
            if (!ok) GUI.enabled = false;
            if (GUILayout.Button("Validate"))
            {
                CreateAssetAndClose();
            }

            if (!ok) GUI.enabled = true;
            EditorGUILayout.EndHorizontal();
        }
    }


    #region Template
    private static (string content, string name) GetTemplate(string AddonId, string Label)
    {
        string scriptName = $"{Label.Replace(" ", "")}Prefab";
        return (
$@"
using DigitalTwinMaker;
using DigitalTwinMaker.Scene;

namespace {AddonId}
{{
    [PrefabLabel(""{Label}"")]
    public class {scriptName} : AbstractAssetPrefab
    {{
        public override void OnGenerateComponents(AbstractAsset asset)
        {{

        }}

        public override AbstractComponent GetAbstractComponent(string componentName)
        {{
            return null;
        }}

        public override bool HasComponent(string componentName)
        {{
            return false;
        }}
    }}
}}",
    $"{scriptName}.cs"
);
    }

    private static string writeFile(string AddonId, string folderPath, string Label)
    {
        (string content, string name) Template = GetTemplate(AddonId, Label);
        string path = $"{folderPath}/{Template.name}";
        try
        {
            using (FileStream fs = File.Create(path))
            {
                byte[] info = new UTF8Encoding(true).GetBytes(Template.content);
                // Add some information to the file.
                fs.Write(info, 0, info.Length);
            }

            return path;
        }
        catch (Exception ex)
        {
            Debug.LogWarning(ex.ToString());
        }

        return null;
    }

    private static void writeAssembly(string folderPath, string Name)
    {
        string path = $"{folderPath}/{Name}.asmdef";
        try
        {
            using FileStream fs = File.Create(path);
            byte[] info = new UTF8Encoding(true).GetBytes(
                $@"
{{""name"": ""{Name}"",
    ""rootNamespace"": """",
    ""references"": [],
    ""includePlatforms"": [],
    ""excludePlatforms"": [],
    ""allowUnsafeCode"": false,
    ""overrideReferences"": false,
    ""precompiledReferences"": [],
    ""autoReferenced"": true,
    ""defineConstraints"": [],
    ""versionDefines"": [],
    ""noEngineReferences"": false
}}"
                );
            // Add some information to the file.
            fs.Write(info, 0, info.Length);
        }
        catch (Exception ex)
        {
            Debug.LogWarning(ex.ToString());
        }
    }


    #endregion

    public static void Create(UnityEngine.Object uObject)
    {
        if (uObject == null) return;

        ModCreationWindow wnd = GetWindow<ModCreationWindow>();
        wnd.titleContent = new GUIContent("Mod Descrition Creator");
        wnd.minSize.Set(250, 250);
        wnd.Asset = uObject;
        wnd.Init();
    }

    private bool inited = false;

    public void Init()
    {
        switch (Asset)
        {
            case GameObject gameObject:
                {
                    //GenericAssetMod genericAssetMod = CreateScriptableMod<GenericAssetMod>();
                    var genericAssetInfo = new Dreamtime.Modding.GenericAssetMod();
                    AbstractAssetPrefab assetPrefab = gameObject.GetComponent<AbstractAssetPrefab>();
                    if (assetPrefab == null)
                    {
                        genericAssetInfo.assetLabel = gameObject.name;
                        genericAssetInfo.modName = gameObject.name;
                    }
                    else
                    {
                        if (assetPrefab is AbstractHierarchicalAssetPrefab abstractHierarchical)
                        {
                            genericAssetInfo.isAssembly = true;
                        }
                        else
                        {
                            genericAssetInfo.isAssembly = false;
                        }

                        string prefabName = "";
                        foreach (object attribute in assetPrefab.GetType().GetCustomAttributes(false))
                        {
                            if (attribute is PrefabLabel)
                                prefabName = ((PrefabLabel)attribute).Label;
                        }

                        genericAssetInfo.assetLabel = prefabName;
                        genericAssetInfo.modName = prefabName;

                    }

                    genericAssetInfo.bundle = Dreamtime.Modding.BundleAssetPath.FromObject(gameObject);
                    this.Mod = CreateInstance<GenericAssetMod>();
                    this.Mod.SetModInfo(genericAssetInfo);
                    break;
                }

            case MonoScript script:
                {
                    Type comp = script.GetClass();
                    if (typeof(DigitalTwinMaker.Scene.AbstractComponent).IsAssignableFrom(comp))
                    {
                        var CompInfo = new Dreamtime.Modding.ComponentMod();
                        ComponentMod compMod = CreateInstance<ComponentMod>();
                        compMod.id = comp.FullName;
                        compMod.Name = comp.Name;
                        this.Mod = compMod;
                        this.Mod.SetModInfo(CompInfo);
                        compMod.inspectorClass = script;
                    }
                    else if (typeof(DigitalTwinMaker.Connector.AbstractConnector).IsAssignableFrom(comp))
                    {
                        var CompInfo = new Dreamtime.Modding.ConnectorMod();
                        ConnectorMod compMod = CreateInstance<ConnectorMod>();
                        compMod.id = comp.FullName;
                        compMod.Name = comp.Name;
                        this.Mod = compMod;
                        this.Mod.SetModInfo(CompInfo);
                        compMod.ConnectorClass = script;
                    }
                    else if (typeof(DigitalTwinMaker.Connector.ConnectorCreateFieldInspector).IsAssignableFrom(comp))
                    {
                        var CompInfo = new Dreamtime.Modding.ConnectorMod();
                        ConnectorMod compMod = CreateInstance<ConnectorMod>();
                        compMod.id = comp.FullName;
                        compMod.Name = comp.Name;
                        this.Mod = compMod;
                        this.Mod.SetModInfo(CompInfo);
                        compMod.ConnectorCreateFieldInspector = script;
                    }

                    break;
                }
            case UnityEngine.UIElements.VisualTreeAsset uxml:
                {
                    var CompInfo = new Dreamtime.Modding.ComponentMod();
                    ComponentMod compMod = CreateInstance<ComponentMod>();
                    this.Mod = compMod;
                    this.Mod.SetModInfo(CompInfo);
                    compMod.inspector = uxml;
                    break;
                }
            case ComponentMod component:
                {
                    var AssetCompInfo = new Dreamtime.Modding.AssetComponentMod();
                    AssetComponentMod compMod = CreateInstance<AssetComponentMod>();
                    this.Mod = compMod;
                    this.Mod.SetModInfo(AssetCompInfo);
                    compMod.baseComponent = component;
                }

                break;
            default:
                Debug.LogWarning("Should not happend");
                break;
        }

        this.inited = true;
    }

    private static bool ValidateMod(Addon addon, Mod mod, UnityEngine.Object Asset)
    {
        if (addon == null || mod == null) return false;
        if (Asset is GameObject gameObject)
        {
            AbstractAssetPrefab assetPrefab = gameObject.GetComponent<AbstractAssetPrefab>();
            if (assetPrefab == null)
            {
                var genericAsset = mod.GetModInfo() as Dreamtime.Modding.GenericAssetMod;
                if (addon?.addonId == null || genericAsset?.assetLabel == null)
                    return false;
            }
        }

        return true;
    }

    private void CreateAssetAndClose()
    {
        string folderPath = System.IO.Path.GetDirectoryName(AssetDatabase.GetAssetPath(this.Mod.addon));
        switch (Asset)
        {
            case GameObject gameObject:
                {
                    AbstractAssetPrefab assetPrefab = gameObject.GetComponent<AbstractAssetPrefab>();
                    if (assetPrefab == null)
                    {
                        string ScriptFolderPath = ScriptFolder(folderPath);
                        var genericAsset = this.Mod.GetModInfo() as Dreamtime.Modding.GenericAssetMod;
                        string scriptPath = writeFile(this.Mod.addon.addonId, ScriptFolderPath, genericAsset?.assetLabel);
                        if (scriptPath == null)
                        {
                            Debug.LogWarning("Script path is empty");
                            return;
                        }

                        AssetDatabase.ImportAsset(scriptPath);
                        WaitFor(
                            () =>
                            {
                                Debug.Log(AssetDatabase.LoadAssetAtPath<MonoScript>(scriptPath).GetClass());


                                gameObject.AddComponent(AssetDatabase.LoadAssetAtPath<MonoScript>(scriptPath).GetClass());
                            },
                            () => { return AssetDatabase.LoadAssetAtPath<MonoScript>(scriptPath) != null; }
                        );
                    }

                    gameObject.GetOrAddComponent<ResourcesUpdater>();
                    SaveScriptableMod(folderPath, this.Mod, this.focus);
                    break;
                }

            case MonoScript script:
                {
                    Type comp = script.GetClass();
                    if (typeof(DigitalTwinMaker.Scene.AbstractComponent).IsAssignableFrom(comp))
                    {
                        SaveScriptableMod(folderPath, this.Mod, this.focus);
                    }
                    else if (typeof(DigitalTwinMaker.Connector.AbstractConnector).IsAssignableFrom(comp))
                    {
                        SaveScriptableMod(folderPath, this.Mod, this.focus);
                    }
                    else if (typeof(DigitalTwinMaker.Connector.ConnectorCreateFieldInspector).IsAssignableFrom(comp))
                    {
                        SaveScriptableMod(folderPath, this.Mod, this.focus);
                    }

                    break;
                }
            case UnityEngine.UIElements.VisualTreeAsset uxml:
                {
                    SaveScriptableMod(folderPath, this.Mod, this.focus);
                    break;
                }
            case ComponentMod component:
                SaveScriptableMod(folderPath, this.Mod, this.focus);
                break;
            default:
                Debug.LogWarning("Should not happend");
                break;
        }

        Close();
    }

    private static async void WaitFor(Action action, Func<bool> func)
    {
        if (action == null) return;
        if (func == null)
        {
            action();
            return;
        }

        await System.Threading.Tasks.Task.Delay(1000);
        while (!func())
        {
            await System.Threading.Tasks.Task.Delay(1000);
        }

        action();
    }

    public string ScriptFolder(string path)
    {
        if (path != null && path != "")
        {
            string dir = path + "/GenericScript";
            //Create if needed /Bundles
            if (!Directory.Exists(dir))
            {
                Directory.CreateDirectory(dir);
                AssetDatabase.Refresh();
            }

            if (Directory.GetFiles(dir).Any(f => f.EndsWith(".asmdef")))
                return dir;

            writeAssembly(dir, "GenericScript");
            return dir;
        }

        return null;
    }

    //static T CreateScriptableMod<T>(string folderPath, Dreamtime.Modding.Mod info, bool focus = true) where  T : Mod
    //{
    //    var so = ScriptableObject.CreateInstance<T>() as Mod;
    //    if (!so.SetModInfo(info))
    //        return null;
    //    return (T)so;
    //}

    private static void SaveScriptableMod(string folderPath, Mod mod, bool focus = true)
    {
        AssetDatabase.CreateAsset(mod, $"{folderPath}/{mod.GetModInfo().modName}.asset");
        AssetDatabase.SaveAssets();

        EditorUtility.FocusProjectWindow();

        if (focus)
            Selection.activeObject = mod;
    }

}
#endif