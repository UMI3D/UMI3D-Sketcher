using DigitalTwinMaker.Assets;
using DigitalTwinMaker.Connector;
using DigitalTwinMaker.Scene;
using DigitalTwinMaker.UI;
using SFB;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;

namespace DigitalTwinMaker.PopUp
{
    public class UpdateAssetsPopUp : AbstractPopUp
    {
        public class Item
        {
            public ResourceItem oldAssetItem;
            public string format;
            public string newItemPath;

            public Item(ResourceItem assetItem, string format, string newPath)
            {
                this.oldAssetItem = assetItem;
                this.format = format;
                this.newItemPath = newPath;
            }
        }

        private List<Item> assets;
        private List<Item> assetsToUpdate;

        private ScrollView view;

        private GameObject baseGameObject;
        private int currentAssetUpdate;
        private bool canShowErrorPopUp;

        public UpdateAssetsPopUp(VisualElement popUp) : base(popUp)
        {
            BindUI();
        }

        private void BindUI()
        {
            this.popUp.Q<Button>("validateUpdateAssetsPopUp").clickable.clicked += () =>
            {
                ValidatePopUp();
            };

            this.popUp.Q<Button>("closeUpdateAssetsPopUp").clickable.clicked += () =>
            {
                ClosePopUp();
            };

            this.view = this.popUp.Q<ScrollView>();
        }

        public void Open(IEnumerable<AbstractAssetItem> pItems)
        {
            if (pItems == null) return;
            if (pItems.Count() == 0) return;

            UpdateContent(pItems.ToList());
            this.currentAssetUpdate = 0;
            this.canShowErrorPopUp = true;
            this.assetsToUpdate = new List<Item>();

            OpenPopUp();
        }

        private void UpdateContent(List<AbstractAssetItem> pItems)
        {
            this.assets = new ();
            this.view.Clear();

            foreach (AbstractAssetItem item in pItems)
            {
                if (item is ResourceItem resource)
                {
                    foreach (KeyValuePair<string, string> formatPath in resource.GetInformation().formatPaths)
                    {
                        CreateItemView(resource, formatPath);
                    }
                }
            }
        }

        private void CreateItemView(ResourceItem resource, KeyValuePair<string, string> formatPath)
        {
            Item newItem = new(resource, formatPath.Key, "");
            TemplateContainer itemView = UIManager.Instance.updateAssetEntry.CloneTree();
            itemView.AddToClassList("asset-not-updated");
            itemView.Q<TextElement>("itemName").text = resource.AssetName;
            itemView.Q<TextElement>("formatInput").text = formatPath.Key;

            itemView.Q<Button>("selectAssetButton").clicked += () =>
            {
                string[] newAssetPath = StandaloneFileBrowser.OpenFilePanel("New asset", "", "", false);
                if (newAssetPath != null && newAssetPath[0] != "")
                {
                    if (IsAModel(Path.GetExtension(formatPath.Value)) && !IsAModel(Path.GetExtension(newAssetPath[0])))
                    {
                        UIManager.Instance.OpenSimplePopUp("The file you tried to import, is not a 3D model or is not suported!");
                        return;
                    }

                    if (IsABundle(Path.GetExtension(formatPath.Value)) && !IsABundle(Path.GetExtension(newAssetPath[0])))
                    {
                        UIManager.Instance.OpenSimplePopUp("The file you tried to import, is not a Bundle or is not suported!");
                        return;
                    }

                    newItem.newItemPath = newAssetPath[0];
                    itemView.RemoveFromClassList("asset-not-updated");
                }
                else
                {
                    newItem.newItemPath = "";
                    itemView.AddToClassList("asset-not-updated");
                }

                itemView.Q<TextElement>("newAssetPath").text = newAssetPath[0].Split("\\").Last();
            };

            itemView.Q<Button>("removeAssetButton").clicked += () =>
            {
                newItem.newItemPath = "";
                itemView.AddToClassList("asset-not-updated");
                itemView.Q<TextElement>("newAssetPath").text = "";
            };

            this.assets.Add(newItem);
            this.view.Add(itemView);
        }

