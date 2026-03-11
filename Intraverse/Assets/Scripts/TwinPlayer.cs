using DigitalTwinMaker.Connector;
using DigitalTwinMaker.Factory;
using DigitalTwinMaker.MaterialAsset;
using DigitalTwinMaker.PopUp;
using DigitalTwinMaker.Scene;
using Dreamtime.Security;
using Gfi.Utils.Json;
using inetum.unityUtils;
using inetum.unityUtils.lifeCycle;
using inetum.unityUtils.observation;
using Intraverse.Back.Component;
using Intraverse.Back.Component.Scene;
using Intraverse.Back.Portal;
using Intraverse.Common.Logging;
using Intraverse.Common.Services;
using Intraverse.EventModule.Common;
using Intraverse.GraphEditor.AI;
using Intraverse.GraphEditor.Common.Interface;
using Intraverse.GraphEditor.Controller;
using Intraverse.GraphEditor.Controller.Node.Umi3d;
using Intraverse.GraphEditor.Implementation;
using Intraverse.GraphEditor.Implementation.Controller;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using umi3d.common;
using umi3d.edk;
using umi3d.edk.collaboration;
using Unity.Profiling;
using UnityEngine;
using UnityEngine.Events;
using Path = System.IO.Path;

namespace DigitalTwinMaker
{

    public enum ProjectType { VR, XRStories }

    public class TwinPlayer : SingleBehaviour<TwinPlayer>, IDiffSave, ITwinPlayer, IProxyConfiguration, IMailSender, IUserTokenService, IComponentManager, IUserService
    {
        #region Static Fields

        public static string twinPath => "/Twins";
        public static string resourcesPath => "/data";
        public static string modsPath => "/dtmod";
        public static string LoadedmodsPath => "/mod";
        public static string diffsPath => "/diffs";
        public static string localDiffPath => "/~local";
        public static string diffSaveName => "temp.dtm";
        public static string stdAssetPath => "/StandardAssets";
        public static string stdAssetConverterPath => "\\Converter";
        public static string stdChangelogPath => "\\Changelog";
        public static string stdXRStoriesViewerPath => "\\XRStoriesViewer";

        public static string stdPosePath => "\\Poses";

        public static string stdAssetId => "Sketcher assets";
        public static string stdHiddenAssetId => "Sketcher hidden assets";
        public static string templatesPath => "/Templates";
        public static string logsPath => "/Logs";
        public static string diffFileExtension => "diff";

        public static Dictionary<string, ProjectType> fileType = new()
        {
            { ".dtm", ProjectType.VR },
            { ".xrs", ProjectType.XRStories }
        };

        public static Dictionary<ProjectType, string> fileExtension = new()
        {
            { ProjectType.VR, ".dtm" },
            { ProjectType.XRStories, ".xrs" }
        };

        public static readonly float timeStuckOnCoroutine = 0.1f;

        public static string LoginLog { get; protected set; } = "Login";
        public static string[] LoginLogHeaders = { "Timestamp", "User Id", "User Login", "Connecting" };

        /// <summary>
        /// Resources Token Server URL
        /// </summary>
        public static string ResourcesTokenServer { get; private set; } = null;

        /// <summary>
        /// Request an IdentityToken to the Portal if the Skecther is authenticated.
        /// If the application is launched with batchMode the request is not performed.
        /// This need to be called before the server is launch
        /// </summary>
        /// <returns></returns>
        public static bool RequestIdentityToken() => outRequestIdentityToken = true;

        /// <summary>
        /// State if RequestIdentityToken was called. Should not be used 
        /// </summary>
        private static bool outRequestIdentityToken = false;

        /// <summary>
        /// State if the Twin player need an IdentityToken.
        /// </summary>
        private static bool internalRequestIdentityToken = false;

        /// <summary>
        /// State if an IdentityToken was given via a launch parameter.
        /// </summary>
        private static bool tokenSetByParameter = false;

        /// <summary>
        /// Compute all 
        /// </summary>
        private static bool AllRequestIdentityToken => (outRequestIdentityToken || internalRequestIdentityToken) && !tokenSetByParameter;

        /// <summary>
        /// Identity token set using the launch parameter <see cref="Launcher.identityToken"/>
        /// It should be use to confirm itself identity when using some portals endpoint.
        /// </summary>
        public static string PortalServicesToken { get; private set; } = null;
        string IProxyConfiguration.ProxyToken => PortalServicesToken;

        [Obsolete("Deprecated feature : will be removed in 2.11. Use PotalServicesToken")]
        public static string IdentityToken { get => PortalServicesToken; }

        public ProxyConfigurationService EditorProxyConfigurationService { get; private set; }

        #endregion

        #region Fields

        public bool isLaunchInProgress = false;

        public ProjectType projectType = ProjectType.VR;

        /// <summary>
        /// Transform of the game object containing rootAsset
        /// </summary>
        public Transform root;
        public Transform Umi3dRoot => this.root;

        private IAvatarManager avatarManager;
        public IAvatarManager AvatarManager => this.avatarManager;

        public void SetAvatarManager(IAvatarManager avatarManager)
        {
            if (avatarManager == null)
                throw new System.ArgumentNullException(nameof(avatarManager));

            if (this.avatarManager == avatarManager)
                return;

            IAvatarManager oldAvatarManager = this.avatarManager;

            oldAvatarManager?.Deactivate();

            this.avatarManager = avatarManager;
            this.avatarManager.Activate();

            AvatarManagerChanged?.Invoke(oldAvatarManager, avatarManager);
        }

        public event System.Action<IAvatarManager, IAvatarManager> AvatarManagerChanged;

        public string version;

        private string appRoot = null;
        public string AppRoot
        {
            get
            {
                if (this.appRoot == null)
                    this.appRoot = System.IO.Path.GetFullPath(UnityEngine.Application.dataPath + "/../");

                return this.appRoot;
            }
        }
        // Project Param

        private bool lauchAsImport = false;
        private int importProjectId = -1;
        private string importScenarioName = "";
        private string importScenarioPath = "";

        private int openProjectId = -1;
        private int openScenarioId = -1;

        private string factoryUrl = null;

        private bool lauchAsEditor = false;
        private ProjectType? NewProjectType = null;

        // UMI3D Params

        private bool updateUmi3dSettingAfterLoading = false;

        private IUMI3DManagementService.UMI3DServerSettings serverSettings = new()
        {
            name = "Intraverse",
            httpPort = -1,
            openToLan = true,
            udpPort = -1,
            natPort = -1,
            masterPort = -1,
            websocketPort = -1,
            domain = string.Empty,
            natUrl = string.Empty,
            masterUrl = string.Empty,
            requestMumble = false,
            mumbleIp = string.Empty,
            mumbleHttpIp = string.Empty,
            requestProxy = false,
            proxyIp = string.Empty
        };

        public int ServerWebSocketPort { get => this.serverSettings.websocketPort; set => this.serverSettings.websocketPort = value; }

        private float tokenLife = -1;
        private int maxPlayerCount = -1;

        public string ProxyUrl { get => this.serverSettings.proxyIp; }

        public string worldControllerBrowserUrl = "";
        private string worldControllerPin = "";

        private int actualHttpPort;
        private int actualUdpPort;
        private bool isLaunchedUMI3D = false;

        private float defaultTokenlife = 10f;
        private int defaultMaxPlayerCount = 35;

        private string defaultNameUMI3D = "Sketcher";
        private int defaultHttpPortUMI3D = -1;
        private bool defaultOpenToLan = true;
        private int defaultUdpPortUMI3D = -1;
        private int defaultWebsocketPortUMI3D = -1;
        private string defaultServerDomain = "";
        private int defaultNatPortUMI3D = -1;
        private string defaultServerNat = "";
        private int defaultMasterPortUMI3D = -1;
        private string defaultServerMaster = "";
        private string defaultWorldControllerUrl = "";
        private string defaultmumbleIp = "";
        private string defaultmumbleHttpIp = "";
        private bool defaultRequestMumble = false;

        private string defaultProxyIp = "";
        private bool defaultRequestProxy = false;

        private string distantGUID = "";

        // Save Fields

        private string saveFileName = "";
        public TwinMemory twinMemory;
        public DTMInOutCreator dTMInOutCreator;
        public FileStream fileLock = null;
        private bool loadingScene = false;
        private bool savingScene = false;
        private bool isInScene = false;

        // Diff Fields

        private bool loadingDiffScene = false;
        private int savingDiffScene = 0;
        private readonly List<Coroutine> saveDiffCoroutines = new();
        private int diffNumber = 0;
        private string commandDiffFolder = null;
        private bool noDiffs = false;

        public float localDiffCooldown = 10f;

        // Factory

        public IPortalAuthenticator factoryAuthenticator = null;
        private bool isLocalSave = true;
        private Project projectToSave = null;
        private Scenario scenarioToSave = null;

        /// <summary>
        /// Dictionaries for all DTM objects to get them by their ids.
        /// </summary>
        private readonly Dictionary<int, TwinAsset> assets = new();
        private readonly Dictionary<int, SceneNode> sceneNodes = new();
        private readonly Dictionary<int, GenericPart> parts = new();
        private readonly Dictionary<int, AbstractComponent> components = new();
        private readonly Dictionary<int, DataSource> dataSources = new();
        private readonly Dictionary<int, Layer> layers = new();
        private readonly Dictionary<int, View> views = new();
        private readonly Dictionary<int, ViewNode> viewNodes = new();

        /// <summary>
        /// Dictionaries for all DTM objects to get them by their names or connector.
        /// </summary>
        private readonly Dictionary<string, Layer> layersByName = new();
        private readonly Dictionary<(IPlmConnector, string), ConnectorLayer> connectorLayers = new();
        private readonly Dictionary<string, View> viewsByName = new();

        /// <summary>
        /// Waitlist for dataSources that doesn't exist until they get an update in their connector.
        /// </summary>
        private readonly Dictionary<int, List<Action<DataSource>>> dataSourceWaitList = new();

        /// <summary>
        /// Assets that can't be isolated.
        /// </summary>
        public Dictionary<int, AbstractAsset> nonIsolable = new();

        private Dictionary<UMI3DScene, (List<MaterialSO> preloaded, List<MaterialSO> mats)> defaultPreloadedMaterials = new();

        public IIntraverseLogger Logger { get; private set; } = new ConsoleLogger();

        private IComponentProvider componentProvider;

        public IServiceProvider ServiceProvider { get; private set; }

        [SerializeField]
        private FrameTransactionDispatcher transactionDispatcher;

        #endregion

        private UMI3DDistantEnvironmentNode distantEnvironmentNode;

        #region Unity

        protected override void Awake()
        {
            base.Awake();

            this.name = this.defaultNameUMI3D;
            this.componentProvider = new ComponentProvider(this.Logger);

            PlayAPI.onProjectLoadStarted.AddListener(OnLoadStarted);
            PlayAPI.onProjectLoadFinished.AddListener(OnLoadFinished);
        }

        protected void Start()
        {
            this.factoryAuthenticator = GetComponent<PortalAuthenticator>();
            UnityEngine.Debug.Assert(this.factoryAuthenticator != null);

            Quitting.instance.SubscribeFor(Quitting.SubscriptionType.IsQuitting, this, (Callback)ApplicationQuit);
            GetDTMComponent("");

            string twinDirRoot = inetum.unityUtils.systemIO.Path.Combine(this.AppRoot, twinPath);
            string resourcesDirRoot = inetum.unityUtils.systemIO.Path.Combine(this.AppRoot, resourcesPath);

            if (!Directory.Exists(twinDirRoot)) Directory.CreateDirectory(twinDirRoot);
            if (!Directory.Exists(resourcesDirRoot)) Directory.CreateDirectory(resourcesDirRoot);

            if (UMI3DCollaborationServer.Exists)
            {
                UMI3DCollaborationServer server = UMI3DCollaborationServer.Instance;

                this.serverSettings.domain = UMI3DCollaborationServer.GetHttpUrl();
                this.serverSettings.httpPort = server.httpPort;
                this.serverSettings.openToLan = !server.useLoopback;
                this.serverSettings.udpPort = server.forgePort;
                this.serverSettings.natPort = server.forgeNatServerPort;
                this.serverSettings.natUrl = server.forgeNatServerHost;
                this.serverSettings.masterPort = server.forgeNatServerPort;
                this.serverSettings.masterUrl = server.forgeMasterServerHost;
                this.name = this.serverSettings.name = server.name;
                this.tokenLife = server.tokenLifeTime;
                this.maxPlayerCount = server.forgeMaxNbPlayer;

                this.serverSettings.websocketPort = 3003;

                this.defaultTokenlife = server.tokenLifeTime;
                this.defaultMaxPlayerCount = server.forgeMaxNbPlayer;
            }

            this.dTMInOutCreator = new ConfigManagerZip();

            // UMI3D Run and Stop to reset the port.

            UMI3DCollaborationServer.Instance.OnServerStart.AddListener((UnityAction)(() =>
            {
                if (this.serverSettings.httpPort == -1)
                {

                    this.actualHttpPort = UMI3DCollaborationServer.Instance.httpPort;
                    this.actualUdpPort = UMI3DCollaborationServer.Instance.forgePort;
                    PlayAPI.OnUMI3DServerSettingsChanged(this.serverSettings);
                }
            }));

            UMI3DCollaborationServer.Instance.OnServerStop.AddListener((UnityAction)(() =>
            {
                if (this.serverSettings.httpPort == -1 && !Quitting.instance)
                {
                    this.actualHttpPort = -1;
                    PlayAPI.OnUMI3DServerSettingsChanged(this.serverSettings);
                }
            }));

            // UMI3D On User Join/Leave
            UMI3DCollaborationServer.Instance.OnUserActive.AddListener((UMI3DUser usr) =>
            {
                UMI3DCollaborationUser user = usr as UMI3DCollaborationUser;

                ActionLog.Log("Login", ref LoginLogHeaders,
                    ActionLog.PrepareDouble(ActionLog.ConvertToUnixTimestamp(DateTime.Now)),
                    ActionLog.PrepareString(usr?.Id(), true, true),
                    ActionLog.PrepareString(user?.login ?? "", true, true),
                    ActionLog.PrepareBool(true)
                    );
            });

            UMI3DCollaborationServer.Instance.OnUserLeave.AddListener((UMI3DUser usr) =>
            {
                UMI3DCollaborationUser user = usr as UMI3DCollaborationUser;

                ActionLog.Log("Login", ref LoginLogHeaders,
                    ActionLog.PrepareDouble(ActionLog.ConvertToUnixTimestamp(DateTime.Now)),
                    ActionLog.PrepareString(usr?.Id(), true, true),
                    ActionLog.PrepareString(user?.login ?? "", true, true),
                    ActionLog.PrepareBool(false)
                    );
            });

            this.ServiceProvider = SetupServiceCollection();
            new IntraverseGraphEditorController(this.transactionDispatcher, ParametersManager.Instance, this.Logger, this.factoryAuthenticator, this.ServiceProvider);

            // Search default preloaded materials
            foreach (UMI3DScene scene in UMI3DCollaborationServer.Instance.GetComponentsInChildren<UMI3DScene>())
            {
                this.defaultPreloadedMaterials.Add(scene, (new List<MaterialSO>(scene.PreloadedMaterials), new List<MaterialSO>(scene.materialSOs)));
            }
        }

        private IServiceProvider SetupServiceCollection()
        {
            ServiceCollection services = new();

            IInternalEventController eventModuleController = new Intraverse.EventModule.IntraverseEventManager(this.Logger);
            EventModuleController.SetController(eventModuleController);

            services.AddSingleton(eventModuleController);
            services.AddSingleton<IEventController>(sp => sp.GetRequiredService<IInternalEventController>());
            services.AddSingleton<IMailSender>(this);
            services.AddSingleton<IGenericLogger>(this.Logger);
            services.AddSingleton<IProxyConfiguration>(this);
            services.AddSingleton<IUserService>(this);
            services.AddSingleton<IUserTokenService>(this);
            services.AddSingleton<IMetaDataService>(MetadataManager.instance);
            services.AddSingleton<IRemoteGraphRunner, ProxyRemoteGraphRunner>();
            services.AddSingleton<IPythonRunner, PythonRunner>();

            StartupAgentServices.RegisterServices(services);

            return services.BuildServiceProvider();
        }
        private static async Task Login()
        {
            while (!Exists)
                await UMI3DAsyncManager.Yield();

            PlayAPI.LockView(true, true);

            if (Application.isBatchMode)
            {
                //Todo check if license is valid here
                Instance.eraseFolders = true;
                Instance.eraseLocalDiff = true;

                try
                {
                    foreach (Camera camera in Camera.allCameras)
                        camera.enabled = false;
                }
                catch (Exception e)
                {
                    UnityEngine.Debug.LogError("Couldn't disable camera.\n" + e.StackTrace);
                }
            }
            else
            {
                Instance.EditorProxyConfigurationService = new ProxyConfigurationService(Instance.factoryAuthenticator, Instance, Instance.Logger);

                await Instance.AuthenticationRequired();
                StartCoroutine(Instance.CheckForUnsavedLocalDiffs());
            }
        }

