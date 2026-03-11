from connectors.metadata.services.addon_data_service import AddonDataService
from connectors.metadata.services.user_data_service import UserDataService
from connectors.portal.services.graph_service import GraphService
from connectors.portal.services.session_service import SessionService
from connectors.portal.services.user_service import UserService
from connectors.portal.services.workspace_service import WorkspaceService
from connectors.portal.models.user import AuthenticateRequest
from connectors.proxy.services.ai_proxy_service import AIProxyService
from connectors.proxy.services.mantis_service import MantisService
from connectors.proxy.services.msgraph_service import MSGraphService
from connectors.proxy.services.intraverse_graph_service import IntraverseGraphService
from connectors.proxy.services.msfabric_service import MSFabricService
from connectors.common.model.auth_credentials import AuthCredentials
from typing import Optional


class IntraverseServices:
    def __init__(
        self,
        proxyurl: str,
        metadataurl: str,
        portalurl: str,
        apikey: str = None,
        usertoken: str = None,
        servicetoken: str = None
    ):
        self.proxyurl = proxyurl
        self.metadataurl = metadataurl
        self.portalurl = portalurl
        
        # Create shared authentication credentials instance
        self._auth_credentials = AuthCredentials(
            user_token=usertoken,
            service_token=servicetoken,
            api_key=apikey
        )

        # Metadata services - all share the same AuthCredentials instance
        self.AddonDataService = AddonDataService(
            base_url=self.metadataurl,
            auth_credentials=self._auth_credentials
        )
        self.UserDataService = UserDataService(
            base_url=self.metadataurl,
            auth_credentials=self._auth_credentials
        )
        
        # Portal services - all share the same AuthCredentials instance
        try:
            self.GraphService = GraphService(
                base_url=self.portalurl,
                auth_credentials=self._auth_credentials
            )
            self.SessionService = SessionService(
                base_url=self.portalurl,
                auth_credentials=self._auth_credentials
            )
            self.UserService = UserService(
                base_url=self.portalurl,
                auth_credentials=self._auth_credentials
            )
            self.WorkspaceService = WorkspaceService(
                base_url=self.portalurl,
                auth_credentials=self._auth_credentials
            )
        except Exception as e:
            raise RuntimeError(f"Failed to initialize Portal services: {e}") from e
        
        # Proxy services - all share the same AuthCredentials instance
        self.AIProxyService = AIProxyService(
            base_url=self.proxyurl,
            auth_credentials=self._auth_credentials
        )
        self.MantisService = MantisService(
            base_url=self.proxyurl,
            auth_credentials=self._auth_credentials
        )
        self.MSGraphService = MSGraphService(
            base_url=self.proxyurl,
            auth_credentials=self._auth_credentials
        )
        self.IntraverseGraphService = IntraverseGraphService(
            base_url=self.proxyurl,
            auth_credentials=self._auth_credentials
        )
        self.MSFabricService = MSFabricService(
            base_url=self.proxyurl,
            auth_credentials=self._auth_credentials
        )
    
    @property
    def usertoken(self) -> Optional[str]:
        """Get user token from shared credentials (backward compatibility)."""
        return self._auth_credentials.user_token
    
    @usertoken.setter
    def usertoken(self, value: Optional[str]) -> None:
        """Set user token in shared credentials (backward compatibility)."""
        self._auth_credentials.user_token = value
    
    @property
    def servicetoken(self) -> Optional[str]:
        """Get service token from shared credentials (backward compatibility)."""
        return self._auth_credentials.service_token
    
    @servicetoken.setter
    def servicetoken(self, value: Optional[str]) -> None:
        """Set service token in shared credentials (backward compatibility)."""
        self._auth_credentials.service_token = value
    
    @property
    def apikey(self) -> Optional[str]:
        """Get API key from shared credentials (backward compatibility)."""
        return self._auth_credentials.api_key
    
    @apikey.setter
    def apikey(self, value: Optional[str]) -> None:
        """Set API key in shared credentials (backward compatibility)."""
        self._auth_credentials.api_key = value

    async def authenticateUser(self, username, password):
        """Authenticate user and update all services with the new token."""
        if not hasattr(self, 'UserService'):
            raise AttributeError(
                f"UserService not initialized. Available services: {[attr for attr in dir(self) if not attr.startswith('_') and attr.endswith('Service')]}"
            )
        request = AuthenticateRequest(username=username, password=password)
        response = await self.UserService.authenticate(request)
        # Update shared credentials - all services automatically get the new token
        self._auth_credentials.user_token = response.token
        return self.usertoken

    async def getProxyToken(self):
        """Get service token and update all services."""
        response = await self.UserService.get_service_token()
        # Update shared credentials - all services automatically get the new token
        self._auth_credentials.service_token = response.token
        return self.servicetoken

    # ============================================================================
    # Legacy methods - Redirected to AIProxyService for backward compatibility
    # ============================================================================
    
    async def getCompletion(self, payload, model: str = "gpt-5", retries: int = 3):
        """
        Appelle l'API de completion avec retry automatique et délai exponentiel.
        
        DEPRECATED: Use AIProxyService.get_completion() instead.
        This method is kept for backward compatibility.
        """
        return await self.AIProxyService.get_completion(payload, model, retries)

    async def createEmbedding(self, text: str, model: str = "ada", retries: int = 3):
        """
        Crée un embedding avec retry automatique et délai exponentiel.
        
        DEPRECATED: Use AIProxyService.create_embedding() instead.
        This method is kept for backward compatibility.
        """
        return await self.AIProxyService.create_embedding(text, model, retries)


# Alias pour compatibilité avec le code existant
IntraverseService = IntraverseServices
