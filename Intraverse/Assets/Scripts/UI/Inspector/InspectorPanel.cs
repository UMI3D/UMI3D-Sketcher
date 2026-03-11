using DigitalTwinMaker.Assets;
using DigitalTwinMaker.ComponentInspector;
using DigitalTwinMaker.Connector;
using DigitalTwinMaker.DragAndDrop;
using DigitalTwinMaker.Scene;
using DigitalTwinMaker.UI;
using Dreamtime.inputs;
using Intraverse.GraphEditor.Implementation.Controller;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Security.AccessControl;
using umi3d.cdk;
using umi3d.common;
using umi3d.edk;
using UnityEngine;
using UnityEngine.UIElements;
using static PlayAPI;

namespace DigitalTwinMaker.Inspector
{
    /// <summary>
    /// This class manages the inspector and the hierarchy panels.
    /// </summary>
    public class InspectorPanel
    {
        #region Fields

        private readonly VisualTreeAsset hierarchySceneItem;
        private readonly VisualElement scene;

        #region Inspector Fields

        private readonly VisualElement inspector;
        private VisualElement inspectorInspected;
        private Label inspectorInspectedLabel;
        private Foldout inspectorProductProperties;
        private Foldout inspectorPartProperties;
        private Foldout inspectorTransform;
        private Foldout inspectorIOT;
        private Foldout inspectorIOTThings;
        private VisualElement inspectorSingleObjPropertiesProduct;
        private VisualElement inspectorMultiObjPropertiesProduct;
        private VisualElement inspectorSingleObjPropertiesPart;
        private VisualElement inspectorMultiObjPropertiesPart;
        private readonly VisualElement transformWarning;

        //Inspector Transform
        private CustomVector3Field positionField;
        private CustomVector3Field rotationField;
        private CustomVector3Field scaleField;
        private CustomToggleField isIsolableFieldProduct;
        private CustomToggleField isIsolableFieldPart;
        private CustomToggleField isImmersiveOnlyFieldProduct;
        private CustomToggleField isImmersiveOnlyFieldPart;
        private CustomToggleField traversableFieldProduct;
        private CustomToggleField traversableFieldPart;
        private CustomToggleField blockingInteractionFieldProduct;
        private CustomToggleField blockingInteractionFieldPart;
        private CustomToggleField partOfNavMeshFieldProduct;
        private CustomToggleField partOfNavMeshFieldPart;

        //Components
        private readonly Dictionary<int, AbstractModifierInspector> currentComponentsDisplayedSingleObject = new Dictionary<int, AbstractModifierInspector>();
        //used to display components from several objects
        private readonly Dictionary<Type, List<AbstractModifierInspector>> currentComponentsDisplayedMultiObject = new Dictionary<Type, List<AbstractModifierInspector>>();

        #endregion

        #region Hierarchy Fields

        //Hierarchy data
        private readonly Dictionary<int, AssetGraphPanel> currentGraphPanels = new Dictionary<int, AssetGraphPanel>();

        public IReadOnlyCollection<AssetGraphPanel> AssetGraphPanels => currentGraphPanels.Values;

        // Hierachy UI
        private ListView hierarchyListView;
        private ScrollView hierarchyScrollView;
        private VisualElement hierarchyScrollViewContainer;
        public List<AssetGraphPanel> currentAssetsDisplayed = new List<AssetGraphPanel>();

        //Custom Hierarchy (used for research and layers) UI
        private CustomHierarchy customHierarchy;

        //Search Field
        private Button searchBtn;
        private TextField searchField;

        //Layer Selection Menu
        private Label currentLayerDisplayLabel;
        private LayerGraphPanel currentLayerSelected = null;
        private Button layerSelectionMenuButton;
        private ScrollView layersSelectionMenu;
        private Button layerSelectionScene;
        private bool wasSceneSelectedBefore = true;
        private readonly Dictionary<int, LayerGraphPanel> layers = new Dictionary<int, LayerGraphPanel>();

        private HashSet<IHierarchySearchStrategy> searchStartegies = new();

        #endregion

        //Multi modification
        private bool isMultiSelectionCurrentlyPerformed = false;
        private readonly List<AssetGraphPanel> assetsModified = new List<AssetGraphPanel>(); // stores assets modified during the multiselection.
        private bool hasMutliSelectionReceivedANewComponent = false;
        private AbstractComponent componentModified;

        //Multi selection
        private AssetGraphPanel lastAssetClicked = null;

        #endregion

        #region Methods
        public InspectorPanel(VisualElement root, VisualTreeAsset hierarchySceneItem, VisualElement sceneFoldout, VisualElement inspector)
        {
            this.hierarchySceneItem = hierarchySceneItem;
            this.scene = sceneFoldout;
            this.inspector = inspector.Q<VisualElement>("inspectorContainer");

            inspector.Q<VisualElement>("inspectorFooter").style.display = DisplayStyle.None;

            transformWarning = inspector.Q<VisualElement>("transformWarning");
            UIManager.SetVisible(transformWarning, false);

            BindInspector();
            BindHierarchy(root);

            SketchAPI.OnReset += ResetProject;
            SketchAPI.OnLoadFinished += (projetType) => hierarchyListView.Rebuild(); // Only to prevent a bug : hierarchy not totally displayed when a new project is opened ...

            SketchAPI.OnAssetAdded += OnAssetAdded;
            SketchAPI.OnAssetComponentAdded += OnAssetComponentAdded;
            SketchAPI.OnAssetComponentRemoved += OnAssetComponentRemoved;
            SketchAPI.OnAssetPositionAsChildModified += OnAssetPositionAsChildModified;
            SketchAPI.OnAssetLabelModified += OnAssetLabelModified;
            SketchAPI.OnAssetAlwaysVisibleModified += OnAssetAlwaysVisibleModified;
            SketchAPI.OnAssetFailedToLoadModified += OnAssetFailedToLoadModified;
            SketchAPI.OnAssetPositionModified += OnAssetPositionModified;
            SketchAPI.OnAssetRotationModified += OnAssetRotationModified;
            SketchAPI.OnAssetScaleModified += OnAssetScaleModified;
            SketchAPI.OnAssetImmersiveOnlyModified += OnAssetImmersiveOnlyModified;
            SketchAPI.OnAssetTraversableModified += OnAssetTraversableModified;
            SketchAPI.OnAssetBlockingInteractionModified += OnAssetBlockingInteractionModified;
            SketchAPI.OnAssetPartOfNavMeshModified += OnAssetPartOfNavMeshModified;
            SketchAPI.OnAssetVisibleModified += OnAssetVisibleModified;
            SketchAPI.OnAssetMaterialOverrideStateModified += OnAssetMaterialOverrideStateModified;
            SketchAPI.OnAssetMaterialAdded += OnAssetMaterialAdded;
            SketchAPI.OnAssetMaterialRemoved += OnAssetMaterialRemoved;
            SketchAPI.OnAssetPositionTransformModifiableModified += OnAssetPositionTransformModifiableModified;
            SketchAPI.OnAssetRotationTransformModifiableModified += OnAssetRotationTransformModifiableModified;
            SketchAPI.OnAssetScaleTransformModifiableModified += OnAssetScaleTransformModifiableModified;
            SketchAPI.OnAssetAddChild += OnAssetAddChild;
            SketchAPI.OnAssetRemoveChild += OnAssetRemoveChild;
            SketchAPI.OnAssetParentChanged += OnAssetParentChanged;
            SketchAPI.OnAssetDataSourceAdded += OnAssetDataSourceAdded;
            SketchAPI.OnAssetDataSourceRemoved += OnAssetDataSourceRemoved;
            SketchAPI.OnAssetConnectorModified += OnAssetConnectorModified;
            SketchAPI.OnProductFullyLoaded += OnProductFullyLoaded;
            SketchAPI.OnAssetRemoved += OnAssetRemoved;

            SketchAPI.OnItemAddedToSelection += OpenInspector;
            SketchAPI.OnItemRemovedFromSelection += OpenInspector;
            SketchAPI.NothingIsSelected += CloseInspector;

            SketchAPI.OnComponentModified += ComponentModified;

            SketchAPI.OnMultiEditionStart += OnMultiSelectionStart;
            SketchAPI.OnMultiEditionEnd += OnMultiSelectionStop;

            SketchAPI.OnLayerAdded += OnLayerAdded;
            SketchAPI.OnLayerModified += OnLayerModified;
            SketchAPI.OnLayerRemoved += OnLayerRemoved;
        }

        #region Usefull methods

        /// <summary>
        /// Return the id of a listable.
        /// </summary>
        /// <param name="asset"></param>
        /// <returns></returns>
        private int GetParentId(Listable asset)
        {
            if (asset.GetParent() is AbstractAsset a)
                return a.id;

            return -1;
        }

        /// <summary>
        /// Return the panel associated to parentId.
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public AssetGraphPanel FindPanel(int id)
        {
            if (id == SceneGraphPanel.Instance.Id)
                return SceneGraphPanel.Instance;
            else if (currentGraphPanels.ContainsKey(id))
                return currentGraphPanels[id];

            return null;
        }

        #endregion

        #region Hierarchy

        #region Normal Hierarchy

        /// <summary>
        /// Bind the layer selection menu, the delete button and the search input.
        /// </summary>
        /// <param name="root"></param>
        private void BindHierarchy(VisualElement root)
        {
            //Normal hierarchy
            hierarchyListView = root.Q<ListView>();
            hierarchyListView.makeItem = MakeItem;
            hierarchyListView.bindItem = BindItem;

            hierarchyListView.itemsSource = currentAssetsDisplayed;
            hierarchyListView.selectionType = SelectionType.None;
            hierarchyListView.Rebuild();

            hierarchyListView.userData = SceneGraphPanel.Instance;
            hierarchyListView.AddManipulator(new DropManipulator(DragType.LoadModelInHierarchy, DragType.HierarchyReorganization));

            hierarchyScrollView = hierarchyListView.Q<ScrollView>();
            Debug.Assert(hierarchyScrollView != null);
            hierarchyScrollViewContainer = hierarchyListView.Q<VisualElement>("unity-content-container");
            Debug.Assert(hierarchyScrollViewContainer != null);

            //CustomHierarchy
            customHierarchy = new CustomHierarchy(root.Q<ListView>("customHierarchyListView"));

            //Scene foldout
            SceneGraphPanel.Instance.CurrentFoldout = hierarchyListView;

            //Delete objects button
            root.Q<Button>("hierarchyBin").clickable.clicked += () =>
            {
                UIManager.Instance.OpenDeleteObjectsPopUp();
            };

            BindSearchField(root);

            BindLayerSelectionMenu(root);

            //Scene label
            SceneGraphPanel.Instance.Label = currentLayerDisplayLabel;

            root.Q<VisualElement>("hierarchyContent").RegisterCallback<MouseDownEvent>(e =>
            {
                if (e.clickCount == 1)
                {
                    e.StopPropagation();

                    if (e.button == 0 && !InputManager.Instance.GetControl() && !InputManager.Instance.GetShift())
                    {
                        SketchAPI.UnSelectAll();
                    }
                    else if (e.button == 1)
                    {
                        if (customHierarchy.IsVisible())
                            ContextualMenu.Instance.OpenMenu(false);
                        else
                            ContextualMenu.Instance.OpenMenu(true);
                    }
                }
            });
        }

