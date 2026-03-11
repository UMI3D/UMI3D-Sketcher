using B83.Win32;
using DigitalTwinMaker.Assets;
using DigitalTwinMaker.DragAndDrop;
using DigitalTwinMaker.Factory;
using DigitalTwinMaker.ImportAsset;
using DigitalTwinMaker.Inspector;
using DigitalTwinMaker.PopUp;
using DigitalTwinMaker.PopUp.OperationMaker;
using DigitalTwinMaker.PopUp.ToolBoxesMaker;
using DigitalTwinMaker.Scene;
using DigitalTwinMaker.UI.Manipulators;
using DigitalTwinMaker.UI.ToolTips;
using DigitalTwinMaker.Viewport;
using inetum.unityUtils.lifeCycle;
using inetum.unityUtils.observation;
using Intraverse.Back.Portal;
using Intraverse.Back.SaveUpdater;
#if UNITY_REFERENCES
using Intraverse.Common.GenericUIElement;
#endif
using Intraverse.Common.Logging;
using Intraverse.Front.Sketcher.Windows;
using Intraverse.GraphEditor.Implementation.View;
using Intraverse.UI;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UIElements;
using static Dreamtime.Security.TokenManager;

namespace DigitalTwinMaker.UI
{
    public class UIManager : inetum.unityUtils.SingleBehaviour<UIManager>
    {

        #region Fields

        public UIDocument document;

        public Camera cam;

        public Grid grid;

        [Header("Texture Resources")]
        public Texture2D resizeHorizontalCursorTexture;
        public Texture2D resizeVerticalCursorTexture;
        public Texture2D dragAndDropCursorTexture;

        [Header("TUXML Resources")]
        public VisualTreeAsset factoryProjectEntry;
        public VisualTreeAsset factoryTemplateEntry;
        public VisualTreeAsset factoryAddonEntry;
        public VisualTreeAsset hierarchySceneItem;
        public VisualTreeAsset draggableAssetItem;
        public VisualTreeAsset toolAssetItem;
        public VisualTreeAsset clickableAssetItem;
        public VisualTreeAsset consoleLogItem;
        public VisualTreeAsset assetsLibraryItem;
        public VisualTreeAsset assetDroppedEntry;
        public VisualTreeAsset updateAssetEntry;
        public VisualTreeAsset layerSelectionItem;
        public VisualTreeAsset dataSourceEntry;
        public VisualTreeAsset toolboxesMakerHierarchyItem;
        public VisualTreeAsset changelogItem;

        [Header("Style Sheet Resources")]
        public StyleSheet toolTipStyle;

        [Header("User's settings")]
        public float autoScrollHierarchySpeed;
        [Tooltip("Speed of the auto scroll hierarchy when shift is pressed at the same time;")]
        public float autoScrollHierarchySuperSpeed;

        private bool focusViewport = true;
        public bool FocusViewport
        {
            get => this.focusViewport;
            set
            {
                if (!this.IsPopUpOrMenuOpen)
                    this.focusViewport = value;
            }
        }

        private bool focusAssetsLibraries = true;
        public bool FocusAssetsLibraries
        {
            get => this.focusAssetsLibraries;
            set
            {
                if (!this.IsPopUpOrMenuOpen)
                    this.focusAssetsLibraries = value;
            }
        }

        private bool focusAssetsExplorer = true;
        public bool FocusAssetsExplorer
        {
            get => this.focusAssetsExplorer;
            set
            {
                if (!this.IsPopUpOrMenuOpen)
                    this.focusAssetsExplorer = value;
            }
        }

        VisualElement logo;

        #region UIElements
        private Label scenePath;

        private VisualElement editor;
        private VisualElement mainMenu;
        public VisualElement viewport;
        public VisualElement hierarchy;

        private VisualElement root;

        // Main Menu
        public Button homeButton;
        public Button newButton;
        public Button updateBtn;
        public Button openButton;
        public Button newScenarioButton;
        public Button importScenarioButton;

        public Button versionButton;
        public VisualElement versionIcon;

        //Factory
        public VisualElement projectTable;

        public VisualElement accountFactory;
        public VisualElement accountFactoryPicture;
        public Label accountFactoryInitials;
        public Label accountFactoryUsername;
        public Label accountFactoryEmail;
        public VisualElement accountFactoryMenu;
        public Button accountFactoryDisconnect;
        private bool isAccountFactoryMenuOpened = true;
        public bool IsAccountFactoryMenuOpened => this.isAccountFactoryMenuOpened;

        public Button returnScenarioButton;
        public Button returnAddonButton;
        public Button refreshProjectButton;
        public Button refreshScenariosButton;
        public Button refreshAddonsButton;
        public Label projectTableLabel;
        public VisualElement projectTableEntries;
        public VisualElement projectTableEntriesHeader;
        public VisualElement projectTableEntriesContainer;
        public List<VisualElement> currentProjectTableEntries = new();
        public Label projectTableHeaderDate1;
        public Label projectTableHeaderDate2;

        public VisualElement projectTableHeaderNameContainer;
        public VisualElement projectTableHeaderDate1Container;
        public VisualElement projectTableHeaderDate2Container;

        public VisualElement projectTableHeaderNameAscend;
        public VisualElement projectTableHeaderNameDescend;
        public VisualElement projectTableHeaderDate1Ascend;
        public VisualElement projectTableHeaderDate1Descend;
        public VisualElement projectTableHeaderDate2Ascend;
        public VisualElement projectTableHeaderDate2Descend;

        private int projectNameOrder = 0;
        private int projectDate1Order = 0;
        private int scenarioNameOrder = 0;
        private int scenarioDate1Order = 0;
        private int scenarioDate2Order = 0;

        //Save updater
        SaveUpdaterController saveUpdaterController;

        public LoadingPanel projectScenarioLoadingScreen;

        //Addon
        private AddonView newScenarioAddonView;

        private bool isTryingToCreateNewScenario = false;
        private bool newScenarioError = false;

        public VisualElement addonContent;

        // Create New Scenario
        public VisualElement scenarioNameContainer;
        public VisualElement scenarioTemplateContainer;
        public VisualElement scenarioAddonsContainer;

        public TextField scenarioNameInput;
        public Label newScenarioErrorLabel;
        public VisualElement templateTableEntriesContainer;

        public Button addonCreateButton;

        //private VisualElement currentPopUp;

        private readonly VisualElement inspectorDeleteModifierPopup;
        private readonly VisualElement inspectorDeleteObjectPopup;

        //Viewport Button
        private Button focusBtn;
        private Button gizmoModeBtn;
        private Button gizmoCenterModeBtn;
        private Button gridBtn;
        private bool gridShown = true;
        private readonly List<Button> viewButtons = new();

        // Toolbar Buttons
        private Button file;
        private Button settings;

        //FileMenu
        private VisualElement fileMenu;
        private Button fileOpen;
        private Button fileSave;
        private Button fileSaveAs;
        private Button fileSaveLocal;
        private Button fileExportToFactory;
        private Button fileCloseProject;
        private int numberOfFileButtons = -1;
        private int heightPerFileButton = -1;

        //Tools bar
        private Button selectBtn;
        private Button undoBtn;
        private Button redoBtn;
        private Button moveBtn;
        private Label countUndo;
        private Label countRedo;
        private VisualElement orangeUndo;
        private VisualElement greyedUndo;
        private VisualElement orangeRedo;
        private VisualElement greyedRedo;

        //Loading screen
        private VisualElement loadingScreen;
        private Label loadingScreenInfo;
        private Button loadingScreenCancel;
        private readonly VisualElement loadingScreenPercentage;
        public bool CanCancelLoading { get; protected set; } = false;

        //Resize border
        private VisualElement assetsTopBorder;

        //The ToolTipContainer In the scene
        public ToolTip toolTip = null;

        //Service
        private IWindowManager windowManager;

        private IGenericLogger logger;

        public IServiceProvider ServiceProvider { get; private set; }

        #endregion

        #region LogicFields

        [HideInInspector]
        public ModeCursor currentCursorMode = ModeCursor.Select;

        public bool IsEditorOpen { get; private set; } = false;

        private bool isSceneEditorDisplayed = true;
        /// <summary>
        /// Returns true if the Sketcher scene (viewport, hierarchie, explorer and inspector) is displayed.
        /// </summary>
        public bool IsSceneEditorDisplayed
        {
            get => this.IsEditorOpen && this.isSceneEditorDisplayed;
            set => this.isSceneEditorDisplayed = value;
        }

        private bool isSceneSaved = false;

        private HashSet<VisualElement> inputBeingModified = new();

        public bool IsInputBeingModified =>
#if UNITY_REFERENCES
            this.inputBeingModified.Count > 0 || InputFieldFactory.InputCurrentlyFocused;
#else
            false;
#endif

        //File menu
        private bool isFileMenuOpened = false;

        //Contextual menu
        private ContextualMenu contextualMenu;
        private readonly Dictionary<string, List<(string, VisualElement)>> connectorsAvailable = new();

        public bool IsMenuOpen => (this.isFileMenuOpened || this.contextualMenu.isMenuOpened);

        public bool IsPopUpOrMenuOpen => PopUpManager.Instance.IsPopUpOpen | this.IsMenuOpen;

        //ImportLocalAssetsPopUp
        public ImportAssetPanel importAssetPanel;

        //Assets
        public AssetsPanel assetsPanel;

        public InspectorPanel inspectorPanel;

        //Pop up
        private NewLocalWarningPopUp newLocalWarningPopUp;
        private AddConnectorPopUp addConnectorPopUp;
        private AddAddonPopUp addAddonPopUp;
        private LoginPopUp loginPopUp;
        private LoginFactoryPopUp loginFactoryPopUp;
        private SimplePopUp simplePopUp;

        private MaterialEditorPopUp materialEditorPopUp;
        private ScriptableObjectEditorPopUp scriptableObjectEditorPopUp;

        public RecuperateUnsavedLocalFilePopUp recuperateUnsavedLocalFilePopUp;
        public CloseProjectConfirmationPopUp closeProjectConfirmationPopUp;
        private CloseDreamtimeConfirmationPopUp closeDreamtimeConfirmationPopUp;
        private DeleteLocalSaveConfirmationPopUp deleteLocalSaveConfirmationPopUp;
        private ChooseScenarioNamePopUp chooseScenarioNamePopUp;
        public AddonDownloadPopup AddonDownloadPopup { get; private set; }
        public AddonDownload2Popup AddonDownload2Popup { get; private set; }
        public ServerSettingsPopUp serverSettingsPopUp;
        private DeleteModifierPopUp deleteModifierPopUp;
        private UpdateAssetsPopUp updateAssetsPopUp;
        private DeleteObjectPopUp deleteObjectPopUp;
        public ErrorPopUp errorPopUp;
        private DTMConsole console;
        public ToolboxesMakerPopUp toolboxesMakerPopUp;
        public OperationMakerPopUp operationMakerPopUp;
        public NothingHerePopUp nothingHerePopUp;
        public SettingsPopUp settingsPopUp;
        public ConfirmationPopUp confirmationPopUp;
        public ChangelogPopUp changelogPopUp;
        public UnityEvent lateCallBack;

        #endregion

        private string extensionToSave;

        #endregion

        #region Methods

        private void OnEnable()
        {
            UnityDragAndDropHook.InstallHook();
        }

        private void OnDisable()
        {
            UnityDragAndDropHook.UninstallHook();
        }

        private void BindScreen()
        {
            this.root = this.document.rootVisualElement;

            this.root.Q<Label>("version-number").text = Intraverse.Common.SketcherVersion.VERSION;

            BindChangelogPopUp();

            BindResizableWindows();

            BindPreviewViewport();

            BindMainMenu();

            BindToolbarButtons();

            BindFileMenu();

            BindContextualMenu();

            BindToolsButton();

            BindAssetLibrariesUI();

            BindNewLocalWarningPopUp();

            BindLoginPasswordPopUp();

            BindLoginPasswordFactoryPopUp();

            new ScreenLocker(this.root.Q<VisualElement>("screenLocker"));

            BindChooseScenarioNamePopUp();

            BindRecuperateUnsavedLocalFilePopUp();

            BindCloseProjectConfirmationPopUp();

            BindCloseDreamtimeConfirmationPopUp();

            BindDeleteLocalSaveConfirmationPopUp();

            BindAssetsLibrariesPopup();

            BindHierarchie();

            BindServerSettings();

            BindDeletePopUp();

            BindUpdateAssetsPopUp();

            BindLoadingScreen();

            BindNothing();

            BindSettingsPopUp();

            BindConfirmationPopUp();
            
            BindSimplePopUp();

            this.errorPopUp = new ErrorPopUp(this.root.Q<VisualElement>("errorPopUp"));

            this.toolboxesMakerPopUp = new ToolboxesMakerPopUp(this.root.Q<VisualElement>("toolboxes-maker-popup"));

            this.operationMakerPopUp = new OperationMakerPopUp(this.root.Q<VisualElement>("operation-maker-popup"));
        }

        public void AddVisualElementModified(VisualElement elt) => this.inputBeingModified.Add(elt);

        public void RemoveVisualElementModified(VisualElement elt) => this.inputBeingModified.Remove(elt);

        public void ClearInputModified() => this.inputBeingModified.Clear();

        #region UsefulMethods

        public static int nbDigitForRoundAssetTransform = 5;

