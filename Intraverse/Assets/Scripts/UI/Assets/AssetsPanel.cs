using DigitalTwinMaker.Connector;
using DigitalTwinMaker.DragAndDrop;
using DigitalTwinMaker.PopUp;
using DigitalTwinMaker.Scene;
using DigitalTwinMaker.UI;
using DigitalTwinMaker.UI.Manipulators;
using Dreamtime.inputs;
using Dreamtime.Pose;
using Gfi.Utils.Json;
using Intraverse.Common.Logging;
using Intraverse.Front.Sketcher.Windows;
using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Common.Model;
using Intraverse.GraphEditor.Implementation;
using Intraverse.GraphEditor.Implementation.Controller;
using Intraverse.GraphEditor.Implementation.View;
using Intraverse.UI;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;
using static PlayAPI;

namespace DigitalTwinMaker.Assets
{
    /// <summary>
    /// This class holds all the data of the assets in general for the assetsTab (UI).
    /// </summary>
    public class AssetsPanel : inetum.unityUtils.Singleton<AssetsPanel>
    {
        #region Fields

        public List<AbstractAssetItem> assetsList;

        private readonly Dictionary<string, AbstractAssetItem> assetsLibraryItems = new();

        public IReadOnlyCollection<AbstractAssetItem> ResourceItems => this.assetsLibraryItems.Values.Where(item => item is ResourceItem).ToArray();

        private Dictionary<ulong, GraphAssetItem> graphToAsset = new();

        /// <summary>
        /// Associate a graph to its GraphAssettItem.
        /// </summary>
        internal IReadOnlyDictionary<ulong, GraphAssetItem> GraphToAsset => this.graphToAsset;

        public FolderItem assetLibraryRoot;
        public FolderItem ImportedAsset;
        public FolderItem Libraries;

        // UI related
        public VisualElement Root { get; private set; }

        private VisualElement assetsExplorer;

        private VisualElement assetsExplorerContainerViewThumbnails;
        private VisualElement assetsExplorerContainerViewList;

        private ScrollView assetsLibrariesContainer;
        private VisualElement assetsLibrariesHierarchyContainer;
        private VisualElement assetsLibrariesResearchContainer;

        private Label assetsLibrariesLabel;

        private VisualElement assetsExplorerPath;

        private Label propertiesFileType;
        private Label propertiesName;
        private Label propertiesConnector;
        private VisualElement propertiesPreview;
        private Button searchBtn;
        private TextField searchField;
        private Button searchAssetsExplorerBtn;
        private TextField searchAssetsExplorerField;

        //Button 
        private Button listAssetsDisplay;
        private Button thumbnailAssetsDisplay;
        private bool folderWasOpenedLastFrame = false;

        // Multi Select
        private AbstractAssetItem lastAssetClicked = null;
        private AssetsLibraryItem lastItemClicked = null;

        public AssetsLibraryItem AssetWhoseContentDisplayedInExplorer { get; private set; }

        private readonly IWindowManager windowManager;

        private readonly IGenericLogger logger;

        #endregion

        #region Methods

        #region Init

        public AssetsPanel() : base() { }

        public AssetsPanel(VisualElement root, IWindowManager windowManager, IGenericLogger logger) : this()
        {
            this.assetsList = new List<AbstractAssetItem>();
            this.windowManager = windowManager;
            this.logger = logger;

            SketchAPI.onConnectorAdded.AddListener(OnConnectorAdded);
            SketchAPI.onConnectorUpdated.AddListener(OnConnectorUpdated);

            SketchAPI.OnAssetMaterialCreated += (OnMaterialAssetCreated);
            SketchAPI.OnAssetMaterialDestroyed += (OnMaterialAssetDestroyed);

            SketchAPI.OnAssetScriptableObjectCreated += OnScriptableObjectAssetCreated;
            SketchAPI.OnAssetScriptableObjectDestroyed += OnScriptableObjectAssetDestroyed;

            SketchAPI.OnConnectorDeleted += OnConnectorDeleted;

            SketchAPI.OnDataSourceLoaded += OnDataSourceLoaded;
            SketchAPI.OnResourceAdded += OnResourceAdded;
            SketchAPI.OnResourceDeleted += OnResourceDeleted;
            SketchAPI.OnResourceModified += OnResourceModified;

            var graphController = Intraverse.GraphEditor.Common.GraphEditor.controller as IntraverseGraphEditorController;
            graphController.OnGraphCreated += OnGraphCreated;
            graphController.OnGraphModified += OnGraphModified;
            graphController.OnGraphDeleted += OnGraphDeleted;

            SketchAPI.OnReset += OnProjectReset;

            Root = root.Q<VisualElement>("assets");

            BindAssetTab();

            SketchAPI.OnLoadFinished += (ProjectType type) =>
            {
                CreateDefaultFolders();
                this.assetLibraryRoot.OpenFolder();
                this.assetLibraryRoot.Select(true);

                if (type == ProjectType.XRStories)
                {
                    this.assetLibraryRoot.RemoveChild(this.assetsLibraryItems["Sketcher assets"]);
                    this.assetLibraryRoot.Select(true);
                }
            };
        }

        #region UI Binding
        private void BindAssetTab()
        {
            this.assetsLibrariesContainer = this.Root.Q<ScrollView>("assetsLibrariesContainer");

            this.assetsLibrariesResearchContainer = this.Root.Q<VisualElement>("assetsLibrariesResearchContainer");
            this.assetsLibrariesHierarchyContainer = this.Root.Q<VisualElement>("assetsLibrariesHierarchyContainer");

            this.assetsExplorerContainerViewThumbnails = this.Root.Q<VisualElement>("assetsExplorerContainerViewThumbnails");
            this.assetsExplorerContainerViewThumbnails.Q<VisualElement>("unity-content-container").style.flexDirection = FlexDirection.Row;
            this.assetsExplorerContainerViewThumbnails.Q<VisualElement>("unity-content-container").style.overflow = Overflow.Hidden;
            this.assetsExplorerContainerViewThumbnails.Q<VisualElement>("unity-content-container").style.flexWrap = Wrap.Wrap;

            this.assetsExplorerContainerViewList = this.Root.Q<VisualElement>("assetsExplorerContainerViewList");

            this.assetsExplorer = this.Root.Q<VisualElement>("assetsExplorer");
            this.assetsExplorer.AddManipulator(new DropManipulator(DragType.AssetsLibraryReorganization));
            this.assetsExplorer.RegisterCallback<MouseDownEvent>(e =>
            {
                if (e.clickCount == 1)
                {
                    if (e.button == 0)
                    {
                        SketchAPI.UnSelectAllAssetsExplorerItems();
                    }
                    else if (e.button == 1)
                    {
                        List<(string, Action<string>)> matLst = SketchAPI.GetMaterialType();
                        List<(string, Action<string>)> soLst = SketchAPI.GetScriptableObjectType();
                        ContextualMenu.Instance.OpenAssetExplorerMenu();

                        string path = this.AssetWhoseContentDisplayedInExplorer.GetPath();

                        foreach ((string, System.Action<string>) m in soLst)
                            ContextualMenu.Instance.AddCustomButton($"Create SO {m.Item1}", () => { m.Item2?.Invoke(path); });

                        if (this.AssetWhoseContentDisplayedInExplorer.canModify)
                            ContextualMenu.Instance.AddCustomButton("Create folder", () => AddNewFolder());

                        ContextualMenu.Instance.AddCustomButton("Create graph",
                            () => GraphEditor.controller.CreateGraph(Graph.DEFAULT_GRAPH_TYPE));

                        ContextualMenu.Instance.AddCustomButton("Create remote graph",
                            () => GraphEditor.controller.CreateGraph(IntraverseGraphTypes.REMOTE_GRAPH_TYPE));
                    }
                }
            });

            this.Root.Q<VisualElement>("assetsLibrariesContainer").RegisterCallback<MouseDownEvent>(e =>
            {
                if (e.clickCount == 1)
                {
                    if (e.button == 0)
                    {
                        SketchAPI.UnSelectAllAssetsExplorerItems();
                    }
                    else if (e.button == 1)
                    {
                        ContextualMenu.Instance.OpenAssetLibraryMenu();
                    }
                }
            });

            this.assetsExplorerPath = this.Root.Q<VisualElement>("assetsExplorerPath");

            this.propertiesFileType = this.Root.Q<Label>("propertiesFileType");
            this.propertiesName = this.Root.Q<Label>("propertiesName");
            this.propertiesConnector = this.Root.Q<Label>("propertiesConnector");
            this.propertiesPreview = this.Root.Q<VisualElement>("propertiesPreview");
            this.propertiesPreview.AddManipulator(new ForceSquareShapeManipulator());

            //Root
            this.assetsLibrariesHierarchyContainer.Add(new VisualElement() { name = "foldoutContent" });
            this.assetLibraryRoot = new FolderItem("Project", this.assetsLibrariesHierarchyContainer);

            //Buttons
            this.listAssetsDisplay = this.Root.Q<Button>("listAssetsDisplay");
            this.listAssetsDisplay.clickable.clicked += () =>
            {
                UIManager.SetVisible(this.thumbnailAssetsDisplay, true);
                UIManager.SetVisible(this.listAssetsDisplay, false);
                UIManager.SetVisible(this.assetsExplorerContainerViewThumbnails, true);
                UIManager.SetVisible(this.assetsExplorerContainerViewList, false);
            };
            this.thumbnailAssetsDisplay = this.Root.Q<Button>("thumbnailAssetsDisplay");
            this.thumbnailAssetsDisplay.clickable.clicked += () =>
            {
                UIManager.SetVisible(this.thumbnailAssetsDisplay, false);
                UIManager.SetVisible(this.listAssetsDisplay, true);
                UIManager.SetVisible(this.assetsExplorerContainerViewThumbnails, false);
                UIManager.SetVisible(this.assetsExplorerContainerViewList, true);
            };

            // To be able to add a new Folder
            Button addFolderLibrary = this.Root.Q<Button>("addFolderLibrary");
            addFolderLibrary.clickable.clicked += AddNewFolder;
            addFolderLibrary.AddManipulator(new ToolTipManipulator(UIManager.Instance.toolTip, ToolTipPositionningHint.Top));

            //to be able to open
            Button deleteBinLibrary = this.Root.Q<Button>("binLibrary");
            deleteBinLibrary.clickable.clicked += () =>
            {
                UIManager.Instance.OpenDeleteObjectsPopUp();
            };
            deleteBinLibrary.AddManipulator(new ToolTipManipulator(UIManager.Instance.toolTip, ToolTipPositionningHint.Top));

            // Assets Label
            this.assetsLibrariesLabel = this.Root.Q<Label>("assetsLibrariesLabel");
            this.assetsLibrariesLabel.RegisterCallback<MouseEnterEvent>(e =>
            {
                this.assetsLibrariesLabel.style.backgroundColor = new StyleColor(new Color(0f, 0f, 0f, 0.4f));
            });
            this.assetsLibrariesLabel.RegisterCallback<MouseLeaveEvent>(e =>
            {
                this.assetsLibrariesLabel.style.backgroundColor = new StyleColor(new Color(0f, 0f, 0f, 0f));
            });
            this.assetsLibrariesLabel.RegisterCallback<MouseDownEvent>(e =>
            {
                this.assetsLibrariesLabel.style.color = new StyleColor(new Color(1f, 0.7f, 0.16f, 1f));
            });
            this.assetsLibrariesLabel.RegisterCallback<MouseUpEvent>(e =>
            {
                SketchAPI.UnSelectAllAssetsExplorerItems();
                this.assetLibraryRoot?.Select(true);

                this.assetsLibrariesLabel.style.color = new StyleColor(new Color(1f, 1f, 1f, 1f));
            });

            BindResearchButtons();
        }