        private void BindSearchField(VisualElement root)
        {
            searchBtn = root.Q<Button>("searchHierarchy");
            searchField = root.Q<TextField>("searchHierarchyInput");
            searchField.style.display = DisplayStyle.None;

            searchField.RegisterCallback<FocusInEvent>(e => UIManager.Instance.inputBeingModified.Add(searchField));
            searchField.RegisterCallback<FocusOutEvent>(e => { UIManager.Instance.inputBeingModified.Remove(searchField); });
            searchField.RegisterCallback<NavigationSubmitEvent>(e => { SearchInHierarchy(searchField.value); });

            searchBtn.clickable.clicked += () =>
            {
                CloseLayersSelectionMenu();

                if (searchField.resolvedStyle.display == DisplayStyle.None)
                {
                    searchField.Display();
                }
                else
                {
                    searchField.Hide();
                    searchField.value = "";
                    customHierarchy.Clear();
                    SceneGraphPanel.Instance.OpenFoldout();
                    customHierarchy.SetVisibility(false);
                }
            };

            searchStartegies.Add(new SearchByComponentStrategy());
            searchStartegies.Add(new SearchByOperationStrategy());
            searchStartegies.Add(new SearchByName());
        }

        private void BindLayerSelectionMenu(VisualElement root)
        {
            currentLayerDisplayLabel = root.Q<Label>("currentLayerDisplayLabel");
            VisualElement currentLayerDisplay = root.Q<VisualElement>("currentLayerDisplay");
            currentLayerDisplay.userData = SceneGraphPanel.Instance;
            currentLayerDisplay.AddManipulator(new DropManipulator(DragType.HierarchyReorganization));

            currentLayerDisplayLabel.RegisterCallback<MouseDownEvent>(e =>
            {
                e.StopPropagation();

                if (currentLayerSelected == null)
                {
                    SketchAPI.UnSelectAll();
                    SceneGraphPanel.Instance.Select();
                }
            });

            layersSelectionMenu = root.Q<ScrollView>("layersSelectionMenu");
            layersSelectionMenu.style.display = DisplayStyle.None;

            layerSelectionMenuButton = root.Q<Button>("layersButton");
            layerSelectionMenuButton.clickable.clicked += () =>
            {
                if (layersSelectionMenu.style.display == DisplayStyle.Flex)
                {
                    CloseLayersSelectionMenu();
                }
                else
                {
                    OpenLayersSelectionMenu();
                }
            };

            layerSelectionScene = root.Q<Button>("layerSelectionScene");
            layerSelectionScene.clickable.clicked += () =>
            {
                layersSelectionMenu.style.display = DisplayStyle.None;
                SceneGraphPanel.Instance.OpenFoldout();
                currentLayerDisplayLabel.text = SceneGraphPanel.Instance.GetName();
                currentLayerSelected = null;
            };
        }

        /// <summary>
        /// Returns a new VisualElement to display a new entry in the normal hierarchy
        /// </summary>
        /// <returns></returns>
        private VisualElement MakeItem()
        {
            TemplateContainer newItem = hierarchySceneItem.CloneTree();

            // -------- Add manipulator --------
            VisualElement foldoutLabel = newItem.Q<VisualElement>("foldout");
            foldoutLabel.AddManipulator(new DragManipulator(DragType.HierarchyReorganization, DragType.DragAssetInput));
            foldoutLabel.AddManipulator(new DropManipulator(DragType.LoadModelInHierarchy, DragType.HierarchyReorganization, DragType.AddComponent, DragType.AddThing, DragType.AddGraph));
            foldoutLabel.AddManipulator(new HierarchyAutoOpenFoldoutManipulator());

            VisualElement reorganizationBorder = newItem.Q<VisualElement>("reorganizationBorder");
            reorganizationBorder.AddManipulator(new DropManipulator(DragType.HierarchyReorganization, DragType.LoadModelInHierarchy));

            //--------  BindButton  --------

            //Open close button
            Button openCloseBtn = newItem.Q<Button>("exploreToggle");
            openCloseBtn.clickable.clicked += () =>
            {
                var asset = foldoutLabel.userData as AssetGraphPanel;
                if (asset.GetChildren().Count != 0)
                {
                    if (asset.isFoldoutOpen)
                        asset.CloseFoldout();
                    else
                        asset.OpenFoldout();
                }
            };

            Label itemName = newItem.Q<Label>("itemName");

            // OpenInspectorButton : to rename
            itemName.RegisterCallback<MouseDownEvent>(e =>
            {
                if (PopUpManager.Instance.IsPopUpOpen)
                    return;

                var asset = foldoutLabel.userData as AssetGraphPanel;

                if (e.button == 0 && e.clickCount == 2)
                {
                    asset.FocusToRename();
                }
            });

            // OpenInspectorButton : to select
            itemName.RegisterCallback<MouseUpEvent>((e) =>
            {
                if (PopUpManager.Instance.IsPopUpOpen)
                    return;

                var asset = foldoutLabel.userData as AssetGraphPanel;

                if (e.button == 0)
                {
                    if (e.clickCount == 1)
                    {
                        //e.StopPropagation();
                        if (InputManager.Instance.GetControl())
                        {
                            if (asset.isSelected)
                                asset.UnSelect();
                            else
                                asset.Select();

                            lastAssetClicked = asset;
                        }
                        else if (InputManager.Instance.GetShift())
                        {
                            e.StopPropagation();
                            SketchAPI.UnSelectAll();
                            SelectMultiplePanelsHierarchy(asset);
                        }
                        else
                        {
                            SketchAPI.UnSelectAll();
                            asset.Select();
                            lastAssetClicked = asset;
                        }
                    }
                    else if (e.clickCount == 2)
                    {
                        asset.FocusToRename();
                    }
                }
                else if (e.button == 1)
                {
                    e.StopPropagation();
                    if (e.clickCount == 1)
                    {
                        if (!asset.isSelected)
                        {
                            SketchAPI.UnSelectAll();
                            asset.Select();
                        }
                        ContextualMenu.Instance.OpenMenu(true, asset);
                    }
                }
            });

            //Hide Toggle
            Button hideToggle = newItem.Q<Button>("hideToggle");
            hideToggle.clickable.clicked += () =>
            {
                var asset = hideToggle.userData as AssetGraphPanel;
                asset.ToggleHide();
            };

            TextField itemChangeNameInput = newItem.Q<TextField>("itemChangeNameInput");
            itemChangeNameInput.RegisterCallback<FocusInEvent>(e => UIManager.Instance.inputBeingModified.Add(itemChangeNameInput));
            itemChangeNameInput.RegisterCallback<FocusOutEvent>(e =>
            {
                var asset = foldoutLabel.userData as AssetGraphPanel;
                if (asset.GetName().TrimEnd() != itemChangeNameInput.value)
                {
                    SketchAPI.Rename(asset.GetData(), itemChangeNameInput.value);
                }
                itemName.style.display = DisplayStyle.Flex;
                itemChangeNameInput.style.display = DisplayStyle.None;
                UIManager.Instance.inputBeingModified.Remove(itemChangeNameInput);
            });

            return newItem;
        }

        /// <summary>
        /// Binds a new entry in the normal hierarchy.
        /// </summary>
        /// <param name="element"></param>
        /// <param name="index"></param>
        private void BindItem(VisualElement sceneItem, int index)
        {
            AssetGraphPanel item = currentAssetsDisplayed[index];

            sceneItem.name = "sceneItem";
            Label itemName = sceneItem.Q<Label>("itemName");
            itemName.text = item.GetName();

            if (item.isSelected)
                itemName.style.color = new StyleColor(new Color(1, 0.66f, .16f));
            else if (item.isHidden)
                itemName.style.color = new StyleColor(new Color(.45f, .45f, .45f));
            else
                itemName.style.color = new StyleColor(new Color(.56f, .56f, .56f));


            VisualElement foldoutLabel = sceneItem.Q<VisualElement>("foldout");
            sceneItem.style.paddingLeft = (item.GetNumberOfParents() - 1) * 10;

            var previousPanel = (foldoutLabel.userData as AssetGraphPanel);
            if (previousPanel != null && previousPanel != item)
            {
                previousPanel.CurrentFoldout = null;
            }

            foldoutLabel.userData = item;

            VisualElement reorganizationBorder = sceneItem.Q<VisualElement>("reorganizationBorder");
            reorganizationBorder.userData = item;

            if (item.isFoldoutOpen)
            {
                reorganizationBorder.style.display = DisplayStyle.None;
            }
            else
            {
                reorganizationBorder.style.display = DisplayStyle.Flex;
            }

            if (item.DataSources.Count > 0)
            {
                sceneItem.Q<Button>("dataSourceButton").style.display = DisplayStyle.Flex;

            }
            else
            {
                sceneItem.Q<Button>("dataSourceButton").style.display = DisplayStyle.None;
            }


            //Bind buttons

            //Open close button
            Button openCloseBtn = sceneItem.Q<Button>("exploreToggle");

            openCloseBtn.ClearClassList();
            if (item.GetChildren().Count > 0)
            {
                if (item.isFoldoutOpen)
                {
                    openCloseBtn.AddToClassList("arrowDownBck");
                }
                else
                {
                    openCloseBtn.AddToClassList("arrowRightBck");
                }
            }

            //Hide Toggle
            Button hideToggle = sceneItem.Q<Button>("hideToggle");
            hideToggle.userData = item;

            if (item.isHidden)
                hideToggle.RemoveFromClassList("eyeBck");
            else
                hideToggle.AddToClassList("eyeBck");

            Button dataSourceButton = sceneItem.Q<Button>("dataSourceButton");
            if (item.DataSources.Count > 0)
            {
                dataSourceButton.style.display = DisplayStyle.Flex;
            }

            item.CurrentFoldout = sceneItem;
        }

        /// <summary>
        /// Displays assets in the hierarchy
        /// </summary>
        /// <param name="refresh">if true, refreshes the UI. Sometimes, for performance reasons, it's better to add assets multiple times and then call InspectorPanel.Refresh()</param>
        /// <param name="parent">Assets' parent</param>
        /// <param name="offset">if assets have to be added in a specfic position</param>
        /// <param name="assets"></param>
        public void AddAssetsToHierarchy(bool refresh, AssetGraphPanel parent, int offset, params AssetGraphPanel[] assets)
        {
            int index = 0;

            if (parent != SceneGraphPanel.Instance)
            {
                index = currentAssetsDisplayed.IndexOf(parent);

                if (index + offset + 1 < currentAssetsDisplayed.Count && offset >= 0)
                {
                    for (int i = 0; i < assets.Length; i++)
                    {
                        currentAssetsDisplayed.Insert(index + i + 1 + offset, assets[i]);
                    }
                }
                else
                {
                    for (int i = 0; i < assets.Length; i++)
                    {
                        currentAssetsDisplayed.Add(assets[i]);
                    }
                }
            }
            else
            {
                if (index + offset < currentAssetsDisplayed.Count && offset >= 0)
                {
                    for (int i = 0; i < assets.Length; i++)
                    {
                        currentAssetsDisplayed.Insert(index + i + offset, assets[i]);
                    }
                }
                else
                {
                    for (int i = 0; i < assets.Length; i++)
                    {
                        currentAssetsDisplayed.Add(assets[i]);
                    }
                }
            }

            if (refresh)
            {
                hierarchyListView.Rebuild();
            }
        }

