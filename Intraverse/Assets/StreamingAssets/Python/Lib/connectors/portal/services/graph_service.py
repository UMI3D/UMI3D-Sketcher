"""GraphService for Portal API Graph operations."""

from typing import Optional, List, BinaryIO
import aiohttp

from connectors.portal.client.base_client import BasePortalClient
from connectors.portal.models.graph import Graph, GraphState, GraphType


class GraphService(BasePortalClient):
    """Service for Graph operations."""
    
    async def create_graph(
        self,
        name: str,
        version: str,
        api_version: str,
        description: str,
        graph_type: GraphType,
        inputs_outputs_description: str,
        graph_file: BinaryIO,
        state: Optional[GraphState] = None
    ) -> dict:
        """
        Create a new graph.
        
        Args:
            name: Graph name
            version: Graph version
            api_version: API version
            description: Graph description
            graph_type: Graph type
            inputs_outputs_description: Inputs and outputs description
            graph_file: Graph file (binary)
            state: Optional graph state
            
        Returns:
            Response dictionary
        """
        url = self._build_url(f"/api/{{version}}/Graphs/createGraph")
        headers = self._build_headers()
        
        form_data = aiohttp.FormData()
        form_data.add_field("Name", name)
        form_data.add_field("Version", version)
        form_data.add_field("ApiVersion", api_version)
        form_data.add_field("Description", description)
        form_data.add_field("Type", str(graph_type.value))
        form_data.add_field("InputsOutputsDescription", inputs_outputs_description)
        form_data.add_field("GraphFile", graph_file, filename="graph.json")
        
        if state is not None:
            form_data.add_field("State", str(state.value))
        
        async with aiohttp.ClientSession(timeout=self.timeout) as session:
            async with session.post(url, headers=headers, data=form_data) as response:
                raw_text = await response.text()
                if not response.ok:
                    self._handle_response(response, raw_text)
                return self._handle_response(response, raw_text)
    
    async def get_graph(self, graph_id: str) -> Optional[dict]:
        """
        Get a graph by ID.
        
        Args:
            graph_id: Graph ID (UUID)
            
        Returns:
            Graph dictionary or None if not found
        """
        url = self._build_url(f"/api/{{version}}/Graphs/getGraph")
        params = {"graphId": graph_id}
        headers = self._build_headers()
        
        async with aiohttp.ClientSession(timeout=self.timeout) as session:
            async with session.get(url, headers=headers, params=params) as response:
                raw_text = await response.text()
                if response.status == 204:  # NoContent
                    return None
                if not response.ok:
                    self._handle_response(response, raw_text)
                return self._handle_response(response, raw_text)
    
    async def update_graph(
        self,
        graph_id: str,
        name: Optional[str] = None,
        version: Optional[str] = None,
        api_version: Optional[str] = None,
        description: Optional[str] = None,
        graph_type: Optional[GraphType] = None,
        inputs_outputs_description: Optional[str] = None,
        graph_file: Optional[BinaryIO] = None,
        state: Optional[GraphState] = None
    ) -> dict:
        """
        Update an existing graph.
        
        Args:
            graph_id: Graph ID (UUID)
            name: Optional graph name
            version: Optional graph version
            api_version: Optional API version
            description: Optional graph description
            graph_type: Optional graph type
            inputs_outputs_description: Optional inputs and outputs description
            graph_file: Optional graph file (binary)
            state: Optional graph state
            
        Returns:
            Response dictionary
        """
        url = self._build_url(f"/api/{{version}}/Graphs/updateGraph")
        headers = self._build_headers()
        
        form_data = aiohttp.FormData()
        form_data.add_field("GraphId", graph_id)
        
        if name is not None:
            form_data.add_field("Name", name)
        if version is not None:
            form_data.add_field("Version", version)
        if api_version is not None:
            form_data.add_field("ApiVersion", api_version)
        if description is not None:
            form_data.add_field("Description", description)
        if graph_type is not None:
            form_data.add_field("Type", str(graph_type.value))
        if inputs_outputs_description is not None:
            form_data.add_field("InputsOutputsDescription", inputs_outputs_description)
        if graph_file is not None:
            form_data.add_field("GraphFile", graph_file, filename="graph.json")
        if state is not None:
            form_data.add_field("State", str(state.value))
        
        async with aiohttp.ClientSession(timeout=self.timeout) as session:
            async with session.post(url, headers=headers, data=form_data) as response:
                raw_text = await response.text()
                if not response.ok:
                    self._handle_response(response, raw_text)
                return self._handle_response(response, raw_text)
    
    async def get_all_graphs(self) -> List[dict]:
        """
        Get all graphs.
        
        Returns:
            List of graph dictionaries
        """
        url = self._build_url(f"/api/{{version}}/Graphs/getAllGraphs")
        headers = self._build_headers()
        
        async with aiohttp.ClientSession(timeout=self.timeout) as session:
            async with session.get(url, headers=headers) as response:
                raw_text = await response.text()
                if response.status == 204:  # NoContent
                    return []
                if not response.ok:
                    self._handle_response(response, raw_text)
                result = self._handle_response(response, raw_text)
                return result if isinstance(result, list) else [result]
    
    async def delete_graph(self, graph_id: str) -> bool:
        """
        Delete a graph by ID.
        
        Args:
            graph_id: Graph ID (UUID)
            
        Returns:
            True if deleted, False if not found
        """
        url = self._build_url(f"/api/{{version}}/Graphs/deleteGraph")
        params = {"graphId": graph_id}
        headers = self._build_headers()
        
        async with aiohttp.ClientSession(timeout=self.timeout) as session:
            async with session.delete(url, headers=headers, params=params) as response:
                raw_text = await response.text()
                if response.status == 204:  # NoContent
                    return False
                if not response.ok:
                    self._handle_response(response, raw_text)
                return True
