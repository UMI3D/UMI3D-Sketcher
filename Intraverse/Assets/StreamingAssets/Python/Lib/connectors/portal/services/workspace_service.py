"""WorkspaceService for Portal API Workspace operations."""

from typing import List
import aiohttp

from connectors.portal.client.base_client import BasePortalClient
from connectors.portal.models.workspace import (
    VerifyApiKeyRequest,
    VerifyApiKeyResponse,
    KnowledgeBase,
    Agent,
)


class WorkspaceService(BasePortalClient):
    """Service for Workspace operations."""
    
    async def verify_api_key(
        self,
        request: VerifyApiKeyRequest
    ) -> VerifyApiKeyResponse:
        """
        Verify an API key.
        
        Args:
            request: VerifyApiKeyRequest instance
            
        Returns:
            VerifyApiKeyResponse with validation result
        """
        url = self._build_url(f"/api/{{version}}/Workspace/verifyApiKey")
        headers = self._build_headers()
        
        form_data = aiohttp.FormData()
        form_data.add_field("apiKey", request.api_key)
        
        async with aiohttp.ClientSession(timeout=self.timeout) as session:
            async with session.post(url, headers=headers, data=form_data) as response:
                raw_text = await response.text()
                if not response.ok:
                    self._handle_response(response, raw_text)
                result = self._handle_response(response, raw_text)
                return VerifyApiKeyResponse.from_response(result)
    
    async def get_knowledge_bases(
        self,
        api_key: str
    ) -> List[KnowledgeBase]:
        """
        Get knowledge bases.
        
        Args:
            api_key: API key
            
        Returns:
            List of KnowledgeBase instances
        """
        url = self._build_url(f"/api/{{version}}/Workspace/GetKnowledgeBases")
        headers = self._build_headers()
        
        form_data = aiohttp.FormData()
        form_data.add_field("apiKey", api_key)
        
        async with aiohttp.ClientSession(timeout=self.timeout) as session:
            async with session.post(url, headers=headers, data=form_data) as response:
                raw_text = await response.text()
                if response.status == 204:  # NoContent
                    return []
                if not response.ok:
                    self._handle_response(response, raw_text)
                result = self._handle_response(response, raw_text)
                results = result if isinstance(result, list) else [result]
                return [KnowledgeBase.from_response(item) for item in results]
    
    async def get_agents(
        self,
        api_key: str
    ) -> List[Agent]:
        """
        Get agents.
        
        Args:
            api_key: API key
            
        Returns:
            List of Agent instances
        """
        url = self._build_url(f"/api/{{version}}/Workspace/GetAgents")
        headers = self._build_headers()
        
        form_data = aiohttp.FormData()
        form_data.add_field("apiKey", api_key)
        
        async with aiohttp.ClientSession(timeout=self.timeout) as session:
            async with session.post(url, headers=headers, data=form_data) as response:
                raw_text = await response.text()
                if response.status == 204:  # NoContent
                    return []
                if not response.ok:
                    self._handle_response(response, raw_text)
                result = self._handle_response(response, raw_text)
                results = result if isinstance(result, list) else [result]
                return [Agent.from_response(item) for item in results]
