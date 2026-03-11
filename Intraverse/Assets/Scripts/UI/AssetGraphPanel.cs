using DigitalTwinMaker.Inspector;
using DigitalTwinMaker.Scene;
using DigitalTwinMaker.Viewport;
using System.Collections.Generic;
using umi3d.edk;
using UnityEngine;
using UnityEngine.UIElements;

namespace DigitalTwinMaker.UI
{
    public enum GraphPanelType { Scene, Product, Part, TwinAsset }

    public class AssetGraphPanel : IDragForAssetInput
    {

        #region Fields

        #region Data

        //Data : usefull for the inspector
        public int Id { get; protected set; }
        public string ModelPath { get; protected set; }
        protected string nameOfAssociatedAsset; //It could be a scene, product, art

        //Data
        public string connectorName;
        public Transform transform;
        private AbstractViewportRenderer _renderer;
        public AbstractViewportRenderer renderer
        {
            get => _renderer;
            set
            {
                _renderer = value;
                if (isSelected)
                    Highlight(this, true);
            }
        }

        private AssetGraphPanel parent;
        private readonly List<AssetGraphPanel> children;
        public GraphPanelType type;

        public Dictionary<int, AbstractComponent> Components { get; } = new Dictionary<int, AbstractComponent>();
        public Dictionary<int, DataSource> DataSources { get; } = new Dictionary<int, DataSource>();

        protected AbstractAsset asset;

        // Properties
        public virtual Vector3 Position => asset.Position;
        public virtual Vector3 Scale => asset.Scale;
        public virtual Vector3 Rotation => asset.Rotation;

        public List<MaterialOverrider> materials;
        public bool hasNewMaterialNotApplied = false;

        //Status
        public bool IsIsolated { get; private set; } = false;
        public bool isSelected = false;
        public bool isHidden = false;
        public bool isFoldoutOpen = false;
        public bool isLoading = false; // Used only for products


        #endregion

        #region UI

        //UI

        public StyleColor normalColor = new StyleColor(new Color(.56f, .56f, .56f));
        public StyleColor selectedColor = new StyleColor(new Color(1, 0.66f, .16f));
        public StyleColor hiddenColor = new StyleColor(new Color(.45f, .45f, .45f));
        public StyleColor previewColor = new StyleColor(new Color(0.78f, 01, 1));


        //Hierarchy foldout
        private Button hideToggleBtn;
        private Button openCloseButton;
        private Button dataSourceButton;


        private Label label;
        public Label Label
        {
            get => label;
            set => label = value;
        }

        private VisualElement currentFoldout;
        public VisualElement CurrentFoldout
        {
            get => currentFoldout;
            set
            {
                currentFoldout = value;
                if (value != null)
                {
                    openCloseButton = currentFoldout.Q<Button>("exploreToggle");
                    if (type != GraphPanelType.Scene)
                        Debug.Assert(openCloseButton != null);
                    label = currentFoldout.Q<Label>("itemName");
                    hideToggleBtn = currentFoldout.Q<Button>("hideToggle");
                    dataSourceButton = currentFoldout.Q<Button>("dataSourceButton");
                }
                else
                {
                    openCloseButton = null;
                    label = null;
                    hideToggleBtn = null;
                    dataSourceButton = null;
                }
            }
        }

        #endregion

        #endregion

        #region Methods

        public AssetGraphPanel(AbstractAsset asset)
        {
            children = new List<AssetGraphPanel>();

            this.asset = asset;

            if (asset is GenericPart)
            {
                type = GraphPanelType.Part;
            }
            else if (asset is GenericProduct)
            {
                type = GraphPanelType.Product;
                isLoading = true;
            }
            else if (asset is TwinAsset)
                type = GraphPanelType.TwinAsset;
            else if (asset is SceneNode)
            {
                type = GraphPanelType.Scene;
                isFoldoutOpen = true;
            }

            nameOfAssociatedAsset = asset.Name;

            if (asset.model != null)
            {
                //todo
                //ModelPath = asset.model.objectModel.GetValue().variants;
            }
            else if (asset.subModel != null)
            {
                //todo
                //ModelPath = asset.subModel.objResource.Path;
            }


            transform = asset.transform;

            this.connectorName = "";
            Id = asset.id;
        }

        public AssetGraphPanel(string name, int id)
        {
            children = new List<AssetGraphPanel>();

            nameOfAssociatedAsset = name;

            Id = id;
        }

        #region Selection 

