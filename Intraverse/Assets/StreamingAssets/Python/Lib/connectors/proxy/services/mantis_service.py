"""MantisService for Mantis operations."""

from typing import Optional, Dict, Any, Union
import aiohttp
import json
import logging

from connectors.proxy.client.base_proxy_client import BaseProxyClient

logger = logging.getLogger(__name__)


class MantisService(BaseProxyClient):
    """Service for Mantis operations via proxy."""
    
    def _build_mantis_headers(self) -> Dict[str, str]:
        """
        Build headers for Mantis API.
        
        The controller expects token in a custom 'token' header (not Authorization).
        Token can be either service token or user token.
        """
        headers = {}
        token = self._get_token()
        if token:
            # Controller expects token in 'token' header, not Authorization
            headers["token"] = token
        return headers
    
    async def get_data(
        self,
        path: str,
        params: Optional[Dict[str, Any]] = None
    ) -> Union[Dict[str, Any], str]:
        """
        Generic GET request to Mantis API via proxy.
        
        The proxy controller uses catch-all routing: api/MantisProxy/{*path}
        where path is the Mantis API path to forward.
        
        Args:
            path: Mantis API path (e.g., "api/rest/issues/123" or "api/rest/projects")
            params: Optional query parameters to forward to Mantis API
            
        Returns:
            Response as dictionary (if JSON) or string (if not JSON)
            
        Example:
            # Get issue details
            issue = await mantis.get_data("api/rest/issues/123")
            
            # Get projects with query params
            projects = await mantis.get_data(
                "api/rest/projects",
                params={"page_size": 50, "page": 1}
            )
        """
        # Controller uses catch-all: api/MantisProxy/{*path}
        # Path should be the Mantis API path (without leading slash)
        mantis_path = path.lstrip("/")
        url = self._build_url(f"api/MantisProxy/{mantis_path}")
        headers = self._build_mantis_headers()
        
        async with aiohttp.ClientSession(timeout=self.timeout) as session:
            async with session.get(url, headers=headers, params=params) as response:
                raw_text = await response.text()
                if not response.ok:
                    self._handle_response(response, raw_text)
                
                # Controller returns raw response body (string)
                # Try to parse as JSON, but return string if not valid JSON
                try:
                    return json.loads(raw_text)
                except json.JSONDecodeError:
                    return raw_text
    
    async def post_data(
        self,
        path: str,
        body: str,
        params: Optional[Dict[str, Any]] = None
    ) -> Union[Dict[str, Any], str]:
        """
        Generic POST request to Mantis API via proxy.
        
        The proxy controller expects body as a string (not JSON dict).
        The controller uses catch-all routing: api/MantisProxy/{*path}
        
        Args:
            path: Mantis API path (e.g., "api/rest/issues")
            body: Request body as string (JSON string or other format)
            params: Optional query parameters to forward to Mantis API
            
        Returns:
            Response as dictionary (if JSON) or string (if not JSON)
            
        Example:
            # Create issue
            issue_data = json.dumps({
                "summary": "New issue",
                "description": "Issue description",
                "project": {"id": 1}
            })
            result = await mantis.post_data("api/rest/issues", body=issue_data)
        """
        # Controller uses catch-all: api/MantisProxy/{*path}
        mantis_path = path.lstrip("/")
        url = self._build_url(f"api/MantisProxy/{mantis_path}")
        headers = self._build_mantis_headers()
        headers["Content-Type"] = "application/json"
        
        async with aiohttp.ClientSession(timeout=self.timeout) as session:
            async with session.post(url, headers=headers, data=body, params=params) as response:
                raw_text = await response.text()
                if not response.ok:
                    self._handle_response(response, raw_text)
                
                # Controller returns raw response body (string)
                try:
                    return json.loads(raw_text)
                except json.JSONDecodeError:
                    return raw_text
    
    async def delete_data(
        self,
        path: str,
        params: Optional[Dict[str, Any]] = None
    ) -> Union[Dict[str, Any], str]:
        """
        Generic DELETE request to Mantis API via proxy.
        
        The proxy controller uses catch-all routing: api/MantisProxy/{*path}
        
        Args:
            path: Mantis API path (e.g., "api/rest/issues/123")
            params: Optional query parameters to forward to Mantis API
            
        Returns:
            Response as dictionary (if JSON) or string (if not JSON)
            
        Example:
            # Delete issue
            result = await mantis.delete_data("api/rest/issues/123")
        """
        # Controller uses catch-all: api/MantisProxy/{*path}
        mantis_path = path.lstrip("/")
        url = self._build_url(f"api/MantisProxy/{mantis_path}")
        headers = self._build_mantis_headers()
        
        async with aiohttp.ClientSession(timeout=self.timeout) as session:
            async with session.delete(url, headers=headers, params=params) as response:
                raw_text = await response.text()
                if not response.ok:
                    self._handle_response(response, raw_text)
                
                # Controller returns raw response body (string)
                try:
                    return json.loads(raw_text)
                except json.JSONDecodeError:
                    return raw_text
