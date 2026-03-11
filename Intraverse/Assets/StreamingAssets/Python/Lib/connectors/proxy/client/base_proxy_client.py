"""Base HTTP client for Proxy API."""

from typing import Optional, Dict
import aiohttp
import logging

from connectors.common.model.auth_credentials import AuthCredentials

logger = logging.getLogger(__name__)


class BaseProxyClient:
    """Base client for Proxy API HTTP operations."""
    
    def __init__(
        self,
        base_url: str,
        service_token: Optional[str] = None,
        user_token: Optional[str] = None,
        api_key: Optional[str] = None,
        auth_credentials: Optional[AuthCredentials] = None,
        timeout: int = 30
    ):
        """
        Initialize the base Proxy client.
        
        Args:
            base_url: Base URL of the Proxy API
            service_token: Service token for authentication - ignored if auth_credentials is provided
            user_token: User token for authentication (priority 1) - ignored if auth_credentials is provided
            api_key: API key for authentication (priority 2) - ignored if auth_credentials is provided
            auth_credentials: Shared AuthCredentials instance (takes priority over individual tokens)
            timeout: Request timeout in seconds
        """
        self.base_url = base_url.rstrip("/")
        if auth_credentials is not None:
            self._auth_credentials = auth_credentials
        else:
            self._auth_credentials = AuthCredentials(
                user_token=user_token,
                service_token=service_token,
                api_key=api_key
            )
        self.timeout = aiohttp.ClientTimeout(total=timeout)
    
    @property
    def user_token(self) -> Optional[str]:
        """Get user token from shared credentials."""
        return self._auth_credentials.user_token
    
    @user_token.setter
    def user_token(self, value: Optional[str]) -> None:
        """Set user token in shared credentials."""
        self._auth_credentials.user_token = value
    
    @property
    def service_token(self) -> Optional[str]:
        """Get service token from shared credentials."""
        return self._auth_credentials.service_token
    
    @service_token.setter
    def service_token(self, value: Optional[str]) -> None:
        """Set service token in shared credentials."""
        self._auth_credentials.service_token = value
    
    @property
    def api_key(self) -> Optional[str]:
        """Get API key from shared credentials."""
        return self._auth_credentials.api_key
    
    @api_key.setter
    def api_key(self, value: Optional[str]) -> None:
        """Set API key in shared credentials."""
        self._auth_credentials.api_key = value
    
    def _get_token(self) -> Optional[str]:
        """Get the best available token with priority: user_token > service_token > api_key."""
        return self._auth_credentials.get_best_token()
    
    def _build_headers(self, model: Optional[str] = None) -> Dict[str, str]:
        """Build authentication headers with priority: user_token > service_token > api_key."""
        headers = {}
        token = self._get_token()
        if token:
            headers["Authorization"] = f"Bearer {token}"
        if model:
            headers["Model"] = model
        return headers
    
    def _build_url(self, endpoint: str) -> str:
        """Build full URL."""
        endpoint = endpoint.lstrip("/")
        return f"{self.base_url}/{endpoint}"
    
    def _handle_response(self, response: aiohttp.ClientResponse, raw_text: str = None) -> Dict:
        """Handle API response and raise appropriate exceptions."""
        if response.status >= 400:
            logger.error(f"Proxy API error {response.status} - URL: {response.url}")
            if raw_text:
                logger.error(f"Response body: {raw_text}")
        
        if not response.ok:
            response.raise_for_status()
        
        # Try to parse JSON response
        if raw_text:
            try:
                import json
                return json.loads(raw_text)
            except json.JSONDecodeError:
                return {"raw_response": raw_text}
        
        return {}