        /// <summary>
        /// Binds the UI to enable users to create a new folder in the AssetsLibrary
        /// </summary>
        private void AddNewFolder()
        {
            FolderItem item = AddNewFolder("New Folder");
            //4. Focus to edit the name
            SketchAPI.UnSelectAllAssetsExplorerItems();
            OnUpdateAssetExplorer(item.GetParent() as AssetsLibraryItem);
            item.Select();
            item.FocusToModifyName();
        }

        private FolderItem AddNewFolder(string name)
        {
            //1.Create new folder

            var newFolder = new FolderItem(name, true);
            AssetsLibraryItem selectedAsset;

            //2. Find it parent.
            var selectedFolders = SketchAPI.AssetsLibraryItemsSelected.Where(a => a is FolderItem && a.canModify).ToList();

            if (selectedFolders.Count > 0)
                selectedAsset = SketchAPI.AssetsLibraryItemsSelected[selectedFolders.Count - 1];
            else if (this.AssetWhoseContentDisplayedInExplorer != null && this.AssetWhoseContentDisplayedInExplorer is FolderItem && this.AssetWhoseContentDisplayedInExplorer.canModify)
            {
                selectedAsset = this.AssetWhoseContentDisplayedInExplorer;
            }
            else
            {
                selectedAsset = this.assetLibraryRoot;
            }

            if (selectedAsset == this.assetLibraryRoot)
            {
                selectedAsset.AddChild(newFolder, 0);
            }
            else
            {
                selectedAsset.AddChild(newFolder, selectedAsset.GetPositionAsChildInAssetLibrary());
            }

            /*if (SketchAPI.AssetsLibraryItemsSelected.Count > 1)
            {
                foreach (var item in SketchAPI.AssetsLibraryItemsSelected)
                {
                    newFolder.AddChild(item);
                }
            }*/

            //3.Prevent having another item with the same name
            newFolder.SetName(name, true);

            return newFolder;
        }

        /// <summary>
        /// Binds search fields to enable users to search for assets in the AssetsLibrary and AssetsExplorer
        /// </summary>
        private void BindResearchButtons()
        {
            //Search Button Assets Libraries
            this.searchBtn = this.Root.Q<Button>("searchAssetsLibraries");
            this.searchField = this.Root.Q<TextField>("searchAssetsLibrariesInput");
            this.searchField.style.display = DisplayStyle.None;

            this.searchField.RegisterCallback<FocusInEvent>(e => UIManager.Instance.AddVisualElementModified(this.searchField));
            this.searchField.RegisterCallback<FocusOutEvent>(e => UIManager.Instance.RemoveVisualElementModified(this.searchField));

            this.searchBtn.clickable.clicked += () =>
            {
                if (this.searchField.resolvedStyle.display == DisplayStyle.None)
                {
                    this.searchField.style.display = DisplayStyle.Flex;
                }
                else
                {
                    this.searchField.style.display = DisplayStyle.None;
                    this.searchField.value = "";
                }
            };

            this.searchField.RegisterValueChangedCallback(e =>
            {
                OnUserSearchInHierarchy(e.newValue);
            });

            //Search Button Assets Explorer
            this.searchAssetsExplorerBtn = this.Root.Q<Button>("searchAssetsExplorer");
            this.searchAssetsExplorerField = this.Root.Q<TextField>("searchAssetsExplorerInput");
            this.searchAssetsExplorerField.style.display = DisplayStyle.None;

            this.searchAssetsExplorerField.RegisterCallback<FocusInEvent>(e => UIManager.Instance.AddVisualElementModified(this.searchAssetsExplorerField));
            this.searchAssetsExplorerField.RegisterCallback<FocusOutEvent>(e => UIManager.Instance.RemoveVisualElementModified(this.searchAssetsExplorerField));

            this.searchAssetsExplorerBtn.clickable.clicked += () =>
            {
                if (this.searchAssetsExplorerField.resolvedStyle.display == DisplayStyle.None)
                {
                    this.searchAssetsExplorerField.style.display = DisplayStyle.Flex;
                }
                else
                {
                    this.searchAssetsExplorerField.style.display = DisplayStyle.None;
                    this.searchAssetsExplorerField.value = "";
                }
            };

            this.searchAssetsExplorerField.RegisterValueChangedCallback(e =>
            {
                OnUpdateAssetExplorer(this.AssetWhoseContentDisplayedInExplorer ?? this.assetLibraryRoot, e.newValue);
            });
        }

        #endregion

        /// <summary>
        /// Creates the default folders available in the AssetsLibrary panel.
        /// </summary>
        private void CreateDefaultFolders()
        {
            if (!this.assetsLibraryItems.Select(a => a.Value as FolderItem).Where(f => f != null).Any(f => f.AssetName == "Imported Asset"))
            {
                this.ImportedAsset = AddNewFolder("Imported Asset");
            }

            var standardAssetsFolder = this.assetsLibraryItems["Sketcher assets"] as AssetsLibraryItem;

            IEnumerable<ComponentInformation> components = SketchAPI.GetComponents().Values
                .Where(c => !c.hideAddToAsset && !c.isMaterial && c.pathInExporer != string.Empty).OrderBy(i => i.label);

            LoadComponentFolder(standardAssetsFolder, components);

            IEnumerable<MaterialAssetInformation> materialAssets = SketchAPI.GetMaterialAssets().Values.OrderBy(i => i.label);

            LoadMaterialAssetFolder(standardAssetsFolder, materialAssets);

            if (standardAssetsFolder.isSelected)
            {
                standardAssetsFolder.Select(true);
            }
        }

        /// <summary>
        /// Creates ComponentItem (Asset Explorer UI) for given components and adds those items to parent (if they do not already) exist with empty data.
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="components"></param>
        private void LoadComponentFolder(AssetsLibraryItem parent, IEnumerable<ComponentInformation> components)
        {
            foreach (ComponentInformation info in components)
            {
                if (this.assetsLibraryItems.ContainsKey(info.type))
                {
                    (this.assetsLibraryItems[info.type] as ComponentItem).SetComponent(info.type);
                }
                else
                {
                    if (parent == null)
                    {
                        //Debug.LogError("Error");
                    }
                    else
                    {
                        //1. Create the subfolders required.

                        string[] directories = info.pathInExporer.Split('/');
                        AssetsLibraryItem currentDirectory = parent;
                        foreach (string directory in directories)
                        {
                            if (string.IsNullOrEmpty(directory))
                            {
                                continue;
                            }

                            if (currentDirectory.GetChildren().Find(child => child.AssetName == directory) is not AssetsLibraryItem newDirectory)
                            {
                                newDirectory = new FolderItem(directory, false);
                                currentDirectory.AddChild(newDirectory);
                            }

                            currentDirectory = newDirectory;
                        }

                        //2.Add the ComponentItem in the correct folder.
                        currentDirectory.AddChild(new ComponentItem(new AssetComponentInformation(null, null, info.type, info.label, info.type), false));
                    }
                }
            }
        }

        /// <summary>
        /// Creates MaterialAssetItem (Asset Explorer UI) for given MaterialAssets and adds those items to parent (if they do not already) exist with empty data.
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="materials"></param>
        private void LoadMaterialAssetFolder(AssetsLibraryItem parent, IEnumerable<MaterialAssetInformation> materials)
        {
            foreach (MaterialAssetInformation info in materials)
            {
                if (this.assetsLibraryItems.ContainsKey(info.id))
                {
                    (this.assetsLibraryItems[info.id] as MaterialAssetItem).SetMaterial(info.id);
                }
                else
                {
                    if (parent == null)
                    {
                        //Debug.LogError("Error");
                    }
                    else
                    {
                        //1. Create the subfolders required.

                        string[] directories = info.pathInExporer.Split('/');
                        AssetsLibraryItem currentDirectory = parent;
                        foreach (string directory in directories)
                        {
                            if (string.IsNullOrEmpty(directory))
                            {
                                continue;
                            }

                            if (currentDirectory.GetChildren().Find(child => child.AssetName == directory) is not AssetsLibraryItem newDirectory)
                            {
                                newDirectory = new FolderItem(directory, false);
                                currentDirectory.AddChild(newDirectory);
                            }

                            currentDirectory = newDirectory;
                        }

                        //2.Add the ComponentItem in the correct folder.
                        currentDirectory.AddChild(new MaterialAssetItem(info, false));
                    }
                }
            }
        }

        #endregion

        #region Debug fonction 
        /// <summary>
        /// Debug Test
        /// </summary>
        public void DisplayHierarchy()
        {
            DisplayHierarchy(this.assetLibraryRoot, 0);
        }

        private void DisplayHierarchy(AbstractAssetItem panel, int level)
        {
            string decalage = "";

            for (int i = 0; i < level; i++)
            {
                decalage += " * ";
            }

            Debug.Log(decalage + " " + panel.AssetName + " " + panel.Id);

            level++;

            foreach (AbstractAssetItem child in panel.GetChildren())
            {
                DisplayHierarchy(child, level);
            }
        }

        #endregion

        #region Manage AssetsPanel Data

        /// <summary>
        /// Registers a new <see cref="AbstractAssetItem"/> to this manager.
        /// </summary>
        /// <param name="item"></param>
        public void AddAssetsLibraryItems(AbstractAssetItem item)
        {
            if (this.assetsLibraryItems.ContainsKey(item.Id))
                Debug.LogError("Error : the assetsPanel already contains an item this key : " + item.Id);
            else
                this.assetsLibraryItems.Add(item.Id, item);
        }

        /// <summary>
        /// Unregisters a <see cref="AbstractAssetItem"/> to this manager.
        /// </summary>
        /// <param name="item"></param>
        public void RemoveAssetItems(AbstractAssetItem item)
        {
            if (this.assetsLibraryItems.ContainsKey(item.Id))
                this.assetsLibraryItems.Remove(item.Id);
        }