        /// <summary>
        /// Hides assets in the hierarchy
        /// </summary>
        /// <param name="refresh"></param>
        /// <param name="assets"></param>
        public void RemoveAssetsToHierarchy(bool refresh, params AssetGraphPanel[] assets)
        {
            for (int i = 0; i < assets.Length; i++)
            {

                if (currentAssetsDisplayed.Contains(assets[i]))
                    currentAssetsDisplayed.Remove(assets[i]);

                assets[i].CurrentFoldout = null;
            }

            if (refresh)
                hierarchyListView.Rebuild();
        }
        public bool IsAssetAlreadyInHierarchy(AssetGraphPanel asset)
        {
            return currentAssetsDisplayed.Contains(asset);
        }

        /// <summary>
        /// Refreshes the UI (normal hierarchy)
        /// </summary>
        public void RefreshHierarchyList()
        {
            hierarchyListView.Rebuild();
            UIManager.StartCoroutine(RefreshCoroutine());
        }

        /// <summary>
        /// Coroutine required to prevent a <see cref="ListView"/> bug ...
        /// </summary>
        /// <returns></returns>
        private IEnumerator RefreshCoroutine()
        {
            yield return null;
            hierarchyListView.Rebuild();
        }

        /// <summary>
        /// Returns true if the AssetGraphPanel is currently displayed in the scene hierarchy.
        /// </summary>
        /// <param name="panel"></param>
        /// <returns></returns>
        public bool IsElementVisible(AssetGraphPanel panel)
        {
            return currentAssetsDisplayed.Contains(panel);
        }

        /// <summary>
        /// If <paramref name="panel"/> if displayed in the scene hierarchy makes sur it is visible.
        /// </summary>
        /// <param name="panel"></param>
        public void FocusOnElement(AssetGraphPanel panel)
        {
            customHierarchy.SetVisibility(false);
            if (IsElementVisible(panel))
            {
                hierarchyListView.ScrollToItem(currentAssetsDisplayed.IndexOf(panel));
            }
        }

        #endregion

        #region Layers Selection/Layers' Hierarchy 

        /// <summary>
        /// Opens the layer selection Menu. Stores the inforamtion if the whole scene was displayed before opening the menu.
        /// </summary>
        public void OpenLayersSelectionMenu()
        {
            if (customHierarchy.IsVisible())
                wasSceneSelectedBefore = false;
            else
                wasSceneSelectedBefore = true;

            layersSelectionMenu.style.display = DisplayStyle.Flex;

            SceneGraphPanel.Instance.CloseFoldout();
            customHierarchy.SetVisibility(false);
        }

        /// <summary>
        /// Closes the layer Selection menu.
        /// </summary>
        public void CloseLayersSelectionMenu()
        {
            layersSelectionMenu.Hide();
            if (wasSceneSelectedBefore)
                SceneGraphPanel.Instance.OpenFoldout();
            else
            {
                customHierarchy.SetVisibility(true);
            }
        }

        /// <summary>
        /// Displays the content of a layer
        /// </summary>
        /// <param name="layer"></param>
        public void DisplayLayerContent(LayerGraphPanel layer)
        {
            layersSelectionMenu.style.display = DisplayStyle.None;
            customHierarchy.SetVisibility(true);
            customHierarchy.Clear();

            var layerContent = new CustomHierarchyNode(customHierarchy, "Layer content");
            var excluded = new CustomHierarchyNode(customHierarchy, "Excluded");

            var objectsIdInLayer = new HashSet<int>();
            layer.GetAssets().ForEach(a => objectsIdInLayer.Add(a.id));

            foreach (KeyValuePair<int, AssetGraphPanel> entry in currentGraphPanels)
            {
                if (objectsIdInLayer.Contains(entry.Key))
                {
                    layerContent.AddChild(new AssetHierarchyNode(customHierarchy, entry.Value));
                }
                else
                {
                    excluded.AddChild(new AssetHierarchyNode(customHierarchy, entry.Value));
                }
            }
            customHierarchy.root.AddChild(layerContent);
            if (excluded.GetChildren().Count > 0)
                customHierarchy.root.AddChild(excluded);

            customHierarchy.root.OpenFolder(true);

            currentLayerDisplayLabel.text = layer.GetName();
            currentLayerSelected = layer;
        }


        #endregion

        #region Hierarchy actions

        /// <summary>
        /// Called when a drag and drop is performed to reorganise the hierarchy.
        /// </summary>
        /// <param name="dropZone"></param>
        /// <param name="eltDragged"></param>
        public void OnReorganiseHierarchyDragAndDropPerformed(VisualElement dropZone, object eltDragged)
        {
            if (!DragAndDropRuntime.IsReallyDragging)
                return;

            var panelDragged = eltDragged as AssetGraphPanel;
            var panelDropZone = dropZone.userData as AssetGraphPanel;
            if ((panelDragged == null) || (panelDropZone == null))
                return;

            if (panelDropZone != SceneGraphPanel.Instance && !currentAssetsDisplayed.Contains(panelDropZone))
            {
                return;
            }

            bool newUndoAction = true;

            bool isReorganisationPerformedWithBorder = dropZone.name == "reorganizationBorder";

            if (ReorganiseHierarchy(panelDropZone, panelDragged, isReorganisationPerformedWithBorder, newUndoAction))
                newUndoAction = false;

            foreach (AssetGraphPanel otherPanel in SketchAPI.CurrentItemsSelected.Where(panel => panel != panelDragged))
                if (ReorganiseHierarchy(panelDropZone, otherPanel, isReorganisationPerformedWithBorder, newUndoAction))
                    newUndoAction = false;
        }

        /// <summary>
        /// Checks if a hierarchy reoganisation is allowed and if yes performs it.
        /// 
        ///     - First the method checks if users just want to change the parent of the object or if they want to change also its order.
        ///     - Next this method checks if the manipulation is allowed.
        ///     - If it is, it tells the PlayAPI that the drag and drop is correct so that changements can be done
        /// </summary>
        /// <param name="panelReceiver"></param>
        /// <param name="panelMoved"></param>
        /// <param name="isReorgnisationDoneWithBorder"></param>
        private bool ReorganiseHierarchy(AssetGraphPanel panelReceiver, AssetGraphPanel panelMoved, bool isReorganisationDoneWithBorder, bool newUndoAction)
        {
            int newPosition = 0;

            if (isReorganisationDoneWithBorder)
            {
                if (panelMoved.GetParent().Equals(panelReceiver.GetParent())) // Reordeer an item in the same parent with a border
                {
                    //Computes the new position
                    if (panelMoved.GetPositionInParentList() > panelReceiver.GetPositionInParentList())
                        newPosition = panelReceiver.GetPositionInParentList() + 1;
                    else
                        newPosition = panelReceiver.GetPositionInParentList();

                    ReorganizeInTheSameParent(panelMoved, newPosition, newUndoAction);

                    return true;
                }
                else // Reorder in another parent
                {
                    newPosition = panelReceiver.GetPositionInParentList() + 1;
                    panelReceiver = panelReceiver.GetParent();
                }
            }
            else if (panelMoved.GetParent().Equals(panelReceiver))
            {
                // Reordeer an item in the same parent

                ReorganizeInTheSameParent(panelMoved, newPosition, newUndoAction);

                return true;
            }
            else if (panelReceiver is SceneGraphPanel)
            {
                SketchAPI.Move(panelMoved.GetData(), null, newPosition, newUndoAction);

                return true;
            }


            //First, we have to check that this drag and drop is possible.
            // 1.Make sur they are not the same object
            if (panelMoved.Id == panelReceiver.Id)
                return false;

            // 2. Check that elementDragged does not contain dropZone
            bool isDropZoneContainedInDragElt = false;
            AssetGraphPanel currentParent = panelReceiver;

            int limit = 100;
            int i = 0;
            while (currentParent != SceneGraphPanel.Instance)
            {
                i++;

                currentParent = currentParent.GetParent();
                if (currentParent.Equals(panelMoved))
                {
                    isDropZoneContainedInDragElt = true;
                    break;
                }

                if (i > limit)
                    break;
            }

            if (isDropZoneContainedInDragElt)
                return false;

            //Now we can trigger the PlayAPI

            if (panelReceiver.type == GraphPanelType.Scene)
                SketchAPI.Move(panelMoved.GetData(), null, newPosition, newUndoAction);
            else
                SketchAPI.Move(panelMoved.GetData(), panelReceiver.GetData(), newPosition, newUndoAction);

            return true;
        }

        /// <summary>
        /// Called when users want to change the order of an object in the hierarchy.
        /// @Contract : panelDragged can only contains a product or a twinAsset.
        /// </summary>
        /// <param name="panelDragged"></param>
        /// <param name="newPosition"></param>
        private void ReorganizeInTheSameParent(AssetGraphPanel panelDragged, int newPosition, bool newUndoAction)
        {
            if (panelDragged.GetParent().type == GraphPanelType.Scene)
            {
                SketchAPI.Move(panelDragged.GetData(), null, newPosition, newUndoAction);
            }
            else
            {
                SketchAPI.Move(panelDragged.GetData(), panelDragged.GetParent().GetData(), newPosition, newUndoAction);
            }
        }

        /// <summary>
        /// Called when users want to select every panel between their previousSelection and the new pane selected. 
        /// </summary>
        private void SelectMultiplePanelsHierarchy(AssetGraphPanel panelWhichWasClickedOn)
        {
            if (SceneGraphPanel.Instance.isSelected)
                return;

            SketchAPI.StartMultiSelection();

            int newItemId = -1;
            int lastObjectSelectedId = -1;

            for (int i = 0; i < currentAssetsDisplayed.Count; i++)
            {
                if (currentAssetsDisplayed[i] == panelWhichWasClickedOn)
                    newItemId = i;

                if (currentAssetsDisplayed[i] == lastAssetClicked)
                    lastObjectSelectedId = i;

                if (newItemId != -1 && lastObjectSelectedId != -1)
                    break;
            }

            if (lastObjectSelectedId == -1)
                lastObjectSelectedId = 0;

            if (newItemId > lastObjectSelectedId)
            {
                for (int i = lastObjectSelectedId; i <= newItemId; i++)
                    currentAssetsDisplayed[i].Select();
            }
            else
            {
                for (int i = newItemId; i <= lastObjectSelectedId; i++)
                    currentAssetsDisplayed[i].Select();
            }

            SketchAPI.StopMultiSelection();
        }

        private string lastUserInput = "";
        private void SearchInHierarchy(string userInput)
        {
            if (userInput.CompareTo(lastUserInput) == 0)
                return;

            lastUserInput = userInput;

            if (userInput != "")
            {
                userInput = userInput.Trim();

                //1.Hide the current hierarchy and displays the custom one;
                SceneGraphPanel.Instance.CloseFoldout();

                //customHierarchyListView.style.display = DisplayStyle.Flex;
                customHierarchy.SetVisibility(true);

                //currentCustomHierarchyAssetsDisplayed.Clear();
                customHierarchy.Clear();

                // 2. Find the panels which matches with the user's search.
                foreach (IHierarchySearchStrategy strategy in searchStartegies)
                {
                    if (userInput.StartsWith(strategy.SearchTag()))
                    {
                        strategy.Search(userInput, customHierarchy, currentGraphPanels.Values);
                    }
                }

                //3.Display the results
                customHierarchy.root.OpenFolder(true);
            }
            else
            {
                customHierarchy.Clear();
                SceneGraphPanel.Instance.OpenFoldout();
                customHierarchy.SetVisibility(false);
            }
        }

