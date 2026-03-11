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
using DigitalTwinMaker.Viewport;
using DigitalTwinMaker.UI.Manipulators;
using DigitalTwinMaker.UI.ToolTips;
using dtm.process.view;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Collections;
using UnityEngine;
using UnityEngine.UIElements;

using UnityEngine.Events;
using System.Threading.Tasks;

using static Dreamtime.Security.TokenManager;
using Intraverse;

using Intraverse.GraphEditor.Implementation.View;
using Intraverse.UI;
using inetum.unityUtils;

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
            get => focusViewport;
            set
            {
                if (!IsPopUpOrMenuOpen)
                    focusViewport = value;
            }
        }

        private bool focusAssetsLibraries = true;
        public bool FocusAssetsLibraries
        {
            get => focusAssetsLibraries;
            set
            {
                if (!IsPopUpOrMenuOpen)
                    focusAssetsLibraries = value;
            }
        }

        private bool focusAssetsExplorer = true;
        public bool FocusAssetsExplorer
        {
            get => focusAssetsExplorer;
            set
            {
                if (!IsPopUpOrMenuOpen)
                    focusAssetsExplorer = value;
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
        public bool IsAccountFactoryMenuOpened => isAccountFactoryMenuOpened;

        public Button returnScenarioButton;
        public Button returnAddonButton;
        public Button refreshProjectButton;
        public Button refreshScenariosButton;
        public Button refreshAddonsButton;
        public Label projectTableLabel;
        public VisualElement projectTableEntries;
        public VisualElement projectTableEntriesHeader;
        public VisualElement projectTableEntriesContainer;
        public List<VisualElement> currentProjectTableEntries = new List<VisualElement>();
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

        public LoadingPanel projectScenarioLoadingScreen;


        //Addon
        private AddonView newScenarioAddonView;

        private bool isTryingToCreateNewScenario = false;
        private bool newScenarioError = false;

        public VisualElement addonContent;

        // Create New Scenario
        public VisualElement scenarioNameContainer;
        public VisualElement scenarioTemplateContainer;
        public VisualElement scenarioProjectTypeContainer;
        public VisualElement scenarioAddonsContainer;

        public TextField scenarioNameInput;
        public ProjectTypeInput projectTypeInput;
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
        private readonly List<Button> viewButtons = new List<Button>();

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

        #endregion

        #region LogicFields

        /// <summary>
        /// Returns Sketcher Version
        /// </summary>
        public string SketcherVersion
        {
            get
            {
                string res = string.Empty;
                try
                {
                    res = document.rootVisualElement.Q<Label>("version-number")?.text;
                }
                catch
                {
                    res = "Unknown";
                }

                return res;
            }
        }

        [HideInInspector]
        public ModeCursor currentCursorMode = ModeCursor.Select;

        public bool IsEditorOpen { get; private set; } = false;

        private bool isSceneEditorDisplayed = true;
        /// <summary>
        /// Returns true if the Sketcher scene (viewport, hierarchie, explorer and inspector) is displayed.
        /// </summary>
        public bool IsSceneEditorDisplayed
        {
            get => IsEditorOpen && isSceneEditorDisplayed;
            set => isSceneEditorDisplayed = value;
        }

        private bool isSceneSaved = false;

        public List<VisualElement> inputBeingModified = new List<VisualElement>();

        //File menu
        private bool isFileMenuOpened = false;

        //Contextual menu
        private ContextualMenu contextualMenu;
        private readonly Dictionary<string, List<(string, VisualElement)>> connectorsAvailable = new Dictionary<string, List<(string, VisualElement)>>();

        public bool IsMenuOpen => (isFileMenuOpened || contextualMenu.isMenuOpened);

        public bool IsPopUpOrMenuOpen => PopUpManager.Instance.IsPopUpOpen | IsMenuOpen;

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
        private DeleteObjectPopUp deleteObjectPopUp;
        public ErrorPopUp errorPopUp;
        private DTMConsole console;
        public ToolboxesMakerPopUp toolboxesMakerPopUp;
        public OperationMakerPopUp operationMakerPopUp;
        public NothingHerePopUp nothingHerePopUp;
        public SettingsPopUp settingsPopUp;
        public ConfirmationPopUp confirmationPopUp;
        public SelectProjectTypePopUp selectProjectTypePopUp;
        public ChangelogPopUp changelogPopUp;
        public ExportSCORMPackagePopUp exportSCORMPackagePopUp;
        public UnityEvent LateCallBack;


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
            root = document.rootVisualElement;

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

            new ScreenLocker(root.Q<VisualElement>("screenLocker"));

            BindChooseScenarioNamePopUp();

            BindRecuperateUnsavedLocalFilePopUp();

            BindCloseProjectConfirmationPopUp();

            BindCloseDreamtimeConfirmationPopUp();

            BindDeleteLocalSaveConfirmationPopUp();

            BindAssetsLibrariesPopup();

            BindHierarchie();

            BindServerSettings();

            BindDeletePopUp();

            BindLoadingScreen();

            BindNothing();

            BindSettingsPopUp();

            BindConfirmationPopUp();

            BindSelectProjectTypePopUp();


            exportSCORMPackagePopUp = new ExportSCORMPackagePopUp(root.Q<VisualElement>("scormExportPopUp"));

            errorPopUp = new ErrorPopUp(root.Q<VisualElement>("errorPopUp"));

            toolboxesMakerPopUp = new ToolboxesMakerPopUp(root.Q<VisualElement>("toolboxes-maker-popup"));

            operationMakerPopUp = new OperationMakerPopUp(root.Q<VisualElement>("operation-maker-popup"));
        }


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
                if (PopUpManager.Instance.IsPopUpOpen || IsMenuOpen)
                    return false;
                else
                    return isMouseHoveringViewport;
            }
            private set => isMouseHoveringViewport = value;
        }

        /// <summary>
        /// Returns true if the mouse is hovering the viewport. This seconde method is created to be used when a drag and drop is performed.
        /// </summary>
        public bool IsMouseHoveringViewportDragAndDrop()
        {
            return (IsMouseHoveringElement(viewport));
        }

        public bool IsMouseHoveringHierarchyOrViewport()
        {
            if (PopUpManager.Instance.IsPopUpOpen || IsMenuOpen)
                return false;
            else
                return (IsMouseHoveringElement(viewport) || IsMouseHoveringElement(hierarchy));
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
            assetsTopBorder = root.Q<VisualElement>("assetsTopBorder");
            assetsTopBorder.AddManipulator(new ResizableManipulator(root.Q<VisualElement>("assets"), ResizeDirection.Vertical, false, root.Q<VisualElement>("preview")));

            VisualElement hierarchyRightBorder = root.Q<VisualElement>("hierarchyRightBorder");
            hierarchyRightBorder.AddManipulator(
                new ResizableManipulator(root.Q<VisualElement>("hierarchy"), ResizeDirection.Horizontal, false,
                root.Q<VisualElement>("preview")));

            VisualElement inspectorLeftBorder = root.Q<VisualElement>("inspectorLeftBorder");
            inspectorLeftBorder.AddManipulator(
                new ResizableManipulator(root.Q<VisualElement>("inspector"), ResizeDirection.Horizontal, true,
                root.Q<VisualElement>("preview")));

            VisualElement assetsLibrariesRightBorder = root.Q<VisualElement>("assetsLibrariesRightBorder");
            assetsLibrariesRightBorder.AddManipulator(
                 new ResizableManipulator(root.Q<VisualElement>("assetsLibraries"), ResizeDirection.Horizontal, false,
                root.Q<VisualElement>("assetsTab")));

            /*VisualElement rightAssetsResizeArea = root.Q<VisualElement>("rightAssetsResizeArea");
            rightAssetsResizeArea.AddManipulator(
                new ResizableManipulator(root.Q<VisualElement>("rightAssetsContainer"), ResizeDirection.Horizontal, false, true));*/
        }

        #endregion

        #region PreviewViewport

        private void BindPreviewViewport()
        {
            //To be able to check if the mouse's hovering the viewport.
            viewport = root.Q<VisualElement>("previewViewport");
            viewport.AddManipulator(new DropManipulator(DragType.LoadModelInViewPort) { onlyAvailableInVRProject = true });
            viewport.RegisterCallback<MouseEnterEvent>(e => isMouseHoveringViewport = true);
            viewport.RegisterCallback<MouseLeaveEvent>(e => isMouseHoveringViewport = false);

            //Binds the focus button
            focusBtn = root.Q<Button>("focus");
            focusBtn.style.color = new StyleColor(new Color(.7f, .7f, .7f, 1));
            focusBtn.clickable.clicked += () =>
            {
                CameraMovement.Instance.WantToFocus();
            };
            CameraMovement.Instance.focusButton = focusBtn;


            //Binds the button to set the gizmo mode
            gizmoModeBtn = root.Q<Button>("gizmoMode");
            gizmoModeBtn.style.color = new StyleColor(new Color(.7f, .7f, .7f, 1));
            gizmoModeBtn.text = GizmoManager.Instance.ModeToString();
            gizmoModeBtn.clickable.clicked += () =>
            {
                if (GizmoManager.Instance.mode == GizmoMode.Global && SketchAPI.CurrentItemsSelected.Count == 1)
                    GizmoManager.Instance.mode = GizmoMode.Local;
                else if (GizmoManager.Instance.mode == GizmoMode.Local)
                    GizmoManager.Instance.mode = GizmoMode.Global;

                gizmoModeBtn.text = GizmoManager.Instance.ModeToString(); 
            };

            gizmoCenterModeBtn = root.Q<Button>("gizmoCenter");
            gizmoCenterModeBtn.text = GizmoManager.Instance.CenterModeToString();
            gizmoCenterModeBtn.clickable.clicked += () =>
            {
                if (GizmoManager.Instance.centerMode == GizmoCenterMode.Center)
                    GizmoManager.Instance.centerMode = GizmoCenterMode.Pivot;
                else if (GizmoManager.Instance.centerMode == GizmoCenterMode.Pivot)
                    GizmoManager.Instance.centerMode = GizmoCenterMode.Center;

                gizmoCenterModeBtn.text = GizmoManager.Instance.CenterModeToString();
            };

            //Binds the view buttons
            Button leftView = root.Q<Button>("left");
            viewButtons.Add(leftView);
            leftView.clickable.clicked += () => OnViewButtonClick(CameraView.Left, leftView);
            Button rightView = root.Q<Button>("right");
            viewButtons.Add(rightView);
            rightView.clickable.clicked += () => OnViewButtonClick(CameraView.Right, rightView);
            Button topView = root.Q<Button>("top");
            viewButtons.Add(topView);
            topView.clickable.clicked += () => OnViewButtonClick(CameraView.Top, topView);
            Button bottomView = root.Q<Button>("bottom");
            viewButtons.Add(bottomView);
            bottomView.clickable.clicked += () => OnViewButtonClick(CameraView.Bottom, bottomView);
            Button frontView = root.Q<Button>("front");
            viewButtons.Add(frontView);
            frontView.clickable.clicked += () => OnViewButtonClick(CameraView.Front, frontView);
            Button rearView = root.Q<Button>("rear");
            viewButtons.Add(rearView);
            rearView.clickable.clicked += () => OnViewButtonClick(CameraView.Back, rearView);

            //Binds the grid button

            gridBtn = root.Q<Button>("gridMode");

            gridBtn.AddManipulator(new ToolTipManipulator(toolTip, ToolTipPositionningHint.Bottom));

            gridBtn.clicked += () =>
            {
                gridShown = !gridShown;

                grid.gameObject.SetActive(gridShown);

                if (gridShown)
                    gridBtn.AddToClassList("viewButtonSelected");
                else
                    gridBtn.RemoveFromClassList("viewButtonSelected");
            };

            SketchAPI.OnReset += () =>
            {
                if (!gridShown)
                {
                    gridShown = true;

                    grid.gameObject.SetActive(true);

                    gridBtn.AddToClassList("viewButtonSelected");
                }
            };

            gridShown = true;
            gridBtn.AddToClassList("viewButtonSelected");
        }

        private void OnViewButtonClick(CameraView view, Button button)
        {
            UnSelectAllViewButtons();

            button.AddToClassList("viewButtonSelected");

            CameraMovement.Instance.WandToAligneToView(view);
        }

        public void UnSelectAllViewButtons()
        {
            foreach (Button btn in viewButtons)
            {
                btn.RemoveFromClassList("viewButtonSelected");
            }
        }

        public bool IsGridShown()
        {
            return gridShown;
        }

        #endregion

        #region MainMenu

        /// <summary>
        /// Bind the UI of the menu before entering the editor.
        /// </summary>
        private void BindMainMenu()
        {
            // main windows
            homeButton = root.Q<Button>("home-btn");
            newButton = root.Q<Button>("new-btn");
            openButton = root.Q<Button>("open-btn");
            newScenarioButton = root.Q<Button>("new-scenario-btn");
            importScenarioButton = root.Q<Button>("import-scenario-btn");
            mainMenu = root.Q<VisualElement>("main-menuContainer");
            editor = root.Q<VisualElement>("editorContainer");

            versionButton = root.Q<Button>("version");
            versionIcon = root.Q<VisualElement>("version-icon");

            // Acount Factory
            accountFactory = root.Q<VisualElement>("accountFactory");
            accountFactoryPicture = root.Q<VisualElement>("accountFactoryPicture");
            accountFactoryInitials = root.Q<Label>("accountFactoryInitials");
            accountFactoryUsername = root.Q<Label>("accountFactoryUsername");
            accountFactoryEmail = root.Q<Label>("accountFactoryEmail");

            accountFactoryMenu = root.Q<VisualElement>("accountFactoryMenu");
            accountFactoryDisconnect = root.Q<Button>("accountFactoryDisconnect");

            // Factory related
            projectTable = root.Q<VisualElement>("project-table");

            returnScenarioButton = root.Q<Button>("return-scenario-btn");
            returnAddonButton = root.Q<Button>("return-addon-btn");
            refreshProjectButton = root.Q<Button>("refresh-project-btn");
            refreshScenariosButton = root.Q<Button>("refresh-scenario-btn");
            refreshAddonsButton = root.Q<Button>("refresh-addon-btn");
            projectTableLabel = root.Q<Label>("project-label");
            projectTableEntries = root.Q<VisualElement>("table-entries");
            projectTableEntriesHeader = root.Q<VisualElement>("table-description");
            projectTableEntriesContainer = root.Q<VisualElement>("table-entries-container");

            projectTableHeaderDate1 = root.Q<Label>("table-header-date1");
            projectTableHeaderDate2 = root.Q<Label>("table-header-date2");

            projectTableHeaderNameContainer = root.Q<VisualElement>("table-header-name-container");
            projectTableHeaderDate1Container = root.Q<VisualElement>("table-header-date1-container");
            projectTableHeaderDate2Container = root.Q<VisualElement>("table-header-date2-container");

            projectTableHeaderNameAscend = root.Q<VisualElement>("table-header-name-ascend");
            projectTableHeaderNameDescend = root.Q<VisualElement>("table-header-name-descend");
            projectTableHeaderDate1Ascend = root.Q<VisualElement>("table-header-date1-ascend");
            projectTableHeaderDate1Descend = root.Q<VisualElement>("table-header-date1-descend");
            projectTableHeaderDate2Ascend = root.Q<VisualElement>("table-header-date2-ascend");
            projectTableHeaderDate2Descend = root.Q<VisualElement>("table-header-date2-descend");

            projectNameOrder = PlayerPrefs.GetInt("projectNameOrder", 1);
            projectDate1Order = PlayerPrefs.GetInt("projectDate1Order", 0);
            scenarioNameOrder = PlayerPrefs.GetInt("scenarioNameOrder", 1);
            scenarioDate1Order = PlayerPrefs.GetInt("scenarioDate1Order", 0);
            scenarioDate2Order = PlayerPrefs.GetInt("scenarioDate2Order", 0);

            addonContent = root.Q<VisualElement>("new-scenario-content");

            scenarioNameContainer = root.Q<VisualElement>("scenarioNameContainer");
            scenarioTemplateContainer = root.Q<VisualElement>("scenarioTemplateContainer");
            scenarioProjectTypeContainer = root.Q<VisualElement>("scenarioProjectTypeContainer");
            scenarioAddonsContainer = root.Q<VisualElement>("scenarioAddonsContainer");

            scenarioNameInput = root.Q<TextField>("scenario-name-input");
            projectTypeInput = new ProjectTypeInput(root.Q<VisualElement>("scenario-type-input"));
            projectTypeInput.OnValueChanged += OnProjectTypeSelectChanged;
            newScenarioErrorLabel = root.Q<Label>("newScenarioError");
            templateTableEntriesContainer = root.Q<VisualElement>("template-content");

            projectScenarioLoadingScreen = new LoadingPanel(root.Q<VisualElement>("projectScenarioLoadingScreen"));

            #region tooltip
            toolTip = new ToolTip();
            root.Add(toolTip);
            #endregion

            SketchAPI.onFactoryAuthenticationSuccess.AddListener(() =>
            {
                if (IsProjectScenarioLoadingScreen())
                {
                    if (switchingToProjectView)
                        SetProjectScenarioLoadingScreen(true, "Fetching Project List..");
                    else if (switchingToScenarioView)
                        SetProjectScenarioLoadingScreen(true, "Fetching Scenario List..");
                }
            });


            newScenarioAddonView = new AddonView(addonContent);

            addonCreateButton = root.Q<Button>("scenario-create");

            ResetMainMenuDisplays();

            Debug.Assert(mainMenu != null);
            Debug.Assert(editor != null);

            SketchAPI.onFactoryAuthenticationSuccess.AddListener(() =>
            {
                if (!IsEditorOpen)
                {
                    CleanFactoryEntries();
                    ResetMainMenuDisplays();
                    SwitchToProjectView();
                    ShowTrialLicenseBanner();
                }
            });

            SetVisible(editor, false);

            // Left Side Menu

            homeButton.clickable.clicked += () =>
            {
                CleanFactoryEntries();
                ResetMainMenuDisplays();
                SwitchToProjectView();
            };

            homeButton.AddManipulator(new ToolTipManipulator(toolTip, ToolTipPositionningHint.Right));

            newButton.clickable.clicked += () =>
            {
                void s(ProjectType type)
                {
                    SketchAPI.New(type);
                    SetScenePathLabel("Untitled*");
                    isSceneSaved = false;
                }

                newLocalWarningPopUp.OpenPopUp(s);
            };

            newButton.AddManipulator(new ToolTipManipulator(toolTip, ToolTipPositionningHint.Right));

            openButton.clickable.clicked += () =>
            {
                FileExplorer.OpenSaveFileAsync("Open File", paths =>
                {
                    if (paths.Length == 1)
                    {
                        PlayAPI.Load(paths[0]);
                        SetScenePathLabel(paths[0]);
                        isSceneSaved = true;
                    }
                });
            };

            openButton.AddManipulator(new ToolTipManipulator(toolTip, ToolTipPositionningHint.Right));

            newScenarioButton.clickable.clicked += () =>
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

            importScenarioButton.clickable.clicked += () =>
            {
                FileExplorer.OpenSaveFileAsync("Import File", paths =>
                {
                    if (paths.Length == 1)
                    {
                        chooseScenarioNamePopUp.OpenForImport(paths[0], currentProject, () => { SwitchToScenarioView(currentProject); }, null);
                    }
                });
            };

            versionButton.clickable.clicked += () =>
            {
                changelogPopUp.OpenPopUp();
                versionIcon.Hide();
            };

            // Right Side Menu

            returnScenarioButton.clickable.clicked += () =>
            {
                SwitchToProjectView();
            };

            refreshProjectButton.clickable.clicked += () =>
            {
                SwitchToProjectView();
            };

            refreshScenariosButton.clickable.clicked += () =>
            {
                SwitchToScenarioView(currentProject);
            };

            returnAddonButton.clickable.clicked += () =>
            {
                SwitchToScenarioView(currentProject);
            };

            refreshAddonsButton.clickable.clicked += () =>
            {
                SwitchToNewScenarioView();
            };

            scenarioNameInput.RegisterValueChangedCallback(e =>
            {
                CheckForNamingError(e.newValue);
            });

            addonCreateButton.clickable.clicked += () =>
            {
                if (isTryingToCreateNewScenario)
                    return;

                isTryingToCreateNewScenario = true;

                CheckForNamingError(scenarioNameInput.value);

                if (newScenarioError)
                {
                    isTryingToCreateNewScenario = false;

                    return;
                }
                
                CheckScenarioNameNotTaken(scenarioNameInput.value, () => { isTryingToCreateNewScenario = false; CreateNewFactoryScenario(); }, (str) =>
                {
                    isTryingToCreateNewScenario = false;

                    newScenarioErrorLabel.text = str;
                    newScenarioErrorLabel.style.color = new StyleColor(new Color(1f, 0f, 0f));

                    newScenarioErrorLabel.style.display = DisplayStyle.Flex;

                    newScenarioError = true;
                });
            };

            projectTableHeaderNameContainer.RegisterCallback<MouseUpEvent>(e =>
            {
                OnTableHeaderNameClick();
            });
            projectTableHeaderDate1Container.RegisterCallback<MouseUpEvent>(e =>
            {
                OnTableHeaderDate1Click();
            });
            projectTableHeaderDate2Container.RegisterCallback<MouseUpEvent>(e =>
            {
                OnTableHeaderDate2Click();
            });

            SketchAPI.onFactoryAuthenticationSuccess.AddListener(() => RefreshAccountFactory());

            accountFactory.RegisterCallback<MouseUpEvent>(e =>
            {
                if (SketchAPI.IsConnected())
                {
                    ShowAccountFactoryMenu();
                }
                else
                    loginFactoryPopUp.OpenPopUp();
            });

            accountFactory.RegisterCallback<MouseEnterEvent>(e =>
            {
                accountFactory.style.backgroundColor = new Color(0f, 0f, 0f, 0.2f);
            });

            accountFactory.RegisterCallback<MouseLeaveEvent>(e =>
            {
                accountFactory.style.backgroundColor = new Color(0f, 0f, 0f, 0f);
            });

            accountFactoryMenu.RegisterCallback<MouseEnterEvent>(e =>
            {
                accountFactory.style.backgroundColor = new Color(0f, 0f, 0f, 0f);
            });

            accountFactoryMenu.RegisterCallback<MouseLeaveEvent>(e =>
            {
                if (IsMouseHoveringElement(accountFactory))
                    accountFactory.style.backgroundColor = new Color(0f, 0f, 0f, 0.2f);
            });

            accountFactoryDisconnect.clicked += () =>
            {
                SketchAPI.Disconnect();

                RefreshAccountFactory();

                CloseAccountFactoryMenu();

                SwitchToProjectView();
            };

            RefreshAccountFactory();

            CloseAccountFactoryMenu();
        }

        private void OnProjectTypeSelectChanged(ProjectType type)
        {
            if (type == ProjectType.XRStories)
                scenarioAddonsContainer.Hide();
            else
                scenarioAddonsContainer.Display();
        }

        private void CheckForNamingError(string str)
        {
            if (str.IndexOfAny(ChooseScenarioNamePopUp.ForbiddenChars) != -1)
            {
                newScenarioErrorLabel.text = "A scenario name cannot contain the following characters: / \\ : * ? \" < > | .";
                newScenarioErrorLabel.style.color = new StyleColor(new Color(1f, 0.5f, 0f));

                newScenarioErrorLabel.style.display = DisplayStyle.Flex;

                newScenarioError = true;
            }
            else if (string.IsNullOrWhiteSpace(str))
            {
                newScenarioErrorLabel.text = "A name is mandatory for the scenario.";
                newScenarioErrorLabel.style.color = new StyleColor(new Color(1f, 0.5f, 0f));

                newScenarioErrorLabel.style.display = DisplayStyle.Flex;

                newScenarioError = true;
            }
            else
            {
                newScenarioErrorLabel.style.display = DisplayStyle.None;

                newScenarioError = false;
            }
        }

        private void CheckScenarioNameNotTaken(string str, Action onSuccess, Action<string> onFailure)
        {
            SketchAPI.GetScenarioList(currentProject,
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
            ProjectType type = projectTypeInput.GetSelectedType();

            void func(List<Addon.AddonMemory> addons)
            {
                AddonDownload2Popup.OpenAddonDownloadPopup(
                            currentProject,
                            scenarioNameInput.text,
                            type,
                            addons,
                            () =>
                            {
                                isSceneSaved = false;
                            },
                            () => { }
                        );
            }

            if (type == ProjectType.XRStories)
                func(new List<Addon.AddonMemory>());
            else
                newScenarioAddonView.ValidateAddonList(func, null);
        }

        public void RefreshAccountFactory()
        {
            if (SketchAPI.IsConnected())
            {
                accountFactoryPicture.style.display = DisplayStyle.Flex;
                accountFactoryEmail.style.display = DisplayStyle.Flex;

                FactoryAccountInformations accountInfos = SketchAPI.GetFactoryAccountInformations();

                accountFactoryUsername.text = accountInfos.username;
                accountFactoryEmail.text = accountInfos.email;

                string[] splitUserName = accountInfos.username.Split(' ', '_');
                string c1 = ((splitUserName[0].Length > 0) ? splitUserName[0][0].ToString().ToUpper() : "");
                string c2 = ((splitUserName.Length > 1 && splitUserName[1].Length > 0) ? splitUserName[1][0].ToString().ToUpper() : "");

                accountFactoryInitials.text = c1 + c2;

                if (string.IsNullOrWhiteSpace(accountFactoryInitials.text))
                    accountFactoryInitials.text = "404";
            }
            else
            {
                accountFactoryPicture.style.display = DisplayStyle.None;
                accountFactoryEmail.style.display = DisplayStyle.None;

                accountFactoryUsername.text = "Connect to Factory";
            }
        }

        public void ShowAccountFactoryMenu()
        {
            if (!isAccountFactoryMenuOpened)
            {
                isAccountFactoryMenuOpened = true;

                accountFactoryMenu.style.display = DisplayStyle.Flex;
            }
        }

        public void CloseAccountFactoryMenu()
        {
            if (isAccountFactoryMenuOpened)
            {
                isAccountFactoryMenuOpened = false;

                accountFactoryMenu.style.display = DisplayStyle.None;
            }
        }

        public void ResetMainMenuDisplays()
        {
            projectTable.style.display = (SketchAPI.IsConnected()) ? DisplayStyle.Flex : DisplayStyle.None;

            projectTableLabel.text = "Projects";
            projectTableEntries.style.display = DisplayStyle.Flex;
            projectTableEntriesHeader.style.display = DisplayStyle.Flex;
            projectTableEntriesContainer.style.display = DisplayStyle.Flex;
            projectTableHeaderDate2.style.display = DisplayStyle.None;

            projectTableHeaderNameAscend.style.display = (projectNameOrder == 1) ? DisplayStyle.Flex : DisplayStyle.None;
            projectTableHeaderNameDescend.style.display = (projectNameOrder == -1) ? DisplayStyle.Flex : DisplayStyle.None;
            projectTableHeaderDate1Ascend.style.display = (projectDate1Order == 1) ? DisplayStyle.Flex : DisplayStyle.None;
            projectTableHeaderDate1Descend.style.display = (projectDate1Order == -1) ? DisplayStyle.Flex : DisplayStyle.None;
            projectTableHeaderDate2Ascend.style.display = DisplayStyle.None;
            projectTableHeaderDate2Descend.style.display = DisplayStyle.None;

            returnScenarioButton.style.display = DisplayStyle.None;
            returnAddonButton.style.display = DisplayStyle.None;
            refreshProjectButton.style.display = DisplayStyle.Flex;
            refreshScenariosButton.style.display = DisplayStyle.None;
            refreshAddonsButton.style.display = DisplayStyle.None;

            addonContent.style.display = DisplayStyle.None;

            newButton.style.display = DisplayStyle.Flex;
            openButton.style.display = DisplayStyle.Flex;
            newScenarioButton.style.display = DisplayStyle.None;
            importScenarioButton.style.display = DisplayStyle.None;

            if (!homeButton.ClassListContains("action-btn-side-disabled"))
            {
                homeButton.AddToClassList("action-btn-side-disabled");
                homeButton.pickingMode = PickingMode.Ignore;
            }

            CheckChangelogs();
        }

        private void CheckChangelogs()
        {
            string path = inetum.unityUtils.Path.Combine(TwinPlayer.Instance.AppRoot, TwinPlayer.stdAssetPath, TwinPlayer.stdChangelogPath);

            var fileInfos = Directory.GetFiles(path).Select(str => new FileInfo(str)).OrderByDescending(fileInfo => FileInfoToVersion(fileInfo)).ToList();

            changelogPopUp.UpdateFileList(fileInfos,true);

            if (fileInfos.Count > 0 && fileInfos[0].Name.Substring(0, fileInfos[0].Name.Length - fileInfos[0].Extension.Length) != PlayerPrefs.GetString(ChangelogPopUp.PlayerPrefLastChangelogSeen, ""))
            {
                versionIcon.Display();
            }
            else
            {
                versionIcon.Hide();
            }
        }

        int FileInfoToVersion(FileInfo info)
        {
            var v = info.Name.Split('.');
            if (v.Length >= 3 && int.TryParse(v[0], out int v0) && int.TryParse(v[1], out int v1) && int.TryParse(v[2], out int v2))
                return v0 * 1000000 + v1 * 1000 + v2 ;
            return 0;
        }


        public void SetDisplaysForScenarioView(Project project)
        {
            projectTableLabel.text = project.name;
            projectTableEntries.style.display = DisplayStyle.Flex;
            projectTableEntriesHeader.style.display = DisplayStyle.Flex;
            projectTableEntriesContainer.style.display = DisplayStyle.Flex;
            projectTableHeaderDate2.style.display = DisplayStyle.Flex;

            projectTableHeaderNameAscend.style.display = (scenarioNameOrder == 1) ? DisplayStyle.Flex : DisplayStyle.None;
            projectTableHeaderNameDescend.style.display = (scenarioNameOrder == -1) ? DisplayStyle.Flex : DisplayStyle.None;
            projectTableHeaderDate1Ascend.style.display = (scenarioDate1Order == 1) ? DisplayStyle.Flex : DisplayStyle.None;
            projectTableHeaderDate1Descend.style.display = (scenarioDate1Order == -1) ? DisplayStyle.Flex : DisplayStyle.None;
            projectTableHeaderDate2Ascend.style.display = (scenarioDate2Order == 1) ? DisplayStyle.Flex : DisplayStyle.None;
            projectTableHeaderDate2Descend.style.display = (scenarioDate2Order == -1) ? DisplayStyle.Flex : DisplayStyle.None;

            returnScenarioButton.style.display = DisplayStyle.Flex;
            returnAddonButton.style.display = DisplayStyle.None;
            refreshProjectButton.style.display = DisplayStyle.None;
            refreshScenariosButton.style.display = DisplayStyle.Flex;
            refreshAddonsButton.style.display = DisplayStyle.None;

            addonContent.style.display = DisplayStyle.None;

            newButton.style.display = DisplayStyle.None;
            openButton.style.display = DisplayStyle.None;
            newScenarioButton.style.display = DisplayStyle.Flex;
            importScenarioButton.style.display = DisplayStyle.Flex;

            if (homeButton.ClassListContains("action-btn-side-disabled"))
            {
                homeButton.RemoveFromClassList("action-btn-side-disabled");
                homeButton.pickingMode = PickingMode.Position;
            }
        }

        public void SetDisplaysForAddonView()
        {
            projectTableLabel.text = "New scenario";
            newScenarioAddonView.SetDisplay();

            projectTableEntries.style.display = DisplayStyle.None;
            projectTableEntriesHeader.style.display = DisplayStyle.None;
            projectTableEntriesContainer.style.display = DisplayStyle.None;
            projectTableHeaderDate2.style.display = DisplayStyle.None;

            projectTableHeaderNameAscend.style.display = DisplayStyle.None;
            projectTableHeaderNameDescend.style.display = DisplayStyle.None;
            projectTableHeaderDate1Ascend.style.display = DisplayStyle.None;
            projectTableHeaderDate1Descend.style.display = DisplayStyle.None;
            projectTableHeaderDate2Ascend.style.display = DisplayStyle.None;
            projectTableHeaderDate2Descend.style.display = DisplayStyle.None;

            returnScenarioButton.style.display = DisplayStyle.None;
            returnAddonButton.style.display = DisplayStyle.Flex;
            refreshProjectButton.style.display = DisplayStyle.None;
            refreshScenariosButton.style.display = DisplayStyle.None;
            refreshAddonsButton.style.display = DisplayStyle.Flex;

            addonContent.style.display = DisplayStyle.Flex;

            newButton.style.display = DisplayStyle.None;
            openButton.style.display = DisplayStyle.None;
            newScenarioButton.style.display = DisplayStyle.Flex;
            importScenarioButton.style.display = DisplayStyle.Flex;

            if (homeButton.ClassListContains("action-btn-side-disabled"))
            {
                homeButton.RemoveFromClassList("action-btn-side-disabled");
                homeButton.pickingMode = PickingMode.Position;
            }
        }

        public void OnTableHeaderNameClick()
        {
            if (!SketchAPI.IsConnected())
                return;

            if (currentProject == null)
            {
                projectNameOrder = (projectNameOrder == 0) ? 1 : ((projectNameOrder == 1) ? -1 : 0);
                projectDate1Order = 0;

                PlayerPrefs.SetInt("projectNameOrder", projectNameOrder);
                PlayerPrefs.SetInt("projectDate1Order", projectDate1Order);

                ResetMainMenuDisplays();

                if (projectPopulatedList != null)
                    PopulateFactoryEntries(projectPopulatedList);
            }
            else
            {
                scenarioNameOrder = (scenarioNameOrder == 0) ? 1 : ((scenarioNameOrder == 1) ? -1 : 0);
                scenarioDate1Order = 0;
                scenarioDate2Order = 0;

                PlayerPrefs.SetInt("scenarioNameOrder", scenarioNameOrder);
                PlayerPrefs.SetInt("scenarioDate1Order", scenarioDate1Order);
                PlayerPrefs.SetInt("scenarioDate2Order", scenarioDate2Order);

                SetDisplaysForScenarioView(currentProject);

                if (scenarioPopulatedList != null)
                    PopulateFactoryEntries(scenarioPopulatedList);
            }
        }

        public void OnTableHeaderDate1Click()
        {
            if (!SketchAPI.IsConnected())
                return;

            if (currentProject == null)
            {
                projectNameOrder = 0;
                projectDate1Order = (projectDate1Order == 0) ? -1 : ((projectDate1Order == -1) ? 1 : 0);

                PlayerPrefs.SetInt("projectNameOrder", projectNameOrder);
                PlayerPrefs.SetInt("projectDate1Order", projectDate1Order);

                ResetMainMenuDisplays();

                if (projectPopulatedList != null)
                    PopulateFactoryEntries(projectPopulatedList);
            }
            else
            {
                scenarioNameOrder = 0;
                scenarioDate1Order = (scenarioDate1Order == 0) ? -1 : ((scenarioDate1Order == -1) ? 1 : 0);
                scenarioDate2Order = 0;

                PlayerPrefs.SetInt("scenarioNameOrder", scenarioNameOrder);
                PlayerPrefs.SetInt("scenarioDate1Order", scenarioDate1Order);
                PlayerPrefs.SetInt("scenarioDate2Order", scenarioDate2Order);

                SetDisplaysForScenarioView(currentProject);

                if (scenarioPopulatedList != null)
                    PopulateFactoryEntries(scenarioPopulatedList);
            }
        }

        public void OnTableHeaderDate2Click()
        {
            if (!SketchAPI.IsConnected())
                return;

            if (currentProject == null)
            {
                projectNameOrder = 0;
                projectDate1Order = (projectDate1Order == 0) ? -1 : ((projectDate1Order == -1) ? 1 : 0);

                PlayerPrefs.SetInt("projectNameOrder", projectNameOrder);
                PlayerPrefs.SetInt("projectDate1Order", projectDate1Order);

                ResetMainMenuDisplays();

                if (projectPopulatedList != null)
                    PopulateFactoryEntries(projectPopulatedList);
            }
            else
            {
                scenarioNameOrder = 0;
                scenarioDate1Order = 0;
                scenarioDate2Order = (scenarioDate2Order == 0) ? -1 : ((scenarioDate2Order == -1) ? 1 : 0);

                PlayerPrefs.SetInt("scenarioNameOrder", scenarioNameOrder);
                PlayerPrefs.SetInt("scenarioDate1Order", scenarioDate1Order);
                PlayerPrefs.SetInt("scenarioDate2Order", scenarioDate2Order);

                SetDisplaysForScenarioView(currentProject);

                if (scenarioPopulatedList != null)
                    PopulateFactoryEntries(scenarioPopulatedList);
            }
        }

        public void CleanFactoryEntries()
        {
            foreach (VisualElement element in currentProjectTableEntries)
            {
                element.RemoveFromHierarchy();
            }

            currentProjectTableEntries.Clear();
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

            projectPopulatedList = projects;

            VisualElement element;

            IEnumerable<Project> proj = null;

            if (projectNameOrder == 1)
                proj = projects.OrderBy(p => p.name);
            else if (projectNameOrder == -1)
                proj = projects.OrderByDescending(p => p.name);
            else if (projectDate1Order == 1)
                proj = projects.OrderBy(p => p.lastModification);
            else if (projectDate1Order == -1)
                proj = projects.OrderByDescending(p => p.lastModification);
            else
                proj = projects;

            foreach (Project project in proj)
            {
                element = factoryProjectEntry.CloneTree();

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

                projectTableEntriesContainer.Add(element);
                currentProjectTableEntries.Add(element);
            }
        }

        public List<Scenario> scenarioPopulatedList = null;
        public void PopulateFactoryEntries(List<Scenario> scenarios)
        {
            CleanFactoryEntries();

            scenarioPopulatedList = scenarios;

            VisualElement element;

            IEnumerable<Scenario> scen = null;

            if (scenarioNameOrder == 1)
                scen = scenarios.OrderBy(p => p.name);
            else if (scenarioNameOrder == -1)
                scen = scenarios.OrderByDescending(p => p.name);
            else if (scenarioDate1Order == 1)
                scen = scenarios.OrderBy(p => p.lastModification);
            else if (scenarioDate1Order == -1)
                scen = scenarios.OrderByDescending(p => p.lastModification);
            else if (scenarioDate2Order == 1)
                scen = scenarios.OrderBy(p => p.creationDate);
            else if (scenarioDate2Order == -1)
                scen = scenarios.OrderByDescending(p => p.creationDate);
            else
                scen = scenarios;

            foreach (Scenario scenario in scen)
            {
                bool notExportedToFactory = SketchAPI.IsScenarioNotExportedToFactory(currentProject, scenario);
                element = factoryProjectEntry.CloneTree();

                element.Q<Label>("table-name").text = scenario.name;
                element.Q<Label>("table-file-date").text = ParseDate(scenario.lastModification);
                element.Q<Label>("table-file-date2").text = ParseDate(scenario.creationDate);

                element.Q<VisualElement>("table-file-icon-project").style.display = DisplayStyle.None;
                element.Q<Label>("table-information").style.display = DisplayStyle.None;

                element.Q<Label>("notExportedToFactory").style.display = (notExportedToFactory) ? DisplayStyle.Flex : DisplayStyle.None;

                element.Q<Button>("revertButton").style.display = (notExportedToFactory && !scenario.isLocalOnly) ? DisplayStyle.Flex : DisplayStyle.None;
                element.Q<Button>("deleteButton").style.display = (notExportedToFactory && scenario.isLocalOnly) ? DisplayStyle.Flex : DisplayStyle.None;

                element.Q<Button>("revertButton").clickable.clicked += () =>
                {
                    deleteLocalSaveConfirmationPopUp.OpenPopUp(scenario, currentProject);
                };

                element.Q<Button>("deleteButton").clickable.clicked += () =>
                {
                    deleteLocalSaveConfirmationPopUp.OpenPopUp(scenario, currentProject);
                };

                element.RegisterCallback<MouseDownEvent>(e =>
                {
                    Instance.SetLoadingScreen("LoadingSave", true, true);
                    SketchAPI.LoadScenario(scenario.project, scenario, (string str) => { Instance.SetLoadingScreen("LoadingSave", false); });
                    SetScenePathLabel("Project : " + scenario.project.name + "   |   Scenario : " + scenario.name +
                        ((notExportedToFactory) ? " | Scenario locally saved, currently not exported to the factory" : ""));
                });

                projectTableEntriesContainer.Add(element);
                currentProjectTableEntries.Add(element);
            }
        }

        public void LoginPopUpClosed()
        {
            if (!SketchAPI.IsConnected())
                SetProjectScenarioLoadingScreen(false);
            else
            {
                recuperateUnsavedLocalFilePopUp.CancelPopUp();
                SketchAPI.RetryCheckUnsavedLocalFile();
            }

            ResetSwitchToFactoryViews();

            SketchAPI.OnFactoryAuthenticationEndeed();

        }

        public void ResetSwitchToFactoryViews()
        {
            switchingToNewScenarioView = false;
            switchingToProjectView = false;
            switchingToScenarioView = false;
        }

        public void SetProjectScenarioLoadingScreen(bool active, string label = "")
        {
            if (active)
                projectScenarioLoadingScreen.Show(label);
            else
                projectScenarioLoadingScreen.Hide();
        }

        public bool IsProjectScenarioLoadingScreen()
        {
            return projectScenarioLoadingScreen.IsDisplayed();
        }

        private bool switchingToProjectView = false;
        public void SwitchToProjectView()
        {
            if (!switchingToScenarioView && !switchingToProjectView && !switchingToNewScenarioView)
            {
                CleanFactoryEntries();

                ResetMainMenuDisplays();

                currentProject = null;
                projectPopulatedList = null;
                scenarioPopulatedList = null;

                if (!SketchAPI.IsConnected())
                    return;

                switchingToProjectView = true;

                SetProjectScenarioLoadingScreen(true, "Fetching Project List..");

                SketchAPI.GetProjectList((List<Project> lst) =>
                {
                    SetProjectScenarioLoadingScreen(false);

                    PopulateFactoryEntries(lst);

                    switchingToProjectView = false;
                },
                (string str) =>
                {
                    SetProjectScenarioLoadingScreen(false);

                    SketchAPI.Log($"Error while pulling project list.\n\n<i>{str}</i>", LOG_SEVERITY.Medium, true);

                    switchingToProjectView = false;
                });
            }
        }

        public Project currentProject = null;
        private bool switchingToScenarioView = false;
        public void SwitchToScenarioView(Project project)
        {
            if (!switchingToScenarioView && !switchingToProjectView && !switchingToNewScenarioView && project != null)
            {
                switchingToScenarioView = true;

                CleanFactoryEntries();

                projectPopulatedList = null;
                scenarioPopulatedList = null;

                SetProjectScenarioLoadingScreen(true, "Fetching Scenario List..");

                SketchAPI.GetScenarioList(project, (List<Scenario> lst) =>
                {
                    SetProjectScenarioLoadingScreen(false);

                    currentProject = project;

                    SetDisplaysForScenarioView(project);

                    PopulateFactoryEntries(lst);

                    switchingToScenarioView = false;
                },
                (string str) =>
                {
                    SetProjectScenarioLoadingScreen(false);

                    SketchAPI.Log($"Error while pulling scenario list.\n\n<i>{str}</i>", LOG_SEVERITY.Medium, true);

                    switchingToScenarioView = false;
                });
            }
        }

        private bool switchingToNewScenarioView = false;
        public void SwitchToNewScenarioView()
        {
            if (!switchingToScenarioView && !switchingToProjectView && !switchingToNewScenarioView)
            {
                switchingToNewScenarioView = true;

                SketchAPI.GetAddonList((List<Addon.AddonMemory> lst) =>
                {
                    projectTypeInput.SetDefaultValue();
                    scenarioNameInput.SetValueWithoutNotify("");
                    isTryingToCreateNewScenario = false;
                    newScenarioError = false;
                    newScenarioErrorLabel.style.display = DisplayStyle.None;

                    SetDisplaysForAddonView();

                    newScenarioAddonView.PopulateAddonNTemplateEntries(lst);

                    switchingToNewScenarioView = false;
                },
                (string str) =>
                {
                    SketchAPI.Log($"Error while pulling Addon and template list.\n\n<i>{str}</i>", LOG_SEVERITY.Medium, true);

                    switchingToNewScenarioView = false;
                });
            }
        }

        private async void ShowTrialLicenseBanner()
        {
            FactoryAuthenticator factoryAuthenticator = FindObjectOfType<FactoryAuthenticator>();            
            Token token = await GetToken(factoryAuthenticator.Url);
            if (token.licenseTest != "False")
            {
                VisualElementExtensionMethods.Display(root.Q<VisualElement>("trial-license-banner"));
            }
            else
            {
                VisualElementExtensionMethods.Hide(root.Q<VisualElement>("trial-license-banner"));
            }
        }


        #endregion

        #region Toolbar Buttons

        private void BindToolbarButtons()
        {
            file = root.Q<Button>("file");
            settings = root.Q<Button>("settings");

            file.clicked += () =>
            {
                if (!isFileMenuOpened)
                {
                    SetVisible(fileMenu, true);
                    isFileMenuOpened = true;
                    file.AddToClassList("toolbarButtonActive");
                }
                else
                {
                    CloseFileMenu();
                }
            };

            settings.clicked += () =>
            {
                settingsPopUp.OpenPopUp();
            };
        }

        #endregion

        #region File/Contextual Menu

        private void BindFileMenu()
        {
            fileMenu = root.Q<VisualElement>("fileMenu");

            numberOfFileButtons = 6;
            heightPerFileButton = 20;

            scenePath = root.Q<Label>("projectPath");
            SetVisible(fileMenu, false);

            //buttons of the file menu
            fileOpen = root.Q<Button>("open");
            fileOpen.clickable.clicked += () =>
            {
                CloseFileMenu();

                if (PlayAPI.HasUnsavedChanges())
                    closeProjectConfirmationPopUp.OpenPopUp(() =>
                    {
                        OpenFile();
                    });
                else
                {
                    OpenFile();
                }
            };

            fileSave = root.Q<Button>("save");
            fileSave.clickable.clicked += () =>
            {
                CloseFileMenu();
                Save();
            };

            fileSaveAs = root.Q<Button>("saveAs");
            fileSaveAs.clickable.clicked += () =>
            {
                CloseFileMenu();
                Save(true);
            };

            fileSaveLocal = root.Q<Button>("saveLocal");
            fileSaveLocal.clickable.clicked += () =>
            {
                CloseFileMenu();
                SaveLocal();
            };

            fileExportToFactory = root.Q<Button>("exportToFactory");
            fileExportToFactory.clickable.clicked += () =>
            {
                CloseFileMenu();
                ExportToFactory();
            };

            fileCloseProject = root.Q<Button>("closeProject");
            fileCloseProject.clickable.clicked += () =>
            {
                CloseFileMenu();

                if (PlayAPI.HasUnsavedChanges())
                    closeProjectConfirmationPopUp.OpenPopUp(() =>
                    {
                        SketchAPI.CloseProject();
                        CloseEditor();
                    });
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
            if (isFileMenuOpened)
            {
                SetVisible(fileMenu, false);
                isFileMenuOpened = false;
                file.RemoveFromClassList("toolbarButtonActive");
            }
        }

        private void FileMenuUpdate(ProjectType type)
        {
            if (SketchAPI.IsFactory())
            {
                SetVisible(fileOpen, false);
                SetVisible(fileSaveLocal, true);
                SetVisible(fileExportToFactory, true);

                fileMenu.style.height = (numberOfFileButtons - 1) * heightPerFileButton;
            }
            else
            {
                SetVisible(fileOpen, true);
                SetVisible(fileSaveLocal, false);
                SetVisible(fileExportToFactory, false);

                fileMenu.style.height = (numberOfFileButtons - 2) * heightPerFileButton;
            }
        }

        public string GetScenePathLabel()
        {
            return scenePath.text;
        }

        public void SetScenePathLabel(string path)
        {
            scenePath.text = path.Replace("\\", "\\\\");
        }


        private void BindContextualMenu()
        {
            contextualMenu = new ContextualMenu(root.Q<VisualElement>("contextualMenu"));
        }

        #endregion

        #region ToolsBarMenu

        /// <summary>
        /// Bind select, move, translate and scale buttons. Make them able to change currentCursorMode.
        /// </summary>
        private void BindToolsButton()
        {
            selectBtn = root.Q<Button>("select");
            undoBtn = root.Q<Button>("undo");
            redoBtn = root.Q<Button>("redo");
            moveBtn = root.Q<Button>("move");

            countUndo = undoBtn.Q<Label>("countUndo");
            countRedo = redoBtn.Q<Label>("countRedo");

            orangeUndo = undoBtn.Q<VisualElement>("orangeUndo");
            greyedUndo = undoBtn.Q<VisualElement>("greyedUndo");
            orangeRedo = redoBtn.Q<VisualElement>("orangeRedo");
            greyedRedo = redoBtn.Q<VisualElement>("greyedRedo");

            Button rotateBtn = root.Q<Button>("rotate");
            Button scaleBtn = root.Q<Button>("scale");

            selectBtn.AddManipulator(new ToolTipManipulator(toolTip, ToolTipPositionningHint.Bottom, selectBtn.Q<VisualElement>("selectImage")));
            undoBtn.AddManipulator(new ToolTipManipulator(toolTip, ToolTipPositionningHint.Bottom));
            redoBtn.AddManipulator(new ToolTipManipulator(toolTip, ToolTipPositionningHint.Bottom));
            moveBtn.AddManipulator(new ToolTipManipulator(toolTip, ToolTipPositionningHint.Bottom, moveBtn.Q<VisualElement>("moveImage")));
            orangeUndo.AddManipulator(new ToolTipManipulator(toolTip, ToolTipPositionningHint.Bottom));
            orangeRedo.AddManipulator(new ToolTipManipulator(toolTip, ToolTipPositionningHint.Bottom));
            greyedUndo.AddManipulator(new ToolTipManipulator(toolTip, ToolTipPositionningHint.Bottom));
            greyedRedo.AddManipulator(new ToolTipManipulator(toolTip, ToolTipPositionningHint.Bottom));
            rotateBtn.AddManipulator(new ToolTipManipulator(toolTip, ToolTipPositionningHint.Bottom));
            scaleBtn.AddManipulator(new ToolTipManipulator(toolTip, ToolTipPositionningHint.Bottom));
            Debug.Assert(selectBtn != null && undoBtn != null && redoBtn != null && moveBtn != null && rotateBtn != null && scaleBtn != null, "Tools can't be bind");

            selectBtn.clickable.clicked += () =>
            {
                currentCursorMode = ModeCursor.Select;
                UnSelectAllTools(moveBtn, rotateBtn, scaleBtn);
                SelectToolsButton(selectBtn);
            };

            undoBtn.clickable.clicked += () =>
            {
                SketchAPI.Undo();
            };

            redoBtn.clickable.clicked += () =>
            {
                SketchAPI.Redo();
            };

            moveBtn.clickable.clicked += () =>
            {
                currentCursorMode = ModeCursor.Move;
                UnSelectAllTools(selectBtn, rotateBtn, scaleBtn);
                SelectToolsButton(moveBtn);
            };

            rotateBtn.clickable.clicked += () =>
            {
                currentCursorMode = ModeCursor.Rotate;
                UnSelectAllTools(moveBtn, selectBtn, scaleBtn);
                SelectToolsButton(rotateBtn);
            };

            scaleBtn.clickable.clicked += () =>
            {
                currentCursorMode = ModeCursor.Scale;
                UnSelectAllTools(moveBtn, selectBtn, rotateBtn);
                SelectToolsButton(scaleBtn);
            };

            SketchAPI.OnUndoRedoChanged += (bool canUndoRedo, int undoCount, int redoCount) =>
            {
                countUndo.text = undoCount.ToString();
                countRedo.text = redoCount.ToString();

                orangeUndo.style.display = (canUndoRedo && undoCount > 0) ? DisplayStyle.Flex : DisplayStyle.None;
                greyedUndo.style.display = (canUndoRedo && undoCount > 0) ? DisplayStyle.None : DisplayStyle.Flex;

                orangeRedo.style.display = (canUndoRedo && redoCount > 0) ? DisplayStyle.Flex : DisplayStyle.None;
                greyedRedo.style.display = (canUndoRedo && redoCount > 0) ? DisplayStyle.None : DisplayStyle.Flex;
            };


            Button openProcessEditorWindowBtn = root.Q<Button>("openProcessEditorWindowBtn");
            Debug.Assert(openProcessEditorWindowBtn != null);

            VisualElement hierarchy = root.Q<VisualElement>("hierarchy");
            VisualElement inspector = root.Q<VisualElement>("inspector");

            openProcessEditorWindowBtn.clickable.clicked += () => IntraverseGraphWindow.Instance.Open(hierarchy.layout.width, inspector.layout.width);

            openProcessEditorWindowBtn.AddManipulator(new ToolTipManipulator(toolTip, ToolTipPositionningHint.Bottom, openProcessEditorWindowBtn.Q<VisualElement>("processImage")));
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
            currentCursorMode = mode;

            UnSelectAllTools(selectBtn, moveBtn);

            switch (mode)
            {
                case ModeCursor.Select:
                    SelectToolsButton(selectBtn);
                    break;
                case ModeCursor.Move:
                    SelectToolsButton(moveBtn);
                    break;
                default:
                    break;
            }
        }

        #endregion

        #region HierarchieWindow

        private void BindHierarchie()
        {
            hierarchy = root.Q<VisualElement>("hierarchy");

            VisualElement scene = root.Q<VisualElement>("sceneMainItem");

            inspectorPanel = new InspectorPanel(root, hierarchySceneItem, scene, root.Q<VisualElement>("inspector"));
        }

        #endregion

        #region LoadingScreen

        private void BindLoadingScreen()
        {
            loadingScreen = root.Q<VisualElement>("mainLoadingScreen");
            loadingScreen.style.display = DisplayStyle.Flex;

            loadingScreenInfo = loadingScreen.Q<Label>("mainLoadingScreenInfo");
            //loadingScreenPercentage = loadingScreen.Q<VisualElement>("loadingScreenPercentage");
            loadingScreenCancel = loadingScreen.Q<Button>("mainLoadingScreenCancel");
            loadingScreenCancel.clicked += () =>
            {
                SketchAPI.CancelLoading();
            };

            logo = loadingScreen.Q<VisualElement>("logo");
            SetAfterFrame();

            SetLoadingScreen(null, false);

            SketchAPI.OnLoadingProgress += (info, percentage) =>
            {
                if (percentage == -1)
                    loadingScreenInfo.text = info;
                else
                    loadingScreenInfo.text = info + ((string.IsNullOrWhiteSpace(info)) ? "" : " : ") + percentage.ToString("0.#") + "%";
                //loadingScreenPercentage

                loadingScreenInfo.style.display = DisplayStyle.Flex;
                //loadingScreenPercentage.style.display = DisplayStyle.Flex;
            };
        }

        async void SetAfterFrame()
        {
            logo.style.scale = new Scale(Vector3.one);
            logo.Q<VisualElement>("inverted_logo").transform.rotation = Quaternion.Euler(0, 180, 0);
            logo.RegisterCallback<TransitionEndEvent>(Anim);
            await Task.Yield();
            logo.style.transitionDuration = new List<TimeValue>() { new(1, TimeUnit.Second) };
            logo.style.transitionTimingFunction = new List<EasingFunction>() { EasingMode.EaseInOutSine };
            logo.style.transitionProperty = new List<StylePropertyName>() { "scale" };
        }

        async void Anim(TransitionEndEvent _)
        {
            if (loadingScreen.style.display == DisplayStyle.Flex)
            {
                if (_ is null)
                {
                    await Task.Yield();
                    await Task.Yield();
                }
                logo.style.scale = new Scale(new Vector3(Mathf.Sign(logo.resolvedStyle.scale.value.x) * -1, 1, 1));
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
            Button addLibrary = root.Q<Button>("addLibrary");
            Button addAddonLibrary = root.Q<Button>("addAddonLibrary");
            Button importAssetLibrary = root.Q<Button>("importAssetLibrary");

            addConnectorPopUp = new AddConnectorPopUp(root.Q<VisualElement>("addAssetsLibraryPopUp"));

            materialEditorPopUp = new MaterialEditorPopUp(root.Q<VisualElement>("materialEditorPopUp"));
            scriptableObjectEditorPopUp = new ScriptableObjectEditorPopUp(root.Q<VisualElement>("scriptableObjectEditorPopUp"));

            VisualElement addonPopUpRoot = root.Q<VisualElement>("addAddonPopUp");
            addAddonPopUp = new AddAddonPopUp(addonPopUpRoot);

            addLibrary.clickable.clicked += () =>
            {
                addConnectorPopUp.OpenPopUp();
            };

            addLibrary.AddManipulator(new ToolTipManipulator(toolTip, ToolTipPositionningHint.Top));

            addAddonLibrary.clickable.clicked += () =>
            {
                addAddonPopUp.OpenPopUp();
            };

            addAddonLibrary.AddManipulator(new ToolTipManipulator(toolTip, ToolTipPositionningHint.Top));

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

            importAssetLibrary.AddManipulator(new ToolTipManipulator(toolTip, ToolTipPositionningHint.Top));
        }

        #endregion

        #region NewLocalWarningPopUp

        private void BindNewLocalWarningPopUp()
        {
            newLocalWarningPopUp = new NewLocalWarningPopUp(root.Q<VisualElement>("newLocalWarningPopUp"));
        }

        #endregion

        #region LoginPasswordPopUp

        private void BindLoginPasswordPopUp()
        {
            loginPopUp = new LoginPopUp(root.Q<VisualElement>("loginPasswordPopUp"));
        }

        #endregion

        #region LoginPasswordFactoryPopUp

        private void BindLoginPasswordFactoryPopUp()
        {
            loginFactoryPopUp = new LoginFactoryPopUp(root.Q<VisualElement>("loginFactoryPopUp"), new LoginFactoryAddFactoryPopUp(root.Q<VisualElement>("loginFactoryAddFactoryPopUp")));
        }

        #endregion

        #region ChooseScenarioNamePopUp

        private void BindChooseScenarioNamePopUp()
        {
            chooseScenarioNamePopUp = new ChooseScenarioNamePopUp(root.Q<VisualElement>("chooseScenarioNamePopUp"));
            AddonDownloadPopup = new AddonDownloadPopup(root.Q<VisualElement>("AddonDownloadPopup"));
            AddonDownload2Popup = new AddonDownload2Popup(root.Q<VisualElement>("AddonDownload2Popup"));
        }

        #endregion

        #region RecuperateUnsavedLocalFilePopUp

        private void BindRecuperateUnsavedLocalFilePopUp()
        {
            recuperateUnsavedLocalFilePopUp = new RecuperateUnsavedLocalFilePopUp(root.Q<VisualElement>("recuperateUnsavedLocalFilePopUp"));
        }

        #endregion

        #region CloseProjectConfirmationPopUp

        private void BindCloseProjectConfirmationPopUp()
        {
            closeProjectConfirmationPopUp = new CloseProjectConfirmationPopUp(root.Q<VisualElement>("closeProjectConfirmationPopUp"));
        }

        #endregion

        #region CloseDreamtimeConfirmationPopUp

        private void BindCloseDreamtimeConfirmationPopUp()
        {
            closeDreamtimeConfirmationPopUp = new CloseDreamtimeConfirmationPopUp(root.Q<VisualElement>("closeDreamtimeConfirmationPopUp"));
        }

        #endregion

        #region DeleteLocalSaveConfirmationPopUp

        private void BindDeleteLocalSaveConfirmationPopUp()
        {
            deleteLocalSaveConfirmationPopUp = new DeleteLocalSaveConfirmationPopUp(root.Q<VisualElement>("deleteLocalSaveConfirmationPopUp"));
        }

        #endregion

        #region AssetLibrariesPopUp
        /// <summary>
        /// Manages the pop which allows users to select which assets they want to import or not
        /// </summary>
        private void BindAssetsLibrariesPopup()
        {
            importAssetPanel = new ImportAssetPanel(root.Q<VisualElement>("localImportAssetsPopUp"));
        }
        #endregion

        #region ServerSettingsPopUp

        private void BindServerSettings()
        {
            serverSettingsPopUp = new ServerSettingsPopUp(root.Q<VisualElement>("settingsDTMPopUp"));

            ServerToolElement serverTool = this.root.Q<ServerToolElement>("server-tool-main");
            serverTool.Init(toolTip, serverSettingsPopUp);
        }

        #endregion

        #region DeletePopUp

        private void BindDeletePopUp()
        {
            deleteModifierPopUp = new DeleteModifierPopUp(root.Q<VisualElement>("inspectorDeleteModifierPopup"));

            deleteObjectPopUp = new DeleteObjectPopUp(root.Q<VisualElement>("inspectorDeleteObjectPopup"));
        }

        #endregion

        #region NothingToSeeHerePopUp

        private void BindNothing()
        {
            nothingHerePopUp = new NothingHerePopUp(root.Q<VisualElement>("nothingPopUp"));
        }

        #endregion

        #region SettingsPopUp

        private void BindSettingsPopUp()
        {
            settingsPopUp = new SettingsPopUp(root.Q<VisualElement>("settingsPopup"));
        }

        #endregion

        #region ConfirmationPopUp

        private void BindConfirmationPopUp()
        {
            confirmationPopUp = new ConfirmationPopUp(root.Q<VisualElement>("globalConfirmationPopUp"));
        }

        #endregion

        #region ChangelogPopUp

        private void BindChangelogPopUp()
        {
            changelogPopUp = new ChangelogPopUp(root.Q<VisualElement>("changelogPopUp"));
        }

        #endregion

        #region SettingsPopUp

        private void BindSelectProjectTypePopUp()
        {
            selectProjectTypePopUp = new SelectProjectTypePopUp(root.Q<VisualElement>("selectProjectTypePopUp"));
        }

        #endregion

        #endregion

        #region Logic

        #region Monobehavior callbacks
        /// <summary>
        /// Sets up SketchupAPI and DragAnDrop
        /// </summary>
        private void Start()
        {
            NotificationHub.Default.Subscribe(this, QuittingManagerNotificationKey.RequestToQuit, null, ApplicationWantsToQuit);
            Application.targetFrameRate = 60;

            BindScreen();

            // Set up SketchAPI
            SketchAPI.Init();

            //Set up AssetsManager
            assetsPanel = new AssetsPanel(root);

            //Prepare DragAndDrop
            VisualElement previewMouse = root.Q<VisualElement>("mousePreview");
            DragAndDropRuntime.PrepareDrag(previewMouse);

            //InitCOnnectors Available
            connectorsAvailable["Plm"] = new List<(string, VisualElement)>();
            connectorsAvailable["Assets"] = new List<(string, VisualElement)>();

            //Set up the console
            console = new DTMConsole(root.Q<VisualElement>("consolePopup"), root.Q<Button>("error"), root.Q<VisualElement>("errorWarning"), root.Q<Button>("errorLoop"), this);

            //Make drag preview follow the mouse
            previewMouse.schedule.Execute((e) =>
            {
                if (DragAndDropRuntime.IsReallyDragging)
                {
                    previewMouse.BringToFront();
                    previewMouse.style.top = (Screen.height - Input.mousePosition.y) * ScreenScaler.WindowScale - previewMouse.layout.height / 2;
                    previewMouse.style.left = Input.mousePosition.x * ScreenScaler.WindowScale - previewMouse.layout.width / 2;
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

        public void ApplicationWantsToQuit()
        {
            if (PlayAPI.HasUnsavedChanges() && !Application.isBatchMode)
                closeDreamtimeConfirmationPopUp.OpenPopUp();
            else
                NotificationHub.Default.Notify(this, QuittingManagerNotificationKey.QuittingConfirmation, new Dictionary<string, object>()
                {
                    {  QuittingManagerNotificationKey.QuittingConfirmationInfo.Confirmation, true }
                });
        }

        private void Update()
        {
            if (SketchAPI.CurrentItemsSelected.Count > 0)
                inspectorPanel.UpdateInspectorTransform(false);

            if (Input.GetMouseButtonDown(0) || Input.GetMouseButtonDown(1))
                CloseMenusIfOpen();

            if (Input.GetMouseButtonDown(0) || Input.GetMouseButtonUp(0))
            {
                if (IsMouseHoveringElement(root.Q<VisualElement>("mainTopDisplay")) || IsMouseHoveringElement(root.Q<VisualElement>("toolbar")) || IsMouseHoveringElement(root.Q<VisualElement>("toolbar2")))
                {
                    FocusViewport = true;
                    FocusAssetsLibraries = false;
                    FocusAssetsExplorer = false;
                }
                else if (IsMouseHoveringElement(root.Q<VisualElement>("assetsLibraries")))
                {
                    FocusViewport = false;
                    FocusAssetsLibraries = true;
                    FocusAssetsExplorer = false;
                }
                else if (IsMouseHoveringElement(root.Q<VisualElement>("assetsTab")))
                {
                    FocusViewport = false;
                    FocusAssetsLibraries = false;
                    FocusAssetsExplorer = true;
                }
                else
                {
                    FocusViewport = false;
                    FocusAssetsLibraries = false;
                    FocusAssetsExplorer = false;
                }
            }

#if UNITY_EDITOR

            if (Input.GetKeyDown(KeyCode.U) && inputBeingModified.Count == 0) // For tests
            {

            }

#endif

            inspectorPanel.AutoScrollHierarchy();
            assetsPanel.AutoScrollAssetLibrairies();

            if (console.needRefresh && corroutineLaunched == false)
            {
                corroutineLaunched = true;
                StartCoroutine(DtmConsoleUpdate());
            }
        }

        private bool corroutineLaunched = false;
        private IEnumerator DtmConsoleUpdate()
        {
            yield return new WaitForEndOfFrame();

            LateCallBack.Invoke();
            corroutineLaunched = false;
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
                    gizmoModeBtn.style.color = new StyleColor(Color.white);
                }
                else
                {
                    GizmoManager.Instance.mode = GizmoMode.Global;
                    gizmoModeBtn.text = "Global";
                    gizmoModeBtn.style.color = new StyleColor(new Color(.7f, .7f, .7f, 1));
                }
                focusBtn.RemoveFromClassList("previewHeaderSelectedBtn");
            };
            SketchAPI.OnItemRemovedFromSelection += () =>
            {
                if (SketchAPI.CurrentItemsSelected.Count == 1)
                {
                    gizmoModeBtn.style.color = new StyleColor(Color.white);
                }
                else if (SketchAPI.CurrentItemsSelected.Count != 0)
                {
                    GizmoManager.Instance.mode = GizmoMode.Global;
                    gizmoModeBtn.text = "Global";
                    gizmoModeBtn.style.color = new StyleColor(new Color(.7f, .7f, .7f, 1));
                }
                focusBtn.RemoveFromClassList("previewHeaderSelectedBtn");
            };

            SketchAPI.OnReset += () =>
            {
                ResetProject();
            };

            SketchAPI.OnInformationLoadingFailed += (label, message) => { if (!errorPopUp.IsDisplayed()) errorPopUp.Open(label, message); };

            SketchAPI.OnLoadStarted += () => SetLoadingScreen("LoadingSave", true);
            SketchAPI.OnLoadFinished += (ProjectType type) => SetLoadingScreen("LoadingSave", false);
            SketchAPI.OnLoadFinished += DisplayEditorLayout;

            new SketcherSave();
        }

        /// <summary>
        /// Depending on project type, displays the correct editor UI.
        /// </summary>
        /// <param name="type"></param>
        private void DisplayEditorLayout(ProjectType type)
        {
            SetVisible(mainMenu, false);
            SetVisible(editor, true);
            IsEditorOpen = true;

            extensionToSave = SketchAPI.GetExtension(type).Replace(".", "");

            if (type == ProjectType.VR)
            {
                VisualElement mainDisplay = root.Q<VisualElement>("mainDisplay");

                mainDisplay.Add(assetsTopBorder);
                mainDisplay.Add(AssetsPanel.Instance.Root);

                ProcessEditorWindow.Instance.DisplayViewportButton(true);
            }
            else if (type == ProjectType.XRStories)
            {
                ProcessEditorWindow.Instance.window.Add(assetsTopBorder);
                ProcessEditorWindow.Instance.window.Add(AssetsPanel.Instance.Root);

                ProcessEditorWindow.Instance.OpenWindow();

                ProcessEditorWindow.Instance.DisplayViewportButton(false);
            }
        }

        #endregion

        #region PopUp

        public void OpenMaterialEditorPopUp(MaterialAssetItem material)
        {
            (MaterialAsset.MaterialAsset, MaterialAssetInspector) inspector = SketchAPI.MaterialInspectorFor(material);
            if (inspector.Item2 != null)
            {
                materialEditorPopUp.OpenPopUp();
                materialEditorPopUp.SetPopUp(inspector.Item2, inspector.Item1);
            }
        }
        
        public void OpenScriptableObjectEditorPopUp(ScriptableObjectAssetItem scriptableObject)
        {
            (ScriptableObjectAsset.ScriptableObjectAsset, ScriptableObjectAssetInspector) inspector = SketchAPI.ScriptableObjectInspectorFor(scriptableObject);
            if (inspector.Item2 != null)
            {
                scriptableObjectEditorPopUp.OpenPopUp();
                scriptableObjectEditorPopUp.SetPopUp(inspector.Item2, inspector.Item1);
            }
        }

        /// <summary>
        /// If menus are opened and a cliked performed not on top of them, hide them.
        /// </summary>
        private void CloseMenusIfOpen()
        {
            if (isFileMenuOpened)
            {
                if (!IsMouseHoveringElement(fileMenu))
                {
                    CloseFileMenu();
                }
            }

            if (contextualMenu.isMenuOpened && !contextualMenu.wasOpenedThisFrame)
            {
                if (!IsMouseHoveringElement(contextualMenu.menu.ElementAt(0)))
                {
                    contextualMenu.CloseMenu();
                }
            }

            if (isAccountFactoryMenuOpened)
            {
                if (!IsMouseHoveringElement(accountFactoryMenu))
                {
                    CloseAccountFactoryMenu();
                }
            }
        }

        public void OpenLoginPopUp(System.Action<string, string> onConnect)
        {
            loginPopUp.OpenPopUp(onConnect);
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
                        isSceneSaved = true;
                    }
                }
            });
        }

        /// <summary>
        /// If the scene has been already saved, asks the SkecthAPI to save the new modifications. If not,
        /// open a browser to allow the users to choose where they want to save their scene. 
        /// </summary>
        /// <param name="saveAs"></param>
        public void Save(bool saveAs = false, Action<string> onSuccess = null, Action<string> onError = null)
        {
            if (!IsEditorOpen)
                return;

            if (SketchAPI.IsFactory())
            {
                if (saveAs)
                {
                    chooseScenarioNamePopUp.OpenForSaveAsNewScenario(null, null);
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
                    isSceneSaved = false;

                if (!isSceneSaved)
                {
                    FileExplorer.SaveFileAsync("Save File", FileExplorer.SAVE_FOLDER_KEY, extensionToSave, (string path) =>
                    {
                        if (!string.IsNullOrEmpty(path))
                        {
                            SetLoadingScreen("SaveAs", true);

                            SketchAPI.SaveAs(path, () =>
                            {
                                SetLoadingScreen("SaveAs", false);

                                SetScenePathLabel(path);
                                onSuccess?.Invoke(path);

                                isSceneSaved = true;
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

                    SketchAPI.Save(() =>
                    {
                        SetLoadingScreen("Save", false);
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
            if (!IsEditorOpen)
                return;

            if (SketchAPI.IsFactory())
            {
                SetLoadingScreen("ExportToFactory", true);

                SketchAPI.ExportToFactory(() =>
                {
                    SetLoadingScreen("ExportToFactory", false);

                    if (GetScenePathLabel().Contains("Scenario locally saved, currently not exported to the factory"))
                        SetScenePathLabel(GetScenePathLabel().Remove(GetScenePathLabel().IndexOf(" | Scenario locally saved, currently not exported to the factory")));
                },
                (string str) =>
                {
                    SetLoadingScreen("ExportToFactory", false);
                });
            }
        }

        public void SaveLocal()
        {
            FileExplorer.SaveFileAsync("Save File Locally", FileExplorer.SAVE_FOLDER_KEY, extensionToSave, (string path) =>
            {
                if (!string.IsNullOrEmpty(path))
                {
                    SetLoadingScreen("SaveLocal", true);

                    SketchAPI.SaveAs(path, () => SetLoadingScreen("SaveLocal", false),
                        (string error) => SetLoadingScreen("SaveLocal", false));
                }
            });
        }

        /// <summary>
        /// Closes the editor to returns to the main menu.
        /// </summary>
        public void CloseEditor()
        {
            if (!IsEditorOpen)
                return;

            SketchAPI.UnSelectAllAssetsExplorerItems();

            SetVisible(mainMenu, true);
            SetVisible(editor, false);
            IsEditorOpen = false;
            CloseFileMenu();
            isSceneSaved = false;

            ResetMainMenuDisplays();
            CleanFactoryEntries();
            SwitchToProjectView();
        }

        public void ResetProject()
        {
            PopUpManager.Instance.CloseAllPopUps();

            addConnectorPopUp.canAddConnector = true;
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
                    inspectorPanel.OnReorganiseHierarchyDragAndDropPerformed(dropZone, objectDragged);
                    break;
                case DragType.AddComponent:
                    inspectorPanel.AddComponent(dropZone, objectDragged);
                    break;
                case DragType.AddComponentInInspector:
                    inspectorPanel.AddComponent(objectDragged);
                    break;
                case DragType.AddThing:
                    inspectorPanel.AddThing(dropZone, objectDragged);
                    break;
                case DragType.AssetsLibraryReorganization:
                    assetsPanel.OnReorganiseDrapAndDropPerformed(objectDragged, dropZone);
                    break;
                case DragType.AddGraph:
                    inspectorPanel.AddGraph(dropZone, objectDragged);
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
                Ray ray = cam.ScreenPointToRay(Input.mousePosition);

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
                    if (inspectorPanel.currentAssetsDisplayed.Contains(panelParent))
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

            foreach (AbstractAssetItem otherAsset in SketchAPI.AssetsExplorerItemsSelected.Where(asset => (asset != eltDragged && !(asset is AssetsLibraryItem))))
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

        private readonly HashSet<string> loadingScreenFrom = new HashSet<string>();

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
                    if (loadingScreenFrom.Contains(from))
                        return;

                    loadingScreenFrom.Add(from);
                }
                else
                {
                    if (!loadingScreenFrom.Contains(from))
                        return;

                    loadingScreenFrom.Remove(from);
                }
            }

            if (loadingScreenFrom.Count == 0)
            {
                loadingScreen.style.display = DisplayStyle.None;

                loadingScreenCancel.style.display = DisplayStyle.None;

                CanCancelLoading = false;
            }
            else if (loadingScreenFrom.Count == 1)
            {
                loadingScreen.style.display = DisplayStyle.Flex;
                loadingScreen.BringToFront();

                loadingScreenCancel.style.display = (canCancel) ? DisplayStyle.Flex : DisplayStyle.None;

                CanCancelLoading = canCancel;
                Anim(null);
            }
            else
            {
                loadingScreenCancel.style.display = (canCancel) ? DisplayStyle.Flex : DisplayStyle.None;

                CanCancelLoading = canCancel;
            }

            loadingScreenInfo.style.display = DisplayStyle.None;
            //loadingScreenPercentage.style.display = DisplayStyle.None;
        }

        public void CancelLoadingScreen()
        {
            loadingScreenFrom.Clear();

            SetLoadingScreen(null, false);
        }

        /// <summary>
        /// Check if the loading screen is displayed.
        /// </summary>
        /// <returns></returns>
        public bool IsLoadingScreenDisplayed()
        {
            return loadingScreen.style.display == DisplayStyle.Flex;
        }

        #endregion

        #region Remove Component/Object

        /// <summary>
        /// Opens the pop up to delete a component. Store information to be able to delete this component in the future.
        /// </summary>
        /// <param name="component"></param>
        public void OpenDeleteComponentPopUp(AbstractComponent component, string componentName)
        {
            deleteModifierPopUp.OpenPopUp(component, componentName);
        }


        /// <summary>
        /// If objects are selected, opens a pop up to delete them.
        /// </summary>
        public void OpenDeleteObjectsPopUp()
        {
            deleteObjectPopUp.OpenPopUp();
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

            if (!IsSceneEditorDisplayed && SketchAPI.currentProjectType == ProjectType.VR)
            {
                ProcessEditorWindow.Instance.CloseWindow();
                IntraverseGraphWindow.Instance.Close();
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