        public override void ValidatePopUp()
        {
            if (!AreAllAssetChanged())
                return;

            VerifyAllAssetChanged();
        }

        private void VerifyAllAssetChanged()
        {
            if (!AreAllAssetChanged())
            {
                UIManager.Instance.OpenSimplePopUp("Not all asset are changed, do you wish to continue?",
                    ("Continue", () => { UIManager.Instance.CloseSimplePopUp(); UpdateAssets(); }),
                    ("Back", UIManager.Instance.CloseSimplePopUp));
                return;
            }

            VerifyAllResource(() =>
            {
                UpdateAssets();
            }, () =>
            {

            });
        }

        public bool AreAllAssetChanged()
        {
            return !this.assets.Any(item => item.newItemPath == null || item.newItemPath == string.Empty);
        }

        public bool AreNonOfTheAssetChanged()
        {
            return this.assets.All(item => item.newItemPath == null || item.newItemPath == string.Empty);
        }

        private void VerifyAllResource(Action OnSucces, Action OnCancel)
        {
            if (this.currentAssetUpdate >= this.assets.Count)
            {
                ClosePopUp();
                OnSucces?.Invoke();
                return;
            }

            Item asset = this.assets[this.currentAssetUpdate];
            this.currentAssetUpdate++;
            if (asset.newItemPath != null && asset.newItemPath != string.Empty)
            {
                SketchAPI.AreResourceFileCompatible(asset.oldAssetItem.GetInformation(), asset.newItemPath, asset.format, 
                    () =>
                    {
                        this.assetsToUpdate.Add(asset);
                        VerifyAllResource(OnSucces, OnCancel);
                    },
                    name =>
                    {
                        if (this.canShowErrorPopUp)
                        {
                            UIManager.Instance.OpenSimplePopUp(name + "is present in the scene and do not have the same hierarchie or same names as the current asset.",
                                ("Ignore file", () => { UIManager.Instance.CloseSimplePopUp(); VerifyAllResource(OnSucces, OnCancel); }),
                                ("Ignore All", () => { UIManager.Instance.CloseSimplePopUp(); this.canShowErrorPopUp = false; VerifyAllResource(OnSucces, OnCancel); }),
                                ("Cancel", () => { UIManager.Instance.CloseSimplePopUp(); OnCancel?.Invoke(); this.assetsToUpdate.Clear(); this.canShowErrorPopUp = true; }
                            ));
                        } else
                        {
                            VerifyAllResource(OnSucces, OnCancel);
                        }
                    });
            }
        }
       
        private void UpdateAssets()
        {
            if (this.assetsToUpdate.Count == 0)
                return;
            UIManager.Instance.SetLoadingScreen("ImportAssets", true);
            int countFinished = 0;
            foreach (Item asset in this.assetsToUpdate) 
            {
                SketchAPI.UpdateResourceFile(asset.oldAssetItem.GetInformation(), asset.newItemPath, asset.format, () =>
                {
                    countFinished++;
                    if (countFinished >= this.assetsToUpdate.Count)
                    {
                        UIManager.Instance.SetLoadingScreen("ImportAssets", false);
                    }
                });
            }
        }

        private GameObject GetPreviewGameObject(List<Item> pAssets)
        {
            IEnumerable<ResourceInformation> oldAssetsResourceInformations = pAssets.Select(asset => asset.oldAssetItem.GetInformation());
            foreach (ResourceInformation oldAssetResourceInformation in oldAssetsResourceInformations)
            {
                if (oldAssetResourceInformation.type != ResourceInformation.RESOURCETYPE.Product)
                    continue;

                foreach (TwinAsset twinAsset in TwinPlayer.Instance.GetAllAssets())
                {
                    var product = twinAsset as GenericProduct;
                    if (product == null)
                        continue;

                    return product.gameObject;
                }
            }

            return null;
        }

        public override void ClosePopUp()
        {
            base.ClosePopUp();
        }

        private static bool IsAModel(string ext)
        {
            ext = ext.ToLower();
            return ext == ".obj" || ext == ".glb" || ext == ".gltf" || ext == ".fbx";
        }

        private static bool IsABundle(string ext)
        {
            ext = ext.ToLower();
            return ext == ".bundle";
        }
    }
}