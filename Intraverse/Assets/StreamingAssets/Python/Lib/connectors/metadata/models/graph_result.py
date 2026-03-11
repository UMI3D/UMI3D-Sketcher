"""Graph result models for Metadata API."""

from typing import Optional, List, Any, Dict
from pydantic import BaseModel, Field

from connectors.metadata.models.graph_edge import GraphEdge
from connectors.metadata.models.addon_data import AddonData
from connectors.metadata.models.user_data import UserData


class GraphLookupNode(BaseModel):
    """Graph lookup node result.
    
    Maps to GraphLookupNode from API.
    """
    
    intraverse_id: str = Field(..., description="ID of the node (IntraverseId)")
    collection_id: str = Field(..., description="Collection ID of the node (CollectionId)")
    label: str = Field(..., description="Label of the node")
    tags: Optional[List[str]] = Field(None, description="Tags of the node")
    depth: int = Field(..., description="Depth in the graph")
    document: Optional[Dict[str, Any]] = Field(None, description="Full document (AddonData or UserData) if withDocument=true")
    
    @classmethod
    def from_api_response(cls, data: Dict[str, Any]) -> "GraphLookupNode":
        """Create GraphLookupNode from API response."""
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
            intraverse_id=get_value("IntraverseId", "intraverseId") or "",
            collection_id=get_value("CollectionId", "collectionId") or "",
            label=get_value("Label", "label") or "",
            tags=get_value("Tags", "tags"),
            depth=get_value("Depth", "depth") or 0,
            document=get_value("Document", "document"),
        )
    
    def to_addon_data(self) -> Optional["AddonData"]:
        """Convert document to AddonData if it's an AddonData (OwnerIds is null)."""
        if not self.document:
            return None
        if self.document.get("OwnerIds") is None:
            from connectors.metadata.models.addon_data import AddonData
            return AddonData.from_advanced_metadata(self.document)
        return None
    
    def to_user_data(self) -> Optional["UserData"]:
        """Convert document to UserData if it's a UserData (OwnerIds is not null)."""
        if not self.document:
            return None
        if self.document.get("OwnerIds") is not None:
            from connectors.metadata.models.user_data import UserData
            return UserData.from_advanced_metadata(self.document)
        return None


class GraphSearchResult(BaseModel):
    """Graph search result containing nodes and edges.
    
    Maps to GraphSearchResult from API.
    """
    
    nodes: Optional[List[GraphLookupNode]] = Field(None, description="List of nodes in the graph")
    edges: Optional[List[GraphEdge]] = Field(None, description="List of edges in the graph")
    
    @classmethod
    def from_api_response(cls, data: Dict[str, Any]) -> "GraphSearchResult":
        """Create GraphSearchResult from API response."""
        # Helper function to get value with fallback to lowercase
        def get_value(key_upper: str, key_lower: str = None) -> Any:
            if key_lower is None:
                key_lower = key_upper[0].lower() + key_upper[1:] if key_upper else ""
            value = data.get(key_upper)
            if value is None:
                value = data.get(key_lower)
            return value
        
        nodes = None
        nodes_data = get_value("Nodes", "nodes")
        if nodes_data:
            nodes = [GraphLookupNode.from_api_response(node) for node in nodes_data]
        
        edges = None
        edges_data = get_value("Edges", "edges")
        if edges_data:
            edges = [GraphEdge.from_metadata_graph_edge(edge) for edge in edges_data]
        
        return cls(nodes=nodes, edges=edges)