        public static Vector3 RoundVector(Vector3 vector, int nbDigit)
        {
            Vector3 res;
            res.x = (float)System.Math.Round(vector.x, nbDigit);
            res.y = (float)System.Math.Round(vector.y, nbDigit);
            res.z = (float)System.Math.Round(vector.z, nbDigit);
            return res;
        }

        /// <summary>
        /// Method made to hide/set visible a VisualElement.
        /// Pop ups are not hidden because their coordinates are required to center them. (When a element switch from 
        /// DisplayStyle.Flex to DisplayStyle.None, its bounds are only re computed the next frame)
        /// </summary>
        public static void SetVisible(VisualElement elt, bool value, bool isPopUp = false)
        {
            if (isPopUp)
            {
                if (value)
                {
                    elt.style.left = Screen.width * ScreenScaler.WindowScale / 2 - elt.layout.width / 2;
                    elt.style.top = Screen.height * ScreenScaler.WindowScale / 2 - elt.layout.width / 2;
                }
                else
                {
                    elt.style.left = -4000;
                }
            }
            else
            {
                if (value)
                    elt.style.display = DisplayStyle.Flex;
                else
                    elt.style.display = DisplayStyle.None;
            }
        }

        private bool isMouseHoveringViewport;
        /// <summary>
        /// Returns true if the mouse is hovering the viewport (and not a pop up on top of the viewport). Returns false if the mouse hovers an element above the viewport (such as a pop up).
        /// </summary>
        public bool IsMouseHoveringViewport
        {
            get
            {
                if (PopUpManager.Instance.IsPopUpOpen || this.IsMenuOpen)
                    return false;
                else
                    return this.isMouseHoveringViewport;
            }
            private set => this.isMouseHoveringViewport = value;
        }

        /// <summary>
        /// Returns true if the mouse is hovering the viewport. This seconde method is created to be used when a drag and drop is performed.
        /// </summary>
        public bool IsMouseHoveringViewportDragAndDrop()
        {
            return (IsMouseHoveringElement(this.viewport));
        }

        public bool IsMouseHoveringHierarchyOrViewport()
        {
            if (PopUpManager.Instance.IsPopUpOpen || this.IsMenuOpen)
                return false;
            else
                return (IsMouseHoveringElement(this.viewport) || IsMouseHoveringElement(this.hierarchy));
        }

        /// <summary>
        /// Returns true if the user's mouse hovers a VisualElement
        /// </summary>
        /// <param name="element"></param>
        /// <returns></returns>
        public static bool IsMouseHoveringElement(VisualElement element)
        {
            if (element == null)
                return false;

            bool isOverlapping = false;

            var l1 = new Vector2(element.worldBound.x, element.worldBound.y); //Top left corner of drop zone
            var r1 = new Vector2(element.worldBound.x + element.worldBound.width, element.worldBound.y + element.worldBound.height); //bottom right corner of drop zone

            l1 /= ScreenScaler.WindowScale;
            r1 /= ScreenScaler.WindowScale;

            if ((l1.x < Input.mousePosition.x) && (Input.mousePosition.x < r1.x)
                && (l1.y < (Screen.height - Input.mousePosition.y)) && (r1.y > (Screen.height - Input.mousePosition.y)))
            {
                isOverlapping = true;
            }

            return isOverlapping;
        }

        /// <summary>
        /// Return all children and childrens of children of a VisualElement. MIGHT NOT WORK FOR CERTAIN UNITY STRUCTURE.
        /// Case added to the test : Foldout
        /// </summary>
        /// <param name="element"></param>
        /// <returns></returns>
        public static HashSet<VisualElement> GetAllChildRecursively(VisualElement element)
        {
            var toCheck = new List<VisualElement> { element };

            var lst = new HashSet<VisualElement>();

            for (int i = 0; i < toCheck.Count; i++)
            {
                if (toCheck[i] is Foldout f)
                {
                    Toggle toggle = f.Q<Toggle>();
                    toCheck.Add(toggle);
                    lst.Add(toggle);
                }

                toCheck.AddRange(toCheck[i].Children());
                lst.UnionWith(toCheck[i].Children());
            }

            return lst;
        }

        #endregion

        #region BindingWindows

        #region BindResizableWindows

        /// <summary>
        /// Adds ResizableManipulators to some borders to make tem able to resize some
        /// </summary>
        private void BindResizableWindows()
        {
            this.assetsTopBorder = this.root.Q<VisualElement>("assetsTopBorder");
            this.assetsTopBorder.AddManipulator(new ResizableManipulator(this.root.Q<VisualElement>("assets"), ResizeDirection.Vertical, false, this.root.Q<VisualElement>("preview")));

            VisualElement hierarchyRightBorder = this.root.Q<VisualElement>("hierarchyRightBorder");
            hierarchyRightBorder.AddManipulator(
                new ResizableManipulator(this.root.Q<VisualElement>("hierarchy"), ResizeDirection.Horizontal, false,
                this.root.Q<VisualElement>("preview")));

            VisualElement inspectorLeftBorder = this.root.Q<VisualElement>("inspectorLeftBorder");
            inspectorLeftBorder.AddManipulator(
                new ResizableManipulator(this.root.Q<VisualElement>("inspector"), ResizeDirection.Horizontal, true,
                this.root.Q<VisualElement>("preview")));

            VisualElement assetsLibrariesRightBorder = this.root.Q<VisualElement>("assetsLibrariesRightBorder");
            assetsLibrariesRightBorder.AddManipulator(
                 new ResizableManipulator(this.root.Q<VisualElement>("assetsLibraries"), ResizeDirection.Horizontal, false,
                this.root.Q<VisualElement>("assetsTab")));

            /*VisualElement rightAssetsResizeArea = root.Q<VisualElement>("rightAssetsResizeArea");
            rightAssetsResizeArea.AddManipulator(
                new ResizableManipulator(root.Q<VisualElement>("rightAssetsContainer"), ResizeDirection.Horizontal, false, true));*/
        }

        #endregion

        #region PreviewViewport

        private void BindPreviewViewport()
        {
            //To be able to check if the mouse's hovering the viewport.
            this.viewport = this.root.Q<VisualElement>("previewViewport");
            this.viewport.AddManipulator(new DropManipulator(DragType.LoadModelInViewPort) { onlyAvailableInVRProject = true });
            this.viewport.RegisterCallback<MouseEnterEvent>(e => this.isMouseHoveringViewport = true);
            this.viewport.RegisterCallback<MouseLeaveEvent>(e => this.isMouseHoveringViewport = false);

            //Binds the focus button
            this.focusBtn = this.root.Q<Button>("focus");
            this.focusBtn.style.color = new StyleColor(new Color(.7f, .7f, .7f, 1));
            this.focusBtn.clickable.clicked += () =>
            {
                CameraMovement.Instance.WantToFocus();
            };
            CameraMovement.Instance.focusButton = this.focusBtn;

            //Binds the button to set the gizmo mode
            this.gizmoModeBtn = this.root.Q<Button>("gizmoMode");
            this.gizmoModeBtn.style.color = new StyleColor(new Color(.7f, .7f, .7f, 1));
            this.gizmoModeBtn.text = GizmoManager.Instance.ModeToString();
            this.gizmoModeBtn.clickable.clicked += () =>
            {
                if (GizmoManager.Instance.mode == GizmoMode.Global && SketchAPI.CurrentItemsSelected.Count == 1)
                    GizmoManager.Instance.mode = GizmoMode.Local;
                else if (GizmoManager.Instance.mode == GizmoMode.Local)
                    GizmoManager.Instance.mode = GizmoMode.Global;

                this.gizmoModeBtn.text = GizmoManager.Instance.ModeToString();
            };

            this.gizmoCenterModeBtn = this.root.Q<Button>("gizmoCenter");
            this.gizmoCenterModeBtn.text = GizmoManager.Instance.CenterModeToString();
            this.gizmoCenterModeBtn.clickable.clicked += () =>
            {
                if (GizmoManager.Instance.centerMode == GizmoCenterMode.Center)
                    GizmoManager.Instance.centerMode = GizmoCenterMode.Pivot;
                else if (GizmoManager.Instance.centerMode == GizmoCenterMode.Pivot)
                    GizmoManager.Instance.centerMode = GizmoCenterMode.Center;

                this.gizmoCenterModeBtn.text = GizmoManager.Instance.CenterModeToString();
            };

            //Binds the view buttons
            Button leftView = this.root.Q<Button>("left");
            this.viewButtons.Add(leftView);
            leftView.clickable.clicked += () => OnViewButtonClick(CameraView.Left, leftView);
            Button rightView = this.root.Q<Button>("right");
            this.viewButtons.Add(rightView);
            rightView.clickable.clicked += () => OnViewButtonClick(CameraView.Right, rightView);
            Button topView = this.root.Q<Button>("top");
            this.viewButtons.Add(topView);
            topView.clickable.clicked += () => OnViewButtonClick(CameraView.Top, topView);
            Button bottomView = this.root.Q<Button>("bottom");
            this.viewButtons.Add(bottomView);
            bottomView.clickable.clicked += () => OnViewButtonClick(CameraView.Bottom, bottomView);
            Button frontView = this.root.Q<Button>("front");
            this.viewButtons.Add(frontView);
            frontView.clickable.clicked += () => OnViewButtonClick(CameraView.Front, frontView);
            Button rearView = this.root.Q<Button>("rear");
            this.viewButtons.Add(rearView);
            rearView.clickable.clicked += () => OnViewButtonClick(CameraView.Back, rearView);

            //Binds the grid button

            this.gridBtn = this.root.Q<Button>("gridMode");

            this.gridBtn.AddManipulator(new ToolTipManipulator(this.toolTip, ToolTipPositionningHint.Bottom));

            this.gridBtn.clicked += () =>
            {
                this.gridShown = !this.gridShown;

                this.grid.gameObject.SetActive(this.gridShown);

                if (this.gridShown)
                    this.gridBtn.AddToClassList("viewButtonSelected");
                else
                    this.gridBtn.RemoveFromClassList("viewButtonSelected");
            };

            SketchAPI.OnReset += () =>
            {
                if (!this.gridShown)
                {
                    this.gridShown = true;

                    this.grid.gameObject.SetActive(true);

                    this.gridBtn.AddToClassList("viewButtonSelected");
                }
            };

            this.gridShown = true;
            this.gridBtn.AddToClassList("viewButtonSelected");
        }

        private void OnViewButtonClick(CameraView view, Button button)
        {
            UnSelectAllViewButtons();

            button.AddToClassList("viewButtonSelected");

            CameraMovement.Instance.WandToAligneToView(view);
        }

        public void UnSelectAllViewButtons()
        {
            foreach (Button btn in this.viewButtons)
            {
                btn.RemoveFromClassList("viewButtonSelected");
            }
        }

        public bool IsGridShown()
        {
            return this.gridShown;
        }

        #endregion

        #region MainMenu