        /// <summary>
        /// Returns true if the <see cref="AbstractAssetItem"/> with <paramref name="key"/> exists for this manager.
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        public bool IsAssetsLibraryItemsContainsKey(string key)
        {
            return this.assetsLibraryItems.ContainsKey(key);
        }

        private readonly List<AssetsLibraryItem> currentAssetLibraryItemsVisible = new();

        private void ComputeCurrentAssetLibraryItemVisible(AssetsLibraryItem item, int level)
        {
            this.currentAssetLibraryItemsVisible.Add(item);

            level++;

            if (item.isFoldoutOpen)
            {
                foreach (AssetsLibraryItem child in item.GetChildren())
                    ComputeCurrentAssetLibraryItemVisible(child, level);
            }
        }

        /// <summary>
        /// Selects all visible items between itemsWhichWasSelected and the first item already selected in the Asset Libary.
        /// </summary>
        /// <param name="itemWhichWasClicked"></param>
        private void SelectMultipleLibraryItems(AssetsLibraryItem itemWhichWasClicked)
        {
            this.currentAssetLibraryItemsVisible.Clear();

            int newItemId = -1;
            int lastItemSelectedId = -1;

            ComputeCurrentAssetLibraryItemVisible(this.assetLibraryRoot, 0);

            foreach (AbstractAssetItem libItem in SketchAPI.AssetsExplorerItemsSelected)
            {
                if (!this.currentAssetLibraryItemsVisible.Contains(libItem))
                {
                    SketchAPI.UnSelectAllAssetsExplorerItems();
                    itemWhichWasClicked.Select(true);

                    return;
                }
            }

            for (int i = 0; i < this.currentAssetLibraryItemsVisible.Count; i++)
            {
                if (this.currentAssetLibraryItemsVisible[i] == itemWhichWasClicked)
                    newItemId = i;

                if (this.currentAssetLibraryItemsVisible[i] == this.lastItemClicked)
                    lastItemSelectedId = i;

                if (newItemId != -1 && lastItemSelectedId != -1)
                    break;
            }

            if (lastItemSelectedId == -1)
                lastItemSelectedId = 0;

            if (newItemId > lastItemSelectedId)
            {
                for (int i = lastItemSelectedId; i <= newItemId; i++)
                    this.currentAssetLibraryItemsVisible[i].Select();
            }
            else
            {
                for (int i = newItemId; i <= lastItemSelectedId; i++)
                    this.currentAssetLibraryItemsVisible[i].Select();
            }
        }

        /// <summary>
        /// Selects all visible items between itemsWhichWasSelected and the first item already selected in the Asset Explorer.
        /// </summary>
        /// <param name="itemWhichWasClicked"></param>
        private void SelectMultipleExplorerItems(AbstractAssetItem itemWhichWasClicked)
        {
            var libItems = this.AssetWhoseContentDisplayedInExplorer.GetChildren().Where(i => i is AssetsLibraryItem).OrderBy(i => i.AssetName).ToList();
            var otherItems = this.AssetWhoseContentDisplayedInExplorer.GetChildren().Except(libItems).OrderBy(i => i.AssetName).ToList(); ;
            libItems.AddRange(otherItems);

            List<AbstractAssetItem> visibleItems = libItems;

            foreach (AssetsLibraryItem libItem in SketchAPI.AssetsLibraryItemsSelected)
            {
                if (!visibleItems.Contains(libItem))
                {
                    SketchAPI.UnSelectAllAssetsExplorerItems();
                    itemWhichWasClicked.Select();

                    return;
                }
            }

            int newItemId = -1;
            int firstObjectAlreadySelectedId = -1;

            for (int i = 0; i < visibleItems.Count; i++)
            {
                if (visibleItems[i] == itemWhichWasClicked)
                    newItemId = i;

                if (visibleItems[i] == this.lastAssetClicked)
                    firstObjectAlreadySelectedId = i;

                if (newItemId != -1 && firstObjectAlreadySelectedId != -1)
                    break;
            }

            if (firstObjectAlreadySelectedId == -1)
                firstObjectAlreadySelectedId = 0;

            if (newItemId > firstObjectAlreadySelectedId)
            {
                for (int i = firstObjectAlreadySelectedId; i <= newItemId; i++)
                    visibleItems[i].Select();
            }
            else
            {
                for (int i = newItemId; i <= firstObjectAlreadySelectedId; i++)
                    visibleItems[i].Select();
            }
        }

        /// <summary>
        /// If exists, returns a <see cref="AbstractAssetItem"/> which matchs with <paramref name="predicate"/>.
        /// </summary>
        /// <param name="predicate"></param>
        /// <returns></returns>
        public AbstractAssetItem FindAssetLibraryItem(System.Predicate<AbstractAssetItem> predicate)
        {
            return this.assetsLibraryItems.Values.ToList().Find(asset => predicate(asset));
        }

        public AbstractAssetItem FindAssetItem(string id)
        {
            if (string.IsNullOrEmpty(id))
                return null;

            if (this.assetsLibraryItems.ContainsKey(id))
                return this.assetsLibraryItems[id];

            return null;
        }

        public AbstractAssetItem FindAssetItemByName(string name)
        {
            if (string.IsNullOrEmpty(name))
                return null;

            return this.assetsLibraryItems.Values.FirstOrDefault(x => x.AssetName == name);
        }

        /// <summary>
        /// Create several folders, according to <paramref name="path"/>, from <paramref name="parent"/>.
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="path">Ex : Folder1/Folder2/Folder3 </param>
        /// <returns>Return the deepest folder created</returns>
        public AssetsLibraryItem CreateSubFolders(AssetsLibraryItem parent, string path)
        {
            if (!string.IsNullOrEmpty(path))
            {
                string[] directories = path.Split('/');
                AssetsLibraryItem currentDirectory = parent;

                foreach (string directory in directories)
                {
                    if (string.IsNullOrEmpty(directory))
                        continue;

                    if (currentDirectory.GetChildren().Find(child => child.AssetName == directory) is not AssetsLibraryItem newDirectory)
                    {
                        newDirectory = new FolderItem(directory, false);
                        currentDirectory.AddChild(newDirectory);
                    }

                    currentDirectory = newDirectory;
                }

                return currentDirectory;
            }
            else
                return parent;
        }

        #endregion

        /// <summary>
        /// Must be called evry frame. Auto scrolls the hierarchy if a drag and drop is performed annd if the mouse is near the top or the bottom of the hierarchy;
        /// </summary>
        public void AutoScrollAssetLibrairies()
        {
            if (!this.assetsLibrariesContainer.verticalScroller.enabledInHierarchy)
                return;

            if (DragAndDropRuntime.IsReallyDragging)
            {
                var l1 = new Vector2(this.assetsLibrariesContainer.worldBound.x, this.assetsLibrariesContainer.worldBound.y);
                var r1 = new Vector2(this.assetsLibrariesContainer.worldBound.x + this.assetsLibrariesContainer.worldBound.width, this.assetsLibrariesContainer.worldBound.y + this.assetsLibrariesContainer.worldBound.height);

                float scale = ScreenScaler.WindowScale;
                l1 /= scale;
                r1 /= scale;

                if (l1.x <= Input.mousePosition.x && Input.mousePosition.x <= r1.x &&
                    (l1.y <= (Screen.height - Input.mousePosition.y)) &&
                    (l1.y + (16 / scale) >= (Screen.height - Input.mousePosition.y)))
                {
                    if (InputManager.Instance.GetAltDown())
                        this.assetsLibrariesContainer.scrollOffset += new Vector2(0, -UIManager.Instance.autoScrollHierarchySuperSpeed);
                    else
                        this.assetsLibrariesContainer.scrollOffset += new Vector2(0, -UIManager.Instance.autoScrollHierarchySpeed);
                }

                if (l1.x <= Input.mousePosition.x && Input.mousePosition.x <= r1.x &&
                    (r1.y - (16 / scale) <= (Screen.height - Input.mousePosition.y)) &&
                    (r1.y >= (Screen.height - Input.mousePosition.y)))
                {

                    if (InputManager.Instance.GetShift())
                        this.assetsLibrariesContainer.scrollOffset += new Vector2(0, UIManager.Instance.autoScrollHierarchySuperSpeed);
                    else
                        this.assetsLibrariesContainer.scrollOffset += new Vector2(0, UIManager.Instance.autoScrollHierarchySpeed);
                }
            }
        }

        #region "UI Factory"