        /// <summary>
        /// Must be called evry frame. Auto scrolls the hierarchy if a drag and drop is performed annd if the mouse is near the top or the bottom of the hierarchy;
        /// </summary>
        public void AutoScrollHierarchy()
        {
            if (DragAndDropRuntime.IsReallyDragging)
            {
                var l1 = new Vector2(hierarchyListView.worldBound.x, hierarchyListView.worldBound.y);
                var r1 = new Vector2(hierarchyListView.worldBound.x + hierarchyListView.worldBound.width, hierarchyListView.worldBound.y + hierarchyListView.worldBound.height);

                float scale = ScreenScaler.WindowScale;
                l1 /= scale;
                r1 /= scale;

                if (l1.x <= Input.mousePosition.x && Input.mousePosition.x <= r1.x &&
                    (l1.y <= (Screen.height - Input.mousePosition.y)) &&
                    (l1.y + (22 / scale) >= (Screen.height - Input.mousePosition.y)))
                {
                    float newY;

                    if (InputManager.Instance.GetShift())
                    {
                        newY = Mathf.Clamp(hierarchyScrollView.scrollOffset.y - UIManager.Instance.autoScrollHierarchySuperSpeed, 0, hierarchyScrollViewContainer.resolvedStyle.height);
                    }
                    else
                    {
                        newY = Mathf.Clamp(hierarchyScrollView.scrollOffset.y - UIManager.Instance.autoScrollHierarchySpeed, 0, hierarchyScrollViewContainer.resolvedStyle.height);
                    }

                    hierarchyScrollView.scrollOffset = new Vector2(hierarchyScrollView.scrollOffset.x, newY);
                }

                if (l1.x <= Input.mousePosition.x && Input.mousePosition.x <= r1.x &&
                    (r1.y - (22 / scale) <= (Screen.height - Input.mousePosition.y)) &&
                    (r1.y >= (Screen.height - Input.mousePosition.y)))
                {
                    float newY;

                    if (InputManager.Instance.GetShift())
                    {
                        newY = Mathf.Clamp(hierarchyScrollView.scrollOffset.y + UIManager.Instance.autoScrollHierarchySuperSpeed, 0, hierarchyScrollViewContainer.resolvedStyle.height);
                    }
                    else
                    {
                        newY = Mathf.Clamp(hierarchyScrollView.scrollOffset.y + UIManager.Instance.autoScrollHierarchySpeed, 0, hierarchyScrollViewContainer.resolvedStyle.height);
                    }

                    hierarchyScrollView.scrollOffset = new Vector2(hierarchyScrollView.scrollOffset.x, newY);
                }
            }
        }

        #endregion

        #endregion

        #region Inspector

        private void BindInspector()
        {
            inspectorInspected = inspector.Q<VisualElement>("inspectorInspected");
            inspectorInspectedLabel = inspector.Q<Label>("inspectorInspectedLabel");
            inspectorProductProperties = inspector.Q<Foldout>("inspectorProductProperties");
            inspectorSingleObjPropertiesProduct = inspector.Q<VisualElement>("propertiesSingleObjectProduct");
            inspectorMultiObjPropertiesProduct = inspector.Q<VisualElement>("propertiesMultiObjectProduct");
            inspectorSingleObjPropertiesPart = inspector.Q<VisualElement>("propertiesSingleObjectPart");
            inspectorMultiObjPropertiesPart = inspector.Q<VisualElement>("propertiesMultiObjectPart");
            inspectorPartProperties = inspector.Q<Foldout>("inspectorPartProperties");
            inspectorTransform = inspector.Q<Foldout>("inspectorTransformV2");
            inspectorIOT = inspector.Q<Foldout>("inspectorIOT");
            inspectorIOTThings = inspector.Q<Foldout>("inspectorIOTThings");

            inspectorInspected.style.display = DisplayStyle.None;
            inspectorProductProperties.style.display = DisplayStyle.None;
            inspectorPartProperties.style.display = DisplayStyle.None;
            inspectorTransform.style.display = DisplayStyle.None;
            inspectorIOT.style.display = DisplayStyle.None;

            VisualElement inspectorContainer = inspector.Q<VisualElement>("inspectorContainer");
            inspectorContainer.AddManipulator(new DropManipulator(DragType.AddComponentInInspector, DragType.AddGraph) { onlyAvailableInVRProject = true });

            //To be able to change name
            TextField productLabel = inspectorProductProperties.Q<TextField>("productLabel");
            productLabel.RegisterCallback<FocusInEvent>(e => UIManager.Instance.inputBeingModified.Add(productLabel));
            productLabel.RegisterCallback<FocusOutEvent>(e =>
            {
                if (SketchAPI.CurrentItemsSelected.Count == 1)
                {
                    AssetGraphPanel panel = SketchAPI.CurrentItemsSelected[0];
                    if (panel.GetName().TrimEnd() != productLabel.value)
                    {
                        SketchAPI.Rename(panel.GetData(), productLabel.value);
                    }
                }
                else if (SketchAPI.CurrentItemsSelected.Count > 1)
                {
                    if (productLabel.value.TrimEnd() != "---")
                    {
                        for (int i = 0; i < SketchAPI.CurrentItemsSelected.Count; i++)
                        {
                            string suffix = "";
                            if (i != 0)
                                suffix = i.ToString();
                            SketchAPI.Rename(SketchAPI.CurrentItemsSelected[i].GetData(), productLabel.value + suffix);
                        }
                    }
                }
                UIManager.Instance.inputBeingModified.Remove(productLabel);
            });

            TextField partLabel = inspectorPartProperties.Q<TextField>("partLabel");
            partLabel.SetEnabled(false);
            /*partLabel.RegisterCallback<FocusInEvent>(e => UIManager.Instance.inputBeingModified.Add(partLabel));
            partLabel.RegisterCallback<FocusOutEvent>(e =>
             {
                 // This input can only be used when one objet is selected
                 AssetGraphPanel panel = SketchAPI.CurrentItemsSelected[0];
                 if (panel.GetName().TrimEnd() != productLabel.value)
                 {
                     SketchAPI.Rename(panel.GetData(), partLabel.value);
                 }

                 UIManager.Instance.inputBeingModified.Remove(partLabel);
             });*/


            positionField = new CustomVector3Field(null, inspector.Q<TextField>("transformPosX"),
                inspector.Q<TextField>("transformPosY"), inspector.Q<TextField>("transformPosZ"));
            //Events for position Input
            positionField.OnXChanged += (x, b) => { SketchAPI.SetPositionX(x, b); };
            positionField.OnYChanged += (y, b) => { SketchAPI.SetPositionY(y, b); };
            positionField.OnZChanged += (z, b) => { SketchAPI.SetPositionZ(z, b); };

            rotationField = new CustomVector3Field(null, inspector.Q<TextField>("transformRotX"),
                inspector.Q<TextField>("transformRotY"), inspector.Q<TextField>("transformRotZ"));
            //Events for rotation Input
            rotationField.OnXChanged += (x, b) => { SketchAPI.SetRotationEulerX(x, b); };
            rotationField.OnYChanged += (y, b) => { SketchAPI.SetRotationEulerY(y, b); };
            rotationField.OnZChanged += (z, b) => { SketchAPI.SetRotationEulerZ(z, b); };

            scaleField = new CustomVector3Field(null, inspector.Q<TextField>("transformScaleX"),
                inspector.Q<TextField>("transformScaleY"), inspector.Q<TextField>("transformScaleZ"));
            //Events for scale input
            scaleField.OnXChanged += (x, b) => { SketchAPI.SetScaleX(x, b); };
            scaleField.OnYChanged += (y, b) => { SketchAPI.SetScaleY(y, b); };
            scaleField.OnZChanged += (z, b) => { SketchAPI.SetScaleZ(z, b); };


            isIsolableFieldProduct = new CustomToggleField(inspector.Q<Toggle>("isIsolableProduct"));
            isIsolableFieldProduct.OnValueChanged += v =>
            {
                SketchAPI.SetIsIsolable(v);
            };
            isIsolableFieldPart = new CustomToggleField(inspector.Q<Toggle>("isIsolablePart"));
            isIsolableFieldPart.OnValueChanged += v =>
            {
                SketchAPI.SetIsIsolable(v);
            };

            isImmersiveOnlyFieldProduct = new CustomToggleField(inspector.Q<Toggle>("isImmersiveOnlyProduct"));
            isImmersiveOnlyFieldProduct.OnValueChanged += (v) =>
            {
                SketchAPI.SetImmersiveOnly(v);
            };
            isImmersiveOnlyFieldPart = new CustomToggleField(inspector.Q<Toggle>("isImmersiveOnlyPart"));
            isImmersiveOnlyFieldPart.OnValueChanged += (v) =>
            {
                SketchAPI.SetImmersiveOnly(v);
            };

            traversableFieldProduct = new CustomToggleField(inspector.Q<Toggle>("traversableProduct"));
            traversableFieldProduct.OnValueChanged += (v) =>
            {
                SketchAPI.SetTraversable(v);
            };
            traversableFieldPart = new CustomToggleField(inspector.Q<Toggle>("traversablePart"));
            traversableFieldPart.OnValueChanged += (v) =>
            {
                SketchAPI.SetTraversable(v);
            };

            blockingInteractionFieldProduct = new CustomToggleField(inspector.Q<Toggle>("blockingInteractionProduct"));
            blockingInteractionFieldProduct.OnValueChanged += (v) =>
            {
                SketchAPI.SetBlockingInteraction(v);
            };
            blockingInteractionFieldPart = new CustomToggleField(inspector.Q<Toggle>("blockingInteractionPart"));
            blockingInteractionFieldPart.OnValueChanged += (v) =>
            {
                SketchAPI.SetBlockingInteraction(v);
            };

            partOfNavMeshFieldProduct = new CustomToggleField(inspector.Q<Toggle>("partOfNavMeshProduct"));
            partOfNavMeshFieldProduct.OnValueChanged += (v) =>
            {
                SketchAPI.SetPartOfNavMesh(v);
            };
            partOfNavMeshFieldPart = new CustomToggleField(inspector.Q<Toggle>("partOfNavMeshPart"));
            partOfNavMeshFieldPart.OnValueChanged += (v) =>
            {
                SketchAPI.SetPartOfNavMesh(v);
            };
        }

        #region Scene Inspector

        /// <summary>
        /// Changes the color of a Visual element.
        /// </summary>
        /// <param name="elt"></param>
        /// <param name="r">red value between 0 and 255</param>
        /// <param name="g">green value between 0 and 255</param>
        /// <param name="b">blue value between 0 and 255</param>
        private void ChangeColor(VisualElement elt, float r, float g, float b)
        {
            elt.style.backgroundColor = new StyleColor(new Color(r / 255, g / 255, b / 255));
        }

        /// <summary>
        /// Converts a rgb color to an hexadecimal color.
        /// </summary>
        /// <param name="r"></param>
        /// <param name="g"></param>
        /// <param name="b"></param>
        /// <returns></returns>
        private string RGBToHexa(float r, float g, float b)
        {
            return ColorUtility.ToHtmlStringRGB(new Color(r / 255, g / 255, b / 255));
        }

        #endregion

        #region Update Inspector