        /// <summary>
        /// Bind the UI of the menu before entering the editor.
        /// </summary>
        private void BindMainMenu()
        {
            // main windows
            this.homeButton = this.root.Q<Button>("home-btn");
            this.newButton = this.root.Q<Button>("new-btn");
            this.updateBtn = this.root.Q<Button>("update-btn");
            this.openButton = this.root.Q<Button>("open-btn");
            this.newScenarioButton = this.root.Q<Button>("new-scenario-btn");
            this.importScenarioButton = this.root.Q<Button>("import-scenario-btn");
            this.mainMenu = this.root.Q<VisualElement>("main-menuContainer");
            this.editor = this.root.Q<VisualElement>("editorContainer");

            this.versionButton = this.root.Q<Button>("version");
            this.versionIcon = this.root.Q<VisualElement>("version-icon");

            // Acount Factory
            this.accountFactory = this.root.Q<VisualElement>("accountFactory");
            this.accountFactoryPicture = this.root.Q<VisualElement>("accountFactoryPicture");
            this.accountFactoryInitials = this.root.Q<Label>("accountFactoryInitials");
            this.accountFactoryUsername = this.root.Q<Label>("accountFactoryUsername");
            this.accountFactoryEmail = this.root.Q<Label>("accountFactoryEmail");

            this.accountFactoryMenu = this.root.Q<VisualElement>("accountFactoryMenu");
            this.accountFactoryDisconnect = this.root.Q<Button>("accountFactoryDisconnect");

            // Factory related
            this.projectTable = this.root.Q<VisualElement>("project-table");

            this.returnScenarioButton = this.root.Q<Button>("return-scenario-btn");
            this.returnAddonButton = this.root.Q<Button>("return-addon-btn");
            this.refreshProjectButton = this.root.Q<Button>("refresh-project-btn");
            this.refreshScenariosButton = this.root.Q<Button>("refresh-scenario-btn");
            this.refreshAddonsButton = this.root.Q<Button>("refresh-addon-btn");
            this.projectTableLabel = this.root.Q<Label>("project-label");
            this.projectTableEntries = this.root.Q<VisualElement>("table-entries");
            this.projectTableEntriesHeader = this.root.Q<VisualElement>("table-description");
            this.projectTableEntriesContainer = this.root.Q<VisualElement>("table-entries-container");

            this.projectTableHeaderDate1 = this.root.Q<Label>("table-header-date1");
            this.projectTableHeaderDate2 = this.root.Q<Label>("table-header-date2");

            this.projectTableHeaderNameContainer = this.root.Q<VisualElement>("table-header-name-container");
            this.projectTableHeaderDate1Container = this.root.Q<VisualElement>("table-header-date1-container");
            this.projectTableHeaderDate2Container = this.root.Q<VisualElement>("table-header-date2-container");

            this.projectTableHeaderNameAscend = this.root.Q<VisualElement>("table-header-name-ascend");
            this.projectTableHeaderNameDescend = this.root.Q<VisualElement>("table-header-name-descend");
            this.projectTableHeaderDate1Ascend = this.root.Q<VisualElement>("table-header-date1-ascend");
            this.projectTableHeaderDate1Descend = this.root.Q<VisualElement>("table-header-date1-descend");
            this.projectTableHeaderDate2Ascend = this.root.Q<VisualElement>("table-header-date2-ascend");
            this.projectTableHeaderDate2Descend = this.root.Q<VisualElement>("table-header-date2-descend");

            this.projectNameOrder = PlayerPrefs.GetInt("projectNameOrder", 1);
            this.projectDate1Order = PlayerPrefs.GetInt("projectDate1Order", 0);
            this.scenarioNameOrder = PlayerPrefs.GetInt("scenarioNameOrder", 1);
            this.scenarioDate1Order = PlayerPrefs.GetInt("scenarioDate1Order", 0);
            this.scenarioDate2Order = PlayerPrefs.GetInt("scenarioDate2Order", 0);

            this.addonContent = this.root.Q<VisualElement>("new-scenario-content");

            this.scenarioNameContainer = this.root.Q<VisualElement>("scenarioNameContainer");
            this.scenarioTemplateContainer = this.root.Q<VisualElement>("scenarioTemplateContainer");
            this.scenarioAddonsContainer = this.root.Q<VisualElement>("scenarioAddonsContainer");

            this.scenarioNameInput = this.root.Q<TextField>("scenario-name-input");
            this.newScenarioErrorLabel = this.root.Q<Label>("newScenarioError");
            this.templateTableEntriesContainer = this.root.Q<VisualElement>("template-content");

            // Save update
            this.saveUpdaterController = new SaveUpdaterController(this.root.Q("update-save-table"));
            this.saveUpdaterController.Hide();

            this.projectScenarioLoadingScreen = new LoadingPanel(this.root.Q<VisualElement>("projectScenarioLoadingScreen"));

            #region tooltip
            this.toolTip = new ToolTip();
            this.root.Add(this.toolTip);
            #endregion

            SketchAPI.onFactoryAuthenticationSuccess.AddListener(() =>
            {
                if (IsProjectScenarioLoadingScreen())
                {
                    if (this.switchingToProjectView)
                        SetProjectScenarioLoadingScreen(true, "Fetching Project List..");
                    else if (this.switchingToScenarioView)
                        SetProjectScenarioLoadingScreen(true, "Fetching Scenario List..");
                }
            });

            this.newScenarioAddonView = new AddonView(this.addonContent);

            this.addonCreateButton = this.root.Q<Button>("scenario-create");

            ResetMainMenuDisplays();

            Debug.Assert(this.mainMenu != null);
            Debug.Assert(this.editor != null);

            SketchAPI.onFactoryAuthenticationSuccess.AddListener(() =>
            {
                if (!this.IsEditorOpen)
                {
                    CleanFactoryEntries();
                    ResetMainMenuDisplays();
                    SwitchToProjectView();
                    ShowTrialLicenseBanner();
                }
            });

            SetVisible(this.editor, false);

            // Left Side Menu

            this.homeButton.clickable.clicked += () =>
            {
                CleanFactoryEntries();
                ResetMainMenuDisplays();
                SwitchToProjectView();
            };

            this.homeButton.AddManipulator(new ToolTipManipulator(this.toolTip, ToolTipPositionningHint.Right));

            this.newButton.clickable.clicked += () =>
            {
                void s(ProjectType type)
                {
                    SketchAPI.New(type);
                    SetScenePathLabel("Untitled*");
                    this.isSceneSaved = false;
                }

                this.newLocalWarningPopUp.OpenPopUp(s);
            };

            this.newButton.AddManipulator(new ToolTipManipulator(this.toolTip, ToolTipPositionningHint.Right));

            this.updateBtn.clickable.clicked += () =>
            {
                this.updateBtn.AddToClassList("action-btn-side-disabled");
                this.homeButton.RemoveFromClassList("action-btn-side-disabled");
                this.homeButton.pickingMode = PickingMode.Position;

                this.projectTable.Hide();
                this.saveUpdaterController.Display();
            };

            this.updateBtn.AddManipulator(new ToolTipManipulator(this.toolTip, ToolTipPositionningHint.Right));

            this.openButton.clickable.clicked += () =>
            {
                FileExplorer.OpenSaveFileAsync("Open File", paths =>
                {
                    if (paths.Length == 1)
                    {
                        PlayAPI.Load(paths[0]);
                        SetScenePathLabel(paths[0]);
                        this.isSceneSaved = true;
                    }
                });
            };

            this.openButton.AddManipulator(new ToolTipManipulator(this.toolTip, ToolTipPositionningHint.Right));

            this.newScenarioButton.clickable.clicked += () =>
            {
                SwitchToNewScenarioView();
                //chooseScenarioNamePopUp.OpenForNewScenario(currentProject, () => 
                //{
                //    SetVisible(mainMenu, false);
                //    SetVisible(editor, true);
                //    IsEditorOpen = true;
                //    isSceneSaved = false;
                //}, null);
            };

            this.importScenarioButton.clickable.clicked += () =>
            {
                FileExplorer.OpenSaveFileAsync("Import File", paths =>
                {
                    if (paths.Length == 1)
                    {
                        this.chooseScenarioNamePopUp.OpenForImport(paths[0], this.currentProject, () => { SwitchToScenarioView(this.currentProject); }, null);
                    }
                });
            };

            this.versionButton.clickable.clicked += () =>
            {
                this.changelogPopUp.OpenPopUp();
                this.versionIcon.Hide();
            };

            // Right Side Menu

            this.returnScenarioButton.clickable.clicked += () =>
            {
                SwitchToProjectView();
            };

            this.refreshProjectButton.clickable.clicked += () =>
            {
                SwitchToProjectView();
            };

            this.refreshScenariosButton.clickable.clicked += () =>
            {
                SwitchToScenarioView(this.currentProject);
            };

            this.returnAddonButton.clickable.clicked += () =>
            {
                SwitchToScenarioView(this.currentProject);
            };

            this.refreshAddonsButton.clickable.clicked += () =>
            {
                SwitchToNewScenarioView();
            };

            this.scenarioNameInput.RegisterValueChangedCallback(e =>
            {
                CheckForNamingError(e.newValue);
            });

            this.addonCreateButton.clickable.clicked += () =>
            {
                if (this.isTryingToCreateNewScenario)
                    return;

                this.isTryingToCreateNewScenario = true;

                CheckForNamingError(this.scenarioNameInput.value);

                if (this.newScenarioError)
                {
                    this.isTryingToCreateNewScenario = false;

                    return;
                }

                CheckScenarioNameNotTaken(this.scenarioNameInput.value, () => { this.isTryingToCreateNewScenario = false; CreateNewFactoryScenario(); }, (str) =>
                {
                    this.isTryingToCreateNewScenario = false;

                    this.newScenarioErrorLabel.text = str;
                    this.newScenarioErrorLabel.style.color = new StyleColor(new Color(1f, 0f, 0f));

                    this.newScenarioErrorLabel.style.display = DisplayStyle.Flex;

                    this.newScenarioError = true;
                });
            };

            this.projectTableHeaderNameContainer.RegisterCallback<MouseUpEvent>(e =>
            {
                OnTableHeaderNameClick();
            });
            this.projectTableHeaderDate1Container.RegisterCallback<MouseUpEvent>(e =>
            {
                OnTableHeaderDate1Click();
            });
            this.projectTableHeaderDate2Container.RegisterCallback<MouseUpEvent>(e =>
            {
                OnTableHeaderDate2Click();
            });

            SketchAPI.onFactoryAuthenticationSuccess.AddListener(() => RefreshAccountFactory());

            this.accountFactory.RegisterCallback<MouseUpEvent>(e =>
            {
                if (SketchAPI.IsConnected())
                {
                    ShowAccountFactoryMenu();
                }
                else
                    this.loginFactoryPopUp.OpenPopUp();
            });

            this.accountFactory.RegisterCallback<MouseEnterEvent>(e =>
            {
                this.accountFactory.style.backgroundColor = new Color(0f, 0f, 0f, 0.2f);
            });

            this.accountFactory.RegisterCallback<MouseLeaveEvent>(e =>
            {
                this.accountFactory.style.backgroundColor = new Color(0f, 0f, 0f, 0f);
            });

            this.accountFactoryMenu.RegisterCallback<MouseEnterEvent>(e =>
            {
                this.accountFactory.style.backgroundColor = new Color(0f, 0f, 0f, 0f);
            });

            this.accountFactoryMenu.RegisterCallback<MouseLeaveEvent>(e =>
            {
                if (IsMouseHoveringElement(this.accountFactory))
                    this.accountFactory.style.backgroundColor = new Color(0f, 0f, 0f, 0.2f);
            });

            this.accountFactoryDisconnect.clicked += () =>
            {
                SketchAPI.Disconnect();

                RefreshAccountFactory();

                CloseAccountFactoryMenu();

                SwitchToProjectView();

                SketchAPI.RetryCheckUnsavedLocalFile();
            };

            RefreshAccountFactory();

            CloseAccountFactoryMenu();
        }

        private void OnProjectTypeSelectChanged(ProjectType type)
        {
            if (type == ProjectType.XRStories)
                this.scenarioAddonsContainer.Hide();
            else
                this.scenarioAddonsContainer.Display();
        }

        private void CheckForNamingError(string str)
        {
            if (str.IndexOfAny(ChooseScenarioNamePopUp.ForbiddenChars) != -1)
            {
                this.newScenarioErrorLabel.text = "A scenario name cannot contain the following characters: / \\ : * ? \" < > | .";
                this.newScenarioErrorLabel.style.color = new StyleColor(new Color(1f, 0.5f, 0f));

                this.newScenarioErrorLabel.style.display = DisplayStyle.Flex;

                this.newScenarioError = true;
            }
            else if (string.IsNullOrWhiteSpace(str))
            {
                this.newScenarioErrorLabel.text = "A name is mandatory for the scenario.";
                this.newScenarioErrorLabel.style.color = new StyleColor(new Color(1f, 0.5f, 0f));

                this.newScenarioErrorLabel.style.display = DisplayStyle.Flex;

                this.newScenarioError = true;
            }
            else
            {
                this.newScenarioErrorLabel.style.display = DisplayStyle.None;

                this.newScenarioError = false;
            }
        }

        private void CheckScenarioNameNotTaken(string str, Action onSuccess, Action<string> onFailure)
        {
            SketchAPI.GetScenarioList(this.currentProject,
                (lst) =>
                {
                    foreach (Scenario scenario in lst)
                        if (scenario.name.CompareTo(str) == 0)
                        {
                            onFailure?.Invoke("This name is already taken. Please choose another one.");
                            return;
                        }

                    onSuccess?.Invoke();
                },
                (strError) =>
                {
                    onFailure?.Invoke(strError);
                });
        }

        public void CreateNewFactoryScenario()
        {
            void func(List<Addon.AddonMemory> addons)
            {
                this.AddonDownload2Popup.OpenAddonDownloadPopup(
                            this.currentProject,
                            this.scenarioNameInput.text,
                            ProjectType.VR,
                            addons,
                            () =>
                            {
                                this.isSceneSaved = false;
                            },
                            () => { }
                        );
            }

            this.newScenarioAddonView.ValidateAddonList(func, null);
        }

        public void RefreshAccountFactory()
        {
            if (SketchAPI.IsConnected())
            {
                this.accountFactoryPicture.style.display = DisplayStyle.Flex;
                this.accountFactoryEmail.style.display = DisplayStyle.Flex;

                FactoryAccountInformations accountInfos = SketchAPI.GetFactoryAccountInformations();

                this.accountFactoryUsername.text = accountInfos.username;
                this.accountFactoryEmail.text = accountInfos.email;

                string[] splitUserName = accountInfos.username.Split(' ', '_');
                string c1 = ((splitUserName[0].Length > 0) ? splitUserName[0][0].ToString().ToUpper() : "");
                string c2 = ((splitUserName.Length > 1 && splitUserName[1].Length > 0) ? splitUserName[1][0].ToString().ToUpper() : "");

                this.accountFactoryInitials.text = c1 + c2;

                if (string.IsNullOrWhiteSpace(this.accountFactoryInitials.text))
                    this.accountFactoryInitials.text = "404";
            }
            else
            {
                this.accountFactoryPicture.style.display = DisplayStyle.None;
                this.accountFactoryEmail.style.display = DisplayStyle.None;

                this.accountFactoryUsername.text = "Connect to Factory";
            }
        }

        public void ShowAccountFactoryMenu()
        {
            if (!this.isAccountFactoryMenuOpened)
            {
                this.isAccountFactoryMenuOpened = true;

                this.accountFactoryMenu.style.display = DisplayStyle.Flex;
            }
        }