        /// <summary>
        /// Create a UI element for an entry in the AssetsLibrary panel
        /// </summary>
        /// <param name="item"></param>
        /// <param name="icon"></param>
        /// <returns></returns>
        public VisualElement CreateAssetsLibraryItem(AssetsLibraryItem item, Texture2D icon = null)
        {
            // 1. Set UI content
            TemplateContainer assetLibraryUI;

            assetLibraryUI = UIManager.Instance.assetsLibraryItem.CloneTree();

            assetLibraryUI.name = "assetsLibraryItem";
            Label itemName = assetLibraryUI.Q<Label>("itemName");
            itemName.text = item.AssetName;

            TextField itemChangeNameInput = assetLibraryUI.Q<TextField>("itemChangeNameInput");

            if (item.isSelected)
                itemName.style.color = new StyleColor(new Color(1, 0.66f, .16f));

            if (icon != null)
                assetLibraryUI.Q<VisualElement>("itemIcon").style.backgroundImage = icon;

            VisualElement foldoutContent = assetLibraryUI.Q<VisualElement>("foldoutContent");
            foldoutContent.style.display = DisplayStyle.None;

            VisualElement foldoutLabel = assetLibraryUI.Q<VisualElement>("foldoutAsset");

            //2. Bind buttons

            //Open close button
            Button openCloseBtn = assetLibraryUI.Q<Button>("exploreToggle");
            openCloseBtn.clickable.clicked += () =>
            {
                if (item.GetChildren().Count != 0)
                {
                    if (item.isFoldoutOpen)
                        item.CloseFolder();
                    else
                        item.OpenFolder();
                }
            };

            foldoutLabel.RegisterCallback<MouseDownEvent>((e) =>
            {
                e.StopPropagation();

                if (PopUpManager.Instance.IsPopUpOpen)
                    return;

                if (e.clickCount == 2 && item.canModify)
                    item.FocusToModifyName();
            });

            foldoutLabel.RegisterCallback<MouseUpEvent>((e) =>
            {
                if (DragAndDropRuntime.IsReallyDragging)
                    return;

                if (e.clickCount == 1)
                {
                    if (e.button == 0)
                    {
                        if (InputManager.Instance.GetControl())
                        {
                            if (item.isSelected)
                                item.UnSelect();
                            else
                                item.Select();

                            if (SketchAPI.AssetsExplorerItemsSelected.Count > 1)
                                AssetsPanel.Instance.OnUpdateAssetExplorer(null);
                            else if (SketchAPI.AssetsExplorerItemsSelected.Count == 1 && SketchAPI.AssetsExplorerItemsSelected[0] is AssetsLibraryItem i)
                                AssetsPanel.Instance.OnUpdateAssetExplorer(i);

                            this.lastItemClicked = item;
                        }
                        else if (InputManager.Instance.GetShift())
                        {
                            e.StopPropagation();

                            SketchAPI.UnSelectAllAssetsExplorerItems();
                            SelectMultipleLibraryItems(item);

                            if (SketchAPI.AssetsExplorerItemsSelected.Count > 1)
                                AssetsPanel.Instance.OnUpdateAssetExplorer(null);
                            else if (SketchAPI.AssetsExplorerItemsSelected.Count == 1 && SketchAPI.AssetsExplorerItemsSelected[0] is AssetsLibraryItem i)
                                AssetsPanel.Instance.OnUpdateAssetExplorer(i);
                        }
                        else
                        {
                            SketchAPI.UnSelectAllAssetsExplorerItems();
                            item.Select(true);
                            this.lastItemClicked = item;
                        }
                    }
                    else if (e.button == 1)
                    {
                        SketchAPI.UnSelectAllAssetsExplorerItems();
                        item.Select(true);
                        ContextualMenu.Instance.OpenAssetLibraryMenu();
                    }
                }
            });

            itemChangeNameInput.RegisterCallback<FocusInEvent>(e => UIManager.Instance.AddVisualElementModified(this.searchAssetsExplorerField));
            itemChangeNameInput.RegisterCallback<FocusOutEvent>(e =>
            {
                itemName.style.display = DisplayStyle.Flex;
                itemChangeNameInput.style.display = DisplayStyle.None;

                if (!string.IsNullOrWhiteSpace(itemChangeNameInput.value))
                    item.SetName(itemChangeNameInput.value);

                UIManager.Instance.RemoveVisualElementModified(this.searchAssetsExplorerField);
            });

            //3. Add data
            if (item.canModify)
            {
                foldoutLabel.AddManipulator(new DropManipulator(DragType.AssetsLibraryReorganization));
                foldoutLabel.AddManipulator(new DragManipulator(DragType.AssetsLibraryReorganization));
            }

            foldoutLabel.userData = item;
            foldoutLabel.AddManipulator(new FoldoutAutoOpenManipulator());

            VisualElement reorganizationBorder = assetLibraryUI.Q<VisualElement>("reorganizationBorderAsset");
            reorganizationBorder.userData = item;

            if (this.assetLibraryRoot != null)
            {
                if (item.canModify)
                    reorganizationBorder.AddManipulator(new DropManipulator(DragType.AssetsLibraryReorganization));
            }
            else
                reorganizationBorder.RemoveFromHierarchy();

            return assetLibraryUI;
        }

        /// <summary>
        /// Create a UI element for an entry in the AssetsLibrary panel after a research.
        /// </summary>
        /// <param name="item"></param>
        /// <param name="icon"></param>
        /// <returns></returns>
        public (VisualElement, Label) CreateSimplifiedAssetsLibraryItem(AssetsLibraryItem item)
        {
            //1. Set UI
            TemplateContainer assetLibraryUI;

            assetLibraryUI = UIManager.Instance.assetsLibraryItem.CloneTree();

            assetLibraryUI.name = "assetsLibraryItem";
            Label itemName = assetLibraryUI.Q<Label>("itemName");
            itemName.text = item.AssetName;

            TextField itemChangeNameInput = assetLibraryUI.Q<TextField>("itemChangeNameInput");

            if (item.isSelected)
                itemName.style.color = new StyleColor(new Color(1, 0.66f, .16f));
            VisualElement foldoutContent = assetLibraryUI.Q<VisualElement>("foldoutContent");
            foldoutContent.style.display = DisplayStyle.None;

            //2. Bind buttons

            //OpenInspectorButton
            itemName.RegisterCallback<MouseDownEvent>((e) =>
            {
                if (PopUpManager.Instance.IsPopUpOpen)
                    return;

                if (e.clickCount == 1)
                {
                    if (InputManager.Instance.GetControl())
                    {
                        if (item.isSelected)
                            item.UnSelect();
                        else
                            item.Select(true);

                        if (SketchAPI.AssetsExplorerItemsSelected.Count > 1)
                            AssetsPanel.Instance.OnUpdateAssetExplorer(null);
                        else if (SketchAPI.AssetsExplorerItemsSelected.Count == 1 && SketchAPI.AssetsExplorerItemsSelected[0] is AssetsLibraryItem i)
                            AssetsPanel.Instance.OnUpdateAssetExplorer(i);

                        this.lastItemClicked = item;
                    }
                    else if (InputManager.Instance.GetShift())
                    {
                        e.StopPropagation();
                        SketchAPI.UnSelectAllAssetsExplorerItems();
                        SelectMultipleLibraryItems(item);

                        if (SketchAPI.AssetsExplorerItemsSelected.Count > 1)
                            AssetsPanel.Instance.OnUpdateAssetExplorer(null);
                        else if (SketchAPI.AssetsExplorerItemsSelected.Count == 1 && SketchAPI.AssetsExplorerItemsSelected[0] is AssetsLibraryItem i)
                            AssetsPanel.Instance.OnUpdateAssetExplorer(i);
                    }
                    else
                    {
                        SketchAPI.UnSelectAllAssetsExplorerItems();
                        item.Select(true);
                        this.lastItemClicked = item;
                    }
                }
                else if (e.clickCount == 2 && item.canModify)
                {
                    itemName.style.display = DisplayStyle.None;
                    itemChangeNameInput.value = item.AssetName;
                    itemChangeNameInput.style.display = DisplayStyle.Flex;
                }

                e.StopPropagation();
            });

            itemChangeNameInput.RegisterCallback<FocusOutEvent>(e =>
            {
                itemName.style.display = DisplayStyle.Flex;
                itemChangeNameInput.style.display = DisplayStyle.None;
                item.SetName(itemChangeNameInput.value);
            });

            return (assetLibraryUI, itemName);
        }