        public void UpdateInspectorProperties()
        {
            if (SketchAPI.CurrentItemsSelected.Count == 1)
            {
                AssetGraphPanel panel = SketchAPI.CurrentItemsSelected[0];
                if (panel.type == GraphPanelType.Part)
                {
                    isIsolableFieldPart.SetValue(panel.GetData().IsAlwaysVisible);
                    isImmersiveOnlyFieldPart.SetValue(panel.GetData().ImmersiveOnly);
                    traversableFieldPart.SetValue(panel.GetData().Traversable);
                    partOfNavMeshFieldPart.SetValue(panel.GetData().PartOfNavMesh);
                    blockingInteractionFieldPart.SetValue(panel.GetData().BlockingInteraction);
                }
                else
                {
                    isIsolableFieldProduct.SetValue(panel.GetData().IsAlwaysVisible);
                    isImmersiveOnlyFieldProduct.SetValue(panel.GetData().ImmersiveOnly);
                    traversableFieldProduct.SetValue(panel.GetData().Traversable);
                    partOfNavMeshFieldProduct.SetValue(panel.GetData().PartOfNavMesh);
                    blockingInteractionFieldProduct.SetValue(panel.GetData().BlockingInteraction);
                }
            }
            else if (SketchAPI.CurrentItemsSelected.Count > 1)
            {
                var isIsolableValues = new List<bool>();
                var isImmersiveOnly = new List<bool>();
                var traversable = new List<bool>();
                var blockingInteraction = new List<bool>();
                var partOfNavMesh = new List<bool>();

                foreach (AssetGraphPanel panel in SketchAPI.CurrentItemsSelected)
                {
                    isIsolableValues.Add(panel.GetData().IsAlwaysVisible);
                    isImmersiveOnly.Add(panel.GetData().ImmersiveOnly);
                    traversable.Add(panel.GetData().Traversable);
                    blockingInteraction.Add(panel.GetData().BlockingInteraction);
                    partOfNavMesh.Add(panel.GetData().PartOfNavMesh);
                }

                isIsolableFieldProduct.SetValue(isIsolableValues);
                isImmersiveOnlyFieldProduct.SetValue(isImmersiveOnly);
                traversableFieldProduct.SetValue(traversable);
                partOfNavMeshFieldProduct.SetValue(partOfNavMesh);
                blockingInteractionFieldProduct.SetValue(blockingInteraction);
            }
        }

        /// <summary>
        /// Updates the values of the transform inputs. Make these inputs only readable is somes objects selected are not modifiable.
        /// </summary>
        /// <param name="updateAllValues">if false, only updates the inputs which are controlled by a component</param>
        public void UpdateInspectorTransform(bool updateAllValues = true)
        {
            (Vector3 DOFTranslation, Vector3 DOFRotation, bool isScaleAvailable) = SketchAPI.GetDofOfSelection();
            positionField.SetDOF(DOFTranslation);
            rotationField.SetDOF(DOFRotation);
            scaleField.SetDOF(isScaleAvailable ? Vector3.one : Vector3.zero);

            if (updateAllValues)
            {
                var positions = new List<Vector3>();
                var rotations = new List<Vector3>();
                var scales = new List<Vector3>();

                foreach (AssetGraphPanel obj in SketchAPI.CurrentItemsSelected)
                {
                    positions.Add(UIManager.RoundVector(obj.transform.localPosition, UIManager.nbDigitForRoundAssetTransform));
                    rotations.Add(UIManager.RoundVector(obj.Rotation, UIManager.nbDigitForRoundAssetTransform));
                    scales.Add(UIManager.RoundVector(obj.transform.localScale, UIManager.nbDigitForRoundAssetTransform)); ;
                }

                positionField.SetValue(positions);
                rotationField.SetValue(rotations);
                scaleField.SetValue(scales);


                //if any of the DOF is not available, display a warning message
                /*if (DOFTranslation.x == 0 || DOFTranslation.y == 0 || DOFTranslation.z == 0
                    || DOFRotation.x == 0 || DOFRotation.y == 0 || DOFRotation.z == 0
                    || !isScaleAvailable)
                    UIManager.SetVisible(transformWarning, true);
                else
                    UIManager.SetVisible(transformWarning, false);*/

            }
            else
            {
                var xPositions = new List<float>();
                var yPositions = new List<float>();
                var zPositions = new List<float>();

                var xRotations = new List<float>();
                var yRotations = new List<float>();
                var zRotations = new List<float>();

                var xScales = new List<float>();
                var yScales = new List<float>();
                var zScales = new List<float>();

                foreach (AssetGraphPanel obj in SketchAPI.CurrentItemsSelected)
                {
                    Vector3 roundPosition = UIManager.RoundVector(obj.transform.localPosition, UIManager.nbDigitForRoundAssetTransform);
                    Vector3 roundRotation = UIManager.RoundVector(obj.transform.localEulerAngles, UIManager.nbDigitForRoundAssetTransform);
                    Vector3 roundScale = UIManager.RoundVector(obj.transform.localScale, UIManager.nbDigitForRoundAssetTransform);
                    xPositions.Add(roundPosition.x);
                    yPositions.Add(roundPosition.y);
                    zPositions.Add(roundPosition.z);

                    xRotations.Add(roundRotation.x);
                    yRotations.Add(roundRotation.y);
                    zRotations.Add(roundRotation.z);

                    xScales.Add(roundScale.x);
                    yScales.Add(roundScale.y);
                    zScales.Add(roundScale.z);
                }

                if (DOFTranslation.x == 0)
                    positionField.SetXValue(xPositions);
                if (DOFTranslation.y == 0)
                    positionField.SetYValue(yPositions);
                if (DOFTranslation.z == 0)
                    positionField.SetZValue(zPositions);

                if (DOFRotation.x == 0)
                    rotationField.SetXValue(xRotations);
                if (DOFRotation.y == 0)
                {
                    rotationField.SetYValue(yRotations);
                }
                if (DOFRotation.z == 0)
                    rotationField.SetZValue(zRotations);

                if (!isScaleAvailable)
                {
                    scaleField.SetXValue(xScales);
                    scaleField.SetYValue(yScales);
                    scaleField.SetZValue(zScales);
                }
            }
        }

        public void UpdateInspectorComponent(AbstractComponent component)
        {
            if (SketchAPI.CurrentItemsSelected.Count == 1)
            {
                if (currentComponentsDisplayedSingleObject.ContainsKey(component.id))
                    currentComponentsDisplayedSingleObject[component.id].UpdateUI();
            }
            else
            {
                if (currentComponentsDisplayedMultiObject.ContainsKey(component.GetType()))
                {
                    foreach (KeyValuePair<Type, List<AbstractModifierInspector>> entry in currentComponentsDisplayedMultiObject)
                        entry.Value.ForEach(modifierInspector => modifierInspector.UpdateUI());
                }
            }
        }

        public void DisplayComponentsUI()
        {
            if (SketchAPI.IsSaveLoading || SketchAPI.IsSaveDiffLoading)
                return;

            if (SketchAPI.CurrentItemsSelected.Count == 1)
                DisplayComponentsUIFromSingleObject();
            else if (SketchAPI.CurrentItemsSelected.Count > 1)
                DisplayComponentsUIFromMultiObjects();

            UpdateInspectorTransform();
        }

        /// <summary>
        /// Displays components when only one object is selected.
        /// </summary>
        private void DisplayComponentsUIFromSingleObject()
        {
            try
            {
                var componentsToDisplay = new Dictionary<int, AbstractComponent>();

                //1. Clear previous components displayed            
                foreach (KeyValuePair<int, AbstractModifierInspector> entry in currentComponentsDisplayedSingleObject)
                    entry.Value.Hide();
                currentComponentsDisplayedSingleObject.Clear();

                foreach (KeyValuePair<Type, List<AbstractModifierInspector>> entry in currentComponentsDisplayedMultiObject)
                    entry.Value.ForEach(modifierInspector => modifierInspector.Hide());
                currentComponentsDisplayedMultiObject.Clear();

                //2. Find components to display
                foreach (KeyValuePair<int, AbstractComponent> component in SketchAPI.CurrentItemsSelected[0].Components)
                {
                    componentsToDisplay.Add(component.Key, component.Value);
                }

                // 3. Search for the UI "prefabs".
                foreach (KeyValuePair<int, AbstractComponent> component in componentsToDisplay)
                {
                    string componentTypeName = component.Value.GetType().ToString();

                    if (SketchAPI.GetComponents().TryGetValue(componentTypeName, out ComponentInformation info))
                    {
                        Type componentUIType = GetComponentInspectorType(info, componentTypeName);

                        AbstractModifierInspector componentUI;
                        if (info.isMaterial)
                        {
                            if (info.type.CompareTo("MaterialIsolated") == 0)
                                continue;

                            componentUI = Activator.CreateInstance(Type.GetType("DigitalTwinMaker.ComponentInspector.MaterialInspector"), info.label, info.type, new List<AbstractComponent> { component.Value }) as AbstractModifierInspector;
                        }
                        else
                            componentUI = Activator.CreateInstance(componentUIType, info.label, info.type, new List<AbstractComponent> { component.Value }) as AbstractModifierInspector;

                        currentComponentsDisplayedSingleObject.Add(component.Key, componentUI);
                    }
                    else
                    {
                        SketchAPI.Log(componentTypeName + " tries to be displayed in the Inspector but this component is unknow for the API", LOG_SEVERITY.High);
                    }
                }

                //4.Display
                foreach (KeyValuePair<int, AbstractModifierInspector> entry in currentComponentsDisplayedSingleObject)
                {
                    entry.Value.Display(inspector);
                }
            } catch (Exception e)
            {
                Debug.LogError("Impossible to draw inspector");
                Debug.LogException(e);
            }
        }