        public void CloseAccountFactoryMenu()
        {
            if (this.isAccountFactoryMenuOpened)
            {
                this.isAccountFactoryMenuOpened = false;

                this.accountFactoryMenu.style.display = DisplayStyle.None;
            }
        }

        public void ResetMainMenuDisplays()
        {
            this.projectTable.style.display = (SketchAPI.IsConnected()) ? DisplayStyle.Flex : DisplayStyle.None;

            this.projectTableLabel.text = "Projects";
            this.projectTableEntries.style.display = DisplayStyle.Flex;
            this.projectTableEntriesHeader.style.display = DisplayStyle.Flex;
            this.projectTableEntriesContainer.style.display = DisplayStyle.Flex;
            this.projectTableHeaderDate2.style.display = DisplayStyle.None;

            this.projectTableHeaderNameAscend.style.display = (this.projectNameOrder == 1) ? DisplayStyle.Flex : DisplayStyle.None;
            this.projectTableHeaderNameDescend.style.display = (this.projectNameOrder == -1) ? DisplayStyle.Flex : DisplayStyle.None;
            this.projectTableHeaderDate1Ascend.style.display = (this.projectDate1Order == 1) ? DisplayStyle.Flex : DisplayStyle.None;
            this.projectTableHeaderDate1Descend.style.display = (this.projectDate1Order == -1) ? DisplayStyle.Flex : DisplayStyle.None;
            this.projectTableHeaderDate2Ascend.style.display = DisplayStyle.None;
            this.projectTableHeaderDate2Descend.style.display = DisplayStyle.None;

            this.returnScenarioButton.style.display = DisplayStyle.None;
            this.returnAddonButton.style.display = DisplayStyle.None;
            this.refreshProjectButton.style.display = DisplayStyle.Flex;
            this.refreshScenariosButton.style.display = DisplayStyle.None;
            this.refreshAddonsButton.style.display = DisplayStyle.None;

            this.addonContent.style.display = DisplayStyle.None;

            this.newButton.style.display = DisplayStyle.Flex;
            this.updateBtn.style.display = DisplayStyle.Flex;
            this.updateBtn.RemoveFromClassList("action-btn-side-disabled");
            this.openButton.style.display = DisplayStyle.Flex;
            this.newScenarioButton.style.display = DisplayStyle.None;
            this.importScenarioButton.style.display = DisplayStyle.None;

            this.saveUpdaterController.Hide();

            if (!this.homeButton.ClassListContains("action-btn-side-disabled"))
            {
                this.homeButton.AddToClassList("action-btn-side-disabled");
                this.homeButton.pickingMode = PickingMode.Ignore;
            }

            CheckChangelogs();
        }

        private void CheckChangelogs()
        {
            string path = inetum.unityUtils.systemIO.Path.Combine(TwinPlayer.Instance.AppRoot, TwinPlayer.stdAssetPath, TwinPlayer.stdChangelogPath);

            var fileInfos = Directory.GetFiles(path).Select(str => new FileInfo(str)).OrderByDescending(fileInfo => FileInfoToVersion(fileInfo)).ToList();

            this.changelogPopUp.UpdateFileList(fileInfos, true);

            if (fileInfos.Count > 0 && fileInfos[0].Name[..^fileInfos[0].Extension.Length] != PlayerPrefs.GetString(ChangelogPopUp.PlayerPrefLastChangelogSeen, ""))
            {
                this.versionIcon.Display();
            }
            else
            {
                this.versionIcon.Hide();
            }
        }

        int FileInfoToVersion(FileInfo info)
        {
            string[] v = info.Name.Split('.');
            if (v.Length >= 3 && int.TryParse(v[0], out int v0) && int.TryParse(v[1], out int v1) && int.TryParse(v[2], out int v2))
                return v0 * 1000000 + v1 * 1000 + v2;
            return 0;
        }

        public void SetDisplaysForScenarioView(Project project)
        {
            this.projectTableLabel.text = project.name;
            this.projectTableEntries.style.display = DisplayStyle.Flex;
            this.projectTableEntriesHeader.style.display = DisplayStyle.Flex;
            this.projectTableEntriesContainer.style.display = DisplayStyle.Flex;
            this.projectTableHeaderDate2.style.display = DisplayStyle.Flex;

            this.projectTableHeaderNameAscend.style.display = (this.scenarioNameOrder == 1) ? DisplayStyle.Flex : DisplayStyle.None;
            this.projectTableHeaderNameDescend.style.display = (this.scenarioNameOrder == -1) ? DisplayStyle.Flex : DisplayStyle.None;
            this.projectTableHeaderDate1Ascend.style.display = (this.scenarioDate1Order == 1) ? DisplayStyle.Flex : DisplayStyle.None;
            this.projectTableHeaderDate1Descend.style.display = (this.scenarioDate1Order == -1) ? DisplayStyle.Flex : DisplayStyle.None;
            this.projectTableHeaderDate2Ascend.style.display = (this.scenarioDate2Order == 1) ? DisplayStyle.Flex : DisplayStyle.None;
            this.projectTableHeaderDate2Descend.style.display = (this.scenarioDate2Order == -1) ? DisplayStyle.Flex : DisplayStyle.None;

            this.returnScenarioButton.style.display = DisplayStyle.Flex;
            this.returnAddonButton.style.display = DisplayStyle.None;
            this.refreshProjectButton.style.display = DisplayStyle.None;
            this.refreshScenariosButton.style.display = DisplayStyle.Flex;
            this.refreshAddonsButton.style.display = DisplayStyle.None;

            this.addonContent.style.display = DisplayStyle.None;

            this.newButton.style.display = DisplayStyle.None;
            this.updateBtn.style.display = DisplayStyle.None;
            this.updateBtn.RemoveFromClassList("action-btn-side-disabled");
            this.openButton.style.display = DisplayStyle.None;
            this.newScenarioButton.style.display = DisplayStyle.Flex;
            this.importScenarioButton.style.display = DisplayStyle.Flex;

            if (this.homeButton.ClassListContains("action-btn-side-disabled"))
            {
                this.homeButton.RemoveFromClassList("action-btn-side-disabled");
                this.homeButton.pickingMode = PickingMode.Position;
            }
        }

        public void SetDisplaysForAddonView()
        {
            this.projectTableLabel.text = "New scenario";
            this.newScenarioAddonView.SetDisplay();

            this.projectTableEntries.style.display = DisplayStyle.None;
            this.projectTableEntriesHeader.style.display = DisplayStyle.None;
            this.projectTableEntriesContainer.style.display = DisplayStyle.None;
            this.projectTableHeaderDate2.style.display = DisplayStyle.None;

            this.projectTableHeaderNameAscend.style.display = DisplayStyle.None;
            this.projectTableHeaderNameDescend.style.display = DisplayStyle.None;
            this.projectTableHeaderDate1Ascend.style.display = DisplayStyle.None;
            this.projectTableHeaderDate1Descend.style.display = DisplayStyle.None;
            this.projectTableHeaderDate2Ascend.style.display = DisplayStyle.None;
            this.projectTableHeaderDate2Descend.style.display = DisplayStyle.None;

            this.returnScenarioButton.style.display = DisplayStyle.None;
            this.returnAddonButton.style.display = DisplayStyle.Flex;
            this.refreshProjectButton.style.display = DisplayStyle.None;
            this.refreshScenariosButton.style.display = DisplayStyle.None;
            this.refreshAddonsButton.style.display = DisplayStyle.Flex;

            this.addonContent.style.display = DisplayStyle.Flex;

            this.newButton.style.display = DisplayStyle.None;
            this.updateBtn.style.display = DisplayStyle.None;
            this.openButton.style.display = DisplayStyle.None;
            this.newScenarioButton.style.display = DisplayStyle.Flex;
            this.importScenarioButton.style.display = DisplayStyle.Flex;

            if (this.homeButton.ClassListContains("action-btn-side-disabled"))
            {
                this.homeButton.RemoveFromClassList("action-btn-side-disabled");
                this.homeButton.pickingMode = PickingMode.Position;
            }
        }

        public void OnTableHeaderNameClick()
        {
            if (!SketchAPI.IsConnected())
                return;

            if (this.currentProject == null)
            {
                this.projectNameOrder = (this.projectNameOrder == 0) ? 1 : ((this.projectNameOrder == 1) ? -1 : 0);
                this.projectDate1Order = 0;

                PlayerPrefs.SetInt("projectNameOrder", this.projectNameOrder);
                PlayerPrefs.SetInt("projectDate1Order", this.projectDate1Order);

                ResetMainMenuDisplays();

                if (this.projectPopulatedList != null)
                    PopulateFactoryEntries(this.projectPopulatedList);
            }
            else
            {
                this.scenarioNameOrder = (this.scenarioNameOrder == 0) ? 1 : ((this.scenarioNameOrder == 1) ? -1 : 0);
                this.scenarioDate1Order = 0;
                this.scenarioDate2Order = 0;

                PlayerPrefs.SetInt("scenarioNameOrder", this.scenarioNameOrder);
                PlayerPrefs.SetInt("scenarioDate1Order", this.scenarioDate1Order);
                PlayerPrefs.SetInt("scenarioDate2Order", this.scenarioDate2Order);

                SetDisplaysForScenarioView(this.currentProject);

                if (this.scenarioPopulatedList != null)
                    PopulateFactoryEntries(this.scenarioPopulatedList);
            }
        }

        public void OnTableHeaderDate1Click()
        {
            if (!SketchAPI.IsConnected())
                return;

            if (this.currentProject == null)
            {
                this.projectNameOrder = 0;
                this.projectDate1Order = (this.projectDate1Order == 0) ? -1 : ((this.projectDate1Order == -1) ? 1 : 0);

                PlayerPrefs.SetInt("projectNameOrder", this.projectNameOrder);
                PlayerPrefs.SetInt("projectDate1Order", this.projectDate1Order);

                ResetMainMenuDisplays();

                if (this.projectPopulatedList != null)
                    PopulateFactoryEntries(this.projectPopulatedList);
            }
            else
            {
                this.scenarioNameOrder = 0;
                this.scenarioDate1Order = (this.scenarioDate1Order == 0) ? -1 : ((this.scenarioDate1Order == -1) ? 1 : 0);
                this.scenarioDate2Order = 0;

                PlayerPrefs.SetInt("scenarioNameOrder", this.scenarioNameOrder);
                PlayerPrefs.SetInt("scenarioDate1Order", this.scenarioDate1Order);
                PlayerPrefs.SetInt("scenarioDate2Order", this.scenarioDate2Order);

                SetDisplaysForScenarioView(this.currentProject);

                if (this.scenarioPopulatedList != null)
                    PopulateFactoryEntries(this.scenarioPopulatedList);
            }
        }

        public void OnTableHeaderDate2Click()
        {
            if (!SketchAPI.IsConnected())
                return;

            if (this.currentProject == null)
            {
                this.projectNameOrder = 0;
                this.projectDate1Order = (this.projectDate1Order == 0) ? -1 : ((this.projectDate1Order == -1) ? 1 : 0);

                PlayerPrefs.SetInt("projectNameOrder", this.projectNameOrder);
                PlayerPrefs.SetInt("projectDate1Order", this.projectDate1Order);

                ResetMainMenuDisplays();

                if (this.projectPopulatedList != null)
                    PopulateFactoryEntries(this.projectPopulatedList);
            }
            else
            {
                this.scenarioNameOrder = 0;
                this.scenarioDate1Order = 0;
                this.scenarioDate2Order = (this.scenarioDate2Order == 0) ? -1 : ((this.scenarioDate2Order == -1) ? 1 : 0);

                PlayerPrefs.SetInt("scenarioNameOrder", this.scenarioNameOrder);
                PlayerPrefs.SetInt("scenarioDate1Order", this.scenarioDate1Order);
                PlayerPrefs.SetInt("scenarioDate2Order", this.scenarioDate2Order);

                SetDisplaysForScenarioView(this.currentProject);

                if (this.scenarioPopulatedList != null)
                    PopulateFactoryEntries(this.scenarioPopulatedList);
            }
        }

        public void CleanFactoryEntries()
        {
            foreach (VisualElement element in this.currentProjectTableEntries)
            {
                element.RemoveFromHierarchy();
            }

            this.currentProjectTableEntries.Clear();
        }

        public string ParseDate(DateTime date)
        {
            if (date == DateTime.MinValue || date == DateTime.MaxValue)
                return "--/--/---- --:--";

            return date.ToString("dd/MM/yyyy HH:mm");
        }

        public List<Project> projectPopulatedList = null;
        public void PopulateFactoryEntries(List<Project> projects)
        {
            CleanFactoryEntries();

            this.projectPopulatedList = projects;

            VisualElement element;

            IEnumerable<Project> proj = null;

            if (this.projectNameOrder == 1)
                proj = projects.OrderBy(p => p.name);
            else if (this.projectNameOrder == -1)
                proj = projects.OrderByDescending(p => p.name);
            else if (this.projectDate1Order == 1)
                proj = projects.OrderBy(p => p.lastModification);
            else if (this.projectDate1Order == -1)
                proj = projects.OrderByDescending(p => p.lastModification);
            else
                proj = projects;

            foreach (Project project in proj)
            {
                element = this.factoryProjectEntry.CloneTree();

                element.Q<Label>("table-name").text = project.name;
                element.Q<Label>("table-information").text = "Scenarios: " + project.scenarios.Count;
                element.Q<Label>("table-file-date").text = ParseDate(project.lastModification);

                element.Q<VisualElement>("table-file-icon-scenario").style.display = DisplayStyle.None;
                element.Q<Label>("table-file-date2").style.display = DisplayStyle.None;

                element.Q<Label>("notExportedToFactory").style.display = DisplayStyle.None;

                element.Q<Button>("revertButton").style.display = DisplayStyle.None;
                element.Q<Button>("deleteButton").style.display = DisplayStyle.None;

                element.RegisterCallback<MouseDownEvent>(e =>
                {
                    SwitchToScenarioView(project);
                });

                this.projectTableEntriesContainer.Add(element);
                this.currentProjectTableEntries.Add(element);
            }
        }

