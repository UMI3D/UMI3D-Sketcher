"""Common models and DTOs for Metadata API."""

from typing import Optional, List, Any, Dict
from pydantic import BaseModel, Field
import json


class InsertionResult(BaseModel):
    """Result of insert/update operations.
    
    Maps to Metadata.Models.InsertionResult:
    - Id: MongoDB ID of created/updated data
    - State: "created" or "updated"
    """
    
    id: Optional[str] = Field(None, alias="Id", description="MongoDB ID of the created or updated data")
    state: Optional[str] = Field(None, alias="State", description="Operation state: 'created' or 'updated'")
    
    class Config:
        populate_by_name = True


class MetaDataAccessInt(BaseModel):
    """Access control for groups (EntityId is int)."""
    
    entity_id: int = Field(..., alias="EntityId", description="ID of group having access")
    read: bool = Field(..., alias="Read", description="Can read the data")
    write: bool = Field(..., alias="Write", description="Can modify the data")
    share: bool = Field(..., alias="Share", description="Can share the data")
    
    class Config:
        populate_by_name = True


class MetaDataAccessString(BaseModel):
    """Access control for users (EntityId is string)."""
    
    entity_id: str = Field(..., alias="EntityId", description="ID of user having access")
    read: bool = Field(..., alias="Read", description="Can read the data")
    write: bool = Field(..., alias="Write", description="Can modify the data")
    share: bool = Field(..., alias="Share", description="Can share the data")
    
    class Config:
        populate_by_name = True


class DeleteResult(BaseModel):
    """Result of delete operations (MongoDB DeleteResult).
    
    Maps to MongoDB DeleteResult:
    - DeletedCount: Number of documents deleted
    - Acknowledged: Confirmation of the operation
    """
    
    deleted_count: int = Field(0, alias="DeletedCount", description="Number of documents deleted")
    acknowledged: bool = Field(True, alias="Acknowledged", description="Confirmation of the operation")
    
    class Config:
        populate_by_name = True


class SearchResult(BaseModel):
    """Single search result with similarity score.
    
    Maps to Metadata.Models.MetaDataSearchResults:
    - _id: MongoDB ObjectId
    - Document: AdvancedMetaData (AddonData or UserData)
    - SimilarityScore: Similarity score from vector search
    """
    
    id: str = Field(..., alias="_id", description="MongoDB ObjectId")
    document: Dict[str, Any] = Field(..., alias="Document", description="AdvancedMetaData document")
    similarity_score: float = Field(..., alias="SimilarityScore", description="Similarity score from vector search")
    
    class Config:
        populate_by_name = True
    
    @classmethod
    def from_api_response(cls, data: Dict[str, Any]) -> "SearchResult":
        """Create SearchResult from API response."""
        # Handle both _id and id fields
        result_id = data.get("_id") or data.get("id")
        if isinstance(result_id, dict) and "$oid" in result_id:
            result_id = result_id["$oid"]
        elif hasattr(result_id, "__str__"):
            result_id = str(result_id)
        
        return cls(
            _id=result_id,
            Document=data.get("Document", {}),
            SimilarityScore=data.get("SimilarityScore", 0.0)
        )