        private bool eraseFolders = false;
        private bool eraseLocalDiff = false;
        protected void ApplicationQuit()
        {
            string twinDirRoot = inetum.unityUtils.systemIO.Path.Combine(this.AppRoot, twinPath);
            string resourcesDirRoot = inetum.unityUtils.systemIO.Path.Combine(this.AppRoot, resourcesPath);
            string pathToLocalDiffFolder;

            if (this.factoryAuthenticator.IsConnected())
                pathToLocalDiffFolder = inetum.unityUtils.systemIO.Path.Combine(this.AppRoot, diffsPath, this.factoryAuthenticator.UrlAsFolder, this.factoryAuthenticator.Id, localDiffPath);
            else
                pathToLocalDiffFolder = inetum.unityUtils.systemIO.Path.Combine(this.AppRoot, diffsPath, localDiffPath);

            UnlockFile();

            if (this.eraseFolders && Directory.Exists(twinDirRoot))
            {
                CleanDirectory(twinDirRoot);
                Directory.Delete(twinDirRoot);
            }

            if (this.eraseFolders && Directory.Exists(resourcesDirRoot))
            {
                CleanDirectory(resourcesDirRoot);
                Directory.Delete(resourcesDirRoot);
            }

            if (this.eraseLocalDiff && Directory.Exists(pathToLocalDiffFolder))
            {
                CleanDirectory(pathToLocalDiffFolder);
                Directory.Delete(pathToLocalDiffFolder);
            }
        }

        #endregion

        #region Command Line

        public static void SetHttpPort(string input)
        {
            (bool valid, int res) = ValidateInt(input);
            if (valid)
            {
                Instance.actionsToDoAfterOpenWith.AddListener(() =>
                {
                    Instance.serverSettings.httpPort = res;
                    Instance.updateUmi3dSettingAfterLoading = true;
                });
            }
        }

        public static void SetIp(string input)
        {
            Instance.actionsToDoAfterOpenWith.AddListener(() =>
            {
                Instance.serverSettings.domain = input;
                Instance.updateUmi3dSettingAfterLoading = true;
            });
        }

        public static void SetMasterServerIp(string input)
        {
            Instance.actionsToDoAfterOpenWith.AddListener(() =>
            {
                Instance.serverSettings.masterUrl = input;
                Instance.updateUmi3dSettingAfterLoading = true;
            });
        }

        public static void SetMasterServerPort(string input)
        {
            (bool valid, int res) = ValidateInt(input);
            if (valid)
            {
                Instance.actionsToDoAfterOpenWith.AddListener(() =>
                {
                    Instance.serverSettings.masterPort = res;
                    Instance.updateUmi3dSettingAfterLoading = true;
                });
            }
        }

        public static void SetMaxNbPlayers(string input)
        {
            (bool valid, int res) = ValidateInt(input);
            if (valid)
            {
                Instance.actionsToDoAfterOpenWith.AddListener(() =>
                {
                    Instance.maxPlayerCount = res;
                    Instance.updateUmi3dSettingAfterLoading = true;
                });
            }
        }

        public static void SetName(string input)
        {
            Instance.actionsToDoAfterOpenWith.AddListener(() =>
            {
                if (!string.IsNullOrEmpty(input))
                {
                    Instance.serverSettings.name = input;
                    Instance.updateUmi3dSettingAfterLoading = true;
                }
            });
        }

        public static void SetMumbleIp(string input)
        {
            Instance.serverSettings.mumbleIp = input;
            UnityEngine.Debug.Log($"preset MumbleIp to {input}");
            Instance.actionsToDoAfterOpenWith.AddListener(() =>
            {
                Instance.serverSettings.mumbleIp = input;
                UnityEngine.Debug.Log($"set MumbleIp to {input}");
                Instance.updateUmi3dSettingAfterLoading = true;
            });
        }

        public static void SetMumbleHttpIp(string input)
        {
            Instance.serverSettings.mumbleHttpIp = input;
            Instance.actionsToDoAfterOpenWith.AddListener(() =>
            {
                Instance.serverSettings.mumbleHttpIp = input;
                Instance.updateUmi3dSettingAfterLoading = true;
            });
        }

        public static void SetNatServerIp(string input)
        {
            Instance.actionsToDoAfterOpenWith.AddListener(() =>
            {
                Instance.serverSettings.natUrl = input;
                Instance.updateUmi3dSettingAfterLoading = true;
            });
        }

        public static void SetNatServerPort(string input)
        {
            (bool valid, int res) = ValidateInt(input);
            if (valid)
            {
                Instance.actionsToDoAfterOpenWith.AddListener(() =>
                {
                    Instance.serverSettings.natPort = res;
                    Instance.updateUmi3dSettingAfterLoading = true;
                });
            }
        }

        public static void SetTokenLife(string input)
        {
            (bool valid, int res) = ValidateInt(input);
            if (valid)
            {
                Instance.actionsToDoAfterOpenWith.AddListener(() =>
                {
                    Instance.tokenLife = res;
                    Instance.updateUmi3dSettingAfterLoading = true;
                });
            }
        }

        public static void SetUdpPort(string input)
        {
            (bool valid, int res) = ValidateInt(input);
            if (valid)
            {
                Instance.actionsToDoAfterOpenWith.AddListener(() =>
                {
                    Instance.serverSettings.udpPort = res;
                    Instance.updateUmi3dSettingAfterLoading = true;
                });
            }
        }

        public static void SetWebsocketConnectorPort(string input)
        {
            (bool valid, int res) = ValidateInt(input);
            if (valid)
            {
                Instance.actionsToDoAfterOpenWith.AddListener(() =>
                {
                    Instance.serverSettings.websocketPort = res;
                    Instance.updateUmi3dSettingAfterLoading = true;
                });
            }
        }

        public static void SetProjectAsEditor()
        {
            Instance.lauchAsEditor = true;
        }

        public static void SetProjectAsImport(string id, string name, string path)
        {
            (bool, int) vId = ValidateInt(id);
            if (vId.Item1)
            {
                Instance.importProjectId = vId.Item2;
                Instance.importScenarioName = name;
                Instance.importScenarioPath = path;
                Instance.lauchAsImport = true;
            }
        }

        public static void SetFactoryUrl(string input)
        {
            Instance.factoryUrl = input.Replace("\"", "");
        }

        public static void SetDistantGUID(string input)
        {
            Instance.distantGUID = input.Replace("\"", "");
            if (Instance.isLaunchedUMI3D && Instance.distantEnvironmentNode != null)
            {
                Instance.distantEnvironmentNode.metaData = System.Text.Encoding.UTF8.GetBytes(Instance.distantGUID);
                Instance.distantEnvironmentNode.Restart();
            }
        }

        public static void SetProxyUrl(string input)
        {
            Instance.serverSettings.proxyIp = input.Replace("\"", "");
        }

        public static void SetOpenProject(string projectId, string scenarioId)
        {
            (bool, int) vpid = ValidateInt(projectId);
            (bool, int) vsid = ValidateInt(scenarioId);
            if (vpid.Item1 && vsid.Item1)
            {
                Instance.openProjectId = vpid.Item2;
                Instance.openScenarioId = vsid.Item2;
            }
        }

        public static void SetNewProjectType(string input)
        {
            if (Enum.TryParse(input, true, out ProjectType result))
                Instance.NewProjectType = result;
        }

        public static void SetDtmFile(string input)
        {
            Instance.saveFileName = input;
        }

        public static void SetDiffSaveFile(string input)
        {
            Instance.commandDiffFolder = input;
        }

        public static void SetWorldControllerURL(string input)
        {
            Instance.actionsToDoAfterOpenWith.AddListener(() =>
            {
                UnityEngine.Debug.Log("Set url");
                Instance.serverSettings.worldControllerUrl = input;
            });
            Instance.serverSettings.worldControllerUrl = input;
        }

        public static void SetWorldControllerBrowserURL(string input)
        {
            Instance.worldControllerBrowserUrl = input;
        }

        public static void SetWorldControllerVirtualPlaceInstanceGuid(string input)
        {
            DTMWorldController.VirtualPlaceInstanceGuid = input;
            if (UMI3DCollaborationServer.Exists)
                UMI3DCollaborationServer.Instance.guid = input;
        }

        public static void SetWorldControllerOrganizationId(string input)
        {
            if (int.TryParse(input, out int orgaId))
                DTMWorldController.OrganizationId = orgaId;
        }

        public static void SetWorldControllerWorldId(string input)
        {
            if (int.TryParse(input, out int worldId))
                DTMWorldController.WorldId = worldId;
        }

        public static void SetWorldControllerPin(string input)
        {
            Instance.actionsToDoAfterOpenWith.AddListener(() =>
            {
                Instance.worldControllerPin = input;
            });
        }

        public static void SetResourcesTokenServer(string input)
        {
            ResourcesTokenServer = input;
        }

        public static void SetPortalServicesToken(string input)
        {
            tokenSetByParameter = true;
            PortalServicesToken = input.Replace("\"", "");
        }

        public static async void LoadParameters()
        {
            await Login();

            if (Instance.factoryUrl != null)
                Instance.factoryAuthenticator.SetUrl(Instance.factoryUrl, "Set By Parameter");

            if (Instance.lauchAsImport)
            {
                UnityEngine.Debug.Log("import");
                Project p = new(null, Instance.importProjectId, DateTime.Now);
                PlayAPI.ImportScenario(p, Instance.importScenarioName, Instance.importScenarioPath, () => { }, (s) => { });
            }

            if (!string.IsNullOrEmpty(Instance.saveFileName) && (Application.isBatchMode || (Instance.lauchAsEditor && await Instance.IsValidLicenseAsync())))
            {
                UnityEngine.Debug.Log("2");
                PlayAPI.onProjectLoadFinished.AddListener(Instance.OnLoadFinishedAfterOpenWith);
                PlayAPI.Load(Instance.saveFileName);
            }
            else if (!Application.isBatchMode && Instance.lauchAsEditor && Instance.NewProjectType.HasValue)
            {
                UnityEngine.Debug.Log(Instance.NewProjectType.Value);
                PlayAPI.onProjectLoadFinished.AddListener(Instance.OnLoadFinishedAfterOpenWith);
                PlayAPI.New(Instance.NewProjectType.Value);
            }
            else if (!Application.isBatchMode && Instance.lauchAsEditor && Instance.openProjectId >= 0 && Instance.openScenarioId >= 0)
            {
                UnityEngine.Debug.Log($"Load project {Instance.openProjectId} {Instance.openScenarioId}");
                PlayAPI.onProjectLoadFinished.AddListener(Instance.OnLoadFinishedAfterOpenWith);
                PlayAPI.GetProjectList((lst) =>
                {
                    Project p = lst.FirstOrDefault(pr => pr.projectId == Instance.openProjectId);
                    if (p != null)
                    {
                        PlayAPI.GetScenarioList(p, (lst) =>
                        {
                            Scenario s = lst.FirstOrDefault(sc => sc.scenarioId == Instance.openScenarioId);
                            if (s != null)
                            {
                                PlayAPI.LoadScenario(p, s,
                                    (reason) =>
                                    {
                                        UnityEngine.Debug.Log("failed to load scenario");
                                    });
                                return;
                            }

                            UnityEngine.Debug.Log("No valid scenario");
                        },
                        (s) =>
                        {
                            UnityEngine.Debug.Log("failed to get scenario list");
                        });
                        return;
                    }

                    UnityEngine.Debug.Log("No valid project");
                },
                (s) =>
                {
                    UnityEngine.Debug.Log("failed to get project list");
                });
            }
            else
            {
                PlayAPI.LockView(false, false);
            }
        }

        private async Task AuthenticationRequired()
        {
            await UMI3DAsyncManager.Yield();

            await OpenToken();
        }

        private async Task OpenToken()
        {
            (string _, string url) = FactoryUrl.GetSelected();

            bool ended = false;

            UnityAction EndConnection = null;
            EndConnection = () => { ended = true; PlayAPI.onFactoryAuthenticationSuccess.RemoveListener(EndConnection); };
            PlayAPI.onFactoryAuthenticationSuccess.AddListener(EndConnection);

            this.factoryAuthenticator.AuthenticateWithToken(url,
                () =>
                {
                    Authenticate(null);
                },
                (s) =>
                {
                    PlayAPI.OnFactoryAuthenticationRequired(true, false, true, s);
                }
                );

            while (!ended)
                await UMI3DAsyncManager.Yield();
        }

        private IEnumerator CheckForLicense(int count = 3)
        {
            if (count < 0)
            {
                UnityEngine.Debug.LogError("Failed");
                PlayAPI.OnFactoryAuthenticationFailure();
                yield break;
            }

            yield return null;
            Action<Dreamtime.Security.LicenseReason> c = (reason) =>
            {
                string message = null;
                UnityEngine.Debug.Log(reason);
                switch (reason)
                {
                    //case Dreamtime.Security.LicenseManager.MissingLicense _:
                    //    message = "No license found, Please connect to the factory";
                    //    break;

                    //case Dreamtime.Security.LicenseManager.MissingPublicKey _:
                    //    message = "No license found, Please connect to the factory";
                    //    break;

                    //case Dreamtime.Security.LicenseManager.NeedToRefreshLicense _:
                    //    message = "Last connection was made too long ago, Please connect to the factory";
                    //    break;

                    //case Dreamtime.Security.LicenseManager.WrongDevice _:
                    //    message = "This license was generated for an other device, Please connect to the factory";
                    //    break;

                    //case Dreamtime.Security.LicenseManager.WrongLogin _:
                    //    message = "This license was generated for an other user name, Please connect to the factory";
                    //    break;

                    case Dreamtime.Security.ValidLicense _:
                        PlayAPI.OnFactoryAuthenticationSuccess();
                        Task _ = this.EditorProxyConfigurationService.PullConfiguration();
                        return;

                    default:
                        if (IsConnected())
                        {
                            StartCoroutine(CheckForLicense(count - 1));
                            return;
                        }

                        break;
                }

                PlayAPI.OnFactoryAuthenticationRequired(true, false, false, message);
            };
            UnityEngine.Debug.Log("ExecuteDecrypt");
            this.factoryAuthenticator.ExecuteDecrypt(c,
                (s) =>
                {
                    UnityEngine.Debug.Log(s);
                    PlayAPI.OnFactoryAuthenticationRequired(true, true, true, s);
                },
                PlayAPI.IsConnected());
        }

        private async Task<bool> IsValidLicenseAsync()
        {
            LicenseReason reason = null;
            bool failed = false;

            this.factoryAuthenticator.ExecuteDecrypt((r) => { reason = r; }, (s) => { failed = true; }, PlayAPI.IsConnected());

            while (!failed && reason == null)
                await Task.Yield();

            if (failed)
                return true;

            return reason is Dreamtime.Security.ValidLicense;
        }

        public IEnumerator CheckForUnsavedLocalDiffs()
        {
            yield return null;

            if (HasNotExportedDiffs(null, null, out _))
                PlayAPI.OnStartUnsavedLocalDiffs();
            else
            {
                string pathToLocalDiffFolder;

                if (this.factoryAuthenticator.IsConnected())
                    pathToLocalDiffFolder = inetum.unityUtils.systemIO.Path.Combine(this.AppRoot, diffsPath, this.factoryAuthenticator.UrlAsFolder, this.factoryAuthenticator.Id, localDiffPath);
                else
                    pathToLocalDiffFolder = inetum.unityUtils.systemIO.Path.Combine(this.AppRoot, diffsPath, localDiffPath);

                if (Directory.Exists(pathToLocalDiffFolder))
                {
                    try
                    {
                        Directory.Delete(pathToLocalDiffFolder, true);
                    }
                    catch (Exception ex)
                    {
                        UnityEngine.Debug.LogException(ex);
                    }
                }
            }
        }

        #endregion

        #region Open With

        private readonly UnityEvent actionsToDoAfterOpenWith = new();
        /// <summary>
        /// Behaviour to take when finishing the loading of the save after "Open with..."
        /// </summary>
        public void OnLoadFinishedAfterOpenWith(ProjectType type)
        {
            PlayAPI.LockView(false, false);

            PlayAPI.onProjectLoadFinished.RemoveListener(OnLoadFinishedAfterOpenWith);

            this.actionsToDoAfterOpenWith.Invoke();
            this.actionsToDoAfterOpenWith.RemoveAllListeners();

            if (this.updateUmi3dSettingAfterLoading)
                PlayAPI.OnUMI3DServerSettingsChanged(this.serverSettings);

            if (Application.isBatchMode || !this.lauchAsEditor)
                PlayAPI.LaunchUMI3D();
        }

        #endregion

        #region Static utilitary

        /// <summary>
        /// Generate a unique ID that does not exist in assets, parts or components.
        /// </summary>
        /// <returns>The unique ID.</returns>
        public static int IdGenerator(int forcedId = -1)
        {
            int res = (forcedId != -1) ? forcedId : UnityEngine.Random.Range(0, int.MaxValue);
            if (Instance.assets.ContainsKey(res) || Instance.parts.ContainsKey(res) || Instance.sceneNodes.ContainsKey(res) ||
                Instance.components.ContainsKey(res) || Instance.dataSources.ContainsKey(res) || Instance.layers.ContainsKey(res) ||
                Instance.views.ContainsKey(res) || Instance.viewNodes.ContainsKey(res))
                return IdGenerator();
            return res;
        }

