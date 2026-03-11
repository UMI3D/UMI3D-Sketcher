using DigitalTwinMaker.Inspector;
using DigitalTwinMaker.Scene;
using DigitalTwinMaker.Viewport;
using System.Collections.Generic;
using System.Linq;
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

        public AssetGraphPanel(Transform transform)
        {
            this.transform = transform;
        }

        private AbstractViewportRenderer renderer;
        public AbstractViewportRenderer Renderer
        {
            get => this.renderer;
            set
            {
                this.renderer = value;
                if (this.isSelected)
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
        public virtual Vector3 Position => this.asset.Position;
        public virtual Vector3 Scale => this.asset.Scale;
        public virtual Vector3 Rotation => this.asset.Rotation;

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

        public StyleColor normalColor = new(new Color(.56f, .56f, .56f));
        public StyleColor selectedColor = new(new Color(1, 0.66f, .16f));
        public StyleColor hiddenColor = new(new Color(.45f, .45f, .45f));
        public StyleColor previewColor = new(new Color(0.78f, 01, 1));

        //Hierarchy foldout
        private Button hideToggleBtn;
        private Button openCloseButton;
        private Button dataSourceButton;

        private Label label;
        public Label Label
        {
            get => this.label;
            set => this.label = value;
        }

        private VisualElement currentFoldout;
        public VisualElement CurrentFoldout
        {
            get => this.currentFoldout;
            set
            {
                this.currentFoldout = value;
                if (value != null)
                {
                    this.openCloseButton = this.currentFoldout.Q<Button>("exploreToggle");
                    if (this.type != GraphPanelType.Scene)
                        Debug.Assert(this.openCloseButton != null);
                    this.label = this.currentFoldout.Q<Label>("itemName");
                    this.hideToggleBtn = this.currentFoldout.Q<Button>("hideToggle");
                    this.dataSourceButton = this.currentFoldout.Q<Button>("dataSourceButton");
                }
                else
                {
                    this.openCloseButton = null;
                    this.label = null;
                    this.hideToggleBtn = null;
                    this.dataSourceButton = null;
                }
            }
        }

        #endregion

        #endregion

        #region Methods

        public AssetGraphPanel(AbstractAsset asset)
        {
            this.children = new List<AssetGraphPanel>();

            this.asset = asset;

            if (asset is GenericPart)
            {
                this.type = GraphPanelType.Part;
            }
            else if (asset is GenericProduct)
            {
                this.type = GraphPanelType.Product;
                this.isLoading = true;
            }
            else if (asset is TwinAsset)
                this.type = GraphPanelType.TwinAsset;
            else if (asset is SceneNode)
            {
                this.type = GraphPanelType.Scene;
                this.isFoldoutOpen = true;
            }

            this.nameOfAssociatedAsset = asset.Name;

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

            this.transform = asset.transform;

            this.connectorName = "";
            this.Id = asset.id;
        }

        public AssetGraphPanel(string name, int id)
        {
            this.children = new List<AssetGraphPanel>();

            this.nameOfAssociatedAsset = name;

            this.Id = id;
        }

        #region Selection 

        /// <summary>
        /// Selects an object and add a feedback for users.
        /// </summary>
        public void Select(bool showInHierarchy = false)
        {
            if (this.isSelected)
                return;

            if (this != SceneGraphPanel.Instance)
                SceneGraphPanel.Instance.UnSelect();

            SketchAPI.AddObjectToSelection(this);

            UnPreviewHighlight();
            Highlight(this, true);

            if (this.label != null)
                this.label.style.color = this.selectedColor;

            this.isSelected = true;

            if (showInHierarchy)
                ShowInHierarchy();
        }

        /// <summary>
        /// Unselects an object and remove the feebback for users.
        /// </summary>
        public void UnSelect(bool modifiySketchAPI = true)
        {
            if (!this.isSelected)
                return;

            this.isSelected = false;

            if (modifiySketchAPI)
                SketchAPI.RemoveObjectFromSelection(this);

            UnHighlight(this, true);

            if (this.label != null)//Label can be null if the UI has not been generated.
            {
                if (this.type == GraphPanelType.Scene)
                    this.label.style.color = Color.white;
                else if (this.isHidden)
                    this.label.style.color = this.hiddenColor;
                else
                    this.label.style.color = this.normalColor;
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
                AssetGraphPanel p = this.parent;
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
            panel.Renderer?.Highlight();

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
            panel.Renderer?.UnHighlight();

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
            if (this.label != null) //Label can be null if the UI has not been generated.
            {
                if (this.isHidden)
                    this.label.style.color = this.hiddenColor;
                else
                    this.label.style.color = this.previewColor;
            }

            PreviewHighlight(this, applyModificationToChildren);
        }

        /// <summary>
        /// Remove the preview material added before to this object.
        /// </summary>
        /// <param name="applyModificationToChildren"></param>
        public void UnPreviewHighlight(bool applyModificationToChildren = false)
        {
            if (this.label != null && !this.isSelected) //Label can be null if the UI has not been generated.
                this.label.style.color = this.normalColor;

            UnPreviewHighlight(this, applyModificationToChildren);
        }

        private void PreviewHighlight(AssetGraphPanel panel, bool applyModificationToChildren = false)
        {
            panel.Renderer?.Preview();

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
            panel.Renderer?.UnPreview();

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
            return this.nameOfAssociatedAsset;
        }

        public void SetName(string name)
        {
            this.nameOfAssociatedAsset = name;
            if (this.label != null)
                this.label.text = this.nameOfAssociatedAsset;
        }

        public AssetGraphPanel GetParent()
        {
            return this.parent;
        }

        public List<AssetGraphPanel> GetChildren()
        {
            return this.children;
        }

        public int GetPositionInParentList()
        {
            if (this.parent == null)
            {
                return 0;
            }
            else
            {
                return this.parent.children.IndexOf(this);
            }
        }

        /// <summary>
        /// Removes a panel from the scene.
        /// </summary>
        public virtual void Remove()
        {
            this.parent?.children.Remove(this);

            if (this.isSelected)
            {
                UnSelect(true);
            }

            UIManager.Instance?.inspectorPanel.RemoveAssetsToHierarchy(false, this);
            CloseFolderRecursively(this);
            UIManager.Instance.inspectorPanel.RefreshHierarchyList();
            this.Renderer?.Clear();
            this.Components?.Clear();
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

            if (this.children.Contains(newItem)) //It means the newItem does not change its parent but only its position within.
            {
                if (newItem.GetPositionInParentList() == position)
                    return;

                this.children.Remove(newItem);

                if (position >= 0 && position <= this.children.Count)
                {
                    this.children.Insert(position, newItem);
                }
                else
                {
                    this.children.Insert(0, newItem);
                }
            }
            else //newItem changes its parent.
            {
                newItem.GetParent()?.RemoveChild(newItem);
                newItem.parent = this;

                if (position < 0 || position >= this.children.Count)
                {
                    this.children.Add(newItem);
                }
                else
                {
                    this.children.Insert(position, newItem);
                }

                //if the foldout is opened, display it in the hierarchy
                if (this.isFoldoutOpen)
                {
                    if (this.type == GraphPanelType.Scene && newItem.type == GraphPanelType.Part)
                    {
                        //Do nothing, a part in the root will never be added in the hierarchy.
                    }
                    else
                    {
                        UIManager.Instance.inspectorPanel.AddAssetsToHierarchy(true, this, position, newItem);
                    }
                }

                if (this.children.Count == 1)
                {
                    this.openCloseButton?.AddToClassList("arrowRightBck");
                }
            }

            if (SketchAPI.IsSaveLoading || SketchAPI.IsSaveDiffLoading)
                return;

            if (newItem.type == GraphPanelType.Part)
            {
                if (this.type == GraphPanelType.Product && this.isLoading)
                    return;
                else if (this.type == GraphPanelType.Part)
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
            this.children.Remove(item);

            CloseFolderRecursively(item);

            if (this.isFoldoutOpen)
            {
                if (this.type == GraphPanelType.Scene && item.type == GraphPanelType.Part)
                {
                    //Do nothing, a part in the root was not added in the hierarchy.
                }
                else
                {
                    UIManager.Instance.inspectorPanel.RemoveAssetsToHierarchy(false, item);
                    UIManager.Instance.inspectorPanel.RefreshHierarchyList();
                }
            }

            if (this.children.Count == 0)
            {
                this.isFoldoutOpen = false;
            }
        }

        public int GetNumberOfParents()
        {
            int nb = 0;
            AssetGraphPanel tempParent = this.parent;
            while (tempParent != null)
            {
                tempParent = tempParent.parent;
                nb++;
            }

            return nb;
        }

        public void FocusToRename()
        {
            this.label.style.display = DisplayStyle.None;
            TextField itemChangeNameInput = this.currentFoldout.Q<TextField>("itemChangeNameInput");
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
                if (this.Renderer == null)
                {
                    tempBounds = new Bounds(this.transform.position, Vector3.zero);
                }
                else
                {
                    tempBounds = this.Renderer.GetBounds();
                }

                foreach (AssetGraphPanel child in this.children)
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
                if (this.Renderer == null)
                {
                    return new Bounds(this.transform.position, Vector3.zero);
                }
                else
                {
                    return this.Renderer.GetBounds();
                }
            }
        }

        /// <summary>
        /// Retuns a TwinAsset or a GenericPart. Can be null if the panel is the SceneGraphPanel
        /// </summary>
        /// <returns></returns>
        public AbstractAsset GetData()
        {
            return this.asset;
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
                return this.asset.IsTransformPositionModifiable();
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
                return this.asset.IsTransformRotationModifiable();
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
                return this.asset.IsTransformScaleModifiable();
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
            if (this.isHidden)
                SketchAPI.Show(this);
            else
                SketchAPI.Hide(this);
        }

        /// <summary>
        /// Hides the object.
        /// </summary>
        public void Hide()
        {
            this.isHidden = true;

            if (!this.isSelected)
            {
                if (this.label != null)
                    this.label.style.color = this.hiddenColor;
            }

            //Hides the preview model
            this.Renderer?.Display(false); //for instance renderer can be null or an empty product

            this.hideToggleBtn?.RemoveFromClassList("eyeBck");
        }

        /// <summary>
        /// Shows the object
        /// </summary>
        public void Show()
        {
            this.isHidden = false;

            if (!this.isSelected)
            {
                if (this.label != null)
                    this.label.style.color = this.normalColor;
            }

            //Show the preview model
            this.Renderer?.Display(true, this.IsIsolated);

            this.hideToggleBtn?.AddToClassList("eyeBck");
        }

        /// <summary>
        /// Opens the foldout. Generates the children foldouts if they were not generated before.
        /// </summary>
        public virtual void OpenFoldout(bool force = false)
        {
            if (this.type == GraphPanelType.Scene)
                this.CurrentFoldout.style.display = DisplayStyle.Flex;

            if (force || (this.children.Count > 0 && this.isFoldoutOpen == false))
            {
                CloseFolderRecursively(this); // Will delete the current entry if the folder was already opened to update the content.

                this.isFoldoutOpen = true;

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
            if (this.type == GraphPanelType.Scene)
                this.CurrentFoldout.style.display = DisplayStyle.None;

            UIManager.Instance.inspectorPanel.RemoveAssetsToHierarchy(false, this.children.ToArray());

            CloseFolderRecursively(this);

            this.isFoldoutOpen = false;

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
            this.Components.Add(component.id, component);

            if (component is MaterialIsolated)
            {
                this.IsIsolated = true;
                this.Renderer?.MakeObjectSelectable(false);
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
            if (!this.Components.ContainsKey(componentId))
            {
                Debug.LogError("Try to remove a component which does not exist");
                return;
            }

            AbstractComponent componentRemoved = this.Components[componentId];

            if (componentRemoved is MaterialIsolated)
            {
                this.IsIsolated = false;
                this.Renderer?.MakeObjectSelectable(true);
            }

            if (componentRemoved is AbstractMaterialComponent material)
            {
                ChangeMaterial(material.GetMaterials());
            }

            this.Components.Remove(componentId);
        }

        /// <summary>
        /// Applies a newMatrerial to the preview model.
        /// </summary>
        /// <param name="newMaterial"></param>
        public void ChangeMaterial(List<MaterialOverrider> newMaterial)
        {
            if (this.Renderer == null) //It happens when a new material is added
            {
                this.hasNewMaterialNotApplied = true;
            }
            else
            {
                this.Renderer.SetMaterialsOverrider(newMaterial);
            }

            this.materials = newMaterial;
        }

        public void ApplyStoredMaterial()
        {
            this.Renderer?.SetMaterialsOverrider(this.materials);
            this.hasNewMaterialNotApplied = false;
        }

        #endregion

        #region Datasources

        public void AddDataSource(DataSource data)
        {
            if (!this.DataSources.ContainsKey(data.id))
            {
                this.DataSources.Add(data.id, data);
                if (this.dataSourceButton != null)
                    this.dataSourceButton.style.display = DisplayStyle.Flex;
            }
            else
            {
                Debug.LogError("A data source with the same name is already owned by " + GetName());
            }
        }

        public void RemoveDataSource(int id)
        {
            if (this.DataSources.ContainsKey(id))
            {
                this.DataSources.Remove(id);
                if (this.DataSources.Count == 0)
                    this.dataSourceButton.style.display = DisplayStyle.None;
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

        private void LoadPreviewModel(Renderer[] pNewRenderers)
        {
            if (pNewRenderers.Length == 1)
            {
                Renderer newRenderer = pNewRenderers.First();
                Debug.Assert(newRenderer != null);

                this.renderer = newRenderer.materials.Length == 1 && newRenderer.materials[0].shader.name == "Custom/Billboard"
                    ? new Simple2DViewportRenderer(newRenderer, this)
                    : new SimpleViewportRenderer(newRenderer, this);
            }
            else if (pNewRenderers.Length >= 1)
                this.renderer = new MultiViewportRenderer(pNewRenderers.ToList(), this);
            else
                SketchAPI.Log("No renderer found in " + GetName(), LOG_SEVERITY.Medium);

            PlayAPI.OnPreviewLoaded(GetData());

            if (this.hasNewMaterialNotApplied)
                ApplyStoredMaterial();
        }

        public void LoadPreviewModel(GameObject pNewPreview, bool pSearchRenderersInChildren)
        {
            if (pNewPreview == null)
                return;

            this.Renderer?.Clear();

            Renderer[] newRenderers = pSearchRenderersInChildren
                ? pNewPreview.GetComponentsInChildren<Renderer>(true)
                : pNewPreview.GetComponents<Renderer>();
            LoadPreviewModel(newRenderers);

            this.Renderer.ObjectPreview = pNewPreview;
        }

        public void LoadPreviewModel(AbstractAsset pAsset, bool pSearchRenderersInChildren)
        {
            if (pAsset == null) 
                return;

            Renderer[] newRenderers = this.type == GraphPanelType.Part
                ? pAsset.GetComponents<Renderer>()
                : pSearchRenderersInChildren ? pAsset.GetComponentsInChildren<Renderer>(true) : pAsset.GetComponents<Renderer>();
            LoadPreviewModel(newRenderers);
        }

        #endregion
    }
}

