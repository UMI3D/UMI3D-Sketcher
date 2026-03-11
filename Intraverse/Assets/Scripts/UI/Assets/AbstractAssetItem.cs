using DigitalTwinMaker.Inspector;
using DigitalTwinMaker.UI;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UIElements;

namespace DigitalTwinMaker.Assets
{
    public enum AssetType { Project, Libraries, Folder, Connector, Product, TwinAsset, DataSource, ProductModel, Iot, Component, Material, SimpleResourceFile, ResourceMaterial, ScriptableObject, Pose }

    /// <summary>
    /// This class represents an asset in general (Plt, Iot, Component, Folder) for the AssetsLibrary and the AssetsExplorer panels(UI).
    /// </summary>
    /// 
    public abstract class AbstractAssetItem : AbstractFoldoutGraphPanel, IDragForAssetInput
    {
        #region Fields

        #region UI

        //AssetsExplorer UI
        private VisualElement thumbnailItemUI;
        public VisualElement ThumbnailItemUI { get => this.thumbnailItemUI; protected set { this.thumbnailItemUI = value; this.itemIconBlock = value.Q<VisualElement>("itemIcon"); this.itemLabelBlock = value.Q<Label>("itemLabel"); } }

        private VisualElement itemIconBlock;
        private Label itemLabelBlock;
        public VisualElement InlineItemUI { get; protected set; }

        protected Texture2D icon;
        protected Texture2D defaultIcon;

        public virtual Texture2D GetIcon()
        {
            return this.icon ?? this.defaultIcon;
        }

        public virtual void SetIcon(Texture2D value)
        {
            this.icon = value;
            this.onIconChanged.Invoke();

            if (this.icon == null)
                return;

            if (this.parent is AssetsLibraryItem assetLib)
                AssetsPanel.Instance.OnUpdateAssetExplorer(assetLib);
        }

        public UnityEvent onIconChanged = new();

        public bool isSelected = false;

        #endregion

        #region Data

        private string assetName;
        public virtual string AssetName { get => this.assetName; protected set => this.assetName = value; }

        public string Id { get; protected set; }

        //To allow users to delete and modify : name + position in hierarchy + receive new element by drag and drop
        public bool canModify = false;

        public AssetType Type { get; protected set; }

        protected List<AbstractAssetItem> children = new();
        protected AbstractAssetItem parent;

        protected bool shouldBeSaved = false;
        public bool ShouldBeSaved { get => this.shouldBeSaved; set => this.shouldBeSaved = false; }

        #endregion

        #endregion

        #region Methods

        public AbstractAssetItem(string name, string id, bool canModify) : this(name, id, null, canModify) { }

        /// <summary>
        /// Constructor used to recreate an item from a save.
        /// Normally not required if the object has shouldBeSaved = false;
        /// </summary>
        /// <param name="name"></param>
        /// <param name="id"></param>
        public AbstractAssetItem(string name, string id, Texture2D icon, bool canModify)
        {
            this.assetName = name;
            this.Id = id;
            this.icon = icon;
            this.canModify = canModify;
            AssetsPanel.Instance.AddAssetsLibraryItems(this);
        }

        public AbstractAssetItem(string name, bool canModify)
        {
            this.assetName = name;

            this.canModify = canModify;

            string id = Random.Range(0, 100000000).ToString();

            while (AssetsPanel.Instance.IsAssetsLibraryItemsContainsKey(id))
            {
                id = Random.Range(0, 100000000).ToString();
            }

            this.Id = id;

            AssetsPanel.Instance.AddAssetsLibraryItems(this);
        }

        /// <summary>
        /// Select an item. 
        /// </summary>
        /// <param name="refresh">Only used by AssetLibraryItem</param>
        public virtual void Select(bool refreshUI = false)
        {
            if (!this.isSelected)
            {
                AssetsPanel.Instance.OnUpdateProperties(this);
                this.itemIconBlock?.AddToClassList("itemIconSelected");
                this.isSelected = true;
                SketchAPI.AddItemToAssetExplorerSelection(this);
            }
        }

        public virtual void UnSelect()
        {
            if (this.isSelected)
            {
                AssetsPanel.Instance.CleanProperties();
                this.itemIconBlock?.RemoveFromClassList("itemIconSelected");
                SketchAPI.RemoveItemToAssetExplorerSelection(this);
                this.isSelected = false;
            }
        }

        public void FocusToRenameInExplorer()
        {
            TextField itemChangeNameInput = this.thumbnailItemUI.Q<TextField>("itemChangeNameInput");
            this.itemLabelBlock.style.display = DisplayStyle.None;
            itemChangeNameInput.style.display = DisplayStyle.Flex;
            itemChangeNameInput.value = this.AssetName;
            itemChangeNameInput.Focus();
        }

        public (string name, Texture2D preview) GetDescription()
        {
            return (this.AssetName, GetIcon());
        }

        #region Getter/Setter

        /// <summary>
        /// Returns all direct children of this asset.
        /// </summary>
        /// <returns></returns>
        public List<AbstractAssetItem> GetChildren()
        {
            return this.children;
        }

        /// <summary>
        /// Returns all children of of this asset.
        /// </summary>
        /// <returns></returns>
        public List<AbstractAssetItem> GetAllSubChildren()
        {
            var res = new List<AbstractAssetItem>();
            GetAllSubChildren(this, res);

            return res;
        }

