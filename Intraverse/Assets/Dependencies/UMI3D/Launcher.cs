using DigitalTwinMaker;
using umi3d.edk.collaboration;

public class Launcher : UMI3DLauncher
{
    public const string saveExtension = ".dtm";

    public const string websocketPort = Separator + "wsport";

    public const string diffFile = Separator + "diff";
    public const string noDiffs = Separator + "nodiff";

    public const string logging = Separator + "logs";
    public const string loggingTypeLocal = "local";
    public const string loggingTypeFactoryAPI = "apifactory";

    public const string parametersApiUrl = Separator + "parametersapiurl";
    public const string metadataApiUrl = Separator + "metadataapiurl";

    public const string factoryExperience = Separator + "fe";
    public const string factoryExperience2 = Separator + "factoryexperience";
    public const string factoryVersion = Separator + "fv";
    public const string factoryVersion2 = Separator + "factoryversion";
    public const string factoryInstance = Separator + "fi";
    public const string factoryInstance2 = Separator + "factoryinstance";
    public const string factoryUrlLogsApi = Separator + "ful";
    public const string factoryUrlLogsApi2 = Separator + "factoryurllogs";

    public const string worldControllerUrl = Separator + "worldcontrollerurl";
    public const string worldControllerUrl2 = Separator + "wcu";
    public const string worldControllerBrowserUrl = Separator + "worldcontrollerbrowserurl";
    public const string worldControllerBrowserUrl2 = Separator + "wcbu";
    public const string worldControllerPin = Separator + "pin";
    public const string worldControllerVirtualPlaceInstanceGuid = Separator + "worldcontrollervirtualplaceinstanceguid";
    public const string worldControllerVirtualPlaceInstanceGuid2 = Separator + "wcvpig";
    public const string worldControllerOrganizationId = Separator + "worldControllerOrganizationId";
    public const string worldControllerOrganizationId2 = Separator + "wcoi";
    public const string worldControllerWorldId = Separator + "worldControllerWorldId";

    public const string resourcesServerToken = Separator + "resourcesServerToken";
    public const string resourcesServerToken2 = Separator + "rst";

    public const string identityToken = Separator + "proxyToken";

    public const string editor = Separator + "editor";
    public const string projectType = Separator + "type";
    public const string import = Separator + "import";
    public const string scenario = Separator + "scenario";
    public const string factory = Separator + "factory";

    public const string distantServer = Separator + "distant";

    public const string proxyUrl = Separator + "proxyUrl";

    public override void LaunchServer()
    {
        TwinPlayer.LoadParameters();
    }