        public List<Scenario> scenarioPopulatedList = null;
        public void PopulateFactoryEntries(List<Scenario> scenarios)
        {
            CleanFactoryEntries();

            this.scenarioPopulatedList = scenarios;

            VisualElement element;

            IEnumerable<Scenario> scen = null;

            if (this.scenarioNameOrder == 1)
                scen = scenarios.OrderBy(p => p.name);
            else if (this.scenarioNameOrder == -1)
                scen = scenarios.OrderByDescending(p => p.name);
            else if (this.scenarioDate1Order == 1)
                scen = scenarios.OrderBy(p => p.lastModification);
            else if (this.scenarioDate1Order == -1)
                scen = scenarios.OrderByDescending(p => p.lastModification);
            else if (this.scenarioDate2Order == 1)
                scen = scenarios.OrderBy(p => p.creationDate);
            else if (this.scenarioDate2Order == -1)
                scen = scenarios.OrderByDescending(p => p.creationDate);
            else
                scen = scenarios;

            foreach (Scenario scenario in scen)
            {
                bool notExportedToFactory = SketchAPI.IsScenarioNotExportedToFactory(this.currentProject, scenario);
                element = this.factoryProjectEntry.CloneTree();

                element.Q<Label>("table-name").text = scenario.name;
                element.Q<Label>("table-file-date").text = ParseDate(scenario.lastModification);
                element.Q<Label>("table-file-date2").text = ParseDate(scenario.creationDate);

                element.Q<VisualElement>("table-file-icon-project").style.display = DisplayStyle.None;
                element.Q<Label>("table-information").style.display = DisplayStyle.None;

                element.Q<Label>("notExportedToFactory").style.display = (notExportedToFactory) ? DisplayStyle.Flex : DisplayStyle.None;

                Button revert = element.Q<Button>("revertButton");
                Button delete = element.Q<Button>("deleteButton");
                Button import = element.Q<Button>("importButton");

                revert.style.display = (notExportedToFactory && !scenario.isLocalOnly) ? DisplayStyle.Flex : DisplayStyle.None;
                delete.style.display = (notExportedToFactory && scenario.isLocalOnly) ? DisplayStyle.Flex : DisplayStyle.None;
                import.style.display = (!notExportedToFactory && !scenario.isLocalOnly) ? DisplayStyle.Flex : DisplayStyle.None;
                import.tooltip = "Import new scenario version";

                revert.clickable.clicked += () =>
                {
                    this.deleteLocalSaveConfirmationPopUp.OpenPopUp(scenario, this.currentProject);
                };

                delete.clickable.clicked += () =>
                {
                    this.deleteLocalSaveConfirmationPopUp.OpenPopUp(scenario, this.currentProject);
                };

                void s() { SwitchToScenarioView(this.currentProject); }

                void f(string str) { SketchAPI.Log(str, LOG_SEVERITY.High, true); }

                import.clickable.clicked += () =>
                {
                    FileExplorer.OpenSaveFileAsync("Import File", paths =>
                    {
                        if (paths.Length == 1)
                        {
                            //Import new scenario version
                            UIManager.Instance.SetLoadingScreen("ImportNewScenarioVersion", true, true);
                            SketchAPI.ImportScenario(this.currentProject, scenario, paths[0], () =>
                            {
                                UIManager.Instance.SetLoadingScreen("ImportNewScenarioVersion", false);
                                s();
                            }, (string str) =>
                            {
                                UIManager.Instance.SetLoadingScreen("ImportNewScenarioVersion", false);
                                f(str);
                            });

                        }
                    });

                };

                element.RegisterCallback<MouseDownEvent>(e =>
                {
                    Instance.SetLoadingScreen("LoadingSave", true, true);
                    SketchAPI.LoadScenario(scenario.project, scenario, (string str) => { Instance.SetLoadingScreen("LoadingSave", false); });
                    SetScenePathLabel("Project : " + scenario.project.name + "   |   Scenario : " + scenario.name +
                        ((notExportedToFactory) ? " | Scenario locally saved, currently not exported to the factory" : ""));
                });

                this.projectTableEntriesContainer.Add(element);
                this.currentProjectTableEntries.Add(element);
            }
        }

        public void LoginPopUpClosed()
        {
            if (!SketchAPI.IsConnected())
                SetProjectScenarioLoadingScreen(false);
            else
            {
                this.recuperateUnsavedLocalFilePopUp.CancelPopUp();
                SketchAPI.RetryCheckUnsavedLocalFile();
            }

            ResetSwitchToFactoryViews();

            SketchAPI.OnFactoryAuthenticationEndeed();

        }

        public void ResetSwitchToFactoryViews()
        {
            this.switchingToNewScenarioView = false;
            this.switchingToProjectView = false;
            this.switchingToScenarioView = false;
        }

        public void SetProjectScenarioLoadingScreen(bool active, string label = "")
        {
            if (active)
                this.projectScenarioLoadingScreen.Show(label);
            else
                this.projectScenarioLoadingScreen.Hide();
        }

        public bool IsProjectScenarioLoadingScreen()
        {
            return this.projectScenarioLoadingScreen.IsDisplayed();
        }

        private bool switchingToProjectView = false;
        public void SwitchToProjectView()
        {
            if (!this.switchingToScenarioView && !this.switchingToProjectView && !this.switchingToNewScenarioView)
            {
                CleanFactoryEntries();

                ResetMainMenuDisplays();

                this.currentProject = null;
                this.projectPopulatedList = null;
                this.scenarioPopulatedList = null;

                if (!SketchAPI.IsConnected())
                    return;

                this.switchingToProjectView = true;

                SetProjectScenarioLoadingScreen(true, "Fetching Project List..");

                SketchAPI.GetProjectList((List<Project> lst) =>
                {
                    SetProjectScenarioLoadingScreen(false);

                    PopulateFactoryEntries(lst);

                    this.switchingToProjectView = false;
                },
                (string str) =>
                {
                    SetProjectScenarioLoadingScreen(false);

                    SketchAPI.Log($"Error while pulling project list.\n\n<i>{str}</i>", LOG_SEVERITY.Medium, true);

                    this.switchingToProjectView = false;
                });
            }
        }

        public Project currentProject = null;
        private bool switchingToScenarioView = false;
        public void SwitchToScenarioView(Project project)
        {
            if (!this.switchingToScenarioView && !this.switchingToProjectView && !this.switchingToNewScenarioView && project != null)
            {
                this.switchingToScenarioView = true;

                CleanFactoryEntries();

                this.projectPopulatedList = null;
                this.scenarioPopulatedList = null;

                SetProjectScenarioLoadingScreen(true, "Fetching Scenario List..");

                SketchAPI.GetScenarioList(project, (List<Scenario> lst) =>
                {
                    SetProjectScenarioLoadingScreen(false);

                    this.currentProject = project;

                    SetDisplaysForScenarioView(project);

                    PopulateFactoryEntries(lst);

                    this.switchingToScenarioView = false;
                },
                (string str) =>
                {
                    SetProjectScenarioLoadingScreen(false);

                    SketchAPI.Log($"Error while pulling scenario list.\n\n<i>{str}</i>", LOG_SEVERITY.Medium, true);

                    this.switchingToScenarioView = false;
                });
            }
        }

        private bool switchingToNewScenarioView = false;
        public void SwitchToNewScenarioView()
        {
            if (!this.switchingToScenarioView && !this.switchingToProjectView && !this.switchingToNewScenarioView)
            {
                this.switchingToNewScenarioView = true;

                SketchAPI.GetAddonList((List<Addon.AddonMemory> lst) =>
                {
                    this.scenarioNameInput.SetValueWithoutNotify("");
                    this.isTryingToCreateNewScenario = false;
                    this.newScenarioError = false;
                    this.newScenarioErrorLabel.style.display = DisplayStyle.None;

                    SetDisplaysForAddonView();

                    this.newScenarioAddonView.PopulateAddonNTemplateEntries(lst);

                    this.switchingToNewScenarioView = false;
                },
                (string str) =>
                {
                    SketchAPI.Log($"Error while pulling Addon and template list.\n\n<i>{str}</i>", LOG_SEVERITY.Medium, true);

                    this.switchingToNewScenarioView = false;
                });
            }
        }

        private async void ShowTrialLicenseBanner()
        {
            IPortalAuthenticator factoryAuthenticator = FindObjectOfType<PortalAuthenticator>();
            Token token = await GetToken(factoryAuthenticator.Url);
            if (token.licenseTest != "False")
            {
                VisualElementExtensionMethods.Display(this.root.Q<VisualElement>("trial-license-banner"));
            }
            else
            {
                VisualElementExtensionMethods.Hide(this.root.Q<VisualElement>("trial-license-banner"));
            }
        }

        #endregion

        #region Toolbar Buttons

        private void BindToolbarButtons()
        {
            this.file = this.root.Q<Button>("file");
            this.settings = this.root.Q<Button>("settings");

            this.file.clicked += () =>
            {
                if (!this.isFileMenuOpened)
                {
                    SetVisible(this.fileMenu, true);
                    this.isFileMenuOpened = true;
                    this.file.AddToClassList("toolbarButtonActive");
                }
                else
                {
                    CloseFileMenu();
                }
            };

            this.settings.clicked += () =>
            {
                this.settingsPopUp.OpenPopUp();
            };
        }

        #endregion

        #region File/Contextual Menu

        private void BindFileMenu()
        {
            this.fileMenu = this.root.Q<VisualElement>("fileMenu");

            this.numberOfFileButtons = 6;
            this.heightPerFileButton = 20;

            this.scenePath = this.root.Q<Label>("projectPath");
            SetVisible(this.fileMenu, false);

            //buttons of the file menu
            this.fileOpen = this.root.Q<Button>("open");
            this.fileOpen.clickable.clicked += () =>
            {
                CloseFileMenu();

                if (PlayAPI.HasUnsavedChanges())
                {
                    this.closeProjectConfirmationPopUp.OpenPopUp(OpenFile);
                }
                else
                {
                    OpenFile();
                }
            };

            this.fileSave = this.root.Q<Button>("save");
            this.fileSave.clickable.clicked += () =>
            {
                CloseFileMenu();
                Save();
            };

            this.fileSaveAs = this.root.Q<Button>("saveAs");
            this.fileSaveAs.clickable.clicked += () =>
            {
                CloseFileMenu();
                Save(true);
            };

            this.fileSaveLocal = this.root.Q<Button>("saveLocal");
            this.fileSaveLocal.clickable.clicked += () =>
            {
                CloseFileMenu();
                SaveLocal();
            };

            this.fileExportToFactory = this.root.Q<Button>("exportToFactory");
            this.fileExportToFactory.clickable.clicked += () =>
            {
                CloseFileMenu();
                ExportToFactory();
            };

            this.fileCloseProject = this.root.Q<Button>("closeProject");
            this.fileCloseProject.clickable.clicked += () =>
            {
                CloseFileMenu();

                if (PlayAPI.HasUnsavedChanges())
                {
                    this.closeProjectConfirmationPopUp.OpenPopUp(() =>
                    {
                        SketchAPI.CloseProject();
                        CloseEditor();
                    });
                }
                else
                {
                    SketchAPI.CloseProject();
                    CloseEditor();
                }
            };

            SketchAPI.OnLoadFinished += FileMenuUpdate;
        }

        /// <summary>
        /// Closes the file menu.
        /// </summary>
        /// <param name="fileMenu"></param>
        /// <param name="file"></param>
        public void CloseFileMenu()
        {
            if (this.isFileMenuOpened)
            {
                SetVisible(this.fileMenu, false);
                this.isFileMenuOpened = false;
                this.file.RemoveFromClassList("toolbarButtonActive");
            }
        }

        private void FileMenuUpdate(ProjectType type)
        {
            if (SketchAPI.IsFactory())
            {
                SetVisible(this.fileOpen, false);
                SetVisible(this.fileSaveLocal, true);
                SetVisible(this.fileExportToFactory, true);

                this.fileMenu.style.height = (this.numberOfFileButtons - 1) * this.heightPerFileButton;
            }
            else
            {
                SetVisible(this.fileOpen, true);
                SetVisible(this.fileSaveLocal, false);
                SetVisible(this.fileExportToFactory, false);

                this.fileMenu.style.height = (this.numberOfFileButtons - 2) * this.heightPerFileButton;
            }
        }

        public string GetScenePathLabel()
        {
            return this.scenePath.text;
        }

        public void SetScenePathLabel(string path)
        {
            this.scenePath.text = path;
        }

        private void BindContextualMenu()
        {
            this.contextualMenu = new ContextualMenu(this.root.Q<VisualElement>("contextualMenu"));
        }