        /// <summary>
        /// Displays components when more than one object is selected.
        /// </summary>
        private void DisplayComponentsUIFromMultiObjects()
        {
            try
            {
                var componentsToDisplay = new Dictionary<Type, Dictionary<int, List<AbstractComponent>>>();

                Type type;
                var count = new Dictionary<Type, int>();

                // 1. All the components MultiEditable of the first object selected could possibly displayed
                foreach (KeyValuePair<int, AbstractComponent> component in SketchAPI.CurrentItemsSelected[0].Components)
                {
                    if (component.Value is IMultiEditable)
                    {
                        type = component.Value.GetType();

                        if (!componentsToDisplay.ContainsKey(type))
                        {
                            var dc = new Dictionary<int, List<AbstractComponent>>
                        {
                            { 0, new List<AbstractComponent> { component.Value } }
                        };

                            componentsToDisplay.Add(type, dc);
                        }
                        else
                        {
                            componentsToDisplay[type].Add(componentsToDisplay[type].Count, new List<AbstractComponent> { component.Value });
                        }
                    }
                }

                // 2. Check if the others objects have the component owned by the first object
                foreach (AssetGraphPanel obj in SketchAPI.CurrentItemsSelected)
                {
                    if (obj == SketchAPI.CurrentItemsSelected[0])
                        continue;

                    count.Clear();

                    foreach (KeyValuePair<int, AbstractComponent> component in obj.Components)
                    {
                        type = component.Value.GetType();

                        if (componentsToDisplay.ContainsKey(type))
                        {
                            if (!count.ContainsKey(type))
                                count.Add(type, 0);

                            if (componentsToDisplay[type].Count > count[type])
                                componentsToDisplay[type][count[type]].Add(component.Value);

                            count[type] = count[type] + 1;
                        }
                    }
                }

                // 3. Check if they all have the components
                foreach (Type t in componentsToDisplay.Keys.ToList())
                {
                    foreach (int i in componentsToDisplay[t].Keys.ToList())
                    {
                        if (componentsToDisplay[t][i].Count != SketchAPI.CurrentItemsSelected.Count)
                        {
                            if (i == 0)
                            {
                                componentsToDisplay.Remove(t);

                                break;
                            }
                            else
                                componentsToDisplay[t].Remove(i);
                        }
                    }
                }

                //Clear the previous components displayed
                foreach (KeyValuePair<int, AbstractModifierInspector> entry in currentComponentsDisplayedSingleObject)
                    entry.Value.Hide();
                currentComponentsDisplayedSingleObject.Clear();

                foreach (KeyValuePair<Type, List<AbstractModifierInspector>> entry in currentComponentsDisplayedMultiObject)
                    entry.Value.ForEach(modifierInspector => modifierInspector.Hide());
                currentComponentsDisplayedMultiObject.Clear();


                // 4. Search for the UI "prefabs".
                foreach (Type t in componentsToDisplay.Keys)
                {
                    if (t == typeof(MaterialIsolated))
                        continue;

                    foreach (int i in componentsToDisplay[t].Keys)
                    {
                        string componentTypeName = t.ToString();


                        if (SketchAPI.GetComponents().TryGetValue(componentTypeName, out ComponentInformation info))
                        {
                            Type componentUIType = GetComponentInspectorType(info, componentTypeName);

                            AbstractModifierInspector componentUI;

                            if (info.isMaterial)
                                componentUI = Activator.CreateInstance(Type.GetType("DigitalTwinMaker.ComponentInspector.MaterialInspector"), info.label, info.type, componentsToDisplay[t][i]) as AbstractModifierInspector;
                            else
                                componentUI = Activator.CreateInstance(componentUIType, info.label, info.type, componentsToDisplay[t][i]) as AbstractModifierInspector;

                            if (currentComponentsDisplayedMultiObject.ContainsKey(t))
                                currentComponentsDisplayedMultiObject[t].Add(componentUI);
                            else
                                currentComponentsDisplayedMultiObject.Add(t, new List<AbstractModifierInspector> { componentUI });
                        }
                        else
                        {
                            SketchAPI.Log(componentTypeName + " tries to be displayed in the Inspector but this component is unknow for the API", LOG_SEVERITY.High);
                        }
                    }
                }

                //5.Display
                foreach (KeyValuePair<Type, List<AbstractModifierInspector>> entry in currentComponentsDisplayedMultiObject)
                    entry.Value.ForEach(modifierInspector => modifierInspector.Display(inspector));
            } catch(Exception e)
            {
                Debug.LogError("Impossible to draw inspector");
                Debug.LogException(e);
            }      
        }

        /// <summary>
        /// Gets the Type of inspector of the component associated to <paramref name="componentInformation"/> and <paramref name="componentTypeName"/>.
        /// </summary>
        /// <param name="componentInformation"></param>
        /// <param name="componentTypeName"></param>
        /// <returns></returns>
        private Type GetComponentInspectorType(ComponentInformation componentInformation, string componentTypeName)
        {
            string componentUITypeName = componentInformation.inspectorFullName;

            if (componentUITypeName == null) // It means, it is not an inspector from an addon but a default one.
                componentUITypeName = "DigitalTwinMaker.ComponentInspector." + componentTypeName.Split('.').Last() + "Inspector";

            var componentUIType = Type.GetType(componentUITypeName);

            if (componentUIType == null)
            {
                componentUIType = AppDomain.CurrentDomain.GetAssemblies().Select(a => a.GetType(componentUITypeName)).FirstOrDefault(t => t != null);
            }

            if (componentUIType == null)
            {
                componentUIType = Type.GetType("DigitalTwinMaker.ComponentInspector.ComponentDefaultInspector");
                Debug.Assert(componentUIType != null, "Impossible to find the default inspector for unkown component.");
            }

            return componentUIType;
        }

        /// <summary>
        /// Gets, if exists, the Type of gizmo viewport of the component associated to <paramref name="componentInformation"/> and <paramref name="componentTypeName"/>.
        /// </summary>
        /// <param name="componentInformation"></param>
        /// <param name="componentTypeName"></param>
        /// <returns></returns>
        private Type GetComponentViewportGizmoType(ComponentInformation componentInformation, string componentTypeName)
        {
            string componentUITypeName = componentInformation.inspectorFullName;

            try
            {
                if (componentUITypeName == null) // It means, it is not an inspector from an addon but a default one.
                    componentUITypeName = "DigitalTwinMaker.ComponentInspector." + componentTypeName.Split('.').Last() + "ViewportGizmoDrawer";
                else
                    componentUITypeName = componentUITypeName.Remove(componentUITypeName.Length - "Inspector".Length, "Inspector".Length) + "ViewportGizmoDrawer";

                var componentUIType = Type.GetType(componentUITypeName);

                if (componentUIType == null)
                {
                    componentUIType = AppDomain.CurrentDomain.GetAssemblies().Select(a => a.GetType(componentUITypeName)).FirstOrDefault(t => t != null);
                }

                return componentUIType;
            } catch
            {
                return null; //means there is no gizmo for this component.
            }
        }

        /// <summary>
        /// Displays iot inspector.
        /// </summary>
        public void DisplayIOT()
        {
            inspectorIOTThings.Clear();

            if (SketchAPI.CurrentItemsSelected.Count == 1 && SketchAPI.CurrentItemsSelected[0].DataSources.Count > 0)
            {
                inspectorIOT.style.display = DisplayStyle.Flex;
                AssetGraphPanel panel = SketchAPI.CurrentItemsSelected[0];

                foreach (KeyValuePair<int, DataSource> entry in panel.DataSources)
                {
                    TemplateContainer dataSourceEntry = UIManager.Instance.dataSourceEntry.CloneTree();
                    dataSourceEntry.Q<Label>().text = entry.Value.name;
                    dataSourceEntry.Q<Button>().clickable.clicked += () =>
                    {
                        SketchAPI.RemoveDataSource(panel.GetData(), entry.Value);
                    };

                    inspectorIOTThings.Add(dataSourceEntry);
                }
            }
            else
            {
                var commonDataSource = new List<DataSource>();

                foreach (AssetGraphPanel panel in SketchAPI.CurrentItemsSelected)
                {
                    if (panel.DataSources.Count == 0)
                    {
                        inspectorIOT.style.display = DisplayStyle.None;
                        break;
                    }
                    else
                    {
                        if (commonDataSource.Count == 0)
                            commonDataSource.AddRange(panel.DataSources.Values);
                        else
                        {
                            commonDataSource = commonDataSource.Intersect(panel.DataSources.Values).ToList();
                            if (commonDataSource.Count == 0)
                            {
                                inspectorIOT.style.display = DisplayStyle.None;
                                break;
                            }
                        }

                    }
                }

                foreach (DataSource data in commonDataSource)
                {
                    TemplateContainer dataSourceEntry = UIManager.Instance.dataSourceEntry.CloneTree();
                    dataSourceEntry.Q<Label>().text = data.name;
                    dataSourceEntry.Q<Button>().clickable.clicked += () =>
                    {
                        foreach (AssetGraphPanel panel in SketchAPI.CurrentItemsSelected)
                            SketchAPI.RemoveDataSource(panel.GetData(), data);
                    };

                    inspectorIOTThings.Add(dataSourceEntry);
                }

            }
        }

        /// <summary>
        /// Displays the inspector.
        /// </summary>
        private void OpenInspector()
        {
            if (SketchAPI.CurrentItemsSelected.Count == 0)
                return;

            if (SketchAPI.CurrentItemsSelected.Count == 1)
            {
                AssetGraphPanel panel = SketchAPI.CurrentItemsSelected[0];
                inspectorInspectedLabel.text = panel.GetName();

                if (panel.type == GraphPanelType.Part)
                {
                    inspectorPartProperties.style.display = DisplayStyle.Flex;
                    inspectorProductProperties.style.display = DisplayStyle.None;
                    inspectorSingleObjPropertiesPart.style.display = DisplayStyle.Flex;
                    inspectorMultiObjPropertiesPart.style.display = DisplayStyle.Flex;

                    inspectorPartProperties.Q<TextField>("partLabel").value = panel.GetName();
                    inspectorPartProperties.Q<TextField>("productId").value = (panel.GetData() as GenericPart).Product.name;
                    inspectorPartProperties.Q<TextField>("modelPath").value = panel.ModelPath;
                    inspectorPartProperties.Q<TextField>("connector").value = "Empty";
                }
                else if (panel.type == GraphPanelType.TwinAsset || panel.type == GraphPanelType.Product)
                {
                    inspectorProductProperties.style.display = DisplayStyle.Flex;
                    inspectorSingleObjPropertiesProduct.style.display = DisplayStyle.Flex;
                    inspectorMultiObjPropertiesProduct.style.display = DisplayStyle.Flex;

                    inspectorProductProperties.Q<TextField>("productLabel").value = panel.GetName();
                    inspectorProductProperties.Q<TextField>("modelPath").value = panel.ModelPath;
                    inspectorProductProperties.Q<TextField>("connector").value = panel.connectorName;
                }
                else if (panel.type == GraphPanelType.Scene)
                {
                    inspectorPartProperties.style.display = DisplayStyle.None;
                    inspectorProductProperties.style.display = DisplayStyle.None;
                    inspectorSingleObjPropertiesPart.style.display = DisplayStyle.None;
                    inspectorMultiObjPropertiesPart.style.display = DisplayStyle.None;
                    inspectorSingleObjPropertiesProduct.style.display = DisplayStyle.None;
                    inspectorMultiObjPropertiesProduct.style.display = DisplayStyle.None;
                }

                //Update Tranform

                if (panel.type == GraphPanelType.Scene)
                {
                    inspectorTransform.style.display = DisplayStyle.None;
                }
                else
                {
                    inspectorTransform.style.display = DisplayStyle.Flex;
                    UpdateInspectorTransform();
                }
            }
            else
            {
                inspectorProductProperties.style.display = DisplayStyle.Flex;
                inspectorPartProperties.style.display = DisplayStyle.None;
                inspectorSingleObjPropertiesProduct.style.display = DisplayStyle.None;
                inspectorSingleObjPropertiesProduct.style.display = DisplayStyle.Flex;
                inspectorInspectedLabel.text = "---";
                inspectorProductProperties.Q<TextField>("productLabel").value = "---";

                //Update Tranform
                inspectorTransform.style.display = DisplayStyle.Flex;
                UpdateInspectorTransform();
            }

            inspectorInspected.style.display = DisplayStyle.Flex;

            DisplayComponentsUI();
            DisplayIOT();

            UpdateInspectorProperties();
        }

        public void UpdateInspectorLabel()
        {
            if (SketchAPI.CurrentItemsSelected.Count == 0)
                return;
            else if (SketchAPI.CurrentItemsSelected.Count == 1)
            {
                AssetGraphPanel panel = SketchAPI.CurrentItemsSelected[0];
                inspectorInspectedLabel.text = panel.GetName();

                if (panel.type == GraphPanelType.Part)
                    inspectorPartProperties.Q<TextField>("partLabel").value = panel.GetName();
                else if (panel.type == GraphPanelType.TwinAsset || panel.type == GraphPanelType.Product)
                    inspectorProductProperties.Q<TextField>("productLabel").value = panel.GetName();
            }
            else
            {
                inspectorInspectedLabel.text = "---";
            }
        }