        /// <summary>
        /// Creates the UI base of a new entry in the AssetsExplorer panel.
        /// </summary>
        /// <param name="item"></param>
        /// <param name="name"></param>
        /// <param name="icon"></param>
        /// <param name="transparentBck"></param>
        /// <returns></returns>
        private (VisualElement, VisualElement) CreateBasisAssetExplorerUIItem(AbstractAssetItem item, bool transparentBck = false)
        {
            VisualElement itemBlock;
            VisualElement itemIconBlock;
            Label itemLabelBlock;

            VisualElement itemInline;
            VisualElement itemIconInline;
            Label itemLabelInline;

            TemplateContainer newElt = UIManager.Instance?.draggableAssetItem.CloneTree();
            itemBlock = newElt.Q<VisualElement>("itemLeft");
            itemIconBlock = itemBlock.Q<VisualElement>("itemIcon");
            TextField itemChangeNameInput = itemBlock.Q<TextField>("itemChangeNameInput");

            TemplateContainer newEltInline = UIManager.Instance.draggableAssetItem.CloneTree();
            itemInline = newEltInline.Q<VisualElement>("itemLeft");
            itemIconInline = itemInline.Q<VisualElement>("itemIcon");

            if (item.GetIcon() != null)
            {
                itemIconBlock.style.backgroundImage = new StyleBackground(item.GetIcon());
                itemIconBlock.style.unityBackgroundScaleMode = ScaleMode.ScaleToFit;
                itemIconInline.style.backgroundImage = new StyleBackground(item.GetIcon());
                itemIconInline.style.unityBackgroundScaleMode = ScaleMode.ScaleToFit;
            }

            itemBlock.AddToClassList("itemBlock");
            itemLabelBlock = itemBlock.Q<Label>("itemLabel");
            itemLabelBlock.AddToClassList("itemLabelBlock");
            itemIconBlock.AddToClassList("itemIconBlock");
            itemBlock.RemoveFromClassList("dragged");

            itemInline.AddToClassList("itemInline");
            itemLabelInline = itemInline.Q<Label>("itemLabel");
            itemLabelInline.AddToClassList("itemLabelInline");
            itemIconInline.AddToClassList("itemIconInline");
            itemInline.RemoveFromClassList("dragged");

            string name = item.AssetName;

            if (item.AssetName.Length > 25)
                name = name[..12] + "..." + name.Substring(name.Length - 12, 12);

            itemLabelInline.text = name;
            itemLabelBlock.text = name;

            if (transparentBck)
            {
                itemIconBlock.style.backgroundColor = new StyleColor(new Color(0, 0, 0, 0));
                itemBlock.style.borderBottomWidth = 0;
                itemBlock.style.borderTopWidth = 0;
                itemBlock.style.borderRightWidth = 0;
                itemBlock.style.borderLeftWidth = 0;
                itemInline.style.backgroundColor = new StyleColor(new Color(0, 0, 0, 0));
                itemInline.style.borderBottomWidth = 0;
                itemInline.style.borderTopWidth = 0;
                itemInline.style.borderRightWidth = 0;
                itemInline.style.borderLeftWidth = 0;
            }

            itemBlock.RegisterCallback<MouseDownEvent>(e =>
            {
                e.StopPropagation();

                if (!this.folderWasOpenedLastFrame)
                {
                    if (e.clickCount == 1)
                    {
                        if (!InputManager.Instance.GetControl() && !InputManager.Instance.GetShift() && !item.isSelected)
                            SketchAPI.UnSelectAllAssetsExplorerItems();
                    }

                    if (e.clickCount == 2)
                    {
                        if (item.canModify && item is not AssetsLibraryItem)
                        {
                            itemLabelBlock.style.display = DisplayStyle.None;
                            itemChangeNameInput.style.display = DisplayStyle.Flex;
                            itemChangeNameInput.value = item.AssetName;
                            itemChangeNameInput.Focus();
                        }
                    }
                }
            });

            itemBlock.RegisterCallback<MouseUpEvent>(e =>
            {
                if (this.folderWasOpenedLastFrame || DragAndDropRuntime.IsReallyDragging)
                    return;

                if (e.button == 0)
                {
                    if (e.clickCount == 1)
                    {
                        if (InputManager.Instance.GetControl())
                        {
                            if (item.isSelected)
                                item.UnSelect();
                            else
                                item.Select();

                            this.lastAssetClicked = item;
                        }
                        else if (InputManager.Instance.GetShift())
                        {
                            SketchAPI.UnSelectAllAssetsExplorerItems();
                            SelectMultipleExplorerItems(item);
                        }
                        else
                        {
                            SketchAPI.UnSelectAllAssetsExplorerItems();
                            item.Select();
                            this.lastAssetClicked = item;
                        }
                    }
                }
                else if (e.button == 1)
                {
                    e.StopPropagation();

                    if (e.clickCount == 1)
                    {
                        SketchAPI.UnSelectAllAssetsExplorerItems();
                        SketchAPI.UnSelectAll();
                        item.Select();
                        ContextualMenu.Instance.OpenAssetExplorerMenu();

                        if (item is MaterialAssetItem mat)
                        {
                            ContextualMenu.Instance.AddCustomButton("Duplicate", () => { SketchAPI.DuplicateMaterialAsset(mat.ComponentInformation, mat.AssetName + " Copy"); });
                            ContextualMenu.Instance.AddCustomButton("Delete", () => { SketchAPI.DeleteMaterialAsset(mat.ComponentInformation); });
                            if (SketchAPI.CanEditMaterial(mat))
                                ContextualMenu.Instance.AddCustomButton("Edit", () => { UIManager.Instance.OpenMaterialEditorPopUp(mat); });
                        }
                        else if (item is ScriptableObjectAssetItem so)
                        {
                            ContextualMenu.Instance.AddCustomButton("Duplicate", () => { SketchAPI.DuplicateScriptableObjectAsset(so.ComponentInformation, so.AssetName + " Copy"); });
                            ContextualMenu.Instance.AddCustomButton("Delete", () => { SketchAPI.DeleteScriptableObjectAsset(so.ComponentInformation); });
                            if (SketchAPI.CanEditScriptableObject(so))
                                ContextualMenu.Instance.AddCustomButton("Edit", () => { UIManager.Instance.OpenScriptableObjectEditorPopUp(so); });
                        }
                        else if (item is GraphAssetItem graph)
                        {
                            ContextualMenu.Instance.AddCustomButton("Edit", () =>
                            {
                                IntraverseGraphWindow window = this.windowManager.GetWindowSingletonOfType<IntraverseGraphWindow>();

                                if (window == null)
                                {
                                    this.logger.LogError("Impossible to edit graph, no window found for type " + graph.GraphType);
                                    return;
                                }

                                window.Open(230, 230);
                                window.DisplayGraph(graph.GraphId);
                            });
                            ContextualMenu.Instance.AddCustomButton("Duplicate", () =>
                            {
                                Graph duplicate = Intraverse.GraphEditor.Common.GraphEditor.controller.DuplicateGraph(graph.GraphId);

                                this.graphToAsset.TryGetValue(graph.GraphId, out GraphAssetItem baseItem);
                                this.graphToAsset.TryGetValue(duplicate.Id, out GraphAssetItem duplicateItem);

                                if (baseItem is not null && duplicate is not null && baseItem.GetParent() != duplicateItem.GetParent())
                                {
                                    baseItem.GetParent().AddChild(duplicateItem, baseItem.GetPositionAsChild());
                                }
                            });
                            ContextualMenu.Instance.AddCustomButton("Export To File", () =>
                            {
                                FileExplorer.SaveFileAsync("Export graph", FileExplorer.GRAPH_FOLDER_KEY, GraphSaveData.EXTENSION, (path) =>
                                {
                                    if (string.IsNullOrWhiteSpace(path))
                                        return;

                                    UIManager.Instance.SetLoadingScreen("Export Graph", true);

                                    (GraphEditor.controller as IIntraverseGraphEditorController)
                                        .ExportGraphAsync(graph.GraphId, path, (_) => UIManager.Instance.SetLoadingScreen("Export Graph", false));
                                });
                            });
                            ContextualMenu.Instance.AddCustomButton("Replace From File", () =>
                            {
                                FileExplorer.OpenFileAsync("Replace graph", FileExplorer.GRAPH_FOLDER_KEY, false, (paths) =>
                                {
                                    if (paths.Length == 0)
                                        return;

                                    UIManager.Instance.SetLoadingScreen("Replace Graph", true);

                                    (GraphEditor.controller as IIntraverseGraphEditorController)
                                        .ReplaceGraphAsync(graph.GraphId, paths.FirstOrDefault(), (_) => UIManager.Instance.SetLoadingScreen("Replace Graph", false));

                                }, new FileExplorer.FileExtension[] { new() { fileTypeName = "Graph", extensions = new string[] { GraphSaveData.EXTENSION } } });
                            });

                            if (graph.GraphType != Graph.DEFAULT_GRAPH_TYPE)
                            {
                                ContextualMenu.Instance.AddCustomButton("Upload to portal", () =>
                                {
                                    UploadRemoteGraph(graph.GraphId);
                                });
                            }
                        }
                    }
                }
            });

            itemInline.RegisterCallback<MouseDownEvent>(e =>
            {
                if (!this.folderWasOpenedLastFrame)
                {
                    if (e.clickCount == 1)
                    {
                        if (InputManager.Instance.GetControl())
                        {
                            if (item.isSelected)
                                item.UnSelect();
                            else
                                item.Select();
                        }
                        else
                        {
                            foreach (AbstractAssetItem asset in this.assetsLibraryItems.Values)
                                asset.UnSelect();

                            item.Select();
                        }
                    }
                    else if (e.clickCount == 2)
                    {
                        if (item.canModify && item is not AssetsLibraryItem)
                        {
                            itemLabelBlock.style.display = DisplayStyle.None;
                            itemChangeNameInput.style.display = DisplayStyle.Flex;
                            itemChangeNameInput.value = item.AssetName;
                            itemChangeNameInput.Focus();
                        }
                    }
                }

                SketchAPI.UnSelectAll();
            });

            itemChangeNameInput.RegisterCallback<FocusInEvent>(e =>
            {
                UIManager.Instance.AddVisualElementModified(itemChangeNameInput);
            });

            itemChangeNameInput.RegisterCallback<FocusOutEvent>(e =>
            {
                string newName = itemChangeNameInput.value;

                if (item.AssetName != newName)
                {
                    item.SetName(newName);

                    if (item is ResourceItem resourceItem)
                        SketchAPI.Rename(resourceItem.GetInformation(), item.AssetName);
                }

                itemLabelBlock.style.display = DisplayStyle.Flex;
                itemChangeNameInput.style.display = DisplayStyle.None;

                UIManager.Instance.RemoveVisualElementModified(itemChangeNameInput);
            });

            if (item.canModify)
            {
                if (!((item is AssetsLibraryItem libItem) && !libItem.CanReceiveElementByDragAndDrop))
                {
                    itemBlock.AddManipulator(new DropManipulator(DragType.AssetsLibraryReorganization));
                    itemInline.AddManipulator(new DropManipulator(DragType.AssetsLibraryReorganization));
                }
            }

            return (itemBlock, itemInline);
        }

        private async void UploadRemoteGraph(ulong graphId)
        {
            UIManager.Instance.SetLoadingScreen("UploadRemoteGraph", true);

            try
            {
                IIntraverseGraphEditorController controller = GraphEditor.controller as IIntraverseGraphEditorController;

                await controller.UploadRemoteGraph(graphId);
            }
            catch (Exception ex)
            {
                this.logger.LogError("Impossible to upload graph to the portal");
                Debug.LogException(ex);
            }

            UIManager.Instance.SetLoadingScreen("UploadRemoteGraph", false);
        }

        public (VisualElement, VisualElement) CreateTwinAssetExplorerUIItem(AssetItem asset)
        {
            (VisualElement itemBlock, VisualElement itemInline) = CreateBasisAssetExplorerUIItem(asset);

            itemBlock.AddManipulator(new DragManipulator(DragType.LoadModelInViewPort, DragType.LoadModelInHierarchy, DragType.DragAssetInput));
            itemBlock.userData = asset;

            itemInline.AddManipulator(new DragManipulator(DragType.LoadModelInViewPort, DragType.LoadModelInHierarchy, DragType.DragAssetInput));
            itemBlock.userData = asset;

            return (itemBlock, itemInline);
        }

        public (VisualElement, VisualElement) CreateProductExplorerUIItem(ProductItem asset, bool draggable = true)
        {
            (VisualElement itemBlock, VisualElement itemInline) = CreateBasisAssetExplorerUIItem(asset);

            if (draggable)
            {
                itemBlock.AddManipulator(new DragManipulator(DragType.LoadModelInViewPort, DragType.LoadModelInHierarchy, DragType.DragAssetInput));
                itemBlock.userData = asset;

                itemInline.AddManipulator(new DragManipulator(DragType.LoadModelInViewPort, DragType.LoadModelInHierarchy, DragType.DragAssetInput));
                itemBlock.userData = asset;
            }

            return (itemBlock, itemInline);
        }

        public (VisualElement, VisualElement) CreateResourceUIItem(ResourceItem asset, bool isLoadable)
        {
            (VisualElement itemBlock, VisualElement itemInline) = CreateBasisAssetExplorerUIItem(asset);

            if (isLoadable)
            {
                var types = new List<DragType> { DragType.LoadModelInViewPort, DragType.LoadModelInHierarchy, DragType.DragAssetInput };

                if (asset.canModify)
                    types.Add(DragType.AssetsLibraryReorganization);

                itemBlock.AddManipulator(new DragManipulator(types.ToArray()));
                itemInline.AddManipulator(new DragManipulator(types.ToArray()));
            }
            else
            {
                var types = new List<DragType> { DragType.DragAssetInput };

                if (asset.canModify)
                    types.Add(DragType.AssetsLibraryReorganization);

                itemBlock.AddManipulator(new DragManipulator(types.ToArray()));
                itemInline.AddManipulator(new DragManipulator(types.ToArray()));
            }

            itemBlock.userData = asset;
            itemInline.userData = asset;

            return (itemBlock, itemInline);
        }

        public (VisualElement, VisualElement) CreateGraphUIItem(GraphAssetItem asset)
        {
            (VisualElement itemBlock, VisualElement itemInline) = CreateBasisAssetExplorerUIItem(asset);

            var types = new List<DragType> { DragType.DragAssetInput, DragType.AddGraph };

            if (asset.canModify)
                types.Add(DragType.AssetsLibraryReorganization);

            itemBlock.AddManipulator(new DragManipulator(types.ToArray()));
            itemInline.AddManipulator(new DragManipulator(types.ToArray()));

            itemBlock.userData = asset;
            itemInline.userData = asset;

            return (itemBlock, itemInline);
        }

        public (VisualElement, VisualElement) CreateDataSourceExplorerUIItem(DataSourceItem asset)
        {
            (VisualElement itemBlock, VisualElement itemInline) = CreateBasisAssetExplorerUIItem(asset);

            /*itemBlock.AddManipulator(new DragManipulator(DragType.LoadModel));
            itemBlock.userData = asset.GetInformation();

            itemInline.AddManipulator(new DragManipulator(DragType.LoadModel));
            itemBlock.userData = asset.GetInformation();*/

            return (itemBlock, itemInline);
        }

        public (VisualElement, VisualElement) CreateThingExplorerUIItem(ThingItem thing)
        {
            (VisualElement itemBlock, VisualElement itemInline) = CreateBasisAssetExplorerUIItem(thing);

            itemBlock.AddManipulator(new DragManipulator(DragType.AddThing, DragType.DragAssetInput));
            itemBlock.userData = thing.GetThing();

            itemInline.AddManipulator(new DragManipulator(DragType.AddThing, DragType.DragAssetInput));
            itemBlock.userData = thing.GetThing();

            return (itemBlock, itemInline);
        }