        #endregion

        #region ToolsBarMenu

        /// <summary>
        /// Bind select, move, translate and scale buttons. Make them able to change currentCursorMode.
        /// </summary>
        private void BindToolsButton()
        {
            this.selectBtn = this.root.Q<Button>("select");
            this.undoBtn = this.root.Q<Button>("undo");
            this.redoBtn = this.root.Q<Button>("redo");
            this.moveBtn = this.root.Q<Button>("move");

            this.countUndo = this.undoBtn.Q<Label>("countUndo");
            this.countRedo = this.redoBtn.Q<Label>("countRedo");

            this.orangeUndo = this.undoBtn.Q<VisualElement>("orangeUndo");
            this.greyedUndo = this.undoBtn.Q<VisualElement>("greyedUndo");
            this.orangeRedo = this.redoBtn.Q<VisualElement>("orangeRedo");
            this.greyedRedo = this.redoBtn.Q<VisualElement>("greyedRedo");

            Button rotateBtn = this.root.Q<Button>("rotate");
            Button scaleBtn = this.root.Q<Button>("scale");

            this.selectBtn.AddManipulator(new ToolTipManipulator(this.toolTip, ToolTipPositionningHint.Bottom, this.selectBtn.Q<VisualElement>("selectImage")));
            this.undoBtn.AddManipulator(new ToolTipManipulator(this.toolTip, ToolTipPositionningHint.Bottom));
            this.redoBtn.AddManipulator(new ToolTipManipulator(this.toolTip, ToolTipPositionningHint.Bottom));
            this.moveBtn.AddManipulator(new ToolTipManipulator(this.toolTip, ToolTipPositionningHint.Bottom, this.moveBtn.Q<VisualElement>("moveImage")));
            this.orangeUndo.AddManipulator(new ToolTipManipulator(this.toolTip, ToolTipPositionningHint.Bottom));
            this.orangeRedo.AddManipulator(new ToolTipManipulator(this.toolTip, ToolTipPositionningHint.Bottom));
            this.greyedUndo.AddManipulator(new ToolTipManipulator(this.toolTip, ToolTipPositionningHint.Bottom));
            this.greyedRedo.AddManipulator(new ToolTipManipulator(this.toolTip, ToolTipPositionningHint.Bottom));
            rotateBtn.AddManipulator(new ToolTipManipulator(this.toolTip, ToolTipPositionningHint.Bottom));
            scaleBtn.AddManipulator(new ToolTipManipulator(this.toolTip, ToolTipPositionningHint.Bottom));
            Debug.Assert(this.selectBtn != null && this.undoBtn != null && this.redoBtn != null && this.moveBtn != null && rotateBtn != null && scaleBtn != null, "Tools can't be bind");

            this.selectBtn.clickable.clicked += () =>
            {
                this.currentCursorMode = ModeCursor.Select;
                UnSelectAllTools(this.moveBtn, rotateBtn, scaleBtn);
                SelectToolsButton(this.selectBtn);
            };

            this.undoBtn.clickable.clicked += () =>
            {
                SketchAPI.Undo();
            };

            this.redoBtn.clickable.clicked += () =>
            {
                SketchAPI.Redo();
            };

            this.moveBtn.clickable.clicked += () =>
            {
                this.currentCursorMode = ModeCursor.Move;
                UnSelectAllTools(this.selectBtn, rotateBtn, scaleBtn);
                SelectToolsButton(this.moveBtn);
            };

            rotateBtn.clickable.clicked += () =>
            {
                this.currentCursorMode = ModeCursor.Rotate;
                UnSelectAllTools(this.moveBtn, this.selectBtn, scaleBtn);
                SelectToolsButton(rotateBtn);
            };

            scaleBtn.clickable.clicked += () =>
            {
                this.currentCursorMode = ModeCursor.Scale;
                UnSelectAllTools(this.moveBtn, this.selectBtn, rotateBtn);
                SelectToolsButton(scaleBtn);
            };

            SketchAPI.OnUndoRedoChanged += (bool canUndoRedo, int undoCount, int redoCount) =>
            {
                this.countUndo.text = undoCount.ToString();
                this.countRedo.text = redoCount.ToString();

                this.orangeUndo.style.display = (canUndoRedo && undoCount > 0) ? DisplayStyle.Flex : DisplayStyle.None;
                this.greyedUndo.style.display = (canUndoRedo && undoCount > 0) ? DisplayStyle.None : DisplayStyle.Flex;

                this.orangeRedo.style.display = (canUndoRedo && redoCount > 0) ? DisplayStyle.Flex : DisplayStyle.None;
                this.greyedRedo.style.display = (canUndoRedo && redoCount > 0) ? DisplayStyle.None : DisplayStyle.Flex;
            };

            VisualElement hierarchy = this.root.Q<VisualElement>("hierarchy");
            VisualElement inspector = this.root.Q<VisualElement>("inspector");

            Button openGraphWindowBtn = this.root.Q<Button>("openGraphWindowBtn");
            Debug.Assert(openGraphWindowBtn != null);

            openGraphWindowBtn.clickable.clicked += () =>
            {
                this.windowManager
                    .GetWindowSingletonOfType<IntraverseGraphWindow>()
                    .Open(hierarchy.layout.width, inspector.layout.width);
            };
            openGraphWindowBtn.AddManipulator(new ToolTipManipulator(this.toolTip, ToolTipPositionningHint.Bottom, openGraphWindowBtn.Q<VisualElement>("processImage")));
        }
        private void SelectToolsButton(VisualElement toolBtn)
        {
            toolBtn.AddToClassList("toolbarToolSelected");
        }
        private void UnSelectAllTools(params VisualElement[] toolsBtns)
        {
            foreach (VisualElement btn in toolsBtns)
                btn.RemoveFromClassList("toolbarToolSelected");
        }

        public void SetCurrentCursorMode(ModeCursor mode)
        {
            this.currentCursorMode = mode;

            UnSelectAllTools(this.selectBtn, this.moveBtn);

            switch (mode)
            {
                case ModeCursor.Select:
                    SelectToolsButton(this.selectBtn);
                    break;
                case ModeCursor.Move:
                    SelectToolsButton(this.moveBtn);
                    break;
                default:
                    break;
            }
        }

        #endregion

        #region HierarchieWindow

        private void BindHierarchie()
        {
            this.hierarchy = this.root.Q<VisualElement>("hierarchy");

            VisualElement scene = this.root.Q<VisualElement>("sceneMainItem");

            this.inspectorPanel = new InspectorPanel(this.root, this.hierarchySceneItem, scene, this.root.Q<VisualElement>("inspector"));
        }

        #endregion

        #region LoadingScreen

        private void BindLoadingScreen()
        {
            this.loadingScreen = this.root.Q<VisualElement>("mainLoadingScreen");
            this.loadingScreen.style.display = DisplayStyle.Flex;

            this.loadingScreenInfo = this.loadingScreen.Q<Label>("mainLoadingScreenInfo");
            //loadingScreenPercentage = loadingScreen.Q<VisualElement>("loadingScreenPercentage");
            this.loadingScreenCancel = this.loadingScreen.Q<Button>("mainLoadingScreenCancel");
            this.loadingScreenCancel.clicked += () =>
            {
                SketchAPI.CancelLoading();
            };

            this.logo = this.loadingScreen.Q<VisualElement>("logo");
            SetAfterFrame();

            SetLoadingScreen(null, false);

            SketchAPI.OnLoadingProgress += (info, percentage) =>
            {
                if (percentage == -1)
                    this.loadingScreenInfo.text = info;
                else
                    this.loadingScreenInfo.text = info + ((string.IsNullOrWhiteSpace(info)) ? "" : " : ") + percentage.ToString("0.#") + "%";
                //loadingScreenPercentage

                this.loadingScreenInfo.style.display = DisplayStyle.Flex;
                //loadingScreenPercentage.style.display = DisplayStyle.Flex;
            };
        }

        async void SetAfterFrame()
        {
            this.logo.style.scale = new Scale(Vector3.one);
            this.logo.Q<VisualElement>("inverted_logo").transform.rotation = Quaternion.Euler(0, 180, 0);
            this.logo.RegisterCallback<TransitionEndEvent>(Anim);
            await Task.Yield();
            this.logo.style.transitionDuration = new List<TimeValue>() { new(1, TimeUnit.Second) };
            this.logo.style.transitionTimingFunction = new List<EasingFunction>() { EasingMode.EaseInOutSine };
            this.logo.style.transitionProperty = new List<StylePropertyName>() { "scale" };
        }

        async void Anim(TransitionEndEvent _)
        {
            if (this.loadingScreen.style.display == DisplayStyle.Flex)
            {
                if (_ is null)
                {
                    await Task.Yield();
                    await Task.Yield();
                }

                this.logo.style.scale = new Scale(new Vector3(Mathf.Sign(this.logo.resolvedStyle.scale.value.x) * -1, 1, 1));
            }
        }

        #endregion

        #endregion

        #region BindingPopUp

        #region AddAssetLibrariesPopUp
        /// <summary>
        /// Manage the pop up which allows users to add a new connector.
        /// </summary>
        private void BindAssetLibrariesUI()
        {
            Button addLibrary = this.root.Q<Button>("addLibrary");
            Button addAddonLibrary = this.root.Q<Button>("addAddonLibrary");
            Button importAssetLibrary = this.root.Q<Button>("importAssetLibrary");

            this.addConnectorPopUp = new AddConnectorPopUp(this.root.Q<VisualElement>("addAssetsLibraryPopUp"));

            this.materialEditorPopUp = new MaterialEditorPopUp(this.root.Q<VisualElement>("materialEditorPopUp"));
            this.scriptableObjectEditorPopUp = new ScriptableObjectEditorPopUp(this.root.Q<VisualElement>("scriptableObjectEditorPopUp"));

            VisualElement addonPopUpRoot = this.root.Q<VisualElement>("addAddonPopUp");
            this.addAddonPopUp = new AddAddonPopUp(addonPopUpRoot);

            addLibrary.clickable.clicked += () =>
            {
                this.addConnectorPopUp.OpenPopUp();
            };

            addLibrary.AddManipulator(new ToolTipManipulator(this.toolTip, ToolTipPositionningHint.Top));

            addAddonLibrary.clickable.clicked += () =>
            {
                this.addAddonPopUp.OpenPopUp();
            };

            addAddonLibrary.AddManipulator(new ToolTipManipulator(this.toolTip, ToolTipPositionningHint.Top));

            importAssetLibrary.clickable.clicked += () =>
            {
                FileExplorer.OpenFileAsync("Import New Resource", FileExplorer.RESOURCE_FOLDER_KEY, true, paths =>
                {
                    if (paths.Length >= 1 && !string.IsNullOrEmpty(paths[0]))
                    {
                        UIManager.Instance.importAssetPanel.ImportFiles(paths.ToList());
                    }
                });
            };

            importAssetLibrary.AddManipulator(new ToolTipManipulator(this.toolTip, ToolTipPositionningHint.Top));
        }

        #endregion

        #region NewLocalWarningPopUp

        private void BindNewLocalWarningPopUp()
        {
            this.newLocalWarningPopUp = new NewLocalWarningPopUp(this.root.Q<VisualElement>("newLocalWarningPopUp"));
        }

        #endregion

        #region LoginPasswordPopUp

        private void BindLoginPasswordPopUp()
        {
            this.loginPopUp = new LoginPopUp(this.root.Q<VisualElement>("loginPasswordPopUp"));
        }

        #endregion

        #region LoginPasswordFactoryPopUp

        private void BindLoginPasswordFactoryPopUp()
        {
            this.loginFactoryPopUp = new LoginFactoryPopUp(this.root.Q<VisualElement>("loginFactoryPopUp"), new LoginFactoryAddFactoryPopUp(this.root.Q<VisualElement>("loginFactoryAddFactoryPopUp")));
        }

        #endregion

        #region ChooseScenarioNamePopUp

        private void BindChooseScenarioNamePopUp()
        {
            this.chooseScenarioNamePopUp = new ChooseScenarioNamePopUp(this.root.Q<VisualElement>("chooseScenarioNamePopUp"));
            this.AddonDownloadPopup = new AddonDownloadPopup(this.root.Q<VisualElement>("AddonDownloadPopup"));
            this.AddonDownload2Popup = new AddonDownload2Popup(this.root.Q<VisualElement>("AddonDownload2Popup"));
        }

        #endregion

        #region RecuperateUnsavedLocalFilePopUp

        private void BindRecuperateUnsavedLocalFilePopUp()
        {
            this.recuperateUnsavedLocalFilePopUp = new RecuperateUnsavedLocalFilePopUp(this.root.Q<VisualElement>("recuperateUnsavedLocalFilePopUp"));
        }

        #endregion

        #region CloseProjectConfirmationPopUp

        private void BindCloseProjectConfirmationPopUp()
        {
            this.closeProjectConfirmationPopUp = new CloseProjectConfirmationPopUp(this.root.Q<VisualElement>("closeProjectConfirmationPopUp"), this);
        }

        #endregion

        #region CloseDreamtimeConfirmationPopUp

        private void BindCloseDreamtimeConfirmationPopUp()
        {
            this.closeDreamtimeConfirmationPopUp = new CloseDreamtimeConfirmationPopUp(this.root.Q<VisualElement>("closeDreamtimeConfirmationPopUp"), this);
        }

