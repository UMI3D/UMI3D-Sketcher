"""AddonDataService for Metadata API AddonData operations."""

from typing import Optional, List, Union, Dict, Any
import aiohttp
from urllib.parse import urlencode
import json

from connectors.metadata.client.base_client import BaseMetadataClient
from connectors.metadata.models.addon_data import AddonData
from connectors.metadata.models.common import InsertionResult, SearchResult
from connectors.metadata.filters import ExtraFieldsFilterBuilder
from connectors.metadata.graph_filters import GraphFilter


class AddonDataService(BaseMetadataClient):
    """Service for AddonData operations (metadata without access rights)."""
    
    async def insert(self, collection_id: str, data: AddonData) -> InsertionResult:
        """
        Create or update AddonData entry.
        
        Args:
            collection_id: The AddonId/CollectionId
            data: AddonData instance to insert/update
            
        Returns:
            InsertionResult with id and state
        """
        url = f"{self.base_url}/api/AdvancedMetaData/AddonData/Insert"
        headers = self._build_headers()
        
        # Convert AddonData to EntryAddonData DTO
        form_data = aiohttp.FormData()
        entry_dto = data.to_entry_addon_data(addon_id=collection_id)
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
    
    async def get_by_id(
        self,
        collection_id: str,
        data_id: str,
        with_vector: bool = False
    ) -> Optional[AddonData]:
        """
        Get AddonData by ID.
        
        Args:
            collection_id: The AddonId/CollectionId
            data_id: Data entry ID
            with_vector: Whether to include vector in response
            
        Returns:
            AddonData instance or None if not found
        """
        params = {
            "addonId": collection_id,
            "id": data_id,
            "withVector": str(with_vector).lower()
        }
        url = f"{self.base_url}/api/AdvancedMetaData/AddonData/GetById?{urlencode(params)}"
        headers = self._build_headers()
        
        async with aiohttp.ClientSession(timeout=self.timeout) as session:
            async with session.get(url, headers=headers) as response:
                raw_text = await response.text()
                if response.status == 204:  # NoContent
                    return None
                if not response.ok:
                    self._handle_response(response, raw_text)
                result = self._handle_response(response, raw_text)
                return AddonData.from_advanced_metadata(result)
    
    async def get_all(
        self,
        collection_id: str,
        world_id: Optional[str] = None,
        experience_id: Optional[str] = None,
        place_id: Optional[str] = None,
        tags: Optional[List[str]] = None,
        label: Optional[str] = None,
        with_vector: bool = False,
        extra_fields_filter: Optional[Union[str, Dict[str, Any], ExtraFieldsFilterBuilder]] = None
    ) -> List[AddonData]:
        """
        Get all AddonData entries matching filters.
        
        Args:
            collection_id: The AddonId/CollectionId
            world_id: Optional world ID filter
            experience_id: Optional experience ID filter
            place_id: Optional place ID filter
            tags: Optional list of tags to filter
            label: Optional label filter
            with_vector: Whether to include vectors in response
            extra_fields_filter: Optional filter for dynamic fields. Can be:
                - JSON string: '{"status": "active", "price": {"$gte": 10}}'
                - Dictionary: {"status": "active", "price": {"$gte": 10}}
                - ExtraFieldsFilterBuilder instance
            
        Returns:
            List of AddonData entries
        """
        params = {
            "addonId": collection_id,
            "withVector": str(with_vector).lower()
        }
        if world_id:
            params["worldId"] = world_id
        if experience_id:
            params["experienceId"] = experience_id
        if place_id:
            params["placeId"] = place_id
        if tags:
            params["tags"] = json.dumps(tags)
        if label:
            params["label"] = label
        if extra_fields_filter is not None:
            if isinstance(extra_fields_filter, ExtraFieldsFilterBuilder):
                params["extraFieldsFilter"] = extra_fields_filter.build()
            elif isinstance(extra_fields_filter, dict):
                params["extraFieldsFilter"] = json.dumps(extra_fields_filter)
            else:
                params["extraFieldsFilter"] = extra_fields_filter
        
        url = f"{self.base_url}/api/AdvancedMetaData/AddonData/GetAll?{urlencode(params)}"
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
                return [AddonData.from_advanced_metadata(item) for item in results]
    
    async def delete_by_id(self, collection_id: str, data_id: str) -> bool:
        """
        Delete AddonData by ID.
        
        Args:
            collection_id: The AddonId/CollectionId
            data_id: Data entry ID to delete
            
        Returns:
            True if deleted, False if not found
        """
        params = {
            "addonId": collection_id,
            "id": data_id
        }
        url = f"{self.base_url}/api/AdvancedMetaData/AddonData/DeleteById?{urlencode(params)}"
        headers = self._build_headers()
        
        async with aiohttp.ClientSession(timeout=self.timeout) as session:
            async with session.delete(url, headers=headers) as response:
                raw_text = await response.text()
                if response.status == 204:  # NoContent
                    return False
                if not response.ok:
                    self._handle_response(response, raw_text)
                return True
    
    async def delete_all(
        self,
        collection_id: str,
        world_id: Optional[str] = None,
        experience_id: Optional[str] = None,
        place_id: Optional[str] = None,
        tags: Optional[List[str]] = None,
        extra_fields_filter: Optional[Union[str, Dict[str, Any], ExtraFieldsFilterBuilder]] = None
    ) -> bool:
        """
        Delete all AddonData entries matching filters.
        
        Args:
            collection_id: The AddonId/CollectionId
            world_id: Optional world ID filter
            experience_id: Optional experience ID filter
            place_id: Optional place ID filter
            tags: Optional list of tags to filter
            extra_fields_filter: Optional filter for dynamic fields. Can be:
                - JSON string: '{"status": "active", "price": {"$gte": 10}}'
                - Dictionary: {"status": "active", "price": {"$gte": 10}}
                - ExtraFieldsFilterBuilder instance
            
        Returns:
            True if deleted, False if nothing to delete
        """
        params = {"addonId": collection_id}
        if world_id:
            params["worldId"] = world_id
        if experience_id:
            params["experienceId"] = experience_id
        if place_id:
            params["placeId"] = place_id
        if tags:
            params["tags"] = json.dumps(tags)
        if extra_fields_filter is not None:
            if isinstance(extra_fields_filter, ExtraFieldsFilterBuilder):
                params["extraFieldsFilter"] = extra_fields_filter.build()
            elif isinstance(extra_fields_filter, dict):
                params["extraFieldsFilter"] = json.dumps(extra_fields_filter)
            else:
                params["extraFieldsFilter"] = extra_fields_filter
        
        url = f"{self.base_url}/api/AdvancedMetaData/AddonData/DeleteAll?{urlencode(params)}"
        headers = self._build_headers()
        
        async with aiohttp.ClientSession(timeout=self.timeout) as session:
            async with session.delete(url, headers=headers) as response:
                raw_text = await response.text()
                if response.status == 204:  # NoContent
                    return False
                if not response.ok:
                    self._handle_response(response, raw_text)
                return True
    
    async def search_by_similarity(
        self,
        collection_id: str,
        vector: List[float],
        limit: int = 10,
        threshold: Optional[float] = None,
        world_id: Optional[str] = None,
        experience_id: Optional[str] = None,
        place_id: Optional[str] = None,
        tags: Optional[List[str]] = None,
        with_vector: bool = False,
        data_id: Optional[str] = None,
        extra_fields_filter: Optional[Union[str, Dict[str, Any], ExtraFieldsFilterBuilder]] = None
    ) -> List[SearchResult]:
        """
        Search AddonData by vector similarity.
        
        Args:
            collection_id: The AddonId/CollectionId
            vector: Vector to search for similarity
            limit: Maximum number of results (mapped to ResultNumber in API)
            threshold: Optional similarity threshold
            world_id: Optional world ID filter
            experience_id: Optional experience ID filter
            place_id: Optional place ID filter
            tags: Optional list of tags to filter
            with_vector: Whether to include vectors in response
            data_id: Optional data ID filter
            extra_fields_filter: Optional filter for dynamic fields. Can be:
                - JSON string: '{"status": "active", "price": {"$gte": 10}}'
                - Dictionary: {"status": "active", "price": {"$gte": 10}}
                - ExtraFieldsFilterBuilder instance
            
        Returns:
            List of SearchResult entries
        """
        url = f"{self.base_url}/api/AdvancedMetaData/AddonData/GetBySimilarity"
        headers = self._build_headers()
        headers["Content-Type"] = "application/x-www-form-urlencoded"
        
        # Build form data for application/x-www-form-urlencoded (swagger requirement)
        form_data = {
            "AddonId": collection_id,
            "Vector": json.dumps(vector),
            "ResultNumber": str(limit)
        }
        if data_id:
            form_data["Id"] = data_id
        if threshold is not None:
            form_data["Threshold"] = str(threshold)
        if world_id:
            form_data["WorldId"] = world_id
        if experience_id:
            form_data["ExperienceId"] = experience_id
        if place_id:
            form_data["PlaceId"] = place_id
        if tags:
            form_data["Tags"] = json.dumps(tags)
        if with_vector:
            form_data["WithVector"] = str(with_vector).lower()
        if extra_fields_filter is not None:
            if isinstance(extra_fields_filter, ExtraFieldsFilterBuilder):
                form_data["ExtraFieldsFilter"] = extra_fields_filter.build()
            elif isinstance(extra_fields_filter, dict):
                form_data["ExtraFieldsFilter"] = json.dumps(extra_fields_filter)
            else:
                form_data["ExtraFieldsFilter"] = extra_fields_filter
        
        # Encode form data as application/x-www-form-urlencoded
        body = urlencode(form_data)
        
        async with aiohttp.ClientSession(timeout=self.timeout) as session:
            async with session.post(url, headers=headers, data=body) as response:
                raw_text = await response.text()
                if response.status == 204:  # NoContent
                    return []
                if not response.ok:
                    self._handle_response(response, raw_text)
                result = self._handle_response(response, raw_text)
                results = result if isinstance(result, list) else [result]
                return [SearchResult.from_api_response(item) for item in results]
    
    async def search(
        self,
        collection_id: str,
        graph_filter: Union[GraphFilter, str, Dict[str, Any]],
        with_vector: bool = False
    ) -> List[AddonData]:
        """
        Search AddonData using graph filter.
        
        This endpoint allows complex graph-based queries with node filters, edge filters,
        successor/predecessor constraints, and vector search capabilities.
        
        Args:
            collection_id: The AddonId/CollectionId
            graph_filter: Graph filter for the search. Can be:
                - GraphFilter instance (recommended)
                - JSON string: '{"node": {"Tags": {"$in": ["collaborator"]}}}'
                - Dictionary: {"node": {"Tags": {"$in": ["collaborator"]}}}
            with_vector: Whether to include vectors in response
            
        Returns:
            List of AddonData entries matching the graph filter
            
        Example:
            from connectors.metadata.graph_filters import GraphFilter, NodeFilter, GraphConstraint, EdgeFilter
            
            # Build a filter
            filter_obj = GraphFilter()
            filter_obj.node(
                NodeFilter().field("Tags").in_list(["collaborator"])
            )
            
            # Add successor constraint
            constraint = GraphConstraint(direction="forward", exist="one")
            constraint.with_edge(
                EdgeFilter().field("Label").equals("edgeType")
            )
            constraint.with_node(
                NodeFilter().field("Tags").in_list(["skill"])
            )
            filter_obj.add_successor(constraint)
            
            # Search
            results = await service.search(collection_id="my-addon", graph_filter=filter_obj)
        """
        url = f"{self.base_url}/api/AdvancedMetaData/AddonData/Search"
        headers = self._build_headers()
        headers["Content-Type"] = "application/x-www-form-urlencoded"
        
        # Convert graph_filter to JSON string
        if isinstance(graph_filter, GraphFilter):
            graph_filter_json = graph_filter.to_json()
        elif isinstance(graph_filter, dict):
            graph_filter_json = json.dumps(graph_filter)
        else:
            graph_filter_json = graph_filter  # Assume it's already a JSON string
        
        # Build form data
        form_data = {
            "AddonId": collection_id,
            "GraphFilter": graph_filter_json,
            "WithVector": str(with_vector).lower()
        }
        
        # Encode form data as application/x-www-form-urlencoded
        body = urlencode(form_data)
        
        async with aiohttp.ClientSession(timeout=self.timeout) as session:
            async with session.post(url, headers=headers, data=body) as response:
                raw_text = await response.text()
                if response.status == 204:  # NoContent
                    return []
                if not response.ok:
                    self._handle_response(response, raw_text)
                result = self._handle_response(response, raw_text)
                results = result if isinstance(result, list) else [result]
                return [AddonData.from_advanced_metadata(item) for item in results]