    protected override void OtherParam(ref int i, string[] args)
    {
        if (args[i].EndsWith(saveExtension))
        {
            TwinPlayer.SetDtmFile(args[i]);
        }
        else if (args[i].CompareTo(editor) == 0)
        {
            TwinPlayer.SetProjectAsEditor();
        }
        else if (args[i].CompareTo(import) == 0)
        {

            string iid;
            string ipath;
            string iname;

            if (++i < args.Length)
            {
                iid = args[i];
                if (++i < args.Length)
                {
                    iname = args[i];
                    if (++i < args.Length)
                    {
                        ipath = args[i];
                        TwinPlayer.SetProjectAsImport(iid, iname, ipath);
                    }
                }
            }
        }
        else if (args[i].CompareTo(factory) == 0)
        {
            if (++i < args.Length)
                TwinPlayer.SetFactoryUrl(args[i]);
        }
        else if (args[i].CompareTo(scenario) == 0)
        {
            if (++i < args.Length)
            {
                string pid = args[i];
                if (++i < args.Length)
                {
                    string sid = args[i];
                    TwinPlayer.SetOpenProject(pid, sid);
                }
            }
        }
        else if (args[i].CompareTo(projectType) == 0)
        {
            if (++i < args.Length)
                TwinPlayer.SetNewProjectType(args[i]);
        }
        else if (args[i].CompareTo(websocketPort) == 0)
        {
            if (++i < args.Length)
                TwinPlayer.SetWebsocketConnectorPort(args[i]);
        }
        else if (args[i].CompareTo(diffFile) == 0)
        {
            if (++i < args.Length)
                TwinPlayer.SetDiffSaveFile(args[i]);
        }
        else if (args[i].CompareTo(noDiffs) == 0)
            TwinPlayer.Instance.DeactivateDiffs();
        else if (args[i].CompareTo(logging) == 0)
        {
            if (++i < args.Length)
            {
                if (args[i].Equals(loggingTypeFactoryAPI))
                {
                    ActionLog.Logging = true;
                    ActionLog.IsNetworkLogs = true;
                }
                else if (args[i].Equals(loggingTypeLocal))
                {
                    ActionLog.Logging = true;
                }
            }
        }
        else if (args[i].CompareTo(factoryExperience) == 0 || args[i].CompareTo(factoryExperience2) == 0)
        {
            if (++i < args.Length)
                ActionNetworkLog.Experience = args[i];
        }
        else if (args[i].CompareTo(factoryVersion) == 0 || args[i].CompareTo(factoryVersion2) == 0)
        {
            if (++i < args.Length)
                ActionNetworkLog.Version = args[i];
        }
        else if (args[i].CompareTo(factoryInstance) == 0 || args[i].CompareTo(factoryInstance2) == 0)
        {
            if (++i < args.Length)
                ActionNetworkLog.Instance = args[i];
        }
        else if (args[i].CompareTo(factoryUrlLogsApi) == 0 || args[i].CompareTo(factoryUrlLogsApi2) == 0)
        {
            if (++i < args.Length)
            {
                ActionNetworkLog.Url = (args[i].EndsWith("/")) ? args[i][..^1] : args[i];
            }
        }
        else if (args[i].CompareTo(parametersApiUrl) == 0)
        {
            if (++i < args.Length)
            {
                ParametersManager.Instance.SetUrlToPullParameters(args[i]);

                ParametersManager.Instance.PullParameters();
            }
        }
        else if (args[i].CompareTo(metadataApiUrl) == 0)
        {
            if (++i < args.Length)
            {
                MetadataManager.Instance.SetUrl(args[i]);
            }
        }
        else if (args[i].CompareTo(worldControllerUrl) == 0 || args[i].CompareTo(worldControllerUrl2) == 0)
        {
            if (++i < args.Length)
                TwinPlayer.SetWorldControllerURL(args[i]);
        }
        else if (args[i].CompareTo(worldControllerBrowserUrl) == 0 || args[i].CompareTo(worldControllerBrowserUrl2) == 0)
        {
            if (++i < args.Length)
                TwinPlayer.SetWorldControllerBrowserURL(args[i]);
        }
        else if (args[i].CompareTo(worldControllerVirtualPlaceInstanceGuid) == 0 || args[i].CompareTo(worldControllerVirtualPlaceInstanceGuid2) == 0)
        {
            if (++i < args.Length)
                TwinPlayer.SetWorldControllerVirtualPlaceInstanceGuid(args[i]);
        }
        else if (args[i].CompareTo(worldControllerOrganizationId) == 0 || args[i].CompareTo(worldControllerOrganizationId2) == 0)
        {
            if (++i < args.Length)
                TwinPlayer.SetWorldControllerOrganizationId(args[i]);
        }
        else if (args[i].CompareTo(worldControllerWorldId) == 0)
        {
            if (++i < args.Length)
                TwinPlayer.SetWorldControllerWorldId(args[i]);
        }
        else if (args[i].CompareTo(worldControllerPin) == 0)
        {
            if (++i < args.Length)
                TwinPlayer.SetWorldControllerPin(args[i]);
        }
        else if (args[i].CompareTo(resourcesServerToken) == 0 || args[i].CompareTo(resourcesServerToken2) == 0)
        {
            if (++i < args.Length)
                TwinPlayer.SetResourcesTokenServer(args[i]);
        }
        else if (args[i].CompareTo(identityToken) == 0)
        {
            if (++i < args.Length)
                TwinPlayer.SetPortalServicesToken(args[i]);
        }
        else if (args[i].CompareTo(distantServer) == 0)
        {
            if (++i < args.Length)
                TwinPlayer.SetDistantGUID(args[i]);
        }
        else if (args[i].CompareTo(proxyUrl) == 0)
        {
            if (++i < args.Length)
                TwinPlayer.SetProxyUrl(args[i]);
        }
    }

    protected override void SetHttpPort(string arg)
    {
        TwinPlayer.SetHttpPort(arg);
    }

    protected override void SetIp(string arg)
    {
        TwinPlayer.SetIp(arg);
    }

    protected override void SetMasterServerIp(string arg)
    {
        TwinPlayer.SetMasterServerIp(arg);
    }

    protected override void SetMasterServerPort(string arg)
    {
        TwinPlayer.SetMasterServerPort(arg);
    }

    protected override void SetMaxNbPlayers(string arg)
    {
        TwinPlayer.SetMaxNbPlayers(arg);
    }

    protected override void SetName(string arg)
    {
        TwinPlayer.SetName(arg);
    }

    protected override void SetNatServerIp(string arg)
    {
        TwinPlayer.SetNatServerIp(arg);
    }

    protected override void SetNatServerPort(string arg)
    {
        TwinPlayer.SetNatServerPort(arg);
    }

    protected override void SetTokenLife(string arg)
    {
        TwinPlayer.SetTokenLife(arg);
    }

    protected override void SetUdpPort(string arg)
    {
        TwinPlayer.SetUdpPort(arg);
    }

    protected override void SetMurmurServer(string arg)
    {
        TwinPlayer.SetMumbleIp(arg);
    }

    protected override void SetHttpMurmurServer(string arg)
    {
        TwinPlayer.SetMumbleHttpIp(arg);
    }
}