        /// <summary>
        /// Get all classes deriving from the class T.
        /// </summary>
        /// <typeparam name="T">class you need the list from.</typeparam>
        /// <returns>List of all classes deriving from T.</returns>
        public static List<Type> GetEnumerableOfType<T>() where T : class
        {
            List<Type> objects = new(AppDomain.CurrentDomain.GetAssemblies()
                .SelectMany(s =>
                {
                    try
                    {
                        return s.GetTypes();
                    }
                    catch (System.Reflection.ReflectionTypeLoadException)
                    {
                        UnityEngine.Debug.LogWarning($"ReflectionTypeLoadException when loading {s?.FullName}. This is expected when loading third party DLLs.");
                    }

                    return new Type[0];
                })
                .Where(myType => myType.IsClass && !myType.IsAbstract && myType.IsSubclassOf(typeof(T))));

            return objects;
        }

        /// <summary>
        /// Get all classes implementing interface T.
        /// </summary>
        /// <typeparam name="T">interface you need the list from.</typeparam>
        /// <returns>List of all classes implmenting interface T.</returns>
        public static List<Type> GetEnumerableOfInferface(Type type)
        {
            List<Type> types = new(AppDomain.CurrentDomain.GetAssemblies()
                .SelectMany(s => s.GetTypes())
                .Where(p => type.IsAssignableFrom(p) && p.IsClass && !p.IsAbstract));

            return types;
        }

        /// <summary>
        /// Get all connector classes.
        /// </summary>
        /// <returns>List of type of connectors.</returns>
        public static List<Type> GetEnumerableOfConnectors()
        {
            Type type = typeof(IConnector);
            Type typeNot = typeof(ILocalLoader);

            List<Type> types = new(AppDomain.CurrentDomain.GetAssemblies()
                .SelectMany(s => s.GetTypes())
                .Where(p => type.IsAssignableFrom(p) && !typeNot.IsAssignableFrom(p) && p.IsClass && !p.IsAbstract));

            return types;
        }

        /// <summary>
        /// Get all connector classes.
        /// </summary>
        /// <returns>List of type of connectors.</returns>
        public static List<Type> GetEnumerableOfMaterialAssetType()
        {
            Type type = typeof(DigitalTwinMaker.MaterialAsset.MaterialAsset);

            List<Type> types = new(AppDomain.CurrentDomain.GetAssemblies()
                .SelectMany(s => s.GetTypes())
                .Where(p => type.IsAssignableFrom(p) && p.IsClass && !p.IsAbstract));

            return types;
        }

        /// <summary>
        /// Get all connector classes.
        /// </summary>
        /// <returns>List of type of connectors.</returns>
        public static List<Type> GetEnumerableOfScriptableObjectAssetType()
        {
            Type type = typeof(DigitalTwinMaker.ScriptableObjectAsset.ScriptableObjectAsset);

            List<Type> types = new(AppDomain.CurrentDomain.GetAssemblies()
                .SelectMany(s => s.GetTypes())
                .Where(p => type.IsAssignableFrom(p) && p.IsClass && !p.IsAbstract));

            return types;
        }