        /// <summary>
        /// Selects an object and add a feedback for users.
        /// </summary>
        public void Select(bool showInHierarchy = false)
        {
            if (isSelected)
                return;

            if (this != SceneGraphPanel.Instance)
                SceneGraphPanel.Instance.UnSelect();

            SketchAPI.AddObjectToSelection(this);

            UnPreviewHighlight();
            Highlight(this, true);

            if (label != null)
                label.style.color = selectedColor;

            isSelected = true;

            if (showInHierarchy)
                ShowInHierarchy();
        }

        /// <summary>
        /// Unselects an object and remove the feebback for users.
        /// </summary>
        public void UnSelect(bool modifiySketchAPI = true)
        {
            if (!isSelected)
                return;

            isSelected = false;

            if (modifiySketchAPI)
                SketchAPI.RemoveObjectFromSelection(this);

            UnHighlight(this, true);


            if (label != null)//Label can be null if the UI has not been generated.
            {
                if (type == GraphPanelType.Scene)
                    label.style.color = Color.white;
                else if (isHidden)
                    label.style.color = hiddenColor;
                else
                    label.style.color = normalColor;
            }
        }

        /// <summary>
        /// Shows the elment in the scene hierarchy.
        /// </summary>
        public void ShowInHierarchy()
        {
            InspectorPanel inspector = UIManager.Instance.inspectorPanel;

            if (inspector.IsElementVisible(this))
            {
                inspector.FocusOnElement(this);
            }
            else
            {
                var parents = new List<AssetGraphPanel>();
                AssetGraphPanel p = parent;
                while (p != null)
                {
                    parents.Add(p);
                    p = p.parent;
                }

                for (int i = parents.Count - 1; i >= 0; i--)
                {
                    parents[i].OpenFoldout();
                }
                inspector.FocusOnElement(this);
            }
        }

        #region Highlight

        /// <summary>
        /// Highlight the object
        /// </summary>
        /// <param name="panel"></param>
        /// <param name="applyModificationToChildren">if true, highlight its children</param>
        protected void Highlight(AssetGraphPanel panel, bool applyModificationToChildren = false)
        {
            if (panel.renderer != null)
            {
                panel.renderer.Highlight();
            }

            if (applyModificationToChildren)
            {
                foreach (AssetGraphPanel child in panel.children)
                {
                    Highlight(child, true);
                }
            }
        }

        /// <summary>
        /// Unhighlights the object
        /// </summary>
        /// <param name="panel"></param>
        /// <param name="applyModificationToChildren">if true, unhighlight its children</param>
        protected void UnHighlight(AssetGraphPanel panel, bool applyModificationToChildren = false)
        {
            if (panel.renderer != null)
            {
                panel.renderer.UnHighlight();
            }

            if (applyModificationToChildren)
            {
                foreach (AssetGraphPanel child in panel.children)
                {
                    UnHighlight(child, true);
                }
            }

        }

        /// <summary>
        /// Applies a preview material to this object
        /// </summary>
        /// <param name="applyModificationToChildren"></param>
        public void PreviewHighlight(bool applyModificationToChildren = false)
        {
            if (label != null) //Label can be null if the UI has not been generated.
            {
                if (isHidden)
                    label.style.color = hiddenColor;
                else
                    label.style.color = previewColor;
            }

            PreviewHighlight(this, applyModificationToChildren);
        }

        /// <summary>
        /// Remove the preview material added before to this object.
        /// </summary>
        /// <param name="applyModificationToChildren"></param>
        public void UnPreviewHighlight(bool applyModificationToChildren = false)
        {
            if (label != null && !isSelected) //Label can be null if the UI has not been generated.
                label.style.color = normalColor;

            UnPreviewHighlight(this, applyModificationToChildren);
        }

        private void PreviewHighlight(AssetGraphPanel panel, bool applyModificationToChildren = false)
        {
            panel.renderer?.Preview();

            if (applyModificationToChildren)
            {
                foreach (AssetGraphPanel child in panel.children)
                {
                    PreviewHighlight(child, true);
                }
            }
        }

        private void UnPreviewHighlight(AssetGraphPanel panel, bool applyModificationToChildren = false)
        {
            panel.renderer?.UnPreview();

            if (applyModificationToChildren)
            {
                foreach (AssetGraphPanel child in panel.children)
                {
                    UnPreviewHighlight(child, true);
                }
            }
        }

        #endregion

        #endregion

        #region Getter/Setter

        public string GetName()
        {
            return nameOfAssociatedAsset;
        }