        /// <summary>
        /// Hides inspector.
        /// </summary>
        private void CloseInspector()
        {
            inspectorInspected.style.display = DisplayStyle.None;
            inspectorProductProperties.style.display = DisplayStyle.None;
            inspectorPartProperties.style.display = DisplayStyle.None;
            inspectorTransform.style.display = DisplayStyle.None;
            inspectorIOT.style.display = DisplayStyle.None;

            foreach (KeyValuePair<int, AbstractModifierInspector> entry in currentComponentsDisplayedSingleObject)
                entry.Value.Hide();
            currentComponentsDisplayedSingleObject.Clear();

            try
            {
                foreach (KeyValuePair<Type, List<AbstractModifierInspector>> entry in currentComponentsDisplayedMultiObject)
                    entry.Value.ForEach(modifierInspector => modifierInspector.Hide());
            } catch (Exception e)
            {
                Debug.LogError("Error while hiding inspectors.");
                Debug.LogException(e);
            }

            currentComponentsDisplayedMultiObject.Clear();
        }

        #endregion

        #region AddComponent/DataSource

        /// <summary>
        /// Adds ComponentItem stores in eltDragged to all selected AssetGraphPanels + AssetGraphPanel stores in dropZone.
        /// </summary>
        /// <param name="dropZone"></param>
        /// <param name="eltDragged"></param>
        public void AddComponent(VisualElement dropZone, object eltDragged)
        {
            var dropZonePanel = dropZone.userData as AssetGraphPanel;
            var item = eltDragged as ComponentItem;

            if (dropZone == null || item == null || !currentAssetsDisplayed.Contains(dropZonePanel))
                return;

            AddComponent(item, dropZonePanel, false);
        }

        /// <summary>
        /// Adds all selected ComponentItems + item  to all selected AssetGraphPanels + panel.
        /// </summary>
        /// <param name="item"></param>
        /// <param name="panel"></param>
        public void AddComponent(ComponentItem item, AssetGraphPanel panel, bool addComponentToSelection)
        {
            if (!addComponentToSelection)
                SketchAPI.UnSelectAll();

            panel.Select();
            item.Select();

            AddComponentsToSelection();
        }

        /// <summary>
        /// Adds all selected ComponentItems + ComponentItem stores in eltDragged to all selected AssetGraphPanels.
        /// </summary>
        /// <param name="eltDragged"></param>
        public void AddComponent(object eltDragged)
        {
            var item = eltDragged as ComponentItem;
            if (item == null)
            {
                SketchAPI.Log(eltDragged.GetType() + "is not a Component Item", LOG_SEVERITY.High);
                return;
            }

            item.Select();
            AddComponentsToSelection();
        }

        /// <summary>
        /// Adds all selected ComponentItems to all selected AssetGraphPanels.
        /// </summary>
        private void AddComponentsToSelection()
        {
            var componentInfos = new List<Connector.AssetComponentInformation>();
            var assets = new List<AbstractAsset>();

            foreach (AssetGraphPanel panel in SketchAPI.CurrentItemsSelected)
                assets.Add(panel.GetData());

            foreach (ComponentItem component in SketchAPI.AssetsExplorerItemsSelected.Where(item => item is ComponentItem))
                componentInfos.Add(component.ComponentInformation);

            SketchAPI.AddComponents(componentInfos, assets);
        }

        public void AddThing(VisualElement dropZone, object eltDragged)
        {
            var panel = dropZone.userData as AssetGraphPanel;
            var thing = eltDragged as GenericThing;

            if (panel == null || thing == null)
            {
                return;
            }
            SketchAPI.AddDataSource(panel.GetData(), thing);
        }

        #endregion

        #region Graph

        public void AddGraph(VisualElement dropZone, object eltDragged)
        {
            var drop = dropZone.userData as AssetGraphPanel;
            var item = eltDragged as GraphAssetItem;

            if (item == null)
                return;

            if (drop is null)
                AddGraphToSelection(item);
            else
                (Intraverse.GraphEditor.Common.GraphEditor.controller as IntraverseGraphEditorController).AddGraphToObject(drop.GetData(), item.GraphId);
        }

        private void AddGraphToSelection(GraphAssetItem item)
        {
            foreach (AssetGraphPanel panel in SketchAPI.CurrentItemsSelected.ToArray())
            {
                (Intraverse.GraphEditor.Common.GraphEditor.controller as IntraverseGraphEditorController).AddGraphToObject(panel.GetData(), item.GraphId);
            }
        }

        #endregion

        #endregion

        #region Shortcuts

        /// <summary>
        /// Select all objects in the scene.
        /// </summary>
        public void SelectAll()
        {
            SketchAPI.StartMultiSelection();
            foreach (AssetGraphPanel panel in currentGraphPanels.Values)
            {
                panel.Select();
            }
            SketchAPI.StopMultiSelection();
        }


        /// <summary>
        /// Adds all the children of an Assetpanel to the selection
        /// </summary>
        public void AddAllChildrenToSelection(AssetGraphPanel panel)
        {
            SketchAPI.StartMultiSelection();
            panel.Select();
            SelectChildren(panel);
            SketchAPI.StopMultiSelection();
        }

        private void SelectChildren(AssetGraphPanel panel)
        {
            foreach (AssetGraphPanel child in panel.GetChildren())
            {
                child.Select();
                SelectChildren(child);
            }
        }

        #endregion

        #region Handle Events

        /// <summary>
        /// When a new project is created, reset the hierarchy and the viewport.
        /// </summary>
        private void ResetProject()
        {
            //Clear hierachy
            hierarchyListView.Clear();
            currentAssetsDisplayed.Clear();

            SceneGraphPanel.Instance.GetChildren().Clear();

            searchField.style.display = DisplayStyle.None;
            searchField.value = "";

            //SceneGraphPanel.Instance.ShowHierarchy();

            //Clean Cache
            UMI3DResourcesManager.Instance.ClearCache();

            //Delete Components UI
            foreach (KeyValuePair<Type, List<AbstractModifierInspector>> entry in currentComponentsDisplayedMultiObject)
                entry.Value.ForEach(modifierInspector => modifierInspector.Hide());
            currentComponentsDisplayedMultiObject.Clear();

            foreach (KeyValuePair<int, AbstractModifierInspector> entry in currentComponentsDisplayedSingleObject)
                entry.Value.Hide();
            currentComponentsDisplayedSingleObject.Clear();

            //layers 
            foreach (LayerGraphPanel layer in layers.Values)
                layer.ui.RemoveFromHierarchy();

            layers.Clear();
            layersSelectionMenu.style.display = DisplayStyle.None;
            lastUserInput = "";
            SceneGraphPanel.Instance.OpenFoldout(true);
            currentLayerDisplayLabel.text = SceneGraphPanel.Instance.GetName();
            currentLayerSelected = null;

            customHierarchy.Clear();
            customHierarchy.SetVisibility(false);

            foreach (var panel in currentGraphPanels.Values)
            {
                panel.Remove();
            }
            currentGraphPanels.Clear();

            GizmoDrawer.ResetViewportGizmos();
            GizmoDrawer.ClearGizmoToDraw();
        }

        /// <summary>
        /// Called when an AbstractAsset is added
        /// </summary>
        /// <param name="asset"></param>
        private void OnAssetAdded(AbstractAsset asset)
        {
            if (asset is SceneNode sceneNode)
            {
                SceneGraphPanel.Instance.SetAsset(sceneNode);

                return;
            }

            var newPanel = new AssetGraphPanel(asset);
            currentGraphPanels.Add(asset.id, newPanel);

            if (!(asset is GenericPart))
                if(!((asset as TwinAsset).isHidden))
                    SceneGraphPanel.Instance.AddChild(newPanel);

            if (asset is GenericPart part)
            {
                SketchAPI.OnPartLoaded(part, newPanel);
                if (part.model != null)
                {
                    //todo
                    //newPanel.material = part.model.Material;
                }
                else if (part.subModel != null)
                {
                    //newPanel.material = part.subModel.Material;
                }
            }
            else if (asset is GenericProduct product)
            {
                SketchAPI.OnAssetLoaded(product, newPanel);
            }
            else if (asset is TwinAsset twinAsset)
            {
                SketchAPI.OnAssetLoaded(twinAsset, newPanel);
                if (twinAsset.model != null)
                {
                    //todo
                    //newPanel.material = twinAsset.model.Material;
                }
            }
        }

        public void OnAssetComponentAdded(int assetId, AbstractComponent component)
        {
            AssetGraphPanel panel = FindPanel(assetId);

            if (panel == null)
                return;

            panel.AddComponent(component);

            if (!(component is MaterialIsolated) && !isMultiSelectionCurrentlyPerformed) // we don't want to select an object wich receive an Isolate Component.
            {
                SketchAPI.UnSelectAll();
                panel.Select();
            }
            else
                hasMutliSelectionReceivedANewComponent = true;

            if (isMultiSelectionCurrentlyPerformed)
                AddToObjectsModified(panel);
            else if (SketchAPI.CurrentItemsSelected.Contains(panel))
                DisplayComponentsUI();

            //Checks if the component define a viewport gizmo.
            AddViewportGizmoIfExists(panel, component);
        }

        /// <summary>
        /// If the component added added has a viewport gizmo, draws it.
        /// </summary>
        /// <param name="component"></param>
        private void AddViewportGizmoIfExists(AssetGraphPanel panel, AbstractComponent component)
        {
            string componentTypeName = component.GetType().ToString();

            if (SketchAPI.GetComponents().TryGetValue(componentTypeName, out ComponentInformation info))
            {
                Type componentGizmoType = GetComponentViewportGizmoType(info, componentTypeName);

                if (componentGizmoType != null)
                {
                    ComponentViewportGizmoDrawer drawer = Activator.CreateInstance(componentGizmoType) as ComponentViewportGizmoDrawer;
                    GizmoDrawer.AddViewportGizmo(component.id, drawer);
                    drawer.UpdateData(panel, component.GetInformation());
                }
            }
        }

        public void OnAssetComponentRemoved(int assetId, AbstractComponent component)
        {
            AssetGraphPanel panel = FindPanel(assetId);

            if (panel == null)
                return;

            panel.RemoveComponent(component.id);

            if (SketchAPI.CurrentItemsSelected.Contains(panel) && !isMultiSelectionCurrentlyPerformed)
                DisplayComponentsUI();
            else if (!isMultiSelectionCurrentlyPerformed)
            {
                SketchAPI.UnSelectAll();
                panel.Select();
            }

            if (isMultiSelectionCurrentlyPerformed)
                AddToObjectsModified(panel);

            GizmoDrawer.RemoveViewportGizmo(component.id);
        }

        public void OnAssetLabelModified(int assetId, string label)
        {
            AssetGraphPanel panel = FindPanel(assetId);

            if (panel == null)
                return;

            panel.SetName(label);

            if (isMultiSelectionCurrentlyPerformed)
                AddToObjectsModified(panel);
            else if (SketchAPI.CurrentItemsSelected.Contains(panel))
            {
                UpdateInspectorLabel();
            }
        }

        public void OnAssetAlwaysVisibleModified(int assetId, bool alwaysVisible)
        {
            AssetGraphPanel panel = FindPanel(assetId);

            if (panel == null)
                return;

            if (isMultiSelectionCurrentlyPerformed)
                AddToObjectsModified(panel);
            else if (SketchAPI.CurrentItemsSelected.Contains(panel))
                UpdateInspectorProperties();
        }

