"""IntraverseGraphService for Intraverse Graph operations."""

from typing import Optional, Dict, Any, List, Union, Tuple, IO
import aiohttp
import json
import logging

from connectors.proxy.client.base_proxy_client import BaseProxyClient

logger = logging.getLogger(__name__)


class IntraverseGraphService(BaseProxyClient):
    """Service for Intraverse Graph operations."""
    
    def _build_graph_headers(self) -> Dict[str, str]:
        """
        Build headers for IntraverseGraph API.
        
        The controller accepts:
        - serviceToken: Authorization header (Bearer token)
        - userToken: userToken header
        - apiKey: apiKey header
        """
        headers = {}
        
        # Service token goes in Authorization header
        if self.service_token:
            headers["Authorization"] = f"Bearer {self.service_token}"
        
        # User token and API key go in separate headers
        if self.user_token:
            headers["userToken"] = self.user_token
        
        if self.api_key:
            headers["apiKey"] = self.api_key
        
        return headers
    
    async def execute_graph(
        self,
        graph_id: str,
        inputs: Optional[List[Dict[str, Any]]] = None
    ) -> List[Dict[str, Any]]:
        """
        Execute an Intraverse Graph.
        
        Args:
            graph_id: The graph ID (UUID string)
            inputs: Optional list of input variables for the graph
            
        Returns:
            List of VariableData results from graph execution
            
        Example:
            result = await intraverse.IntraverseGraphService.execute_graph(
                graph_id="123e4567-e89b-12d3-a456-426614174000",
                inputs=[
                    {"name": "input1", "value": "test"},
                    {"name": "input2", "value": 42}
                ]
            )
        """
        url = self._build_url("api/IntraverseGraphProxy/executeGraph")
        headers = self._build_graph_headers()
        headers["Content-Type"] = "application/json"
        
        # Build ExecuteGraphInput payload
        payload = {
            "id": graph_id,
            "inputs": inputs or []
        }
        
        async with aiohttp.ClientSession(timeout=self.timeout) as session:
            async with session.post(url, headers=headers, json=payload) as response:
                raw_text = await response.text()
                if not response.ok:
                    self._handle_response(response, raw_text)
                
                # Controller returns List<VariableData>
                return json.loads(raw_text)
    
    async def execute_graph_with_file(
        self,
        graph_id: str,
        files: List[Tuple[str, Union[bytes, IO], str]],
        inputs: Optional[List[Dict[str, Any]]] = None
    ) -> List[Dict[str, Any]]:
        """
        Execute an Intraverse Graph with file attachments.
        
        The controller expects multipart form data with:
        - "inputs" field: JSON string containing ExecuteGraphInput
        - File attachments: Multiple files in form collection
        
        Args:
            graph_id: The graph ID (UUID string)
            files: List of tuples (field_name, file_content, filename)
                   where file_content can be bytes or file-like object
            inputs: Optional list of input variables for the graph
            
        Returns:
            List of VariableData results from graph execution
            
        Example:
            # Read file
            with open("document.pdf", "rb") as f:
                file_content = f.read()
            
            result = await intraverse.IntraverseGraphService.execute_graph_with_file(
                graph_id="123e4567-e89b-12d3-a456-426614174000",
                files=[("file1", file_content, "document.pdf")],
                inputs=[{"name": "input1", "value": "test"}]
            )
        """
        url = self._build_url("api/IntraverseGraphProxy/executeGraphWithFile")
        headers = self._build_graph_headers()
        # Don't set Content-Type - aiohttp will set it with boundary for multipart
        
        # Build ExecuteGraphInput as JSON string for "inputs" field
        execute_graph_input = {
            "id": graph_id,
            "inputs": inputs or []
        }
        inputs_json = json.dumps(execute_graph_input)
        
        # Create multipart form data
        form_data = aiohttp.FormData()
        form_data.add_field("inputs", inputs_json, content_type="application/json")
        
        # Add files
        for field_name, file_content, filename in files:
            # Handle both bytes and file-like objects
            if isinstance(file_content, bytes):
                form_data.add_field(field_name, file_content, filename=filename)
            else:
                # File-like object - read it
                if hasattr(file_content, 'read'):
                    file_content.seek(0)  # Reset to beginning
                    file_bytes = file_content.read()
                    form_data.add_field(field_name, file_bytes, filename=filename)
                else:
                    raise ValueError(f"Invalid file content type for {field_name}")
        
        async with aiohttp.ClientSession(timeout=self.timeout) as session:
            async with session.post(url, headers=headers, data=form_data) as response:
                raw_text = await response.text()
                if not response.ok:
                    self._handle_response(response, raw_text)
                
                # Controller returns List<VariableData>
                return json.loads(raw_text)