        public void SetName(string name)
        {
            nameOfAssociatedAsset = name;
            if (label != null)
                label.text = nameOfAssociatedAsset;
        }

        public AssetGraphPanel GetParent()
        {
            return parent;
        }

        public List<AssetGraphPanel> GetChildren()
        {
            return children;
        }

        public int GetPositionInParentList()
        {
            if (parent == null)
            {
                return 0;
            }
            else
            {
                return parent.children.IndexOf(this);
            }
        }

        /// <summary>
        /// Removes a panel from the scene.
        /// </summary>
        public virtual void Remove()
        {
            if (parent != null)
            {
                parent.children.Remove(this);
            }

            if (isSelected)
            {
                UnSelect(true);
            }

            UIManager.Instance?.inspectorPanel.RemoveAssetsToHierarchy(false, this);
            CloseFolderRecursively(this);
            UIManager.Instance.inspectorPanel.RefreshHierarchyList();
            renderer?.Clear();
            Components?.Clear();
        }

        /// <summary>
        /// Adds a new child and displays it at the rigth place
        /// </summary>
        /// <param name="newItem"></param>
        /// <param name="position"></param>
        public void AddChild(AssetGraphPanel newItem, int position = -1)
        {
            if ((newItem.asset as TwinAsset) && (newItem.asset as TwinAsset).isHidden)
            {
                return;
            }
            if (children.Contains(newItem)) //It means the newItem does not change its parent but only its position within.
            {
                if (newItem.GetPositionInParentList() == position)
                    return;

                children.Remove(newItem);

                if (position >= 0 && position <= children.Count)
                {
                    children.Insert(position, newItem);
                }
                else
                {
                    position = 0;
                    children.Insert(0, newItem);
                }
            }
            else //newItem changes its parent.
            {
                newItem.GetParent()?.RemoveChild(newItem);
                newItem.parent = this;

                if (position < 0 || position >= children.Count)
                {
                    children.Add(newItem);
                }
                else
                {
                    children.Insert(position, newItem);
                }

                //if the foldout is opened, display it in the hierarchy
                if (isFoldoutOpen)
                {
                    if (type == GraphPanelType.Scene && newItem.type == GraphPanelType.Part)
                    {
                        //Do nothing, a part in the root will never be added in the hierarchy.
                    }
                    else
                    {
                        UIManager.Instance.inspectorPanel.AddAssetsToHierarchy(true, this, position, newItem);
                    }
                }

                if (children.Count == 1)
                {
                    openCloseButton?.AddToClassList("arrowRightBck");
                }
            }

            if (SketchAPI.IsSaveLoading || SketchAPI.IsSaveDiffLoading)
                return;

            if (newItem.type == GraphPanelType.Part)
            {
                if (type == GraphPanelType.Product && isLoading)
                    return;
                else if (type == GraphPanelType.Part)
                {
                    AssetGraphPanel productPanel = UIManager.Instance.inspectorPanel.FindPanel((GetData() as GenericPart).Product.id);

                    if (productPanel != null && productPanel.isLoading)
                        return;
                }
            }

            OpenFoldout(true);
        }

        public void RemoveChild(AssetGraphPanel item)
        {
            children.Remove(item);

            CloseFolderRecursively(item);

            if (isFoldoutOpen)
            {
                if (type == GraphPanelType.Scene && item.type == GraphPanelType.Part)
                {
                    //Do nothing, a part in the root was not added in the hierarchy.
                }
                else
                {
                    UIManager.Instance.inspectorPanel.RemoveAssetsToHierarchy(false, item);
                    UIManager.Instance.inspectorPanel.RefreshHierarchyList();
                }
            }
            if (children.Count == 0)
            {
                isFoldoutOpen = false;
            }
        }

        public int GetNumberOfParents()
        {
            int nb = 0;
            AssetGraphPanel tempParent = parent;
            while (tempParent != null)
            {
                tempParent = tempParent.parent;
                nb++;
            }

            return nb;
        }

        public void FocusToRename()
        {
            label.style.display = DisplayStyle.None;
            TextField itemChangeNameInput = currentFoldout.Q<TextField>("itemChangeNameInput");
            itemChangeNameInput.value = GetName();
            itemChangeNameInput.style.display = DisplayStyle.Flex;

            itemChangeNameInput.Focus();
        }