        #endregion

        #region DeleteLocalSaveConfirmationPopUp

        private void BindDeleteLocalSaveConfirmationPopUp()
        {
            this.deleteLocalSaveConfirmationPopUp = new DeleteLocalSaveConfirmationPopUp(this.root.Q<VisualElement>("deleteLocalSaveConfirmationPopUp"));
        }

        #endregion

        #region AssetLibrariesPopUp
        /// <summary>
        /// Manages the pop which allows users to select which assets they want to import or not
        /// </summary>
        private void BindAssetsLibrariesPopup()
        {
            this.importAssetPanel = new ImportAssetPanel(this.root.Q<VisualElement>("localImportAssetsPopUp"));
        }
        #endregion

        #region ServerSettingsPopUp

        private void BindServerSettings()
        {
            this.serverSettingsPopUp = new ServerSettingsPopUp(this.root.Q<VisualElement>("settingsDTMPopUp"));

            ServerToolElement serverTool = this.root.Q<ServerToolElement>("server-tool-main");
            serverTool.Init(this.toolTip, this.serverSettingsPopUp);
        }

        #endregion

        #region DeletePopUp

        private void BindDeletePopUp()
        {
            this.deleteModifierPopUp = new DeleteModifierPopUp(this.root.Q<VisualElement>("inspectorDeleteModifierPopup"));

            this.deleteObjectPopUp = new DeleteObjectPopUp(this.root.Q<VisualElement>("inspectorDeleteObjectPopup"));
        }

        private void BindUpdateAssetsPopUp()
        {
            this.updateAssetsPopUp = new UpdateAssetsPopUp(this.root.Q<VisualElement>("updateAssetsPopUp"));
        }
        #endregion

        #region NothingToSeeHerePopUp

        private void BindNothing()
        {
            this.nothingHerePopUp = new NothingHerePopUp(this.root.Q<VisualElement>("nothingPopUp"));
        }

        #endregion

        #region SettingsPopUp

        private void BindSettingsPopUp()
        {
            this.settingsPopUp = new SettingsPopUp(this.root.Q<VisualElement>("settingsPopup"));
        }

        #endregion

        #region ConfirmationPopUp

        private void BindConfirmationPopUp()
        {
            this.confirmationPopUp = new ConfirmationPopUp(this.root.Q<VisualElement>("globalConfirmationPopUp"));
        }

        #endregion

        #region ChangelogPopUp

        private void BindChangelogPopUp()
        {
            this.changelogPopUp = new ChangelogPopUp(this.root.Q<VisualElement>("changelogPopUp"));
        }

        #endregion

        private void BindSimplePopUp()
        {
            this.simplePopUp = new SimplePopUp(this.root.Q<VisualElement>("inspectorSimplePopup"));
        }

        #endregion

        #region Logic

        #region Monobehavior callbacks

        internal void Init(IGenericLogger logger, IWindowManager windowManager, IServiceProvider serviceProvider)
        {
            this.logger = logger;
            this.windowManager = windowManager;
            this.ServiceProvider = serviceProvider;
        }

        /// <summary>
        /// Sets up SketchupAPI and DragAnDrop
        /// </summary>
        private void Start()
        {
            Quitting.instance.SubscribeFor(Quitting.SubscriptionType.Confirmation, this, (Callback)ApplicationWantsToQuit);
            Application.targetFrameRate = 60;

            BindScreen();

            // Set up SketchAPI
            SketchAPI.Init();

            //Set up AssetsManager
            this.assetsPanel = new AssetsPanel(this.root, this.windowManager, this.logger);

            //Prepare DragAndDrop
            VisualElement previewMouse = this.root.Q<VisualElement>("mousePreview");
            DragAndDropRuntime.PrepareDrag(previewMouse);

            //InitCOnnectors Available
            this.connectorsAvailable["Plm"] = new List<(string, VisualElement)>();
            this.connectorsAvailable["Assets"] = new List<(string, VisualElement)>();

            //Set up the console
            this.console = new DTMConsole(this.root.Q<VisualElement>("consolePopup"), this.root.Q<Button>("error"), this.root.Q<VisualElement>("errorWarning"), this.root.Q<Button>("errorLoop"), this);

            //Make drag preview follow the mouse
            previewMouse.schedule.Execute((e) =>
            {
                if (DragAndDropRuntime.IsReallyDragging)
                {
                    previewMouse.BringToFront();
                    previewMouse.style.top = (Screen.height - Input.mousePosition.y) * ScreenScaler.WindowScale - previewMouse.layout.height;
                    previewMouse.style.left = Input.mousePosition.x * ScreenScaler.WindowScale - previewMouse.layout.width;
                    SetVisible(previewMouse, true);
                }
                else
                {
                    SetVisible(previewMouse, false);
                }
            }).Every(1 / 30);

            //Suscribe to events
            RegisterEvents();
        }

        public async void ApplicationWantsToQuit()
        {
            if (PlayAPI.HasUnsavedChanges() && !Application.isBatchMode)
            {
                this.closeDreamtimeConfirmationPopUp.OpenPopUp();
            }
            else
            {
                await Task.Yield();

                Quitting.instance.Confirm(this, true);
            }
        }

        private void Update()
        {
            if (SketchAPI.CurrentItemsSelected.Count > 0)
                this.inspectorPanel.UpdateInspectorTransform(false);

            if (Input.GetMouseButtonDown(0) || Input.GetMouseButtonDown(1))
                CloseMenusIfOpen();

            if (Input.GetMouseButtonDown(0) || Input.GetMouseButtonUp(0))
            {
                if (IsMouseHoveringElement(this.root.Q<VisualElement>("mainTopDisplay")) || IsMouseHoveringElement(this.root.Q<VisualElement>("toolbar")) || IsMouseHoveringElement(this.root.Q<VisualElement>("toolbar2")))
                {
                    this.FocusViewport = true;
                    this.FocusAssetsLibraries = false;
                    this.FocusAssetsExplorer = false;
                }
                else if (IsMouseHoveringElement(this.root.Q<VisualElement>("assetsLibraries")))
                {
                    this.FocusViewport = false;
                    this.FocusAssetsLibraries = true;
                    this.FocusAssetsExplorer = false;
                }
                else if (IsMouseHoveringElement(this.root.Q<VisualElement>("assetsTab")))
                {
                    this.FocusViewport = false;
                    this.FocusAssetsLibraries = false;
                    this.FocusAssetsExplorer = true;
                }
                else
                {
                    this.FocusViewport = false;
                    this.FocusAssetsLibraries = false;
                    this.FocusAssetsExplorer = false;
                }
            }

            this.inspectorPanel.AutoScrollHierarchy();
            this.assetsPanel.AutoScrollAssetLibrairies();

            if (this.console.needRefresh && this.corroutineLaunched == false)
            {
                this.corroutineLaunched = true;
                StartCoroutine(DtmConsoleUpdate());
            }
        }

        private bool corroutineLaunched = false;
        private IEnumerator DtmConsoleUpdate()
        {
            yield return new WaitForEndOfFrame();

            this.lateCallBack.Invoke();
            this.corroutineLaunched = false;
            yield return null;
        }

        private void RegisterEvents()
        {
            DragAndDropRuntime.OnDragSuccessEvent += ProcessDragAndDrop;

            // Gizmo mode btn
            SketchAPI.OnItemAddedToSelection += () =>
            {
                if (SketchAPI.CurrentItemsSelected.Count == 1)
                {
                    this.gizmoModeBtn.style.color = new StyleColor(Color.white);
                }
                else
                {
                    GizmoManager.Instance.mode = GizmoMode.Global;
                    this.gizmoModeBtn.text = "Global";
                    this.gizmoModeBtn.style.color = new StyleColor(new Color(.7f, .7f, .7f, 1));
                }

                this.focusBtn.RemoveFromClassList("previewHeaderSelectedBtn");
            };
            SketchAPI.OnItemRemovedFromSelection += () =>
            {
                if (SketchAPI.CurrentItemsSelected.Count == 1)
                {
                    this.gizmoModeBtn.style.color = new StyleColor(Color.white);
                }
                else if (SketchAPI.CurrentItemsSelected.Count != 0)
                {
                    GizmoManager.Instance.mode = GizmoMode.Global;
                    this.gizmoModeBtn.text = "Global";
                    this.gizmoModeBtn.style.color = new StyleColor(new Color(.7f, .7f, .7f, 1));
                }

                this.focusBtn.RemoveFromClassList("previewHeaderSelectedBtn");
            };

            SketchAPI.OnReset += () =>
            {
                ResetProject();
            };

            SketchAPI.OnInformationLoadingFailed += (label, message) => { if (!this.errorPopUp.IsDisplayed()) this.errorPopUp.Open(label, message); };

            SketchAPI.OnLoadStarted += () => SetLoadingScreen("LoadingSave", true);
            SketchAPI.OnLoadFinished += (ProjectType type) => SetLoadingScreen("LoadingSave", false);
            SketchAPI.OnLoadFinished += DisplayEditorLayout;

            new SketcherSave(this.windowManager);
        }

        /// <summary>
        /// Depending on project type, displays the correct editor UI.
        /// </summary>
        /// <param name="type"></param>
        private void DisplayEditorLayout(ProjectType type)
        {
            SetVisible(this.mainMenu, false);
            SetVisible(this.editor, true);
            this.IsEditorOpen = true;

            this.extensionToSave = SketchAPI.GetExtension(type).Replace(".", "");

            if (type == ProjectType.VR)
            {
                VisualElement mainDisplay = this.root.Q<VisualElement>("mainDisplay");

                mainDisplay.Add(this.assetsTopBorder);
                mainDisplay.Add(AssetsPanel.Instance.Root);
            }
        }

        #endregion

        #region PopUp

        /// <summary>
        /// Open a simple pop up with a text and multiple buttons
        /// </summary>
        /// <param name="pMessage"></param>l
        public void OpenSimplePopUp(string pMessage, params (string label, Action onClicked)[] pButtons)
        {
            this.simplePopUp.Open(pMessage);

            this.simplePopUp.Buttons.Clear();
            foreach ((string label, Action onClicked) in pButtons)
            {
                var button = new Button(onClicked);
                button.text = label;
                button.AddToClassList("popUpButton");
                this.simplePopUp.Buttons.Add(button);
            }
        }

        public void CloseSimplePopUp()
        {
            this.simplePopUp.ClosePopUp();
        }

        public void OpenMaterialEditorPopUp(MaterialAssetItem material)
        {
            (MaterialAsset.MaterialAsset, MaterialAssetInspector) inspector = SketchAPI.MaterialInspectorFor(material);
            if (inspector.Item2 != null)
            {
                this.materialEditorPopUp.OpenPopUp();
                this.materialEditorPopUp.SetPopUp(inspector.Item2, inspector.Item1);
            }
        }

        public void OpenScriptableObjectEditorPopUp(ScriptableObjectAssetItem scriptableObject)
        {
            (ScriptableObjectAsset.ScriptableObjectAsset, ScriptableObjectAssetInspector) inspector = SketchAPI.ScriptableObjectInspectorFor(scriptableObject);
            if (inspector.Item2 != null)
            {
                this.scriptableObjectEditorPopUp.OpenPopUp();
                this.scriptableObjectEditorPopUp.SetPopUp(inspector.Item2, inspector.Item1);
            }
        }

        /// <summary>
        /// If menus are opened and a cliked performed not on top of them, hide them.
        /// </summary>
        private void CloseMenusIfOpen()
        {
            if (this.isFileMenuOpened)
            {
                if (!IsMouseHoveringElement(this.fileMenu))
                {
                    CloseFileMenu();
                }
            }

            if (this.contextualMenu.isMenuOpened && !this.contextualMenu.wasOpenedThisFrame)
            {
                if (!IsMouseHoveringElement(this.contextualMenu.menu.ElementAt(0)))
                {
                    this.contextualMenu.CloseMenu();
                }
            }

            if (this.isAccountFactoryMenuOpened)
            {
                if (!IsMouseHoveringElement(this.accountFactoryMenu))
                {
                    CloseAccountFactoryMenu();
                }
            }
        }

        public void OpenLoginPopUp(System.Action<string, string> onConnect)
        {
            this.loginPopUp.OpenPopUp(onConnect);
        }

        #endregion

        #region Debug Methods

        private void DisplayHierarchy(AssetGraphPanel panel, int level)
        {
            string decalage = "";

            for (int i = 0; i < level; i++)
            {
                decalage += "*";
            }

            Debug.Log(decalage + " " + panel.GetName() + " " + panel.Components.Count);

            level++;

            foreach (AssetGraphPanel child in panel.GetChildren())
            {
                DisplayHierarchy(child, level);
            }
        }

        private void DisplayVisibleHierarchy(AssetGraphPanel panel, int level)
        {
            string decalage = "";
            for (int i = 0; i < level; i++)
            {
                decalage += "*";
            }

            Debug.Log(decalage + " " + panel.GetName() + " " + panel.Components.Count);
            level++;
            if (panel.isFoldoutOpen)
            {
                foreach (AssetGraphPanel child in panel.GetChildren())
                {
                    DisplayVisibleHierarchy(child, level);
                }
            }
        }

        #endregion

        #region File

