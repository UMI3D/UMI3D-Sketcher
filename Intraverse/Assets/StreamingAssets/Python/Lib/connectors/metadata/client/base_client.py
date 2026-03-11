"""Base HTTP client for Metadata API."""

from typing import Optional, Dict, List
import aiohttp
from urllib.parse import urlencode

from connectors.metadata.exceptions.metadata_exceptions import (
    MetadataClientError,
    MetadataServerError,
    MetadataNotFoundError,
    MetadataValidationError,
    MetadataAuthenticationError,
)
from connectors.metadata.models.graph_edge import GraphEdge
from connectors.metadata.models.graph_result import GraphSearchResult
from connectors.metadata.models.common import InsertionResult, DeleteResult
from connectors.common.model.auth_credentials import AuthCredentials


class BaseMetadataClient:
    """Base client for Metadata API HTTP operations."""
    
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
        Initialize the base Metadata client.
        
        Args:
            base_url: Base URL of the Metadata API (e.g., "https://metadata-api.azurewebsites.net")
            service_token: Service token for authentication (priority 3) - ignored if auth_credentials is provided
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
    
    def _build_headers(self) -> Dict[str, str]:
        """Build authentication headers with priority: user_token > api_key > service_token."""
        headers = {}
        if self.user_token:
            headers["userToken"] = self.user_token
        elif self.api_key:
            headers["apiKey"] = self.api_key
        elif self.service_token:
            headers["serviceToken"] = self.service_token
        return headers
    
    def _handle_response(self, response: aiohttp.ClientResponse, raw_text: str = None) -> Dict:
        """Handle API response and raise appropriate exceptions."""
        if response.status >= 500:
            raise MetadataServerError(
                f"Server error: {response.status}",
                status_code=response.status,
                response_body=raw_text
            )
        elif response.status == 404:
            raise MetadataNotFoundError(
                f"Resource not found: {response.status}",
                status_code=response.status,
                response_body=raw_text
            )
        elif response.status == 401 or response.status == 403:
            raise MetadataAuthenticationError(
                f"Authentication error: {response.status}",
                status_code=response.status,
                response_body=raw_text
            )
        elif response.status >= 400:
            raise MetadataClientError(
                f"Client error: {response.status}",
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
    
    # ==================== Edge Operations ====================
    # These methods are shared by both AddonDataService and UserDataService
    
    async def insert_edge(self, collection_id: str, edge: GraphEdge) -> InsertionResult:
        """
        Create or update GraphEdge.
        
        Args:
            collection_id: The Edge Collection ID
            edge: GraphEdge instance to insert/update
            
        Returns:
            InsertionResult with id and state
        """
        url = f"{self.base_url}/api/AdvancedMetaData/Edge/Insert"
        headers = self._build_headers()
        
        # Convert GraphEdge to EntryGraphEdge DTO
        form_data = aiohttp.FormData()
        entry_dto = edge.to_entry_graph_edge(collection_id=collection_id)
        for key, value in entry_dto.items():
            if value is not None:
                form_data.add_field(key, str(value))
        
        async with aiohttp.ClientSession(timeout=self.timeout) as session:
            async with session.post(url, headers=headers, data=form_data) as response:
                raw_text = await response.text()
                if not response.ok:
                    self._handle_response(response, raw_text)
                result = self._handle_response(response, raw_text)
                return InsertionResult(**result)
    
    async def get_edge_by_id(self, collection_id: str, edge_id: str) -> Optional[GraphEdge]:
        """
        Get GraphEdge by ID.
        
        Args:
            collection_id: The Edge Collection ID
            edge_id: Edge ID
            
        Returns:
            GraphEdge instance or None if not found
        """
        params = {
            "addonId": collection_id,
            "id": edge_id
        }
        url = f"{self.base_url}/api/AdvancedMetaData/Edge/GetById?{urlencode(params)}"
        headers = self._build_headers()
        
        async with aiohttp.ClientSession(timeout=self.timeout) as session:
            async with session.get(url, headers=headers) as response:
                raw_text = await response.text()
                if response.status == 204:  # NoContent
                    return None
                if not response.ok:
                    self._handle_response(response, raw_text)
                result = self._handle_response(response, raw_text)
                return GraphEdge.from_metadata_graph_edge(result)
    
    async def delete_edge_by_id(self, collection_id: str, edge_id: str) -> bool:
        """
        Delete GraphEdge by ID.
        
        Args:
            collection_id: The Edge Collection ID
            edge_id: Edge ID to delete
            
        Returns:
            True if deleted, False if not found
        """
        params = {
            "addonId": collection_id,
            "id": edge_id
        }
        url = f"{self.base_url}/api/AdvancedMetaData/Edge/DeleteById?{urlencode(params)}"
        headers = self._build_headers()
        
        async with aiohttp.ClientSession(timeout=self.timeout) as session:
            async with session.delete(url, headers=headers) as response:
                raw_text = await response.text()
                if response.status == 204:  # NoContent
                    return False
                if not response.ok:
                    self._handle_response(response, raw_text)
                return True
    
    async def get_all_edges(
        self,
        collection_id: str,
        input_collection_id: Optional[str] = None,
        input_id: Optional[str] = None,
        output_collection_id: Optional[str] = None,
        output_id: Optional[str] = None,
        tags: Optional[List[str]] = None,
        label: Optional[str] = None
    ) -> List[GraphEdge]:
        """
        Get all GraphEdges matching filters.
        
        Args:
            collection_id: The Edge Collection ID (addonId, required)
            input_collection_id: Optional input collection ID filter
            input_id: Optional input node ID filter
            output_collection_id: Optional output collection ID filter
            output_id: Optional output node ID filter
            tags: Optional list of tags to filter (selects edges with at least one matching tag)
            label: Optional label filter
            
        Returns:
            List of GraphEdge instances (empty list if no results found)
        """
        params = {"addonId": collection_id}
        if input_collection_id:
            params["inputCollectionId"] = input_collection_id
        if input_id:
            params["inputId"] = input_id
        if output_collection_id:
            params["outputCollectionId"] = output_collection_id
        if output_id:
            params["outputId"] = output_id
        if tags:
            import json
            params["tags"] = json.dumps(tags)
        if label:
            params["label"] = label
        
        url = f"{self.base_url}/api/AdvancedMetaData/Edge/GetAll?{urlencode(params)}"
        headers = self._build_headers()
        
        async with aiohttp.ClientSession(timeout=self.timeout) as session:
            async with session.get(url, headers=headers) as response:
                raw_text = await response.text()
                if response.status == 204:  # NoContent
                    return []
                if not response.ok:
                    self._handle_response(response, raw_text)
                result = self._handle_response(response, raw_text)
                results = result if isinstance(result, list) else [result]
                return [GraphEdge.from_metadata_graph_edge(item) for item in results]
    
    async def delete_all_edges(
        self,
        collection_id: str,
        input_collection_id: Optional[str] = None,
        input_id: Optional[str] = None,
        output_collection_id: Optional[str] = None,
        output_id: Optional[str] = None,
        tags: Optional[List[str]] = None,
        label: Optional[str] = None
    ) -> DeleteResult:
        """
        Delete all GraphEdges matching filters.
        
        Args:
            collection_id: The Edge Collection ID (addonId, required)
            input_collection_id: Optional input collection ID filter
            input_id: Optional input node ID filter
            output_collection_id: Optional output collection ID filter
            output_id: Optional output node ID filter
            tags: Optional list of tags to filter (selects edges with at least one matching tag)
            label: Optional label filter
            
        Returns:
            DeleteResult with deletedCount and acknowledged
        """
        params = {"addonId": collection_id}
        if input_collection_id:
            params["inputCollectionId"] = input_collection_id
        if input_id:
            params["inputId"] = input_id
        if output_collection_id:
            params["outputCollectionId"] = output_collection_id
        if output_id:
            params["outputId"] = output_id
        if tags:
            import json
            params["tags"] = json.dumps(tags)
        if label:
            params["label"] = label
        
        url = f"{self.base_url}/api/AdvancedMetaData/Edge/DeleteAll?{urlencode(params)}"
        headers = self._build_headers()
        
        async with aiohttp.ClientSession(timeout=self.timeout) as session:
            async with session.delete(url, headers=headers) as response:
                raw_text = await response.text()
                if response.status == 204:  # NoContent
                    return DeleteResult(deleted_count=0, acknowledged=True)
                if not response.ok:
                    self._handle_response(response, raw_text)
                result = self._handle_response(response, raw_text)
                return DeleteResult(**result)
    
    async def graph_lookup(
        self,
        collection_id: str,
        start_collection: str,
        start_id: str,
        depth: int = 1,
        reverse_search: bool = False
    ) -> Optional[GraphSearchResult]:
        """
        Perform graph lookup starting from a node.
        
        Args:
            collection_id: The Edge Collection ID
            start_collection: Starting collection name
            start_id: Starting node ID
            depth: Graph traversal depth (> 0, default 1)
            reverse_search: Whether to search in reverse direction (predecessors instead of successors)
            
        Returns:
            GraphSearchResult with nodes and edges, or None if not found
        """
        params = {
            "addonId": collection_id,
            "startCollection": start_collection,
            "startId": start_id,
            "depth": depth,
            "reverseSearch": str(reverse_search).lower()
        }
        url = f"{self.base_url}/api/AdvancedMetaData/Edge/GraphLookup?{urlencode(params)}"
        headers = self._build_headers()
        
        async with aiohttp.ClientSession(timeout=self.timeout) as session:
            async with session.get(url, headers=headers) as response:
                raw_text = await response.text()
                if response.status == 204:  # NoContent
                    return None
                if not response.ok:
                    self._handle_response(response, raw_text)
                result = self._handle_response(response, raw_text)
                return GraphSearchResult.from_api_response(result)
    
    async def get_graph(
        self,
        collection_id: str,
        with_document: bool = False
    ) -> Optional[GraphSearchResult]:
        """
        Get all metadata as a graph.
        
        Args:
            collection_id: The Edge Collection ID
            with_document: Get full metadata in nodes (default = False)
            
        Returns:
            GraphSearchResult with nodes and edges, or None if not found
        """
        params = {
            "addonId": collection_id,
            "withDocument": str(with_document).lower()
        }
        url = f"{self.base_url}/api/AdvancedMetaData/Edge/GetGraph?{urlencode(params)}"
        headers = self._build_headers()
        
        async with aiohttp.ClientSession(timeout=self.timeout) as session:
            async with session.get(url, headers=headers) as response:
                raw_text = await response.text()
                if response.status == 204:  # NoContent
                    return None
                if not response.ok:
                    self._handle_response(response, raw_text)
                result = self._handle_response(response, raw_text)
                return GraphSearchResult.from_api_response(result)
    
    # ==================== Semantic Search Operations ====================
    
    async def initialize_semantic_search(
        self,
        collection_id: str,
        vector_size: int
    ) -> Dict:
        """
        Initialize semantic search for an addon.
        
        All User and Addon data in the collection must have vectors with the given size
        to enable semantic search.
        
        Args:
            collection_id: The AddonId/CollectionId
            vector_size: Dimension of the embeddings
            
        Returns:
            SemanticSearchConfig dictionary with Id, AddonId, VectorSize
        """
        params = {
            "addonId": collection_id,
            "vectorSize": vector_size
        }
        url = f"{self.base_url}/api/AdvancedMetaData/InitSemanticSearch?{urlencode(params)}"
        headers = self._build_headers()
        
        async with aiohttp.ClientSession(timeout=self.timeout) as session:
            async with session.get(url, headers=headers) as response:
                raw_text = await response.text()
                if response.status == 204:  # NoContent
                    return {}
                if not response.ok:
                    self._handle_response(response, raw_text)
                return self._handle_response(response, raw_text)