        public (VisualElement, VisualElement) CreateProductModelExplorerUIItem(ProductModelItem model, bool dragable = true)
        {
            (VisualElement itemBlock, VisualElement itemInline) = CreateBasisAssetExplorerUIItem(model);

            if (dragable)
            {
                itemBlock.AddManipulator(new DragManipulator(DragType.LoadModelInViewPort, DragType.LoadModelInHierarchy, DragType.DragAssetInput));
                itemBlock.userData = model;

                itemInline.AddManipulator(new DragManipulator(DragType.LoadModelInViewPort, DragType.LoadModelInHierarchy, DragType.DragAssetInput));
                itemBlock.userData = model;
            }

            return (itemBlock, itemInline);
        }

        public (VisualElement, VisualElement) CreateComponentExplorerUIItem(ComponentItem component)
        {
            (VisualElement itemBlock, VisualElement itemInline) = CreateBasisAssetExplorerUIItem(component, false);

            itemBlock.AddManipulator(new DragManipulator(DragType.AddComponent, DragType.AddComponentInInspector, DragType.DragAssetInput));
            itemBlock.userData = component;

            itemInline.AddManipulator(new DragManipulator(DragType.AddComponent, DragType.AddComponentInInspector, DragType.DragAssetInput));
            itemInline.userData = component;

            return (itemBlock, itemInline);
        }

        public (VisualElement, VisualElement) CreateComponentExplorerUIItem(MaterialAssetItem material)
        {
            (VisualElement itemBlock, VisualElement itemInline) = CreateBasisAssetExplorerUIItem(material, false);

            itemBlock.AddManipulator(new DragManipulator(DragType.AddComponent, DragType.AddComponentInInspector, DragType.DragAssetInput, DragType.AssetsLibraryReorganization));
            itemBlock.userData = material;

            itemInline.AddManipulator(new DragManipulator(DragType.AddComponent, DragType.AddComponentInInspector, DragType.DragAssetInput));
            itemInline.userData = material;

            return (itemBlock, itemInline);
        }

        public (VisualElement, VisualElement) CreateComponentExplorerUIItem(ScriptableObjectAssetItem scriptableObject)
        {
            (VisualElement itemBlock, VisualElement itemInline) = CreateBasisAssetExplorerUIItem(scriptableObject, false);

            itemBlock.AddManipulator(new DragManipulator(DragType.AddComponent, DragType.AddComponentInInspector, DragType.DragAssetInput));
            itemBlock.userData = scriptableObject;

            itemInline.AddManipulator(new DragManipulator(DragType.AddComponent, DragType.AddComponentInInspector, DragType.DragAssetInput));
            itemInline.userData = scriptableObject;

            return (itemBlock, itemInline);
        }

        public (VisualElement, VisualElement) CreateClickableAssetExplorerUIItem(AssetsLibraryItem item, bool transparentBck = false)
        {
            (VisualElement itemBlock, VisualElement itemInline) = CreateBasisAssetExplorerUIItem(item, transparentBck);

            itemBlock.userData = item;
            itemBlock.RegisterCallback<MouseDownEvent>(e =>
            {
                if (e.clickCount == 2)
                    item.Select(true);
            });

            itemInline.userData = item;
            itemInline.RegisterCallback<MouseDownEvent>(e =>
            {
                if (e.clickCount == 2)
                    item.Select(true);
            });

            if (item.canModify)
            {
                itemBlock.AddManipulator(new DragManipulator(DragType.AssetsLibraryReorganization));
                itemInline.AddManipulator(new DragManipulator(DragType.AssetsLibraryReorganization));
            }

            return (itemBlock, itemInline);
        }

        /// <summary>
        /// Generates the UI path of the current folder opened.
        /// </summary>
        /// <param name="itemOpened"></param>
        public void GenerateExplorerPath(AbstractAssetItem itemOpened = null)
        {
            this.assetsExplorerPath.Clear();

            if (itemOpened != null)
            {
                AbstractAssetItem item = itemOpened;

                while (item != null)
                {
                    var btn = new Button
                    {
                        text = item.AssetName + " / ",
                        userData = item
                    };
                    btn.clickable.clicked += () =>
                    {
                        SketchAPI.UnSelectAllAssetsExplorerItems();
                        (btn.userData as AssetsLibraryItem)?.Select(true);
                    };

                    btn.AddToClassList("pathExplorerBtn");

                    this.assetsExplorerPath.Insert(0, btn);

                    item = item.GetParent();
                }
            }
        }

        #endregion

        #region Handle Events

        public void OnReorganiseDrapAndDropPerformed(object droppedObject, VisualElement dropZoneElt)
        {
            if (droppedObject is not AbstractAssetItem draggedItem || dropZoneElt.userData is not AssetsLibraryItem dropZoneItem)
                return;

            if (draggedItem == dropZoneItem)
                return;

            bool isReorganisationPerformedWithBorder = dropZoneElt.name == "reorganizationBorderAsset";

            foreach (AbstractAssetItem otherAsset in SketchAPI.AssetsExplorerItemsSelected.Where(asset => asset != draggedItem && asset.canModify).ToList())
                ReorganizeAssetsLibrary(dropZoneItem, otherAsset, isReorganisationPerformedWithBorder);

            SketchAPI.UnSelectAllAssetsExplorerItems();

            ReorganizeAssetsLibrary(dropZoneItem, draggedItem, isReorganisationPerformedWithBorder);
        }

        /// <summary>
        /// Reorganises the asset library/explorer.
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="assetMoved"></param>
        /// <param name="isReorganisationPerformedWithBorder"></param>
        private void ReorganizeAssetsLibrary(AssetsLibraryItem parent, AbstractAssetItem assetMoved, bool isReorganisationPerformedWithBorder)
        {
            //First, we have to check that this drag and drop is possible.

            //1. Check they are not the same
            if (parent == assetMoved)
                return;

            //2. Check if the parent can received new element by drag and drop
            if (!parent.CanReceiveElementByDragAndDrop)
                return;

            // 3. Check that elementDragged does not contain dropZone
            bool isDropZoneContainedInDragElt = false;
            AssetsLibraryItem currentParent = parent;

            while (currentParent != this.assetLibraryRoot)
            {
                currentParent = currentParent.GetParent() as AssetsLibraryItem;
                if (currentParent.Equals(assetMoved))
                {
                    isDropZoneContainedInDragElt = true;
                    break;
                }
            }

            if (isDropZoneContainedInDragElt)
                return;

            int newPosition = 0;

            if (isReorganisationPerformedWithBorder)
            {
                if (assetMoved.GetParent() == parent.GetParent())
                {
                    if (assetMoved.GetPositionAsChild() > parent.GetPositionAsChildInAssetLibrary())
                        newPosition = parent.GetPositionAsChildInAssetLibrary() + 1;
                    else
                        newPosition = parent.GetPositionAsChildInAssetLibrary();

                    parent.GetParent().AddChild(assetMoved, newPosition);

                    return;
                }
                else
                {
                    newPosition = parent.GetPositionAsChildInAssetLibrary() + 1;

                    if ((parent.GetParent() as AssetsLibraryItem) != null)
                        parent = parent.GetParent() as AssetsLibraryItem;
                }
            }

            //Now perform the drag and drop
            parent.AddChild(assetMoved, newPosition);

            parent?.Select(true);
            parent.OpenFolder();
        }

        /// <summary>
        /// Cleans all data when a project is reset
        /// </summary>
        private void OnProjectReset()
        {
            this.assetsLibraryItems.Clear();

            foreach (AbstractAssetItem child in this.assetLibraryRoot.GetChildren().ToArray())
                this.assetLibraryRoot.RemoveChild(child);

            this.assetLibraryRoot.FoldoutContent.Clear();
            this.assetsLibraryItems.Add(this.assetLibraryRoot.Id, this.assetLibraryRoot);

            //Reset asset explorer search field
            this.searchAssetsExplorerField.Hide();
            this.searchAssetsExplorerField.value = "";

            this.graphToAsset.Clear();
        }

        /// <summary>
        /// Called when a new connector is successfully added. Depending of the type of the connector,
        /// a specific button will be created.
        /// </summary>
        /// <param name="connector"></param>
        private void OnConnectorAdded(AbstractConnector connector)
        {
            if (connector is HiddenPrefabConnector)
            {
                return;
            }

            foreach (object attribute in connector.GetType().GetCustomAttributes(false))
                if (attribute is ConnectorAttribute connectorAttribute)
                {
                    if (connectorAttribute.HideInLibrary)
                    {
                        return;
                    }
                }

            AssetsLibraryItem connectorItem;

            if (this.assetsLibraryItems.ContainsKey(connector.connectorId))
            {
                // It means a ConnectorItem with the same id has already be created (by a save loading)
                connectorItem = this.assetsLibraryItems[connector.connectorId] as AssetsLibraryItem;
                (connectorItem as ConnectorItem).SetConnector(connector);
            }
            else
            {
                connectorItem = new ConnectorItem(connector, true);

                this.assetLibraryRoot.AddChild(connectorItem);
                this.assetLibraryRoot.OpenFolder();

                if (this.assetLibraryRoot.isSelected) //To refresh its content
                    this.assetLibraryRoot.Select(true);
            }
        }

        /// <summary>
        /// Called when a connector is updated. 
        /// </summary>
        /// <param name="connector"></param>
        private void OnConnectorUpdated(AbstractConnector connector)
        {
            AssetsLibraryItem connectorItem;

            if (this.assetsLibraryItems.ContainsKey(connector.connectorId))
            {
                // It means a ConnectorItem with the same id has already be created (by a save loading)
                connectorItem = this.assetsLibraryItems[connector.connectorId] as AssetsLibraryItem;
                (connectorItem as ConnectorItem).SetConnector(connector);
            }
            else
            {
                connectorItem = new ConnectorItem(connector, true);

                this.assetLibraryRoot.AddChild(connectorItem);
                this.assetLibraryRoot.OpenFolder();
                if (this.assetLibraryRoot.isSelected) //To refresh its content
                    this.assetLibraryRoot.Select(true);
            }
        }

        private void OnConnectorDeleted(IConnector connector)
        {
            if (this.assetsLibraryItems.ContainsKey(connector.connectorId))
            {
                this.assetsLibraryItems[connector.connectorId].Delete();
            }
        }

