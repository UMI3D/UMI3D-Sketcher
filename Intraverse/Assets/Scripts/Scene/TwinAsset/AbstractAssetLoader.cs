using DigitalTwinMaker.Connector;
using DigitalTwinMaker.Scene;
using DigitalTwinMaker.UI;
using System;
using System.Threading.Tasks;
using UnityEngine;

public class AbstractAssetLoader : MonoBehaviour
{
    public static void LoadAsset(AssetInformation assetInfo, Vector3 spawnPosition, AssetGraphPanel parent = null, int childPosition = -1, AbstractAsset orignalToCopy = null)
    {
        Action<AbstractAsset> closeLoadingScreen = (a) => UIManager.Instance.SetLoadingScreen("LoadAsset", false);
        UIManager.Instance.SetLoadingScreen("LoadAsset", true);
        Action<AbstractAsset> OnSuccess = (a) =>
        {
            closeLoadingScreen(a);
            AssetGraphPanel panel = UIManager.Instance.inspectorPanel.FindPanel(a.id);
            if (panel != null && childPosition != -1)
            {
                panel.GetParent().AddChild(panel, a.GetPositionAsChild());
            }

            SketchAPI.UnSelectAll();
            panel?.Select();
            parent?.OpenFoldout();
        };

        Task _ = LoadAssetAsync(assetInfo, spawnPosition, parent, childPosition, OnSuccess, closeLoadingScreen, orignalToCopy);
    }

    public async static Task<AbstractAsset> LoadAssetAsync(AssetInformation assetInfo, Vector3 spawnPosition, AssetGraphPanel parent = null, int childPosition = -1, Action<AbstractAsset> OnSuccess = null, Action<AbstractAsset> OnFailure = null, AbstractAsset originalToCopy = null)
    {
        AbstractAsset res = null;
        bool? completed = null;

        if (parent != null && parent.type != GraphPanelType.Scene)
        {
            PlayAPI.LoadAsset(assetInfo, (a) =>
            {
                res = a;
                OnSuccess?.Invoke(a);
                if (originalToCopy != null)
                {
                    a.CopyValuesFrom(originalToCopy);
                }

                completed = true;
            }, (a) =>
            {
                OnFailure?.Invoke(a);
                completed = false;
            },
            spawnPosition,
            parent.GetData(),
            childPosition);
        }
        else
        {
            PlayAPI.LoadAsset(assetInfo, (a) =>
            {
                res = a;
                OnSuccess?.Invoke(a);
                if (originalToCopy != null)
                {
                    a.CopyValuesFrom(originalToCopy);
                }

                completed = true;
            }, (a) =>
            {
                OnFailure?.Invoke(a);
                completed = false;
            },
            spawnPosition,
            null,
            childPosition);
        }

        while (completed == null)
        {
            await Task.Delay(1);
        }

        return res;
    }

    public static void LoadResource(ResourceInformation resource, Vector3 spawnPosition = new Vector3(), AssetGraphPanel parent = null, int childPosition = -1, AbstractAsset originalToCopy = null)
    {
        if (!SketchAPI.IsExtensionLocallyLoadable(System.IO.Path.GetExtension(resource.filePath)))
            return;

        Action<AbstractAsset> closeLoadingScreen = (a) => UIManager.Instance.SetLoadingScreen("LoadResource", false);
        UIManager.Instance.SetLoadingScreen("LoadResource", true);

        Action<AbstractAsset> OnSuccess = (a) =>
        {
            AssetGraphPanel panel = UIManager.Instance.inspectorPanel.FindPanel(a.id);
            if (panel != null && childPosition != -1)
            {
                panel.GetParent().AddChild(panel, a.GetPositionAsChild());
            }

            panel?.Select();
            parent?.OpenFoldout();
            closeLoadingScreen(a);
        };

        Task _ = LoadResourceAsync(resource, spawnPosition, parent, childPosition, OnSuccess, closeLoadingScreen, originalToCopy);
    }

