using DigitalTwinMaker.DragAndDrop;
using System.Collections.Generic;
using System.Linq;
using UnityEngine.UIElements;

namespace DigitalTwinMaker.Assets
{
    public abstract class AssetsLibraryItem : AbstractAssetItem
    {
        /// <summary>
        /// Can <see cref="AbstractAssetItem"/> can be added as children to this item by drag and drop ?
        /// </summary>
        public bool CanReceiveElementByDragAndDrop { get; protected set; } = true;

        public AssetsLibraryItem(string name, string id, bool canModify) : base(name, id, canModify)
        {
        }

        public AssetsLibraryItem(string name, bool canModify) : base(name, canModify)
        {
        }

        public override void Delete(bool updateAssetExplorer = true)
        {
            base.Delete(updateAssetExplorer);
            this.Foldout.RemoveFromHierarchy();

            DropManipulator.RemoveManipulator(this, "foldoutAsset");
        }

        #region Selection

        public override void Select(bool refreshUI = false)
        {
            base.Select(refreshUI);

            if (this.label != null) //Label can be null if the UI has not been generated.
                this.label.style.color = this.selectedColor;

            if (this.simplifiedLabel != null)
                this.simplifiedLabel.style.color = this.selectedColor;

            if (refreshUI)
            {
                AssetsPanel.Instance.OnUpdateAssetExplorer(this);
            }
        }

        public override void UnSelect()
        {
            base.UnSelect();

            if (this.label != null)//Label can be null if the UI has not been generated.
            {
                this.label.style.color = this.normalColor;
            }

            if (this.simplifiedLabel != null)
            {
                this.simplifiedLabel.style.color = this.normalColor;
            }
        }

        public int GetPositionAsChildInAssetLibrary()
        {
            var items = this.parent.GetChildren().Where(item => (item is AssetsLibraryItem) == true).ToList();
            return items.IndexOf(this);
        }

        #endregion

        #region UI

        public override void OpenFolder()
        {
            if (this.children.Count(c => c is AssetsLibraryItem) > 0)
            {
                base.OpenFolder();
            }
        }

        /// <summary>
        /// Returns all the UI for the assets contained in this folder. If query is different from "", only returns the UI for the matching elements.
        /// </summary>
        /// <param name="query"></param>
        /// <returns></returns>
        public virtual List<(VisualElement, VisualElement)> GetSubFolderAssetExplorerUI(string query = "", bool findAllChildren = false)
        {
            var elts = new List<(VisualElement, VisualElement)>();

            var assetsLibItems = new List<AbstractAssetItem>();
            var othersItems = new List<AbstractAssetItem>();

            List<AbstractAssetItem> children = findAllChildren ? GetAllSubChildren() : GetChildren();

            foreach (AbstractAssetItem child in children)
            {
                if (child is AssetsLibraryItem)
                    assetsLibItems.Add(child);
                else
                    othersItems.Add(child);
            }

            othersItems = othersItems.OrderBy(i => i.AssetName).ToList();
            assetsLibItems = assetsLibItems.OrderBy(i => i.AssetName).ToList();
            assetsLibItems.AddRange(othersItems);

            foreach (AbstractAssetItem child in assetsLibItems)
            {
                if (query != "")
                {
                    if (System.Text.RegularExpressions.Regex.IsMatch(child.AssetName, query, System.Text.RegularExpressions.RegexOptions.IgnoreCase))
                    {
                        elts.Add(child.GetAssetExplorerUI());
                    }
                }
                else
                {
                    elts.Add(child.GetAssetExplorerUI());
                }
            }

            return elts;
        }

        public void FocusToModifyName()
        {
            VisualElement itemName = this.Foldout.Q<VisualElement>("itemName");
            itemName.style.display = DisplayStyle.None;
            TextField itemChangeNameInput = this.Foldout.Q<TextField>("itemChangeNameInput");
            itemChangeNameInput.value = this.AssetName;
            itemChangeNameInput.style.display = DisplayStyle.Flex;
            itemChangeNameInput.Focus();
        }

        #endregion
    }
}