        /// <summary>
        /// If the object is an empty, returns a Bounds with a size of (0, 0, 0);
        /// </summary>
        /// <param name="recursive">If true, retruns a bounds wich encapsulates all children's bounds.</param>
        /// <returns></returns>
        public Bounds GetBounds(bool recursive = false)
        {
            if (recursive)
            {
                Bounds tempBounds;
                if (renderer == null)
                {
                    tempBounds = new Bounds(transform.position, Vector3.zero);
                }
                else
                {
                    tempBounds = renderer.GetBounds();
                }

                foreach (AssetGraphPanel child in children)
                {
                    Bounds childBounds = child.GetBounds(true);
                    if (childBounds.size != Vector3.zero)
                    {
                        if (tempBounds.size == Vector3.zero)
                        {
                            tempBounds = childBounds;
                        }
                        else
                        {
                            tempBounds.Encapsulate(childBounds);
                        }
                    }
                }

                return tempBounds;
            }
            else
            {
                if (renderer == null)
                {
                    return new Bounds(transform.position, Vector3.zero);
                }
                else
                {
                    return renderer.GetBounds();
                }
            }
        }

        /// <summary>
        /// Retuns a TwinAsset or a GenericPart. Can be null if the panel is the SceneGraphPanel
        /// </summary>
        /// <returns></returns>
        public AbstractAsset GetData()
        {
            return asset;
        }

        #region Degree of Freedom

        /// <summary>
        /// Returns a vector containing if each position axis is modifiable.
        /// </summary>
        /// <returns>The vector (x,y,z) with 0 (not available) or 1 (available).</returns>
        public Vector3 GetDOFTranslation()
        {
            if (this is SceneGraphPanel)
                return Vector3.zero;
            else
                return asset.IsTransformPositionModifiable();
        }

        /// <summary>
        /// Returns a vector containing if each rotation axis is modifiable.
        /// </summary>
        /// <returns>The vector (x,y,z) with 0 (not available) or 1 (available).</returns>
        public Vector3 GetDOFRotation()
        {
            if (this is SceneGraphPanel)
                return Vector3.zero;
            else
                return asset.IsTransformRotationModifiable();
        }

        /// <summary>
        /// Returns a boolean containing if the scale is modifiable.
        /// </summary>
        /// <returns>if the scale is modifiable or not.</returns>
        public bool GetDOFScale()
        {
            if (this is SceneGraphPanel)
                return false;
            else
                return asset.IsTransformScaleModifiable();
        }

        #endregion

        #endregion

        #region Manage UI

        /// <summary>
        /// Asks the SketchAPI to hide/show an object.
        /// Shows the object if it was hiddend. Does the contrary if it was shown.
        /// </summary>
        public void ToggleHide()
        {
            if (isHidden)
                SketchAPI.Show(this);
            else
                SketchAPI.Hide(this);
        }

        /// <summary>
        /// Hides the object.
        /// </summary>
        public void Hide()
        {
            isHidden = true;

            if (!isSelected)
            {
                if (label != null)
                    label.style.color = hiddenColor;
            }

            //Hides the preview model
            renderer?.Display(false); //for instance renderer can be null or an empty product

            hideToggleBtn?.RemoveFromClassList("eyeBck");
        }

        /// <summary>
        /// Shows the object
        /// </summary>
        public void Show()
        {
            isHidden = false;

            if (!isSelected)
            {
                if (label != null)
                    label.style.color = normalColor;
            }

            //Show the preview model
            renderer?.Display(true, IsIsolated);

            hideToggleBtn?.AddToClassList("eyeBck");
        }

        /// <summary>
        /// Opens the foldout. Generates the children foldouts if they were not generated before.
        /// </summary>
        public virtual void OpenFoldout(bool force = false)
        {
            if (type == GraphPanelType.Scene)
                CurrentFoldout.style.display = DisplayStyle.Flex;

            if ((force) || (children.Count > 0 && isFoldoutOpen == false))
            {
                CloseFolderRecursively(this); // Will delete the current entry if the folder was already opened to update the content.

                isFoldoutOpen = true;

                OpenFoldoutRecursively(this);

                UIManager.Instance.inspectorPanel.RefreshHierarchyList();
            }
        }

        protected void OpenFoldoutRecursively(AssetGraphPanel panel)
        {
            if (panel.children.Count > 0 && panel.isFoldoutOpen)
            {
                UIManager.Instance.inspectorPanel.AddAssetsToHierarchy(false, panel, 0, panel.children.ToArray());
                foreach (AssetGraphPanel child in panel.children)
                {
                    OpenFoldoutRecursively(child);
                }
            }
        }