        private void OnMaterialAssetCreated(MaterialAssetInformation material)
        {
            MaterialAssetItem materialItem = null;
            //1. Checks if an empty ResourceItem  with this id was already created from a save loading
            if (this.assetsLibraryItems.ContainsKey(material.id))
            {
                materialItem = this.assetsLibraryItems[material.id] as MaterialAssetItem;
                //materialItem?.SetInformation(material);

            }
            else
            {
                //1.1 Create the new resource
                materialItem = new MaterialAssetItem(material, true);

                //1.2 Create the subfolders required

                string path = material.pathInExporer;
                string[] directories = path.Split('/');
                directories = new List<string>(directories).GetRange(0, directories.Length - 1).ToArray();
                AssetsLibraryItem currentDirectory = this.assetLibraryRoot;

                foreach (string directory in directories)
                {
                    if (currentDirectory.GetChildren().Find(child => child.AssetName == directory) is not AssetsLibraryItem newDirectory)
                    {
                        newDirectory = new FolderItem(directory, true);
                        currentDirectory.AddChild(newDirectory);
                    }
                    else if (!newDirectory.canModify)
                        break;

                    currentDirectory = newDirectory;
                }

                //1.3 Add the new item into the right folder
                if (materialItem != null)
                {
                    currentDirectory.AddChild(materialItem);
                    SketchAPI.UnSelectAllAssetsExplorerItems();
                    currentDirectory.Select(true);
                }

                if (SketchAPI.AssetsLibraryItemsSelected.Count == 0)
                    this.assetLibraryRoot.Select(true);
                else
                    SketchAPI.AssetsExplorerItemsSelected[^1].Select(true);

                //1.4 Open the material editor pop up and check if the material asset item is not validate
                if (!SketchAPI.IsSaveLoading)
                    UIManager.Instance.OpenMaterialEditorPopUp(materialItem);
                Action ClosePopUpAction = null;
                Action ValidatePopUpAction = null;

                ClosePopUpAction = () =>
                {
                    MaterialEditorPopUp.ClosePopUpClicked -= ClosePopUpAction;
                    MaterialEditorPopUp.ValidatePopUpClicked -= ValidatePopUpAction;
                    UnvalidateMaterial(materialItem);
                };

                ValidatePopUpAction = () =>
                {
                    MaterialEditorPopUp.ClosePopUpClicked -= ClosePopUpAction;
                    MaterialEditorPopUp.ValidatePopUpClicked -= ValidatePopUpAction;
                };

                MaterialEditorPopUp.ClosePopUpClicked += ClosePopUpAction;
                MaterialEditorPopUp.ValidatePopUpClicked += ValidatePopUpAction;
            }
        }

        private void UnvalidateMaterial(MaterialAssetItem material)
        {
            material.Delete();
        }

        private void OnMaterialAssetDestroyed(MaterialAssetInformation material)
        {
            if (this.assetsLibraryItems.ContainsKey(material.id))
            {
                this.assetsLibraryItems[material.id].Delete();
            }
        }

        private void OnScriptableObjectAssetCreated(ScriptableObjectAssetInformation scriptableObject)
        {
            ScriptableObjectAssetItem scriptableObjectItem = null;
            //1. Checks if an empty ResourceItem  with this id was already created from a save loading
            if (this.assetsLibraryItems.ContainsKey(scriptableObject.id))
            {
                scriptableObjectItem = this.assetsLibraryItems[scriptableObject.id] as ScriptableObjectAssetItem;
            }
            else
            {
                //1.1 Create the new resource
                scriptableObjectItem = new ScriptableObjectAssetItem(scriptableObject, true);

                //1.2 Create the subfolders required
                string path = scriptableObject.pathInExporer;
                string[] directories = path.Split('/');
                directories = new List<string>(directories).GetRange(0, directories.Length - 1).ToArray();
                AssetsLibraryItem currentDirectory = this.assetLibraryRoot;

                foreach (string directory in directories)
                {
                    if (currentDirectory.GetChildren().Find(child => child.AssetName == directory) is not AssetsLibraryItem newDirectory)
                    {
                        newDirectory = new FolderItem(directory, true);
                        currentDirectory.AddChild(newDirectory);
                    }
                    else if (!newDirectory.canModify)
                        break;

                    currentDirectory = newDirectory;
                }

                //1.3 Add the new item into the right folder
                if (scriptableObjectItem != null)
                {
                    currentDirectory.AddChild(scriptableObjectItem);
                    SketchAPI.UnSelectAllAssetsExplorerItems();
                    currentDirectory.Select(true);
                }

                if (SketchAPI.AssetsLibraryItemsSelected.Count == 0)
                    this.assetLibraryRoot.Select(true);
                else
                    SketchAPI.AssetsExplorerItemsSelected[^1].Select(true);
            }
        }

        private void OnScriptableObjectAssetDestroyed(ScriptableObjectAssetInformation scriptableObject)
        {
            if (this.assetsLibraryItems.ContainsKey(scriptableObject.id))
            {
                this.assetsLibraryItems[scriptableObject.id].Delete();
            }
        }

        private void OnResourceAdded(ResourceInformation resource)
        {
            AbstractAssetItem resourceItem = null;
            //1. Checks if an empty ResourceItem  with this id was already created from a save loading
            if (this.assetsLibraryItems.ContainsKey(resource.id))
            {
                resourceItem = this.assetsLibraryItems[resource.id];
                //1.1 set its information
                switch (resource.type)
                {
                    case ResourceInformation.RESOURCETYPE.Product:
                    case ResourceInformation.RESOURCETYPE.TwinAsset:
                    case ResourceInformation.RESOURCETYPE.Resource:
                    case ResourceInformation.RESOURCETYPE.Material:
                    case ResourceInformation.RESOURCETYPE.ScriptableObject:
                        (resourceItem as ResourceItem).SetInformation(resource);
                        break;
                    case ResourceInformation.RESOURCETYPE.Pose:
                        {
                            (resourceItem as ResourceItem).SetInformation(resource);
                            if (!new LocalPoseLoader().TryLoadPose(resource.filePath, out PoseResource poseResource))
                                break;
                            resource.name = poseResource.name; // avoid name ending with ".umi3dpose"
                            IntraversePoseRegister.Instance.RegisterPoseAsset(poseResource.name, poseResource);
                        }

                        break;
                    case ResourceInformation.RESOURCETYPE.Hidden:
                        break;
                    default:
                        break;
                }
            }
            else
            {
                //1.1 Create the new resource
                switch (resource.type)
                {
                    case ResourceInformation.RESOURCETYPE.Product:
                        resourceItem = new ResourceProductItem(resource, true);
                        break;
                    case ResourceInformation.RESOURCETYPE.TwinAsset:
                        resourceItem = new ResourceTwinAssetItem(resource, true);
                        break;
                    case ResourceInformation.RESOURCETYPE.Resource:
                        resourceItem = new ResourceItem(resource, true);
                        break;
                    case ResourceInformation.RESOURCETYPE.Material:
                        resourceItem = new ResourceMaterialItem(resource, true);
                        break;
                    case ResourceInformation.RESOURCETYPE.ScriptableObject:
                        resourceItem = new ResourceScriptableObjectItem(resource, true);
                        break;
                    case ResourceInformation.RESOURCETYPE.Pose:
                        {
                            if (!new LocalPoseLoader().TryLoadPose(resource.filePath, out PoseResource poseResource))
                                break;
                            resource.name = poseResource.name; // avoid name ending with ".umi3dpose"
                            resourceItem = new ResourcePoseItem(resource, true);
                            IntraversePoseRegister.Instance.RegisterPoseAsset(poseResource.name, poseResource);
                        }

                        break;
                    case ResourceInformation.RESOURCETYPE.Hidden:
                        //assetLibraryRoot.AddChild(new ResourceItem(resource));
                        break;
                    default:
                        break;
                }

                //1.2 Create the subfolders required

                string path = resource.filePath;
                string[] directories = path.Split('/');
                directories = new List<string>(directories).GetRange(0, directories.Length - 1).ToArray();
                AssetsLibraryItem currentDirectory = this.assetLibraryRoot;
                bool ok = false;
                foreach (string directory in directories)
                {
                    if (directory == LocalLibrary.importedFolder)
                    {
                        ok = true;
                        continue;
                    }

                    if (!ok) { continue; }

                    if (currentDirectory.GetChildren().Find(child => child.AssetName == directory) is not AssetsLibraryItem newDirectory)
                    {
                        newDirectory = new FolderItem(directory, true);
                        currentDirectory.AddChild(newDirectory);
                    }

                    currentDirectory = newDirectory;
                }

                //1.3 Add the new item into the right folder
                if (resourceItem != null)
                {
                    currentDirectory.AddChild(resourceItem);
                    SketchAPI.UnSelectAllAssetsExplorerItems();
                    currentDirectory.Select(true);
                }

                if (SketchAPI.AssetsLibraryItemsSelected.Count == 0)
                    this.assetLibraryRoot.Select(true);
                else
                    SketchAPI.AssetsExplorerItemsSelected[^1].Select(true);
            }
        }

        private void OnResourceDeleted(ResourceInformation resource)
        {
            if (this.assetsLibraryItems.ContainsKey(resource.id))
            {
                this.assetsLibraryItems[resource.id].Delete();
            }
        }

        private void OnResourceModified(ResourceInformation resource)
        {
            if (this.assetsLibraryItems.ContainsKey(resource.id))
            {
                AbstractAssetItem item = this.assetsLibraryItems[resource.id];

                if (resource.name != item.AssetName)
                {
                    item.SetName(resource.name, false);
                }

                if (item is ResourceItem resourceItem)
                    resourceItem.SetInformation(resource);
                else if (item is ResourceProductItem resourceProductItem)
                    resourceProductItem.SetInformation(resource);
            }
            else
            {
                Debug.LogError("A resource was modified but this resource do not exist in the SketchAPI : " + resource.name);
            }
        }

        private void OnDataSourceLoaded(IDataSourceConnector connector, List<DataSource> sources)
        {
            /*DataSourceConnectorItem connectorItem = assetsLibraryItems[connector.connectorId] as DataSourceConnectorItem;
            if (connectorItem == null)
            {
                Debug.LogError("Data sources loaded but not folder linked to the connector found");
                return;
            }
            connectorItem.SetDataSources(sources);*/
        }

        private void OnGraphCreated(Graph graph)
        {
            if (graph.IsInstance)
                return;

            if (this.graphToAsset.ContainsKey(graph.Id))
            {
                this.graphToAsset[graph.Id].SetGraph(graph);
            }
            else
            {
                GraphAssetItem graphItem = new(graph.Name, true);
                graphItem.SetGraph(graph);

                // Find it parent.
                AssetsLibraryItem selectedAsset;
                var selectedFolders = SketchAPI.AssetsLibraryItemsSelected.Where(a => a is FolderItem && a.canModify).ToList();

                if (selectedFolders.Count > 0)
                    selectedAsset = SketchAPI.AssetsLibraryItemsSelected[selectedFolders.Count - 1];
                else if (this.AssetWhoseContentDisplayedInExplorer != null && this.AssetWhoseContentDisplayedInExplorer is FolderItem && this.AssetWhoseContentDisplayedInExplorer.canModify)
                    selectedAsset = this.AssetWhoseContentDisplayedInExplorer;
                else
                    selectedAsset = this.assetLibraryRoot;

                selectedAsset.AddChild(graphItem, 0);

                graphItem.SetName(graph.Name, true);

                this.graphToAsset.Add(graph.Id, graphItem);
            }

            OnUpdateAssetExplorer(this.AssetWhoseContentDisplayedInExplorer);
        }

