"""GraphEdge model for Metadata API.

GraphEdge represents edges between metadata nodes in the graph.
Maps to MetaDataGraphEdge.
"""

from typing import Optional, List, Any, Dict
from pydantic import BaseModel, Field
import json


class GraphEdge(BaseModel):
    """GraphEdge model mapping to MetaDataGraphEdge.
    
    Fields from MetaDataGraphEdge:
    - EdgeId -> id
    - InputId -> input_id
    - Inputcollection -> input_collection
    - OutputId -> output_id
    - Outputcollection -> output_collection
    - Tags (List<string>) -> tags
    - Label -> label
    - Data -> data
    - Depth -> depth (for graph lookup results)
    """
    
    id: Optional[str] = Field(None, description="Edge ID (EdgeId in MetaDataGraphEdge)")
    input_id: Optional[str] = Field(None, description="ID of the input node (IntraverseId)")
    input_collection: Optional[str] = Field(None, description="Collection ID of the input node")
    output_id: Optional[str] = Field(None, description="ID of the output node (IntraverseId)")
    output_collection: Optional[str] = Field(None, description="Collection ID of the output node")
    tags: Optional[List[str]] = Field(None, description="List of tags associated to the edge")
    label: Optional[str] = Field(None, description="Label of the edge")
    data: str = Field(..., description="Edge custom content (Data in MetaDataGraphEdge)")
    depth: Optional[int] = Field(None, description="Depth in graph lookup (for results only)")
    
    @classmethod
    def from_metadata_graph_edge(cls, data: Dict[str, Any]) -> "GraphEdge":
        """Create GraphEdge from MetaDataGraphEdge response.
        
        Args:
            data: MetaDataGraphEdge dictionary from API response
            
        Returns:
            GraphEdge instance
        """
        # Helper function to get value with fallback to lowercase
        def get_value(key_upper: str, key_lower: str = None) -> Any:
            if key_lower is None:
                key_lower = key_upper[0].lower() + key_upper[1:] if key_upper else ""
            value = data.get(key_upper)
            if value is None:
                value = data.get(key_lower)
            # Convert string "null" to None
            if value == "null":
                return None
            return value
        
        return cls(
            id=get_value("EdgeId", "edgeId") or get_value("Id", "id"),
            input_id=get_value("InputId", "inputId"),
            input_collection=get_value("Inputcollection", "inputcollection"),
            output_id=get_value("OutputId", "outputId"),
            output_collection=get_value("Outputcollection", "outputcollection"),
            tags=get_value("Tags", "tags"),  # Already a List[str] from API
            label=get_value("Label", "label"),
            data=get_value("Data", "data") or "",
            depth=get_value("Depth", "depth"),
        )
    
    def to_entry_graph_edge(self, collection_id: str) -> Dict[str, str]:
        """Convert to EntryGraphEdge DTO format for API requests.
        
        Converts Lists to JSON strings as required by EntryGraphEdge.
        
        Args:
            collection_id: The CollectionId to include in the DTO
            
        Returns:
            Dictionary in EntryGraphEdge format (form data ready)
        """
        data = {
            "CollectionId": collection_id,
            "Data": self.data,
        }
        
        if self.id is not None:
            data["Id"] = self.id
        if self.input_id is not None:
            data["InputId"] = self.input_id
        if self.input_collection is not None:
            data["Inputcollection"] = self.input_collection
        if self.output_id is not None:
            data["OutputId"] = self.output_id
        if self.output_collection is not None:
            data["Outputcollection"] = self.output_collection
        if self.tags is not None:
            data["Tags"] = json.dumps(self.tags)
        if self.label is not None:
            data["Label"] = self.label
        
        return data