        /// <summary>
        /// Opens a folder browser to choose the scene the user wants to open.
        /// </summary>
        public void OpenFile()
        {
            FileExplorer.OpenSaveFileAsync("Open File", paths =>
            {
                if (paths.Length == 1)
                {
                    if (!string.IsNullOrEmpty(paths[0]))
                    {
                        PlayAPI.CloseProject();
                        PlayAPI.Load(paths[0]);
                        SetScenePathLabel(paths[0]);
                        this.isSceneSaved = true;
                    }
                }
            });
        }

        /// <summary>
        /// If the scene has been already saved, asks the SketchAPI to save the new modifications. If not,
        /// open a browser to allow the users to choose where they want to save their scene. 
        /// </summary>
        /// <param name="saveAs"></param>
        public void Save(bool saveAs = false, Action<string> onSuccess = null, Action<string> onError = null)
        {
            if (!this.IsEditorOpen)
                return;

            if (SketchAPI.IsFactory())
            {
                if (saveAs)
                {
                    this.chooseScenarioNamePopUp.OpenForSaveAsNewScenario(null, null);
                }
                else
                {
                    SetLoadingScreen("Save", true);
                    SketchAPI.SaveScenario(() =>
                    {
                        SetLoadingScreen("Save", false);
                        if (!GetScenePathLabel().Contains("Scenario locally saved, currently not exported to the factory"))
                            SetScenePathLabel(GetScenePathLabel() + " | Scenario locally saved, currently not exported to the factory");
                    },
                    (string str) =>
                    {
                        SetLoadingScreen("Save", false);
                    });
                }
            }
            else
            {
                if (saveAs)
                    this.isSceneSaved = false;

                if (!this.isSceneSaved)
                {
                    FileExplorer.SaveFileAsync("Save File", FileExplorer.SAVE_FOLDER_KEY, this.extensionToSave, (string path) =>
                    {
                        if (!string.IsNullOrEmpty(path))
                        {
                            SetLoadingScreen("SaveAs", true);

                            SketchAPI.SaveAs(path, (savePath) =>
                            {
                                SetLoadingScreen("SaveAs", false);

                                SetScenePathLabel(savePath);
                                this.isSceneSaved = true;

                                onSuccess?.Invoke(savePath);
                            },
                            (string error) =>
                            {
                                SetLoadingScreen("SaveAs", false);
                                onError?.Invoke(error);
                            });
                        }
                    });
                }
                else
                {
                    SetLoadingScreen("Save", true);

                    SketchAPI.Save((path) =>
                    {
                        SetLoadingScreen("Save", false);

                        onSuccess?.Invoke(path);
                    }, (string error) =>
                    {
                        SetLoadingScreen("Save", false);
                        onError?.Invoke(error);
                    });
                }
            }
        }

        public void ExportToFactory()
        {
            if (!this.IsEditorOpen)
                return;

            if (SketchAPI.IsFactory())
            {
                SetLoadingScreen("ExportToFactory", true);

                SketchAPI.ExportToFactory(() =>
                {
                    SetLoadingScreen("ExportToFactory", false);

                    if (GetScenePathLabel().Contains("Scenario locally saved, currently not exported to the factory"))
                        SetScenePathLabel(GetScenePathLabel()[..GetScenePathLabel().IndexOf(" | Scenario locally saved, currently not exported to the factory")]);
                },
                (string str) =>
                {
                    SetLoadingScreen("ExportToFactory", false);
                });
            }
        }

        public void SaveLocal()
        {
            FileExplorer.SaveFileAsync("Save File Locally", FileExplorer.SAVE_FOLDER_KEY, this.extensionToSave, (string path) =>
            {
                if (!string.IsNullOrEmpty(path))
                {
                    SetLoadingScreen("SaveLocal", true);

                    SketchAPI.SaveAs(path, (savePath) => SetLoadingScreen("SaveLocal", false),
                        (string error) => SetLoadingScreen("SaveLocal", false));
                }
            });
        }

        /// <summary>
        /// Closes the editor to returns to the main menu.
        /// </summary>
        public void CloseEditor()
        {
            if (!this.IsEditorOpen)
                return;

            SketchAPI.UnSelectAllAssetsExplorerItems();

            SetVisible(this.mainMenu, true);
            SetVisible(this.editor, false);
            this.IsEditorOpen = false;
            CloseFileMenu();
            this.isSceneSaved = false;

            ResetMainMenuDisplays();
            CleanFactoryEntries();
            SwitchToProjectView();
        }

        public void ResetProject()
        {
            PopUpManager.Instance.CloseAllPopUps();

            this.addConnectorPopUp.canAddConnector = true;
        }

        #endregion

        #region DragAndDrop

        private void ProcessDragAndDrop(VisualElement dropZone, object objectDragged, DragType type)
        {
            switch (type)
            {
                case DragType.LoadModelInViewPort:
                    InitModelLoading(dropZone, objectDragged, type);
                    break;
                case DragType.LoadModelInHierarchy:
                    InitModelLoading(dropZone, objectDragged, type);
                    break;
                case DragType.HierarchyReorganization:
                    this.inspectorPanel.OnReorganiseHierarchyDragAndDropPerformed(dropZone, objectDragged);
                    break;
                case DragType.AddComponent:
                    this.inspectorPanel.AddComponent(dropZone, objectDragged);
                    break;
                case DragType.AddComponentInInspector:
                    this.inspectorPanel.AddComponent(objectDragged);
                    break;
                case DragType.AddThing:
                    this.inspectorPanel.AddThing(dropZone, objectDragged);
                    break;
                case DragType.AssetsLibraryReorganization:
                    this.assetsPanel.OnReorganiseDrapAndDropPerformed(objectDragged, dropZone);
                    break;
                case DragType.AddGraph:
                    this.inspectorPanel.AddGraph(dropZone, objectDragged);
                    break;
                default:
                    break;
            }
        }

        /// <summary>
        /// /// Called when a dragAndDrop to load an asset is successfully performed. Load an asset in the viewport.
        /// If the element is dragged in the hierarchy, it will spawn at (0, 0, 0) otherwise, it will
        /// depend on the mouse position.
        /// </summary>
        /// <param name="dropZone"></param>
        /// <param name="eltDragged"></param>
        /// <param name="type"></param>
        private void InitModelLoading(VisualElement dropZone, object eltDragged, DragType type)
        {
            // First determine the spawnPosition
            Vector3 spawnPosition = Vector3.zero;

            AssetGraphPanel potantielParent = null;

            if (type == DragType.LoadModelInViewPort) // It means users dropped the element in the viewport
            {
                Ray ray = this.cam.ScreenPointToRay(Input.mousePosition);

                if (Physics.Raycast(ray, out RaycastHit hit))
                {
                    spawnPosition = hit.point;
                }
                else
                {
                    var plane = new Plane(Vector3.up, Vector3.zero);
                    if (plane.Raycast(ray, out float enter))
                    {
                        //Get the point that is clicked
                        Vector3 hitPoint = ray.GetPoint(enter);

                        //Move your cube GameObject to the point where you clicked
                        spawnPosition = hitPoint;
                    }
                }
            }
            else //It means users dropped the element in the hierarchy
            {
                if (dropZone.userData != null)
                {
                    var panelParent = (dropZone.userData as AssetGraphPanel);
                    if (this.inspectorPanel.currentAssetsDisplayed.Contains(panelParent))
                        potantielParent = (dropZone.userData as AssetGraphPanel);
                }
            }

            if (potantielParent != null && potantielParent != SceneGraphPanel.Instance)
            {
                potantielParent.CloseFoldout();
            }

            int childPosition = -1;
            if (dropZone.name == "reorganizationBorder" && potantielParent != null && potantielParent.GetParent() != null)
            {
                childPosition = potantielParent.GetPositionInParentList() + 1;
                potantielParent = potantielParent.GetParent();
            }

            SketchAPI.UnSelectAll();

            LoadModel(eltDragged, spawnPosition, potantielParent, childPosition);

            foreach (AbstractAssetItem otherAsset in SketchAPI.AssetsExplorerItemsSelected.Where(asset => (asset != eltDragged && asset is not AssetsLibraryItem)))
            {
                LoadModel(otherAsset, spawnPosition, potantielParent, childPosition);
            }
        }

        /// <summary>
        /// Asks the SketchAPI to load a model.
        /// 
        /// Precondition :
        ///     - asset must a ProductModelItem, AssetItem, ResourceTwinAssetItem
        /// </summary>
        /// <param name="asset"></param>
        /// <param name="spawnPosition"></param>
        /// <param name="parent"></param>
        /// <param name="childPosition"></param>
        private void LoadModel(object asset, Vector3 spawnPosition, AssetGraphPanel parent, int childPosition)
        {
            if (asset is ProductItem productInfo)
            {
                SketchAPI.LoadProduct(productInfo.GetInformation(), spawnPosition, parent, childPosition);
            }
            else if (asset is AssetItem assetInfo)
            {
                SketchAPI.LoadAsset(assetInfo.GetInformation(), spawnPosition, parent, childPosition);
            }
            else if (asset is ResourceProductItem resourceProdutInfo)
            {
                SketchAPI.LoadResource(resourceProdutInfo.GetInformation(), null, spawnPosition, parent, childPosition);
            }
            else if (asset is ResourceTwinAssetItem resourceInfo)
            {
                SketchAPI.LoadResource(resourceInfo.GetInformation(), null, spawnPosition, parent, childPosition);
            }
            else
            {
                if (asset is AbstractAssetItem assetItem)
                    SketchAPI.Log(assetItem.AssetName + " can not be loaded in the viewport", LOG_SEVERITY.Medium);
                else
                    throw new System.ArgumentException("A " + asset.GetType() + " object should never be used for this kind of drag and drop");
            }
        }

        #endregion

        #region Loading Screen

        private readonly HashSet<string> loadingScreenFrom = new();

        /// <summary>
        /// Enable/Disable the loading screen.
        /// Setting DisplayStyle.Flex or None does not work. (issue with click events).
        /// </summary>
        /// <param name="val"></param>
        public void SetLoadingScreen(string from, bool val, bool canCancel = false)
        {
            if (from != null)
            {
                if (val)
                {
                    if (this.loadingScreenFrom.Contains(from))
                        return;

                    this.loadingScreenFrom.Add(from);
                }
                else
                {
                    if (!this.loadingScreenFrom.Contains(from))
                        return;

                    this.loadingScreenFrom.Remove(from);
                }
            }

            if (this.loadingScreenFrom.Count == 0)
            {
                this.loadingScreen.style.display = DisplayStyle.None;

                this.loadingScreenCancel.style.display = DisplayStyle.None;

                this.CanCancelLoading = false;
            }
            else if (this.loadingScreenFrom.Count == 1)
            {
                this.loadingScreen.style.display = DisplayStyle.Flex;
                this.loadingScreen.BringToFront();

                this.loadingScreenCancel.style.display = (canCancel) ? DisplayStyle.Flex : DisplayStyle.None;

                this.CanCancelLoading = canCancel;
                Anim(null);
            }
            else
            {
                this.loadingScreenCancel.style.display = (canCancel) ? DisplayStyle.Flex : DisplayStyle.None;

                this.CanCancelLoading = canCancel;
            }

            this.loadingScreenInfo.style.display = DisplayStyle.None;
            //loadingScreenPercentage.style.display = DisplayStyle.None;
        }

        public void CancelLoadingScreen()
        {
            this.loadingScreenFrom.Clear();

            SetLoadingScreen(null, false);
        }

        /// <summary>
        /// Check if the loading screen is displayed.
        /// </summary>
        /// <returns></returns>
        public bool IsLoadingScreenDisplayed()
        {
            return this.loadingScreen.style.display == DisplayStyle.Flex;
        }

        #endregion

        #region Remove Component/Object

        /// <summary>
        /// Opens the pop up to delete a component. Store information to be able to delete this component in the future.
        /// </summary>
        /// <param name="component"></param>
        public void OpenDeleteComponentPopUp(AbstractComponent component, string componentName)
        {
            this.deleteModifierPopUp.OpenPopUp(component, componentName);
        }

        /// <summary>
        /// If objects are selected, opens a pop up to delete them.
        /// </summary>
        public void OpenDeleteObjectsPopUp()
        {
            this.deleteObjectPopUp.OpenPopUp();
        }

        /// <summary>
        /// If objects are selected, opens a pop up to update them.
        /// </summary>
        public void OpenUpdateObjectsPopUp(IEnumerable<AbstractAssetItem> pItems)
        {
            this.updateAssetsPopUp.Open(pItems);
        }

        #endregion

        #endregion

        #region Window 

        /// <summary>
        /// If the scene editor (viewport, hierarchy and inspector) is not open, opens it.
        /// </summary>
        /// <param name="onlyInEditingMode">If true, won't work when UMI3D server is started.</param>        
        public void DisplaySceneEditor(bool onlyInEditingMode = true)
        {
            if (onlyInEditingMode && SketchAPI.isUMI3DServerLaunched)
            {
                return;
            }

            if (!this.IsSceneEditorDisplayed && SketchAPI.currentProjectType == ProjectType.VR)
            {
                this.windowManager.GetWindowSingletonOfType<IntraverseGraphWindow>().Close();
            }
        }

        #endregion

        #endregion
    }

    public enum ModeCursor
    {
        Select,
        Move,
        Rotate,
        Scale,
    }
}