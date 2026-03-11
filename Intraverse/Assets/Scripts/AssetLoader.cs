using System.Collections.Generic;
using UnityEngine;

public class AssetLoader : MonoBehaviour
{
    [Tooltip("Bundles must be stored under the assets folder")]
    public List<string> bundlesToLoad = new();

    private void Start()
    {
        LoadAssets();
    }

    public void LoadAssets()
    {
        foreach (string bundlePath in this.bundlesToLoad)
        {
            string completePath = Application.dataPath + "/" + bundlePath;
            var bundle = AssetBundle.LoadFromFile(completePath);

            if (bundle != null)
            {
                bundle.LoadAllAssets();
            }
        }
    }

    private void OnDestroy()
    {
        AssetBundle.UnloadAllAssetBundles(true);
    }
}