        public virtual void CloseFoldout()
        {
            if (type == GraphPanelType.Scene)
                CurrentFoldout.style.display = DisplayStyle.None;

            UIManager.Instance.inspectorPanel.RemoveAssetsToHierarchy(false, children.ToArray());

            CloseFolderRecursively(this);

            isFoldoutOpen = false;

            UIManager.Instance.inspectorPanel.RefreshHierarchyList();
        }

        /// <summary>
        /// When a folder is close, all the children must also be removed from the hierarchy but their status isFoldoutOpen is not set to false
        /// to be able to reopen them later when their parents will be opened again.
        /// </summary>
        /// <param name="panel"></param>
        private void CloseFolderRecursively(AssetGraphPanel panel)
        {
            if (panel.children.Count > 0 && panel.isFoldoutOpen)
            {
                foreach (AssetGraphPanel child in panel.children)
                {
                    CloseFolderRecursively(child);
                    UIManager.Instance.inspectorPanel.RemoveAssetsToHierarchy(false, child);
                }
            }
        }

        #endregion

        #region Components

        /// <summary>
        /// Add a component.
        /// </summary>
        /// <param name="component"></param>
        public void AddComponent(AbstractComponent component)
        {
            Components.Add(component.id, component);

            if (component is MaterialIsolated)
            {
                IsIsolated = true;
                renderer?.MakeObjectSelectable(false);
            }

            if (component is AbstractMaterialComponent material)
            {
                ChangeMaterial(material.GetMaterials());
            }
        }

        /// <summary>
        /// Remove a component from componentsInspector and delete its UI in the inspector
        /// </summary>
        /// <param name="componentId"> id of the component to remove</param>
        public void RemoveComponent(int componentId)
        {
            if (!Components.ContainsKey(componentId))
            {
                Debug.LogError("Try to remove a component which does not exist");
                return;
            }

            AbstractComponent componentRemoved = Components[componentId];

            if (componentRemoved is MaterialIsolated)
            {
                IsIsolated = false;
                renderer?.MakeObjectSelectable(true);
            }

            if (componentRemoved is AbstractMaterialComponent material)
            {
                ChangeMaterial(material.GetMaterials());
            }

            Components.Remove(componentId);
        }

        /// <summary>
        /// Applies a newMatrerial to the preview model.
        /// </summary>
        /// <param name="newMaterial"></param>
        public void ChangeMaterial(List<MaterialOverrider> newMaterial)
        {
            if (renderer == null) //It happens when a new material is added
            {
                hasNewMaterialNotApplied = true;
            }
            else
            {
                renderer.SetMaterialsOverrider(newMaterial);
            }

            materials = newMaterial;
        }

        public void ApplyStoredMaterial()
        {
            renderer?.SetMaterialsOverrider(materials);
            hasNewMaterialNotApplied = false;
        }

        #endregion

        #region Datasources

        public void AddDataSource(DataSource data)
        {
            if (!DataSources.ContainsKey(data.id))
            {
                DataSources.Add(data.id, data);
                if (dataSourceButton != null)
                    dataSourceButton.style.display = DisplayStyle.Flex;
            }
            else
            {
                Debug.LogError("A data source with the same name is already owned by " + GetName());
            }
        }

        public void RemoveDataSource(int id)
        {
            if (DataSources.ContainsKey(id))
            {
                DataSources.Remove(id);
                if (DataSources.Count == 0)
                    dataSourceButton.style.display = DisplayStyle.None;
            }
            else
            {
                Debug.LogError("A data source is removed but " + GetName() + " does not owed it");
            }
        }

        #endregion

        #region IDragForAssetInput

        public (string name, Texture2D preview) GetDescription()
        {
            return (GetName(), AssetExplorerResource.FindIcon("3DModel"));
        }

        public static (int assetId, int productId, string partName) GetAssetIdentifiers(AssetGraphPanel asset)
        {
            int assetId = -1, productId = -1;
            string partName = string.Empty;

            if (asset == null)
                return (assetId, productId, partName);

            switch (asset.type)
            {
                case GraphPanelType.Part:
                    productId = (asset.GetData() as GenericPart).Product.id;
                    partName = asset.GetName();
                    break;
                case GraphPanelType.Scene:
                case GraphPanelType.Product:
                case GraphPanelType.TwinAsset:
                    assetId = asset.Id;
                    break;
                default:
                    break;
            }

            return (assetId, productId, partName);
        }

        #endregion

        #endregion
    }
}