        private void OnGraphModified(Graph graph)
        {
            if (graph.IsInstance)
                return;

            if (this.graphToAsset.ContainsKey(graph.Id))
            {
                this.graphToAsset[graph.Id].SetGraph(graph);
            }
        }

        private void OnGraphDeleted(Graph graph)
        {
            if (graph.IsInstance)
                return;

            if (this.graphToAsset.ContainsKey(graph.Id))
            {
                this.graphToAsset[graph.Id].Delete();
                this.graphToAsset.Remove(graph.Id);
            }
        }

        /// <summary>
        /// Updates the Asset Explorer with the content of the AssetLibraryItem parent.
        /// </summary>
        /// <param name="query"></param>
        public void OnUpdateAssetExplorer(AssetsLibraryItem parent, string query = "")
        {
            this.assetsExplorerContainerViewThumbnails.Clear();
            this.assetsExplorerContainerViewList.Clear();

            if (parent == null)
            {
                GenerateExplorerPath(null);
                return;
            }

            if (parent.canModify)
            {
                this.assetsExplorer.userData = parent;
            }
            else
            {
                this.assetsExplorer.userData = null;
            }

            this.AssetWhoseContentDisplayedInExplorer = parent;

            query = query.Trim();
            foreach ((VisualElement, VisualElement) ui in parent.GetSubFolderAssetExplorerUI(query, !string.IsNullOrEmpty(query)))
            {
                (VisualElement thumbnailUI, VisualElement inlineUI) = ui;
                this.assetsExplorerContainerViewThumbnails.Add(thumbnailUI);
                this.assetsExplorerContainerViewList.Add(inlineUI);
            }

            GenerateExplorerPath(parent);

            this.folderWasOpenedLastFrame = true;
            UIManager.StartCoroutine(ResetFolderWasOpenedLastFrame());
        }

        private IEnumerator ResetFolderWasOpenedLastFrame()
        {
            yield return new WaitForSeconds(.5f);
            this.folderWasOpenedLastFrame = false;
        }

        /// <summary>
        /// Updates the property panel when an item is selected.
        /// </summary>
        public void OnUpdateProperties(AbstractAssetItem asset = null)
        {
            this.propertiesConnector.text = "";
            if (asset == null) // It means that the item selected is an AssetLibraryItem
            {
                if (SketchAPI.AssetsLibraryItemsSelected.Count == 0)
                {
                    this.propertiesPreview.style.display = DisplayStyle.None;
                    this.propertiesName.text = "";
                    this.propertiesFileType.text = "";
                }
                else if (SketchAPI.AssetsLibraryItemsSelected.Count == 1)
                {
                    AbstractAssetItem item = SketchAPI.AssetsLibraryItemsSelected[0];
                    this.propertiesName.text = item.AssetName;
                    this.propertiesFileType.text = item.Type.ToString();
                    this.propertiesPreview.style.display = DisplayStyle.Flex;
                    this.propertiesPreview.style.backgroundImage = item.GetIcon();
                    if ((item as ConnectorItem)?.Connector != null)
                        this.propertiesConnector.text = "Connector name : " + (item as ConnectorItem).Connector.GetName();
                }
                else
                {
                    this.propertiesName.text = SketchAPI.AssetsLibraryItemsSelected.Count + " items selected";
                    this.propertiesPreview.style.display = DisplayStyle.None;
                    this.propertiesFileType.text = " ";
                }
            }
            else
            {
                this.propertiesName.text = asset.AssetName;
                this.propertiesFileType.text = asset.Type.ToString();
                this.propertiesPreview.style.display = DisplayStyle.Flex;
                this.propertiesPreview.style.backgroundImage = asset.GetIcon();

                if ((asset as AssetsLibraryItem) != null)
                    if ((asset as ConnectorItem)?.Connector != null)
                        this.propertiesConnector.text = "Connector name : " + (asset as ConnectorItem).Connector.GetName();
            }
        }

        /// <summary>
        /// Cleans the property panel when nothing is selected 
        /// </summary>
        public void CleanProperties()
        {
            this.propertiesName.text = "";
            this.propertiesFileType.text = "";
            this.propertiesPreview.style.display = DisplayStyle.None;
            this.propertiesPreview.style.backgroundImage = null;
            this.propertiesConnector.text = "";
        }

        private void OnUserSearchInHierarchy(string userInput)
        {
            if (userInput != "")
            {
                userInput = userInput.Trim();

                var searchResults = new List<AssetsLibraryItem>();

                // 1. Find the panels which matches with the user's search.
                foreach (AbstractAssetItem item in this.assetsLibraryItems.Values)
                {
                    if (item == this.assetLibraryRoot)
                        continue;

                    if (System.Text.RegularExpressions.Regex.IsMatch(item.AssetName, userInput, System.Text.RegularExpressions.RegexOptions.IgnoreCase))
                    {
                        if (item is AssetsLibraryItem libraryItem)
                        {
                            searchResults.Add(libraryItem);
                        }
                    }
                }

                //2.Hide the current hierarchy
                this.assetsLibrariesHierarchyContainer.style.display = DisplayStyle.None;

                //3.Display the results
                this.assetsLibrariesResearchContainer.style.display = DisplayStyle.Flex;
                this.assetsLibrariesResearchContainer.Clear();
                foreach (AssetsLibraryItem res in searchResults)
                {
                    (VisualElement simplifiedHierarchyUI, Label label) = CreateSimplifiedAssetsLibraryItem(res);
                    res.SetSimplifiedUI(label);
                    this.assetsLibrariesResearchContainer.Add(simplifiedHierarchyUI);
                }
            }
            else
            {
                this.assetsLibrariesHierarchyContainer.style.display = DisplayStyle.Flex;
                this.assetsLibrariesResearchContainer.style.display = DisplayStyle.None;

                this.assetLibraryRoot.Select(true);
            }
        }

        #endregion

        #region Save/Open

        /// <summary>
        /// Saves the current hierarchy of the AssetsLibrary panel.
        /// </summary>
        public AssetsLibraryListSave Save()
        {
            List<AssetsLibraryEntry> assets = GenerateAssetsLibrarySave(this.assetLibraryRoot);

            AssetsLibraryListSave res = new();
            res.libraryList = LocalLibrary.Instance.AssetLibraries.Select(lib =>
            {
                return new AssetsLibrarySave
                {
                    assets = assets,
                    Version = lib.version,
                    AssetsLibraryName = lib.libraryId,
                };
            }).ToList();
            res.uniqueId = LocalLibrary.Instance.UniqueID;

            return res;
        }

        private List<AssetsLibraryEntry> GenerateAssetsLibrarySave(AbstractAssetItem parent)
        {
            var children = new List<AssetsLibraryEntry>();
            foreach (AbstractAssetItem item in parent.GetChildren())
            {
                if (!item.ShouldBeSaved)
                    continue; //Because we don't need to save ProductModels.

                children.Add(new AssetsLibraryEntry
                {
                    id = item.Id,
                    name = item.AssetName,
                    parentId = item.GetParent().Id,
                    type = item.GetType().ToString(),
                    children = GenerateAssetsLibrarySave(item),
                    canModify = item.canModify,
                    data = (item as GraphAssetItem)?.GraphId.ToString() ?? ""
                });

            }

            return children;
        }

        /// <summary>
        /// Opens a save file and recreate the hierarchy with it.
        /// </summary>
        public void Load(AssetsLibraryListSave saveList)
        {
            if (saveList == null)
            {
                return;
            }

            if (saveList.Id != null)
                LocalLibrary.Instance.UniqueID = saveList.uniqueId;

            foreach (AssetsLibrarySave save in saveList.libraryList)
            {
                if (save != null)
                {
                    RegenerateHierarchy(save.assets);
                }
            }

            this.assetLibraryRoot.Select(true);
            if (saveList.libraryList != null && saveList.libraryList.Count <= LocalLibrary.Instance.AssetLibraries.Count)
                for (int i = 0; i < saveList.libraryList.Count; i++)
                {
                    if (string.IsNullOrEmpty(saveList.libraryList[i].Version))
                    {
                        //Old Save
                        DateTime date = System.DateTime.FromBinary(long.Parse(saveList.libraryList[i].LastSaveDate));
                        LocalLibrary.Instance.AssetLibraries[i].version = date.ToString("yyMMdd");
                    }
                    else
                        LocalLibrary.Instance.AssetLibraries[i].version = saveList.libraryList[i].Version;

                    LocalLibrary.Instance.AssetLibraries[i].libraryId = saveList.libraryList[i].AssetsLibraryName;
                    LocalLibrary.Instance.AssetLibraries[i].name = LocalLibrary.Instance.AssetLibraries[i].libraryId;
                }
            else
                Debug.LogError($"libraryList has a count of {saveList.libraryList?.Count ?? -1} and LocalLibrary.Instance.assetLibraries has a count of {LocalLibrary.Instance.AssetLibraries.Count}");
        }

        private void RegenerateHierarchy(List<AssetsLibraryEntry> children)
        {
            foreach (AssetsLibraryEntry asset in children)
            {
                if (!this.assetsLibraryItems.ContainsKey(asset.id))
                {
                    var item = (AbstractAssetItem)Activator.CreateInstance(Type.GetType(asset.type), new object[] { asset.name, asset.id, asset.canModify });

                    Debug.Assert(item != null);
                    AbstractAssetItem parent = this.assetsLibraryItems[asset.parentId];
                    parent.AddChild(item, -1);

                    if (item is GraphAssetItem graphAssetItem && ulong.TryParse(asset.data, out ulong graphId))
                        this.graphToAsset.Add(graphId, graphAssetItem);
                }

                RegenerateHierarchy(asset.children);
            }
        }

        #endregion

        #endregion
    }

    [System.Serializable]
    public class AssetsLibraryEntry : JsonEntity
    {
        public string id;
        public string name;
        public string parentId;
        public string type;
        public bool canModify = true;
        public string data;
        public List<AssetsLibraryEntry> children;
    }

    [System.Serializable]
    public class AssetsLibrarySave : JsonEntity
    {
        public List<AssetsLibraryEntry> assets;
        //OutDated
        public string LastSaveDate = System.DateTime.Now.ToBinary().ToString();
        public string AssetsLibraryName = "NULL";
        public string Version = null;
    }

    [System.Serializable]
    public class AssetsLibraryListSave : JsonEntity
    {
        public List<AssetsLibrarySave> libraryList;
        public string uniqueId = null;
    }
}

