using Intraverse.Back.Portal;
using Intraverse.Common.Logging;
using Intraverse.Common.Services;
using System;
using System.Threading.Tasks;
using UnityEngine;

namespace DigitalTwinMaker
{
    public class ProxyConfigurationService : IProxyConfiguration
    {
        private IPortalAuthenticator factoryAuthenticator;
        private IFactoryManagementService factoryManagementService;
        private IGenericLogger logger;

        public ProxyConfigurationService(
            IPortalAuthenticator factoryAuthenticator,
            IFactoryManagementService factoryManagementService,
            IGenericLogger logger)
        {
            this.factoryAuthenticator = factoryAuthenticator;
            this.factoryManagementService = factoryManagementService;
            this.logger = logger;
        }

        internal async Task PullConfiguration()
        {
            try
            {
                if (!Application.isBatchMode)
                {
                    if (this.factoryManagementService.IsConnected())
                    {

#if UNITY_EDITOR
                        this.logger.Log($"Request proxy Ip");
#endif

                        bool wait = true;
                        Action<string> mc = c =>
                        {
                            wait = false;
                            this.ProxyUrl = c;
                        };
                        Action<string> fail = s =>
                        {
                            this.logger.LogError(s);
                            wait = false;
                        };
                        this.factoryAuthenticator.GetProxyUrl(mc, fail);

                        while (wait)
                            await Task.Yield();

#if UNITY_EDITOR
                        this.logger.Log($"Request proxy token");
#endif

                        wait = true;
                        mc = token =>
                        {
                            wait = false;

                            this.ProxyToken = token;
                        };

                        this.factoryAuthenticator.GetServiceToken(mc, fail);

                        while (wait)
                            await Task.Yield();
                    }
                    else
                    {
#if UNITY_EDITOR
                        this.logger.LogWarning($"Did not Request proxy Ip and token because the sketcher is not connected");
#endif
                    }
                }
            }
            catch (Exception e)
            {
                this.logger.LogException(e);
            }
        }

        public string ProxyUrl { get; private set; }

        public string ProxyToken { get; private set; }
    }
}