    public async static Task<AbstractAsset> LoadResourceAsync(ResourceInformation resource, Vector3 spawnPosition, AssetGraphPanel parent = null, int childPosition = -1, Action<AbstractAsset> OnSuccess = null, Action<AbstractAsset> OnFailure = null, AbstractAsset originalToCopy = null)
    {
        AbstractAsset res = null;
        bool? completed = null;

        if (parent != null && parent.type != GraphPanelType.Scene)
        {
            PlayAPI.LoadResource(resource, (a) =>
            {
                OnSuccess?.Invoke(a);
                completed = true;
                res = a;
            }, (a) =>
            {
                OnFailure?.Invoke(a);
                completed = false;
            },
            spawnPosition,
            parent.GetData(),
            childPosition);
        }
        else
        {
            PlayAPI.LoadResource(resource, (a) =>
            {
                OnSuccess?.Invoke(a);
                completed = true;
                res = a;
            }, (a) =>
            {
                OnFailure?.Invoke(a);
                completed = false;
            },
            spawnPosition,
            null,
            childPosition);
        }

        while (completed == null)
        {
            await Task.Delay(1);
        }

        return res;
    }

    public static void LoadProduct(GenericProduct genericProduct, Vector3 spawnPosition, AssetGraphPanel parent = null, int childPosition = -1, AbstractAsset originalToCopy = null)
    {
        LoadProduct(genericProduct.productInformation, spawnPosition, parent, childPosition, originalToCopy);
    }

    public static void LoadProduct(ProductInformation productInformation, Vector3 spawnPosition, AssetGraphPanel parent = null, int childPosition = -1, AbstractAsset originalToCopy = null)
    {
        Action<AbstractAsset> closeLoadingScreen = (a) => UIManager.Instance.SetLoadingScreen("LoadProduct", false);
        UIManager.Instance.SetLoadingScreen("LoadProduct", true);

        Action<GenericProduct> OnSuccess = (p) =>
        {
            AssetGraphPanel panel = UIManager.Instance.inspectorPanel.FindPanel(p.id);
            if (panel != null && childPosition != -1)
            {
                panel.GetParent().AddChild(panel, p.GetPositionAsChild());
            }

            SketchAPI.UnSelectAll();
            panel?.Select();
            parent?.OpenFoldout();
            closeLoadingScreen(p);
        };

        Task _ = LoadProductAsync(productInformation, spawnPosition, parent, childPosition, OnSuccess, closeLoadingScreen, originalToCopy);
    }

    public async static Task<GenericProduct> LoadProductAsync(GenericProduct genericProduct, Vector3 spawnPosition, AssetGraphPanel parent = null, int childPosition = -1, Action<GenericProduct> OnSuccess = null, Action<GenericProduct> OnFailure = null, AbstractAsset originalToCopy = null)
    {
        return await LoadProductAsync(genericProduct.productInformation, spawnPosition, parent, childPosition, OnSuccess, OnFailure, originalToCopy);
    }

    public async static Task<GenericProduct> LoadProductAsync(ProductInformation productInformation, Vector3 spawnPosition, AssetGraphPanel parent = null, int childPosition = -1, Action<GenericProduct> OnSuccess = null, Action<GenericProduct> OnFailure = null, AbstractAsset originalToCopy = null)
    {
        if (productInformation == null)
        {
            Debug.LogError("I don't think this is supposed to happen, a GenericProduct should have a productInformation. If I'm wrong, then this case needs to be handled properly.");
            return null;
        }

        GenericProduct res = null;
        bool? completed = null;

        if (parent != null && parent.type != GraphPanelType.Scene)
        {
            PlayAPI.LoadProduct(productInformation, (p) =>
            {
                res = p;
                OnSuccess?.Invoke(p);
                if (originalToCopy != null)
                {
                    p.CopyValuesFrom(originalToCopy);
                }

                completed = true;
            }, (p) =>
            {
                OnFailure?.Invoke(p);
                completed = false;
            },
            spawnPosition,
            parent.GetData(),
            childPosition);
        }
        else
        {
            PlayAPI.LoadProduct(productInformation, (p) =>
            {
                res = p;
                OnSuccess?.Invoke(p);
                if (originalToCopy != null)
                {
                    p.CopyValuesFrom(originalToCopy);
                }

                completed = true;
            }, (p) =>
            {
                OnFailure?.Invoke(p);
                completed = false;
            },
            spawnPosition,
            null,
            childPosition);
        }

        while (completed == null)
        {
            await Task.Delay(1);
        }

        return res;
    }
}