        /// <summary>
        /// Utilitary function to add spaces to a class name (used for connectors and components)
        /// </summary>
        /// <param name="text">Text to separate words from their uppercases.</param>
        /// <param name="preserveAcronyms">Preserve acronyms or not.</param>
        /// <returns>The text with spaces between words beginning with an uppercase.</returns>
        public static string AddSpacesToSentence(string text, bool preserveAcronyms)
        {
            if (string.IsNullOrWhiteSpace(text))
                return string.Empty;

            StringBuilder newText = new(text.Length * 2);
            newText.Append(text[0]);

            for (int i = 1; i < text.Length; i++)
            {
                if (char.IsUpper(text[i]))
                    if ((text[i - 1] != ' ' && !char.IsUpper(text[i - 1])) ||
                        (preserveAcronyms && char.IsUpper(text[i - 1]) &&
                         i < text.Length - 1 && !char.IsUpper(text[i + 1])))
                        newText.Append(' ');

                newText.Append(text[i]);
            }

            return newText.ToString();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="command"></param>
        /// <param name="args"></param>
        /// <returns></returns>
        public static IEnumerator ExecuteCommand(string command, string args)
        {
            ProcessStartInfo processInfo = new(command, args)
            {
                CreateNoWindow = true,
                UseShellExecute = false,
                RedirectStandardError = true,
                RedirectStandardOutput = true,
            };

            Process process = Process.Start(processInfo);

            process.OutputDataReceived += (object sender, DataReceivedEventArgs e) =>
            Console.Log("Information while executing command { <i>" + command + " " + args + "</i> } : <b>D>" + e.Data + "</b>", LOG_SEVERITY.Comment, false);

            process.BeginOutputReadLine();

            process.ErrorDataReceived += (object sender, DataReceivedEventArgs e) =>
            Console.Log("Error while executing command { <i>" + command + " " + args + "</i> } : <b>E>" + e.Data + "</b>", LOG_SEVERITY.High, false);

            process.BeginErrorReadLine();

            while (!process.HasExited)
            {
                yield return null;
            }

            process.Close();
        }

        public static (bool, float) ValidateFloat(string input)
        {
            if (string.IsNullOrEmpty(input))
                return (false, -1);

            input = input.Replace('.', ',');

            if (float.TryParse(input, out float f))
                return (true, f);

            input = input.Replace(',', '.');

            if (float.TryParse(input, out f))
                return (true, f);
            else
                return (false, -1);
        }

        public static (bool, int) ValidateInt(string input)
        {
            if (string.IsNullOrEmpty(input))
                return (false, -1);

            if (int.TryParse(input, out int i))
                return (true, i);
            else
                return (false, -1);
        }

        public static string GetFormat(string format, string extension)
        {
            string frmt = format.ToLower();
            if ("android".CompareTo(frmt) == 0 || "unity_android".CompareTo(frmt) == 0)
                return UMI3DAssetFormat.unity_android_urp;
            else if (".bundle".CompareTo(extension) == 0)
                return UMI3DAssetFormat.unity_standalone_urp;
            else if (".fbx".CompareTo(extension) == 0)
                return UMI3DAssetFormat.fbx;
            else if (".gltf".CompareTo(extension) == 0 || ".glb".CompareTo(extension) == 0)
                return UMI3DAssetFormat.gltf;
            else if (".jpg".CompareTo(extension) == 0 || ".JPG".CompareTo(extension) == 0 || ".jpeg".CompareTo(extension) == 0 || ".JPEG".CompareTo(extension) == 0)
                return UMI3DAssetFormat.jpg;
            else if (".obj".CompareTo(extension) == 0)
                return UMI3DAssetFormat.obj;
            else if (".png".CompareTo(extension) == 0 || ".PNG".CompareTo(extension) == 0)
                return UMI3DAssetFormat.png;

            return format;
        }

        /// <summary>
        /// Checks if a new Color is valid, if some channels are not in range [0;1], the previous channel will be used.
        /// </summary>
        /// <param name="newColor"></param>
        /// <param name="previousColor"></param>
        /// <returns></returns>
        public static Color VerifyColor(Color newColor, Color previousColor)
        {
            if (newColor.r < 0 || newColor.r > 1)
                newColor.r = previousColor.r;
            if (newColor.g < 0 || newColor.g > 1)
                newColor.g = previousColor.g;
            if (newColor.b < 0 || newColor.b > 1)
                newColor.b = previousColor.b;
            if (newColor.a < 0 || newColor.a > 1)
                newColor.a = previousColor.a;

            return newColor;
        }

        /// <summary>
        /// Utility function to debug a transaction for a given user or the first connected user if null.
        /// </summary>
        /// <param name="transaction">Transaction to debug.</param>
        /// <param name="user"></param>
        public static void DebugTransaction(Transaction transaction, UMI3DUser user = null)
        {
            if (transaction == null)
            {
                UnityEngine.Debug.Log("Transaction is null.");
                return;
            }

            if (user == null)
            {
                UnityEngine.Debug.Log("Debugging Transaction, User Null, choosing the first connected user.");

                foreach (UMI3DUser usr in UMI3DServer.Instance.Users())
                {
                    user = usr;
                    break;
                }
            }

            if (user != null)
            {
                string str = (transaction.reliable ? "Reliable" : "Non-Reliable") + "Transaction sent to currently connected user " + user.Id() + " :\n";
                int i = 0;

                foreach (Operation op in transaction)
                {
                    if (op != null)
                        str += i + " : \n" + op.ToOperationDto(user).ToJson() + "\n";
                    else
                        str += i + " is null, it shouldn't be there (null operation inside a transaction makes UMI3D crash).\n";

                    i++;
                }

                UnityEngine.Debug.Log(str);
            }
            else
            {
                UnityEngine.Debug.Log("The transaction cannot be debugged because no user is currently connected.");
            }
        }

        /// <summary>
        /// Returns true if the user has at least one hand tracked.
        /// </summary>
        /// <param name="user"></param>
        /// <returns></returns>
        public static bool AreUserHandsTracked(UMI3DUser user)
        {
            if (user == null)
                return false;

            return AvatarTrackingManager.Instance.AreUserHandsTracked(user);
        }

        #endregion

        #region Callbacks

        private void OnLoadStarted()
        {
            this.loadingScene = true;
        }

        private void OnLoadFinished(ProjectType type)
        {
            this.isInScene = true;

            SetCurrentStateToEveryDiff();

            void f()
            {
                TwinMemoryDiff.Instance.lockDiffs = false;

                if (this.commandDiffFolder == null)
                {
                    if (!IsFactory())
                    {
                        StartCoroutine(SaveLocalDiffEvery());
                    }
                }
                else
                {
                    StartCoroutine(SaveCommandDiffEvery());
                }

                this.loadingDiffScene = false;
                this.loadingScene = false;

                UndoRedoManager.CanUndoOrRedo = true;

                PlayAPI.OnProjectLoadDiffFinished();
            }

            ;

            PlayAPI.OnProjectLoadDiffStarted();

            if (HasNotExportedDiffs(out _))
            {
                this.loadingDiffScene = true;
                LoadAllDiffs(f, f);
            }
            else
                f();
        }

        #endregion

        #region UMI3D

        /// <summary>
        /// Get the settings of the UMI3D server.
        /// </summary>
        /// <param name="signaling">Signaling of the server.</param>
        /// <param name="room">Room of the server.</param>
        /// <param name="name">Name of the server.</param>
        /// <param name="port">Port of the server.</param>
        /// <param name="domain">Domain of the server.</param>
        /// <param name="forSave">Get the settings for saving purpose.</param>
        public void GetUMI3DSettings(out IUMI3DManagementService.UMI3DServerSettings settings, bool forSave)
        {
            settings = this.serverSettings;

            if (!forSave && this.isLaunchedUMI3D && this.serverSettings.httpPort == -1)
                settings.httpPort = this.actualHttpPort;

            if (!forSave && this.isLaunchedUMI3D && this.serverSettings.udpPort == -1)
                settings.udpPort = this.actualUdpPort;
        }

        /// <summary>
        /// Set the settings of the UMI3D server.
        /// </summary>
        /// <param name="signaling">Signaling to set.</param>
        /// <param name="room">Room to set.</param>
        /// <param name="name">Name to set.</param>
        /// <param name="port">Port to set.</param>
        /// <param name="domain">Domain to set.</param>
        public void SetUMI3DSettings(IUMI3DManagementService.UMI3DServerSettings settings)
        {
            settings.name = settings.name ?? "";
            settings.domain = settings.domain ?? "";

            this.serverSettings = settings;

            PlayAPI.OnUMI3DServerSettingsChanged(this.serverSettings);
        }

        /// <summary>
        /// Set the settings of the UMI3D server.
        /// </summary>
        /// <param name="signaling">Signaling to set.</param>
        /// <param name="room">Room to set.</param>
        /// <param name="name">Name to set.</param>
        /// <param name="port">Port to set.</param>
        /// <param name="domain">Domain to set.</param>
        public void SetDefaultUMI3DSettings(IUMI3DManagementService.UMI3DServerSettings settings)
        {
            this.defaultNameUMI3D = settings.name ?? "Sketcher";
            this.defaultHttpPortUMI3D = settings.httpPort;
            this.defaultOpenToLan = settings.openToLan;
            this.defaultUdpPortUMI3D = settings.udpPort;
            this.defaultWebsocketPortUMI3D = settings.websocketPort;
            this.defaultServerDomain = settings.domain ?? "";
            this.defaultNatPortUMI3D = settings.natPort;
            this.defaultServerNat = settings.natUrl;
            this.defaultMasterPortUMI3D = settings.masterPort;
            this.defaultServerMaster = settings.masterUrl;
            this.defaultWorldControllerUrl = settings.worldControllerUrl;
            this.defaultmumbleIp = settings.mumbleIp;
            this.defaultmumbleHttpIp = settings.mumbleHttpIp;
            this.defaultRequestMumble = settings.requestMumble;
        }

        /// <summary>
        /// Launch the UMI3D server.
        /// </summary>
        public async void LaunchUMI3D()
        {
            if (this.isLaunchedUMI3D)
            {
                Console.Log("The UMI3D Server is already running.", LOG_SEVERITY.Low);

                return;
            }
            else
            {
                if (string.IsNullOrWhiteSpace(this.serverSettings.name))
                {
                    Console.Log(new MissingParameterUMI3D(this.serverSettings.name), false);

                    return;
                }
                else
                {
                    UMI3DCollaborationServer server = UMI3DCollaborationServer.Instance;

                    if (server != null)
                    {
                        if (!string.IsNullOrEmpty(this.serverSettings.domain))
                            server.SetIP(this.serverSettings.domain);

                        if (this.serverSettings.httpPort != -1)
                        {
                            server.useRandomHttpPort = false;
                            server.httpPort = (ushort)this.serverSettings.httpPort;
                        }
                        else
                        {
                            server.useRandomHttpPort = true;
                        }

                        if (this.serverSettings.udpPort != -1)
                        {
                            server.useRandomForgePort = false;
                            server.forgePort = (ushort)this.serverSettings.udpPort;
                        }
                        else
                        {
                            server.useRandomForgePort = true;
                        }

                        server.useLoopback = !this.serverSettings.openToLan;

                        server.forgeNatServerPort = (ushort)this.serverSettings.natPort;
                        server.forgeNatServerHost = this.serverSettings.natUrl;

                        server.forgeMasterServerPort = (ushort)this.serverSettings.masterPort;
                        server.forgeMasterServerHost = this.serverSettings.masterUrl;

                        server.name = this.serverSettings.name;

                        server.tokenLifeTime = this.tokenLife;

                        server.forgeMaxNbPlayer = this.maxPlayerCount;

                        server.mumbleIp = this.serverSettings.mumbleIp;

                        UnityEngine.Debug.Log($"set server MumbleIp to {this.serverSettings.mumbleIp}");
                        server.mumbleHttpIp = this.serverSettings.mumbleHttpIp;

                    }

                    UMI3DEnvironment.Instance.environmentName = UMI3DEnvironment.Instance.name = this.serverSettings.name;

                    DTMWorldController.local = string.IsNullOrEmpty(this.serverSettings.worldControllerUrl);
                    DTMWorldController.worldControllerURL = this.serverSettings.worldControllerUrl;
                    DTMWorldController.pin = this.worldControllerPin;

                    this.distantEnvironmentNode = UMI3DEnvironment.Instance.GetComponentInChildren<UMI3DDistantEnvironmentNode>();
                    if (this.distantEnvironmentNode == null)
                    {
                        UMI3DScene scene = UMI3DEnvironment.Instance.GetComponentInChildren<UMI3DScene>();
                        GameObject node = new()
                        {
                            name = "Distant node"
                        };
                        node.transform.SetParent(scene.transform);
                        this.distantEnvironmentNode = node.AddComponent<UMI3DDistantEnvironmentNode>();
                    }

                    this.distantEnvironmentNode.ResourceServerUrl = server.resourcesUrl;

                    if (!string.IsNullOrEmpty(this.distantGUID))
                    {
                        UnityEngine.Debug.Log(this.serverSettings.worldControllerUrl);
                        this.distantEnvironmentNode.token = server.guid;
                        this.distantEnvironmentNode.metaData = System.Text.Encoding.UTF8.GetBytes(this.distantGUID);

                        this.distantEnvironmentNode.ServerUrl = this.serverSettings.worldControllerUrl;
                    }

                    await Task.Yield();
                    await Task.Yield();

                    try
                    {
                        bool _internalRequestIdentityToken = internalRequestIdentityToken;
                        internalRequestIdentityToken |= this.serverSettings.requestMumble;
                        internalRequestIdentityToken |= this.serverSettings.requestProxy;

                        if (AllRequestIdentityToken && !Application.isBatchMode && IsConnected())
                        {
                            PortalServicesToken = this.EditorProxyConfigurationService.ProxyToken;
                        }

                        internalRequestIdentityToken = _internalRequestIdentityToken;
                    }
                    catch (Exception e)
                    {
                        UnityEngine.Debug.LogException(e);
                    }

                    try
                    {
                        if (this.serverSettings.requestMumble && !Application.isBatchMode && IsConnected())
                        {
                            bool wait = true;
                            Action<(string apiUrl, string commUrl)> mc = c =>
                            {
                                wait = false;

                                server.mumbleIp = c.commUrl;
                                server.mumbleHttpIp = c.apiUrl;
                            };
                            Action<string> fail = s =>
                            {
                                UnityEngine.Debug.LogError(s);
                                wait = false;
                            };
                            this.factoryAuthenticator.GetMumbleUrls(mc, fail);

                            while (wait)
                                await Task.Yield();
                        }
                    }
                    catch (Exception e)
                    {
                        UnityEngine.Debug.LogException(e);
                    }

                    try
                    {
#if UNITY_EDITOR
                        UnityEngine.Debug.Log($"Request proxy Ip {this.serverSettings.requestProxy} && {!Application.isBatchMode} && {IsConnected()}");
#endif

                        if (this.serverSettings.requestProxy && !Application.isBatchMode && IsConnected())
                        {

#if UNITY_EDITOR
                            UnityEngine.Debug.Log($"Set proxy Ip to proxyConfigurationService.ProxyUrl {this.EditorProxyConfigurationService.ProxyUrl}");
#endif
                            this.serverSettings.proxyIp = this.EditorProxyConfigurationService.ProxyUrl;

                        }
                    }
                    catch (Exception e)
                    {
                        UnityEngine.Debug.LogException(e);
                    }

                    try
                    {
                        server.Init();

                        if (!string.IsNullOrWhiteSpace(PortalServicesToken) && UMI3DCollaborationServer.MumbleManager != null)
                            UMI3DCollaborationServer.MumbleManager.AddHeader("token", PortalServicesToken);
                        //UMI3DEnvironmentApi.GetDirectoryOverride = GetFilesForLib;
#if UNITY_EDITOR
                        UnityEngine.Debug.Log($"Mumble\n |ip: {server.mumbleIp}\n |rest: {server.mumbleHttpIp}\n |Token: {PortalServicesToken}\nproxy: {this.ProxyUrl}");
#endif
                    }
                    catch (SocketException)
                    {
                        Console.Log("The HTTP Port entered in the UMI3D Settings is already in use. Please change it to another free one.", LOG_SEVERITY.High, true);
                        return;
                    }
                    catch (System.Net.HttpListenerException)
                    {
                        Console.Log("A server is already running on this adress.", LOG_SEVERITY.Low, true);
                        return;
                    }
                    catch (WebSocketSharp.Net.HttpListenerException)
                    {
                        Console.Log("The Websocket Port entered in the UMI3D Settings is already in use. Please change it to another free one.", LOG_SEVERITY.Low, true);
                        return;
                    }
                    catch (ArgumentException)
                    {
                        Console.Log("A server or port entered is incorrect. Please verify that every server settings are valid.", LOG_SEVERITY.High, true);
                        return;
                    }
                    catch (BeardedManStudios.Forge.Networking.FailedBindingException)
                    {
                        Console.Log("The UDP Port entered in the UMI3D Settings is already in use. Please change it to another free one.", LOG_SEVERITY.High, true);
                        return;
                    }
                    catch (Exception e)
                    {
                        Console.Log($"An exception occured while launching the UMI3D Server : {e.Message} \n<i> {e.StackTrace}</i>", LOG_SEVERITY.High, true);
                        return;
                    }

                    this.isLaunchedUMI3D = true;
                    Console.Log("UMI3D Server Launched on : <b>" + UMI3DServer.GetHttpUrl() + "</b> [" + ((!string.IsNullOrEmpty(this.serverSettings.domain)) ? this.serverSettings.domain : "localhost") + "]", LOG_SEVERITY.Comment);

                    PlayAPI.OnUMI3DLaunched();
                }
            }
        }

        /// <summary>
        /// Stop the UMI3D server.
        /// </summary>
        /// <param name="sendError">Send an error if the UMI3D server is not launched.</param>
        public bool StopUMI3D(bool sendError = true)
        {
            if (this.isLaunchedUMI3D)
            {
                this.isLaunchedUMI3D = false;

                AvatarTrackingManager.Instance.ResetAll();

                UMI3DCollaborationServer.Stop();

                Console.Log("UMI3D Server Stopped", LOG_SEVERITY.Comment);

                UMI3DCollaborationServer.Instance.mumbleIp = this.serverSettings.mumbleIp;
                UMI3DCollaborationServer.Instance.mumbleHttpIp = this.serverSettings.mumbleHttpIp;

                PlayAPI.OnUMI3DStopped();

                return true;
            }
            else if (sendError)
            {
                Console.Log("The UMI3D Server is not running.", LOG_SEVERITY.Low);
            }

            return false;
        }

        internal void LogCmdParameters(StringBuilder builder)
        {
            builder.AppendLine($"\t{Launcher.saveExtension} : {this.saveFileName}");
            builder.AppendLine($"\t{Launcher.editor} : {this.lauchAsEditor}");
            builder.AppendLine($"\t{Launcher.import} : {this.importProjectId}, {this.importScenarioName}, {this.lauchAsImport}");
            builder.AppendLine($"\t{Launcher.factory} : {this.factoryUrl}");
            builder.AppendLine($"\t{Launcher.scenario} : {this.openProjectId}, {this.openScenarioId}");
            builder.AppendLine($"\t{Launcher.projectType} : {this.projectType}");
            builder.AppendLine($"\t{Launcher.projectType} : {this.projectType}");
            builder.AppendLine($"\t{Launcher.websocketPort} : {this.ServerWebSocketPort}");
            builder.AppendLine($"\t{Launcher.diffFile} : {this.commandDiffFolder}");
            builder.AppendLine($"\t{Launcher.noDiffs} : {this.noDiffs}");
            builder.AppendLine($"\t{Launcher.logging} : {ActionLog.Logging}");
            builder.AppendLine($"\t{Launcher.loggingTypeFactoryAPI} : {ActionLog.IsNetworkLogs}");
            builder.AppendLine($"\t{Launcher.loggingTypeLocal} : {ActionLog.Logging}");
            builder.AppendLine($"\t{Launcher.factoryExperience} {Launcher.factoryExperience2} |  : {ActionNetworkLog.Experience}");
            builder.AppendLine($"\t{Launcher.factoryVersion} | {Launcher.factoryVersion2} : {ActionNetworkLog.Version}");
            builder.AppendLine($"\t{Launcher.factoryInstance} | {Launcher.factoryInstance2} : {ActionNetworkLog.Instance}");
            builder.AppendLine($"\t{Launcher.factoryUrlLogsApi} | {Launcher.factoryUrlLogsApi2} : {ActionNetworkLog.Url}");
            builder.AppendLine($"\t{Launcher.parametersApiUrl} : {ParametersManager.Instance.Url}");
            builder.AppendLine($"\t{Launcher.metadataApiUrl} : {MetadataManager.Instance.Url}");
            builder.AppendLine($"\t{Launcher.worldControllerUrl} | {Launcher.worldControllerUrl} : {this.serverSettings.worldControllerUrl}");
            builder.AppendLine($"\t{Launcher.worldControllerBrowserUrl} | {Launcher.worldControllerBrowserUrl2} : {this.worldControllerBrowserUrl}");
            builder.AppendLine($"\t{Launcher.worldControllerVirtualPlaceInstanceGuid} | {Launcher.worldControllerVirtualPlaceInstanceGuid2} : {DTMWorldController.VirtualPlaceInstanceGuid}");
            builder.AppendLine($"\t{Launcher.worldControllerOrganizationId} | {Launcher.worldControllerOrganizationId2} : {DTMWorldController.OrganizationId}");
            builder.AppendLine($"\t{Launcher.worldControllerPin} : {this.worldControllerPin}");
            builder.AppendLine($"\t{Launcher.resourcesServerToken} | {Launcher.resourcesServerToken2} : {ResourcesTokenServer}");
            builder.AppendLine($"\t{Launcher.identityToken} : {PortalServicesToken}");
            builder.AppendLine($"\t{Launcher.proxyUrl} : {this.ProxyUrl}");
            builder.AppendLine($"\t{Launcher.distantServer} : {this.distantGUID}");
        }

        #endregion

        #region File

        private static readonly ProfilerMarker closeMarker = new("Intraverse.Back.TwinPlayer.Close");

        /// <summary>
        /// Close the project.
        /// </summary>
        public void Close()
        {
            closeMarker.Begin();

            UnlockFile();

            if (IsFactory())
            {
                if (!HasNotExportedDiffs(out _))
                    DeleteAllDiffsForCurrentSave();
            }
            else
                DeleteAllDiffsForCurrentSave();

            ResetTwin();

            closeMarker.End();
        }

        /// <summary>
        /// Close Dreamtime.
        /// </summary>
        public void CloseDreamtime()
        {
            if (!IsFactory())
                DeleteAllDiffsForCurrentSave();

            this.eraseFolders = true;

            UnlockFile();

            Application.Quit();
        }

        /// <summary>
        /// Save the project.
        /// </summary>
        /// <param name="UISave">The save of the UI.</param>
        public void Save(JsonEntity UISave, Action<string> onSuccess, Action<string> onFailure)
        {
            if (string.IsNullOrEmpty(this.saveFileName))
            {
                Console.Log("Can't Save. Need to Save As", LOG_SEVERITY.Medium);
            }
            else
            {
                SaveAs(this.saveFileName, UISave, onSuccess, onFailure);
            }
        }

        /// <summary>
        /// Save the project.
        /// </summary>
        /// <param name="fileName">The file to save as.</param>
        /// <param name="UISave">The save of the UI.</param>
        public void SaveAs(string fileName, JsonEntity UISave, Action<string> onSuccess, Action<string> onFailure)
        {
            if (this.savingScene)
            {
                Console.Log("The scene is already being saved.", LOG_SEVERITY.Low, true);
                onFailure?.Invoke("The scene is already being saved.");

                return;
            }

            if (!string.IsNullOrEmpty(fileName))
            {
                if (IsFileLocked(fileName))
                {
                    string error = $"Impossible to save.\n<b>{fileName}</b> is already used by another process.";
                    Console.Log(error, LOG_SEVERITY.High, true);
                    onFailure?.Invoke(error);
                    return;
                }

                this.savingScene = true;

                this.twinMemory.UpdateMemoryFromScene(this.root, UISave);

                UnlockFile();

                StartCoroutine(this.dTMInOutCreator.GetWriter().WriteLocalFile(fileName, this.twinMemory, "Saving " + Application.productName, () =>
                {
                    this.saveFileName = fileName;

                    DeleteAllDiffs();

                    string pathToLocalDiff;

                    if (this.factoryAuthenticator.IsConnected())
                        pathToLocalDiff = inetum.unityUtils.systemIO.Path.Combine(this.AppRoot, diffsPath, this.factoryAuthenticator.UrlAsFolder, this.factoryAuthenticator.Id, localDiffPath, diffSaveName);
                    else
                        pathToLocalDiff = inetum.unityUtils.systemIO.Path.Combine(this.AppRoot, diffsPath, localDiffPath, diffSaveName);

                    void onSuccessDiff()
                    {
                        this.savingScene = false;

                        onSuccess?.Invoke(fileName);
                    }

                    void onErrorDiff(string error)
                    {
                        this.savingScene = false;

                        onFailure?.Invoke(error);
                    }

                    if (this.noDiffs)
                        onSuccessDiff();
                    else
                        StartCoroutine(this.dTMInOutCreator.GetWriter().WriteLocalFile(pathToLocalDiff, this.twinMemory, "Creating a Backup", onSuccessDiff, onErrorDiff));
                },
                (string error) =>
                {
                    this.savingScene = false;
                    onFailure?.Invoke(error);
                }));
            }
            else
            {
                Console.Log("The file name is empty when trying to save as.", LOG_SEVERITY.Medium);

                onFailure?.Invoke("The file name is empty when trying to save as.");
            }
        }

        public void SaveDiff(string folderPath, Action onSuccess, Action<string> onFailure)
        {
            if (this.noDiffs)
            {
                onSuccess?.Invoke();
                return;
            }

            string finalPath = inetum.unityUtils.systemIO.Path.Combine(folderPath, this.diffNumber.ToString("0000") + fileExtension[this.projectType] + diffFileExtension);

            try
            {
                TwinMemoryDiff.Instance.UpdateMemory();

                if (TwinMemoryDiff.Instance.HasSomethingToSave())
                {
                    this.savingDiffScene++;

                    this.saveDiffCoroutines.Add(StartCoroutine(this.dTMInOutCreator.GetWriter().WriteDiffLocalFile(finalPath, TwinMemoryDiff.Instance, IsFactory() ? "Saving " + Application.productName : "", () =>
                    {
                        this.savingDiffScene--;
                        onSuccess?.Invoke();
                    }, (str) =>
                    {
                        this.savingDiffScene--;
                        onFailure?.Invoke("Failed to create a diff save.");
                    })));

                    TwinMemoryDiff.Instance.Clean();

                    this.diffNumber++;
                }
                else
                    onSuccess?.Invoke();
            }
            catch
            {
                onFailure?.Invoke("Failed to create a diff save.");
            }
        }

        public IEnumerator SaveLocalDiffEvery()
        {
            if (this.noDiffs)
                yield break;

            string pathToLocalDiffFolder;

            if (this.factoryAuthenticator.IsConnected())
                pathToLocalDiffFolder = inetum.unityUtils.systemIO.Path.Combine(this.AppRoot, diffsPath, this.factoryAuthenticator.UrlAsFolder, this.factoryAuthenticator.Id, localDiffPath);
            else
                pathToLocalDiffFolder = inetum.unityUtils.systemIO.Path.Combine(this.AppRoot, diffsPath, localDiffPath);

            while (true)
            {
                yield return new WaitForSecondsRealtime(this.localDiffCooldown);

                if (!this.savingScene)
                    SaveDiff(pathToLocalDiffFolder, null, null);
            }
        }

        public IEnumerator SaveCommandDiffEvery()
        {
            if (this.noDiffs)
                yield break;

            while (true)
            {
                yield return new WaitForSecondsRealtime(this.localDiffCooldown);

                if (!this.savingScene)
                    SaveDiff(this.commandDiffFolder, null, null);
            }
        }

        private static bool IsFileLocked(string filePath)
        {
            if (!File.Exists(filePath))
                return false;

            try
            {
                FileInfo info = new(filePath);

                using FileStream stream = info.Open(FileMode.Open, FileAccess.Read, FileShare.None);
                stream.Close();
            }
            catch (IOException e) when ((e.HResult & 0x0000FFFF) == 32)
            {
                return true;
            }

            return false;
        }

        public void DeactivateDiffs()
        {
            this.noDiffs = true;
        }

        /// <summary>
        /// Load a project.
        /// </summary>
        /// <param name="fileName">The file to load.</param>
        public void Load(string fileName, ProjectType type = ProjectType.VR, Project project = null, Scenario scenario = null, Action onSuccess = null)
        {
            // TODO : Test if modification
            Dreamtime.Modding.Import.AddonImporter.ResetImporter();

            if (IsSceneLoading())
                return;

            ResetTwin();

            PlayAPI.OnProjectLoadStarted();

            if (project != null && scenario != null)
            {
                this.isLocalSave = false;
                this.projectToSave = project;
                this.scenarioToSave = scenario;
            }

            if (string.IsNullOrEmpty(fileName))
            {
                this.projectType = type;

                void s()
                {
                    LoadStandardConnectors();

                    LoadStandardScene(onSuccess);
                }

                ;

                LoadStandardAssets(s, s);
            }
            else
            {
                void ss()
                {
                    string pathToLocalDiff;

                    if (this.factoryAuthenticator.IsConnected())
                        pathToLocalDiff = inetum.unityUtils.systemIO.Path.Combine(this.AppRoot, diffsPath, this.factoryAuthenticator.UrlAsFolder, this.factoryAuthenticator.Id, localDiffPath, diffSaveName);
                    else
                        pathToLocalDiff = inetum.unityUtils.systemIO.Path.Combine(this.AppRoot, diffsPath, localDiffPath, diffSaveName);

                    if (IsFileLocked(pathToLocalDiff))
                    {
                        Console.Log($"Impossible to load.\n{pathToLocalDiff} is already used by another process", LOG_SEVERITY.High, true);
                        return;
                    }

                    StartCoroutine(this.dTMInOutCreator.GetReader().ReadLocalFile(fileName, (TwinData data) =>
                    {
                        UnlockFile();

                        long fileSize = new FileInfo(fileName).Length;

                        void onSuccessDiff()
                        {
                            this.twinMemory.LoadSceneFromMemory(this.root, data, this.dTMInOutCreator.GetReader());
                            this.saveFileName = fileName;

                            LoadStandardConnectors();

                            onSuccess?.Invoke();
                        }

                        void onErrorDiff(string error)
                        {
                            Console.Log("Couldn't create the backup file", LOG_SEVERITY.High, true);

                            // TODO : Stop loading, something happened.
                            this.saveFileName = "";

                            LoadStandardConnectors();

                            LoadStandardScene(onSuccess);
                        }

                        if (this.noDiffs)
                            onSuccessDiff();
                        else
                            StartCoroutine(CopyFile(fileName, pathToLocalDiff, true, new Progress<long>((progress) => PlayAPI.OnLoadingProgress("Creating a backup", (float)progress / fileSize * 100)), onSuccessDiff, onErrorDiff));
                    },
                    (error) =>
                    {
                        Console.Log(error, LOG_SEVERITY.High, true);

                        // TODO : Stop loading, something happened.
                        this.saveFileName = "";

                        LoadStandardConnectors();

                        LoadStandardScene(onSuccess);
                    }));
                }

                ;

                LoadStandardAssets(ss, ss);
            }
        }

        /// <summary>
        /// Restore the unsaved local file
        /// </summary>
        public void RestoreUnsavedLocalFile()
        {
            if (!HasNotExportedDiffs(out ProjectType type))
                return;

            ResetTwin();

            PlayAPI.OnProjectLoadStarted();

            this.projectType = type;

            string pathToLocalDiff;

            if (this.factoryAuthenticator.IsConnected())
                pathToLocalDiff = inetum.unityUtils.systemIO.Path.Combine(this.AppRoot, diffsPath, this.factoryAuthenticator.UrlAsFolder, this.factoryAuthenticator.Id, localDiffPath, diffSaveName);
            else
                pathToLocalDiff = inetum.unityUtils.systemIO.Path.Combine(this.AppRoot, diffsPath, localDiffPath, diffSaveName);

            if (File.Exists(pathToLocalDiff))
            {
                void s()
                {
                    StartCoroutine(this.dTMInOutCreator.GetReader().ReadLocalFile(pathToLocalDiff, (TwinData data) =>
                    {
                        this.twinMemory.LoadSceneFromMemory(this.root, data, this.dTMInOutCreator.GetReader());
                        this.saveFileName = "";

                        LoadStandardConnectors();
                    },
                    (string error) =>
                    {
                        Console.Log(error, LOG_SEVERITY.High, true);

                        // TODO : Stop loading, something happened.
                        this.saveFileName = "";

                        LoadStandardConnectors();
                    }));
                }

                ;

                LoadStandardAssets(s, s);
            }
            else
            {
                void ss()
                {
                    LoadStandardConnectors();

                    LoadStandardScene();
                }

                ;

                LoadStandardAssets(ss, ss);
            }
        }

        /// <summary>
        /// Delete the unsaved local file
        /// </summary>
        public void DeleteUnsavedLocalFile()
        {
            DeleteAllDiffs(null, null);
        }

        /// <summary>
        /// Return if there are changes to the save file that haven't been saved.
        /// </summary>
        /// <returns></returns>
        public bool HasUnsavedChanges()
        {
            if (!this.isInScene)
                return false;

            TwinMemoryDiff.Instance.UpdateMemory(false);

            if (this.scenarioToSave != null && this.projectToSave != null)
                return TwinMemoryDiff.Instance.HasSomethingToSave();

            return HasNotExportedDiffs(out _) || TwinMemoryDiff.Instance.HasSomethingToSave();
        }

        /// <summary>
        /// Copy the Standard Assets content in the resources folder.
        /// </summary>
        protected void LoadStandardAssets(Action onSuccess, Action onFailure)
        {
            string resourcesDirRoot = inetum.unityUtils.systemIO.Path.Combine(this.AppRoot, resourcesPath);
            string stdDirRoot = inetum.unityUtils.systemIO.Path.Combine(this.AppRoot, stdAssetPath);

            StartCoroutine(CopyDirectoryContent(stdDirRoot, resourcesDirRoot, new string[] { stdAssetConverterPath, stdChangelogPath, stdXRStoriesViewerPath, stdPosePath }, onSuccess, onFailure));
        }

        /// <summary>
        /// Load the standard connectors.
        /// </summary>
        protected void LoadStandardConnectors()
        {
            string connectorType = typeof(PrefabConnector).ToString();
            ConnectorCreator.CreateConnector(connectorType, stdAssetId, "", null);
            connectorType = typeof(HiddenPrefabConnector).ToString();
            ConnectorCreator.CreateConnector(connectorType, stdHiddenAssetId, "", null);
        }

        /// <summary>
        /// Create the standard scene.
        /// </summary>
        protected void LoadStandardScene(Action onSuccess = null)
        {
            SceneNode sceneNode = AbstractAsset.CreateOn<SceneNode>(this.root.gameObject, null, 1);
            SetupSceneNode(sceneNode);

            IAssetConnector connector = (IAssetConnector)ConnectorManager.Instance.GetConnector(stdAssetId);
            StartCoroutine(connector.GetAssets((l) => SetupDirectionalLightInNewScene(l, onSuccess), (WebRequestError error) => UnityEngine.Debug.LogError("Standard Assets Not found on TwinPlayer.LoadStandardScene")));

            IPlmConnector plm_connector = (IPlmConnector)ConnectorManager.Instance.GetConnector(stdHiddenAssetId);
            StartCoroutine(plm_connector.GetProducts((l) => SetUpHandPosePreviewInNewScene(l, onSuccess), (WebRequestError error) => UnityEngine.Debug.LogError("Standard Assets Not found on TwinPlayer.LoadStandardScene")));
        }

        /// <summary>
        /// Setup the Scene Node.
        /// </summary>
        /// <param name="sceneNode"></param>
        public void SetupSceneNode(SceneNode sceneNode)
        {
            List<Type> components = new();

            foreach (AbstractComponent component in sceneNode.Components)
                components.Add(component.GetType());

            if (!components.Contains(typeof(ComponentAmbientSettings)))
                PlayAPI.AddComponent(new AssetComponentInformation("", typeof(ComponentAmbientSettings).ToString()), sceneNode);

            if (!components.Contains(typeof(ComponentSkyboxSettings)))
                PlayAPI.AddComponent(new AssetComponentInformation("", typeof(ComponentSkyboxSettings).ToString()), sceneNode);

            if (!components.Contains(typeof(ComponentAudioSettings)))
                PlayAPI.AddComponent(new AssetComponentInformation("", typeof(ComponentAudioSettings).ToString()), sceneNode);

            if (!components.Contains(typeof(ComponentNavigationMode)))
                PlayAPI.AddComponent(new AssetComponentInformation("", typeof(ComponentNavigationMode).ToString()), sceneNode);
        }

        /// <summary>
        /// Setup the directional light of the standard scene.
        /// </summary>
        /// <param name="lst"></param>
        protected void SetupDirectionalLightInNewScene(List<AssetInformation> lst, Action onSuccess)
        {
            foreach (AssetInformation information in lst)
            {
                if (information.file == "DirectionalLightPrefab")
                {
                    void setAsset(TwinAsset asset)
                    {
                        asset.SetRotation(new Vector3(60, 45, 0));
                        asset.SetPosition(new Vector3(0, 2, 0));
                        PlayAPI.OnProjectLoadFinished(this.projectType);
                        onSuccess?.Invoke();
                    }

                    StartCoroutine(((IAssetConnector)information.connector).LoadAsset(this.root, information, setAsset, null, 2));
                }
            }
        }

        /// <summary>
        /// Instantiate a bsic hand pose preview 
        /// to be used for editing handpose scripatable objects
        /// </summary>
        public void SetUpHandPosePreviewInNewScene(List<ProductInformation> lst, Action onSuccess)
        {
            foreach (ProductInformation information in lst)
            {
                if (information.file == "HandPoseSetterPreview")
                {
                    void setAsset(TwinAsset asset)
                    {
                        asset.SetRotation(Vector3.zero);
                        asset.SetPosition(Vector3.zero);
                        asset.Hide();
                        PlayAPI.OnProjectLoadFinished(this.projectType);
                        onSuccess?.Invoke();
                    }

                    IPlmConnector connector = (IPlmConnector)information.connector;
                    StartCoroutine(connector.LoadProduct(this.root, information, setAsset, null, 2));
                }
            }
        }

        /// <summary>
        /// Utilitary function to copy the content of a directory into another.
        /// Might return an exception (if the path is not found)
        /// </summary>
        /// <param name="path">Dictory to copy.</param>
        /// <param name="dest">Destination.</param>
        private IEnumerator CopyDirectoryContent(string path, string dest, string[] exclude = null, Action onSuccess = null, Action onFailure = null)
        {
            if (!Directory.Exists(path))
            {
                onFailure?.Invoke();
                yield break;
            }

            float timeNextYield = Time.realtimeSinceStartup + timeStuckOnCoroutine;

            //Now Create all of the directories
            foreach (string dirPath in Directory.GetDirectories(path, "*", SearchOption.AllDirectories))
            {
                if ((exclude == null) || (exclude.Length == 0) || exclude.All(excl => (excl.Length == 0) || (path.Length + excl.Length > dirPath.Length) || (dirPath.Substring(path.Length, excl.Length).CompareTo(excl) != 0)))
                {
                    try
                    {
                        Directory.CreateDirectory(dirPath.Replace(path, dest));
                    }
                    catch (UnauthorizedAccessException)
                    {
                        Console.Log("Unauthorized Access to a file while trying to copy it from <b>" + path + "</b> to <b>" + dest + "</b>. Please launch " + Application.productName + " again.", LOG_SEVERITY.High, true);
                    }
                    catch (Exception e)
                    {
                        Console.Log($"Failed to copy content from <b>{path}</b> to <b>{dest}</b>.\n<i>{e.StackTrace}</i>", LOG_SEVERITY.Medium, true);
                    }
                }
            }

            if (Time.realtimeSinceStartup >= timeNextYield)
            {
                yield return null;

                timeNextYield = Time.realtimeSinceStartup + timeStuckOnCoroutine;
            }

            List<string> files = Directory.GetFiles(path, "*.*", SearchOption.AllDirectories).Where(newPath => (exclude == null) || (exclude.Length == 0) || exclude.All(excl => (excl.Length == 0) || (path.Length + excl.Length > newPath.Length) || (newPath.Substring(path.Length, excl.Length).CompareTo(excl) != 0))).ToList();
            int i = 0;

            //Copy all the files & Replaces any files with the same name
            foreach (string newPath in files)
            {
                i++;

                if (Time.realtimeSinceStartup >= timeNextYield)
                {
                    yield return null;

                    PlayAPI.OnLoadingProgress("Copying " + Application.productName + " Standard Assets", (float)i / files.Count * 100);

                    timeNextYield = Time.realtimeSinceStartup + timeStuckOnCoroutine;
                }

                try
                {
                    File.Copy(newPath, newPath.Replace(path, dest), true);
                }
                catch (UnauthorizedAccessException)
                {
                    Console.Log("Unauthorized Access to a file while trying to copy it from <b>" + path + "</b> to <b>" + dest + "</b>. Please launch " + Application.productName + " again.", LOG_SEVERITY.High, true);
                }
                catch (Exception e)
                {
                    Console.Log($"Failed to copy content from <b>{path}</b> to <b>{dest}</b>.\n<i>{e.StackTrace}</i>", LOG_SEVERITY.Medium, true);
                }
            }

            onSuccess?.Invoke();
        }

        /// <summary>
        /// Erase the integrity of the directory.
        /// </summary>
        /// <param name="path">Directory to clean.</param>
        private void CleanDirectory(string path)
        {
            if (!Directory.Exists(path))
                Directory.CreateDirectory(path);
            else
            {
                DeleteDirectory(path);
            }
        }

        private bool DeleteDirectory(string path)
        {
            bool deleteSucces = true;
            foreach (string newPath in Directory.GetFiles(path, "*.*", SearchOption.TopDirectoryOnly))
            {
                if (newPath.EndsWith(".dll"))
                {
                    deleteSucces = false;
                    continue;
                }

                try
                {
                    File.Delete(newPath);
                }
                catch (IOException err)
                {
                    Console.Log("Impossible to clean .dtm data if the c# project is opened in Visual Studio.\n<i>" + err.StackTrace + "</i>", LOG_SEVERITY.High, true);
                    return false;
                }
                catch (Exception e)
                {
                    Console.Log($"Failed to delete file <b>{newPath}</b>.\n<i>{e.StackTrace}</i>", LOG_SEVERITY.Medium, true);
                    deleteSucces = false;
                }
            }

            foreach (string newPath in Directory.GetDirectories(path, "*", SearchOption.TopDirectoryOnly))
            {
                bool dicSucces = DeleteDirectory(newPath);
                if (dicSucces)
                {
                    try
                    {
                        Directory.Delete(newPath, true);
                    }
                    catch (IOException err)
                    {
                        Console.Log("Impossible to clean .dtm data if the c# project is opened in Visual Studio.\n<i>" + err.StackTrace + "</i>", LOG_SEVERITY.High, true);
                        dicSucces = false;
                    }
                    catch (Exception e)
                    {
                        Console.Log($"Failed to delete folder <b>{newPath}</b>.\n<i>{e.StackTrace}</i>", LOG_SEVERITY.Medium, true);
                        dicSucces = false;
                    }
                }

                deleteSucces &= dicSucces;
            }

            return deleteSucces;
        }

        /// <summary>
        /// Get the path of a project template.
        /// </summary>
        /// <param name="templateId">Id of the template.</param>
        /// <returns>Path of the project template.</returns>
        public string GetTemplatePath(string templateId)
        {
            if (templateId != null)
            {
                string templatesRoot = inetum.unityUtils.systemIO.Path.Combine(this.AppRoot, templatesPath);

                foreach (string ext in this.dTMInOutCreator.GetReader().SupportedExtension)
                {
                    string path = inetum.unityUtils.systemIO.Path.Combine(templatesRoot, templateId + "." + ext);

                    if (File.Exists(path))
                        return path;
                }
            }

            return null;
        }

        private void LockFile(string path)
        {
            if (this.fileLock != null)
                UnlockFile();

            try
            {
                this.fileLock = new FileStream(path, FileMode.Open);
            }
            catch { }
        }

        private void UnlockFile()
        {
            try
            {
                this.fileLock?.Close();
            }
            catch { }

            this.fileLock = null;
        }

        public static IEnumerator CopyFile(string path, string copyPath, bool overwrite, IProgress<long> progress, Action onSuccess, Action<string> onFailure, float nextTimeCheck = -1f)
        {
            if (!File.Exists(path))
            {
                onFailure?.Invoke("Path <b>" + path + "</b> doesn't exist.");

                yield break;
            }

            long fileLength = new FileInfo(path).Length;
            long count = 0;

            if (!Directory.Exists(Path.GetDirectoryName(copyPath)))
                Directory.CreateDirectory(Path.GetDirectoryName(copyPath));

            if (nextTimeCheck == -1f)
                nextTimeCheck = Time.realtimeSinceStartup + TwinPlayer.timeStuckOnCoroutine;

            using (FileStream fs = File.Create(copyPath))
            using (BinaryWriter writer = new(fs))
            using (FileStream stream = File.Open(path, FileMode.Open))
            {
                byte[] bytes = new byte[2048];
                int numbytes;
                while ((numbytes = stream.Read(bytes, 0, 2048)) > 0)
                {
                    writer.Write(bytes, 0, numbytes);

                    count += numbytes;

                    if (Time.realtimeSinceStartup >= nextTimeCheck)
                    {
                        progress.Report(count);

                        yield return null;

                        nextTimeCheck = Time.realtimeSinceStartup + TwinPlayer.timeStuckOnCoroutine;
                    }
                }
            }

            onSuccess?.Invoke();
        }

        public void GetCurrentDTMSaveFile(string loadingMessage, JsonEntity uiSave, Action<byte[]> onSuccess, Action<string> onError)
        {
            try
            {
                this.twinMemory.UpdateMemoryFromScene(this.root, uiSave);
            }
            catch (Exception e)
            {
                onError?.Invoke(e.Message);
                return;
            }

            StartCoroutine(this.dTMInOutCreator.GetWriter().WriteFileAsBytes(this.twinMemory, loadingMessage, onSuccess, onError));
        }

        public void GetCurrentDTMSaveFile(string loadingMessage, JsonEntity uiSave, Action<FileListToUpload> onSuccess, Action<string> onError)
        {
            try
            {
                this.twinMemory.UpdateMemoryFromScene(this.root, uiSave);
            }
            catch (Exception e)
            {
                onError?.Invoke(e.Message);
                return;
            }

            StartCoroutine(this.dTMInOutCreator.GetWriter().WritePathsForFactory(this.twinMemory, loadingMessage, onSuccess, onError));
        }

        #endregion

        #region Factory Related

        public bool IsFactory()
        {
            return !this.isLocalSave;
        }

        public bool IsConnected()
        {
            return this.factoryAuthenticator.IsConnected();
        }

        public void Register(string url, string email, string username, string password, Action success, Action failure)
        {
            void s() { /*PlayAPI.OnFactoryRegisterSuccess();*/ success?.Invoke(); StartCoroutine(CheckForLicense()); }

            void f() { /*PlayAPI.OnFactoryRegisterFailure();*/ failure?.Invoke(); }

            StartCoroutine(this.factoryAuthenticator.Register(url, email, username, password, s, f));
        }

        public void Authenticate(string url, string username, string password, Action success, Action failure)
        {
            void s() { success?.Invoke(); StartCoroutine(CheckForLicense()); }

            void f() { PlayAPI.OnFactoryAuthenticationFailure(); failure?.Invoke(); }

            StartCoroutine(this.factoryAuthenticator.Authenticate(url, username, password, s, f));
        }

        public void Authenticate(string username)
        {
            this.factoryAuthenticator.Authenticate(username);
            StartCoroutine(CheckForLicense());
        }

        public void GetPublicKey(Action<string> onSuccess, Action<string> onFailure)
        {
            this.factoryAuthenticator.GetPublicKey(onSuccess, onFailure);
        }

        public void GetLicense(Action<string> onSuccess, Action<string> onFailure)
        {
            this.factoryAuthenticator.GetLicense(onSuccess, onFailure);
        }

        public void GetProjectList(Action<List<Project>> success, Action<string> failure)
        {
            void s(List<Project> projects)
            {
                foreach (Project project in projects)
                {
                    ProcessScenarioListForDiffs(project, project.scenarios);

                    project.UpdateLastModification();
                }

                success?.Invoke(projects);
            }

            ;

            this.factoryAuthenticator.GetProjectList(s, failure);
        }

        public void GetScenarioList(Project project, Action<List<Scenario>> success, Action<string> failure)
        {
            void s(List<Scenario> lst)
            {
                ProcessScenarioListForDiffs(project, lst);

                success?.Invoke(lst);
            }

            ;

            this.factoryAuthenticator.GetScenarioList(project, s, failure);
        }

        private void ProcessScenarioListForDiffs(Project project, List<Scenario> lst)
        {
            string pathToProject = inetum.unityUtils.systemIO.Path.Combine(this.AppRoot, diffsPath, this.factoryAuthenticator.UrlAsFolder, this.factoryAuthenticator.Id, project.name);

            if (Directory.Exists(pathToProject))
            {
                List<string> directories = Directory.GetDirectories(pathToProject).ToList().ConvertAll(x => new DirectoryInfo(x).Name);
                List<string> scenarioNames = lst.ConvertAll(x => x.name);

                foreach (string directory in directories)
                {
                    DateTime creation = DateTime.MaxValue;
                    DateTime modification = DateTime.MinValue;
                    DateTime temp;

                    List<string> versions = new();

                    foreach (string version in Directory.GetDirectories(inetum.unityUtils.systemIO.Path.Combine(pathToProject, directory)))
                    {
                        versions.Add(new DirectoryInfo(version).Name);
                        foreach (string diffFile in Directory.GetFiles(version))
                        {
                            temp = File.GetLastWriteTime(diffFile);
                            if (temp < creation)
                                creation = temp;

                            if (temp > modification)
                                modification = temp;
                        }
                    }

                    if (!scenarioNames.Contains(directory))
                    {
                        Scenario scenario = new(project, directory, null, modification, creation, "");

                        foreach (string v in versions)
                            scenario.versions.Add((v, null));

                        scenario.isLocalOnly = true;

                        scenario.CheckLastVersion();

                        lst.Add(scenario);
                    }
                    else
                    {
                        Scenario scenario = lst[scenarioNames.IndexOf(directory)];
                        scenario.lastModification = modification;
                    }
                }
            }
        }

        public void GetAddonList(Action<List<Addon.AddonMemory>> success, Action<string> failure)
        {
            Action<List<Addon>> s = addons =>
            {
                List<Addon.AddonMemory> memories = GetAddonsInScene();
                memories.ForEach(a => a.selected = a.alreadyInScene);

                IEnumerable<Addon.AddonMemory> local = Dreamtime.Modding.Import.AddonImporter.GetAddonInTmp().Except(memories);
                memories.AddRange(local);
                List<Addon.AddonMemory> factory = addons.SelectMany(a => a.versions.Select(v => new Addon.AddonMemory() { addon = a, version = v, local = false, locked = false, selected = false })).Except(memories).ToList();
                memories.AddRange(factory);
                success.Invoke(memories);
            };
            this.factoryAuthenticator.GetAddonList(s, failure);
        }

        public void GetAddon(Addon.AddonMemory addon, Action success, Action<string> failure)
        {
            if (addon.local)
            {
                addon.localPath = Dreamtime.Modding.Import.AddonImporter.DownloadFileInTmp(addon);
                success?.Invoke();
            }
            else
            {

                Action<byte[]> s = (b) =>
                {

                    addon.localPath = Dreamtime.Modding.Import.AddonImporter.DownloadFileInTmp(b);
                    if (addon.localPath == null)
                        failure.Invoke("File is not an addon");
                    else
                        success?.Invoke();

                };

                this.factoryAuthenticator.GetAddon(addon, s, failure);
            }
        }

        public void LoadScenario(Project project, Scenario scenario, Action<string> onFailure)
        {
            if (IsSceneLoading())
            {
                onFailure?.Invoke("A Scene is already being loaded.");

                return;
            }

            this.loadingScene = true;

            Factory.Version v = scenario.GetLastVersion();
            v ??= new Factory.Version(1);

            string pathToScenario = inetum.unityUtils.systemIO.Path.Combine(this.AppRoot, diffsPath, this.factoryAuthenticator.UrlAsFolder, this.factoryAuthenticator.Id, project.name, scenario.name);
            string pathToScenarioVersion = inetum.unityUtils.systemIO.Path.Combine(pathToScenario, v.ToString());
            string pathToScenarioVersionSave = inetum.unityUtils.systemIO.Path.Combine(pathToScenarioVersion, diffSaveName);

            if (HasNotExportedDiffs(project, scenario, out ProjectType diffType) && !this.noDiffs)
            {
                try
                {
                    if (File.Exists(pathToScenarioVersionSave))
                    {
                        ResetTwin();

                        PlayAPI.OnProjectLoadStarted();

                        this.isLocalSave = false;
                        this.projectToSave = project;
                        this.scenarioToSave = scenario;

                        void s()
                        {
                            UnlockFile();

                            StartCoroutine(this.dTMInOutCreator.GetReader().ReadLocalFile(pathToScenarioVersionSave, (TwinData data) =>
                            {
                                this.twinMemory.LoadSceneFromMemory(this.root, data, this.dTMInOutCreator.GetReader());

                                LoadStandardConnectors();

                                LockFile(pathToScenarioVersionSave);
                            },
                            (string error) =>
                            {
                                // TODO : Stop loading, something happened.

                                LoadStandardConnectors();
                            }));
                        }

                        ;

                        LoadStandardAssets(s, s);
                    }
                    else
                    {
                        this.loadingScene = false;

                        Load(null, diffType, project, scenario);
                    }
                }
                catch (Exception)
                {
                    Console.Log($"Couldn't load a scenario with local saves. Contact a " + Application.productName + " Expert.\n<i>{e.StackTrace}</i>", LOG_SEVERITY.High, true);

                    onFailure?.Invoke("Couldn't load a scenario with local saves. Contact a " + Application.productName + " Expert.");
                }
            }
            else
            {
                this.factoryAuthenticator.DownloadScenario(project, scenario, scenario.lastVersion.Item2, (byte[] data) =>
                {
                    try
                    {
                        ResetTwin();

                        PlayAPI.OnProjectLoadStarted();

                        this.isLocalSave = false;
                        this.projectToSave = project;
                        this.scenarioToSave = scenario;

                        void ss()
                        {
                            UnlockFile();

                            StartCoroutine(this.dTMInOutCreator.GetReader().ReadFile(data, (TwinData d) =>
                            {
                                if (!this.noDiffs)
                                {
                                    Directory.CreateDirectory(Path.GetDirectoryName(pathToScenarioVersionSave));
                                    File.WriteAllBytes(pathToScenarioVersionSave, data);
                                }

                                this.twinMemory.LoadSceneFromMemory(this.root, d, this.dTMInOutCreator.GetReader());

                                LoadStandardConnectors();

                                LockFile(pathToScenarioVersionSave);
                            },
                            (string error) =>
                            {
                                // TODO : Stop loading, something happened.

                                LoadStandardConnectors();
                            }));
                        }

                        LoadStandardAssets(ss, ss);
                    }
                    catch (Exception)
                    {
                        Console.Log($"Couldn't load a scenario after downloading it. Contact a " + Application.productName + " Expert.\n<i>{e.StackTrace}</i>", LOG_SEVERITY.High, true);

                        onFailure?.Invoke("Couldn't load a scenario after downloading it. Contact a " + Application.productName + " Expert.");
                    }
                },
                (string str) =>
                {
                    if (!(str.Contains("abort") || str.Contains("Abort")))
                        Console.Log($"Failed to load a scenario : <b>{str}</b>", LOG_SEVERITY.Medium);

                    onFailure?.Invoke(str);

                    this.loadingScene = false;
                });
            }
        }

        public void NewScenario(Project project, string scenarioName, ProjectType type, List<Addon.AddonMemory> addonsToAdd, Action onSuccess, Action<string> onFailure)
        {
            if (IsSceneLoading())
            {
                onFailure?.Invoke("A Scene is already being loaded.");

                return;
            }

            this.factoryAuthenticator.GetScenarioList(project, (List<Scenario> scenarioToSave) =>
            {
                foreach (Scenario scenario in scenarioToSave)
                    if (scenario.name.CompareTo(scenarioName) == 0)
                    {
                        Console.Log($"The scenario name <b>{scenarioName}</b> entered while creating a new scenario is already taken.", LOG_SEVERITY.Low);
                        onFailure?.Invoke("This name is already taken. Please choose another one.");
                        return;
                    }

                UnityEngine.Debug.LogError("Scenario : loader version not set");
                Load(null, type, project, new Scenario(project, scenarioName, null, DateTime.Now, DateTime.Now, ""), onSuccess);
            }, onFailure);
        }

        public void SaveScenario(Action onSuccess, Action<string> onFailure)
        {
            if (this.savingScene)
            {
                onFailure?.Invoke("The scene is already being saved.");

                return;
            }

            this.savingScene = true;

            Factory.Version v = this.scenarioToSave.GetLastVersion() ?? new Factory.Version(1);
            string pathToScenario = inetum.unityUtils.systemIO.Path.Combine(this.AppRoot, diffsPath, this.factoryAuthenticator.UrlAsFolder, this.factoryAuthenticator.Id, this.projectToSave.name, this.scenarioToSave.name);
            string pathToScenarioVersion = inetum.unityUtils.systemIO.Path.Combine(pathToScenario, v.ToString());

            try
            {
                SaveDiff(pathToScenarioVersion, onSuccess, onFailure);
            }
            catch (Exception)
            {
                Console.Log($"Couldn't save the modifications to <b>{pathToScenarioVersion}</b>. Contact a " + Application.productName + " expert.\n<i>{e.StackTrace}</i>", LOG_SEVERITY.Medium, true);

                onFailure?.Invoke($"Couldn't save the modifications to {pathToScenarioVersion}. Contact a " + Application.productName + " expert.");
            }

            this.savingScene = false;
        }

        public void ExportToFactory(/*string version, */JsonEntity UISave, Action onSuccess, Action<string> onFailure)
        {
            if (this.savingScene)
            {
                onFailure?.Invoke("The scene is already being saved.");

                return;
            }

            /*Factory.Version v = Scenario.toVersion(version);

            if (v == null)
            {
                Console.Log("The version entered while saving a scenario had an error while parsing version.", LOG_SEVERITY.High);
                onFailure?.Invoke("The version is not correct.");
                return;

            Factory.Version lastScenarioVersion = scenarioToSave.GetLastVersion();

            if (lastScenarioVersion != null && v <= lastScenarioVersion)
            {
                Console.Log("The version entered is too low compared to the last version (" + lastScenarioVersion.ToString() + ").", LOG_SEVERITY.High);
                onFailure?.Invoke("The version should be higher than " + lastScenarioVersion.ToString() + ".");
                return;
            }*/

            Factory.Version v = this.scenarioToSave.GetLastVersion();
            if (v == null)
                v = new Factory.Version(1);
            else
                v.build++;
            /*
            foreach(string scenarioVersion in scenarioToSave.versions)
                if (v.ToString().CompareTo(scenarioVersion) == 0)
                {
                    Console.Log("The version of the scenario already exists.", LOG_SEVERITY.High);
                    onFailure?.Invoke("The version already exists.");
                    return;
                }
            */

            try
            {
                this.twinMemory.UpdateMemoryFromScene(this.root, UISave);
            }
            catch (Exception e)
            {
                Console.Log("Couldn't export to factory.\n<i>" + e.StackTrace + "</i>", LOG_SEVERITY.Medium, true);
                onFailure?.Invoke("Couldn't export to factory.");

                return;
            }

            StartCoroutine(this.dTMInOutCreator.GetWriter().WritePathsForFactory(this.twinMemory, "Creating the " + Application.productName + " save to send", (data) =>
            {
                if (data == null)
                {
                    Console.Log("The DTM Parser encountered a problem.", LOG_SEVERITY.High);
                    onFailure?.Invoke("There was a problem during the parsing of DTM file.");
                    return;
                }

                void s(int scenarioId, int versionId)
                {
                    try
                    {
                        UnlockFile();

                        if (!this.projectToSave.scenarios.Contains(this.scenarioToSave))
                            this.projectToSave.scenarios.Add(this.scenarioToSave);

                        DeleteAllDiffs(this.projectToSave, this.scenarioToSave);

                        this.scenarioToSave.lastVersion = (v.ToString(), versionId);
                        this.scenarioToSave.versions.Add((v.ToString(), versionId));

                        string pathToScenario = inetum.unityUtils.systemIO.Path.Combine(this.AppRoot, diffsPath, this.factoryAuthenticator.UrlAsFolder, this.factoryAuthenticator.Id, this.projectToSave.name, this.scenarioToSave.name);
                        string pathToScenarioVersion = inetum.unityUtils.systemIO.Path.Combine(pathToScenario, v.ToString());
                        string pathToScenarioVersionSave = inetum.unityUtils.systemIO.Path.Combine(pathToScenarioVersion, diffSaveName);

                        void onSuccessDiff()
                        {
                            LockFile(pathToScenarioVersionSave);

                            this.savingScene = false;

                            onSuccess?.Invoke();
                        }

                        void onErrorDiff(string error)
                        {
                            this.savingScene = false;

                            onFailure?.Invoke(error);
                        }

                        if (this.noDiffs)
                            onSuccessDiff();
                        else
                            StartCoroutine(this.dTMInOutCreator.GetWriter().WriteLocalFile(pathToScenarioVersionSave, this.twinMemory, "Creating a Backup", onSuccessDiff, onErrorDiff));
                    }
                    catch (Exception e)
                    {
                        this.savingScene = false;

                        Console.Log($"Error while writing file <b>{inetum.unityUtils.systemIO.Path.Combine(this.AppRoot, diffsPath, this.factoryAuthenticator.UrlAsFolder, this.factoryAuthenticator.Id, this.projectToSave.name, this.scenarioToSave.name, v.ToString(), diffSaveName)}</b>\n<i>{e.StackTrace}</i>", LOG_SEVERITY.Medium);

                        onFailure?.Invoke("Error while writing file " + inetum.unityUtils.systemIO.Path.Combine(this.AppRoot, diffsPath, this.factoryAuthenticator.UrlAsFolder, this.factoryAuthenticator.Id, this.projectToSave.name, this.scenarioToSave.name, v.ToString(), diffSaveName));
                    }
                }

                void f(string str)
                {
                    this.savingScene = false;

                    onFailure?.Invoke(str);
                }

                this.savingScene = true;

                this.factoryAuthenticator.UploadScenario(this.projectToSave, this.scenarioToSave, v, data, s, f);
            },
            (error) =>
            {
                Console.Log("The DTM Parser encountered a problem.", LOG_SEVERITY.High);
                onFailure?.Invoke("There was a problem during the parsing of DTM file.");
                return;
            }));
        }

        public void SaveAsScenario(string scenarioName, /*string version, */JsonEntity UISave, Action onSuccess, Action<string> onFailure)
        {
            if (this.savingScene)
            {
                onFailure?.Invoke("The scene is already being saved.");
                return;
            }

            /*Factory.Version v = Scenario.toVersion(version);

            if (v == null)
            {
                Console.Log("The version entered while saving a scenario had an error while parsing version.", LOG_SEVERITY.High);
                onFailure?.Invoke("The version is not correct.");
                return;

            Factory.Version lastScenarioVersion = scenarioToSave.GetLastVersion();

            if (lastScenarioVersion != null && v <= lastScenarioVersion)
            {
                Console.Log("The version entered is too low compared to the last version (" + lastScenarioVersion.ToString() + ").", LOG_SEVERITY.High);
                onFailure?.Invoke("The version should be higher than " + lastScenarioVersion.ToString() + ".");
                return;
            }*/

            this.factoryAuthenticator.GetScenarioList(this.projectToSave, (List<Scenario> ss) =>
            {
                foreach (Scenario scenario in ss)
                    if (scenario.name.CompareTo(scenarioName) == 0)
                    {
                        Console.Log($"The scenario name <b>{scenarioName}</b> entered while saving as a new scenario is already taken.", LOG_SEVERITY.Low);
                        onFailure?.Invoke("This name is already taken. Please choose another one.");
                        return;
                    }

                UnityEngine.Debug.LogError("Scenario : loader version not set");
                Scenario scenar = new(this.projectToSave, scenarioName, null, DateTime.Now, DateTime.Now, "");

                Factory.Version v = new(1);

                /*
                foreach(string scenarioVersion in scenarioToSave.versions)
                    if (v.ToString().CompareTo(scenarioVersion) == 0)
                    {
                        Console.Log("The version of the scenario already exists.", LOG_SEVERITY.High);
                        onFailure?.Invoke("The version already exists.");
                        return;
                    }
                */

                try
                {
                    this.twinMemory.UpdateMemoryFromScene(this.root, UISave);
                }
                catch (Exception)
                {
                    onFailure?.Invoke("Couldn't save.");

                    return;
                }

                StartCoroutine(this.dTMInOutCreator.GetWriter().WritePathsForFactory(this.twinMemory, "Creating the " + Application.productName + " save to send", (data) =>
                {
                    if (data == null)
                    {
                        Console.Log("The DTM Parser encountered a problem.", LOG_SEVERITY.High);
                        onFailure?.Invoke("There was a problem during the parsing of DTM file.");
                        return;
                    }

                    void s(int scenarioId, int versionId)
                    {
                        try
                        {
                            UnlockFile();

                            DeleteAllDiffsForCurrentSave();

                            this.scenarioToSave = scenar;
                            this.scenarioToSave.scenarioId = scenarioId;
                            this.scenarioToSave.lastVersion = (v.ToString(), versionId);
                            this.scenarioToSave.versions.Add((v.ToString(), versionId));
                            this.projectToSave.scenarios.Add(scenar);

                            string pathToScenario = inetum.unityUtils.systemIO.Path.Combine(this.AppRoot, diffsPath, this.factoryAuthenticator.UrlAsFolder, this.factoryAuthenticator.Id, this.projectToSave.name, this.scenarioToSave.name);
                            string pathToScenarioVersion = inetum.unityUtils.systemIO.Path.Combine(pathToScenario, v.ToString());
                            string pathToScenarioVersionSave = inetum.unityUtils.systemIO.Path.Combine(pathToScenarioVersion, diffSaveName);

                            void onSuccessDiff()
                            {
                                LockFile(pathToScenarioVersionSave);

                                this.savingScene = false;

                                onSuccess?.Invoke();
                            }

                            void onErrorDiff(string error)
                            {
                                this.savingScene = false;

                                onFailure?.Invoke(error);
                            }

                            if (this.noDiffs)
                                onSuccessDiff();
                            else
                                StartCoroutine(this.dTMInOutCreator.GetWriter().WriteLocalFile(pathToScenarioVersionSave, this.twinMemory, "Creating a Backup", onSuccessDiff, onErrorDiff));
                        }
                        catch (Exception e)
                        {
                            this.savingScene = false;

                            Console.Log($"Error while writing file <b>{inetum.unityUtils.systemIO.Path.Combine(this.AppRoot, diffsPath, this.factoryAuthenticator.UrlAsFolder, this.factoryAuthenticator.Id, this.projectToSave.name, this.scenarioToSave.name, v.ToString(), diffSaveName)}</b>\n<i>{e.StackTrace}</i>", LOG_SEVERITY.Medium);

                            onFailure?.Invoke("Error while writing file " + inetum.unityUtils.systemIO.Path.Combine(this.AppRoot, diffsPath, this.factoryAuthenticator.UrlAsFolder, this.factoryAuthenticator.Id, this.projectToSave.name, this.scenarioToSave.name, v.ToString(), diffSaveName));
                        }
                    }

                    void f(string str)
                    {
                        this.savingScene = false;

                        onFailure?.Invoke(str);
                    }

                    this.savingScene = true;

                    this.factoryAuthenticator.UploadScenario(this.projectToSave, scenar, v, data, s, f);
                },
                (error) =>
                {
                    onFailure?.Invoke("Couldn't save.");

                    return;
                }));
            }, onFailure);
        }

        public void ImportScenario(Project project, string scenarioName, /*string version,*/ string path, Action onSuccess, Action<string> onFailure)
        {
            this.factoryAuthenticator.GetScenarioList(project, (List<Scenario> scenarioToSave) =>
            {
                foreach (Scenario scenario in scenarioToSave)
                    if (scenario.name.CompareTo(scenarioName) == 0)
                    {
                        Console.Log($"The scenario name <b>{scenarioName}</b> entered while creating a new scenario is already taken.", LOG_SEVERITY.Low);
                        onFailure?.Invoke("This name is already taken. Please choose another one.");
                        return;
                    }

                /*
                Factory.Version v = Scenario.toVersion(version);

                if (v == null)
                {
                    Console.Log("The version entered while importing a scenario had an error while parsing version.", LOG_SEVERITY.High);
                    onFailure?.Invoke("The version is not correct.");
                    return;
                }
                */

                Factory.Version v = new(1);
                ResetTwin();
                try
                {
                    Scenario s = new(project, scenarioName, null, DateTime.Now, DateTime.Now, "");
                    this.factoryAuthenticator.UploadScenario(project, s, v, path, (int scenarioId, int versionId) =>
                    {
                        s.scenarioId = scenarioId;
                        s.lastVersion = (v.ToString(), versionId);
                        s.versions.Add((v.ToString(), versionId));

                        project?.scenarios?.Add(s);
                        onSuccess?.Invoke();
                    }, onFailure);
                }
                catch (Exception e)
                {
                    Console.Log($"Error while reading file and uploading the file to the factory : <b>{e.Message}</b>", LOG_SEVERITY.High);
                    onFailure?.Invoke("Error while reading file and uploading the file to the factory : " + e.Message);
                }
            }, onFailure);
        }

        public void ImportScenario(Project project, Scenario scenario, string path, Action onSuccess, Action<string> onFailure)
        {
            Factory.Version v = scenario.GetLastVersion();
            if (v == null)
                v = new Factory.Version(1);
            else
                v = new Factory.Version(v.major + 1);

            ResetTwin();
            try
            {
                this.factoryAuthenticator.UploadScenario(project, scenario, v, path, (int scenarioId, int versionId) =>
                {
                    scenario.scenarioId = scenarioId;
                    scenario.lastVersion = (v.ToString(), versionId);
                    scenario.versions.Add((v.ToString(), versionId));

                    onSuccess?.Invoke();
                }, onFailure);
            }
            catch (Exception e)
            {
                Console.Log($"Error while reading file and uploading the file to the factory : <b>{e.Message}</b>", LOG_SEVERITY.High);
                onFailure?.Invoke("Error while reading file and uploading the file to the factory : " + e.Message);
            }
        }

        public bool HasNotExportedDiffs(out ProjectType diffType)
        {
            diffType = ProjectType.VR;

            if (this.commandDiffFolder != null)
                return true;

            return HasNotExportedDiffs(this.projectToSave, this.scenarioToSave, out diffType);
        }

        public bool HasNotExportedDiffs(Project project, Scenario scenario, out ProjectType diffType)
        {
            diffType = ProjectType.VR;

            if (this.noDiffs)
                return false;

            if (project == null && scenario == null)
            {
                string pathToLocalDiffFolder;

                if (this.factoryAuthenticator.IsConnected())
                    pathToLocalDiffFolder = inetum.unityUtils.systemIO.Path.Combine(this.AppRoot, diffsPath, this.factoryAuthenticator.UrlAsFolder, this.factoryAuthenticator.Id, localDiffPath);
                else
                    pathToLocalDiffFolder = inetum.unityUtils.systemIO.Path.Combine(this.AppRoot, diffsPath, localDiffPath);

                if (Directory.Exists(pathToLocalDiffFolder))
                {
                    List<string> lstFiles = Directory.GetFiles(pathToLocalDiffFolder).Where(s => !s.Contains(diffSaveName)).ToList();

                    if (lstFiles.Count > 0)
                    {
                        foreach (KeyValuePair<ProjectType, string> pair in fileExtension)
                        {
                            if (lstFiles[0].EndsWith(pair.Value + diffFileExtension))
                            {
                                diffType = pair.Key;

                                break;
                            }
                        }

                        return true;
                    }
                    else
                        return false;
                }
                else
                    return false;
            }
            else if (project == null || scenario == null)
                return false;
            else
            {
                Factory.Version v = scenario.GetLastVersion() ?? new Factory.Version(1);
                string pathToScenario = inetum.unityUtils.systemIO.Path.Combine(this.AppRoot, diffsPath, this.factoryAuthenticator.UrlAsFolder, this.factoryAuthenticator.Id, project.name, scenario.name);
                string pathToScenarioVersion = inetum.unityUtils.systemIO.Path.Combine(pathToScenario, v.ToString());

                if (Directory.Exists(pathToScenarioVersion))
                {
                    List<string> lstFiles = Directory.GetFiles(pathToScenarioVersion).Where(s => !s.Contains(diffSaveName)).ToList();

                    if (lstFiles.Count > 0)
                    {
                        foreach (KeyValuePair<ProjectType, string> pair in fileExtension)
                        {
                            if (lstFiles[0].EndsWith(pair.Value + diffFileExtension))
                            {
                                diffType = pair.Key;

                                break;
                            }
                        }

                        return true;
                    }
                    else
                        return false;
                }
                else
                    return false;
            }
        }

        public void DeleteAllDiffsForCurrentSave()
        {
            DeleteAllDiffs(this.projectToSave, this.scenarioToSave);
        }

        public void DeleteAllDiffs(Project project = null, Scenario scenario = null)
        {
            string pathToDiffs = inetum.unityUtils.systemIO.Path.Combine(this.AppRoot, diffsPath);

            this.dTMInOutCreator?.GetWriter()?.CloseAllStreams();

            try
            {
                foreach (Coroutine coroutine in this.saveDiffCoroutines)
                    if (coroutine != null)
                        StopCoroutine(coroutine);
            }
            catch (Exception) { }

            this.saveDiffCoroutines.Clear();
            this.savingDiffScene = 0;

            if (project == null || scenario == null)
            {
                string pathToLocalDiffFolder;

                if (this.factoryAuthenticator.IsConnected())
                    pathToLocalDiffFolder = inetum.unityUtils.systemIO.Path.Combine(pathToDiffs, this.factoryAuthenticator.UrlAsFolder, this.factoryAuthenticator.Id, localDiffPath);
                else
                    pathToLocalDiffFolder = inetum.unityUtils.systemIO.Path.Combine(pathToDiffs, localDiffPath);

                if (Directory.Exists(pathToLocalDiffFolder))
                {
                    Directory.Delete(pathToLocalDiffFolder, true);

                    if (Directory.GetDirectories(pathToDiffs).Length == 0)
                        Directory.Delete(pathToDiffs);
                }
            }
            else
            {
                string pathToUrl = inetum.unityUtils.systemIO.Path.Combine(pathToDiffs, this.factoryAuthenticator.UrlAsFolder);
                string pathToUser = inetum.unityUtils.systemIO.Path.Combine(pathToUrl, this.factoryAuthenticator.Id);
                string pathToProject = inetum.unityUtils.systemIO.Path.Combine(pathToUser, project.name);
                string pathToScenario = inetum.unityUtils.systemIO.Path.Combine(pathToProject, scenario.name);

                if (Directory.Exists(pathToScenario))
                {
                    Directory.Delete(pathToScenario, true);

                    if (Directory.GetDirectories(pathToProject).Length == 0)
                    {
                        Directory.Delete(pathToProject);

                        if (Directory.GetDirectories(pathToUser).Length == 0)
                        {
                            Directory.Delete(pathToUser);

                            if (Directory.GetDirectories(pathToUrl).Length == 0)
                            {
                                Directory.Delete(pathToUrl);

                                if (Directory.GetDirectories(pathToDiffs).Length == 0)
                                    Directory.Delete(pathToDiffs);
                            }
                        }
                    }
                }
            }

            this.diffNumber = 0;
        }

        public void LoadAllDiffs(Action callback, Action onFailure)
        {
            if (this.noDiffs)
            {
                callback?.Invoke();
                return;
            }

            if (this.commandDiffFolder != null)
            {
                if (Directory.Exists(this.commandDiffFolder))
                {
                    string[] files = Directory.GetFiles(this.commandDiffFolder);

                    StartCoroutine(LoadAllDiffs(files.OrderBy(s => s).Where(s => s.EndsWith(fileExtension[this.projectType] + diffFileExtension)).ToList(), callback, onFailure));
                }
                else
                    callback.Invoke();
            }
            else if (this.projectToSave == null && this.scenarioToSave == null)
            {
                string pathToLocalDiffFolder;

                if (this.factoryAuthenticator.IsConnected())
                    pathToLocalDiffFolder = inetum.unityUtils.systemIO.Path.Combine(this.AppRoot, diffsPath, this.factoryAuthenticator.UrlAsFolder, this.factoryAuthenticator.Id, localDiffPath);
                else
                    pathToLocalDiffFolder = inetum.unityUtils.systemIO.Path.Combine(this.AppRoot, diffsPath, localDiffPath);

                if (Directory.Exists(pathToLocalDiffFolder))
                {
                    string[] files = Directory.GetFiles(pathToLocalDiffFolder);

                    StartCoroutine(LoadAllDiffs(files.OrderBy(s => s).Where(s => !s.Contains(diffSaveName)).ToList(), callback, onFailure));
                }
                else
                    callback.Invoke();
            }
            else if (this.projectToSave == null || this.scenarioToSave == null)
                onFailure?.Invoke();
            else
            {
                Factory.Version v = this.scenarioToSave.GetLastVersion() ?? new Factory.Version(1);
                string pathToScenario = inetum.unityUtils.systemIO.Path.Combine(this.AppRoot, diffsPath, this.factoryAuthenticator.UrlAsFolder, this.factoryAuthenticator.Id, this.projectToSave.name, this.scenarioToSave.name);
                string pathToScenarioVersion = inetum.unityUtils.systemIO.Path.Combine(pathToScenario, v.ToString());

                if (Directory.Exists(pathToScenarioVersion))
                {
                    string[] files = Directory.GetFiles(pathToScenarioVersion);
                    StartCoroutine(LoadAllDiffs(files.OrderBy(s => s).Where(s => !s.Contains(diffSaveName)).ToList(), callback, onFailure));
                }
                else
                    callback.Invoke();
            }
        }

        public IEnumerator LoadAllDiffs(List<string> diffs, Action callback, Action onFailure)
        {
            UnityEngine.Debug.Log("LoadAllDiffs");
            yield return null;
            yield return null;

            bool b;
            foreach (string diff in diffs)
            {
                b = true;

                try
                {
                    StartCoroutine(this.dTMInOutCreator.GetReader().ReadLocalFile(diff, (TwinData data) =>
                    {
                        TwinMemoryDiff.Instance.LoadFromMemory(() => { b = false; }, data, this.dTMInOutCreator.GetReader());
                    },
                    (string error) =>
                    {
                        Console.Log($"Failed to load a save difference : <b>{error}</b>", LOG_SEVERITY.High);

                        b = false;
                    }));
                }
                catch (Exception e)
                {
                    Console.Log($"Failed to load a save difference.\n<i>{e.StackTrace}</i>", LOG_SEVERITY.High);

                    b = false;

                    continue;
                }

                while (b)
                    yield return null;
            }

            this.diffNumber = diffs.Count;

            callback?.Invoke();
        }

        #endregion

        #region Utilitary

        public bool IsSceneLoading()
        {
            return this.loadingScene;
        }

        public bool IsSceneDiffLoading()
        {
            return this.loadingDiffScene;
        }

        public AbstractComponent GetDTMComponent(string typeName) => this.componentProvider.GetComponentFromTypeName(typeName);

        public void AddComponentConversionModule(IComponentProvider.IComponentConversionModule module)
        {
            this.componentProvider.AddConversionModule(module);
        }

        public void RemoveComponentConversionModule(IComponentProvider.IComponentConversionModule module)
        {
            this.componentProvider.RemoveConversionModule(module);
        }

        // TwinAssets

        public TwinAsset GetAsset(int id)
        {
            if (this.assets.TryGetValue(id, out TwinAsset twinAsset))
                return twinAsset;
            else
                return null;
        }

        public void AddAsset(TwinAsset asset)
        {
            this.assets.Add(asset.id, asset);
        }

        public void RemoveAsset(TwinAsset asset)
        {
            RemoveAsset(asset.id);
        }

        public void RemoveAsset(int id)
        {
            this.assets.Remove(id);
        }

        public IEnumerable<TwinAsset> GetAllAssets()
        {
            return this.assets.Values;
        }

        /*
        public void ChangeAssetId(TwinAsset twinAsset, int newId)
        {
            if (assets.ContainsKey(newId))
            {
                ChangeAssetId(assets[newId], IdGenerator());
            }

            RemoveAsset(twinAsset.id);
            twinAsset.id = newId;
            AddAsset(twinAsset);
        }
        */

        // SceneNode

        public SceneNode GetSceneNode(int id)
        {
            if (this.sceneNodes.TryGetValue(id, out SceneNode sceneNode))
                return sceneNode;
            else
                return null;
        }

        public void AddSceneNode(SceneNode sceneNode)
        {
            this.sceneNodes.Add(sceneNode.id, sceneNode);
        }

        public void RemoveSceneNode(SceneNode sceneNode)
        {
            RemoveSceneNode(sceneNode.id);
        }

        public void RemoveSceneNode(int id)
        {
            this.sceneNodes.Remove(id);
        }

        public IEnumerable<SceneNode> GetAllSceneNode()
        {
            return this.sceneNodes.Values;
        }

        // GenericParts

        public GenericPart GetPart(int id)
        {
            if (this.parts.TryGetValue(id, out GenericPart part))
                return part;
            else
                return null;
        }

        public void AddPart(GenericPart part)
        {
            this.parts.Add(part.id, part);
        }

        public void RemovePart(GenericPart part)
        {
            RemovePart(part.id);
        }

        public void RemovePart(int id)
        {
            this.parts.Remove(id);
        }

        public IEnumerable<GenericPart> GetAllParts()
        {
            return this.parts.Values;
        }

        // AbstractComponents

        public AbstractComponent GetComponent(int id)
        {
            if (this.components.TryGetValue(id, out AbstractComponent component))
                return component;
            else
                return null;
        }

        public void AddComponent(AbstractComponent component)
        {
            this.components.Add(component.id, component);
        }

        public void RemoveComponent(AbstractComponent component)
        {
            RemoveComponent(component.id);
        }

        public void RemoveComponent(int id)
        {
            this.components.Remove(id);
        }

        public IEnumerable<AbstractComponent> GetAllComponents()
        {
            return this.components.Values;
        }

        public void ChangeComponentId(AbstractComponent component, int newId)
        {
            if (newId < 0)
                return;

            if (this.components.ContainsKey(newId))
            {
                ChangeComponentId(this.components[newId], IdGenerator());
            }

            RemoveComponent(component.id);
            PlayAPI.OnAssetComponentRemoved(component.GetCollection() as AbstractAsset, component);

            component.id = newId;

            AddComponent(component);
            PlayAPI.OnAssetComponentAdded(component.GetCollection() as AbstractAsset, component);
        }

        // DataSources

        public DataSource GetDataSource(int id)
        {
            if (this.dataSources.TryGetValue(id, out DataSource dataSource))
                return dataSource;
            else
                return null;
        }

        public void AddDataSource(DataSource dataSource)
        {
            this.dataSources.Add(dataSource.id, dataSource);

            if (this.dataSourceWaitList.ContainsKey(dataSource.id))
            {
                foreach (Action<DataSource> callback in this.dataSourceWaitList[dataSource.id])
                    callback.Invoke(dataSource);

                this.dataSourceWaitList.Remove(dataSource.id);
            }
        }

        public void RemoveDataSource(DataSource dataSource)
        {
            RemoveDataSource(dataSource.id);
        }

        public void RemoveDataSource(int id)
        {
            this.dataSources.Remove(id);
        }

        public IEnumerable<DataSource> GetAllDataSources()
        {
            return this.dataSources.Values;
        }

        public void ChangeDataSourceId(DataSource dataSource, int newId)
        {
            if (this.dataSources.ContainsKey(newId))
            {
                ChangeDataSourceId(this.dataSources[newId], IdGenerator());
            }

            RemoveDataSource(dataSource.id);
            dataSource.id = newId;
            AddDataSource(dataSource);
        }

        public void WaitForDataSource(int id, Action<DataSource> callback)
        {
            if (!this.dataSourceWaitList.ContainsKey(id))
                this.dataSourceWaitList.Add(id, new List<Action<DataSource>>());

            this.dataSourceWaitList[id].Add(callback);
        }

        public void RemoveWaitForDataSource(int id, Action<DataSource> callback)
        {
            if (this.dataSourceWaitList.ContainsKey(id) && this.dataSourceWaitList[id].Contains(callback))
                this.dataSourceWaitList[id].Remove(callback);
        }

        // Layers

        public Layer GetLayer(int id)
        {
            if (this.layers.TryGetValue(id, out Layer layer))
                return layer;
            else
                return null;
        }

        public ConnectorLayer GetLayer(IPlmConnector connector, string name)
        {
            if (this.connectorLayers.TryGetValue((connector, name), out ConnectorLayer layer))
                return layer;
            else
                return null;
        }

        public Layer GetLayer(string name)
        {
            if (this.layersByName.TryGetValue(name, out Layer layer))
                return layer;
            else
                return null;
        }

        public bool OnLayerRename(Layer layer, string lastName, string newName)
        {
            if (!this.layersByName.ContainsKey(newName))
            {
                this.layersByName.Remove(lastName);
                this.layersByName.Add(newName, layer);

                return true;
            }

            return false;
        }

        public void AddLayer(Layer layer)
        {
            this.layers.Add(layer.id, layer);

            if (layer is not ConnectorLayer)
                this.layersByName.Add(layer.name, layer);
            else
                this.connectorLayers.Add((((ConnectorLayer)layer).connector, layer.name), (ConnectorLayer)layer);
        }

        public void RemoveLayer(Layer layer)
        {
            RemoveLayer(layer.id);
        }

        public void RemoveLayer(int id)
        {
            if (this.layers.ContainsKey(id))
            {
                Layer layer = this.layers[id];

                if (layer is not ConnectorLayer && this.layersByName.ContainsKey(this.layers[id].name))
                    this.layersByName.Remove(this.layers[id].name);
                else
                    this.connectorLayers.Remove((((ConnectorLayer)layer).connector, layer.name));

                this.layers.Remove(id);
            }
        }

        public void RemoveLayer(string name)
        {
            if (this.layersByName.ContainsKey(name))
            {
                if (this.layers.ContainsKey(this.layersByName[name].id))
                    this.layers.Remove(this.layersByName[name].id);

                this.layersByName.Remove(name);
            }
            else
            {
                Console.Log($"You tried to remove a layer named <b>{name}</b>, but it doesn't exist.", LOG_SEVERITY.Low);
            }
        }

        public IEnumerable<Layer> GetAllLayers()
        {
            return this.layers.Values;
        }

        public IEnumerable<Layer> GetAllCustomLayers()
        {
            return this.layersByName.Values;
        }

        public IEnumerable<ConnectorLayer> GetAllConnectorLayers()
        {
            return this.connectorLayers.Values;
        }

        public void ChangeLayerId(Layer layer, int newId)
        {
            if (this.layers.ContainsKey(newId))
            {
                ChangeLayerId(this.layers[newId], IdGenerator());
            }

            this.layers.Remove(layer.id);
            layer.id = newId;
            AddLayer(layer);
        }

        // Views

        public View GetView(int id)
        {
            if (this.views.TryGetValue(id, out View view))
                return view;
            else
                return null;
        }

        public View GetView(string name)
        {
            if (this.viewsByName.TryGetValue(name, out View view))
                return view;
            else
                return null;
        }

        public bool OnViewRename(View view, string lastName, string newName)
        {
            if (!this.viewsByName.ContainsKey(newName))
            {
                this.viewsByName.Remove(lastName);
                this.viewsByName.Add(newName, view);

                return true;
            }

            return false;
        }

        public void AddView(View view)
        {
            this.views.Add(view.id, view);
            this.viewsByName.Add(view.name, view);
        }

        public void RemoveView(View view)
        {
            RemoveView(view.id);
        }

        public void RemoveView(int id)
        {
            if (this.viewsByName.ContainsKey(this.views[id].name))
                this.viewsByName.Remove(this.views[id].name);

            this.views.Remove(id);
        }

        public void RemoveView(string name)
        {
            if (this.views.ContainsKey(this.viewsByName[name].id))
                this.views.Remove(this.viewsByName[name].id);

            this.viewsByName.Remove(name);
        }

        public IEnumerable<View> GetAllViews()
        {
            return this.views.Values;
        }

        public void ChangeViewId(View view, int newId)
        {
            if (this.views.ContainsKey(newId))
            {
                ChangeViewId(this.views[newId], IdGenerator());
            }

            this.views.Remove(view.id);
            view.id = newId;
            AddView(view);
        }

        // View Nodes

        public ViewNode GetViewNode(int id)
        {
            if (this.viewNodes.TryGetValue(id, out ViewNode viewNode))
                return viewNode;
            else
                return null;
        }

        public void AddViewNode(ViewNode viewNode)
        {
            this.viewNodes.Add(viewNode.id, viewNode);
        }

        public void RemoveViewNode(ViewNode viewNode)
        {
            RemoveViewNode(viewNode.id);
        }

        public void RemoveViewNode(int id)
        {
            this.viewNodes.Remove(id);
        }

        public IEnumerable<ViewNode> GetAllViewNodes()
        {
            return this.viewNodes.Values;
        }

        public void ChangeViewNodeId(ViewNode viewNode, int newId)
        {
            if (this.viewNodes.ContainsKey(newId))
            {
                ChangeViewNodeId(this.viewNodes[newId], IdGenerator());
            }

            this.viewNodes.Remove(viewNode.id);
            viewNode.id = newId;
            AddViewNode(viewNode);
        }

        public List<Addon.AddonMemory> GetAddonsInScene()
        {
            return ConnectorManager.Instance?.GetConnectors()
                ?.Where(c => c is Dreamtime.Modding.Import.Addon)
                ?.Select(c => c as Dreamtime.Modding.Import.Addon)
                ?.Select(c => new Addon.AddonMemory(c) { alreadyInScene = true }).ToList() ?? new List<Addon.AddonMemory>();
        }
        #endregion

        #region Hand Bones

        public Transform GetBoneTransform(ulong userId, uint boneType)
        {
            UMI3DCollaborationAbstractContentUser user = UMI3DCollaborationServer.Collaboration.GetUser(userId);
            return GetBoneTransform(user, boneType);
        }

        public Transform GetRealBoneTransform(ulong userId, uint boneType)
        {
            UMI3DCollaborationAbstractContentUser user = UMI3DCollaborationServer.Collaboration.GetUser(userId);
            return GetRealBoneTransform(user, boneType);
        }
        public Transform GetBoneTransform(UMI3DUser user, uint boneType)
        {
            return AvatarTrackingManager.Instance.GetBoneTransform(user, boneType);
        }

        public Transform GetRealBoneTransform(UMI3DUser user, uint boneType)
        {
            return AvatarTrackingManager.Instance.GetRealBoneTransform(user, boneType);
        }
        /// <summary>
        /// Returns world position and rotation of user's controller if it exists.
        /// </summary>
        /// <param name="user"></param>
        /// <param name="boneType"></param>
        /// <returns></returns>
        public (Vector3, Quaternion) GetControllerTransform(UMI3DUser user, uint boneType)
        {
            umi3d.common.userCapture.description.ControllerDto controllerTrackingFrame = (user as UMI3DCollaborationUser)?.CurrentTrackingFrame?.trackedBones.Find(c => c.boneType == boneType);

            if (controllerTrackingFrame != null)
                return (controllerTrackingFrame.position.Struct(), controllerTrackingFrame.rotation.Quaternion());
            else
                return (Vector3.zero, Quaternion.identity);
        }

        #endregion

        #region Diff

        public TwinMemoryDiffModification currentState = null;

        public TwinMemoryDiffModification CurrentState => this.currentState;

        public bool needDeleteDiff = false;

        public bool NeedDeleteDiff { get => this.needDeleteDiff; set => this.needDeleteDiff = value; }

        public virtual TwinMemoryDiffModification GetDiffSave()
        {
            if (this.currentState == null)
            {
                UnityEngine.Debug.LogError("Shouldn't pass by here. We should never get a diff save if current state has not been set.");
                return null;
            }

            TwinMemoryDiffModification diffJson = null;

            if (this.currentState.GetField<IUMI3DManagementService.UMI3DServerSettings>("serverSettings") != this.serverSettings)
            {
                diffJson = new TwinMemoryDiffModification() { Type = DiffType.TwinPlayer };
                diffJson.SetField("serverSettings", this.serverSettings);
            }

            return diffJson;
        }

        public virtual TwinMemoryDiffModification GetDiffDelete()
        {
            return null;
        }

        public virtual List<Operation> ReceiveDiff(TwinMemoryDiffModification diff)
        {
            List<Operation> operations = new();

            if (diff.HasField("serverSettings"))
                SetUMI3DSettings(diff.GetField<IUMI3DManagementService.UMI3DServerSettings>("serverSettings"));

            return operations;
        }

        public virtual void SetCurrentState()
        {
            if (this.currentState == null)
                this.currentState = new TwinMemoryDiffModification() { Type = DiffType.TwinPlayer };

            this.currentState.SetField("serverSettings", this.serverSettings);

            this.needDeleteDiff = true;
        }

        public void SetCurrentStateToEveryDiff()
        {
            foreach (TwinAsset diff in GetAllAssets())
                diff.SetCurrentState();

            foreach (SceneNode diff in GetAllSceneNode())
                diff.SetCurrentState();

            foreach (GenericPart diff in GetAllParts())
                diff.SetCurrentState();

            foreach (AbstractConnector diff in ConnectorManager.Instance.GetConnectors())
                diff.SetCurrentState();

            foreach (ResourceInformation diff in LocalLibrary.Instance.resources.Values)
                diff.SetCurrentState();

            foreach (AbstractComponent diff in GetAllComponents())
                diff.SetCurrentState();

            foreach (Layer diff in GetAllLayers())
                diff.SetCurrentState();

            MaterialAssetManager.Instance.materialAssetDictionary.Values.ForEach(v => v.SetCurrentState());

            SetCurrentState();

            /*foreach (var diff in GetAllViews())
                diff.SetCurrentState();*/
        }

        #endregion

        /// <summary>
        /// Function called to reset DTM.
        /// </summary>
        public void ResetTwin()
        {
            UndoRedoManager.Reset();

            StopUMI3D(false);

            // Reset manager and libs

            ConnectorManager.Instance.ResetTwin();

            ParametersManager.Instance.ResetTwin();
            MetadataManager.Instance.ResetTwin();

            // Stop Coroutines

            StopAllCoroutines();

            // Clean Scene

            foreach (Transform transform in this.root)
            {
                Destroy(transform.gameObject);
            }

            SceneNode sceneNode = this.root.GetComponent<SceneNode>();

            if (sceneNode != null)
                Destroy(sceneNode);

            // Clear preloaded materials
            foreach (UMI3DScene scene in this.defaultPreloadedMaterials.Keys)
            {
                scene.materialSOs = new List<MaterialSO>(this.defaultPreloadedMaterials[scene].mats);
                scene.PreloadedMaterials = new List<MaterialSO>(this.defaultPreloadedMaterials[scene].preloaded);
            }

            // Clear dictionaries

            this.assets.Clear();
            this.sceneNodes.Clear();
            this.parts.Clear();
            this.components.Clear();
            this.dataSources.Clear();
            this.layers.Clear();
            this.views.Clear();
            this.viewNodes.Clear();

            this.layersByName.Clear();
            this.viewsByName.Clear();

            this.dataSourceWaitList.Clear();

            this.nonIsolable.Clear();

            // Clear memory

            this.twinMemory.ClearMemory();

            // Clear properties

            this.saveFileName = "";

            string oldProxyIp = this.ProxyUrl;

            this.serverSettings = new()
            {
                name = this.defaultNameUMI3D,
                domain = this.defaultServerDomain,
                httpPort = this.defaultHttpPortUMI3D,
                openToLan = this.defaultOpenToLan,
                udpPort = this.defaultUdpPortUMI3D,
                websocketPort = this.defaultWebsocketPortUMI3D,
                worldControllerUrl = this.defaultWorldControllerUrl,
                mumbleHttpIp = this.defaultmumbleHttpIp,
                mumbleIp = this.defaultmumbleIp,
                requestMumble = this.defaultRequestMumble,
                requestProxy = this.defaultRequestProxy,
                proxyIp = this.defaultProxyIp,
                natPort = this.defaultNatPortUMI3D,
                natUrl = this.defaultServerNat,
                masterPort = this.defaultMasterPortUMI3D,
                masterUrl = this.defaultServerMaster,
            };

            this.worldControllerPin = "";

            if (!Application.isBatchMode)
            {
                PortalServicesToken = null;
            }
            else
            {
                this.serverSettings.proxyIp = oldProxyIp;
            }

            this.tokenLife = this.defaultTokenlife;
            this.maxPlayerCount = this.defaultMaxPlayerCount;

            // Clear Factory Properties

            this.isLocalSave = true;
            this.projectToSave = null;
            this.scenarioToSave = null;

            LocalLibrary.Instance.ResetTwin();
            //Clean Cache

            try
            {
                umi3d.cdk.UMI3DResourcesManager.Instance.ClearCache();
            }
            catch { }

            // Clean directories

            string twinDirRoot = inetum.unityUtils.systemIO.Path.Combine(this.AppRoot, twinPath);
            string modDirRoot = inetum.unityUtils.systemIO.Path.Combine(this.AppRoot, modsPath);
            string loadedModDirRoot = inetum.unityUtils.systemIO.Path.Combine(this.AppRoot, LoadedmodsPath);
            string resourcesDirRoot = inetum.unityUtils.systemIO.Path.Combine(this.AppRoot, resourcesPath);
            CleanDirectory(resourcesDirRoot);
            CleanDirectory(twinDirRoot);
            CleanDirectory(modDirRoot);
            CleanDirectory(loadedModDirRoot);

            this.diffNumber = 0;
            TwinMemoryDiff.Instance.Clean();
            TwinMemoryDiff.Instance.lockDiffs = true;

            this.dTMInOutCreator?.GetWriter()?.CloseAllStreams();

            foreach (Coroutine coroutine in this.saveDiffCoroutines)
                if (coroutine != null)
                    StopCoroutine(coroutine);

            this.saveDiffCoroutines.Clear();
            this.savingDiffScene = 0;

            this.projectType = ProjectType.VR;

            this.componentProvider.Clear();

            this.isInScene = false;
            PlayAPI.OnReset();

            LocalLibrary.Instance.OnReset();
        }

        protected override void OnDestroy()
        {
            base.OnDestroy();

            PlayAPI.ClearAllEvents();

            Intraverse.GraphEditor.Common.GraphEditor.Clear();

            Dreamtime.Modding.Import.AddonImporter.ResetImporter();
        }

        Task IMailSender.SendMailAsync(MailContent mailContent)
            => DTMWorldController.SendMailAsync(mailContent);
        Task<string> IUserTokenService.GetUserTokenAsync(object user)
            => DTMWorldController.GetUserTokenAsync(user as UMI3DCollaborationUser);

        Task<List<IUser>> IUserService.GetConnectedUsersAsync()
            => Task.FromResult(UMI3DCollaborationServer.Instance.Users().Select(x => new IntraverseUser(x) as IUser).ToList());

        Task<int> IUserService.GetOrganizationIdAsync(IUser user) => throw new NotImplementedException();

        Task<string> IUserService.GetIntraverseIdAsync(IUser user) => throw new NotImplementedException();
    }
}