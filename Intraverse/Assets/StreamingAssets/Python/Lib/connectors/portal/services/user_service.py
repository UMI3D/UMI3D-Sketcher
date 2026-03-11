"""UserService for Portal API User operations."""

from typing import Optional
import aiohttp
import logging

from connectors.portal.client.base_client import BasePortalClient

logger = logging.getLogger(__name__)
from connectors.portal.models.user import (
    AuthenticateRequest,
    AuthenticateResponse,
    AuthPinRequest,
    MumbleUrlsResponse,
    ServiceTokenResponse,
    ProxyUrlResponse,
)


class UserService(BasePortalClient):
    """Service for User operations."""
    
    async def authenticate(
        self,
        request: AuthenticateRequest
    ) -> AuthenticateResponse:
        """
        Authenticate a user.
        
        Args:
            request: AuthenticateRequest instance
            
        Returns:
            AuthenticateResponse with token
        """
        url = self._build_url(f"/api/{{version}}/Users/authenticate")
        headers = self._build_headers()
        
        form_data = aiohttp.FormData()
        form_data.add_field("Username", request.username)
        form_data.add_field("Password", request.password)
        
        logger.debug(f"Authenticating user: {request.username} at URL: {url}")
        
        async with aiohttp.ClientSession(timeout=self.timeout) as session:
            async with session.post(url, headers=headers, data=form_data) as response:
                raw_text = await response.text()
                if not response.ok:
                    logger.error(f"Authentication failed - Status: {response.status}, URL: {url}")
                    logger.error(f"Response body: {raw_text}")
                    logger.debug(f"Request headers: {headers}")
                    self._handle_response(response, raw_text)
                result = self._handle_response(response, raw_text)
                return AuthenticateResponse.from_response(result)
    
    async def renew_token(self) -> AuthenticateResponse:
        """
        Renew the authentication token.
        
        Returns:
            AuthenticateResponse with new token
        """
        url = self._build_url(f"/api/{{version}}/Users/renewToken")
        headers = self._build_headers()
        
        async with aiohttp.ClientSession(timeout=self.timeout) as session:
            async with session.get(url, headers=headers) as response:
                raw_text = await response.text()
                if not response.ok:
                    self._handle_response(response, raw_text)
                result = self._handle_response(response, raw_text)
                return AuthenticateResponse.from_response(result)
    
    async def auth_pin(
        self,
        request: AuthPinRequest
    ) -> AuthenticateResponse:
        """
        Authenticate using PIN.
        
        Args:
            request: AuthPinRequest instance
            
        Returns:
            AuthenticateResponse with token
        """
        url = self._build_url(f"/api/{{version}}/Users/authPin")
        headers = self._build_headers()
        
        form_data = aiohttp.FormData()
        form_data.add_field("Pin", request.pin)
        
        async with aiohttp.ClientSession(timeout=self.timeout) as session:
            async with session.post(url, headers=headers, data=form_data) as response:
                raw_text = await response.text()
                if not response.ok:
                    self._handle_response(response, raw_text)
                result = self._handle_response(response, raw_text)
                return AuthenticateResponse.from_response(result)
    
    async def check_token(self) -> dict:
        """
        Check if the current token is valid.
        
        Returns:
            Response dictionary
        """
        url = self._build_url(f"/api/{{version}}/Users/checkToken")
        headers = self._build_headers()
        
        async with aiohttp.ClientSession(timeout=self.timeout) as session:
            async with session.get(url, headers=headers) as response:
                raw_text = await response.text()
                if not response.ok:
                    self._handle_response(response, raw_text)
                return self._handle_response(response, raw_text)
    
    async def get_mumble_urls(self) -> MumbleUrlsResponse:
        """
        Get Mumble URLs.
        
        Returns:
            MumbleUrlsResponse with list of URLs
        """
        url = self._build_url(f"/api/{{version}}/Users/getMumbleUrls")
        headers = self._build_headers()
        
        async with aiohttp.ClientSession(timeout=self.timeout) as session:
            async with session.get(url, headers=headers) as response:
                raw_text = await response.text()
                if not response.ok:
                    self._handle_response(response, raw_text)
                result = self._handle_response(response, raw_text)
                return MumbleUrlsResponse.from_response(result)
    
    async def get_service_token(self) -> ServiceTokenResponse:
        """
        Get service token.
        
        Returns:
            ServiceTokenResponse with service token
        """
        url = self._build_url(f"/api/{{version}}/Users/getServiceToken")
        headers = self._build_headers()
        
        async with aiohttp.ClientSession(timeout=self.timeout) as session:
            async with session.get(url, headers=headers) as response:
                raw_text = await response.text()
                if not response.ok:
                    self._handle_response(response, raw_text)
                # Service token is returned as plain text
                return ServiceTokenResponse.from_response(raw_text)
    
    async def get_proxy_url(self) -> ProxyUrlResponse:
        """
        Get proxy URL.
        
        Returns:
            ProxyUrlResponse with proxy URL
        """
        url = self._build_url(f"/api/{{version}}/Users/getProxyUrl")
        headers = self._build_headers()
        
        async with aiohttp.ClientSession(timeout=self.timeout) as session:
            async with session.get(url, headers=headers) as response:
                raw_text = await response.text()
                if not response.ok:
                    self._handle_response(response, raw_text)
                # Proxy URL is returned as plain text
                return ProxyUrlResponse.from_response(raw_text)
