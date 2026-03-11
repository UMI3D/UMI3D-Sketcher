using DigitalTwinMaker.Assets;
using DigitalTwinMaker.Scene;
using DigitalTwinMaker.UI;
using System.Collections.Generic;
using System.Linq;
using UnityEngine.UIElements;


namespace DigitalTwinMaker.PopUp
{
    /// <summary>
    /// This class allows users to delete 3d objects and entries from the AssetsExplorer.
    /// </summary>
    public class DeleteObjectPopUp : AbstractPopUp
    {
        public DeleteObjectPopUp(VisualElement popUp) : base(popUp)
        {
            BindUI();
        }

        private void BindUI()
        {
            popUp.Q<Button>("inspectorDeleteObjectYes").clickable.clicked += () =>
            {
                ValidatePopUp();
            };


            popUp.Q<Button>("inspectorDeleteObjectNo").clickable.clicked += () =>
            {
                ClosePopUp();
            };

            popUp.Q<Button>("closeDeleteObjectPopUp").clickable.clicked += () =>
            {
                ClosePopUp();
            };
        }

        private readonly List<AssetGraphPanel> objectsToDelete = new List<AssetGraphPanel>();
        private readonly List<AbstractAssetItem> assetsToDelete = new List<AbstractAssetItem>();

        public override void ValidatePopUp()
        {
            if (SketchAPI.currentProjectType == ProjectType.VR && UIManager.Instance.FocusViewport)
            {
                foreach (AssetGraphPanel panel in objectsToDelete)
                {
                    if (panel.type == GraphPanelType.TwinAsset || panel.type == GraphPanelType.Product)
                    {
                        SketchAPI.Delete(panel.GetData() as TwinAsset);
                    }
                    panel.UnSelect();
                }
            }
            else
            {
                foreach (AbstractAssetItem asset in assetsToDelete)
                {
                    asset.UnSelect();
                    asset.InitDelete();
                }
            }

            ClosePopUp();
        }


        public override void OpenPopUp()
        {
            objectsToDelete.Clear();
            assetsToDelete.Clear();

            bool checkLayout = (SketchAPI.currentProjectType == ProjectType.VR && !UIManager.Instance.FocusViewport) || (SketchAPI.currentProjectType == ProjectType.XRStories);

            if (UIManager.Instance.FocusViewport && SketchAPI.CurrentItemsSelected.Count > 0)
            {
                DeleteAbstractAsset();
            }
            else if (checkLayout && SketchAPI.AssetsExplorerItemsSelected.Count(asset => asset.CanInitDelete()) > 0)
            {
                DeleteAsbtracAssetItem();
            }
        }

        private void DeleteAbstractAsset()
        {
            base.OpenPopUp();
            Label warningMessage = popUp.Q<Label>("deleteObjectLabelWarning");
            warningMessage.style.display = DisplayStyle.None;

            string objectsName = string.Empty;

            //Displays the names of the current object selected. If it's too long, crop it.
            for (int i = 0; i < SketchAPI.CurrentItemsSelected.Count; i++)
            {
                if (SketchAPI.CurrentItemsSelected[i].type != GraphPanelType.Part)
                {
                    if (i > 0)
                        objectsName += " ,";

                    objectsName += SketchAPI.CurrentItemsSelected[i].GetName();

                    if (i > 0 && objectsName.Length > 50)
                    {
                        objectsName = objectsName.Substring(0, 45) + ", ...";
                    }

                    objectsToDelete.Add(SketchAPI.CurrentItemsSelected[i]);
                }
                else
                {
                    warningMessage.style.display = DisplayStyle.Flex;
                }

            }

            popUp.Q<Label>("deletedObjectLabel").text = objectsName;
            popUp.Q<Label>("deletedObjectOrigin").text = "from the scene ?";
        }

        private void DeleteAsbtracAssetItem()
        {
            base.OpenPopUp();
            Label warningMessage = popUp.Q<Label>("deleteObjectLabelWarning");
            warningMessage.style.display = DisplayStyle.None;

            string itemsName = string.Empty;

            //Displays the names of teh current object selected. If it's too long, crop it.
            var deletableAssets = SketchAPI.AssetsExplorerItemsSelected.Where(asset => asset.CanInitDelete()).ToList();
            for (int i = 0; i < deletableAssets.Count; i++)
            {
                if (i > 0)
                    itemsName += " ,";

                itemsName += deletableAssets[i].AssetName;

                if (i > 0 && itemsName.Length > 50)
                {
                    itemsName = itemsName.Substring(0, 45) + ", ...";
                }

                assetsToDelete.Add(deletableAssets[i]);
            }

            popUp.Q<Label>("deletedObjectLabel").text = itemsName;
            popUp.Q<Label>("deletedObjectOrigin").text = "from the Assets Explorer ?";
        }
    }
}