        public void OnAssetFailedToLoadModified(int assetId, bool failedToLoad)
        {

        }

        public void OnAssetPositionModified(int assetId, Vector3Dto position)
        {
            AssetGraphPanel panel = FindPanel(assetId);

            if (panel == null)
                return;

            if (isMultiSelectionCurrentlyPerformed)
                AddToObjectsModified(panel);
            else if (SketchAPI.CurrentItemsSelected.Contains(panel))
                UpdateInspectorTransform();
        }

        public void OnAssetRotationModified(int assetId, Vector3Dto rotation)
        {
            AssetGraphPanel panel = FindPanel(assetId);

            if (panel == null)
                return;

            if (isMultiSelectionCurrentlyPerformed)
                AddToObjectsModified(panel);
            else if (SketchAPI.CurrentItemsSelected.Contains(panel))
                UpdateInspectorTransform();
        }

        public void OnAssetScaleModified(int assetId, Vector3Dto scale)
        {
            AssetGraphPanel panel = FindPanel(assetId);

            if (panel == null)
                return;

            if (isMultiSelectionCurrentlyPerformed)
                AddToObjectsModified(panel);
            else if (SketchAPI.CurrentItemsSelected.Contains(panel))
                UpdateInspectorTransform();
        }

        public void OnAssetImmersiveOnlyModified(int assetId, bool immersiveOnly)
        {
            AssetGraphPanel panel = FindPanel(assetId);

            if (panel == null)
                return;

            if (isMultiSelectionCurrentlyPerformed)
                AddToObjectsModified(panel);
            else if (SketchAPI.CurrentItemsSelected.Contains(panel))
                UpdateInspectorProperties();
        }

        public void OnAssetTraversableModified(int assetId, bool traversable)
        {
            AssetGraphPanel panel = FindPanel(assetId);

            if (panel == null)
                return;

            if (isMultiSelectionCurrentlyPerformed)
                AddToObjectsModified(panel);
            else if (SketchAPI.CurrentItemsSelected.Contains(panel))
                UpdateInspectorProperties();
        }

        public void OnAssetBlockingInteractionModified(int assetId, bool traversable)
        {
            AssetGraphPanel panel = FindPanel(assetId);

            if (panel == null)
                return;

            if (isMultiSelectionCurrentlyPerformed)
                AddToObjectsModified(panel);
            else if (SketchAPI.CurrentItemsSelected.Contains(panel))
                UpdateInspectorProperties();
        }

        public void OnAssetPartOfNavMeshModified(int assetId, bool partOfNavMesh)
        {
            AssetGraphPanel panel = FindPanel(assetId);

            if (panel == null)
                return;

            if (isMultiSelectionCurrentlyPerformed)
                AddToObjectsModified(panel);
            else if (SketchAPI.CurrentItemsSelected.Contains(panel))
                UpdateInspectorProperties();
        }

        public void OnAssetVisibleModified(int assetId, bool visible)
        {
            AssetGraphPanel panel = FindPanel(assetId);

            if (panel == null)
                return;

            if (visible && panel.isHidden)
            {
                panel.Show();

                if (customHierarchy.IsVisible())
                    customHierarchy.Refresh();
            }
            else if (!visible && !panel.isHidden)
            {
                panel.Hide();

                if (customHierarchy.IsVisible())
                    customHierarchy.Refresh();
            }
        }

        public void OnAssetMaterialOverrideStateModified(int assetId, bool state)
        {

        }

        public void OnAssetMaterialAdded(int assetId, MaterialOverrider material)
        {

        }

        public void OnAssetMaterialRemoved(int assetId, MaterialOverrider material)
        {

        }

        public void OnAssetPositionTransformModifiableModified(int assetId, Vector3 positionTransformModifiable)
        {
            AssetGraphPanel panel = FindPanel(assetId);

            if (panel == null)
                return;

            if (isMultiSelectionCurrentlyPerformed)
                AddToObjectsModified(panel);
            else if (SketchAPI.CurrentItemsSelected.Contains(panel))
                UpdateInspectorTransform();
        }

        public void OnAssetRotationTransformModifiableModified(int assetId, Vector3 rotationTransformModifiable)
        {
            AssetGraphPanel panel = FindPanel(assetId);

            if (panel == null)
                return;

            if (isMultiSelectionCurrentlyPerformed)
                AddToObjectsModified(panel);
            else if (SketchAPI.CurrentItemsSelected.Contains(panel))
                UpdateInspectorTransform();
        }

        public void OnAssetScaleTransformModifiableModified(int assetId, bool scaleTransformModifiable)
        {
            AssetGraphPanel panel = FindPanel(assetId);

            if (panel == null)
                return;

            if (isMultiSelectionCurrentlyPerformed)
                AddToObjectsModified(panel);
            else if (SketchAPI.CurrentItemsSelected.Contains(panel))
                UpdateInspectorTransform();
        }

        /// <summary>
        /// Action done in : <see cref="OnAssetParentChanged(int, int, int)"/> & <see cref="OnAssetPositionAsChildModified(int, int)"/>
        /// </summary>
        /// <param name="assetId"></param>
        /// <param name="newChildId"></param>
        /// <param name="childPosition"></param>
        public void OnAssetAddChild(int assetId, int newChildId, int childPosition)
        {

        }

        public void OnAssetPositionAsChildModified(int assetId, int positionAsChild)
        {
            AssetGraphPanel panel = FindPanel(assetId);

            if (panel == null)
                return;

            panel.GetParent().AddChild(panel, positionAsChild);
        }

        /// <summary>
        /// Action done in : <see cref="OnAssetParentChanged(int, int, int)"/> & <see cref="OnAssetPositionAsChildModified(int, int)"/>
        /// </summary>
        /// <param name="assetId"></param>
        /// <param name="newChildId"></param>
        public void OnAssetRemoveChild(int assetId, int newChildId)
        {

        }

        public void OnAssetParentChanged(int assetId, int newParentId, int positionAsChild)
        {
            AssetGraphPanel panel = FindPanel(assetId);
            AssetGraphPanel parentPanel = FindPanel(newParentId);

            if (panel == null || parentPanel == null)
                return;

            parentPanel.AddChild(panel, positionAsChild);
        }

        public void OnAssetDataSourceAdded(int assetId, DataSource dataSource)
        {
            AssetGraphPanel panel = FindPanel(assetId);

            if (panel == null)
                return;

            panel.AddDataSource(dataSource);

            if (isMultiSelectionCurrentlyPerformed)
                AddToObjectsModified(panel);
            else if (SketchAPI.CurrentItemsSelected.Contains(panel))
                DisplayIOT();
        }

        public void OnAssetDataSourceRemoved(int assetId, DataSource dataSource)
        {
            AssetGraphPanel panel = FindPanel(assetId);

            if (panel == null)
                return;

            panel.RemoveDataSource(dataSource.id);

            if (isMultiSelectionCurrentlyPerformed)
                AddToObjectsModified(panel);
            else if (SketchAPI.CurrentItemsSelected.Contains(panel))
                DisplayIOT();
        }

        public void OnAssetConnectorModified(int assetId, IConnector connector)
        {
            AssetGraphPanel panel = FindPanel(assetId);

            if (panel == null)
                return;

            panel.connectorName = connector?.GetName() ?? "";
        }

        public void OnProductFullyLoaded(int productId)
        {
            AssetGraphPanel panel = FindPanel(productId);

            if (panel == null)
                return;

            panel.isLoading = false;
        }

        /// <summary>
        /// When a, AbstractAsset is removed from the scene, deletes its panel
        /// </summary>
        /// <param name="asset"></param>
        private void OnAssetRemoved(int id)
        {
            AssetGraphPanel panel = FindPanel(id);

            if (customHierarchy.IsVisible())
            {
                customHierarchy.GetAssetItem(panel)?.Remove();
            }

            if (panel != null)
            {
                RemovePanel(panel);
            }
        }
        private void MaterialModified(MaterialSO materialSO)
        {
            MaterialMemory.GetMaterialFromMaterialSO(materialSO, (material) =>
            {

            });
        }

        private void ComponentModified(AbstractComponent component)
        {
            if (!isMultiSelectionCurrentlyPerformed)
                UpdateInspectorComponent(component);
            else
                componentModified = component;

            AssetGraphPanel panel = FindPanel((component.GetCollection() as AbstractAsset).id);

            if (component is AbstractMaterialComponent mat)
            {
                panel.ChangeMaterial(mat.GetMaterials());
            }

            GizmoDrawer.UpdateViewportGizmo(panel, component);
        }

        /// <summary>
        /// Removes a panel (from the hierachy and the viewport).
        /// </summary>
        /// <param name="panel"></param>
        /// <param name="removeChildren">if true removes also all its children.</param>
        private void RemovePanel(AssetGraphPanel panel, bool removeChildren = true)
        {
            if (removeChildren)
            {
                foreach (AssetGraphPanel child in panel.GetChildren().ToList())
                {
                    RemovePanel(child);
                }
            }

            if (currentGraphPanels.ContainsKey(panel.Id))
                currentGraphPanels.Remove(panel.Id);

            panel.Remove();
        }

        private void OnMultiSelectionStart()
        {
            isMultiSelectionCurrentlyPerformed = true;
            assetsModified.Clear();
            hasMutliSelectionReceivedANewComponent = false;
            componentModified = null;
        }

        /// <summary>
        /// Update the inspector after modifications on mutliple assets/components at the same time.
        /// </summary>
        private void OnMultiSelectionStop()
        {
            isMultiSelectionCurrentlyPerformed = false;
            if (SketchAPI.CurrentItemsSelected.Count > 0 && SketchAPI.CurrentItemsSelected.Intersect(assetsModified).ToArray().Length > 0)
            {
                UpdateInspectorTransform();
                UpdateInspectorProperties();
            }

            if (hasMutliSelectionReceivedANewComponent)
            {
                DisplayComponentsUI();
            }

            if (componentModified != null)
            {
                UpdateInspectorComponent(componentModified);
                componentModified = null;
            }
            assetsModified.Clear();
        }

        private void AddToObjectsModified(AssetGraphPanel panel)
        {
            if (!assetsModified.Contains(panel))
                assetsModified.Add(panel);
        }

        private void OnLayerAdded(Layer layer)
        {
            var newLayer = new LayerGraphPanel(layer);
            layers.Add(layer.id, newLayer);
            layersSelectionMenu.Add(newLayer.ui);
        }

        private void OnLayerModified(Layer layer)
        {
            if (layers.ContainsKey(layer.id))
            {
                LayerGraphPanel layerPanel = layers[layer.id];
                layerPanel.SetLayer(layer);
                if (currentLayerSelected == layers[layer.id])
                {
                    DisplayLayerContent(layerPanel);
                }
            }
            else
            {
                Debug.LogError("Layer " + layer.name + " was modified but it does not exist for the SketchAPI");
            }
        }

        private void OnLayerRemoved(Layer layer)
        {
            if (layers.ContainsKey(layer.id))
            {
                layers[layer.id].ui.RemoveFromHierarchy();
                layers.Remove(layer.id);
            }
            else
            {
                Debug.LogError("Layer " + layer.name + " was removed but it does not exist for the SketchAPI");
            }
        }

        #endregion

        #endregion
    }
}

