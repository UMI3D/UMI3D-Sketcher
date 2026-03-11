"""Base HTTP client for Portal API."""

from typing import Optional, Dict
import aiohttp
import logging
from urllib.parse import urlencode

from connectors.portal.exceptions.portal_exceptions import (
    PortalClientError,
    PortalServerError,
    PortalNotFoundError,
    PortalValidationError,
    PortalAuthenticationError,
)
from connectors.common.model.auth_credentials import AuthCredentials

logger = logging.getLogger(__name__)


class BasePortalClient:
    """Base client for Portal API HTTP operations."""
    
    def __init__(
        self,
        base_url: str,
        service_token: Optional[str] = None,
        user_token: Optional[str] = None,
        api_key: Optional[str] = None,
        auth_credentials: Optional[AuthCredentials] = None,
        timeout: int = 30,
        api_version: str = "v2"
    ):
        """
        Initialize the base Portal client.
        
        Args:
            base_url: Base URL of the Portal API
            service_token: Service token for authentication - ignored if auth_credentials is provided
            user_token: User token for authentication (priority 1) - ignored if auth_credentials is provided
            api_key: API key for authentication (priority 2) - ignored if auth_credentials is provided
            auth_credentials: Shared AuthCredentials instance (takes priority over individual tokens)
            timeout: Request timeout in seconds
            api_version: API version (default: "v2")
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
        self.api_version = api_version
    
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
    
    def _build_headers(self) -> Dict[str, str]:
        """Build authentication headers with priority: user_token > api_key > service_token."""
        headers = {}
        if self.user_token:
            headers["Authorization"] = f"Bearer {self.user_token}"
        elif self.api_key:
            headers["apiKey"] = self.api_key
        elif self.service_token:
            headers["Authorization"] = f"Bearer {self.service_token}"
        return headers
    
    def _build_url(self, endpoint: str) -> str:
        """Build full URL with API version."""
        # Remove leading slash if present
        endpoint = endpoint.lstrip("/")
        # Replace {version} placeholder if present
        endpoint = endpoint.replace("{version}", self.api_version)
        return f"{self.base_url}/{endpoint}"
    
    def _handle_response(self, response: aiohttp.ClientResponse, raw_text: str = None) -> Dict:
        """Handle API response and raise appropriate exceptions."""
        # Log error details for debugging
        if response.status >= 400:
            logger.error(f"Portal API error {response.status} - URL: {response.url}")
            logger.error(f"Response body: {raw_text}")
        
        if response.status >= 500:
            error_msg = f"Server error: {response.status}"
            if raw_text:
                error_msg += f" - {raw_text}"
            raise PortalServerError(
                error_msg,
                status_code=response.status,
                response_body=raw_text
            )
        elif response.status == 404:
            error_msg = f"Resource not found: {response.status}"
            if raw_text:
                error_msg += f" - {raw_text}"
            raise PortalNotFoundError(
                error_msg,
                status_code=response.status,
                response_body=raw_text
            )
        elif response.status == 401 or response.status == 403:
            error_msg = f"Authentication error: {response.status}"
            if raw_text:
                error_msg += f" - {raw_text}"
            raise PortalAuthenticationError(
                error_msg,
                status_code=response.status,
                response_body=raw_text
            )
        elif response.status >= 400:
            error_msg = f"Client error: {response.status}"
            if raw_text:
                error_msg += f" - {raw_text}"
            raise PortalClientError(
                error_msg,
                status_code=response.status,
                response_body=raw_text
            )
        
        # Try to parse JSON response
        if raw_text:
            try:
                import json
                return json.loads(raw_text)
            except json.JSONDecodeError:
                return {"raw_response": raw_text}
        
        return {}