        public List<AbstractAssetItem> GetAllSubChildren(AbstractAssetItem currentParent, List<AbstractAssetItem> listToFill)
        {
            foreach (AbstractAssetItem child in currentParent.GetChildren())
            {
                listToFill.Add(child);
                GetAllSubChildren(child, listToFill);
            }

            return listToFill;
        }

        public AbstractAssetItem GetParent()
        {
            return this.parent;
        }

        public int GetPositionAsChild()
        {
            return this.parent.GetChildren().IndexOf(this);
        }

        public void AddChild(AbstractAssetItem child, int position = -1)
        {
            if (!this.children.Contains(child))
            {
                child.GetParent()?.RemoveChild(child);
                child.parent = this;

                if (position != -1 && position < this.children.Count)
                    this.children.Insert(position, child);
                else
                    this.children.Add(child);

                if (this.children.Count(c => c is AssetsLibraryItem) == 1)
                    this.openCloseBtn?.AddToClassList("arrowRightBck");
            }
            else
            {
                if (this is AssetsLibraryItem)
                {
                    if (position >= 0 && child.GetPositionAsChild() != position)
                    {
                        this.children.Remove(child);
                        this.children.Insert(position, child);
                    }
                }
            }

            if (child.Foldout != null && this.Foldout != null)
            {
                child.Foldout.RemoveFromHierarchy();
                if (position >= 0)
                    this.FoldoutContent.Insert(position, child.Foldout);
                else
                    this.FoldoutContent.Add(child.Foldout);
            }

            bool isInConnector = false;
            AbstractAssetItem currentParent = this;
            while (currentParent != null)
            {
                if (currentParent is ConnectorItem)
                {
                    isInConnector = true;
                    break;
                }

                currentParent = currentParent.GetParent();
            }

            if (isInConnector && child.Foldout != null)
            {
                child.Foldout.Q<VisualElement>("reorganizationBorderAsset").RemoveFromHierarchy();
            }
        }

        public void RemoveChild(AbstractAssetItem child)
        {
            this.children.Remove(child);
            if (this.children.Count(c => c is AssetsLibraryItem) == 0)
            {
                CloseFolder();
                this.openCloseBtn?.RemoveFromClassList("arrowRightBck");
                this.openCloseBtn?.RemoveFromClassList("arrowDownBck");
            }

            child.Foldout?.RemoveFromHierarchy();
        }

        /// <summary>
        /// Sets asset's name.
        /// </summary>
        /// <param name="name"></param>
        /// <param name="checkIfAllowed">If true, check <see cref="name"/> is unique regarding the other children, if not a prefix will be added.</param>
        public virtual void SetName(string name, bool checkIfAllowed = true)
        {
            if (checkIfAllowed)
            {
                List<AbstractAssetItem> childrenOfParent = GetParent().GetChildren();
                if (childrenOfParent.Count(c => (c.AssetName == name && c != this)) > 0)
                {
                    string prefix = "(1)";
                    int i = 1;
                    while (childrenOfParent.Count(c => (c.AssetName == name + prefix) && (c != this)) > 0)
                    {
                        i++;
                        prefix = "(" + i.ToString() + ")";
                    }

                    SetAssetName(name + prefix);
                }
                else
                {
                    SetAssetName(name);
                }
            }
            else
            {
                SetAssetName(name);
            }

            if (this.itemLabelBlock != null)
            {
                this.itemLabelBlock.text = this.AssetName;
                if (this.AssetName.Length > 25)
                {
                    name = this.AssetName[..12] + "..." + this.AssetName.Substring(name.Length - 13, 12);
                    this.itemLabelBlock.text = name;
                }
            }
        }

        /// <summary>
        /// Sets asset's name.
        /// </summary>
        /// <param name="name"></param>
        private void SetAssetName(string name)
        {
            this.assetName = name;

            if (this.Foldout != null)
            {
                this.label.text = name;
            }

            if (this.simplifiedLabel != null)
                this.simplifiedLabel.text = name;

            AssetsPanel.Instance.GenerateExplorerPath(this);
            if (this.Foldout != null)
            {
                this.Foldout.name = "AssetLibraryFolderItem - " + this.AssetName + " " + this.Id;
            }
        }

        protected override void BindFoldout()
        {
            //
        }

        public abstract (VisualElement, VisualElement) GetAssetExplorerUI();

        /// <summary>
        /// Asks the PlayAPI or SkecthAPI to delete this item
        /// </summary>
        public abstract void InitDelete(bool updateAssetExplorer = true);

        public virtual void Delete(bool updateAssetExplorer = true)
        {
            foreach (AbstractAssetItem child in this.children.ToList())
            {
                child.InitDelete(updateAssetExplorer); //Just to inform the PlayAPI if some children are resources or connectors
                child.Delete(updateAssetExplorer);
            }

            AssetsPanel.Instance?.RemoveAssetItems(this);
            this.parent.RemoveChild(this);

            if (updateAssetExplorer)
                AssetsPanel.Instance.OnUpdateAssetExplorer(this.parent as AssetsLibraryItem);
        }

        public abstract bool CanInitDelete();

        public string GetPath()
        {
            if (this.Id == "-1")
            {
                return "";
            }
            else
            {
                string path = this.AssetName + "/";
                AbstractAssetItem currentParent = this.parent;
                while (currentParent != null)
                {
                    if (currentParent.Id != "-1")
                    {
                        path = currentParent.assetName + "/" + path;
                    }

                    currentParent = currentParent.parent;
                }

                return path;
            }
        }
        #endregion

        #endregion
    }
}
