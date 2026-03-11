"""AddonData model for Metadata API.

AddonData represents metadata without specific access rights.
Maps to AdvancedMetaData when OwnerIds is null.
"""

from typing import Optional, List, Any, Dict
from pydantic import BaseModel, Field
import json


class AddonData(BaseModel):
    """AddonData model mapping to AdvancedMetaData fields (when OwnerIds is null).
    
    Fields from AdvancedMetaData:
    - IntraverseId -> id
    - WorldId -> world_id
    - ExperienceId -> experience_id
    - PlaceId -> place_id
    - Tags (List<string>) -> tags
    - Vector (float[]) -> vector
    - Label -> label
    - Data -> text
    """
    
    id: Optional[str] = Field(None, description="MongoDB ID (IntraverseId in AdvancedMetaData)")
    world_id: Optional[str] = Field(None, description="ID of the Intraverse world")
    experience_id: Optional[str] = Field(None, description="ID of the Intraverse Experience")
    place_id: Optional[str] = Field(None, description="ID of the Intraverse Place")
    tags: Optional[List[str]] = Field(None, description="List of tags associated to the data")
    vector: Optional[List[float]] = Field(None, description="Semantic vector for the data")
    label: Optional[str] = Field(None, description="Label of the metadata")
    text: str = Field(..., description="Metadata content (Data in AdvancedMetaData)")
    extra_fields: Optional[Dict[str, Any]] = Field(None, description="Dynamic fields stored as JSON object")
    
    @classmethod
    def from_advanced_metadata(cls, data: Dict[str, Any]) -> "AddonData":
        """Create AddonData from AdvancedMetaData response.
        
        Args:
            data: AdvancedMetaData dictionary from API response
            
        Returns:
            AddonData instance
        """
        # Helper function to get value with fallback to lowercase
        def get_value(key_upper: str, key_lower: str = None) -> Any:
            if key_lower is None:
                key_lower = key_upper[0].lower() + key_upper[1:] if key_upper else ""
            value = data.get(key_upper) or data.get(key_lower)
            # Convert string "null" to None
            if value == "null" or value is None:
                return None
            return value
        
        # Parse ExtraFields if present
        extra_fields = None
        extra_fields_data = get_value("ExtraFields", "extraFields")
        if extra_fields_data:
            if isinstance(extra_fields_data, str):
                try:
                    extra_fields = json.loads(extra_fields_data)
                except json.JSONDecodeError:
                    extra_fields = None
            elif isinstance(extra_fields_data, dict):
                extra_fields = extra_fields_data
        
        return cls(
            id=get_value("IntraverseId", "intraverseId") or get_value("Id", "id"),
            world_id=get_value("WorldId", "worldId"),
            experience_id=get_value("ExperienceId", "experienceId"),
            place_id=get_value("PlaceId", "placeId"),
            tags=get_value("Tags", "tags"),  # Already a List[str] from API
            vector=get_value("Vector", "vector"),  # Already a List[float] from API
            label=get_value("Label", "label"),
            text=get_value("Data", "data") or get_value("Text", "text") or "",
            extra_fields=extra_fields,
        )
    
    def to_entry_addon_data(self, addon_id: str) -> Dict[str, str]:
        """Convert to EntryAddonData DTO format for API requests.
        
        Converts Lists to JSON strings as required by EntryAddonData.
        
        Args:
            addon_id: The AddonId to include in the DTO
            
        Returns:
            Dictionary in EntryAddonData format (form data ready)
        """
        data = {
            "AddonId": addon_id,
            "Text": self.text,
        }
        
        if self.id is not None:
            data["Id"] = self.id
        if self.world_id is not None:
            data["WorldId"] = self.world_id
        if self.experience_id is not None:
            data["ExperienceId"] = self.experience_id
        if self.place_id is not None:
            data["PlaceId"] = self.place_id
        if self.tags is not None:
            data["Tags"] = json.dumps(self.tags)
        if self.vector is not None:
            data["Vector"] = json.dumps(self.vector)
        if self.label is not None:
            data["Label"] = self.label
        if self.extra_fields is not None:
            data["ExtraFields"] = json.dumps(self.extra_fields)
        
        return data
